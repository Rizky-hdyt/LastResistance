using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Core;
using LastResistance.Inventory;
using LastResistance.Level;
using LastResistance.Lives;
using LastResistance.Weapons;
using UnityEngine;
using UnityEngine.SceneManagement;

// Uji peti biasa di Play mode (GDD 4.3): undian tetap per sesi, amunisi sesuai senjata yang dibawa, medkit, granat,
// senjata Uncommon/Rare, isi yang tidak muat tetap di peti, dan peti tertutup kembali saat respawn.
public static class TestItemChest
{
    static async Task Wait(float s) { float e = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < e) await Task.Yield(); }
    static void Check(StringBuilder sb, bool ok, string what) => sb.AppendLine((ok ? "OK   " : "GAGAL ") + what);

    public static async Task<string> Run()
    {
        var sb = new StringBuilder();
        if (SceneManager.GetActiveScene().name != "Level1_RuinedCity") { SceneManager.LoadScene("Level1_RuinedCity"); await Wait(1f); }
        while (LevelIntro.Active) await Task.Yield();
        await Wait(0.3f);

        var chests = Object.FindObjectsByType<ItemChest>(FindObjectsInactive.Include).Where(c => c.ChestMode == ItemChest.Mode.Regular).OrderBy(c => c.transform.position.x).ToArray();
        Check(sb, chests.Length == 4, $"{chests.Length} peti biasa: " + string.Join(", ", chests.Select(c => $"{c.name}={c.RolledKind}")));

        // Undian statistik: 20.000 kali dengan aturan yang sama.
        var data = AssetDatabaseLoad();
        int w = 0, a = 0, m = 0, g = 0; var roll = typeof(ItemChest).GetMethod("RollKind", BindingFlags.NonPublic | BindingFlags.Instance);
        for (int i = 0; i < 20000; i++)
        {
            int v = (int)roll.Invoke(chests[0], null);
            switch (v / 100) { case 0: a++; break; case 1: m++; break; case 2: g++; break; default: w++; break; }
        }
        sb.AppendLine($"Undian 20.000×: senjata {w / 200f:0.0}%, amunisi {a / 200f:0.0}%, medkit {m / 200f:0.0}%, granat {g / 200f:0.0}% (target 4 / 57,6 / 19,2 / 19,2)");
        Check(sb, Mathf.Abs(w / 200f - 4f) < 0.8f && Mathf.Abs(a / 200f - 57.6f) < 1.5f, "peluang sesuai GDD 4.3 dan Tabel Data 5");

        var st = Object.FindAnyObjectByType<PlayerStorage>();
        var pw = st.GetComponent<PlayerWeapons>();
        var player = st.gameObject;
        var rifle = Resources.FindObjectsOfTypeAll<RangedWeaponData>().First(d => d.name == "Weapon_Rifle_Common");
        var c0 = chests[0];

        // Amunisi tanpa senjata tembak → medkit atau granat.
        c0.ForceRoll(0); c0.Interact(player);
        Check(sb, st.CountKind(ItemKind.Medkit) + st.CountKind(ItemKind.Grenade) == 1 && c0.IsOpened, $"amunisi tanpa senjata tembak → {(st.CountKind(ItemKind.Medkit) == 1 ? "medkit" : "granat")}");

        // Respawn: peti tertutup kembali, isi tetap.
        LivesManagerRestore();
        Check(sb, !c0.IsOpened, "respawn → peti tertutup kembali");

        // Amunisi sesuai senjata yang dibawa (rifle → 1 magazine 30).
        pw.TryAddWeapon(rifle, 30);
        int before = st.CountAmmo(AmmoType.Rifle);
        c0.ForceRoll(0); c0.Interact(player);
        Check(sb, st.CountAmmo(AmmoType.Rifle) - before == 30, $"amunisi sesuai senjata → +{st.CountAmmo(AmmoType.Rifle) - before} amunisi rifle");

        // Medkit dan granat.
        LivesManagerRestore(); pw.TryAddWeapon(rifle, 30);
        int mk = st.CountKind(ItemKind.Medkit);
        c0.ForceRoll(100); c0.Interact(player);
        Check(sb, st.CountKind(ItemKind.Medkit) == mk + 1, $"medkit → {st.CountKind(ItemKind.Medkit)}");
        LivesManagerRestore();
        int gr = st.CountKind(ItemKind.Grenade);
        c0.ForceRoll(200); c0.Interact(player);
        Check(sb, st.CountKind(ItemKind.Grenade) == gr + 1, $"granat → {st.CountKind(ItemKind.Grenade)}");

        // Senjata Uncommon dan Rare.
        LivesManagerRestore();
        c0.ForceRoll(300 + 1); c0.Interact(player);
        Check(sb, pw.GetRanged(0)?.data.name == "Weapon_Rifle_Uncommon", $"senjata Uncommon → {pw.GetRanged(0)?.data.weaponName} (magazine {pw.GetRanged(0)?.ammoInMagazine})");
        LivesManagerRestore();
        pw.TryAddWeapon(rifle, 30);
        pw.TryAddWeapon(Resources.FindObjectsOfTypeAll<RangedWeaponData>().First(d => d.name == "Weapon_Pistol_Common"), 12);
        c0.ForceRoll(300 + 50 + 2); c0.Interact(player);
        Check(sb, c0.CanInteract && c0.Describe().Contains("Shotgun Rare"), $"slot penuh → senjata tetap di peti ({c0.Describe()})");
        pw.DropRanged(1);
        c0.Interact(player);
        Check(sb, !c0.CanInteract && pw.GetRanged(1)?.data.name == "Weapon_Shotgun_Rare", "setelah membuang senjata, Shotgun Rare diambil");

        // Tumpukan penuh → sisa tetap di peti.
        LivesManagerRestore();
        st.TryAdd(st.Catalog.First(ItemKind.Medkit), 3, out _);
        c0.ForceRoll(100); c0.Interact(player);
        Check(sb, c0.CanInteract && c0.Describe().Contains("Medkit x1"), $"medkit penuh → tetap di peti ({c0.Describe()})");
        LivesManagerRestore();
        return sb.ToString();
    }

    static ChestLootData AssetDatabaseLoad() => Resources.FindObjectsOfTypeAll<ChestLootData>().FirstOrDefault();

    // Pulihkan semua objek ke kondisi checkpoint terakhir (sama seperti respawn), tanpa animasi mati.
    static void LivesManagerRestore()
    {
        foreach (var mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include))
            if (mb is ICheckpointState s) s.RestoreState();
    }
}
