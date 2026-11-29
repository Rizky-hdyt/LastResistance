using UnityEngine;

namespace LastResistance.Bosses
{
    /// <summary>
    /// Angka yang berlaku untuk semua boss (GDD 5.2, Tabel Data 7). Indeks larik = fase 1, 2, 3. Semua nilai awal untuk playtest.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Resistance/Boss Data", fileName = "Boss_Common")]
    public class BossData : ScriptableObject
    {
        [Tooltip("Lama tanda sebelum menyerang per fase, detik. Tabel Data 7: 0,8 / 0,8 / 0,6")]
        public float[] telegraphTime = { 0.8f, 0.8f, 0.6f };
        [Tooltip("Jeda antar serangan per fase, detik. Tabel Data 7: 2 / 1,5 / 1")]
        public float[] attackCooldown = { 2f, 1.5f, 1f };
        [Tooltip("Batas HP perpindahan fase (bagian dari HP maksimal). GDD 5.2: 67% dan 33%")]
        public float[] phaseHpFraction = { 0.67f, 0.33f };
        [Tooltip("Lama boss terdiam setelah Charge menabrak penghalang atau dinding, detik. Tabel Data 7: 2")]
        [Min(0f)] public float stunTime = 2f;
        [Tooltip("Pengali damage ke titik lemah saat boss terdiam. Tabel Data 7: ×1,5")]
        [Min(1f)] public float weakPointMultiplier = 1.5f;
        [Tooltip("Lama animasi pindah fase, boss kebal, detik. Tabel Data 7: 1")]
        [Min(0f)] public float phaseChangeTime = 1f;

        public float Telegraph(int phase) => telegraphTime[Mathf.Clamp(phase - 1, 0, telegraphTime.Length - 1)];
        public float Cooldown(int phase) => attackCooldown[Mathf.Clamp(phase - 1, 0, attackCooldown.Length - 1)];
    }
}
