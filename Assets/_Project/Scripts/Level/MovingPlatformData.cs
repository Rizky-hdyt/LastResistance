using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>Angka platform bergerak (GDD 5.3, Tabel Data 8). Nilai awal untuk playtest.</summary>
    [CreateAssetMenu(menuName = "Last Resistance/Moving Platform Data", fileName = "MovingPlatform")]
    public class MovingPlatformData : ScriptableObject
    {
        [Tooltip("Kecepatan, tile/detik. Tabel Data 8: 2")]
        [Min(0.01f)] public float speed = 2f;

        [Tooltip("Lama berhenti di setiap ujung jalur, detik. Tabel Data 8: 1")]
        [Min(0f)] public float endPause = 1f;
    }
}
