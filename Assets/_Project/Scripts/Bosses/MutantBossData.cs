using UnityEngine;

namespace LastResistance.Bosses
{
    /// <summary>
    /// Angka boss Mutant Zombie (boss Level 1 Satpam Mutan, uji coba 12 Desember 2026; sejak 17 Desember 2026 juga boss
    /// Level 3 SUBJECT-07 dengan aset data sendiri). Boss area belum ada lagi di GDD, jadi angka
    /// diambil dari acuan The Mutated Brute di Tabel Data 7. Yang belum ada di Tabel Data ditandai USULAN.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Resistance/Mutant Boss Data", fileName = "Boss_MutantZombie")]
    public class MutantBossData : ScriptableObject
    {
        [Tooltip("Nama di bar HP boss (nama sementara)")]
        public string bossName = "Mutant Zombie";
        [Tooltip("HP. Acuan Brute di Tabel Data 7: 480")]
        [Min(1)] public int maxHP = 480;
        [Tooltip("Kecepatan jalan di sela serangan, tile/detik. Tabel Data 7 (Brute): 2")]
        [Min(0f)] public float walkSpeed = 2f;

        [Header("Terjang (memakai Charge Attack Brute, Tabel Data 7)")]
        [Tooltip("Damage serudukan. Tabel Data 7: 26")]
        [Min(0)] public int chargeDamage = 26;
        [Tooltip("Kecepatan terjang, tile/detik. Tabel Data 7: 9")]
        [Min(0f)] public float chargeSpeed = 9f;

        [Header("Hantam tanah (Ground Slam Brute, Tabel Data 7)")]
        [Tooltip("Damage di sekitar titik hantaman. Tabel Data 7: 23")]
        [Min(0)] public int slamDamage = 23;
        [Tooltip("Radius damage hantaman, tile. Tabel Data 7: 3")]
        [Min(0f)] public float slamRadius = 3f;
        [Tooltip("Tinggi gelombang di tanah, tile. Tabel Data 7: 1")]
        [Min(0.1f)] public float waveHeight = 1f;
        [Tooltip("Kecepatan gelombang, tile/detik. Tabel Data 7: 7")]
        [Min(0f)] public float waveSpeed = 7f;
        [Tooltip("Damage gelombang. Tabel Data 7: 15")]
        [Min(0)] public int waveDamage = 15;
        [Tooltip("Hantaman berturut-turut di fase 3. Acuan Brute: 2")]
        [Min(1)] public int ragedSlamCount = 2;

        [Header("Cakar (menggantikan Grab & Throw Brute, Tabel Data 7)")]
        [Tooltip("Damage sabetan cakar. Acuan Grab & Throw: 32")]
        [Min(0)] public int clawDamage = 32;
        [Tooltip("Jangkauan cakar di depan tubuh, tile. Acuan Grab & Throw: 2")]
        [Min(0f)] public float clawRange = 2f;

        [Header("Rage Mode (fase 3, Tabel Data 7)")]
        [Tooltip("Pengali semua damage di fase 3: ×1,2")]
        [Min(1f)] public float rageDamageMultiplier = 1.2f;

        [Header("USULAN (belum ada di Tabel Data)")]
        [Tooltip("Damage bola spora (semburan, mulai fase 2). Usulan: sama dengan gelombang hantaman, 15")]
        [Min(0)] public int spitDamage = 15;
        [Tooltip("Jumlah bola spora sekali sembur per fase 2 dan 3. Usulan: 1 dan 3")]
        public int[] spitCount = { 1, 1, 3 };
        [Tooltip("Lama bola spora melayang sampai ke posisi pemain, detik. Usulan: 0,9")]
        [Min(0.1f)] public float spitFlightTime = 0.9f;
        [Tooltip("Gravitasi lengkung bola spora, tile/detik². Usulan: 20")]
        [Min(0f)] public float spitGravity = 20f;
        [Tooltip("Pemain lebih jauh dari ini → boss cenderung menerjang atau menyembur, tile. Acuan Brute: 7")]
        [Min(0f)] public float farDistance = 7f;
        [Tooltip("Rintangan setinggi ini atau lebih rendah dilangkahi saat menerjang (kolam air mancur 1 tile), tile. Acuan Brute: 1,5")]
        [Min(0f)] public float maxClimbHeight = 1.5f;
        [Tooltip("Lama kilasan saat terkena, detik. Acuan Brute: 0,08")]
        [Min(0f)] public float hitFlashTime = 0.08f;
        [Tooltip("Lama boss memudar setelah kalah, detik. Acuan Brute: 2")]
        [Min(0.1f)] public float corpseTime = 2f;

        [Header("Serangan khusus (angka Ground Slam Brute, Tabel Data 7; keputusan 17 Desember 2026)")]
        [Tooltip("Damage serangan khusus: Erupsi Akar Parasit (Satpam Mutan) / Ledakan Belenggu Psikis (SUBJECT-07). Tabel Data 7: 23")]
        [Min(0)] public int specialDamage = 23;
        [Tooltip("Jangkauan, tile: lurus ke depan dari tepi tubuh (Satpam) atau radius dari tengah tubuh (SUBJECT-07). Tabel Data 7: 3")]
        [Min(0.5f)] public float specialRange = 3f;
        [Tooltip("Fase pertama serangan khusus dipakai. Keputusan 17 Desember 2026: fase 2")]
        [Range(1, 3)] public int specialFromPhase = 2;
        [Tooltip("True = ledakan melingkar di sekitar tubuh (SUBJECT-07). False = erupsi akar lurus ke depan (Satpam Mutan)")]
        public bool specialRadialNova;
    }
}
