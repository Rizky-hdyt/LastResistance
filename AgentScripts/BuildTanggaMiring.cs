using System.Linq;
using System.Text;
using LastResistance.Level;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// 14 Desember 2026 (laporan tim: tangga miring tidak bisa langsung dinaiki, sebagian langsung jatuh).
// Anak tangga satu arah setinggi 1 tile (harus dilompati satu per satu) diganti lereng satu arah yang bisa dijalani (StairSlope).
// Tangga ruang rahasia Pabrik (naik ke kiri) juga salah pasang: semua anak tangganya bertumpuk di ujung atas.
// Lereng mulai 1 tile di atas lantai agar lantai di bawah tangga tetap bisa dilewati; W di kaki tangga langsung naik ke lereng.
// Koordinat dari data map (px gambar, y ke bawah): Lab collision.json tangga_miring, Pabrik level_pabrik.json objek "stairs".
// Builder map (BuildUjiMap, BuildRuangRahasia) membuat lereng yang sama saat dijalankan ulang. Bisa dijalankan ulang.
public static class BuildTanggaMiring
{
    public static string Run()
    {
        var log = new StringBuilder();
        // (scene, nama tangga di data, titik kiri-bawah seksi, tinggi seksi px, kaki x/y px, atas x/y px)
        var list = new (string scene, string name, Vector2 origin, float h, float x0, float y0, float x1, float y1)[]
        {
            ("Level2_Factory", "tangga_besi_S", Vector2.zero, 360f, 1550f, 318f, 1630f, 238f),
            ("Level2_Factory", "rr_tangga_besi_1", new Vector2(200f, 0f), 540f, 352f, 332f, 208f, 188f),
            ("Level3_ContaminatedZone", "tangga_besi", Vector2.zero, 540f, 2304f, 480f, 2512f, 272f),
        };
        foreach (var group in list.GroupBy(l => l.scene))
        {
            var scene = EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{group.Key}.unity", OpenSceneMode.Single);
            foreach (var t in group)
            {
                var steps = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include)
                    .Where(x => System.Text.RegularExpressions.Regex.IsMatch(x.name, "^SatuArah_" + t.name + @"_anak\d+$")).ToList();
                var old = Object.FindObjectsByType<StairSlope>(FindObjectsInactive.Include).Where(s => s.name == "TanggaMiring_" + t.name).ToList();
                Transform parent = steps.Count > 0 ? steps[0].parent : old.Count > 0 ? old[0].transform.parent : null;
                if (parent == null) { log.AppendLine($"! {group.Key} {t.name}: tidak ditemukan"); continue; }
                foreach (var s in steps) Object.DestroyImmediate(s.gameObject);
                foreach (var s in old) Object.DestroyImmediate(s.gameObject);
                Vector2 W(float x, float y) => new Vector2(t.origin.x + x / 32f, t.origin.y + (t.h - y) / 32f);
                var slope = MakeSlope(parent, t.name, W(t.x0, t.y0), W(t.x1, t.y1));
                log.AppendLine($"{group.Key} {t.name}: {steps.Count} anak tangga diganti lereng {slope.Foot}→{slope.Top}, mulai {slope.Start}");
            }
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
        return log.ToString();
    }

    /// <summary>Lereng satu arah dari kaki ke puncak tangga (dunia), dimulai 1 tile di atas lantai, ditambah 0,4 tile datar di puncak.</summary>
    internal static StairSlope MakeSlope(Transform parent, string name, Vector2 foot, Vector2 top)
    {
        var go = new GameObject("TanggaMiring_" + name) { layer = 6 };
        go.transform.SetParent(parent, false);
        go.transform.position = Vector3.zero;
        float rise = top.y - foot.y;
        var start = Vector2.Lerp(foot, top, Mathf.Clamp01(1f / Mathf.Max(rise, 1f)));
        int dir = top.x >= foot.x ? 1 : -1;
        var edge = go.AddComponent<EdgeCollider2D>();
        Vector2 o = go.transform.position;
        edge.points = new[] { start - o, top - o, top + new Vector2(dir * 0.4f, 0f) - o };
        edge.usedByEffector = true;
        var eff = go.AddComponent<PlatformEffector2D>(); eff.useOneWay = true; eff.surfaceArc = 160f;
        var st = go.AddComponent<StairSlope>();
        var so = new SerializedObject(st);
        so.FindProperty("foot").vector2Value = foot;
        so.FindProperty("start").vector2Value = start;
        so.FindProperty("top").vector2Value = top;
        so.ApplyModifiedPropertiesWithoutUndo();
        return st;
    }
}
