using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

// Catatan: bagian Secret Mission di skrip ini (Shelter, Hidden Armory, CORE Laboratory) sudah digantikan BuildSecretMissions.cs.
// Perbaikan jangkauan lompat (9 Desember 2026). Puncak lompat pemain tepat 3 tile, jadi platform setinggi 3 tile tidak bisa
// dipijak. GDD 9.1: jalur wajib memakai batas aman, naik paling banyak 2 tile dan celah paling lebar 3 tile. GDD 9.5:
// penghalang arena harus bisa dinaiki. Platform diturunkan beserta benda di atasnya, dan anak tangga ditambah di jalur
// yang naiknya lebih dari 2 tile. Builder level lama masih memakai angka lama: jalankan skrip ini lagi setelah builder.
public static class FixJumpHeights
{
    static StringBuilder log;
    static Tilemap ground;

    public static string Run()
    {
        log = new StringBuilder();
        Fix("Level1_RuinedCity", () =>
        {
            // S3: tangga gedung 2,5 / 5 / 7,5 → 2 / 4 / 6
            Lower("Platform_107_111_y2.5", 2f); Lower("Platform_111_116_y5", 4f); Lower("Platform_116_123_y7.5", 6f);
            // S5: 2,5 / 5 → 2 / 4
            Lower("Platform_214_219_y2.5", 2f); Lower("Platform_219_227_y5", 4f);
            // Shelter B-12: lantai 0 → 2 → 4 → langkan peti 6
            Lower("Platform_438_442_y3", 2f);
            Step("Platform_438_442_y2", 439.5f, 442f, 4f, "AnakTangga_SM_y4");
        });
        Fix("Level2_Factory", () =>
        {
            Lower("Platform_74_87_y3", 2f); Lower("Platform_88_101_y5.5", 4f);
            Lower("Platform_185_191_y3", 2f);
            // Hidden Armory: 0 → 2 → 4 → 6 → (lift 6–10) → 10 → 12 → langkan 13
            Lower("Platform_305_310_y3", 2f);
            Step("Platform_305_310_y2", 308f, 311f, 4f, "AnakTangga_SM_y4");
            Step("Platform_323_333_y10", 330f, 333f, 12f, "AnakTangga_SM_y12");
        });
        Fix("Level3_ContaminatedZone", () =>
        {
            Lower("Platform_70_96_y3", 2f);
            Step("Platform_70_96_y2", 97f, 100f, 2f, "AnakTangga_C2_Langkan"); // langkan Soldier granat setinggi 4 di x 100–105
            Lower("Platform_198_204_y3", 2f);
            Lower("Platform_315_322_y3", 2f); Lower("Platform_331_338_y3", 2f);
        });
        Fix("Final_CoreFacility", () =>
        {
            Lower("Platform_82_96_y3", 2f);          // catwalk fuse K2
            Lower("Platform_151_155_y2.5", 2f);      // pijakan ke langkan keycard K3 (setinggi 4)
            ClearCells(291, 292, 2, 2); ClearCells(311, 312, 2, 2); // penghalang arena 3 → 2 tile (GDD 9.5)
        });
        return log.ToString();
    }

    static void Fix(string scene, System.Action act)
    {
        var s = EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{scene}.unity", OpenSceneMode.Single);
        ground = Object.FindObjectsByType<Tilemap>(FindObjectsInactive.Exclude).First(t => t.name == "Ground");
        log.Append($"{scene}: ");
        act();
        ground.CompressBounds();
        var tcol = ground.GetComponent<TilemapCollider2D>(); tcol.enabled = false; tcol.enabled = true;
        var comp = ground.GetComponent<CompositeCollider2D>(); if (comp != null) comp.GenerateGeometry();
        EditorSceneManager.MarkSceneDirty(s);
        EditorSceneManager.SaveScene(s);
        log.AppendLine();
    }

    static GameObject Find(string name)
    {
        var go = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).Select(t => t.gameObject).FirstOrDefault(g => g.name == name);
        if (go == null) log.Append($"[TIDAK ADA {name}] ");
        return go;
    }

    // Turunkan platform (posisi = ujung kiri, permukaan atas) beserta benda gameplay yang berdiri di atasnya.
    static void Lower(string name, float newTop)
    {
        var p = Find(name); if (p == null) return;
        var col = p.GetComponent<BoxCollider2D>();
        float x0 = p.transform.position.x, x1 = x0 + col.size.x, top = p.transform.position.y, dy = newTop - top;
        var riders = new List<Transform>();
        foreach (var mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include))
        {
            if (mb != null && mb.name.StartsWith("Jendela")) continue; // dekorasi dinding gedung, bukan benda di atas platform
            if (mb == null || mb.GetType().Namespace == null || !mb.GetType().Namespace.StartsWith("LastResistance")) continue;
            var t = mb.transform; var pos = t.position;
            if (t.IsChildOf(p.transform) || pos.x < x0 - 0.2f || pos.x > x1 + 0.2f || pos.y < top - 0.1f || pos.y > top + 2.2f) continue;
            if (!riders.Contains(t)) riders.Add(t);
        }
        riders = riders.Where(t => !riders.Any(o => o != t && t.IsChildOf(o))).ToList();
        p.transform.position += new Vector3(0f, dy, 0f);
        p.name = $"Platform_{x0:0.##}_{x1:0.##}_y{newTop:0.##}";
        foreach (var t in riders) { Undo.RecordObject(t, "lower"); t.position += new Vector3(0f, dy, 0f); EditorUtility.SetDirty(t); }
        log.Append($"{name}→{newTop} (+{string.Join(",", riders.Select(r => r.name))}) ");
    }

    // Anak tangga: platform satu arah baru, memakai sprite dan warna platform contoh.
    static void Step(string templateName, float x0, float x1, float top, string name)
    {
        var tpl = Find(templateName); if (tpl == null) return;
        var old = Find(name); if (old != null && old != tpl) Object.DestroyImmediate(old);
        var srs = tpl.GetComponentsInChildren<SpriteRenderer>();
        var go = new GameObject(name) { layer = tpl.layer };
        go.transform.SetParent(tpl.transform.parent, false);
        go.transform.position = new Vector3(x0, top, 0f);
        int n = Mathf.RoundToInt(x1 - x0);
        float sy = srs[0].transform.localPosition.y;
        for (int i = 0; i < n; i++)
        {
            var src = i == 0 ? srs.First() : i == n - 1 ? srs.Last() : srs[Mathf.Min(1, srs.Length - 1)];
            var t = new GameObject("Tile") { layer = tpl.layer }; t.transform.SetParent(go.transform, false);
            t.transform.localPosition = new Vector3(i + 0.5f, sy, 0f);
            var sr = t.AddComponent<SpriteRenderer>(); sr.sprite = src.sprite; sr.sortingOrder = src.sortingOrder; sr.color = src.color;
        }
        float w = x1 - x0;
        var c = go.AddComponent<BoxCollider2D>(); c.size = new Vector2(w, 0.25f); c.offset = new Vector2(w * 0.5f, -0.125f); c.usedByEffector = true;
        var eff = go.AddComponent<PlatformEffector2D>(); eff.useOneWay = true; eff.surfaceArc = 160f;
        log.Append($"+{name} x{x0}–{x1} y{top} ");
    }

    static void ClearCells(int x0, int x1, int y0, int y1)
    {
        for (int x = x0; x <= x1; x++) for (int y = y0; y <= y1; y++) ground.SetTile(new Vector3Int(x, y, 0), null);
        log.Append($"hapus tile x{x0}–{x1} y{y0}–{y1} ");
    }
}
