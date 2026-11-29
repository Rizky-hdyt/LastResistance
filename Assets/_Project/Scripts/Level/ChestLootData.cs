using LastResistance.Weapons;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Isi peti biasa dan peti persediaan (GDD 4.3, Tabel Data 4 dan 5). Semua nilai awal untuk playtest.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Resistance/Chest Loot Data", fileName = "ChestLoot")]
    public class ChestLootData : ScriptableObject
    {
        [Header("Peti biasa (GDD 4.3, Tabel Data 5)")]
        [Tooltip("Peluang isi senjata. GDD 4.3: 4%")]
        [Range(0f, 1f)] public float weaponChance = 0.04f;
        [Tooltip("Bagian Uncommon dari peluang senjata; sisanya Rare. Tabel Data 5: 75% Uncommon, 25% Rare")]
        [Range(0f, 1f)] public float uncommonShare = 0.75f;
        [Tooltip("Jika bukan senjata: peluang amunisi. Tabel Data 5: 60%")]
        [Range(0f, 1f)] public float ammoChance = 0.6f;
        [Tooltip("Peluang medkit. Tabel Data 5: 20% (sisanya granat 20%)")]
        [Range(0f, 1f)] public float medkitChance = 0.2f;
        [Tooltip("Jumlah magazine dalam 1 pickup amunisi. Tabel Data 4: 1 magazine senjata yang sesuai")]
        [Min(1)] public int ammoMagazines = 1;
        [Tooltip("Jumlah medkit dalam 1 item. GDD 4.3: 1 item")]
        [Min(1)] public int medkitAmount = 1;
        [Tooltip("Jumlah granat dalam 1 item. GDD 4.3: 1 item")]
        [Min(1)] public int grenadeAmount = 1;

        [Header("Senjata acak (jenis acak: pistol, rifle, atau shotgun)")]
        [Tooltip("Uncommon: damage ×1,15, magazine ×1,25 (Tabel Data 3)")]
        public RangedWeaponData[] uncommonWeapons;
        [Tooltip("Rare: damage ×1,3, magazine ×1,5, jeda tembak ×0,85, jangkauan ×1,1 (Tabel Data 3)")]
        public RangedWeaponData[] rareWeapons;

        [Header("Peti persediaan setelah boss (GDD 4.3, Tabel Data 5)")]
        [Tooltip("GDD 4.3: 1 medkit")]
        [Min(0)] public int supplyMedkits = 1;
        [Tooltip("GDD 4.3: 2 amunisi, masing-masing sesuai senjata tembak yang dibawa")]
        [Min(0)] public int supplyAmmoPickups = 2;
        [Tooltip("Peluang tambahan senjata Rare dengan jenis acak. GDD 4.3: 25%")]
        [Range(0f, 1f)] public float supplyRareChance = 0.25f;
    }
}
