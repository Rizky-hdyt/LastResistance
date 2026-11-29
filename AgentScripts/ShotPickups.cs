using System.Threading.Tasks;
using LastResistance.Inventory;
using LastResistance.Player;
using LastResistance.Weapons;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
// Jatuhkan semua jenis senjata dan item di samping Rex untuk membandingkan ukurannya, lalu bekukan untuk screenshot.
public static class ShotPickups
{
    static async Task W(float s) { float e = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < e) await Task.Yield(); }
    public static async Task<string> Run()
    {
        SceneManager.LoadScene("Level1_RuinedCity"); await W(1.5f);
        var m = Object.FindAnyObjectByType<PlayerMovement>();
        m.Teleport(new Vector2(86f, 1f)); await W(0.8f);
        var wpPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Weapons/WeaponPickup.prefab").GetComponent<WeaponPickup>();
        var ipPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Items/ItemPickup.prefab").GetComponent<ItemPickup>();
        var cat = m.GetComponent<PlayerStorage>().Catalog;
        float x = 87.2f;
        foreach (var n in new[] { "Pistol", "Rifle", "Shotgun" })
        {
            var d = AssetDatabase.LoadAssetAtPath<RangedWeaponData>($"Assets/_Project/Data/Weapon_{n}_Common.asset");
            Object.Instantiate(wpPrefab, PlayerStorage.GroundPoint(new Vector2(x, 1f)), Quaternion.identity).Init(d, d.magazineSize);
            x += 1.3f;
        }
        foreach (var it in new[] { cat.Ammo(AmmoType.Pistol), cat.Ammo(AmmoType.Rifle), cat.Ammo(AmmoType.Shotgun), cat.First(ItemKind.Medkit), cat.First(ItemKind.Grenade) })
        {
            Object.Instantiate(ipPrefab, PlayerStorage.GroundPoint(new Vector2(x, 1f)), Quaternion.identity).Init(it, 1);
            x += 0.8f;
        }
        await W(0.3f);
        Debug.Break();
        return "ok";
    }
}
