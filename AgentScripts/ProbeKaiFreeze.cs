using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using LastResistance.Player;
using LastResistance.Weapons;
using UnityEditor;
using UnityEngine;
public static class ProbeKaiFreeze
{
    public static async Task<string> Run()
    {
        var player = Object.FindAnyObjectByType<PlayerMovement>();
        var gun = player.GetComponent<PlayerGun>(); var w = player.GetComponent<PlayerWeapons>();
        var sr = player.GetComponentsInChildren<SpriteRenderer>().First(s => s.GetComponent<Animator>() != null);
        var shoot = typeof(PlayerGun).GetMethod("Shoot", BindingFlags.NonPublic | BindingFlags.Instance);
        for (int i = 0; i < 4; i++) { w.GetRanged(0).ammoInMagazine = 30; shoot.Invoke(gun, new object[] { w.GetRanged(0), true }); await Task.Delay(110); }
        w.GetRanged(0).ammoInMagazine = 30; shoot.Invoke(gun, new object[] { w.GetRanged(0), true });
        await Task.Delay(70);
        EditorApplication.isPaused = true;
        return sr.sprite.name;
    }
}
