using LastResistance.Core;
using LastResistance.Lives;
using LastResistance.Player;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Pintu antar-bagian map (uji coba map 12 Desember 2026): pemain yang masuk area pintu dipindah ke titik tujuan
    /// (misalnya pintu mall → ruang boss), batas kamera diganti ke batas bagian tujuan, dan titik tujuan menjadi checkpoint.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class MapDoor : MonoBehaviour
    {
        [Tooltip("Checkpoint di titik tujuan: pemain muncul di sini dan respawn di sini")]
        [SerializeField] Checkpoint destination;
        [SerializeField] CameraFollow cameraFollow;
        [Tooltip("Batas kamera di bagian tujuan (koordinat dunia, unit)")]
        [SerializeField] Vector2 boundsMin;
        [SerializeField] Vector2 boundsMax;

        void OnTriggerEnter2D(Collider2D other)
        {
            var move = other.GetComponentInParent<PlayerMovement>();
            if (move == null) return;
            move.Teleport(destination.RespawnPosition);
            cameraFollow.SetBounds(boundsMin, boundsMax);
            if (LivesManager.Instance != null) LivesManager.Instance.SetCheckpoint(destination);
            GameAudio.Play(SfxId.Checkpoint);
        }
    }
}
