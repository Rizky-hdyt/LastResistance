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

// Uji perpanjangan level: jalan dari awal sampai arena boss, panjat gedung S3, reruntuhan jatuh, batas view kamera.
public static class TestExtension
{
    static Keyboard kb;
    static async Task W(float s) { float e = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < e) await Task.Yield(); }
    static void Keys(params Key[] k) => InputSystem.QueueStateEvent(kb, new KeyboardState(k));

    public static async Task<string> Run()
    {
        var sb = new StringBuilder();
        var s = InputSystem.settings;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        kb = InputSystem.AddDevice<Keyboard>("AgentExtKb");
        var mutants = Object.FindObjectsByType<Mutant>(FindObjectsInactive.Exclude);
        try
        {
            var move = Object.FindAnyObjectByType<PlayerMovement>();
            var body = move.GetComponent<Rigidbody2D>();
            var hp = move.GetComponent<PlayerHealth>();
            var cam = Camera.main;
            foreach (var m in mutants) m.gameObject.SetActive(false);

            // 1. Jalan dari spawn sampai ujung arena boss.
            move.Teleport(new Vector2(3f, 1.02f)); Keys(); await W(0.3f);
            var jumps = new Queue<(float x, string what)>(new[]
            {
                (7.6f, "mobil 1"), (16.6f, "mobil 2"), (33.2f, "lubang S1"), (38.7f, "duri S1"),
                (55.8f, "puing 1"), (66.8f, "puing 2"), (76.8f, "puing 3"),
                (156.9f, "lubang S5 (2)"), (163.6f, "lubang S5 (3) dari mobil"), (170.6f, "duri S5"),
                (202.7f, "penghalang 1"), (222.7f, "penghalang 2"),
            });
            Keys(Key.D);
            float timeout = Time.realtimeSinceStartup + 60f, release = -1f;
            float minFeet = 99f; int hpStart = hp.CurrentHP; int lives0 = LivesManager.Instance.Lives;
            var events = new List<string>();
            while (Time.realtimeSinceStartup < timeout && body.position.x < 233f)
            {
                float x = body.position.x;
                if (jumps.Count > 0 && x >= jumps.Peek().x) { var j = jumps.Dequeue(); events.Add(j.what); Keys(Key.D, Key.Space); release = Time.realtimeSinceStartup + 0.5f; }
                if (release > 0 && Time.realtimeSinceStartup >= release) { Keys(Key.D); release = -1f; }
                minFeet = Mathf.Min(minFeet, body.position.y - 1f);
                if (LivesManager.Instance.Lives < lives0) { events.Add($"KEHILANGAN NYAWA di x={x:0.0}"); break; }
                await Task.Yield();
            }
            Keys(); await W(0.2f);
            sb.AppendLine($"Jalan penuh: sampai x={body.position.x:0.0} (target ≥ 233), kaki terendah {minFeet:0.00}, HP {hpStart} → {hp.CurrentHP}, nyawa {LivesManager.Instance.Lives}");
            sb.AppendLine("  lompatan: " + string.Join(", ", events));

            // 2. Panjat gedung S3: tanah → girder y2 → y4 → y6.
            move.Teleport(new Vector2(95f, 1.02f)); Keys(); await W(0.3f);
            async Task JumpRightTo(float targetX)
            {
                Keys(Key.D, Key.Space); await W(0.45f); Keys(Key.D);
                float e = Time.realtimeSinceStartup + 1.5f;
                while (Time.realtimeSinceStartup < e && body.position.x < targetX) await Task.Yield();
                Keys(); await W(0.3f);
            }
            await JumpRightTo(98f);  float y1 = body.position.y - 1f;
            await JumpRightTo(103f); float y2 = body.position.y - 1f;
            await JumpRightTo(108f); float y3 = body.position.y - 1f;
            float camTop = cam.transform.position.y + cam.orthographicSize;
            sb.AppendLine($"Panjat S3: kaki di y {y1:0.00} → {y2:0.00} → {y3:0.00} (harap 2 → 4 → 6), tepi atas kamera {camTop:0.00} (kamera ikut naik)");

            // 3. Reruntuhan jatuh: diam di bawah Reruntuhan_1.
            var debris = Object.FindObjectsByType<FallingDebris>(FindObjectsInactive.Exclude).OrderBy(d => d.transform.position.x).ToArray();
            var d1 = debris[0];
            foreach (var d in debris) d.RestoreState(); // sudah dipicu bot di uji jalan penuh
            hp.RestoreFull();
            move.Teleport(new Vector2(d1.transform.position.x, 1.02f));
            int h0 = hp.CurrentHP; float t0 = Time.time; float tFall = -1, tBroken = -1;
            float end = Time.time + 2.5f;
            while (Time.time < end)
            {
                if (tFall < 0 && d1.IsFalling) tFall = Time.time - t0;
                if (tBroken < 0 && d1.IsBroken) tBroken = Time.time - t0;
                await Task.Yield();
            }
            sb.AppendLine($"Reruntuhan: damage {d1.Damage} (harap 17 = 1,5 × 11), mulai jatuh setelah {tFall:0.00} s (harap 0,8), hancur setelah {tBroken:0.00} s, HP Rex {h0} → {hp.CurrentHP} (harap −14)");

            // Lewat sambil berlari: tidak kena.
            var d2 = debris[1];
            hp.RestoreFull();
            move.Teleport(new Vector2(d2.transform.position.x - 3f, 1.02f)); await W(0.2f);
            int h1 = hp.CurrentHP;
            Keys(Key.D); await W(1.0f); Keys(); await W(1.2f);
            sb.AppendLine($"Lewat Reruntuhan_2 sambil berlari: HP {h1} → {hp.CurrentHP} (harap tidak kena), hancur={d2.IsBroken}");

            // Respawn: reruntuhan kembali.
            hp.RestoreFull(); hp.TakeDamage(10000, Vector2.zero); await W(2.2f); // animasi mati 1,4 s + bangun 0,6 s
            sb.AppendLine($"Setelah respawn: Reruntuhan_1 hancur={d1.IsBroken}, Reruntuhan_2 hancur={d2.IsBroken} (harap False, kembali seperti awal)");

            // Batas view
            move.Teleport(new Vector2(20f, 1.02f)); await W(0.3f);
            sb.AppendLine($"Kamera: tepi bawah y={cam.transform.position.y - cam.orthographicSize:0.00} (harap -3)");
        }
        catch (System.Exception e) { sb.AppendLine("ERROR: " + e); }
        finally
        {
            foreach (var m in mutants) if (m != null) m.gameObject.SetActive(true);
            Keys();
            InputSystem.RemoveDevice(kb);
            s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.PointersAndKeyboardsRespectGameViewFocus;
            s.backgroundBehavior = InputSettings.BackgroundBehavior.ResetAndDisableNonBackgroundDevices;
        }
        return sb.ToString();
    }
}
