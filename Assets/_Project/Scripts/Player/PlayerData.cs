using UnityEngine;

namespace LastResistance.Player
{
    /// <summary>
    /// Angka pemain yang sama untuk Rex, Nova, dan Kai.
    /// Satuan: tile (1 tile = 1 unit), detik, tile per detik.
    /// Sumber: Docs/Tabel-Data.md bagian 1, GDD 4.1, 4.2, 9.1, A.4, A.8. Semua nilai awal untuk playtest.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Resistance/Player Data", fileName = "PlayerData")]
    public class PlayerData : ScriptableObject
    {
        [Header("Gerak (Tabel Data 1)")]
        [Tooltip("Kecepatan gerak, tile/detik. Tabel Data 1: 5,5")]
        [Min(0f)] public float moveSpeed = 5.5f;

        [Tooltip("Kecepatan gerak saat memakai medkit, tile/detik. Tabel Data 1: 2,75 (50%)")]
        [Min(0f)] public float medkitMoveSpeed = 2.75f;

        [Tooltip("Waktu dari diam sampai kecepatan penuh di tanah, detik (25 Desember 2026). USULAN, Tabel Data 1: 0,08")]
        [Min(0f)] public float groundAccelTime = 0.08f;

        [Tooltip("Waktu dari kecepatan penuh sampai berhenti di tanah, detik. USULAN, Tabel Data 1: 0,06")]
        [Min(0f)] public float groundDecelTime = 0.06f;

        [Tooltip("Waktu mengubah kecepatan dari diam sampai penuh atau sebaliknya di udara, detik. USULAN, Tabel Data 1: 0,12")]
        [Min(0f)] public float airAccelTime = 0.12f;

        [Header("Memanjat tangga (GDD 4.1, revisi 13 Desember 2026)")]
        [Tooltip("Kecepatan naik/turun tangga, tile/detik. USULAN, Tabel Data 1: 3")]
        [Min(0.1f)] public float climbSpeed = 3f;

        [Tooltip("Jarak tengah badan dari tepi tangga yang masih bisa dipanjat, tile. USULAN, Tabel Data 1: 0,3")]
        [Min(0f)] public float ladderReach = 0.3f;

        [Tooltip("Lebar badan selama memanjat, tile (badan normal 0,9). Tangga yang menembus lubang lantai (lubang 1 tile di ruang " +
                 "rahasia Kota) menyisakan celah terlalu sempit untuk badan penuh. USULAN, Tabel Data 1: 0,6 (±20 px seperti kolider " +
                 "patokan paket map)")]
        [Min(0.1f)] public float climbBodyWidth = 0.6f;

        [Tooltip("Kecepatan bergeser ke tengah tangga saat mulai memanjat dan melangkah ke pijakan di puncak, tile/detik. USULAN, " +
                 "Tabel Data 1: 6")]
        [Min(0.1f)] public float ladderAlignSpeed = 6f;

        [Tooltip("Jarak kaki ke pijakan di samping tangga yang masih bisa dituju dengan A/D saat memanjat, tile. USULAN, " +
                 "Tabel Data 1: 0,4")]
        [Min(0f)] public float ladderSideReach = 0.4f;

        [Tooltip("Jarak dari kaki atau ujung atas tangga miring yang masih bisa mulai naik dengan W atau turun dengan S, tile. " +
                 "USULAN, Tabel Data 1: 1")]
        [Min(0f)] public float stairMountReach = 1f;

        [Tooltip("Tinggi anak tangga miring yang masih bisa dinaiki langsung dari lantai, tile. Bagian tangga di bawah tinggi ini " +
                 "tidak menangkap pemain yang jatuh. USULAN, Tabel Data 1: 1")]
        [Min(0f)] public float stairStepUp = 1f;

        [Tooltip("Kecepatan badan diangkat dari lantai ke anak tangga, tile/detik. USULAN, Tabel Data 1: 9")]
        [Min(0.1f)] public float stairLiftSpeed = 9f;

        [Header("Lompat (GDD 4.1 dan 9.1)")]
        [Tooltip("Coyote time, detik. GDD 4.1: sekitar 0,1")]
        [Min(0f)] public float coyoteTime = 0.1f;

        [Tooltip("Jump buffer, detik. GDD 4.1: sekitar 0,1")]
        [Min(0f)] public float jumpBufferTime = 0.1f;

