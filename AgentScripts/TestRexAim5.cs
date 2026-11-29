using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Player;
using LastResistance.Weapons;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

// Uji Rex bidik 5 arah: tiap senjata, kursor ke 5 arah (dan ke belakang), cek pose badan atas, posisi laras, dan arah peluru.
// mode "check" = semua cek; mode "shot" = bidik (dx, dy) dengan senjata ke-n lalu bekukan untuk screenshot.
public static class TestRexAim5
{
    static async Task W(float s) { float e = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < e) await Task.Yield(); }

    public static async Task<string> Run(string mode, int weapon, float dx, float dy)
    {
        var sb = new StringBuilder();
        bool keepMouse = false;
        if (SceneManager.GetActiveScene().name != "Level1_RuinedCity" || Object.FindAnyObjectByType<PlayerMovement>() == null)
        {
            SceneManager.LoadScene("Level1_RuinedCity");
            await W(1.5f);
        }
        var move = Object.FindAnyObjectByType<PlayerMovement>();
        var weapons = move.GetComponent<PlayerWeapons>();
        var gun = move.GetComponent<PlayerGun>();
        var names = new[] { "Weapon_Pistol_Common", "Weapon_Rifle_Common", "Weapon_Shotgun_Common" };
        var datas = names.Select(n => AssetDatabase.LoadAssetAtPath<RangedWeaponData>($"Assets/_Project/Data/{n}.asset")).ToArray();
        move.Teleport(new Vector2(20f, 1f));
        await W(0.6f);

        var s = InputSystem.settings;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        var mouse = InputSystem.AddDevice<Mouse>("AgentAimMouse");
        var upper = move.transform.Find("Visual/BadanAtas").GetComponent<SpriteRenderer>();
        var muzzle = move.transform.Find("Visual/BadanAtas/Muzzle");
        try
        {
            async Task Aim(float x, float y, bool fire = false)
            {
                var shoulder = move.transform.Find("AimPivot").position;
                var pos = (Vector2)Camera.main.WorldToScreenPoint(shoulder + new Vector3(x, y, 0f));
                InputSystem.QueueStateEvent(mouse, new MouseState { position = pos }); await W(0.12f);
                if (fire) { InputSystem.QueueStateEvent(mouse, new MouseState { position = pos }.WithButton(MouseButton.Left, true)); await W(0.03f); }
            }
            async Task Equip(int i)
            {
                // Kosongkan slot lalu beri senjata i di slot pertama.
                while (weapons.GetRanged(0) != null) weapons.DropRanged(0);
                while (weapons.GetRanged(1) != null) weapons.DropRanged(1);
                weapons.TryAddWeapon(datas[i], datas[i].magazineSize);
                weapons.Select(WeaponSlot.Ranged1);
                await W(0.2f);
            }

            if (mode == "shot")
            {
                await Equip(weapon);
                await Aim(dx, dy, true);
                await W(0.02f);
                keepMouse = true; gun.enabled = false; move.GetComponent<PlayerFacing>().enabled = false; // bekukan pose untuk screenshot (Cleanup menyalakan lagi)
                await W(0.2f);
                EditorApplication.isPaused = false; // biar game view tergambar saat capture, lalu tahan lagi lewat timeScale
                Time.timeScale = 0f;
                return $"pose {gun.AimPose}, sprite {upper.sprite.name}, laras {muzzle.position}";
            }

            // Pemanasan: tunggu sampai kursor dari mouse uji benar-benar terbaca (perangkat baru butuh beberapa frame).
            var facingW = move.GetComponent<PlayerFacing>();
            for (int tries = 0; tries < 30; tries++) { await Aim(5f, 0.1f * (tries % 2)); if (facingW.CursorWorldPosition.x > move.transform.position.x + 3f) break; }
            int ok = 0, total = 0;
            void Check(bool c, string what) { total++; if (c) ok++; else sb.AppendLine("GAGAL: " + what); }
            var dirs = new[] { (0.2f, 5f, 0), (3f, 3f, 1), (5f, 0f, 2), (3f, -3f, 3), (0.2f, -5f, 4) };
            for (int w = 0; w < 3; w++)
            {
                await Equip(w);
                Check(upper.enabled, $"{names[w]} badan atas tampil");
                foreach (var (x, y, pose) in dirs)
                {
                    await Aim(x, y);
                    Check(gun.AimPose == pose, $"{names[w]} kursor ({x},{y}) → pose {gun.AimPose}, harus {pose}");
                    Check(upper.sprite == datas[w].aimSprites[pose], $"{names[w]} sprite {upper.sprite?.name}");
                    Vector2 rel = muzzle.position - move.transform.Find("Visual").position;
                    Vector2 want = datas[w].aimMuzzles[pose];
                    Check(Mathf.Abs(rel.x - want.x) < 0.05f && Mathf.Abs(rel.y - want.y) < 0.1f, $"{names[w]} pose {pose} laras {rel} vs {want}");
                }
                // Kursor di kiri: badan berbalik saat menembak, laras di kiri.
                int before = Object.FindObjectsByType<Projectile>().Length;
                await Aim(-5f, 0f, true);
                InputSystem.QueueStateEvent(mouse, new MouseState { position = mouse.position.ReadValue() }); await W(0.05f);
                Check(muzzle.position.x < move.transform.position.x, $"{names[w]} tembak ke kiri: laras di kiri");
                var shots = Object.FindObjectsByType<Projectile>();
                Check(shots.Length > before, $"{names[w]} peluru keluar");
                Check(shots.All(p => p.transform.position.x < move.transform.position.x + 0.1f), $"{names[w]} peluru ke kiri");
                await W(0.8f);
            }
            sb.Insert(0, $"{ok}/{total} OK\n");
            return sb.ToString();
        }
        finally
        {
            if (keepMouse) { foreach (var d in InputSystem.devices.ToArray()) if (d is Mouse && !d.name.StartsWith("Agent")) InputSystem.DisableDevice(d); }
            else Cleanup();
        }
    }

    // Lepas mouse uji dan kembalikan pengaturan input.
    public static string Cleanup()
    {
        var s = InputSystem.settings;
        foreach (var d in InputSystem.devices.ToArray()) if (d.name.StartsWith("Agent")) InputSystem.RemoveDevice(d);
        foreach (var d in InputSystem.devices.ToArray()) if (!d.enabled) InputSystem.EnableDevice(d);
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.PointersAndKeyboardsRespectGameViewFocus;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.ResetAndDisableNonBackgroundDevices;
        Time.timeScale = 1f;
        var g = Object.FindAnyObjectByType<PlayerGun>(FindObjectsInactive.Include); if (g != null) { g.enabled = true; g.GetComponent<PlayerFacing>().enabled = true; }
        return "ok";
        }
    }
