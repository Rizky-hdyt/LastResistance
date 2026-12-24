using UnityEngine;

namespace LastResistance.Bosses
{
    /// <summary>
    /// Angka tiga serangan khusus SUBJECT-07, boss Level 3 (GDD A.1 revisi 24 Desember 2026, Tabel Data 7). Damage memakai angka
    /// The Mutated Brute dan gas beracun; yang belum ada di Tabel Data ditandai USULAN.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Resistance/Boss Khusus Lab", fileName = "Boss_Khusus_Subject07")]
    public class LabSpecialData : BossSpecialData
    {
        [Header("Lengan Raksasa")]
        [Tooltip("Damage hantaman. Tabel Data 7 (Ground Slam): 23")]
        [Min(0)] public int armDamage = 23;
        [Tooltip("Jangkauan di depan tubuh, tile. Tabel Data 7 (Ground Slam): 3")]
        [Min(0f)] public float armRange = 3f;
        [Tooltip("Damage gelombang. Tabel Data 7: 15")]
        [Min(0)] public int waveDamage = 15;
        [Tooltip("Kecepatan gelombang, tile/detik. Tabel Data 7: 7")]
        [Min(0f)] public float waveSpeed = 7f;
        [Tooltip("Tinggi gelombang yang melukai, tile. Tabel Data 7: 1")]
        [Min(0.1f)] public float waveHeight = 1f;
        [Tooltip("Dipakai jika pemain paling jauh sejauh ini dari tengah boss, tile. USULAN: 8")]
        [Min(0f)] public float armMaxDistance = 8f;

        [Header("Bom Kimia")]
        [Tooltip("Damage labu dan ledakannya. Tabel Data 7 (Ground Slam): 23")]
        [Min(0)] public int bombDamage = 23;
        [Tooltip("Lama labu melayang sampai ke posisi pemain, detik. Sama dengan bola serangan biasa: 0,9")]
        [Min(0.1f)] public float flaskFlightTime = 0.9f;
        [Tooltip("Gravitasi lengkung labu, tile/detik². Sama dengan bola serangan biasa: 20")]
        [Min(0f)] public float flaskGravity = 20f;
        [Tooltip("Damage genangan setiap kali. Tabel Data 8 (gas beracun): 4")]
        [Min(0)] public int poolDamage = 4;
        [Tooltip("Jeda antar damage genangan, detik. Tabel Data 8 (gas beracun): 0,5")]
        [Min(0.05f)] public float poolInterval = 0.5f;
        [Tooltip("Lama genangan mendidih sebelum mengering, detik. USULAN: 3")]
        [Min(0f)] public float poolTime = 3f;
        [Tooltip("Dipakai jika pemain paling dekat sejauh ini dari tengah boss, tile. USULAN: 3")]
        [Min(0f)] public float bombMinDistance = 3f;

        [Header("Tinju Roket")]
        [Tooltip("Damage tinju dan tubuh boss saat melesat. Tabel Data 7 (Charge Attack): 26")]
        [Min(0)] public int rocketDamage = 26;
        [Tooltip("Kecepatan melesat, tile/detik. USULAN dari paket sprite: 21 px per 55 ms = 11,9")]
        [Min(0f)] public float rocketSpeed = 11.9f;
        [Tooltip("Mendarat jika titik sasaran tinggal sejauh ini di depan tengah boss, tile (letak tinju di gambar). USULAN: 2,5")]
        [Min(0f)] public float rocketStop = 2.5f;
        [Tooltip("Dipakai jika pemain paling dekat sejauh ini dari tengah boss, tile. USULAN: 5")]
        [Min(0f)] public float rocketMinDistance = 5f;
        [Tooltip("Lengan Raksasa dan Tinju Roket dipakai jika kaki pemain paling tinggi sejauh ini dari lantai, tile (lift samping 2,7). USULAN: 3")]
        [Min(0f)] public float lowMaxHeight = 3f;
    }
}
