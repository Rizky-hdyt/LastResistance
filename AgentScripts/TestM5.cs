using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Combat;
using LastResistance.Health;
using LastResistance.Level;
using LastResistance.Lives;
using LastResistance.Player;
using LastResistance.Weapons;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Uji M5 di Play mode dengan keyboard dan mouse virtual.
public static class TestM5
{
    static Keyboard kb; static Mouse mouse;
    static PlayerMovement move; static PlayerWeapons weapons; static PlayerGun gun; static MeleeAttack melee;
    static PlayerHealth hp; static PlayerFacing facing; static WeaponChest chest;

    static async Task Wait(float s) { float e = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < e) await Task.Yield(); }
    static async Task Press(Key k) { InputSystem.QueueStateEvent(kb, new KeyboardState(k)); await Wait(0.05f); InputSystem.QueueStateEvent(kb, new KeyboardState()); await Wait(0.05f); }
    static void Cursor(Vector2 world)
    {
        var sp = Camera.main.WorldToScreenPoint(world);
        InputSystem.QueueStateEvent(mouse, new MouseState { position = sp });
    }
    static async Task Click()
    {
        var pos = mouse.position.ReadValue();
        InputSystem.QueueStateEvent(mouse, new MouseState { position = pos }.WithButton(MouseButton.Left, true));
        await Wait(0.04f);
        InputSystem.QueueStateEvent(mouse, new MouseState { position = pos });
        await Wait(0.04f);
    }
    static string Ammo() { var r = weapons.ActiveRanged; return r == null ? $"aktif {weapons.ActiveSlot}" : $"{r.data.weaponName} {r.ammoInMagazine}/{weapons.GetReserve(r.data.ammoType)}"; }

    public static async Task<string> Run()
    {
        var sb = new StringBuilder();
        var s = InputSystem.settings;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        kb = InputSystem.AddDevice<Keyboard>("AgentM5Keyboard");
        mouse = InputSystem.AddDevice<Mouse>("AgentM5Mouse");
        try
        {
            move = Object.FindAnyObjectByType<PlayerMovement>();
            weapons = move.GetComponent<PlayerWeapons>(); gun = move.GetComponent<PlayerGun>();
            melee = move.GetComponent<MeleeAttack>(); hp = move.GetComponent<PlayerHealth>(); facing = move.GetComponent<PlayerFacing>();
            chest = Object.FindAnyObjectByType<WeaponChest>();
            var prompt = chest.transform.Find("Prompt_E").gameObject;

            sb.AppendLine($"Awal: {Ammo()}, peti terbuka={chest.IsOpened}");

            // Melee
            move.Teleport(new Vector2(20f, 1.02f)); Cursor(new Vector2(25f, 1.5f)); await Wait(0.3f);
            await Press(Key.F);
            var box = melee.LastHitBox;
            await Press(Key.F); // masih jeda 0,4 s
            bool readyDuringCooldown = melee.IsReady;
            await Wait(0.45f);
            sb.AppendLine($"Melee: damage {melee.Damage} (harap 16), kotak x {box.xMin - 20f:0.00}..{box.xMax - 20f:0.00} dari tengah badan (harap 0,5..2,0), siap saat jeda={readyDuringCooldown} (harap False), siap setelah 0,45 s={melee.IsReady}");

            await Press(Key.Digit2);
            sb.AppendLine($"Tekan 2 tanpa senjata tembak: {Ammo()} (harap tetap Melee)");

            // Peti dan penanda [E]
            move.Teleport(new Vector2(39f, 1.02f)); await Wait(0.2f);
            bool promptFar = prompt.activeSelf;
            move.Teleport(new Vector2(43.2f, 1.02f)); await Wait(0.2f);
            bool promptNear = prompt.activeSelf;
            await Press(Key.E);
            await Wait(0.1f);
            sb.AppendLine($"Penanda [E]: jauh={promptFar} (harap False), dekat={promptNear} (harap True). Setelah E: {Ammo()} (harap Pistol 12/12), peti terbuka={chest.IsOpened}, penanda={prompt.activeSelf}");

            // Tembak ke kanan, ukur peluru
            Cursor(new Vector2(60f, 1.45f));
            await Wait(0.1f);
            await Click();
            var bullet = Object.FindAnyObjectByType<Projectile>();
            Vector3 start = bullet != null ? bullet.transform.position : Vector3.zero;
            float t0 = Time.time, lastX = start.x; Vector3 last = start;
            while (bullet != null) { last = bullet.transform.position; await Task.Yield(); }
            float travel = Vector3.Distance(start, last), dur = Time.time - t0;
            sb.AppendLine($"1 klik: {Ammo()} (harap 11/12). Peluru menempuh {travel:0.0} tile dalam {dur:0.00} s (harap ±10 tile, ±0,5 s → 20 tile/s)");

            // Jeda tembak 0,3 s: 5 klik dalam ±0,4 s
            int before = weapons.ActiveRanged.ammoInMagazine;
            for (int i = 0; i < 5; i++) await Click();
            int fired = before - weapons.ActiveRanged.ammoInMagazine;
            sb.AppendLine($"5 klik cepat (±0,4 s): {fired} tembakan (harap 2, jeda 0,3 s)");

            // Habiskan magazine → reload otomatis
            while (weapons.ActiveRanged.ammoInMagazine > 0) { await Click(); await Wait(0.27f); }
            await Wait(0.1f);
            bool autoReload = gun.IsReloading;
            await Wait(2.1f);
            sb.AppendLine($"Magazine habis → reload otomatis={autoReload}, setelah 2,1 s: {Ammo()} (harap 12/0)");

            // Reload batal saat ganti senjata
            weapons.AddAmmo(AmmoType.Pistol, 12);
            await Click(); await Wait(0.35f);
            await Press(Key.R);
            bool r1 = gun.IsReloading;
            await Press(Key.Digit1);
            sb.AppendLine($"R lalu tekan 1: reload mulai={r1}, setelah ganti={gun.IsReloading} (harap False), aktif {weapons.ActiveSlot}");
            await Click();
            await Wait(0.05f);
            sb.AppendLine($"Klik kiri saat melee aktif → melee jalan={!melee.IsReady} (harap True)");
            await Press(Key.Digit2); await Wait(0.45f);
            await Press(Key.R);
            bool r2 = gun.IsReloading;
            hp.TakeDamage(1, (Vector2)move.transform.position + Vector2.right);
            await Wait(0.05f);
            sb.AppendLine($"R lalu terkena serangan: reload mulai={r2}, setelah kena={gun.IsReloading} (harap False), {Ammo()}");

            // J menembak ke arah hadap
            Cursor(new Vector2(30f, 1.45f)); // kursor di kiri
            await Wait(0.4f);
            InputSystem.QueueStateEvent(kb, new KeyboardState(Key.D)); await Wait(0.2f); // jalan kanan → hadap kanan
            InputSystem.QueueStateEvent(kb, new KeyboardState(Key.D, Key.J)); await Wait(0.06f);
            var jb = Object.FindAnyObjectByType<Projectile>();
            float jdir = jb != null ? jb.transform.right.x : 0f;
            InputSystem.QueueStateEvent(kb, new KeyboardState()); await Wait(0.6f);
            sb.AppendLine($"J saat jalan ke kanan (kursor di kiri): peluru ke arah x {jdir:0.0} (harap +1)");

            // Respawn sebelum CP1 → senjata hilang, peti tertutup lagi
            var lives = LivesManager.Instance;
            hp.RestoreFull(); hp.TakeDamage(10000, Vector2.zero); await Wait(0.3f);
            sb.AppendLine($"Mati sebelum CP1: {Ammo()} (harap Melee, tanpa pistol), peti terbuka={chest.IsOpened} (harap False), nyawa {lives.Lives}");

            // Ambil lagi, lewati CP1, tembak 3, mati → kembali ke kondisi saat CP1
            move.Teleport(new Vector2(43.2f, 1.02f)); await Wait(0.2f);
            await Press(Key.E);
            InputSystem.QueueStateEvent(kb, new KeyboardState(Key.D));
            while (move.transform.position.x < 50f) await Task.Yield();
            InputSystem.QueueStateEvent(kb, new KeyboardState()); await Wait(0.2f);
            string atCp = Ammo();
            Cursor(new Vector2(60f, 1.45f)); await Wait(0.1f);
            for (int i = 0; i < 3; i++) { await Click(); await Wait(0.3f); }
            string afterShots = Ammo();
            hp.RestoreFull(); hp.TakeDamage(10000, Vector2.zero); await Wait(0.3f);
            sb.AppendLine($"Di CP1: {atCp}; tembak 3: {afterShots}; mati → {Ammo()} (harap sama dengan di CP1), peti terbuka={chest.IsOpened}");
        }
        catch (System.Exception e) { sb.AppendLine("ERROR: " + e); }
        finally
        {
            InputSystem.RemoveDevice(kb); InputSystem.RemoveDevice(mouse);
            s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.PointersAndKeyboardsRespectGameViewFocus;
            s.backgroundBehavior = InputSettings.BackgroundBehavior.ResetAndDisableNonBackgroundDevices;
        }
        return sb.ToString();
    }
}
