using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using LastResistance.Enemies;
using LastResistance.Player;
using LastResistance.Weapons;
using UnityEditor;
using UnityEngine;

// Kai (pose Shot_2) menembak Wild Zombie dan Zombie Man dengan rifle, tembakan horizontal dari ujung laras baru.
public static class ProbeKaiShot2
{
    static GameObject Spawn(string p, Vector2 pos) => Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/" + p), pos, Quaternion.identity);

    public static async Task<string> Run(string target)
    {
        var player = Object.FindAnyObjectByType<PlayerMovement>();
        var gun = player.GetComponent<PlayerGun>();
        var w = player.GetComponent<PlayerWeapons>();
        player.Teleport(new Vector2(20f, 1.01f));
        var z = Spawn(target, new Vector2(25f, 0.02f)).GetComponent<Zombie>();

        await Task.Delay(150);
        typeof(PlayerFacing).GetProperty("Direction").SetValue(player.GetComponent<PlayerFacing>(), 1);
        typeof(PlayerGun).GetProperty("AimDirection").SetValue(gun, Vector2.right);
        int hp0 = z.HP;
        var shoot = typeof(PlayerGun).GetMethod("Shoot", BindingFlags.NonPublic | BindingFlags.Instance);
        for (int i = 0; i < 3; i++) { shoot.Invoke(gun, new object[] { w.GetRanged(0), true }); await Task.Delay(150); }
        await Task.Delay(150);
        string r = $"{w.Character.name} {target}: HP {hp0} → {(z.IsDead ? "kalah" : z.HP.ToString())}, magazine {w.GetRanged(0).ammoInMagazine}, HP pemain {player.GetComponent<LastResistance.Health.PlayerHealth>().CurrentHP}";
        if (!z.IsDead) Object.Destroy(z.gameObject);
        return r;
    }
}
