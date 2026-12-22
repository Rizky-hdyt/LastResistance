using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Bosses;
using LastResistance.Combat;
using LastResistance.Core;
using LastResistance.Health;
using LastResistance.Level;
using LastResistance.Lives;
using LastResistance.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Uji musik (GDD 8.2, 22 Desember 2026), Play mode, tidak menyimpan scene. Argumen:
//  "menu"  : angin di layar pembuka, lalu musik di Main Menu.
//  "1|2|3" : musik area -> boss -> pemain mati (kembali ke musik area) -> bertarung lagi -> boss kalah -> pintu keluar (jingle).
public static class UjiMusik
{
    static float Now => Time.realtimeSinceStartup;
    static async Task Wait(float s) { float end = Now + s; while (Now < end) await Task.Yield(); }
    static async Task<bool> Until(System.Func<bool> ok, float max) { float end = Now + max; while (!ok()) { if (Now > end) return false; await Task.Yield(); } return true; }

    static string Keadaan()
    {
        var ga = Object.FindAnyObjectByType<GameAudio>();
        if (ga == null) return "tanpa GameAudio";
        var a = ga.GetComponents<AudioSource>();
        string F(AudioSource s) => $"{(s.clip ? s.clip.name : "-")} main={s.isPlaying} vol={s.volume:0.00} t={s.time:0.0}s";
        return $"area[{F(a[0])}] boss[{F(a[1])}] sfx={a.Skip(2).Count(x => x.isPlaying)}";
    }

    public static async Task<string> Run(string mode)
    {
        if (!EditorApplication.isPlaying) return "Harus dari Play mode";
        LastResistance.Meta.PlayerSession.Username = ""; // uji tidak menulis Ranking atau progres
        var log = new StringBuilder();
        void L(string s) => log.AppendLine(s + ": " + Keadaan());
        if (mode == "menu")
        {
            SceneManager.LoadScene("SplashScreen"); await Wait(1.5f);
            var w = Object.FindAnyObjectByType<LastResistance.UI.SplashScreen>().GetComponent<AudioSource>();
            log.AppendLine($"Pembuka 1,5 s: {w.clip.name} main={w.isPlaying} vol={w.volume:0.00}, AudioListener {Object.FindObjectsByType<AudioListener>().Length}");
            await Until(() => SceneManager.GetActiveScene().name == "MainMenu", 10f); await Wait(0.2f);
            log.AppendLine($"Masuk menu: angin main={(w != null && w.isPlaying)}"); await Wait(1f); L("Main Menu");
            return log.ToString();
        }
        SceneManager.LoadScene(new[] { "", "Level1_RuinedCity", "Level2_Factory", "Level3_ContaminatedZone" }[int.Parse(mode)]);
        await Wait(3f);
        foreach (var mb in Object.FindObjectsByType<MonoBehaviour>())
            if (mb is LastResistance.Enemies.Zombie || mb is LastResistance.Enemies.Soldier || mb is FallingDebris) mb.gameObject.SetActive(false);
        L("Awal level");
        var player = Object.FindAnyObjectByType<PlayerMovement>();
        var boss = (MonoBehaviour)Object.FindObjectsByType<MonoBehaviour>().First(m => m is IArenaBoss);
        var b = (IArenaBoss)boss; var lives = Object.FindAnyObjectByType<LivesManager>();
        var home = (Vector2)boss.transform.position;
        async Task Masuk() { player.Teleport(home + new Vector2(-6f, 0.5f)); await Until(() => b.InBattle, 3f); }
        await Masuk(); log.AppendLine($"Bertarung {b.InBattle} ({b.BossName})");
        await Wait(0.4f); L("  tengah peralihan"); await Wait(0.8f); L("  sesudah peralihan");
        lives.LoseLife(); await Wait(1.2f);
        log.AppendLine($"Mati, nyawa {lives.Lives}, bertarung {b.InBattle}"); L("  sesudah respawn");
        await Wait(1.5f); await Masuk(); await Wait(1f); log.AppendLine($"Bertarung lagi {b.InBattle}"); L("  musik boss");
        for (int i = 0; i < 200 && !b.IsDefeated; i++) { ((IDamageable)boss).TakeHit(b.MaxHP, (Vector2)boss.transform.position + Vector2.left, HitKind.Ranged); await Wait(0.05f); }
        await Wait(1.2f); log.AppendLine($"Boss kalah {b.IsDefeated}"); L("  musik area lagi");
        var exit = Object.FindObjectsByType<AreaExit>(FindObjectsInactive.Include).First();
        player.Teleport(exit.GetComponent<Collider2D>().bounds.center);
        await Until(() => AreaExit.AreaFinished, 3f); await Wait(0.1f);
        log.AppendLine($"Username kosong {LastResistance.Meta.PlayerSession.Username == ""}, area selesai {AreaExit.AreaFinished}"); L("  jingle");
        return log.ToString();
    }
}