        [Tooltip("Tinggi lompatan biasa maksimal (tombol ditahan penuh), tile. GDD 9.1: 3")]
        [Min(0f)] public float maxJumpHeight = 3f;

        [Tooltip("Tinggi lompat minimum saat Spasi ditekan sebentar, tile. Tabel Data 1: 1")]
        [Min(0f)] public float minJumpHeight = 1f;

        [Tooltip("Celah horizontal maksimal sambil bergerak, tile. GDD 9.1: 4. Bersama tinggi lompat dan kecepatan gerak, menentukan gravitasi lompat")]
        [Min(0.01f)] public float maxJumpGap = 4f;

        [Header("Terkena serangan (GDD A.4, Tabel Data 1)")]
        [Tooltip("Lama kebal setelah terkena serangan, detik. GDD A.4: 1")]
        [Min(0f)] public float invulnerabilityAfterHit = 1f;

        [Tooltip("Jarak terdorong saat terkena serangan, tile. Tabel Data 1: 1")]
        [Min(0f)] public float knockbackDistance = 1f;

        [Tooltip("Lama dorongan (input gerak dikunci), detik. USULAN, belum ada di Tabel Data: 0,15")]
        [Min(0.01f)] public float knockbackDuration = 0.15f;

        [Tooltip("Interval kedip selama kebal, detik. USULAN, belum ada di Tabel Data: 0,1")]
        [Min(0.01f)] public float hitFlashInterval = 0.1f;

        [Header("Nyawa (GDD A.8)")]
        [Tooltip("Nyawa per area. GDD A.8: 3")]
        [Min(1)] public int livesPerArea = 3;

        [Tooltip("Lama animasi mati sebelum respawn atau Game Over, detik. USULAN, belum ada di Tabel Data: 1,4 (7 frame × 0,2 detik)")]
        [Min(0f)] public float deathDuration = 1.4f;

        [Tooltip("Lama animasi bangun saat respawn, gerak dikunci, detik. USULAN, belum ada di Tabel Data: 0,6 (6 frame × 0,1 detik)")]
        [Min(0f)] public float respawnRiseDuration = 0.6f;

        [Header("Medkit (GDD A.4, 4.3, Tabel Data 1)")]
        [Tooltip("HP yang dipulihkan satu medkit. GDD A.4: 50")]
        [Min(0)] public int medkitHealAmount = 50;

        [Tooltip("Lama total memakai medkit, detik. GDD A.4: 3")]
        [Min(0.01f)] public float medkitUseDuration = 3f;

        [Tooltip("Lama jongkok di awal pemakaian medkit (gerak dikunci), detik, termasuk dalam lama total. USULAN, Tabel Data 1: 0,6")]
        [Min(0f)] public float medkitKneelDuration = 0.6f;

        [Header("Storage (GDD A.4)")]
        [Tooltip("Jumlah slot storage. GDD A.4: 6. Batas tumpukan setiap jenis item ada di ItemData (Data/Items)")]
        [Min(1)] public int storageSlots = 6;

        [Header("Interaksi (Tabel Data 1)")]
        [Tooltip("Jarak interaksi E dan munculnya penanda [E], tile. Tabel Data 1: 1")]
        [Min(0f)] public float interactRange = 1f;

        // ---- Angka turunan (Tabel Data 1: "Gravitasi dan kecepatan awal lompat"). Bukan angka baru. ----

        /// <summary>Waktu dari lepas landas sampai puncak, detik. Lengkung simetris: celah = kecepatan × 2 × waktu ke puncak.</summary>
        public float TimeToApex => maxJumpGap / (2f * moveSpeed);

        /// <summary>Gravitasi lompat, tile/detik². h = ½ g t² → g = 2h / t².</summary>
        public float JumpGravity => 2f * maxJumpHeight / (TimeToApex * TimeToApex);

        /// <summary>
        /// Kecepatan awal agar puncak lompatan tepat setinggi <paramref name="height"/> tile.
        /// Rumus kontinu v = √(2gh) dikoreksi untuk integrasi fisika Unity (semi-implicit Euler) dengan langkah dt,
        /// yang puncaknya ≈ v²/2g − v·dt/2. Diselesaikan untuk v.
        /// </summary>
        public float JumpVelocityForHeight(float height, float fixedDeltaTime)
        {
            float g = JumpGravity;
            float a = g * fixedDeltaTime * 0.5f;
            return a + Mathf.Sqrt(a * a + 2f * g * height);
        }
    }
}
