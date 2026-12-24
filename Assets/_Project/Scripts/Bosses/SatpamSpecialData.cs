using UnityEngine;

namespace LastResistance.Bosses
{
    /// <summary>
    /// Angka tiga serangan khusus Satpam Mutan, boss Level 1 (GDD A.1 revisi 24 Desember 2026, Tabel Data 7). Damage memakai angka
    /// The Mutated Brute; yang belum ada di Tabel Data ditandai USULAN.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Resistance/Boss Khusus Satpam", fileName = "Boss_Khusus_Satpam")]
    public class SatpamSpecialData : BossSpecialData
    {
        [Header("Home Run Batu")]
        [Tooltip("Damage batu dan pecahannya. Tabel Data 7 (Ground Slam): 23")]
        [Min(0)] public int rockDamage = 23;
        [Tooltip("Lama batu terbang sampai ke posisi pemain, detik. USULAN: 0,6")]
        [Min(0.1f)] public float rockFlightTime = 0.6f;
        [Tooltip("Gravitasi lengkung batu, tile/detik². USULAN: 10")]
        [Min(0f)] public float rockGravity = 10f;
        [Tooltip("Dipakai jika pemain paling dekat sejauh ini dari tengah boss, tile. USULAN: 4")]
        [Min(0f)] public float rockMinDistance = 4f;

        [Header("Cakar Bawah Tanah")]
        [Tooltip("Damage hunjaman cakar dan cakar raksasa. Tabel Data 7 (Ground Slam): 23")]
        [Min(0)] public int clawDamage = 23;
        [Tooltip("Jangkauan hunjaman di depan tubuh, tile. Sama dengan cakar biasa: 2")]
        [Min(0f)] public float plungeRange = 2f;
        [Tooltip("Kecepatan gundukan tanah mengejar pemain, tile/detik. Sama dengan gelombang Ground Slam di Tabel Data 7: 7")]
        [Min(0f)] public float moundSpeed = 7f;
        [Tooltip("Paling lama gundukan mengejar sebelum cakar keluar, detik. USULAN: 2")]
        [Min(0f)] public float moundMaxTime = 2f;
        [Tooltip("Dipakai jika kaki pemain paling tinggi sejauh ini dari lantai, tile (tinggi cakar raksasa di gambar 3,3). USULAN: 3")]
        [Min(0f)] public float clawMaxHeight = 3f;

        [Header("Peluit Anjing")]
        [Tooltip("Damage terkaman anjing penjaga. Tabel Data 7 (Ground Slam): 23")]
        [Min(0)] public int dogDamage = 23;
        [Tooltip("Kecepatan lari anjing, tile/detik. USULAN dari paket sprite: 18 px per 58 ms = 9,7")]
        [Min(0f)] public float dogSpeed = 9.7f;
        [Tooltip("Anjing mulai menerkam jika pemain sejauh ini di depannya, tile. USULAN dari paket sprite: 84 px = 2,6")]
        [Min(0f)] public float dogLeapDistance = 2.6f;
        [Tooltip("Dipakai jika kaki pemain paling tinggi sejauh ini dari lantai, tile (rahang saat menerkam sampai 1,8). USULAN: 1,2")]
        [Min(0f)] public float dogMaxHeight = 1.2f;
    }
}
