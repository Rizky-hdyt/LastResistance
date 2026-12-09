using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using LastResistance.Weapons;
using UnityEngine;
public static class ProbeShot
{
    public static async Task<string> Run()
    {
        var gun = Object.FindAnyObjectByType<PlayerGun>();
        var w = gun.GetComponent<PlayerWeapons>();
        var slot = w.GetRanged(0);
        var shoot = typeof(PlayerGun).GetMethod("Shoot", BindingFlags.NonPublic | BindingFlags.Instance);
        shoot.Invoke(gun, new object[] { slot, true }); // tembakan keyboard: ke arah hadap
        await Task.Delay(50);
        var bullets = Object.FindObjectsByType<Projectile>(FindObjectsSortMode.None);
        var dirs = bullets.Select(b => b.GetComponent<Rigidbody2D>() is Rigidbody2D rb ? rb.linearVelocity : Vector2.zero)
                          .Select(v => $"({v.x:0.0},{v.y:0.0})");
        var anim = gun.transform.Find("Visual").GetComponent<Animator>();
        bool shotAnim = anim.GetCurrentAnimatorStateInfo(0).IsName("Shot");
        string before = $"mag {slot.ammoInMagazine}, peluru {bullets.Length}: {string.Join(" ", dirs)}, anim Shot {shotAnim}";
        bool up = w.TryUpgrade();
        string after = $"upgrade {up} -> {w.GetRanged(0).data.weaponName} {w.GetRanged(0).data.rarity}, magSize {w.GetRanged(0).data.magazineSize}, level {w.WeaponLevel}";
        w.TryUpgrade(); bool third = w.TryUpgrade();
        return before + " | " + after + " | upgrade ke-3 (sudah Rare) " + third + " | drop " + w.DropRanged(0);
    }
}
