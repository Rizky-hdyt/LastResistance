using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Bosses;
using LastResistance.Combat;
using LastResistance.Health;
using LastResistance.Level;
using LastResistance.Lives;
using LastResistance.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Uji Play mode boss sprite baru (14 Desember 2026): Satpam Mutan (Level 1) dan Sang Jagal v2 (Level 2).
// Argumen: level 1|2, mode "lawan" (masuk arena, catat serangan 12 detik, lalu jeda untuk tangkapan layar) atau "kalahkan"
// (lanjutkan, habisi boss, cek animasi mati dan pintu keluar area).
public static class UjiBossBaru
{
    static async Task Wait(float s) { float end = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < end) await Task.Yield(); }

    public static async Task<string> Run(string level, string mode)
    {
        var log = new StringBuilder();
        EditorApplication.isPaused = false;
        if (mode == "lawan")
        {
            SceneManager.LoadScene(level == "1" ? "Level1_RuinedCity" : "Level2_Factory"); await Wait(3f);
            foreach (var mb in Object.FindObjectsByType<MonoBehaviour>())
                if (mb is LastResistance.Enemies.Zombie || mb is LastResistance.Enemies.Soldier || mb is FallingDebris) mb.gameObject.SetActive(false);
            var player = Object.FindAnyObjectByType<PlayerMovement>();
            var hp = player.GetComponent<PlayerHealth>();
            var cp = Object.FindObjectsByType<Checkpoint>(FindObjectsInactive.Include).First(c => c.name.Contains("RuangBoss") || c.name.Contains("Arena"));
            player.Teleport((Vector2)cp.transform.position + Vector2.up * 0.5f);
            var boss = (MonoBehaviour)Object.FindObjectsByType<MonoBehaviour>().First(m => m is IArenaBoss);
            var b = (IArenaBoss)boss;
            await Wait(0.5f);
            player.Teleport((Vector2)boss.transform.position + new Vector2(-6f, 0.5f)); // masuk area pemicu arena
            var body = boss.GetComponent<BoxCollider2D>();
            var sr = boss.GetComponentInChildren<SpriteRenderer>();
            log.AppendLine($"{boss.name} ({b.BossName}): HP {b.MaxHP}, badan {body.size} di {(Vector2)boss.transform.position}, sprite {sr.sprite.name} tinggi {sr.bounds.size.y:0.00} unit");
            var actions = new List<string>(); var sprites = new HashSet<string>(); var fx = new HashSet<string>(); int tick = 0;
            float end = Time.realtimeSinceStartup + 16f;
            int lowest = hp.CurrentHP;
            while (Time.realtimeSinceStartup < end)
            {
                string a = Action(boss);
                if (actions.Count == 0 || actions[actions.Count - 1] != a) actions.Add(a);
                sprites.Add(sr.sprite.name.Substring(0, sr.sprite.name.LastIndexOf('_')));
                lowest = Mathf.Min(lowest, hp.CurrentHP);
                if (tick++ % 3 == 0) foreach (var v in Object.FindObjectsByType<BossVfx>()) fx.Add(v.name.Replace("(Clone)", ""));
                if (hp.CurrentHP < 60) hp.Heal(100); // pemain tetap hidup selama uji
                await Task.Yield();
            }
            log.AppendLine("Urutan aksi: " + string.Join(" → ", actions));
            log.AppendLine("Sheet yang tampil: " + string.Join(", ", sprites));
            log.AppendLine("Efek yang muncul: " + string.Join(", ", fx));
            log.AppendLine($"Pemain: HP terendah {lowest}, sekarang {hp.CurrentHP}; boss HP {b.HP}, fase {b.Phase}");
            // Posisikan pemain di depan boss lalu jeda untuk tangkapan layar.
            player.Teleport((Vector2)boss.transform.position + new Vector2(-4f, 0.5f)); await Wait(0.4f);
            EditorApplication.isPaused = true;
            return log.ToString();
        }
        else
        {
            var boss = (MonoBehaviour)Object.FindObjectsByType<MonoBehaviour>().First(m => m is IArenaBoss);
            var b = (IArenaBoss)boss;
            var dmg = (IDamageable)boss;
            var sr = boss.GetComponentInChildren<SpriteRenderer>();
            var hp = Object.FindAnyObjectByType<PlayerHealth>();
            int guard = 0;
            while (!b.IsDefeated && guard++ < 400)
            {
                dmg.TakeHit(20, (Vector2)boss.transform.position + Vector2.left, HitKind.Ranged);
                if (hp.CurrentHP < 60) hp.Heal(100);
                await Wait(0.05f);
            }
            log.AppendLine($"Boss kalah: {b.IsDefeated} setelah {guard} tembakan, fase terakhir {b.Phase}");
            var seen = new List<string>();
            float end = Time.realtimeSinceStartup + 4f;
            while (Time.realtimeSinceStartup < end)
            {
                string n = sr.gameObject.activeInHierarchy && sr.sprite != null ? sr.sprite.name + $" a{sr.color.a:0.0}" : "(hilang)";
                if (seen.Count == 0 || seen[seen.Count - 1] != n) seen.Add(n);
                await Task.Yield();
            }
            log.AppendLine("Frame sesudah kalah: " + string.Join(" → ", seen.Take(14)) + (seen.Count > 14 ? " …" : ""));
            foreach (var e in Object.FindObjectsByType<AreaExit>(FindObjectsInactive.Include))
                log.AppendLine($"  {e.name}: terbuka {new SerializedObject(e).FindProperty("unlocked").boolValue}");
            foreach (var g in Object.FindObjectsByType<ArenaGate>(FindObjectsInactive.Include))
                log.AppendLine($"  gerbang {g.name}: {(g.GetComponent<Collider2D>() != null && g.GetComponent<Collider2D>().enabled ? "menutup" : "terbuka")}");
            return log.ToString();
        }
    }

    static string Action(MonoBehaviour boss) =>
        boss is MutantZombieBoss m ? m.CurrentAction : boss is SangJagalBoss s ? s.CurrentAction : "?";
}
