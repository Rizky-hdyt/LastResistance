using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Bosses;
using LastResistance.Enemies;
using LastResistance.Level;
using LastResistance.Player;
using LastResistance.Weapons;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

// Uji Play mode revisi 13 Desember 2026 malam: rifle Rex (1 peluru, otomatis), isi level (2 jenis musuh, tanpa NPC dan mekanisme
// pintu lama), pintu keluar Level 2/3. Argumen: rifle | level
public static class UjiRifleDuaMusuh
{
    static async Task Wait(float s) { float end = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < end) await Task.Yield(); }

    public static async Task<string> Run(string test)
    {
        var log = new StringBuilder();
        EditorApplication.isPaused = false;
        if (test == "rifle")
        {
            SceneManager.LoadScene("Level1_RuinedCity"); await Wait(5f);
            var player = Object.FindAnyObjectByType<PlayerMovement>();
            foreach (var mb in Object.FindObjectsByType<MonoBehaviour>())
                if (mb is Zombie || mb is Soldier || mb is FallingDebris) mb.gameObject.SetActive(false);
            var w = player.GetComponent<PlayerWeapons>();
            var slot = w.ActiveRanged;
            log.AppendLine($"Senjata aktif: {slot?.data.name} ({slot?.data.weaponName}), isi {slot?.ammoInMagazine}/{slot?.data.magazineSize}, " +
                           $"cadangan {w.GetReserve(slot.data.ammoType)}, otomatis {slot?.data.automatic}");
            player.Teleport(new Vector2(29f, 2.9f)); await Wait(1f);
            var mouse = InputSystem.GetDevice<Mouse>();
            var cam = Camera.main;
            foreach (var (name, off, hold) in new[] { ("kursor kanan, tahan 0,6 s", new Vector2(6f, 1f), 0.6f), ("kursor atas, klik", new Vector2(0.2f, 6f), 0.1f),
                                                      ("kursor serong atas kiri, klik", new Vector2(-4f, 4f), 0.1f) })
            {
                Vector2 screen = cam.WorldToScreenPoint((Vector2)player.transform.position + off);
                InputSystem.QueueStateEvent(mouse, new MouseState { position = screen });
                await Wait(0.15f);
                var before = Object.FindObjectsByType<Projectile>().ToList();
                int mag0 = w.ActiveRanged.ammoInMagazine;
                var seen = new System.Collections.Generic.List<Projectile>(); var angles = new System.Collections.Generic.List<string>();
                InputSystem.QueueStateEvent(mouse, new MouseState { position = screen, buttons = 1 });
                float end = Time.realtimeSinceStartup + hold;
                while (Time.realtimeSinceStartup < end)
                {
                    foreach (var pr in Object.FindObjectsByType<Projectile>()) if (!before.Contains(pr) && !seen.Contains(pr)) { seen.Add(pr); var v = (Vector2)pr.transform.right; angles.Add($"{Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg:0}°"); }
                    await Task.Yield();
                }
                InputSystem.QueueStateEvent(mouse, new MouseState { position = screen });
                int mag1 = w.ActiveRanged.ammoInMagazine;
                string dirs = string.Join(" ", angles);
                log.AppendLine($"{name}: {seen.Count} peluru {dirs}, magazine {mag0}→{mag1}");
                await Wait(0.6f);
            }
            return log.ToString();
        }

        foreach (var scene in new[] { "Level1_RuinedCity", "Level2_Factory", "Level3_ContaminatedZone", "Final_CoreFacility" })
        {
            SceneManager.LoadScene(scene); await Wait(2.5f);
            var zombies = Object.FindObjectsByType<Zombie>(FindObjectsInactive.Include);
            var soldiers = Object.FindObjectsByType<Soldier>(FindObjectsInactive.Include);
            string Data(Object o) { var p = new SerializedObject(o).FindProperty("data"); return p.objectReferenceValue != null ? p.objectReferenceValue.name : "-"; }
            string Ctrl(Component c) { var a = c.GetComponentInChildren<Animator>(true); return a != null && a.runtimeAnimatorController != null ? a.runtimeAnimatorController.name : "-"; }
            log.AppendLine($"== {scene}");
            log.AppendLine("  zombie: " + string.Join(", ", zombies.GroupBy(z => Data(z) + "/" + Ctrl(z)).Select(g => $"{g.Count()}× {g.Key}")));
            log.AppendLine("  soldier: " + string.Join(", ", soldiers.GroupBy(s => Data(s) + "/" + Ctrl(s)).Select(g => $"{g.Count()}× {g.Key}")));
            log.AppendLine($"  NPC {Object.FindObjectsByType<NpcSurvivor>(FindObjectsInactive.Include).Length}, tuas {Object.FindObjectsByType<Lever>(FindObjectsInactive.Include).Length}, " +
                           $"gerbang kunci {Object.FindObjectsByType<KeyGate>(FindObjectsInactive.Include).Length}, kelompok tuas {Object.FindObjectsByType<LeverGroupGate>(FindObjectsInactive.Include).Length}, " +
                           $"gerbang {string.Join("/", Object.FindObjectsByType<ArenaGate>(FindObjectsInactive.Include).Select(g => g.name))}");
            foreach (var e in Object.FindObjectsByType<AreaExit>(FindObjectsInactive.Include))
                log.AppendLine($"  {e.name}: terbuka {new SerializedObject(e).FindProperty("unlocked").boolValue}");
            foreach (var a in Object.FindObjectsByType<BossArena>(FindObjectsInactive.Include))
            {
                var ex = new SerializedObject(a).FindProperty("areaExit").objectReferenceValue;
                log.AppendLine($"  arena {a.name}: pintu keluar area {(ex != null ? ex.name : "-")}");
            }
            // Musuh berdiri di pijakan dan bergerak saat pemain dekat (cek singkat musuh pertama tiap jenis di jalur utama).
            var player = Object.FindAnyObjectByType<PlayerMovement>();
            var z0 = zombies.Where(z => z.transform.position.x < 150f && z.gameObject.activeInHierarchy).OrderBy(z => z.transform.position.x).FirstOrDefault();
            if (z0 != null && scene != "Final_CoreFacility")
            {
                foreach (var s in soldiers) s.gameObject.SetActive(false);
                foreach (var z in zombies) if (z != z0) z.gameObject.SetActive(false);
                Vector2 zp = z0.transform.position;
                player.Teleport(zp + new Vector2(-5f, 1f)); await Wait(1.2f);
                log.AppendLine($"  {z0.name}: dari x {zp.x:0.0} ke x {z0.transform.position.x:0.0} dalam 1,2 s, status {z0.CurrentState}");
            }
            if (scene == "Level1_RuinedCity")
            {
                // Bekas barikade awal (x ~19,6): tidak ada collider padat di setinggi badan pemain.
                var hits = Physics2D.RaycastAll(new Vector2(16f, 2.8f), Vector2.right, 8f).Where(h => !h.collider.isTrigger && h.collider.GetComponentInParent<PlayerMovement>() == null).ToList();
                log.AppendLine("  penghalang x 16–24 setinggi badan: " + (hits.Count == 0 ? "tidak ada" : string.Join(", ", hits.Select(h => $"{h.collider.name}@{h.point.x:0.0}"))));
            }
        }
        return log.ToString();
    }
}
