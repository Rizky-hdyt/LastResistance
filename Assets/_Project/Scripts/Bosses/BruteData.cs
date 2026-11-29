using UnityEngine;

namespace LastResistance.Bosses
{
    /// <summary>
    /// Angka The Mutated Brute (GDD 5.2, LDD 1.4, Tabel Data 7). Angka yang belum ada di Tabel Data ditandai USULAN.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Resistance/Brute Data", fileName = "Boss_MutatedBrute")]
    public class BruteData : ScriptableObject
    {
        public string bossName = "The Mutated Brute";
        [Tooltip("HP. Tabel Data 7: 320 (dari C.4, tanpa pengali)")]
        [Min(1)] public int maxHP = 320;

        [Header("Charge Attack (Tabel Data 7)")]
        [Min(0)] public int chargeDamage = 20;
        [Tooltip("Kecepatan serudukan, tile/detik: 9")]
        [Min(0f)] public float chargeSpeed = 9f;

        [Header("Ground Slam (Tabel Data 7)")]
        [Min(0)] public int slamDamage = 18;
        [Tooltip("Radius damage di sekitar titik hantaman, tile: 3")]
        [Min(0f)] public float slamRadius = 3f;
        [Tooltip("Tinggi gelombang di tanah, tile: 1")]
        [Min(0.1f)] public float waveHeight = 1f;
        [Tooltip("Kecepatan gelombang ke kiri dan kanan, tile/detik: 7")]
        [Min(0f)] public float waveSpeed = 7f;
        [Min(0)] public int waveDamage = 12;
        [Tooltip("Ground Slam berturut-turut di fase 3 (LDD 1.4: dua kali)")]
        [Min(1)] public int ragedSlamCount = 2;

        [Header("Grab & Throw (Tabel Data 7, mulai fase 2)")]
        [Min(0)] public int grabDamage = 25;
        [Tooltip("Jarak cengkeram di depan Brute, tile: 2")]
        [Min(0f)] public float grabRange = 2f;
        [Tooltip("Jarak lempar, tile: 4")]
        [Min(0f)] public float throwDistance = 4f;

        [Header("Rage Mode (fase 3, Tabel Data 7)")]
        [Tooltip("Pengali semua damage di fase 3: ×1,2")]
        [Min(1f)] public float rageDamageMultiplier = 1.2f;

        [Header("USULAN (belum ada di Tabel Data)")]
        [Tooltip("Kecepatan jalan di antara serangan, tile/detik (GDD: lambat). Usulan: 1,5")]
        [Min(0f)] public float walkSpeed = 1.5f;
        [Tooltip("Brute berhenti mendekat jika jarak ke pemain sudah sedekat ini, tile. Usulan: 2,5")]
        [Min(0f)] public float stopDistance = 2.5f;
        [Tooltip("Pemain lebih jauh dari ini → Brute cenderung Charge, tile. Usulan: 7")]
        [Min(0f)] public float chargePreferDistance = 7f;
        [Tooltip("Tinggi rintangan yang dilangkahi Brute saat berjalan (mobil 1,2 tile), tile. Usulan: 1,5")]
        [Min(0f)] public float maxClimbHeight = 1.5f;
        [Tooltip("Lama pemain dicengkeram sebelum dilempar, detik. Usulan: 0,35")]
        [Min(0f)] public float grabHoldTime = 0.35f;
        [Tooltip("Lama pemain melayang saat dilempar, detik. Usulan: 0,45")]
        [Min(0.05f)] public float throwFlightTime = 0.45f;
        [Tooltip("Tinggi lengkung lemparan, tile. Usulan: 1,5")]
        [Min(0f)] public float throwArcHeight = 1.5f;
        [Tooltip("Lama kilasan saat terkena, detik. Usulan: 0,08")]
        [Min(0f)] public float hitFlashTime = 0.08f;
        [Tooltip("Brute yang kalah memudar lalu hilang dari arena setelah animasi kalah selesai + ini, detik (revisi 29 Nov 2026, permintaan tim): 2")]
        [Min(0f)] public float corpseTime = 2f;
        [Tooltip("Lama memudar di akhir corpseTime, detik. Usulan: 0,6")]
        [Min(0.01f)] public float corpseFadeTime = 0.6f;
    }
}
