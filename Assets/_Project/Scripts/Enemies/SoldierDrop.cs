using LastResistance.Inventory;
using LastResistance.Meta;
using LastResistance.Weapons;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastResistance.Enemies
{
    /// <summary>
    /// Drop item Soldier (GDD 4.3, Tabel Data 5): saat kalah, Soldier menjatuhkan paling banyak 1 drop. Senjata (rifle)
    /// diundi lebih dulu; jika tidak, peluang 1 item: amunisi, medkit, atau granat dengan pembagian sama seperti peti
    /// biasa. Amunisi mengikuti salah satu senjata tembak yang dibawa pemain; tanpa senjata tembak diganti medkit atau
    /// granat (sama dengan peti biasa). Soldier bantuan tidak menjatuhkan item (GDD 4.3).
    /// Hasil undian disimpan per sesi area (seperti isi peti), jadi tidak berubah saat Soldier hidup lagi setelah respawn.
    /// </summary>
    [RequireComponent(typeof(Soldier))]
    public class SoldierDrop : MonoBehaviour
    {
        [SerializeField] Soldier soldier;
        [SerializeField] SoldierData data;
        [SerializeField] ItemPickup itemPickupPrefab;
        [SerializeField] WeaponPickup weaponPickupPrefab;
        [Tooltip("Daftar item (amunisi per jenis, medkit, granat)")]
        [SerializeField] ItemCatalog catalog;

        const int None = 0, Weapon = 1, Ammo = 2, Medkit = 3, Grenade = 4;

        /// <summary>Hasil undian terakhir (untuk uji): 0 tidak ada, 1 senjata, 2 amunisi, 3 medkit, 4 granat.</summary>
        public int LastRoll { get; private set; } = -1;

        void OnEnable() { if (soldier != null) soldier.Died += OnDied; }
        void OnDisable() { if (soldier != null) soldier.Died -= OnDied; }

        int Roll()
        {
            if (data.dropWeapon != null && Random.value < data.dropWeaponChance) return Weapon;
            if (Random.value >= data.dropItemChance || data.dropLoot == null) return None;
            float r = Random.value;
            if (r < data.dropLoot.ammoChance) return Ammo;
            return r < data.dropLoot.ammoChance + data.dropLoot.medkitChance ? Medkit : Grenade;
        }

        void OnDied(Soldier s)
        {
            if (s.IsReinforcement) return;
            string key = SceneManager.GetActiveScene().name + ":drop:" + name;
            LastRoll = RunSession.ChestRoll(key, Roll);
            Spawn(LastRoll);
        }

        void Spawn(int kind)
        {
            if (kind == None) return;
            Vector2 at = PlayerStorage.GroundPoint((Vector2)transform.position + Vector2.up * 0.5f);
            if (kind == Weapon)
            {
                // GDD 4.3: senjata dari drop Soldier datang dengan magazine terisi penuh.
                Instantiate(weaponPickupPrefab, at, Quaternion.identity).Init(data.dropWeapon, data.dropWeapon.magazineSize);
                return;
            }
            var loot = data.dropLoot;
            ItemData item; int amount;
            if (kind == Ammo)
            {
                var weapons = FindAnyObjectByType<PlayerWeapons>();
                RangedWeaponData carried = null;
                if (weapons != null)
                {
                    var a = weapons.GetRanged(0); var b = weapons.GetRanged(1);
                    if (a != null && b != null) carried = Random.value < 0.5f ? a.data : b.data;
                    else carried = a != null ? a.data : b != null ? b.data : null;
                }
                if (carried != null) { item = catalog.Ammo(carried.ammoType); amount = carried.magazineSize * loot.ammoMagazines; }
                else if (Random.value < 0.5f) { item = catalog.First(ItemKind.Medkit); amount = loot.medkitAmount; }
                else { item = catalog.First(ItemKind.Grenade); amount = loot.grenadeAmount; }
            }
            else if (kind == Medkit) { item = catalog.First(ItemKind.Medkit); amount = loot.medkitAmount; }
            else { item = catalog.First(ItemKind.Grenade); amount = loot.grenadeAmount; }
            if (item != null) Instantiate(itemPickupPrefab, at, Quaternion.identity).Init(item, amount);
        }
    }
}
