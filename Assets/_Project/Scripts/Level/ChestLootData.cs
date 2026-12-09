using UnityEngine;
using UnityEngine.Serialization;

namespace LastResistance.Level
{
    /// <summary>
    /// Isi peti biasa dan peti persediaan (GDD 4.3, Tabel Data 4 dan 5). Semua nilai awal untuk playtest.
    /// Revisi GDD 9 Desember 2026: peluang senjata diganti kit upgrade (senjata tetap naik 1 tingkat).
    /// </summary>
    [CreateAssetMenu(menuName = "Last Resistance/Chest Loot Data", fileName = "ChestLoot")]
    public class ChestLootData : ScriptableObject
    {
        [Header("Peti biasa (GDD 4.3, Tabel Data 5)")]
        [Tooltip("Peluang isi kit upgrade. GDD 4.3: 4%. Jika senjata sudah Rare, diganti item biasa")]
        [FormerlySerializedAs("weaponChance")]
        [Range(0f, 1f)] public float upgradeChance = 0.04f;
        [Tooltip("Jika bukan kit upgrade: peluang amunisi. Tabel Data 5: 60%")]
        [Range(0f, 1f)] public float ammoChance = 0.6f;
        [Tooltip("Peluang medkit. Tabel Data 5: 20% (sisanya granat 20%)")]
        [Range(0f, 1f)] public float medkitChance = 0.2f;
        [Tooltip("Jumlah magazine dalam 1 pickup amunisi. Tabel Data 4: 1 magazine senjata yang sesuai")]
        [Min(1)] public int ammoMagazines = 1;
        [Tooltip("Jumlah medkit dalam 1 item. GDD 4.3: 1 item")]
        [Min(1)] public int medkitAmount = 1;
        [Tooltip("Jumlah granat dalam 1 item. GDD 4.3: 1 item")]
        [Min(1)] public int grenadeAmount = 1;

        [Header("Peti persediaan di dekat pintu keluar area (GDD 4.3, Tabel Data 5)")]
        [Tooltip("GDD 4.3: 1 medkit")]
        [Min(0)] public int supplyMedkits = 1;
        [Tooltip("GDD 4.3: 2 amunisi sesuai senjata tetap")]
        [Min(0)] public int supplyAmmoPickups = 2;
        [Tooltip("Peluang tambahan kit upgrade. GDD 4.3: 25%")]
        [FormerlySerializedAs("supplyRareChance")]
        [Range(0f, 1f)] public float supplyUpgradeChance = 0.25f;
    }
}
