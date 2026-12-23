using UnityEngine;

namespace LastResistance.Bosses
{
    /// <summary>
    /// Angka boss Sang Jagal (Spesimen-01), boss Level 2 Pabrik (uji coba boss area, 12 Desember 2026).
    /// Boss area belum ada lagi di GDD, jadi angka damage diambil dari acuan The Mutated Brute di Tabel Data 7, sama seperti
    /// Mutant Zombie. Gerak dan waktu animasi diambil dari AI paket map pabrik (PabrikBoss.cs). Sisanya ditandai USULAN.
    /// Fase paket: "fase 2 saat HP setengah" dipetakan ke fase 3 (Rage Mode) di pola 3 fase GDD 5.2.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Resistance/Sang Jagal Data", fileName = "Boss_SangJagal")]
    public class SangJagalData : ScriptableObject
    {
        [Tooltip("Nama di bar HP boss (dari paket: SPESIMEN-01 SANG JAGAL)")]
        public string bossName = "Sang Jagal";
        [Tooltip("HP. Acuan Brute di Tabel Data 7: 480")]
        [Min(1)] public int maxHP = 480;
        [Tooltip("Kecepatan jalan di sela serangan, tile/detik. Tabel Data 7 (Brute): 2")]
        [Min(0f)] public float walkSpeed = 2f;

        [Header("Tebasan golok beruntun (dari atas, lalu menyamping; fase 3: 2 rangkaian)")]
        [Tooltip("Damage tiap tebasan. USULAN: Grab & Throw Brute 32 dibagi 3 tebasan sheet lama, jadi 11 per tebasan")]
        [Min(0)] public int slashDamage = 11;
        [Tooltip("Jangkauan tebasan di depan tubuh, tile. Acuan Grab & Throw: 2")]
        [Min(0f)] public float clawRange = 2f;
        [Tooltip("Jumlah rangkaian tebasan di fase 3. Paket: 2")]
        [Min(1)] public int ragedClawCombos = 2;

        [Header("Terjang (Charge Attack Brute, Tabel Data 7)")]
        [Tooltip("Damage terjangan. Tabel Data 7: 26")]
        [Min(0)] public int chargeDamage = 26;
        [Tooltip("Kecepatan terjang, tile/detik. Tabel Data 7: 9")]
        [Min(0f)] public float chargeSpeed = 9f;

        [Header("Lompat hantam (Ground Slam Brute, Tabel Data 7)")]
        [Tooltip("Damage di sekitar titik mendarat. Tabel Data 7: 23")]
        [Min(0)] public int slamDamage = 23;
        [Tooltip("Radius damage hantaman, tile. Tabel Data 7: 3")]
        [Min(0f)] public float slamRadius = 3f;
        [Tooltip("Tinggi gelombang di tanah, tile. Tabel Data 7: 1")]
        [Min(0.1f)] public float waveHeight = 1f;
        [Tooltip("Kecepatan gelombang, tile/detik. Tabel Data 7: 7")]
        [Min(0f)] public float waveSpeed = 7f;
        [Tooltip("Damage gelombang. Tabel Data 7: 15")]
        [Min(0)] public int waveDamage = 15;
        [Tooltip("Lama melayang di udara, detik. Paket: 0,8")]
        [Min(0.1f)] public float jumpTime = 0.8f;
        [Tooltip("Tinggi puncak lompatan, tile. Paket: 4,2")]
        [Min(0f)] public float jumpHeight = 4.2f;

        [Header("USULAN (belum ada di Tabel Data)")]
        [Tooltip("Damage lempar kait (mulai fase 2). Usulan: acuan Grab & Throw 32")]
        [Min(0)] public int chainDamage = 32;
        [Tooltip("Jangkauan lempar kait di depan tubuh, tile. Usulan dari kotak serangan paket: 3")]
        [Min(0f)] public float chainRange = 3f;
        [Tooltip("Damage bola racun (dilempar dengan ayunan golok, mulai fase 2). Usulan: sama dengan bola spora Mutant Zombie, 15")]
        [Min(0)] public int spitDamage = 15;
        [Tooltip("Jumlah bola racun sekali lempar per fase 1, 2, 3 (0 = belum dipakai). Paket: 3, lalu 5 saat mengamuk")]
        public int[] spitCount = { 0, 3, 5 };
        [Tooltip("Lama bola racun melayang, detik. Paket: 0,85")]
        [Min(0.1f)] public float spitFlightTime = 0.85f;
        [Tooltip("Gravitasi lengkung bola racun, tile/detik². Usulan: sama dengan Mutant Zombie, 20")]
        [Min(0f)] public float spitGravity = 20f;
        [Tooltip("Damage tetes hujan asam (fase 3). Usulan: sama dengan gelombang, 15")]
        [Min(0)] public int acidDamage = 15;
        [Tooltip("Jumlah tetes sekali hujan asam. Paket: 8")]
        [Min(1)] public int acidDrops = 8;
        [Tooltip("Jeda antar tetes, detik. Paket: 0,3")]
        [Min(0f)] public float acidInterval = 0.3f;
        [Tooltip("Lama penanda merah di lantai sebelum tetes jatuh, detik. Paket: 0,75")]
        [Min(0f)] public float acidWarnTime = 0.75f;
        [Tooltip("Jeda minimal antar hujan asam, detik. Paket: 10")]
        [Min(0f)] public float acidCooldown = 10f;
        [Tooltip("Zombie yang dipanggil saat masuk fase 3. Paket: 2")]
        [Min(0)] public int summonCount = 2;
        [Tooltip("Pengali kecepatan gerak dan animasi di fase 3 (mengamuk). Paket: 1,3")]
        [Min(1f)] public float rageSpeedMultiplier = 1.3f;
        [Tooltip("Pengali semua damage di fase 3. Tabel Data 7 (Rage Mode Brute): ×1,2")]
        [Min(1f)] public float rageDamageMultiplier = 1.2f;
        [Tooltip("Pemain lebih jauh dari ini → boss cenderung menerjang, melompat, atau melempar racun, tile. Acuan Brute: 7")]
        [Min(0f)] public float farDistance = 7f;
        [Tooltip("Lama kilasan saat terkena, detik. Acuan Brute: 0,08")]
        [Min(0f)] public float hitFlashTime = 0.08f;
        [Tooltip("Lama tubuh memudar setelah animasi mati selesai, detik. Acuan Brute: 2")]
        [Min(0.1f)] public float corpseTime = 2f;

        [Header("Serangan khusus Lompat Tebas (angka Ground Slam Brute, Tabel Data 7; keputusan 17 Desember 2026)")]
        [Tooltip("Damage tebasan dan pecahan lantai. Tabel Data 7: 23")]
        [Min(0)] public int specialDamage = 23;
        [Tooltip("Jangkauan di depan tubuh saat mendarat (dari tepi tubuh), tile. Juga batas jarak lompat maju. Tabel Data 7: 3")]
        [Min(0.5f)] public float specialRange = 3f;
        [Tooltip("Fase pertama serangan khusus dipakai. Keputusan 17 Desember 2026: fase 2")]
        [Range(1, 3)] public int specialFromPhase = 2;
        [Tooltip("Boss mendarat dengan pemain sejauh ini di depan tepi tubuhnya, tile. USULAN: jarak jatuh golok di gambar, 1")]
        [Min(0f)] public float specialLandDistance = 1f;
        [Tooltip("Tinggi puncak lompatan, tile. Paket sprite v4: 102 px = 3,2")]
        [Min(0f)] public float specialJumpHeight = 3.2f;
    }
}
