using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using LastResistance.Combat;
using LastResistance.Enemies;
using LastResistance.Health;
using LastResistance.Level;
using LastResistance.Player;
using LastResistance.Weapons;
using UnityEditor;
using UnityEngine;

// Uji mekanik 7c-1 di Ruined City saat Play: objek dimunculkan sementara (tidak disimpan ke scene).
public static class ProbeTahap7c
{
    static GameObject Spawn(string prefab, Vector2 at)
    {
        var go = (GameObject)Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/" + prefab));
        go.transform.position = at;
        return go;
    }

    public static async Task<string> Run(string step)
    {
        var player = Object.FindAnyObjectByType<PlayerMovement>();
        var hp = player.GetComponent<PlayerHealth>();
        var w = player.GetComponent<PlayerWeapons>();
        var gun = player.GetComponent<PlayerGun>();
        if (step == "wild")
        {
            player.Teleport(new Vector2(14f, 1.01f));
            var z = Spawn("Enemies/Wild_Zombie.prefab", new Vector2(22f, 0.02f)).GetComponent<Zombie>();
            await Task.Delay(500);
            z.TakeHit(z.MaxHP - 15, Vector2.zero, HitKind.Ranged);
            await Task.Delay(200);
            return $"Wild Zombie HP {z.HP}/{z.MaxHP}, mengamuk {z.IsRaging}, state {z.CurrentState}";
        }
        if (step == "grenade")
        {
            player.Teleport(new Vector2(14f, 1.01f));
            await Task.Delay(1500);
            int h0 = hp.CurrentHP;
            var s = Spawn("Enemies/Soldier_Granat.prefab", new Vector2(20f, 0.02f)).GetComponent<Soldier>();
            await Task.Delay(2600);
            return $"Soldier granat {s.CurrentState}; HP pemain {h0} → {hp.CurrentHP}";
        }
        if (step == "gas")
        {
            player.Teleport(new Vector2(14f, 1.01f));
            await Task.Delay(1200);
            int h0 = hp.CurrentHP;
            var g = Spawn("Level/Gas_Cloud.prefab", new Vector2(12.5f, 0f)).GetComponent<GasHazard>();
            await Task.Delay(1600);
            int h1 = hp.CurrentHP;
            g.SetDisabled(true);
            await Task.Delay(800);
            return $"kabut gas {h0} → {h1} dalam 1,6 s (tanpa dorongan); setelah katup {hp.CurrentHP}";
        }
        if (step == "core")
        {
            player.Teleport(new Vector2(14f, 1.01f));
            var zs = new[] { 18f, 20f, 22f }.Select(x => Spawn("Enemies/Zombie_Man.prefab", new Vector2(x, 0.02f)).GetComponent<Zombie>()).ToArray();
            await Task.Delay(300);
            var sp = AssetDatabase.LoadAssetAtPath<SpecialAmmoData>("Assets/_Project/Data/SpecialAmmo_Core.asset");
            w.AddSpecialAmmo(sp, w.Character.specialAmmoRounds);
            w.Select(WeaponSlot.Ranged2);
            typeof(PlayerFacing).GetProperty("Direction").SetValue(player.GetComponent<PlayerFacing>(), 1);
            typeof(PlayerGun).GetProperty("AimDirection").SetValue(gun, Vector2.right);
            typeof(PlayerGun).GetMethod("Shoot", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(gun, new object[] { w.GetRanged(1), true });
            await Task.Delay(500);
            return $"CORE menembus: HP zombie {string.Join(", ", zs.Select(z => z.IsDead ? "kalah" : $"{z.HP}/{z.MaxHP}"))}";
        }
        return "?";
    }
}
