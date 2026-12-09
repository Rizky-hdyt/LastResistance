using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using LastResistance.Player;
using LastResistance.Weapons;
using UnityEngine;
public static class ProbeKaiBurst
{
    public static async Task<string> Run(int keyboard)
    {
        var player = Object.FindAnyObjectByType<PlayerMovement>();
        player.Teleport(new Vector2(12f, 1.01f));
        await Task.Delay(500);
        var gun = player.GetComponent<PlayerGun>(); var w = player.GetComponent<PlayerWeapons>();
        var sr = player.GetComponentsInChildren<SpriteRenderer>().First(s => s.GetComponent<Animator>() != null);
        var anim = sr.GetComponent<Animator>();
        var shoot = typeof(PlayerGun).GetMethod("Shoot", BindingFlags.NonPublic | BindingFlags.Instance);
        var seen = new List<string>();
        for (int i = 0; i < 45; i++)
        {
            w.GetRanged(0).ammoInMagazine = 30;
            shoot.Invoke(gun, new object[] { w.GetRanged(0), keyboard == 1 });
            await Task.Delay(60);
            seen.Add($"{sr.sprite.name}/{(anim.GetCurrentAnimatorClipInfo(0).FirstOrDefault().clip?.name)}/flipX {sr.flipX} scaleX {sr.transform.lossyScale.x:0}");
            await Task.Delay(60);
        }
        return string.Join(" | ", seen.Distinct());
    }
}
