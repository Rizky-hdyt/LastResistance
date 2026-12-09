using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using LastResistance.Player;
using LastResistance.Weapons;
using UnityEngine;
public static class ProbeShot2
{
    public static async Task<string> Run()
    {
        var gun = Object.FindAnyObjectByType<PlayerGun>();
        var facing = gun.GetComponent<PlayerFacing>();
        typeof(PlayerFacing).GetProperty("Direction").SetValue(facing, 1);
        facing.Frozen = true;
        typeof(PlayerFacing).GetMethod("Apply", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(facing, null);
        await Task.Delay(100);
        var slot = gun.GetComponent<PlayerWeapons>().GetRanged(0);
        typeof(PlayerGun).GetMethod("Shoot", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(gun, new object[] { slot, true });
        var muzzle = gun.transform.Find("Visual").GetComponentsInChildren<Transform>(true).First(t => t.name.ToLower().Contains("muzzle"));
        var p0 = Object.FindObjectsByType<Projectile>().Select(b => (Vector2)b.transform.position).ToArray();
        await Task.Delay(120);
        var p1 = Object.FindObjectsByType<Projectile>().Select(b => (Vector2)b.transform.position).ToArray();
        facing.Frozen = false;
        return $"pemain {gun.transform.position}, laras {muzzle.position}, peluru awal {p0.Length}: {string.Join(" ", p0.Select(p => p.ToString("0.0")))} | 120ms: {p1.Length}: {string.Join(" ", p1.Select(p => p.ToString("0.0")))}";
    }
}
