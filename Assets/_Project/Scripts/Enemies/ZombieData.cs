using UnityEngine;

namespace LastResistance.Enemies
{
    /// <summary>
    /// Angka satu jenis zombie: Zombie Man, Zombie Woman, atau Wild Zombie (Tabel Data 6, GDD 5.1, revisi 9 Desember 2026).
    /// HP = HP dasar area (GDD C.4) × pengali. Semua nilai awal untuk playtest.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Resistance/Zombie Data", fileName = "Enemy_Zombie")]
    public class ZombieData : ScriptableObject
    {
        [Header("HP (GDD 5.1)")]
        [Tooltip("Pengali HP terhadap HP dasar area. GDD 5.1: Zombie Man ×1,5, Zombie Woman ×1, Wild Zombie ×2")]
        [Min(0.1f)] public float hpMultiplier = 1f;

        [Header("Perilaku (Tabel Data 6)")]
        [Tooltip("Kecepatan gerak, tile/detik: 3")]
        [Min(0f)] public float moveSpeed = 3f;
        [Tooltip("Mulai bereaksi saat pemain terlihat dalam jarak ini, tile: 8")]
        [Min(0f)] public float sightRange = 8f;
        [Tooltip("Jarak terjangan, tile: 2")]
        [Min(0f)] public float lungeDistance = 2f;
        [Tooltip("Cakaran kena dalam jarak ini di depan badan, tile: 1,5")]
        [Min(0f)] public float clawRange = 1.5f;
        [Tooltip("Lama tanda sebelum menyerang, detik: 0,4")]
        [Min(0f)] public float telegraphTime = 0.4f;
        [Tooltip("Jeda antar serangan, detik: 1,2")]
        [Min(0f)] public float attackCooldown = 1.2f;

        [Header("Mengamuk (GDD 5.1, Tabel Data 6)")]
        [Tooltip("Hanya Wild Zombie yang mengamuk (GDD 5.1). Zombie Man dan Zombie Woman: false")]
        public bool canRage;
        [Tooltip("Mengamuk saat HP tinggal sebanyak ini dari HP maksimal: 20%")]
        [Range(0f, 1f)] public float rageHpFraction = 0.2f;
        [Tooltip("Kecepatan gerak saat mengamuk: 4,5")]
        [Min(0f)] public float rageMoveSpeed = 4.5f;
        [Tooltip("Lama tanda saat mengamuk: 0,3")]
        [Min(0f)] public float rageTelegraphTime = 0.3f;
        [Tooltip("Jeda antar serangan saat mengamuk: 0,8")]
        [Min(0f)] public float rageAttackCooldown = 0.8f;

        [Header("Memanjat rintangan rendah (GDD 5.1, revisi 26 Nov 2026)")]
        [Tooltip("Rintangan setinggi ini atau kurang dilompati, tile. Batas aman lompat GDD 9.1: 2")]
        [Min(0f)] public float maxClimbHeight = 2f;
        [Tooltip("Ruang tambahan di atas rintangan saat melompat, tile. USULAN: 0,25")]
        [Min(0f)] public float climbClearance = 0.25f;

        [Header("USULAN (belum ada di Tabel Data)")]
        [Tooltip("Lama terjangan 2 tile, detik. Usulan: 0,25")]
        [Min(0.01f)] public float lungeDuration = 0.25f;
        [Tooltip("Lama kilasan warna saat terkena serangan, detik. Usulan: 0,1")]
        [Min(0f)] public float hitFlashTime = 0.1f;
        [Tooltip("Mayat zombie memudar lalu hilang dari map setelah ini, detik (revisi 29 Nov 2026, permintaan tim): 2")]
        [Min(0f)] public float corpseTime = 2f;
        [Tooltip("Lama memudar di akhir corpseTime, detik. Usulan: 0,6")]
        [Min(0.01f)] public float corpseFadeTime = 0.6f;
    }
}
