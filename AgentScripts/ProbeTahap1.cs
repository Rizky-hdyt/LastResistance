using System.Linq;
using LastResistance.Weapons;
using LastResistance.Player;
using UnityEngine;
public static class ProbeTahap1
{
    public static string Run()
    {
        var w = Object.FindAnyObjectByType<PlayerWeapons>();
        if (w == null) return "PlayerWeapons tidak ada";
        var r = w.GetRanged(0);
        var anim = w.transform.Find("Visual").GetComponent<Animator>();
        var st = anim.GetCurrentAnimatorStateInfo(0);
        string state = new[] { "Idle", "GunIdle", "Run", "GunRun", "Shot", "Reload", "Jump", "Fall" }.FirstOrDefault(s => st.IsName(s)) ?? st.shortNameHash.ToString();
        return $"slot aktif {w.ActiveSlot}, senjata {r?.data.weaponName} {r?.data.rarity} mag {r?.ammoInMagazine}, cadangan {w.GetReserve(AmmoType.Shotgun)}, level {w.WeaponLevel}/{w.MaxWeaponLevel}, " +
               $"anim {state}, sprite {w.transform.Find("Visual").GetComponent<SpriteRenderer>().sprite?.name}, time {Time.time:0.0}";
    }
}
