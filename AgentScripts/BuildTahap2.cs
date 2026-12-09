using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Enemies;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

// Tahap 2 revisi GDD 9 Desember 2026: musuh memakai sprite craftpix.
// 1. Impor sheet zombie (frame 96×96) dan Soldier (frame 128×128). Pivot = kaki, dihitung per sheet dari kepala (sama
//    dengan BuildRaiderRex). Efek Explosion dan Smoke belum diimpor (dipakai saat granat Soldier dibuat).
// 2. Mutant → Zombie Man: prefab dan data dipindah (GUID tetap), animasi baru, collider setinggi 2 tile, tidak mengamuk.
// 3. Soldier dasar memakai Soldier_1: animasi baru, ujung laras dari sprite Shot_1, lapisan glow lama dilepas.
// 4. Objek Mutant di scene Ruined City diberi nama ZombieMan.
public static class BuildTahap2
{
    const string Root = "Assets/_Project";
    const string ZombieArt = Root + "/Art/Enemies/Zombies/";
    const string SoldierArt = Root + "/Art/Enemies/Soldiers/";
    const string Scene = Root + "/Scenes/Level1_RuinedCity.unity";

    // ---------- Impor (sama dengan BuildRaiderRex, ukuran frame sebagai parameter) ----------

    static Texture2D Load(string path) { var t = new Texture2D(2, 2); t.LoadImage(File.ReadAllBytes(path)); return t; }

    static (int x, int y) FootPivot(Texture2D tex, int frame)
    {
        int bottom = -1;
        for (int y = 0; y < frame && bottom < 0; y++)
            for (int x = 0; x < frame; x++) if (tex.GetPixel(x, y).a > 0.5f) { bottom = y; break; }
        int sum = 0, n = 0;
        for (int y = bottom; y < bottom + 6; y++)
            for (int x = 0; x < frame; x++) if (tex.GetPixel(x, y).a > 0.5f) { sum += x; n++; }
        return (Mathf.RoundToInt(sum / (float)Mathf.Max(1, n)), Mathf.Max(0, bottom));
    }

    static float HeadX(Texture2D tex, int frame)
    {
        int top = -1;
        for (int y = frame - 1; y >= 0 && top < 0; y--)
            for (int x = 0; x < frame; x++) if (tex.GetPixel(x, y).a > 0.5f) { top = y; break; }
        int sum = 0, n = 0;
        for (int y = top; y > top - 6 && y >= 0; y--)
            for (int x = 0; x < frame; x++) if (tex.GetPixel(x, y).a > 0.5f) { sum += x; n++; }
        return sum / (float)Mathf.Max(1, n);
    }

    static (int x, int y) SheetPivot(string path, string idlePath, int frame)
    {
        var idle = Load(idlePath); var tex = Load(path);
        var foot = FootPivot(idle, frame);
        float headToFoot = foot.x - HeadX(idle, frame);
        var r = (Mathf.RoundToInt(HeadX(tex, frame) + headToFoot), FootPivot(tex, frame).y);
        Object.DestroyImmediate(idle); Object.DestroyImmediate(tex);
        return r;
    }

    static void ImportSheet(string path, string prefix, (int x, int y) pivot, int frame)
    {
        var tex = Load(path); int frames = tex.width / frame; Object.DestroyImmediate(tex);
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Multiple;
        ti.spritePixelsPerUnit = 32;
        ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        var pv = new Vector2(pivot.x / (float)frame, pivot.y / (float)frame);
        var metas = new SpriteMetaData[frames];
        for (int i = 0; i < frames; i++)
            metas[i] = new SpriteMetaData { name = $"{prefix}_{i}", rect = new Rect(i * frame, 0, frame, frame), alignment = (int)SpriteAlignment.Custom, pivot = pv };
#pragma warning disable 618
        ti.spritesheet = metas;
#pragma warning restore 618
        ti.SaveAndReimport();
    }

    static string ImportFolder(string dir, string prefix, int frame, params string[] skip)
    {
        var parts = new List<string>();
        string idle = dir + "/Idle.png";
        foreach (var png in Directory.GetFiles(dir, "*.png"))
        {
            string name = Path.GetFileNameWithoutExtension(png);
            if (skip.Contains(name)) continue;
            string p = png.Replace('\\', '/');
            var pivot = SheetPivot(p, idle, frame);
            ImportSheet(p, $"{prefix}_{name}", pivot, frame);
            parts.Add($"{name} ({pivot.x},{pivot.y})");
        }
        return $"{prefix}: " + string.Join(", ", parts);
    }

    static Sprite Frm(string path, string spriteName) =>
        AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().First(s => s.name == spriteName);

    // ---------- Animasi ----------

