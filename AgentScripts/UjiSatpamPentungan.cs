using System.Collections.Generic;
using System.IO;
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

// Uji Play mode boss Level 1 Satpam Mutan versi pentungan (22 Desember 2026). Kurang dari 1 menit per mode.
//  "lari"   : boss di dinding kanan, pemain di kiri: catat kaki boss saat berlari dan berjalan melewati kolam air mancur
//             (harus tetap setinggi lantai), lalu cek pemain masih bisa berdiri di atas kolam dan alas patung.
//  "aksi"   : fase 2, 25 detik: semua serangan, sheet yang tampil, damage, gambar tiap aksi ke _TinjauMap/BossMarah.
//  "tamat"  : habisi boss, cek animasi mati dan pintu keluar.
public static class UjiSatpamPentungan
{
    static async Task Wait(float s) { float end = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < end) await Task.Yield(); }

    public static async Task<string> Run(string mode)
    {
        var log = new StringBuilder();
        if (!Application.isPlaying) return "belum Play mode";
        Application.runInBackground = true;
        SceneManager.LoadScene("Level1_RuinedCity"); await Wait(2.5f);
        foreach (var mb in Object.FindObjectsByType<MonoBehaviour>())
            if (mb is LastResistance.Enemies.Zombie || mb is LastResistance.Enemies.Soldier || mb is FallingDebris) mb.gameObject.SetActive(false);
        var player = Object.FindAnyObjectByType<PlayerMovement>();
        var hp = player.GetComponent<PlayerHealth>();
        var boss = Object.FindAnyObjectByType<MutantZombieBoss>();
        var sr = boss.GetComponentInChildren<SpriteRenderer>();
        var cp = Object.FindObjectsByType<Checkpoint>(FindObjectsInactive.Include).First(c => c.name.Contains("RuangBoss"));
        player.Teleport((Vector2)cp.transform.position + Vector2.up * 0.5f); await Wait(0.4f);

        if (mode == "lari")
        {
            foreach (float x in new[] { 142.7f, 145f })
            {
                player.Teleport(new Vector2(x, 6.5f)); await Wait(1f);
                log.AppendLine($"Rex di x {x}: kaki y {player.GetComponent<Collider2D>().bounds.min.y:0.00} (lantai 1.88, kolam 2.88, alas patung 4.50)");
            }
            player.Teleport(new Vector2(139f, 2.5f));
            float end = Time.realtimeSinceStartup + 30f; int crossings = 0; float min = 99f, max = -99f; float lastX = boss.transform.position.x;
            var actions = new List<string>(); var crash = new List<string>();
            while (Time.realtimeSinceStartup < end && crossings < 3)
            {
                float bx = boss.transform.position.x, by = boss.transform.position.y;
                min = Mathf.Min(min, by); max = Mathf.Max(max, by);
                if ((lastX - 145f) * (bx - 145f) < 0f) { crossings++; log.AppendLine($"melewati tengah kolam saat {boss.CurrentAction}, kaki y {by:0.000}"); }
                if (actions.Count == 0 || actions[actions.Count - 1] != boss.CurrentAction)
                {
                    actions.Add(boss.CurrentAction);
                    if (boss.CurrentAction == "Crash") crash.Add($"{bx:0.0}");
                }
                lastX = bx;
                hp.Heal(100);
                // Pemain selalu di sisi seberang kolam.
                float want = bx > 145f ? 137.9f : 152f;
                if (Mathf.Abs(player.transform.position.x - want) > 2f) player.Teleport(new Vector2(want, 2.5f));
                await Task.Yield();
            }
            log.AppendLine($"lewat tengah {crossings}x, kaki boss y {min:0.000}..{max:0.000}; menabrak di x: {string.Join(", ", crash)} (dinding 130 dan 160)");
            log.AppendLine("aksi: " + string.Join(" > ", actions));
            return log.ToString();
        }

        player.Teleport((Vector2)boss.transform.position + new Vector2(-6f, 0.5f)); await Wait(1.4f);
        if (mode == "aksi")
        {
            await Shot("Roar");
            await Wait(0.4f);
            boss.TakeHit(Mathf.CeilToInt(boss.MaxHP * 0.36f), (Vector2)boss.transform.position + Vector2.left, HitKind.Ranged);
            var seen = new HashSet<string>(); var shots = new HashSet<string>(); var hits = new List<string>(); var actions = new List<string>();
            int last = hp.CurrentHP; float end = Time.realtimeSinceStartup + 25f; float t0 = 0f; string cur = "";
            while (Time.realtimeSinceStartup < end && shots.Count < 6)
            {
                string a = boss.CurrentAction;
                if (a != cur) { cur = a; t0 = Time.time; actions.Add(a); }
                if (sr.sprite != null) seen.Add(System.Text.RegularExpressions.Regex.Replace(sr.sprite.name, @"_\d+x.*$", ""));
                if (hp.CurrentHP < last) hits.Add($"{a}:{last - hp.CurrentHP}");
                last = hp.CurrentHP;
                if (hp.CurrentHP < 70) { hp.Heal(100); last = hp.CurrentHP; }
                if (Time.time - t0 > 0.15f && (a == "Claw" || a == "Charge" || a == "Slam" || a == "Spit" || a == "Special" || a == "Stunned") && shots.Add(a)) await Shot(a);
                float d = Mathf.Abs(player.transform.position.x - boss.transform.position.x);
                bool far = shots.Contains("Claw") && shots.Contains("Special"); // sisanya: pemain menjauh agar serangan jarak jauh terpicu
                if (far && a == "Idle" && d < 6f) { float x = boss.transform.position.x; player.Teleport(new Vector2(x > 145f ? x - 8f : x + 8f, 2.5f)); }
                if (d > (far ? 14f : 9f)) { float x = boss.transform.position.x; player.Teleport(new Vector2(x > 145f ? x - 3.4f : x + 3.4f, 2.5f)); }
                await Task.Yield();
            }
            log.AppendLine("aksi: " + string.Join(" > ", actions));
            log.AppendLine("sheet tampil: " + string.Join(", ", seen));
            log.AppendLine("damage: " + string.Join(", ", hits));
            log.AppendLine($"boss HP {boss.HP}/{boss.MaxHP}, fase {boss.Phase}");
            return log.ToString();
        }

        for (int g = 0; g < 300 && !boss.IsDefeated; g++) { boss.TakeHit(20, (Vector2)boss.transform.position + Vector2.left, HitKind.Ranged); hp.Heal(100); await Wait(0.05f); }
        log.AppendLine($"kalah {boss.IsDefeated}, fase {boss.Phase}");
        var fr = new List<string>(); float e2 = Time.realtimeSinceStartup + 4f; bool shot = false;
        while (Time.realtimeSinceStartup < e2)
        {
            string n = sr.gameObject.activeInHierarchy ? sr.sprite.name : "(hilang)";
            if (fr.Count == 0 || fr[fr.Count - 1] != n) fr.Add(n);
            if (!shot && n.EndsWith("_7")) { shot = true; await Shot("Mati"); }
            await Task.Yield();
        }
        log.AppendLine("frame: " + string.Join(" > ", fr));
        foreach (var x in Object.FindObjectsByType<AreaExit>(FindObjectsInactive.Include))
            log.AppendLine($"{x.name}: terbuka {new SerializedObject(x).FindProperty("unlocked").boolValue}");
        return log.ToString();
    }

    static async Task Shot(string name)
    {
        string p = "_TinjauMap/BossMarah/uji_" + name + ".png";
        ScreenCapture.CaptureScreenshot(p);
        await Task.Yield(); await Task.Yield();
    }
}
