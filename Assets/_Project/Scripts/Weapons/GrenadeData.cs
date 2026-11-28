using UnityEngine;

namespace LastResistance.Weapons
{
    /// <summary>
    /// Angka granat (Tabel Data 4, GDD 4.1, A.5). Semua nilai awal untuk playtest.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Resistance/Grenade Data", fileName = "Grenade")]
    public class GrenadeData : ScriptableObject
    {
        [Header("Tabel Data 4")]
        [Tooltip("Damage, sama di seluruh radius ledakan: 50")]
        [Min(0)] public int damage = 50;
        [Tooltip("Radius ledakan, tile: 2")]
        [Min(0f)] public float radius = 2f;
        [Tooltip("Meledak saat mengenai musuh, atau sekian detik setelah dilempar: 1")]
        [Min(0.05f)] public float fuseTime = 1f;
        [Tooltip("Jarak lempar paling jauh (ke posisi kursor), tile: 8")]
        [Min(0f)] public float maxThrowDistance = 8f;
        [Tooltip("Jeda antar lemparan, detik: 0,5")]
        [Min(0f)] public float throwInterval = 0.5f;
        [Tooltip("Granat melukai pemain. Tabel Data 4: tidak (usulan)")]
        public bool hurtsPlayer;

        [Header("Storage (GDD A.5)")]
        [Tooltip("Tumpukan granat paling banyak: 5")]
        [Min(1)] public int maxCarry = 5;

        [Header("USULAN (belum ada di Tabel Data)")]
        [Tooltip("Jeda dari tombol Q sampai granat lepas dari tangan (ayunan lengan), detik. Usulan: 0,12")]
        [Min(0f)] public float releaseDelay = 0.12f;
        [Tooltip("Lama terbang ke posisi kursor: dekat → paling cepat, jauh → paling lama, detik. Usulan: 0,4–0,9")]
        [Min(0.1f)] public float minFlightTime = 0.4f;
        [Min(0.1f)] public float maxFlightTime = 0.9f;
        [Tooltip("Gravitasi granat, tile/detik². Usulan: 30")]
        [Min(1f)] public float gravity = 30f;
    }
}
