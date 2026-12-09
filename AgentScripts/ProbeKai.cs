using System.Reflection;
using System.Threading.Tasks;
using LastResistance.Health;
using LastResistance.Player;
using LastResistance.Weapons;
using UnityEngine;
public static class ProbeKai
{
    public static async Task<string> Run()
    {
        var w = Object.FindAnyObjectByType<PlayerWeapons>();
        var gun = w.GetComponent<PlayerGun>();
        var hp = w.GetComponent<PlayerHealth>();
        var anim = w.transform.Find("Visual").GetComponent<Animator>();
        var s = w.GetRanged(0);
        string a = $"HP {hp.CurrentHP}/{hp.MaxHP}, senjata {s.data.weaponName} {s.data.rarity} mag {s.ammoInMagazine} cadangan {w.GetReserve(s.ammo)}, melee {w.Melee.weaponName}, anim {anim.runtimeAnimatorController.name}";
        var shoot = typeof(PlayerGun).GetMethod("Shoot", BindingFlags.NonPublic | BindingFlags.Instance);
        for (int i = 0; i < 5; i++) { shoot.Invoke(gun, new object[] { s, true }); await Task.Delay(120); }
        var st = anim.GetCurrentAnimatorStateInfo(0);
        return a + $" | 5 tembakan: mag {s.ammoInMagazine}, pose Shot {st.IsName("Shot")}";
    }
}
