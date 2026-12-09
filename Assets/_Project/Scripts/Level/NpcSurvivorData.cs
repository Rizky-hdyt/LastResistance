using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Angka NPC penyintas yang ikut bertarung (GDD 5.4, revisi 9 Desember 2026). Nilai awal dari Tabel Data 12 (usulan,
    /// untuk playtest). Damage cakaran zombie ke NPC sama dengan damage sentuhan area (GDD C.4).
    /// </summary>
    [CreateAssetMenu(menuName = "Last Resistance/NPC Survivor Data", fileName = "NpcSurvivorData")]
    public class NpcSurvivorData : ScriptableObject
    {
        [Tooltip("HP NPC. Tabel Data 12 (usulan)")]
        [Min(1)] public int maxHP = 200;
        [Tooltip("Damage satu ayunan bat ke zombie. Kecil, agar NPC tidak bisa menang sendirian (usulan)")]
        [Min(0)] public int batDamage = 5;
        [Tooltip("Jeda antar ayunan bat, detik (usulan)")]
        [Min(0.1f)] public float batInterval = 1.2f;
        [Tooltip("Jangkauan bat dari tepi badan NPC, tile (usulan)")]
        [Min(0f)] public float batReach = 1.6f;
        [Tooltip("Pertarungan dimulai saat pemain sedekat ini (horizontal), tile (usulan)")]
        [Min(0f)] public float activationRange = 12f;
        [Tooltip("Lama animasi terkena, detik")]
        [Min(0f)] public float hurtTime = 0.25f;

        [Header("Bonus jika NPC selamat (GDD 5.4, revisi 9 Desember 2026)")]
        [Tooltip("Item bonus untuk NPC yang diselamatkan hidup-hidup. Tidak diberikan jika NPC gugur")]
        public LastResistance.Inventory.ItemData rescueBonusItem;
        [Tooltip("Jumlah item bonus. Tabel Data 12")]
        [Min(0)] public int rescueBonusAmount = 1;
    }
}
