using System.Collections.Generic;
using System.Linq;
using System.Text;
using LastResistance.Level;
using LastResistance.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

// Analisis jangkauan lompat: puncak lompat pemain tepat PlayerData.maxJumpHeight (3 tile, GDD 9.1).
// Permukaan yang selisih tingginya dari pijakan terdekat ≥ batas tidak bisa dicapai. Tidak mengubah scene.
public static class ProbeReach
{
    class Surf { public string name; public float x0, x1, topMin, topMax; public bool platform; public float best = 99f; public string from = ""; public bool reached; }

    const float Limit = 2.01f;  // GDD 9.1: batas aman jalur wajib 2 tile (puncak fisik 3,0 tidak bisa dipakai mendarat)
    const float Hard = 9f;
    const float JumpGap = 3f;   // jarak horizontal antar-tepi saat melompat naik
    const float DropGap = 4f;   // jarak horizontal saat turun/lompat datar

    public static string Run(string scenes)
    {
        var sb = new StringBuilder();
        foreach (var s in scenes.Split(','))
        {
            EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{s}.unity", OpenSceneMode.Single);
            sb.Append(Analyze(s));
        }
        return sb.ToString();
    }

    static string Analyze(string scene)
    {
        var surfs = new List<Surf>();
        foreach (var tm in Object.FindObjectsByType<Tilemap>(FindObjectsInactive.Exclude))
        {
            if (tm.gameObject.layer != 6 || tm.GetComponent<TilemapCollider2D>() == null) continue;
            var b = tm.cellBounds;
            for (int y = b.yMin; y < b.yMax; y++)
            {
                int start = int.MinValue;
                for (int x = b.xMin; x <= b.xMax; x++)
                {
                    bool top = x < b.xMax && tm.HasTile(new Vector3Int(x, y, 0)) && !tm.HasTile(new Vector3Int(x, y + 1, 0));
                    if (top && start == int.MinValue) start = x;
                    if (!top && start != int.MinValue)
                    {
                        var w0 = tm.CellToWorld(new Vector3Int(start, y, 0)); var w1 = tm.CellToWorld(new Vector3Int(x, y + 1, 0));
                        surfs.Add(new Surf { name = $"tile x{w0.x:0}–{w1.x:0}", x0 = w0.x, x1 = w1.x, topMin = w1.y, topMax = w1.y });
                        start = int.MinValue;
                    }
                }
            }
        }
        foreach (var col in Object.FindObjectsByType<Collider2D>(FindObjectsInactive.Exclude))
        {
            if (col.gameObject.layer != 6 || col.isTrigger || col is TilemapCollider2D || col is CompositeCollider2D) continue;
            if (col.GetComponentInParent<Tilemap>() != null) continue;
            var bd = col.bounds;
            var sf = new Surf { name = col.name, x0 = bd.min.x, x1 = bd.max.x, topMin = bd.max.y, topMax = bd.max.y, platform = col.GetComponent<PlatformEffector2D>() != null };
            var mp = col.GetComponent<MovingPlatform>();
            if (mp != null)
            {
                var tr = new SerializedObject(mp).FindProperty("travel").vector2Value;
                sf.topMin = Mathf.Min(bd.max.y, bd.max.y + tr.y); sf.topMax = Mathf.Max(bd.max.y, bd.max.y + tr.y);
                sf.x0 = Mathf.Min(bd.min.x, bd.min.x + tr.x); sf.x1 = Mathf.Max(bd.max.x, bd.max.x + tr.x);
                sf.name += " (bergerak)";
            }
            surfs.Add(sf);
        }

        var player = Object.FindAnyObjectByType<PlayerMovement>();
        var pc = player.GetComponent<Collider2D>().bounds;
        var start0 = surfs.Where(s => s.x0 <= pc.center.x && s.x1 >= pc.center.x && s.topMax <= pc.min.y + 0.6f).OrderByDescending(s => s.topMax).FirstOrDefault();
        var startPoints = new List<Surf>();
        if (start0 != null) startPoints.Add(start0);
        // Titik masuk Secret Mission dan respawn dihitung sebagai titik awal juga (pemain dipindah ke sana).
        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Exclude).Where(t => t.name.StartsWith("SecretSpawn") || t.name.StartsWith("Masuk") || t.name.EndsWith("_Entry") || t.name.Contains("SpawnSecret")))
        {
            var p = t.position;
            var s = surfs.Where(q => q.x0 <= p.x && q.x1 >= p.x && q.topMax <= p.y + 0.6f).OrderByDescending(q => q.topMax).FirstOrDefault();
            if (s != null) startPoints.Add(s);
        }
        foreach (var m in Object.FindObjectsByType<SecretMission>(FindObjectsInactive.Exclude))
        {
            var cp = new SerializedObject(m).FindProperty("entryCheckpoint").objectReferenceValue as Component;
            if (cp == null) continue;
            var p = cp.transform.position;
            var s = surfs.Where(q => q.x0 <= p.x + 0.5f && q.x1 >= p.x - 0.5f && q.topMax <= p.y + 0.6f).OrderByDescending(q => q.topMax).FirstOrDefault();
            if (s != null) startPoints.Add(s);
        }

        var queue = new Queue<Surf>();
        foreach (var s in startPoints.Distinct()) { s.reached = true; s.best = 0f; queue.Enqueue(s); }
        while (queue.Count > 0)
        {
            var a = queue.Dequeue();
            foreach (var b in surfs)
            {
                if (b == a) continue;
                float gap = Mathf.Max(0f, Mathf.Max(b.x0 - a.x1, a.x0 - b.x1));
                float rise = b.topMin - a.topMax;
                bool ok = rise <= 0f ? gap <= DropGap : (rise < Limit && gap <= JumpGap);
                if (rise > 0f && gap <= JumpGap && rise < b.best) { b.best = rise; b.from = a.name; }
                if (ok && !b.reached) { b.reached = true; queue.Enqueue(b); }
            }
        }

        var sb = new StringBuilder($"\n== {scene}: {surfs.Count} permukaan, {surfs.Count(s => s.reached)} terjangkau\n");
        foreach (var s in surfs.Where(s => !s.reached).OrderBy(s => s.x0))
            sb.Append($"  TIDAK: {s.name} x {s.x0:0.#}–{s.x1:0.#} atas {s.topMin:0.##}{(s.topMax != s.topMin ? "–" + s.topMax.ToString("0.##") : "")}, naik terendah {s.best:0.##} dari {s.from}\n");
        foreach (var s in surfs.Where(s => s.reached && s.best >= Hard && s.best < Limit).OrderBy(s => s.x0))
            sb.Append($"  SULIT: {s.name} x {s.x0:0.#}–{s.x1:0.#} atas {s.topMin:0.##}, naik {s.best:0.##}\n");
        return sb.ToString();
    }
}
