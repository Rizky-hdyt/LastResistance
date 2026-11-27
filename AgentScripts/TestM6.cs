using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Combat;
using LastResistance.Enemies;
using LastResistance.Health;
using LastResistance.Level;
using LastResistance.Lives;
using LastResistance.Player;
using LastResistance.Weapons;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Uji M6 di Play mode.
public static class TestM6
{
    static async Task Wait(float s) { float e = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < e) await Task.Yield(); }

    // Amati satu siklus serangan berikutnya: kecepatan kejar, lama tanda, jarak terjangan, jeda, damage ke pemain.
    static async Task<string> ObserveAttack(Mutant m, PlayerHealth hp)
    {
        int hp0 = hp.CurrentHP;
        float tTele = -1, tLunge = -1, tRecover = -1, tChase2 = -1, xLungeStart = 0, xLungeEnd = 0;
        float chaseDist = 0, chaseTime = 0, lastX = m.transform.position.x, lastT = Time.time;
        var prev = m.CurrentState;
        float end = Time.time + 6f;
        while (Time.time < end && tChase2 < 0)
        {
            var s = m.CurrentState; float t = Time.time; float x = m.transform.position.x;
            if (s == Mutant.State.Chase && prev == Mutant.State.Chase && tTele < 0) { chaseDist += Mathf.Abs(x - lastX); chaseTime += t - lastT; }
            if (s != prev)
            {
                if (s == Mutant.State.Telegraph && tTele < 0) tTele = t;
                else if (s == Mutant.State.Lunge && tTele > 0 && tLunge < 0) { tLunge = t; xLungeStart = x; }
                else if (s == Mutant.State.Recover && tLunge > 0 && tRecover < 0) { tRecover = t; xLungeEnd = x; }
                else if (s == Mutant.State.Chase && tRecover > 0) tChase2 = t;
                prev = s;
            }
            lastX = x; lastT = t;
            await Task.Yield();
        }
        float chaseSpeed = chaseTime > 0.05f ? chaseDist / chaseTime : -1f;
        return $"kejar {chaseSpeed:0.00} tile/s, tanda {tLunge - tTele:0.00} s, terjang {Mathf.Abs(xLungeEnd - xLungeStart):0.00} tile, jeda {tChase2 - tRecover:0.00} s, HP Rex {hp0} → {hp.CurrentHP}";
    }
    public static async Task<string> Run()
    {
        var sb = new StringBuilder();
        var move = Object.FindAnyObjectByType<PlayerMovement>();
        var hp = move.GetComponent<PlayerHealth>();
        var melee = move.GetComponent<MeleeAttack>();
        var mutants = Object.FindObjectsByType<Mutant>(FindObjectsInactive.Exclude).OrderBy(m => m.transform.position.x).ToArray();
        var m1 = mutants[0]; var m2 = mutants[1]; var m3 = mutants[2];

        sb.AppendLine($"Awal: {mutants.Length} Mutant di x {string.Join(", ", mutants.Select(m => m.transform.position.x.ToString("0")))}, HP {m1.HP}/{m1.MaxHP} (harap 30), state {m1.CurrentState}");

        // Jauh: tidak bereaksi
        move.Teleport(new Vector2(50f, 1.02f)); await Wait(0.5f);
        sb.AppendLine($"Rex di x=50 (14 tile dari Mutant_1): state {m1.CurrentState} (harap Idle)");

        // Dekat: bereaksi dan menyerang (Rex diam)
        move.Teleport(new Vector2(60.5f, 1.02f));
        sb.AppendLine("Serangan normal: " + await ObserveAttack(m1, hp) + " (harap 3 / 0,4 / ±2 / 1,2 / −9)");

        // Melee 2 kali → mati (16 + 16 ≥ 30)
        hp.RestoreFull();
        move.Teleport(new Vector2(m1.transform.position.x - 1.6f, 1.02f));
        await Wait(0.05f);
        int before = m1.HP;
        // Hadap ke Mutant: melee memakai sisi kursor; letakkan kursor di kanan lewat posisi dunia
        var s = InputSystem.settings;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        var mouse = InputSystem.AddDevice<Mouse>("AgentM6Mouse");
        var kb = InputSystem.AddDevice<Keyboard>("AgentM6Kb");
        try
        {
            void Cursor(Vector2 w) => InputSystem.QueueStateEvent(mouse, new MouseState { position = Camera.main.WorldToScreenPoint(w) });
            Cursor(new Vector2(m1.transform.position.x + 4f, 1.5f)); await Wait(0.1f);
            int hits1 = melee.TryAttack(); int hpAfter1 = m1.HP;
            await Wait(0.45f);
            move.Teleport(new Vector2(m1.transform.position.x - 1.6f, 1.02f)); // dekatkan lagi (Rex bisa terdorong oleh cakaran)
            await Wait(0.02f);
            int hits2 = melee.TryAttack();
            await Wait(0.1f);
            sb.AppendLine($"Machete: kena {hits1} → HP {before} → {hpAfter1} (harap 14), tebasan ke-2 kena {hits2} → mati={m1.IsDead}, mengamuk={m1.IsRaging} (harap tidak sempat)");

            // Pistol: peluru asli mengenai Mutant_2
            hp.RestoreFull();
            var weapons = move.GetComponent<PlayerWeapons>();
            var chest = Object.FindAnyObjectByType<WeaponChest>();
            if (weapons.GetRanged(0) == null) chest.Interact(move.gameObject);
            weapons.Select(WeaponSlot.Ranged1);
            move.Teleport(new Vector2(86f, 2.02f)); await Wait(0.05f); // di ujung trotoar runtuh, menembak melewati puing x 89
            Cursor(new Vector2(m2.transform.position.x, 1.5f)); await Wait(0.1f);
            int m2a = m2.HP;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = mouse.position.ReadValue() }.WithButton(MouseButton.Left, true));
            await Wait(0.04f);
            InputSystem.QueueStateEvent(mouse, new MouseState { position = mouse.position.ReadValue() });
            await Wait(0.3f);
            int m2b = m2.HP;
            sb.AppendLine($"Tembakan pistol ke Mutant_2: HP {m2a} → {m2b} (harap 18), mengamuk={m2.IsRaging}");
        }
        finally
        {
            InputSystem.RemoveDevice(mouse); InputSystem.RemoveDevice(kb);
            s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.PointersAndKeyboardsRespectGameViewFocus;
            s.backgroundBehavior = InputSettings.BackgroundBehavior.ResetAndDisableNonBackgroundDevices;
        }

        // Tembakan kedua (12) → HP 6 = 20% → mengamuk; amati siklus serangan saat mengamuk
        m2.TakeHit(12, m2.transform.position + Vector3.left, HitKind.Ranged);
        sb.AppendLine($"Tembakan ke-2: HP {m2.HP} (harap 6), mengamuk={m2.IsRaging} (harap True)");
        hp.RestoreFull();
        move.Teleport(new Vector2(m2.transform.position.x + 3.5f, 1.02f)); // sisi kanan: tidak ada puing di antara
        await Wait(0.02f);
        sb.AppendLine("Serangan mengamuk: " + await ObserveAttack(m2, hp) + " (harap 4,5 / 0,3 / ±2 / 0,8 / −9)");

        // Mutant jatuh ke lubang S1
        hp.RestoreFull();
        move.Teleport(new Vector2(20f, 1.02f));
        m3.RestoreState(); // mulai dari diam; Mutant yang sedang menerjang 8 tile/s bisa melintasi lubang 2 tile
        var mb = m3.GetComponent<Rigidbody2D>();
        mb.position = new Vector2(35f, 2f); m3.transform.position = new Vector3(35f, 2f, 0f);
        await Wait(1.2f);
        sb.AppendLine($"Mutant_3 dijatuhkan ke lubang S1: mati={m3.IsDead} (harap True), posisi y={m3.transform.position.y:0.0}, state {m3.CurrentState}");

        // Respawn → semua Mutant muncul lagi
        int lives = LivesManager.Instance.Lives;
        hp.RestoreFull(); hp.TakeDamage(10000, Vector2.zero);
        await Wait(2.2f); // animasi mati + bangun
        sb.AppendLine($"Rex mati (nyawa {lives} → {LivesManager.Instance.Lives}): " + string.Join(" | ", mutants.Select(m => $"{m.name} x={m.transform.position.x:0} HP {m.HP} {m.CurrentState} amuk={m.IsRaging}")));
        return sb.ToString();
    }
}
