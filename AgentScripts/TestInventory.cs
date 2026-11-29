using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Core;
using LastResistance.Inventory;
using LastResistance.Player;
using LastResistance.UI;
using LastResistance.Weapons;
using UnityEngine;
using UnityEngine.SceneManagement;

// Uji storage 6 slot dan inventory di Play mode (GDD A.4, A.5, 6.6). Jalankan saat Play mode sudah aktif.
public static class TestInventory
{
    static async Task Wait(float s) { float e = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < e) await Task.Yield(); }
    static void Check(StringBuilder sb, bool ok, string what) => sb.AppendLine((ok ? "OK   " : "GAGAL ") + what);

    public static async Task<string> Run()
    {
        var sb = new StringBuilder();
        if (SceneManager.GetActiveScene().name != "Level1_RuinedCity") { SceneManager.LoadScene("Level1_RuinedCity"); await Wait(1f); }
        while (LevelIntro.Active) await Task.Yield();
        await Wait(0.3f);

        var st = Object.FindAnyObjectByType<PlayerStorage>();
        var w = st.GetComponent<PlayerWeapons>();
        var med = st.GetComponent<PlayerMedkit>();
        var gr = st.GetComponent<PlayerGrenade>();
        var cat = st.Catalog;
        var pistolAmmo = cat.Ammo(AmmoType.Pistol);
        var rifleAmmo = cat.Ammo(AmmoType.Rifle);
        var shotAmmo = cat.Ammo(AmmoType.Shotgun);
        var medkit = cat.First(ItemKind.Medkit);
        var grenade = cat.First(ItemKind.Grenade);
        Check(sb, st.SlotCount == 6, $"storage {st.SlotCount} slot");

        var r = st.TryAdd(pistolAmmo, 50, out int a1);
        r = st.TryAdd(pistolAmmo, 20, out int a2);
        Check(sb, st.Count(pistolAmmo) == 60 && r == PlayerStorage.AddResult.Partial && a2 == 10, $"amunisi pistol 50+20 → {st.Count(pistolAmmo)} (maks 60), hasil {r}, masuk {a2}");
        r = st.TryAdd(pistolAmmo, 5, out _);
        Check(sb, r == PlayerStorage.AddResult.StackFull, $"amunisi pistol penuh → {r}");
        Check(sb, w.GetReserve(AmmoType.Pistol) == 60, $"cadangan HUD pistol = {w.GetReserve(AmmoType.Pistol)}");

        med.Add(5);
        Check(sb, med.Count == 3, $"medkit +5 → {med.Count} (maks 3)");
        gr.Add(7);
        Check(sb, gr.Count == 5, $"granat +7 → {gr.Count} (maks 5)");
        st.TryAdd(rifleAmmo, 30, out _);
        st.TryAdd(shotAmmo, 6, out _);
        int used = 0; for (int i = 0; i < st.SlotCount; i++) if (st.GetSlot(i) != null) used++;
        Check(sb, used == 5, $"slot terpakai {used} (pistol, medkit, granat, rifle, shotgun)");

        // Item jenis baru saat semua slot terisi → "storage penuh".
        var dummy = ScriptableObject.CreateInstance<ItemData>(); dummy.itemName = "Uji"; dummy.kind = ItemKind.Ammo; dummy.maxStack = 10;
        st.TryAdd(dummy, 1, out _);
        var dummy2 = ScriptableObject.CreateInstance<ItemData>(); dummy2.itemName = "Uji2"; dummy2.kind = ItemKind.Ammo; dummy2.maxStack = 10;
        r = st.TryAdd(dummy2, 1, out _);
        Check(sb, r == PlayerStorage.AddResult.StorageFull, $"jenis baru di storage penuh → {r}");
        int dummySlot = -1; for (int i = 0; i < 6; i++) if (st.GetSlot(i)?.item == dummy) dummySlot = i;
        st.Remove(dummy, 1);
        Check(sb, st.GetSlot(dummySlot) == null, "tumpukan habis → slot kosong kembali");

        // Buang medkit (G) → pickup jatuh di lokasi pemain, lalu ambil lagi dengan E.
        int medSlot = -1; for (int i = 0; i < 6; i++) if (st.GetSlot(i)?.item == medkit) medSlot = i;
        st.Drop(medSlot);
        await Wait(0.1f);
        var pickup = Object.FindAnyObjectByType<ItemPickup>();
        Check(sb, med.Count == 0 && pickup != null && pickup.Amount == 3, $"buang medkit → storage {med.Count}, pickup {(pickup != null ? pickup.Item.itemName + " x" + pickup.Amount : "TIDAK ADA")}");
        if (pickup != null)
        {
            float dist = Vector2.Distance(pickup.transform.position, st.transform.position);
            Check(sb, dist < 1.5f, $"pickup di dekat kaki pemain ({dist:0.00} tile)");
            pickup.Interact(st.gameObject);
            Check(sb, med.Count == 3 && !pickup.gameObject.activeSelf, $"ambil lagi dengan E → medkit {med.Count}");
        }

        // Senjata: isi 2 slot, slot penuh menolak senjata ketiga, buang lewat inventory.
        var pistol = Resources.FindObjectsOfTypeAll<RangedWeaponData>();
        RangedWeaponData P(string n) { foreach (var d in pistol) if (d.name == n) return d; return null; }
        w.TryAddWeapon(P("Weapon_Pistol_Common"), 12);
        w.TryAddWeapon(P("Weapon_Rifle_Common"), 30);
        bool third = w.TryAddWeapon(P("Weapon_Shotgun_Common"), 6);
        Check(sb, w.IsFull && !third, "slot senjata penuh menolak shotgun");
        w.DropRanged(0);
        var wp = Object.FindAnyObjectByType<WeaponPickup>();
        Check(sb, w.GetRanged(0) == null && wp != null, $"buang senjata slot 2 → pickup {(wp != null ? "ada" : "TIDAK ADA")}");
        Check(sb, w.TryAddWeapon(P("Weapon_Shotgun_Common"), 6), "setelah membuang, shotgun bisa diambil");

        // Reload memakai amunisi storage.
        int before = st.Count(pistolAmmo);
        int took = w.TakeAmmo(AmmoType.Pistol, 12);
        Check(sb, took == 12 && st.Count(pistolAmmo) == before - 12, $"reload ambil 12 dari storage ({before} → {st.Count(pistolAmmo)})");

        // Buka panel (sama seperti Tab) dan tampilkan.
        var panel = Object.FindAnyObjectByType<InventoryPanel>();
        typeof(InventoryPanel).GetMethod("SetOpen", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(panel, new object[] { true });
        await Wait(0.2f);
        Check(sb, InventoryPanel.IsOpen, "panel Inventory terbuka");
        sb.AppendLine($"HUD: amunisi pistol {w.GetReserve(AmmoType.Pistol)}, medkit x{med.Count}, granat x{gr.Count}");
        return sb.ToString();
    }
}
