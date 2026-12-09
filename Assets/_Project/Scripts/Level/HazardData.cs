using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Angka aliran listrik dan turret (GDD 5.3, Tabel Data 8). Damage mengikuti damage sentuhan area (GDD C.4), dan HP
    /// turret mengikuti HP dasar musuh area. Semua nilai awal untuk playtest.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Resistance/Hazard Data", fileName = "HazardData")]
    public class HazardData : ScriptableObject
    {
        [Header("Aliran listrik (Tabel Data 8)")]
        [Tooltip("Pengali damage sentuhan area: 1")]
        [Min(0f)] public float electricDamageMultiplier = 1f;
        [Tooltip("Listrik berselang: lama aktif, detik: 2")]
        [Min(0.1f)] public float electricOnTime = 2f;
        [Tooltip("Listrik berselang: lama mati, detik: 2")]
        [Min(0.1f)] public float electricOffTime = 2f;
        [Tooltip("Tanda (memercik) sebelum aktif, detik: 0,5")]
        [Min(0f)] public float electricWarnTime = 0.5f;

        [Header("Turret (Tabel Data 8)")]
        [Tooltip("Pengali HP terhadap HP dasar musuh area: 1")]
        [Min(0.1f)] public float turretHpMultiplier = 1f;
        [Tooltip("Jangkauan, tile: 10")]
        [Min(1f)] public float turretRange = 10f;
        [Tooltip("Peluru per rentetan: 3")]
        [Min(1)] public int turretBurst = 3;
        [Tooltip("Jeda antar peluru dalam rentetan, detik: 0,2")]
        [Min(0.01f)] public float turretShotInterval = 0.2f;
        [Tooltip("Jeda setelah rentetan, detik: 2")]
        [Min(0f)] public float turretPause = 2f;
        [Tooltip("Tanda lampu merah sebelum menembak, detik: 0,5")]
        [Min(0f)] public float turretWarnTime = 0.5f;
        [Tooltip("Kecepatan peluru, tile/detik: 10")]
        [Min(0.1f)] public float turretBulletSpeed = 10f;

        [Header("Gas beracun (Tabel Data 8)")]
        [Tooltip("Damage setiap tick selama di dalam gas, HP: 4 (tanpa dorongan dan tanpa kebal 1 detik, GDD 5.3)")]
        [Min(0)] public int gasTickDamage = 4;
        [Tooltip("Jeda antar tick, detik: 0,5")]
        [Min(0.05f)] public float gasTickInterval = 0.5f;
        [Tooltip("Semburan berselang: lama aktif, detik: 2")]
        [Min(0.1f)] public float gasOnTime = 2f;
        [Tooltip("Semburan berselang: lama mati, detik: 3")]
        [Min(0.1f)] public float gasOffTime = 3f;
        [Tooltip("Tanda (desis) sebelum menyembur, detik: 0,5")]
        [Min(0f)] public float gasWarnTime = 0.5f;
    }
}
