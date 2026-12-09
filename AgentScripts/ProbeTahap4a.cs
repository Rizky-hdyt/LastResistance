using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using LastResistance.Enemies;
using LastResistance.Player;
using LastResistance.Weapons;
using UnityEditor;
using UnityEngine;
public static class ProbeTahap4a
{
    public static async Task<string> Run()
    {
        var w = Object.FindAnyObjectByType<PlayerWeapons>();
        var gun = w.GetComponent<PlayerGun>();
        var sp = AssetDatabase.LoadAssetAtPath<SpecialAmmoData>("Assets/_Project/Data/SpecialAmmo_Kejut.asset");
        int got = w.AddSpecialAmmo(sp, w.Character.specialAmmoRounds);
        bool sel = w.Select(WeaponSlot.Ranged2);
        var s2 = w.GetRanged(1);
        string a = $"terima {got}, pilih slot2 {sel}, mag {s2.ammoInMagazine}, cadangan {w.GetReserve(AmmoType.Kejut)}";

        // Zombie pertama: pemain 3 tile di kirinya, menghadap kanan, tembak.
        var z = Object.FindObjectsByType<Zombie>().OrderBy(q => q.transform.position.x).First();
        var rb = w.GetComponent<Rigidbody2D>();
        rb.position = new Vector2(z.transform.position.x - 3f, z.transform.position.y + 1.1f); rb.linearVelocity = Vector2.zero;
        var facing = w.GetComponent<PlayerFacing>();
        typeof(PlayerFacing).GetProperty("Direction").SetValue(facing, 1);
        await Task.Delay(200);
        float x0 = z.transform.position.x;
        typeof(PlayerGun).GetProperty("AimDirection").SetValue(gun, Vector2.right);
        typeof(PlayerGun).GetMethod("Shoot", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(gun, new object[] { s2, true });
        await Task.Delay(500);
        float x1 = z.transform.position.x;
        return a + $" | zombie x {x0:0.00} → {x1:0.00} (terdorong {x1 - x0:0.00} tile), state {z.CurrentState}, HP {z.HP}/{z.MaxHP}, mag slot2 {s2.ammoInMagazine}";
    }
}
