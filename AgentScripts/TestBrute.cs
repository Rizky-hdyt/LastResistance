using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Bosses;
using LastResistance.Combat;
using LastResistance.Core;
using LastResistance.Health;
using LastResistance.Level;
using LastResistance.Lives;
using LastResistance.Meta;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

// Uji Boss Battle The Mutated Brute di Play mode (GDD 5.2, LDD 1.4, Tabel Data 7).
public static class TestBrute
{
    static async Task Wait(float s) { float e = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < e) await Task.Yield(); }
    static void Check(StringBuilder sb, bool ok, string what) => sb.AppendLine((ok ? "OK   " : "GAGAL ") + what);

    static MutatedBrute brute; static PlayerHealth hp; static PlayerMovement move;

    static async Task Setup()
    {
        if (SceneManager.GetActiveScene().name != "Level1_RuinedCity") { SceneManager.LoadScene("Level1_RuinedCity"); await Wait(1f); }
        while (LevelIntro.Active) await Task.Yield();
        brute = Object.FindAnyObjectByType<MutatedBrute>();
        hp = Object.FindAnyObjectByType<PlayerHealth>();
        move = hp.GetComponent<PlayerMovement>();
    }

    // Amati aksi Brute selama beberapa detik: urutan aksi dan damage yang diterima pemain.
    static async Task<string> Observe(float seconds, Vector2 playerPos)
    {
        var sb = new StringBuilder();
        string last = ""; int startHp = hp.CurrentHP; float end = Time.time + seconds;
        hp.Damaged += OnDmg; dmgLog.Clear();
        while (Time.time < end && !brute.IsDefeated)
        {
            if (brute.CurrentAction != last) { last = brute.CurrentAction; sb.Append($"{last}@{brute.transform.position.x:0.0} "); }
            if (hp.CurrentHP < 60) hp.RestoreFull();
            if (hp.IsDead) break;
            await Task.Yield();
        }
        hp.Damaged -= OnDmg;
        return sb + "\n        damage ke pemain: " + string.Join(", ", dmgLog);
    }
    static readonly System.Collections.Generic.List<string> dmgLog = new System.Collections.Generic.List<string>();
    static void OnDmg(int d) => dmgLog.Add($"{d} ({brute.CurrentAction})");

    public static async Task<string> Battle()
    {
        var sb = new StringBuilder();
        await Setup();
        var arena = Object.FindAnyObjectByType<BossArena>();
        var gates = Object.FindObjectsByType<ArenaGate>(FindObjectsInactive.Include);
        var entrance = gates.First(g => g.name == "Gerbang_Masuk"); var exitGate = gates.First(g => g.name == "Gerbang_Keluar");
        Check(sb, !brute.InBattle && !entrance.IsClosed && exitGate.IsClosed, "sebelum masuk: Brute diam, barikade terbuka, rolling door tertutup");

        move.Teleport(new Vector2(262f, 1f));
        await Wait(0.3f);
        move.Teleport(new Vector2(268f, 1f));
        await Wait(0.5f);
        var cam = Object.FindAnyObjectByType<CameraFollow>();
        Check(sb, brute.InBattle && entrance.IsClosed && arena.BattleStarted, $"masuk arena: Boss Battle mulai, barikade tertutup, kamera dibatasi {cam.BoundsMin.x}–{cam.BoundsMax.x}");

        // Fase 1: pemain berlindung di balik mobil (x 271) → Charge menabrak mobil.
        move.Teleport(new Vector2(271f, 1f));
        sb.AppendLine("Fase 1, pemain di x 271 (di balik mobil): " + await Observe(12f, new Vector2(271f, 1f)));

        // Titik lemah: tunggu Brute terdiam, lalu tembak kepala.
        float until = Time.time + 15f;
        while (!brute.IsStunned && Time.time < until) { if (hp.CurrentHP < 60) hp.RestoreFull(); await Task.Yield(); }
        if (brute.IsStunned)
        {
            int before = brute.HP;
            brute.GetComponentInChildren<BossWeakPoint>().TakeHit(10, hp.transform.position, HitKind.Ranged);
            int weak = before - brute.HP; before = brute.HP;
            brute.TakeHit(10, hp.transform.position, HitKind.Ranged);
            Check(sb, weak == 15 && before - brute.HP == 10, $"terdiam: titik lemah 10 → {weak} (×1,5), tubuh 10 → {before - brute.HP}");
        }
        else Check(sb, false, "Brute tidak pernah terdiam dalam 15 detik");

        // Fase 2 di HP ≤ 67%: mengaum 1 detik, kebal.
        brute.TakeHit(brute.HP - Mathf.FloorToInt(brute.MaxHP * 0.67f), hp.transform.position, HitKind.Ranged);
        await Wait(0.1f);
        bool inv = brute.IsInvulnerable; int hpInv = brute.HP;
        brute.TakeHit(20, hp.transform.position, HitKind.Ranged);
        Check(sb, inv && brute.HP == hpInv && brute.CurrentAction == "PhaseChange", $"HP {brute.HP}/{brute.MaxHP}: pindah fase, mengaum, kebal");
        await Wait(1.1f);
        Check(sb, brute.Phase == 2 && !brute.IsInvulnerable, $"fase {brute.Phase}");

        // Fase 2: pemain dekat di depan Brute → Grab & Throw.
        hp.RestoreFull();
        float bx = brute.transform.position.x;
        move.Teleport(new Vector2(bx - 2.2f, 1f));
        sb.AppendLine("Fase 2, pemain dekat: " + await Observe(9f, new Vector2(bx - 2.2f, 1f)));

        // Fase 3 di HP ≤ 33%.
        hp.RestoreFull();
        brute.TakeHit(brute.HP - Mathf.FloorToInt(brute.MaxHP * 0.33f), hp.transform.position, HitKind.Ranged);
        await Wait(1.2f);
        Check(sb, brute.Phase == 3, $"fase {brute.Phase} (Rage Mode)");
        move.Teleport(new Vector2(brute.transform.position.x - 4f, 1f));
        sb.AppendLine("Fase 3: " + await Observe(8f, Vector2.zero));

        // Kalah.
        hp.RestoreFull();
        var timer = Object.FindAnyObjectByType<AreaTimer>();
        brute.TakeHit(brute.HP, hp.transform.position, HitKind.Ranged);
        await Wait(0.3f);
        var chest = Object.FindObjectsByType<ItemChest>(FindObjectsInactive.Include).First(c => c.ChestMode == ItemChest.Mode.Supply);
        Check(sb, brute.IsDefeated && !timer.IsRunning && chest.gameObject.activeInHierarchy && !entrance.IsClosed,
            $"Brute kalah: timer berhenti ({AreaTimer.Format(timer.Elapsed)}), peti persediaan muncul, barikade terbuka");
        Check(sb, exitGate.IsClosed, "pintu keluar masih tertutup sebelum peti persediaan dibuka");
        await Wait(2f);
        chest.Interact(hp.gameObject);
        await Wait(0.2f);
        Check(sb, !exitGate.IsClosed, $"peti persediaan dibuka → pintu keluar terbuka. Pesan: {LastResistance.UI.HintBanner.CurrentText}");
        return sb.ToString();
    }

    public static async Task<string> Respawn()
    {
        var sb = new StringBuilder();
        await Setup();
        move.Teleport(new Vector2(268f, 1f));
        await Wait(1.5f);
        brute.TakeHit(150, hp.transform.position, HitKind.Ranged);
        await Wait(1.5f);
        sb.AppendLine($"sebelum respawn: HP Brute {brute.HP}, fase {brute.Phase}, aksi {brute.CurrentAction}");
        foreach (var mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include)) if (mb is ICheckpointState s) s.RestoreState();
        move.Teleport(new Vector2(262f, 1f));
        await Wait(0.3f);
        var entrance = Object.FindObjectsByType<ArenaGate>(FindObjectsInactive.Include).First(g => g.name == "Gerbang_Masuk");
        Check(sb, brute.HP == brute.MaxHP && brute.Phase == 1 && !brute.InBattle && !entrance.IsClosed && Mathf.Abs(brute.transform.position.x - 289f) < 0.1f,
            $"respawn: Brute HP penuh fase 1 di x {brute.transform.position.x:0.0}, barikade terbuka");
        move.Teleport(new Vector2(268f, 1f));
        await Wait(0.5f);
        Check(sb, brute.InBattle, "masuk lagi → Boss Battle mulai lagi");
        return sb.ToString();
    }
}
