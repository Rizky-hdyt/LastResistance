using LastResistance.Core;
using LastResistance.Player;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Area yang mengganti batas kamera saat pemain masuk (uji coba map 12 Desember 2026), misalnya koridor pabrik
    /// setinggi satu layar lalu arena boss yang lebih tinggi.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class CameraBoundsZone : MonoBehaviour
    {
        [SerializeField] CameraFollow cameraFollow;
        [Tooltip("Batas kamera selama pemain di area ini (koordinat dunia, unit)")]
        [SerializeField] Vector2 boundsMin;
        [SerializeField] Vector2 boundsMax;

        void OnTriggerStay2D(Collider2D other)
        {
            if (other.GetComponentInParent<PlayerMovement>() == null) return;
            if (cameraFollow.BoundsMin == boundsMin && cameraFollow.BoundsMax == boundsMax) return;
            cameraFollow.SetBounds(boundsMin, boundsMax);
        }
    }
}
