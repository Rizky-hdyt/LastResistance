using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Weapons;
using LastResistance.Enemies;
using LastResistance.Lives;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

// Uji Play mode revisi 13 Desember 2026: menu (start → menu map), tembakan 5 arah, checkpoint bisa dilewati mundur,
// rentetan 3 peluru Soldier, kecepatan zombie. Argumen: menu | tembak | checkpoint | musuh.
public static class UjiRevisi13Des
{
    static async Task Wait(float s) { float end = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < end) await Task.Yield(); }

    static string Anim(PlayerMovement p)
    {
        var a = p.GetComponentInChildren<Animator>();
        var info = a.GetCurrentAnimatorStateInfo(0);
        foreach (var n in new[] { "Shot", "ShotUp", "ShotUpDiag", "ShotDownDiag", "ShotDown", "AimUp", "AimUpDiag", "AimFwd", "AimDownDiag", "AimDown",
                     "RunShot", "RunShotUp", "RunShotUpDiag", "RunShotDownDiag", "Idle", "GunIdle", "Run", "GunRun", "Jump", "Fall", "GunJump", "GunFall" })
            if (info.IsName(n)) return n;
        return "?";
    }

    static void DisableEnemies()
    {
        foreach (var mb in Object.FindObjectsByType<MonoBehaviour>())
            if (mb is Zombie || mb is Soldier || mb is LastResistance.Level.FallingDebris) mb.gameObject.SetActive(false);
    }

    // Tembak dengan J + tombol arah, lalu baca arah peluru baru.
    static async Task<string> Shoot(PlayerMovement p, Key[] keys, float waitBefore = 0.8f)
    {
        var kb = InputSystem.GetDevice<Keyboard>();
        var before = Object.FindObjectsByType<Projectile>().ToList();
        var w = p.GetComponent<PlayerWeapons>();
        int mag0 = w.ActiveRanged != null ? w.ActiveRanged.ammoInMagazine : -1;
        InputSystem.QueueStateEvent(kb, new KeyboardState(keys));
        await Wait(0.12f);
        string anim = Anim(p);
        var after = Object.FindObjectsByType<Projectile>().Where(pr => !before.Contains(pr)).ToList();
        int mag1 = w.ActiveRanged != null ? w.ActiveRanged.ammoInMagazine : -1;
        InputSystem.QueueStateEvent(kb, new KeyboardState());
        string dirs = string.Join(" ", after.Select(pr => { var v = (Vector2)pr.transform.right; float a = Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg; return $"{a:0}°"; }));
        string from = after.Count > 0 ? $"dari {(Vector2)after[0].transform.position - (Vector2)p.transform.position}" : "";
        await Wait(waitBefore);
        return $"{string.Join("+", keys)}: magazine {mag0}→{mag1}, {after.Count} peluru {dirs} {from}, animasi {anim}, pose {p.GetComponent<PlayerGun>().AimPose}";
    }

    public static async Task<string> Run(string test)
    {
        var log = new StringBuilder();
        if (test == "menu")
        {
            SceneManager.LoadScene("MainMenu"); await Wait(1.5f);
            var start = Object.FindObjectsByType<UnityEngine.UI.Button>().First(b => b.GetComponentInChildren<UnityEngine.UI.Text>(true)?.text.Trim() == "START GAME");
            start.onClick.Invoke(); await Wait(1.5f);
            log.AppendLine($"Setelah START GAME: scene {SceneManager.GetActiveScene().name}, profil {LastResistance.Meta.PlayerSession.Username}");
            var menu = Object.FindAnyObjectByType<LastResistance.UI.ArenaSelectMenu>();
            foreach (var t in menu.GetComponentsInChildren<UnityEngine.UI.Text>(true).Where(t => t.gameObject.activeInHierarchy && !string.IsNullOrWhiteSpace(t.text)))
                log.AppendLine($"  teks: {t.text.Replace("\n", " / ")}");
            UnityEditor.EditorApplication.isPaused = true;
            return log.ToString();
        }

        SceneManager.LoadScene("Level1_RuinedCity"); await Wait(5f); // intro area mengunci input beberapa detik
        var player = Object.FindAnyObjectByType<PlayerMovement>();
        if (test == "tembak")
        {
            DisableEnemies();
            player.Teleport(new Vector2(29f, 2.9f)); await Wait(1f);
            log.AppendLine(await Shoot(player, new[] { Key.J }));
            log.AppendLine(await Shoot(player, new[] { Key.J, Key.W }));
            log.AppendLine("  " + await Shoot(player, new[] { Key.J, Key.S }));
            // Sambil lari ke kanan + W = serong atas.
            log.AppendLine(await Shoot(player, new[] { Key.D, Key.J, Key.W }));
            // Di udara + S = lurus bawah.
            player.Teleport(new Vector2(31f, 9f)); await Wait(0.15f);
            log.AppendLine("di udara " + await Shoot(player, new[] { Key.J, Key.S }, 0.1f));
            await Wait(1f);
            // Mouse: kursor di atas pemain lalu klik kiri.
            var mouse = InputSystem.GetDevice<Mouse>();
            var cam = Camera.main;
            player.Teleport(new Vector2(29f, 2.9f)); await Wait(1f);
            foreach (var (name, off) in new[] { ("kursor atas", new Vector2(0.2f, 6f)), ("kursor serong atas kiri", new Vector2(-4f, 4f)), ("kursor kanan", new Vector2(6f, 1f)) })
            {
                Vector2 screen = cam.WorldToScreenPoint((Vector2)player.transform.position + off);
                InputSystem.QueueStateEvent(mouse, new MouseState { position = screen });
                await Wait(0.15f);
                var before = Object.FindObjectsByType<Projectile>().ToList();
                InputSystem.QueueStateEvent(mouse, new MouseState { position = screen, buttons = 1 });
                await Wait(0.12f);
                string anim = Anim(player);
                InputSystem.QueueStateEvent(mouse, new MouseState { position = screen });
                var after = Object.FindObjectsByType<Projectile>().Where(pr => !before.Contains(pr)).ToList();
                string dirs = string.Join(" ", after.Select(pr => { var v = (Vector2)pr.transform.right; return $"{Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg:0}°"; }));
                log.AppendLine($"{name}: {after.Count} peluru {dirs}, animasi {anim}");
                await Wait(0.8f);
            }
            UnityEditor.EditorApplication.isPaused = false;
            return log.ToString();
        }
        if (test == "checkpoint")
        {
            DisableEnemies();
            var cp = Object.FindObjectsByType<Checkpoint>().First(c => c.name == "Checkpoint_CP1");
            player.Teleport((Vector2)cp.transform.position + new Vector2(1.5f, 1f)); await Wait(0.5f);
            player.Teleport((Vector2)cp.transform.position + new Vector2(-0.2f, 1f)); await Wait(0.3f);
            player.Teleport((Vector2)cp.transform.position + new Vector2(1.5f, 1f)); await Wait(0.5f);
            log.AppendLine($"CP1 aktif {cp.IsActive}, checkpoint sekarang {LivesManager.Instance.CurrentCheckpoint?.name}");
            var kb = InputSystem.GetDevice<Keyboard>();
            float x0 = player.transform.position.x;
            InputSystem.QueueStateEvent(kb, new KeyboardState(Key.A));
            await Wait(1.2f);
            InputSystem.QueueStateEvent(kb, new KeyboardState());
            log.AppendLine($"Jalan ke kiri 1,2 s dari x {x0:0.0}: sekarang x {player.transform.position.x:0.0} (CP1 di x {cp.transform.position.x:0.0}); lewat mundur: {player.transform.position.x < cp.transform.position.x - 2f}");
            return log.ToString();
        }
        if (test == "musuh")
        {
            var soldier = Object.FindObjectsByType<Soldier>().OrderBy(s => s.transform.position.x).First();
            foreach (var z in Object.FindObjectsByType<Zombie>()) z.gameObject.SetActive(false);
            foreach (var s in Object.FindObjectsByType<Soldier>()) if (s != soldier) s.gameObject.SetActive(false);
            var hp = player.GetComponent<LastResistance.Health.PlayerHealth>();
            player.Teleport((Vector2)soldier.transform.position + new Vector2(-6f, 1f)); await Wait(0.3f);
            var times = new System.Collections.Generic.List<float>();
            var seen = new System.Collections.Generic.HashSet<EnemyBullet>();
            float t0 = Time.time;
            while (Time.time - t0 < 4f)
            {
                foreach (var b in Object.FindObjectsByType<EnemyBullet>()) if (seen.Add(b)) times.Add(Time.time - t0);
                await Task.Yield();
            }
            log.AppendLine($"Soldier {soldier.name} ({soldier.Data.name}, jeda {soldier.Data.fireInterval}): peluru muncul pada " + string.Join(", ", times.Select(t => $"{t:0.00}")));

            // Zombie: kecepatan mengejar.
            foreach (var s in Object.FindObjectsByType<Soldier>()) s.gameObject.SetActive(false);
            var zombie = Object.FindObjectsByType<Zombie>(FindObjectsInactive.Include).OrderBy(z => z.transform.position.x).First();
            zombie.gameObject.SetActive(true);
            player.Teleport((Vector2)zombie.transform.position + new Vector2(-6f, 1f)); await Wait(0.6f);
            float zx = zombie.transform.position.x; await Wait(0.5f);
            log.AppendLine($"Zombie {zombie.name}: bergerak {Mathf.Abs(zombie.transform.position.x - zx) / 0.5f:0.0} tile/detik (data {zombie.GetComponent<Zombie>().GetType().Name})");
            return log.ToString();
        }
        return "tes tidak dikenal";
    }

    static bool mode(string t) => true;
}
