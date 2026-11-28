using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Enemies;
using LastResistance.Health;
using LastResistance.Level;
using LastResistance.Lives;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Uji tata letak Ruined City (LDD 1.2a): jalan penuh S0–S6 dengan bot, platform bergerak, lubang pancingan Mutant,
// deretan reruntuhan (lari terus vs berhenti), jalur atas berduri.
public static class TestLayout
{
    static Keyboard kb;
    static async Task W(float s) { float e = Time.time + s; while (Time.time < e) await Task.Yield(); }
    static void Keys(params Key[] k) => InputSystem.QueueStateEvent(kb, new KeyboardState(k));

    public static async Task<string> Run(string step)
    {
        var sb = new StringBuilder();
        while (LastResistance.Core.LevelIntro.Active) await Task.Yield(); // animasi masuk level selesai dulu
        var s = InputSystem.settings;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        kb = InputSystem.AddDevice<Keyboard>("AgentLayoutKb");
        var mutants = Object.FindObjectsByType<Mutant>(FindObjectsInactive.Exclude);
        var move = Object.FindAnyObjectByType<PlayerMovement>();
        var body = move.GetComponent<Rigidbody2D>();
        var hp = move.GetComponent<PlayerHealth>();
        var lives = LivesManager.Instance;
        var platform = Object.FindAnyObjectByType<MovingPlatform>();
        var pBody = platform.GetComponent<Rigidbody2D>();
        try
        {
            if (step == "run")
            {
                foreach (var m in mutants) m.gameObject.SetActive(false);
                foreach (var so in Object.FindObjectsByType<Soldier>(FindObjectsInactive.Exclude)) so.gameObject.SetActive(false); // uji rintangan saja
                move.Teleport(new Vector2(3f, 1.02f)); Keys(); await W(0.3f);
                var jumps = new Queue<(float x, string what)>(new[]
                {
                    (7.6f, "mobil 1"), (16.6f, "mobil 2"), (33.2f, "lubang S1"), (38.7f, "duri S1"),
                    (54.8f, "puing 1"), (66.8f, "puing 2"), (72.6f, "lubang pancingan"), (78.2f, "naik trotoar"), (87.0f, "puing 3"),
                    (110.6f, "duri S3"), (166.6f, "lubang S5 2"), (173.6f, "lubang S5 3 dari mobil"), (180.6f, "duri S5"),
                    (233.8f, "puing S5b"), (243.6f, "lubang S5b"), (250.6f, "mobil S5b"),
                    (271.7f, "penghalang 1"), (291.7f, "penghalang 2"),
                });
                Keys(Key.D);
                float timeout = Time.time + 110f, release = -1f;
                float minFeet = 99f; int lives0 = lives.Lives;
                var events = new List<string>();
                var hits = new List<string>();
                hp.Damaged += d => hits.Add($"-{d} di x={body.position.x:0.0}");
                bool platformDone = false;
                while (Time.time < timeout && body.position.x < 302f)
                {
                    float x = body.position.x;
                    if (!platformDone && x >= 190.3f)
                    {
                        // Tunggu platform di ujung kiri, naik, ikut terbawa, turun di ujung kanan.
                        Keys(); float t0 = Time.time;
                        while (!(pBody.position.x < 192.05f && platform.Velocity.sqrMagnitude < 0.001f) && Time.time < t0 + 8f) await Task.Yield();
                        Keys(Key.D); while (body.position.x < 193.6f) await Task.Yield();
                        Keys(); float xOn = body.position.x, pOn = pBody.position.x;
                        while (pBody.position.x < 195.95f && Time.time < t0 + 16f) await Task.Yield();
                        events.Add($"platform: naik di x {xOn:0.0}, terbawa {body.position.x - xOn:0.00} tile (platform {pBody.position.x - pOn:0.00})");
                        Keys(Key.D); platformDone = true; continue;
                    }
                    if (jumps.Count > 0 && x >= jumps.Peek().x) { var j = jumps.Dequeue(); events.Add(j.what); Keys(Key.D, Key.Space); release = Time.time + 0.5f; }
                    if (release > 0 && Time.time >= release) { Keys(Key.D); release = -1f; }
                    minFeet = Mathf.Min(minFeet, body.position.y - 1f);
                    if (lives.Lives < lives0 || lives.IsDying) { events.Add($"KEHILANGAN NYAWA di x={x:0.0}"); break; }
                    await Task.Yield();
                }
                Keys(); await W(0.2f);
                sb.AppendLine($"Jalan penuh: sampai x={body.position.x:0.0} (target ≥ 272), kaki terendah {minFeet:0.00}, nyawa {lives.Lives}, terkena: {(hits.Count == 0 ? "tidak" : string.Join(", ", hits))}");
                sb.AppendLine("  " + string.Join(", ", events));
            }
            else if (step == "lure_s5b")
            {
                // Mutant_6 (x 250) melihat Rex di kiri lubang pancingan S5b (245–246), mengejar, lalu jatuh.
                foreach (var m in mutants) if (m.name != "Mutant_6") m.gameObject.SetActive(false);
                var m6 = mutants.First(m => m.name == "Mutant_6");
                var r = m6.GetComponentInChildren<SpriteRenderer>();
                sb.AppendLine($"Mutant: MaxHP {m6.MaxHP}, tinggi gambar {r.bounds.size.y:0.00} tile, jumlah Mutant di level {mutants.Length}");
                move.Teleport(new Vector2(242.5f, 1.02f)); Keys(); await W(4f);
                sb.AppendLine($"Pancingan S5b: Mutant_6 mati={m6.IsDead} y={m6.transform.position.y:0.0}, Rex x {body.position.x:0.0} HP {hp.CurrentHP}, nyawa {lives.Lives}");
            }
            else if (step == "lure")
            {
                // Rex memancing pasangan Mutant dari ujung trotoar, lalu mundur melompati lubang pancingan.
                foreach (var m in mutants) if (m.name != "Mutant_2" && m.name != "Mutant_3") m.gameObject.SetActive(false);
                var pair = mutants.Where(m => m.name == "Mutant_2" || m.name == "Mutant_3").ToArray();
                move.Teleport(new Vector2(85.5f, 2.02f)); Keys(); await W(0.4f);
                string states = string.Join("/", pair.Select(m => m.CurrentState));
                Keys(Key.A); while (body.position.x > 77.4f) await Task.Yield();
                Keys(Key.A, Key.Space); await W(0.5f); Keys(Key.A);
                while (body.position.x > 71.2f) await Task.Yield(); // berhenti sebelum puing x 69
                Keys(); await W(4f);
                sb.AppendLine($"Pancingan: Mutant saat Rex di trotoar x 85,5: {states}. Setelah Rex mundur melompati lubang ke x {body.position.x:0.0}: " +
                    string.Join(", ", pair.Select(m => $"{m.name} mati={m.IsDead} y={m.transform.position.y:0.0}")) + $", Rex HP {hp.CurrentHP}, nyawa {lives.Lives}");
            }
            else if (step == "debris")
            {
                foreach (var m in mutants) m.gameObject.SetActive(false);
                foreach (var so in Object.FindObjectsByType<Soldier>(FindObjectsInactive.Exclude)) so.gameObject.SetActive(false); // uji rintangan saja
                int h0 = hp.CurrentHP;
                move.Teleport(new Vector2(201f, 1.02f)); Keys(); await W(0.3f);
                Keys(Key.D); while (body.position.x < 214f) await Task.Yield(); Keys(); await W(1.5f);
                sb.AppendLine($"Lari terus di bawah 3 reruntuhan: HP {h0} → {hp.CurrentHP} (harap tetap)");
                hp.RestoreFull();
                lives.SetCheckpoint(Object.FindObjectsByType<Checkpoint>(FindObjectsSortMode.None).First(c => c.name == "Checkpoint_CP3"));
                foreach (var d in Object.FindObjectsByType<FallingDebris>(FindObjectsInactive.Include)) d.RestoreState();
                await W(1.1f);
                h0 = hp.CurrentHP;
                move.Teleport(new Vector2(201f, 1.02f)); Keys(); await W(0.3f);
                Keys(Key.D); while (body.position.x < 207.6f) await Task.Yield(); Keys(); await W(1.5f);
                sb.AppendLine($"Berhenti di tengah deretan (x 207,6): HP {h0} → {hp.CurrentHP} (harap −14)");
            }
            else if (step == "upper")
            {
                foreach (var m in mutants) m.gameObject.SetActive(false);
                foreach (var so in Object.FindObjectsByType<Soldier>(FindObjectsInactive.Exclude)) so.gameObject.SetActive(false); // uji rintangan saja
                move.Teleport(new Vector2(212.5f, 1.02f)); Keys(); await W(0.3f);
                async Task JumpRight(float until) { Keys(Key.D, Key.Space); await W(0.45f); Keys(Key.D); while (body.position.x < until) await Task.Yield(); Keys(); await W(0.3f); }
                int h0 = hp.CurrentHP;
                await JumpRight(215f); float y1 = body.position.y - 1f;
                Keys(Key.D); while (body.position.x < 217.2f) await Task.Yield(); Keys(); await W(0.15f); // ke ujung platform y 2
                await JumpRight(219.5f); float y2 = body.position.y - 1f;
                Keys(Key.D); while (body.position.x < 220.6f) await Task.Yield(); Keys(); await W(0.15f); // sebelum duri (x 222)
                await JumpRight(224.5f); float y3 = body.position.y - 1f;
                // Melompat dari tanah tepat di bawah duri atas: tidak boleh terluka (terhalang platform).
                move.Teleport(new Vector2(222.5f, 1.02f)); Keys(); await W(1.2f); int hb = hp.CurrentHP;
                Keys(Key.Space); await W(0.45f); Keys(); await W(0.8f);
                sb.AppendLine($"Lompat dari tanah di bawah duri atas: HP {hb} → {hp.CurrentHP} (harap tetap)");
                sb.AppendLine($"Jalur atas: kaki y {y1:0.00} → {y2:0.00} → setelah lompati duri y {y3:0.00} di x {body.position.x:0.0} (harap 2,5 → 5 → 5), HP {h0} → {hp.CurrentHP}");
            }
            else if (step == "platform_respawn")
            {
                foreach (var m in mutants) m.gameObject.SetActive(false);
                foreach (var so in Object.FindObjectsByType<Soldier>(FindObjectsInactive.Exclude)) so.gameObject.SetActive(false); // uji rintangan saja
                await W(1.5f);
                float before = pBody.position.x;
                lives.SetCheckpoint(Object.FindObjectsByType<Checkpoint>(FindObjectsSortMode.None).First(c => c.name == "Checkpoint_CP3"));
                move.Teleport(new Vector2(195f, -3f)); // jatuh ke lubang 8 tile
                await W(1.5f);
                sb.AppendLine($"Jatuh ke lubang platform: nyawa {lives.Lives}, respawn x {body.position.x:0.0} (harap CP3 162), platform x {before:0.00} → {pBody.position.x:0.00} (harap kembali ke 192 lalu berjalan lagi)");
            }
        }
        finally
        {
            foreach (var d in InputSystem.devices.ToArray()) if (d.name.StartsWith("Agent")) InputSystem.RemoveDevice(d);
            s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.PointersAndKeyboardsRespectGameViewFocus;
            s.backgroundBehavior = InputSettings.BackgroundBehavior.ResetAndDisableNonBackgroundDevices;
        }
        return sb.ToString();
    }
}
