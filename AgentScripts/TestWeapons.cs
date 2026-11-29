using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Core;
using LastResistance.Enemies;
using LastResistance.Health;
using LastResistance.Level;
using LastResistance.Lives;
using LastResistance.Meta;
using LastResistance.Player;
using LastResistance.UI;
using LastResistance.Weapons;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Uji senjata tambahan (GDD 4.1, 4.2, Tabel Data 3–4) dan masuk level: rifle dari peti S3 (+3 granat), tembakan otomatis,
// tukar senjata saat slot penuh di peti shotgun, pickup senjata, butir shotgun, granat ke Soldier/Mutant, respawn.
public static class TestWeapons
{
    static Keyboard kb;
    static async Task W(float s) { float e = Time.time + s; while (Time.time < e) await Task.Yield(); }
    static void Keys(params Key[] k) => InputSystem.QueueStateEvent(kb, new KeyboardState(k));
    static string Loadout(PlayerWeapons w) => $"slot1 {w.GetRanged(0)?.data.weaponName ?? "-"} ({w.GetRanged(0)?.ammoInMagazine}), slot2 {w.GetRanged(1)?.data.weaponName ?? "-"} ({w.GetRanged(1)?.ammoInMagazine}), dipegang {w.ActiveSlot}";

    public static async Task<string> Run(string step)
    {
        var sb = new StringBuilder();
        var s = InputSystem.settings;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        kb = InputSystem.AddDevice<Keyboard>("AgentWeaponKb");
        var move = Object.FindAnyObjectByType<PlayerMovement>();
        var weapons = move.GetComponent<PlayerWeapons>();
        var grenades = move.GetComponent<PlayerGrenade>();
        var gun = move.GetComponent<PlayerGun>();
        var hp = move.GetComponent<PlayerHealth>();
        var chests = Object.FindObjectsByType<WeaponChest>(FindObjectsSortMode.None);
        WeaponChest Chest(string name) => chests.First(c => c.name == name);
        try
        {
            if (step == "intro")
            {
                var timer = Object.FindAnyObjectByType<AreaTimer>();
                sb.AppendLine($"Masuk level: animasi aktif={LevelIntro.Active}, timer jalan={timer.IsRunning} ({timer.Elapsed:0.00} s), input gameplay {(InputSystem.actions.FindActionMap("Gameplay").enabled ? "aktif" : "terkunci")}, ukuran kamera {Camera.main.orthographicSize:0.00}");
                float t0 = Time.time;
                while (LevelIntro.Active && Time.time - t0 < 8f) await Task.Yield();
                await W(0.2f);
                sb.AppendLine($"Selesai setelah {Time.time - t0:0.0} s: timer jalan={timer.IsRunning} ({timer.Elapsed:0.00} s), input {(InputSystem.actions.FindActionMap("Gameplay").enabled ? "aktif" : "terkunci")}, ukuran kamera {Camera.main.orthographicSize:0.00} (harap 5,63)");
            }
            else if (step == "rifle")
            {
                while (LevelIntro.Active) await Task.Yield();
                foreach (var m in Object.FindObjectsByType<Mutant>(FindObjectsInactive.Exclude)) m.gameObject.SetActive(false);
                foreach (var so in Object.FindObjectsByType<Soldier>(FindObjectsInactive.Exclude)) so.gameObject.SetActive(false);
                Chest("WeaponChest_Awal").Interact(move.gameObject);
                move.Teleport(new Vector2(132f, 1.02f)); await W(0.4f);
                Chest("WeaponChest_Rifle").Interact(move.gameObject);
                sb.AppendLine($"Peti S3: {Loadout(weapons)}, cadangan rifle {weapons.GetReserve(AmmoType.Rifle)}, granat {grenades.Count}, petunjuk \"{HintBanner.CurrentText}\"");
                Keys(Key.Digit3); await W(0.1f); Keys(); await W(0.2f);
                var arm = move.transform.Find("Visual/BadanAtas").GetComponent<SpriteRenderer>();
                sb.AppendLine($"Tombol 3 → dipegang {weapons.ActiveSlot} ({weapons.ActiveRanged?.data.weaponName}), lengan {arm.sprite.name}, laras {move.transform.Find("Visual/BadanAtas/Muzzle").localPosition}");
                int before = weapons.ActiveRanged.ammoInMagazine;
                Keys(Key.J); await W(1.0f); Keys(); await W(0.2f);
                sb.AppendLine($"Tahan J 1 detik (otomatis, jeda 0,12): magazine {before} → {weapons.ActiveRanged.ammoInMagazine} (harap ±8–9 tembakan)");
            }
            else if (step == "swap")
            {
                // Slot penuh (pistol + rifle), memegang rifle → peti shotgun menukar rifle; rifle jatuh sebagai pickup.
                move.Teleport(new Vector2(163.5f, 1.02f)); await W(0.4f);
                weapons.Select(WeaponSlot.Ranged2);
                Chest("WeaponChest_Shotgun").Interact(move.gameObject);
                var pick = Object.FindObjectsByType<WeaponPickup>(FindObjectsSortMode.None).FirstOrDefault();
                sb.AppendLine($"Peti shotgun (slot penuh, pegang rifle): {Loadout(weapons)}, pickup {pick?.Data.weaponName} isi {pick?.Ammo} di ({pick?.transform.position.x:0.0}, {pick?.transform.position.y:0.00}), petunjuk \"{HintBanner.CurrentText}\"");
                int pellets0 = Object.FindObjectsByType<Projectile>(FindObjectsSortMode.None).Length;
                Keys(Key.J); await W(0.05f); Keys(); await W(0.05f);
                int pellets = Object.FindObjectsByType<Projectile>(FindObjectsSortMode.None).Length - pellets0;
                sb.AppendLine($"Satu tembakan shotgun: {pellets} butir (harap 5), magazine {weapons.ActiveRanged.ammoInMagazine}/6");
                await W(0.8f);
                // Ambil rifle lagi dari pickup: shotgun yang dipegang ditukar.
                pick.Interact(move.gameObject);
                var picks = Object.FindObjectsByType<WeaponPickup>(FindObjectsSortMode.None);
                sb.AppendLine($"Ambil pickup rifle: {Loadout(weapons)}, pickup sekarang: {string.Join(", ", picks.Select(p => p.Data.weaponName))}");
                // Pegang melee + slot penuh → tidak bisa mengambil.
                weapons.Select(WeaponSlot.Melee);
                picks.First().Interact(move.gameObject);
                sb.AppendLine($"Pegang melee lalu E di pickup: {Loadout(weapons)} | \"{HintBanner.CurrentText}\"");
            }
            else if (step == "grenade")
            {
                // Granat ke Soldier S4 (HP 30) dan Mutant 4 (HP 45): damage 50 → keduanya kalah.
                foreach (var m in Object.FindObjectsByType<Mutant>(FindObjectsInactive.Include)) m.gameObject.SetActive(m.name == "Mutant_4");
                foreach (var so in Object.FindObjectsByType<Soldier>(FindObjectsInactive.Include)) so.gameObject.SetActive(so.name == "Soldier_S4");
                foreach (var st in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Exclude).OfType<ICheckpointState>()) if (st is Mutant || st is Soldier) st.RestoreState();
                var f = typeof(PlayerHealth).GetField("invulnerableUntil", BindingFlags.NonPublic | BindingFlags.Instance); f.SetValue(hp, float.MaxValue);
                move.Teleport(new Vector2(151.5f, 1.02f)); await W(0.3f);
                var soldier = Object.FindObjectsByType<Soldier>(FindObjectsSortMode.None).First(x => x.name == "Soldier_S4");
                var mutant = Object.FindObjectsByType<Mutant>(FindObjectsSortMode.None).First(x => x.name == "Mutant_4");
                int g0 = grenades.Count;
                bool thrown = grenades.TryThrow(new Vector2(157.5f, 0.5f));
                float t0 = Time.time; bool sawExplosion = false;
                while (Time.time - t0 < 2.5f) { sawExplosion |= Object.FindObjectsByType<SpriteFlipbook>(FindObjectsSortMode.None).Length > 0; await Task.Yield(); }
                sb.AppendLine($"Lempar granat ke x 157,5: dilempar={thrown}, granat {g0} → {grenades.Count}, ledakan terlihat={sawExplosion}, Mutant_4 mati={mutant.IsDead} (HP {mutant.HP}), Soldier_S4 mati={soldier.IsDead} (HP {soldier.HP})");
                f.SetValue(hp, float.NegativeInfinity);
            }
            else if (step == "pose_rifle")
            {
                // Screenshot: Rex menembakkan rifle ke arah Mutant 4 dan Soldier S4.
                while (LevelIntro.Active) await Task.Yield();
                var f = typeof(PlayerHealth).GetField("invulnerableUntil", BindingFlags.NonPublic | BindingFlags.Instance); f.SetValue(hp, float.MaxValue);
                if (weapons.GetRanged(0) == null) Chest("WeaponChest_Awal").Interact(move.gameObject);
                if (weapons.KeyOf(Chest("WeaponChest_Rifle").Weapon) == 0) Chest("WeaponChest_Rifle").Interact(move.gameObject);
                weapons.Select(WeaponSlot.Ranged2);
                move.Teleport(new Vector2(149.5f, 1.02f)); await W(0.6f);
                Keys(Key.J); await W(0.42f);
                Debug.Break();
                Keys();
                sb.AppendLine($"Dibekukan: {Loadout(weapons)}, peluru di layar {Object.FindObjectsByType<Projectile>(FindObjectsSortMode.None).Length}");
            }
            else if (step == "pose_shotgun")
            {
                var f = typeof(PlayerHealth).GetField("invulnerableUntil", BindingFlags.NonPublic | BindingFlags.Instance); f.SetValue(hp, float.MaxValue);
                move.Teleport(new Vector2(163.5f, 1.02f)); await W(0.5f);
                weapons.Select(WeaponSlot.Ranged2);
                if (!Chest("WeaponChest_Shotgun").IsOpened) Chest("WeaponChest_Shotgun").Interact(move.gameObject);
                await W(0.8f);
                Keys(Key.J); await W(0.09f);
                Debug.Break();
                Keys();
                sb.AppendLine($"Dibekukan: {Loadout(weapons)}, butir di layar {Object.FindObjectsByType<Projectile>(FindObjectsSortMode.None).Length}, petunjuk \"{HintBanner.CurrentText}\"");
            }
            else if (step == "pose_grenade")
            {
                foreach (var m in Object.FindObjectsByType<Mutant>(FindObjectsInactive.Include)) if (m.name == "Mutant_4") { m.gameObject.SetActive(true); m.RestoreState(); }
                var f = typeof(PlayerHealth).GetField("invulnerableUntil", BindingFlags.NonPublic | BindingFlags.Instance); f.SetValue(hp, float.MaxValue);
                if (grenades.Count == 0) grenades.Add(1);
                move.Teleport(new Vector2(148f, 1.02f)); await W(0.4f);
                grenades.TryThrow(new Vector2(155f, 0.6f));
                float t0 = Time.time;
                while (Object.FindObjectsByType<SpriteFlipbook>(FindObjectsSortMode.None).Length == 0 && Time.time - t0 < 3f) await Task.Yield();
                await W(0.1f);
                Debug.Break();
                var mutant = Object.FindObjectsByType<Mutant>(FindObjectsSortMode.None).First(x => x.name == "Mutant_4");
                sb.AppendLine($"Dibekukan saat ledakan: Mutant_4 mati={mutant.IsDead} (HP {mutant.HP}), granat {grenades.Count}");
            }
            else if (step == "respawn")
            {
                // Respawn di CP3: senjata, granat, dan peti kembali seperti saat checkpoint; pickup yang muncul setelahnya hilang.
                var lives = LivesManager.Instance;
                int pickupsBefore = Object.FindObjectsByType<WeaponPickup>(FindObjectsSortMode.None).Length;
                foreach (var st in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include).OfType<ICheckpointState>()) st.RestoreState();
                await W(0.2f);
                sb.AppendLine($"Pulih ke checkpoint terakhir: {Loadout(weapons)}, granat {grenades.Count}, pickup {pickupsBefore} → {Object.FindObjectsByType<WeaponPickup>(FindObjectsSortMode.None).Length}, peti shotgun terbuka={Chest("WeaponChest_Shotgun").IsOpened}");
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
