using System.Text;
using System.Threading.Tasks;
using LastResistance.Health;
using LastResistance.Lives;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Uji M4 di Play mode: duri, kebal, dorongan, lubang, checkpoint, batas satu arah, Game Over, Ulangi Area.
public static class TestM4
{
    static Keyboard kb;
    static PlayerMovement move; static Rigidbody2D body; static PlayerHealth hp; static LivesManager lives;

    static void Find()
    {
        move = Object.FindAnyObjectByType<PlayerMovement>();
        body = move.GetComponent<Rigidbody2D>();
        hp = move.GetComponent<PlayerHealth>();
        lives = LivesManager.Instance;
    }
    static void Keys(params Key[] k) => InputSystem.QueueStateEvent(kb, new KeyboardState(k));
    static async Task Wait(float s) { float end = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < end) await Task.Yield(); }
    static void Place(float x) { move.Teleport(new Vector2(x, 1.02f)); }

    public static async Task<string> Run()
    {
        var sb = new StringBuilder();
        var s = InputSystem.settings;
        var oldE = s.editorInputBehaviorInPlayMode; var oldB = s.backgroundBehavior;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        kb = InputSystem.AddDevice<Keyboard>("AgentM4Keyboard");
        try
        {
            Find();
            sb.AppendLine($"Awal: HP {hp.CurrentHP}/{hp.MaxHP}, nyawa {lives.Lives}");

            // 1. Duri: jalan ke kanan menabrak duri tanpa melompat.
            Place(37.5f); await Wait(0.3f);
            int hp0 = hp.CurrentHP;
            Keys(Key.D);
            while (hp.CurrentHP == hp0 && body.position.x < 44f) await Task.Yield();
            Keys();
            float hitX = body.position.x;
            await Wait(0.35f);
            sb.AppendLine($"Duri: HP {hp0} → {hp.CurrentHP} (harap −9 = round(11 × 0,85)), terdorong dari x={hitX:0.00} ke x={body.position.x:0.00} (harap ±1 tile ke kiri), kebal={hp.IsInvulnerable}");

            // 2. Kebal 1 detik: berdiri di atas duri.
            Place(40.5f); await Wait(0.05f);
            int before = hp.CurrentHP; float t0 = Time.time;
            await Wait(0.5f);
            int afterHalf = hp.CurrentHP;
            await Wait(1.2f);
            sb.AppendLine($"Berdiri di duri: HP {before} → {afterHalf} setelah 0,5 s (masih kebal dari tes 1) → {hp.CurrentHP} setelah 1,7 s (harap −9 lagi setelah kebal habis)");

            // 3. Lubang sebelum checkpoint → respawn di awal area.
            Place(33f); hp.RestoreFull(); await Wait(0.2f);
            int l0 = lives.Lives;
            Keys(Key.D);
            while (body.position.y > 0.5f && body.position.x < 36f) await Task.Yield(); // jalan sampai jatuh ke lubang
            Keys();
            float tEnd = Time.realtimeSinceStartup + 2f;
            while (lives.Lives == l0 && Time.realtimeSinceStartup < tEnd) await Task.Yield();
            await Wait(0.2f);
            sb.AppendLine($"Lubang S1: nyawa {l0} → {lives.Lives}, posisi respawn ({body.position.x:0.0}, {body.position.y:0.0}) (harap awal area 3,0 1,0), HP {hp.CurrentHP}");

            // 4. Checkpoint CP1: jalan melewatinya.
            Place(45f); await Wait(0.2f);
            Keys(Key.D); while (body.position.x < 50f) await Task.Yield(); Keys();
            await Wait(0.2f);
            var cp = lives.CurrentCheckpoint;
            var cpSprite = cp != null ? cp.GetComponent<SpriteRenderer>().sprite.name : "-";
            sb.AppendLine($"CP1: aktif={(cp != null && cp.IsActive)}, sprite={cpSprite}");

            // 5. Batas satu arah: jalan ke kiri.
            Keys(Key.A); await Wait(1.2f); Keys();
            sb.AppendLine($"Jalan ke kiri dari x=50 selama 1,2 s → berhenti di x={body.position.x:0.00} (harap tertahan sekitar x 47; CP1 di 48)");

            // 6. Mati karena HP habis di S2 → respawn di CP1.
            Place(60f); await Wait(0.2f);
            int l1 = lives.Lives;
            hp.TakeDamage(10000, new Vector2(61f, 1f));
            await Wait(2.2f); // animasi mati + bangun
            sb.AppendLine($"HP habis: nyawa {l1} → {lives.Lives}, respawn di ({body.position.x:0.0}, {body.position.y:0.0}) (harap CP1 48,0 1,0), HP {hp.CurrentHP}/{hp.MaxHP}");

            // 7. Nyawa terakhir → Game Over.
            hp.TakeDamage(10000, new Vector2(49f, 1f));
            await Wait(1.6f); // animasi mati, lalu Game Over
            var panel = GameObject.Find("UI/GameOver/Panel");
            sb.AppendLine($"Nyawa habis: GameOver={lives.IsGameOver}, panel tampil={(panel != null && panel.activeInHierarchy)}, timeScale={Time.timeScale}");
            ScreenshotHook.Pending = true;
            await Wait(0.2f);

            // 8. Ulangi Area
            var btn = GameObject.Find("UI/GameOver/Panel/RetryButton").GetComponent<UnityEngine.UI.Button>();
            btn.onClick.Invoke();
            await Wait(1.0f);
            Find();
            sb.AppendLine($"Ulangi Area: nyawa {lives.Lives}, HP {hp.CurrentHP}/{hp.MaxHP}, posisi ({body.position.x:0.0}, {body.position.y:0.0}), timeScale={Time.timeScale}, CP aktif={(lives.CurrentCheckpoint != null)}");
        }
        catch (System.Exception e) { sb.AppendLine("ERROR: " + e); }
        finally
        {
            Keys();
            InputSystem.RemoveDevice(kb);
            s.editorInputBehaviorInPlayMode = oldE; s.backgroundBehavior = oldB;
        }
        return sb.ToString();
    }

    public static class ScreenshotHook { public static bool Pending; }
}
