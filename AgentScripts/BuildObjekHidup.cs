using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Level;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Objek hidup map revisi 5 (Assets/map_revisi_rex64_revisi5.zip, 14 Desember 2026): api, jendela berapi, cairan beracun,
// tetesan, aliran lendir, dan busur listrik sekarang objek animasi 8 frame (bagian statisnya sudah dihapus dari layer map).
// Frame disalin dari _TinjauMap/map_revisi5 ke Art/Environment/Maps/<map>/ObjekHidup/<lingkup>, lalu dipasang di Level 1–3
// menurut objek_hidup.json (posisi px gambar, pivot kiri-bawah). Cahaya api/listrik = sprite cahaya dengan GlowFlicker.
// Bahaya cairan sudah dibuat dari collision.json, jadi objek ini hanya tampilan. Jalankan sesudah BuildDuaMusuhRifle.
// Bisa dijalankan ulang (objek lama dibuang dulu).
public static class BuildObjekHidup
{
    const string Src = "_TinjauMap/map_revisi5/map_revisi_rex64/";
    const string Maps = "Assets/_Project/Art/Environment/Maps/";
    const float Ppu = 32f;
    // Cahaya semi-transparan tampil lebih terang di ruang warna Linear proyek, jadi alpha dasarnya diturunkan (usulan tampilan).
    const float GlowAlpha = 0.7f;

    // (scene, folder sumber, folder tujuan, akar seksi di scene, titik kiri-bawah seksi di dunia, tinggi seksi px)
    static readonly (string scene, string src, string dst, string parent, Vector2 origin, float height)[] Sets =
    {
        ("Level1_RuinedCity", "kota_apokaliptik_REX64/objek_hidup", "Kota/ObjekHidup/Level", "Map/Kota", Vector2.zero, 540f),
        ("Level2_Factory", "pabrik_terbengkalai_REX64/objek_hidup/koridor", "Pabrik/ObjekHidup/Koridor", "Map/Pabrik_Koridor", Vector2.zero, 360f),
        ("Level2_Factory", "pabrik_terbengkalai_REX64/objek_hidup/arena", "Pabrik/ObjekHidup/Arena", "Map/Pabrik_ArenaBoss", new Vector2(60f, 0f), 540f),
        ("Level2_Factory", "pabrik_terbengkalai_REX64/objek_hidup/ruang_rahasia", "Pabrik/ObjekHidup/RuangRahasia", "SM", new Vector2(200f, 0f), 540f),
        ("Level3_ContaminatedZone", "lab_terbengkalai_REX64/6_objek_hidup/level", "Lab/ObjekHidup/Level", "Map/Lab", Vector2.zero, 540f),
        ("Level3_ContaminatedZone", "lab_terbengkalai_REX64/6_objek_hidup/ruang_boss", "Lab/ObjekHidup/RuangBoss", "Map/Lab_RuangBoss", new Vector2(100f, 0f), 540f),
        ("Level3_ContaminatedZone", "lab_terbengkalai_REX64/6_objek_hidup/ruang_rahasia", "Lab/ObjekHidup/RuangRahasia", "SM", new Vector2(200f, 0f), 540f),
    };

    public static string Run()
    {
        var log = new StringBuilder();
        // 1. Salin frame dan cahaya, lalu impor sebagai sprite (PPU 32, Point, pivot kiri-bawah).
        var copied = new List<string>();
        foreach (var set in Sets)
        {
            Directory.CreateDirectory(Maps + set.dst);
            foreach (var f in Directory.GetFiles(Src + set.src, "*.png"))
            {
                string n = Path.GetFileName(f);
                if (!System.Text.RegularExpressions.Regex.IsMatch(n, @"_0[0-7]\.png$")) continue;
                if (n.StartsWith("cahaya_") && !n.EndsWith("_00.png")) continue;
                string dst = Maps + set.dst + "/" + n;
                File.Copy(f, dst, true);
                copied.Add(dst);
            }
        }
        AssetDatabase.Refresh();
        foreach (var p in copied)
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(p);
            ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = Ppu; ti.filterMode = FilterMode.Point; ti.mipmapEnabled = false;
            ti.textureCompression = TextureImporterCompression.Uncompressed; ti.alphaIsTransparency = true; ti.wrapMode = TextureWrapMode.Clamp;
            var st = new TextureImporterSettings(); ti.ReadTextureSettings(st);
            st.spriteAlignment = (int)SpriteAlignment.BottomLeft; st.spriteMeshType = SpriteMeshType.FullRect;
            ti.SetTextureSettings(st); ti.SaveAndReimport();
        }
        log.AppendLine($"{copied.Count} gambar objek hidup diimpor");

