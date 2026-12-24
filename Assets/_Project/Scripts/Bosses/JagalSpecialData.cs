using UnityEngine;

namespace LastResistance.Bosses
{
    /// <summary>
    /// Angka tiga serangan khusus Sang Jagal, boss Level 2 (GDD A.1 revisi 24 Desember 2026, Tabel Data 7). Damage memakai angka
    /// The Mutated Brute; yang belum ada di Tabel Data ditandai USULAN.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Resistance/Boss Khusus Jagal", fileName = "Boss_Khusus_Jagal")]
    public class JagalSpecialData : BossSpecialData
    {
        [Header("Gelombang api dan gelombang tanah")]
        [Tooltip("Damage gelombang. Tabel Data 7 (gelombang Ground Slam): 15")]
        [Min(0)] public int waveDamage = 15;
        [Tooltip("Kecepatan gelombang, tile/detik. Tabel Data 7: 7")]
        [Min(0f)] public float waveSpeed = 7f;
        [Tooltip("Tinggi gelombang tanah yang melukai, tile. Tabel Data 7: 1")]
        [Min(0.1f)] public float waveHeight = 1f;
        [Tooltip("Tinggi gelombang api yang melukai, tile. USULAN: 1,5 (nyala di gambar sekitar 2)")]
        [Min(0.1f)] public float fireHeight = 1.5f;

        [Header("Golok Membara")]
        [Tooltip("Damage tebasan dan hantaman golok. Tabel Data 7 (Ground Slam): 23")]
        [Min(0)] public int burnDamage = 23;
        [Tooltip("Jangkauan di depan tubuh, tile. Sama dengan tebasan biasa: 2")]
        [Min(0f)] public float burnRange = 2f;
        [Tooltip("Dipakai jika pemain paling jauh sejauh ini dari tengah boss, tile. USULAN: 8")]
        [Min(0f)] public float burnMaxDistance = 8f;

        [Header("Laso Kait")]
        [Tooltip("Damage kait. Tabel Data 7 (Grab & Throw): 32")]
        [Min(0)] public int lassoDamage = 32;
        [Tooltip("Tinggi kait yang melukai saat menancap dan ditarik, tile. USULAN: 1 (bisa dilompati seperti gelombang)")]
        [Min(0.1f)] public float lassoHeight = 1f;
        [Tooltip("Dipakai jika pemain lebih jauh dari ini dari tengah boss, tile; lebih dekat memakai lempar kait biasa. USULAN: 4")]
        [Min(0f)] public float lassoMinDistance = 4f;

        [Header("Seret Golok")]
        [Tooltip("Damage sapuan dan tebasan ke atas. Tabel Data 7 (Ground Slam): 23")]
        [Min(0)] public int dragDamage = 23;
        [Tooltip("Kecepatan lari, tile/detik. Tabel Data 7 (Charge Attack): 9 (paket sprite: 21 px per 75 ms = 8,75)")]
        [Min(0f)] public float dragSpeed = 9f;
        [Tooltip("Mulai menyapu jika titik sasaran tinggal sejauh ini di depan tengah boss, tile. USULAN: 2,5")]
        [Min(0f)] public float dragStop = 2.5f;
        [Tooltip("Jangkauan di depan tubuh, tile. USULAN dari gambar: 2,3")]
        [Min(0f)] public float dragRange = 2.3f;
        [Tooltip("Dipakai jika pemain paling dekat sejauh ini dari tengah boss, tile. USULAN: 5")]
        [Min(0f)] public float dragMinDistance = 5f;
    }
}
