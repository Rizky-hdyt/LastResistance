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

        [Header("Lompat (GDD 4.1 dan 9.1)")]
        [Tooltip("Coyote time, detik. GDD 4.1: sekitar 0,1")]
        [Min(0f)] public float coyoteTime = 0.1f;

        [Tooltip("Jump buffer, detik. GDD 4.1: sekitar 0,1")]
        [Min(0f)] public float jumpBufferTime = 0.1f;

        [Tooltip("Tinggi lompatan biasa maksimal (tombol ditahan penuh), tile. GDD 9.1: 3")]
        [Min(0f)] public float maxJumpHeight = 3f;

        [Tooltip("Celah horizontal maksimal sambil bergerak, tile. GDD 9.1: 4. Dipakai untuk menguji metrik, bukan input fisika")]
        [Min(0f)] public float maxJumpGap = 4f;

        [Header("Terkena serangan (GDD A.4, Tabel Data 1)")]
        [Tooltip("Lama kebal setelah terkena serangan, detik. GDD A.4: 1")]
        [Min(0f)] public float invulnerabilityAfterHit = 1f;

        [Tooltip("Jarak terdorong saat terkena serangan, tile. Tabel Data 1: 1")]
        [Min(0f)] public float knockbackDistance = 1f;

        [Header("Nyawa (GDD A.8)")]
        [Tooltip("Nyawa per area. GDD A.8: 3")]
        [Min(1)] public int livesPerArea = 3;

        [Header("Interaksi (Tabel Data 1)")]
        [Tooltip("Jarak interaksi E dan munculnya penanda [E], tile. Tabel Data 1: 1")]
        [Min(0f)] public float interactRange = 1f;
    }
}