        // 2. Pasang di scene.
        foreach (var group in Sets.GroupBy(s => s.scene))
        {
            var scene = EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{group.Key}.unity", OpenSceneMode.Single);
            foreach (var set in group)
            {
                // "SM" = ruang rahasia di dalam objek Secret Mission (Level/SM_*/RuangRahasia).
                var parent = set.parent == "SM"
                    ? GameObject.Find("Level").transform.Cast<Transform>().Where(t => t.name.StartsWith("SM_")).Select(t => t.Find("RuangRahasia")).FirstOrDefault(t => t != null)
                    : GameObject.Find(set.parent)?.transform;
                if (parent == null) { log.AppendLine($"! {group.Key}: {set.parent} tidak ada"); continue; }
                var old = parent.Find("ObjekHidup");
                if (old != null) Object.DestroyImmediate(old.gameObject);
                var root = new GameObject("ObjekHidup").transform;
                root.SetParent(parent, false);
                root.position = Vector3.zero;
                int baseOrder = BaseOrder(parent);
                var json = JObject.Parse(File.ReadAllText(Src + set.src + "/objek_hidup.json"));
                int n = 0;
                foreach (var o in json["objek"])
                {
                    string file = (string)o["file"];
                    var frames = Enumerable.Range(0, (int)o["frame"])
                        .Select(i => AssetDatabase.LoadAssetAtPath<Sprite>($"{Maps}{set.dst}/{file}_{i:00}.png")).ToArray();
                    if (frames.Any(f => f == null)) { log.AppendLine($"! {file}: frame tidak lengkap"); continue; }
                    int order = baseOrder + (int)o["urutan"];
                    var go = new GameObject((string)o["nama"]);
                    go.transform.SetParent(root, false);
                    go.transform.position = World(set, (float)o["x"], (float)o["y"], (float)o["h"]);
                    var sr = go.AddComponent<SpriteRenderer>(); sr.sprite = frames[0]; sr.sortingOrder = order;
                    var seq = go.AddComponent<SpriteSequence>();
                    var so = new SerializedObject(seq);
                    so.FindProperty("target").objectReferenceValue = sr;
                    var fp = so.FindProperty("frames"); fp.arraySize = frames.Length;
                    for (int i = 0; i < frames.Length; i++) fp.GetArrayElementAtIndex(i).objectReferenceValue = frames[i];
                    so.FindProperty("fps").floatValue = (float)o["fps"];
                    so.FindProperty("loop").boolValue = true;
                    so.ApplyModifiedPropertiesWithoutUndo();

                    var glow = o["cahaya"];
                    if (glow != null && glow.Type == JTokenType.Object)
                    {
                        var gs = AssetDatabase.LoadAssetAtPath<Sprite>($"{Maps}{set.dst}/{(string)glow["file"]}_00.png");
                        if (gs != null)
                        {
                            var g = new GameObject("Cahaya");
                            g.transform.SetParent(go.transform, false);
                            g.transform.position = World(set, (float)glow["x"], (float)glow["y"], (float)glow["h"]);
                            var gsr = g.AddComponent<SpriteRenderer>(); gsr.sprite = gs; gsr.sortingOrder = order - 1;
                            gsr.color = new Color(1f, 1f, 1f, GlowAlpha);
                            var fl = g.AddComponent<GlowFlicker>();
                            var fso = new SerializedObject(fl);
                            fso.FindProperty("amount").floatValue = (float)glow["kedip"];
                            fso.ApplyModifiedPropertiesWithoutUndo();
                        }
                    }
                    n++;
                }
                log.AppendLine($"{group.Key} {set.parent}: {n} objek hidup (urutan dasar {baseOrder})");
            }
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
        return log.ToString();
    }

    static Vector3 World((string scene, string src, string dst, string parent, Vector2 origin, float height) set, float x, float y, float h) =>
        new Vector3(set.origin.x + x / Ppu, set.origin.y + (set.height - (y + h)) / Ppu, 0f);

    /// <summary>Urutan gambar lapisan utama seksi (platform/level), objek hidup tampil tepat di atasnya.</summary>
    static int BaseOrder(Transform section)
    {
        var main = section.GetComponentsInChildren<SpriteRenderer>(true)
            .Where(r => r.sprite != null && (r.sprite.name.Contains("platform") || r.sprite.name.Contains("level_main") || r.sprite.name.Contains("1_main")))
            .OrderByDescending(r => r.sortingOrder).FirstOrDefault();
        return main != null ? main.sortingOrder : -20;
    }
}
