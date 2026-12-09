using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Enemies;
using LastResistance.Health;
using LastResistance.Level;
using LastResistance.Player;
using LastResistance.Weapons;
using UnityEditor;
using UnityEngine;

// Uji mekanik Tahap 7a di Ruined City saat Play: objek dimunculkan sementara (tidak disimpan ke scene).
public static class ProbeTahap7a
{
    static GameObject Spawn(string prefab, Vector2 at)
    {
        var go = (GameObject)Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/" + prefab));
        go.transform.position = at;
        return go;
    }

    public static async Task<string> Run(string step)
    {
        var sb = new StringBuilder();
        var player = Object.FindAnyObjectByType<PlayerMovement>();
        var hp = player.GetComponent<PlayerHealth>();
        var w = player.GetComponent<PlayerWeapons>();
        var gun = player.GetComponent<PlayerGun>();
        if (step == "chain")
        {
            player.Teleport(new Vector2(20f, 1.01f));
            var zs = new[] { 24f, 25.2f, 26.4f }.Select(x => Spawn("Enemies/Zombie_Woman.prefab", new Vector2(x, 0.02f)).GetComponent<Zombie>()).ToArray();
            await Task.Delay(400);
            var sp = AssetDatabase.LoadAssetAtPath<SpecialAmmoData>("Assets/_Project/Data/SpecialAmmo_Listrik.asset");
            w.AddSpecialAmmo(sp, w.Character.specialAmmoRounds);
            w.Select(WeaponSlot.Ranged2);
            typeof(PlayerFacing).GetProperty("Direction").SetValue(player.GetComponent<PlayerFacing>(), 1);
            typeof(PlayerGun).GetProperty("AimDirection").SetValue(gun, Vector2.right);
            string before = string.Join(", ", zs.Select(z => $"{z.HP}/{z.MaxHP}"));
            typeof(PlayerGun).GetMethod("Shoot", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(gun, new object[] { w.GetRanged(1), true });
            await Task.Delay(400);
            sb.Append($"Zombie Woman HP sebelum {before} → sesudah {string.Join(", ", zs.Select(z => z.IsDead ? "kalah" : $"{z.HP}"))}; ");
            var data = AssetDatabase.LoadAssetAtPath<ZombieData>("Assets/_Project/Data/Enemy_ZombieWoman.asset");
            sb.Append($"kecepatan {data.moveSpeed}, label HUD slot2 {w.GetRanged(1)?.special.displayName}");
        }
        else if (step == "turret")
        {
            player.Teleport(new Vector2(20f, 1.01f));
            await Task.Delay(300);
            int hp0 = hp.CurrentHP;
            var t = Spawn("Level/Turret.prefab", new Vector2(28f, 1.3f)).GetComponent<Turret>();
            await Task.Delay(2200);
            int hp1 = hp.CurrentHP;
            t.Shock(3f);
            bool activeAfterShock = t.IsActive;
            t.TakeHit(999, Vector2.zero, LastResistance.Combat.HitKind.Ranged);
            sb.Append($"HP pemain {hp0} → {hp1} (kena turret), aktif setelah Listrik {activeAfterShock}, hancur {t.IsDestroyed}");
        }
        else if (step == "electric")
        {
            player.Teleport(new Vector2(14f, 1.01f));
            await Task.Delay(1500); // tunggu kebal habis
            int hp0 = hp.CurrentHP;
            var e = Spawn("Level/Electric_Puddle.prefab", new Vector2(13f, 0f)).GetComponent<ElectricHazard>();
            await Task.Delay(400);
            int hp1 = hp.CurrentHP;
            e.SetDisabled(true);
            await Task.Delay(1300);
            int hp2 = hp.CurrentHP;
            sb.Append($"genangan aktif {hp0} → {hp1}; setelah dimatikan tuas tetap {hp2} (aktif {e.IsActive})");
        }
        else if (step == "soldier")
        {
            player.Teleport(new Vector2(20f, 1.01f));
            var s = Spawn("Enemies/Soldier_Cepat.prefab", new Vector2(29f, 0.02f)).GetComponent<Soldier>();
            await Task.Delay(1500);
            sb.Append($"Soldier cepat {s.CurrentState}, sprite {s.GetComponentInChildren<SpriteRenderer>().sprite?.name}");
        }
        return sb.ToString();
    }
}
