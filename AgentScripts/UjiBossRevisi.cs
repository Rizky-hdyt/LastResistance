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

// Uji Play mode boss revisi 17 Desember 2026 (Satpam Mutan, Sang Jagal, SUBJECT-07; tinggi 84-85 px).
// Argumen: level 1|2|3, mode:
//  "lawan"    : masuk ruang boss, HP boss diturunkan ke fase 2, catat aksi 20 detik (jalan, serangan khusus, damage),
//               lalu jeda untuk tangkapan layar.
//  "khusus"   : lanjutan "lawan": paksa serangan khusus sampai frame kena, lalu jeda (tangkapan layar efek).
//  "kalahkan" : habisi boss, cek animasi mati, bar HP, dan pintu keluar area.
// Jalankan saat Play mode aktif: unity command script run --file AgentScripts/UjiBossRevisi.cs --entry UjiBossRevisi.Run --args '["3","lawan"]'
public static class UjiBossRevisi
{
    static async Task Wait(float s) { float end = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < end) await Task.Yield(); }

    static readonly string[] Scenes = { "", "Level1_RuinedCity", "Level2_Factory", "Level3_ContaminatedZone" };

    public static async Task<string> Run(string level, string mode)
    {
        var log = new StringBuilder();
        EditorApplication.isPaused = false;
        if (mode == "lawan")
        {
            SceneManager.LoadScene(Scenes[int.Parse(level)]); await Wait(3f);
            foreach (var mb in Object.FindObjectsByType<MonoBehaviour>())
                if (mb is LastResistance.Enemies.Zombie || mb is LastResistance.Enemies.Soldier || mb is FallingDebris) mb.gameObject.SetActive(false);
            var player = Object.FindAnyObjectByType<PlayerMovement>();
            var hp = player.GetComponent<PlayerHealth>();
            var boss = (MonoBehaviour)Object.FindObjectsByType<MonoBehaviour>().First(m => m is IArenaBoss);
            var b = (IArenaBoss)boss;
            var exit = Object.FindObjectsByType<AreaExit>(FindObjectsInactive.Include).First();
            log.AppendLine($"Pintu keluar {exit.name} sebelum bertarung: terbuka {new SerializedObject(exit).FindProperty("unlocked").boolValue}");
            var cp = Object.FindObjectsByType<Checkpoint>(FindObjectsInactive.Include).First(c => c.name.Contains("RuangBoss") || c.name.Contains("Arena"));
            player.Teleport((Vector2)cp.transform.position + Vector2.up * 0.5f);
            await Wait(0.5f);
            player.Teleport((Vector2)boss.transform.position + new Vector2(-6f, 0.5f)); // masuk area pemicu
            await Wait(0.3f);
            var body = boss.GetComponent<BoxCollider2D>();
            var sr = boss.GetComponentInChildren<SpriteRenderer>();
            log.AppendLine($"{boss.name} ({b.BossName}): HP {b.MaxHP}, badan {body.size}, kaki y {boss.transform.position.y:0.00}, " +
                           $"sprite bawah y {sr.bounds.min.y:0.00}, tinggi gambar {sr.bounds.size.y:0.00} unit, menyentuh tanah {body.IsTouchingLayers(1 << 6)}");
            var bar = Object.FindAnyObjectByType<LastResistance.UI.BossHealthBar>(FindObjectsInactive.Include);
            log.AppendLine($"Bar HP boss: {(bar != null ? (bar.GetComponent<CanvasGroup>() != null ? "alpha " + bar.GetComponent<CanvasGroup>().alpha : "ada") : "tidak ada")}");
            // Turunkan ke fase 2 agar serangan khusus mulai dipakai.
            await Wait(1.5f);
            ((IDamageable)boss).TakeHit(Mathf.CeilToInt(b.MaxHP * 0.36f), (Vector2)boss.transform.position + Vector2.left, HitKind.Ranged);
            log.AppendLine($"Setelah tembakan besar: HP {b.HP}, fase {b.Phase}");
            var actions = new List<string>(); var sheets = new HashSet<string>(); var hits = new List<string>();
            float end = Time.realtimeSinceStartup + 20f;
            int lastHp = hp.CurrentHP, lowest = hp.CurrentHP; float minFeet = 99f, maxFeet = -99f;
            while (Time.realtimeSinceStartup < end)
            {
                string a = Action(boss);
                if (actions.Count == 0 || actions[actions.Count - 1] != a) actions.Add(a);
                if (sr.sprite != null) sheets.Add(sr.sprite.name.Substring(0, sr.sprite.name.LastIndexOf('_')));
                if (hp.CurrentHP < lastHp) hits.Add($"{a}:{lastHp - hp.CurrentHP}");
                lastHp = hp.CurrentHP; lowest = Mathf.Min(lowest, hp.CurrentHP);
                if (a != "Jump" && a != "Slam") { minFeet = Mathf.Min(minFeet, boss.transform.position.y); maxFeet = Mathf.Max(maxFeet, boss.transform.position.y); }
                if (hp.CurrentHP < 60) { hp.Heal(100); lastHp = hp.CurrentHP; }
                // Pemain diam di sekitar 3 tile dari boss agar serangan jarak dekat dan khusus terpicu.
                if (Mathf.Abs(player.transform.position.x - boss.transform.position.x) > 6f)
                    player.Teleport((Vector2)boss.transform.position + new Vector2(-3f, 0.5f));
                await Task.Yield();
            }
            log.AppendLine("Urutan aksi: " + string.Join(" → ", actions));
            log.AppendLine("Sheet yang tampil: " + string.Join(", ", sheets));
            log.AppendLine("Damage ke pemain (aksi:damage): " + string.Join(", ", hits));
            log.AppendLine($"Kaki boss y {minFeet:0.00}..{maxFeet:0.00}; boss HP {b.HP}, fase {b.Phase}");
            player.Teleport((Vector2)boss.transform.position + new Vector2(-4f, 0.5f)); await Wait(0.4f);
            EditorApplication.isPaused = true;
            return log.ToString();
        }
        if (mode == "khusus")
        {
            var boss = (MonoBehaviour)Object.FindObjectsByType<MonoBehaviour>().First(m => m is IArenaBoss);
            var player = Object.FindAnyObjectByType<PlayerMovement>();
            var hp = player.GetComponent<PlayerHealth>();
            player.Teleport((Vector2)boss.transform.position + new Vector2(-3.5f, 0.5f));
            hp.Heal(100);
            var b = (IArenaBoss)boss;
            await Wait(1.5f); // pertarungan mulai lagi jika pemain sempat respawn
            if (b.Phase < 2) ((IDamageable)boss).TakeHit(b.HP - Mathf.FloorToInt(b.MaxHP * 0.6f), (Vector2)boss.transform.position + Vector2.left, HitKind.Ranged);
            string want = "Special";
            float end = Time.realtimeSinceStartup + 25f;
            // Tunggu serangan khusus alami (peluang 30-35% saat pemain di jangkauan), lalu jeda di frame kena.
            while (Time.realtimeSinceStartup < end && Action(boss) != want)
            {
                if (Mathf.Abs(player.transform.position.x - boss.transform.position.x) > 4.5f)
                    player.Teleport((Vector2)boss.transform.position + new Vector2(-3.5f * Mathf.Sign(boss.transform.position.x - player.transform.position.x + 0.01f), 0.5f));
                if (hp.CurrentHP < 60) hp.Heal(100);
                await Task.Yield();
            }
            if (Action(boss) != want) return "Serangan khusus tidak muncul dalam 25 detik";
            int before = hp.CurrentHP;
            await Wait(0.12f);
            EditorApplication.isPaused = true;
            var sr = boss.GetComponentInChildren<SpriteRenderer>();
            return $"Serangan khusus: sprite {sr.sprite.name}, HP pemain {before} → {hp.CurrentHP}, jarak {player.transform.position.x - boss.transform.position.x:0.0} tile";
        }
        else
        {
            var boss = (MonoBehaviour)Object.FindObjectsByType<MonoBehaviour>().First(m => m is IArenaBoss);
            var b = (IArenaBoss)boss;
            var dmg = (IDamageable)boss;
            var sr = boss.GetComponentInChildren<SpriteRenderer>();
            var hp = Object.FindAnyObjectByType<PlayerHealth>();
            // Setelah respawn pemain ada di checkpoint (di luar pemicu): masuk lagi ke ruang boss agar pertarungan mulai.
            var cp = Object.FindObjectsByType<Checkpoint>(FindObjectsInactive.Include).First(c => c.name.Contains("RuangBoss") || c.name.Contains("Arena"));
            hp.GetComponent<PlayerMovement>().Teleport((Vector2)cp.transform.position + new Vector2(6f, 0.5f));
            await Wait(1.5f);
            log.AppendLine($"Bertarung: {b.InBattle}");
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
            log.AppendLine("Frame sesudah kalah: " + string.Join(" → ", seen.Take(10)) + (seen.Count > 10 ? " …" : ""));
            foreach (var e in Object.FindObjectsByType<AreaExit>(FindObjectsInactive.Include))
                log.AppendLine($"  {e.name}: terbuka {new SerializedObject(e).FindProperty("unlocked").boolValue}");
            return log.ToString();
        }
    }

    static string Action(MonoBehaviour boss) =>
        boss is MutantZombieBoss m ? m.CurrentAction : boss is SangJagalBoss s ? s.CurrentAction : "?";
}