    static AnimatorController MakeController(string dir, string name, string sheetDir, string prefix,
        (string state, string sheet, int[] f, float fps, bool loop)[] clips)
    {
        if (!AssetDatabase.IsValidFolder(dir))
        {
            var parent = Path.GetDirectoryName(dir).Replace('\\', '/');
            AssetDatabase.CreateFolder(parent, Path.GetFileName(dir));
        }
        string ctrlPath = $"{dir}/{name}.controller";
        AssetDatabase.DeleteAsset(ctrlPath);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
        var sm = ctrl.layers[0].stateMachine;
        foreach (var (state, sheet, f, fps, loop) in clips)
        {
            string clipPath = $"{dir}/{name}_{state}.anim";
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
            if (clip == null) { clip = new AnimationClip(); AssetDatabase.CreateAsset(clip, clipPath); }
            clip.frameRate = fps;
            var keys = new ObjectReferenceKeyframe[f.Length + 1];
            string sheetPath = $"{sheetDir}/{sheet}.png";
            for (int i = 0; i <= f.Length; i++)
                keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = Frm(sheetPath, $"{prefix}_{sheet}_{f[Mathf.Min(i, f.Length - 1)]}") };
            clip.ClearCurves();
            AnimationUtility.SetObjectReferenceCurve(clip, EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite"), keys);
            var st = AnimationUtility.GetAnimationClipSettings(clip); st.loopTime = loop; AnimationUtility.SetAnimationClipSettings(clip, st);
            EditorUtility.SetDirty(clip);
            var s = sm.AddState(state); s.motion = clip;
            if (state == "Idle") sm.defaultState = s;
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(ctrlPath, ImportAssetOptions.ForceUpdate);
        return AssetDatabase.LoadAssetAtPath<AnimatorController>(ctrlPath);
    }

    static int[] R(int n) => Enumerable.Range(0, n).ToArray();

    static void SetBox(BoxCollider2D b, Vector2 size, Vector2 offset) { b.size = size; b.offset = offset; }

    // Ujung laras: piksel paling kanan pada frame 0 sheet tembak, dalam tile dari pivot (menghadap kanan).
    static Vector2 Muzzle(string shotPath, string idlePath, int frame)
    {
        var pivot = SheetPivot(shotPath, idlePath, frame);
        var tex = Load(shotPath);
        int bx = -1, by = 0;
        for (int x = frame - 1; x >= 0 && bx < 0; x--)
            for (int y = 0; y < frame; y++) if (tex.GetPixel(x, y).a > 0.5f) { bx = x; by = y; break; }
        Object.DestroyImmediate(tex);
        return new Vector2((bx + 1 - pivot.x) / 32f, (by + 0.5f - pivot.y) / 32f);
    }

    public static string Run()
    {
        var log = new StringBuilder();
        AssetDatabase.Refresh();

        // 1. Impor.
        foreach (var z in new[] { "Zombie Man", "Zombie Woman", "Wild Zombie" })
            log.AppendLine(ImportFolder(ZombieArt + z, z.Replace(" ", ""), 96));
        foreach (var s in new[] { "Soldier_1", "Soldier_2", "Soldier_3" })
            log.AppendLine(ImportFolder(SoldierArt + s, s, 128, "Explosion", "Smoke"));

        // 2. Zombie Man. Kecepatan: idle 6, jalan 10 (3 tile/detik), tanda = ancang-ancang Attack_1 frame 0–1 selama
        //    telegraphTime, terjangan = frame 2–4 selama lungeDuration, mati 5 frame.
        string prefabPath = Root + "/Prefabs/Enemies/Zombie_Man.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) == null)
            log.AppendLine("Pindah prefab: " + (AssetDatabase.MoveAsset(Root + "/Prefabs/Enemies/Mutant.prefab", prefabPath) is var e1 && e1 == "" ? "ok" : e1));
        string dataPath = Root + "/Data/Enemy_ZombieMan.asset";
        if (AssetDatabase.LoadAssetAtPath<ZombieData>(dataPath) == null)
            log.AppendLine("Pindah data: " + (AssetDatabase.MoveAsset(Root + "/Data/Enemy_Mutant.asset", dataPath) is var e2 && e2 == "" ? "ok" : e2));
        var zd = AssetDatabase.LoadAssetAtPath<ZombieData>(dataPath);
        zd.canRage = false;   // GDD 5.1: hanya Wild Zombie yang mengamuk
        zd.hpMultiplier = 1.5f;
        EditorUtility.SetDirty(zd);

        string zdir = ZombieArt + "Zombie Man";
        var zctrl = MakeController(Root + "/Animations/Zombie", "ZombieMan", zdir, "ZombieMan", new[]
        {
            ("Idle", "Idle", R(8), 6f, true),
            ("Walk", "Walk", R(8), 10f, true),
            ("Telegraph", "Attack_1", new[] { 0, 1 }, 2f / zd.telegraphTime, false),
            ("Lunge", "Attack_1", new[] { 2, 3, 4 }, 3f / zd.lungeDuration, false),
            ("Death", "Dead", R(5), 10f, false),
        });
        var zroot = PrefabUtility.LoadPrefabContents(prefabPath);
        zroot.name = "Zombie_Man";
        var zvis = zroot.transform.Find("Visual");
        zvis.localScale = Vector3.one; zvis.localPosition = Vector3.zero;
        zvis.GetComponent<SpriteRenderer>().sprite = Frm(zdir + "/Idle.png", "ZombieMan_Idle_0");
        zvis.GetComponent<Animator>().runtimeAnimatorController = zctrl;
        var zboxes = zroot.GetComponents<BoxCollider2D>();
        SetBox(zboxes.First(b => !b.isTrigger), new Vector2(0.8f, 1.9f), new Vector2(0f, 0.97f)); // tinggi 2 tile (GDD 7.2)
        SetBox(zboxes.First(b => b.isTrigger), new Vector2(0.7f, 1.8f), new Vector2(0f, 0.92f));
        PrefabUtility.SaveAsPrefabAsset(zroot, prefabPath);
        PrefabUtility.UnloadPrefabContents(zroot);
        log.AppendLine("Zombie_Man: animasi Idle, Walk, Telegraph, Lunge, Death; collider 0,8×1,9");

        // 3. Soldier dasar = Soldier_1. Siaga dan membidik memakai Shot_1 frame 0 (senapan lurus), tembak frame 1–3 selama
        //    shootPoseTime, radio = Recharge frame 2–4 (tangan di dekat telinga), mati 4 frame.
        string sdir = SoldierArt + "Soldier_1";
        var sdata = AssetDatabase.LoadAssetAtPath<SoldierData>(Root + "/Data/Enemy_Soldier_RuinedCity.asset");
        var sctrl = MakeController(Root + "/Animations/Soldier/Craftpix", "Soldier1", sdir, "Soldier_1", new[]
        {
            ("Idle", "Idle", R(7), 6f, true),
            ("Walk", "Walk", R(7), 8f, true),
            ("Alert", "Shot_1", new[] { 0 }, 1f, true),
            ("Aim", "Shot_1", new[] { 0 }, 1f, true),
            ("Shoot", "Shot_1", new[] { 1, 2, 3 }, 3f / sdata.shootPoseTime, false),
            ("Hurt", "Hurt", R(3), 15f, false),
            ("Radio", "Recharge", new[] { 2, 3, 4, 3 }, 4f, true),
            ("Death", "Dead", R(4), 10f, false),
        });
        var smuzzle = Muzzle(sdir + "/Shot_1.png", sdir + "/Idle.png", 128);
        string spath = Root + "/Prefabs/Enemies/Soldier.prefab";
        var sroot = PrefabUtility.LoadPrefabContents(spath);
        var svis = sroot.transform.Find("Visual");
        svis.GetComponent<SpriteRenderer>().sprite = Frm(sdir + "/Idle.png", "Soldier_1_Idle_0");
        svis.GetComponent<Animator>().runtimeAnimatorController = sctrl;
        var muzzle = sroot.GetComponentsInChildren<Transform>(true).First(t => t.name == "Muzzle");
        muzzle.localPosition = new Vector3(smuzzle.x, smuzzle.y, 0f);
        // Lapisan glow lama dibuat untuk sprite lama, jadi dilepas. Warna badan tidak digelapkan lagi.
        var so = new SerializedObject(sroot.GetComponent<Soldier>());
        so.FindProperty("glow").objectReferenceValue = null;
        so.FindProperty("bodyTint").colorValue = Color.white;
        so.ApplyModifiedPropertiesWithoutUndo();
        var sg = sroot.GetComponent<SpriteGlow>(); if (sg != null) Object.DestroyImmediate(sg);
        var glowChild = sroot.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Glow");
        if (glowChild != null) Object.DestroyImmediate(glowChild.gameObject);
        PrefabUtility.SaveAsPrefabAsset(sroot, spath);
        PrefabUtility.UnloadPrefabContents(sroot);
        log.AppendLine($"Soldier: Soldier_1, ujung laras ({smuzzle.x:0.###}, {smuzzle.y:0.###}) tile dari kaki, glow dilepas");

        // 4. Nama objek di scene.
        var scene = EditorSceneManager.OpenScene(Scene, OpenSceneMode.Single);
        int renamed = 0;
        foreach (var t in scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)))
            if (t.name.StartsWith("Mutant") && t.GetComponent<Zombie>() != null) { t.name = "ZombieMan" + t.name.Substring(6); renamed++; }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.AppendLine($"Objek scene diganti nama: {renamed}");
        AssetDatabase.SaveAssets();
        return log.ToString();
    }
}
