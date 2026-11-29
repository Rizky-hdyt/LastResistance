using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Enemies;
using UnityEditor;
using UnityEngine;

// Revisi 29 Nov 2026: Soldier lebih gelap dan menyala agar terlihat di level malam. Untuk setiap frame Soldier dibuat
// sprite glow: bagian merah (visor, lampu armor) jadi merah terang, ditambah garis tepi merah tipis di luar siluet.
// Glow dipasang sebagai anak Visual dengan material unlit (SpriteGlow), tubuh diberi warna lebih gelap (Soldier.bodyTint).
public static class BuildSoldierGlow
{
    const string Src = "Assets/_Project/Art/Enemies/Soldier/Prototype64/";
    const string Dst = "Assets/_Project/Art/Enemies/Soldier/Glow/";
    const string PrefabPath = "Assets/_Project/Prefabs/Enemies/Soldier.prefab";

    static readonly Color32 Core = new Color32(255, 58, 40, 255);   // bagian merah yang menyala
    static readonly Color32 Rim = new Color32(190, 34, 28, 42);     // garis tepi (revisi: diredupkan agar tidak terlalu terang)

    static bool IsRed(Color32 p) => p.a >= 128 && p.r > 70 && p.r > p.g * 1.5f && p.r > p.b * 1.4f;

    public static string Run()
    {
        var log = new StringBuilder();
        if (!AssetDatabase.IsValidFolder(Dst.TrimEnd('/'))) AssetDatabase.CreateFolder("Assets/_Project/Art/Enemies/Soldier", "Glow");

        var pairs = new List<(string src, string dst)>();
        foreach (var path in Directory.GetFiles(Src, "Soldier_*.png").Select(p => p.Replace('\\', '/')).OrderBy(p => p))
        {
            var tex = new Texture2D(2, 2); tex.LoadImage(File.ReadAllBytes(path));
            int w = tex.width, h = tex.height;
            var px = tex.GetPixels32();
            var o = new Color32[px.Length];
            int core = 0;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int i = y * w + x;
                    if (IsRed(px[i])) { o[i] = Core; core++; continue; }
                    if (px[i].a >= 128) continue;
                    bool edge = (x > 0 && px[i - 1].a >= 128) || (x < w - 1 && px[i + 1].a >= 128)
                                || (y > 0 && px[i - w].a >= 128) || (y < h - 1 && px[i + w].a >= 128);
                    if (edge) o[i] = Rim;
                }
            var outTex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            outTex.SetPixels32(o); outTex.Apply();
            string dst = Dst + Path.GetFileNameWithoutExtension(path) + "_Glow.png";
            File.WriteAllBytes(dst, outTex.EncodeToPNG());
            Object.DestroyImmediate(tex); Object.DestroyImmediate(outTex);
            pairs.Add((path, dst));
            log.AppendLine($"{Path.GetFileName(dst)}: {core} piksel menyala");
        }
        AssetDatabase.Refresh();

        // Impor sama dengan frame asal (PPU 32, Point, tanpa kompresi, pivot sama) agar glow pas di atas sprite.
        foreach (var (src, dst) in pairs)
        {
            var si = (TextureImporter)AssetImporter.GetAtPath(src);
            var di = (TextureImporter)AssetImporter.GetAtPath(dst);
            var settings = new TextureImporterSettings();
            si.ReadTextureSettings(settings);
            di.SetTextureSettings(settings);
            di.textureType = TextureImporterType.Sprite;
            di.spriteImportMode = SpriteImportMode.Single;
            di.textureCompression = TextureImporterCompression.Uncompressed;
            di.filterMode = FilterMode.Point;
            di.mipmapEnabled = false;
            di.SaveAndReimport();
        }

        var frames = pairs.Select(p => AssetDatabase.LoadAssetAtPath<Sprite>(p.src)).ToArray();
        var glows = pairs.Select(p => AssetDatabase.LoadAssetAtPath<Sprite>(p.dst)).ToArray();
        for (int i = 0; i < frames.Length; i++)
            if (frames[i].pivot != glows[i].pivot) log.AppendLine($"PERINGATAN pivot beda: {frames[i].name}");

        var unlitGuid = AssetDatabase.FindAssets("Sprite-Unlit-Default t:Material").FirstOrDefault();
        var unlit = unlitGuid != null ? AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(unlitGuid)) : null;

        var root = PrefabUtility.LoadPrefabContents(PrefabPath);
        var soldier = root.GetComponent<Soldier>();
        var visual = root.transform.Find("Visual");
        var sr = visual.GetComponent<SpriteRenderer>();
        var glowTf = visual.Find("Glow");
        if (glowTf == null) { glowTf = new GameObject("Glow").transform; glowTf.SetParent(visual, false); }
        glowTf.gameObject.layer = visual.gameObject.layer;
        var gsr = glowTf.GetComponent<SpriteRenderer>();
        if (gsr == null) gsr = glowTf.gameObject.AddComponent<SpriteRenderer>();
        gsr.sortingLayerID = sr.sortingLayerID;
        gsr.sortingOrder = sr.sortingOrder + 1;
        if (unlit != null) gsr.sharedMaterial = unlit;
        gsr.sprite = glows.FirstOrDefault(g => g.name == sr.sprite.name + "_Glow");

        var sg = root.GetComponent<SpriteGlow>();
        if (sg == null) sg = root.AddComponent<SpriteGlow>();
        var so = new SerializedObject(sg);
        so.FindProperty("source").objectReferenceValue = sr;
        so.FindProperty("glow").objectReferenceValue = gsr;
        var f = so.FindProperty("frames"); f.arraySize = frames.Length;
        var g2 = so.FindProperty("glowFrames"); g2.arraySize = glows.Length;
        for (int i = 0; i < frames.Length; i++)
        {
            f.GetArrayElementAtIndex(i).objectReferenceValue = frames[i];
            g2.GetArrayElementAtIndex(i).objectReferenceValue = glows[i];
        }
        so.ApplyModifiedPropertiesWithoutUndo();

        var ss = new SerializedObject(soldier);
        ss.FindProperty("glow").objectReferenceValue = sg;
        ss.FindProperty("bodyTint").colorValue = new Color(0.92f, 0.92f, 1f); // revisi: 0.62 terlalu gelap, detail hilang (BuildSoldierLight)
        ss.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        PrefabUtility.UnloadPrefabContents(root);
        log.AppendLine($"Prefab Soldier: Glow ({frames.Length} frame, material {(unlit != null ? unlit.name : "default")}), bodyTint 0.92/0.92/1");
        return log.ToString();
    }
}
