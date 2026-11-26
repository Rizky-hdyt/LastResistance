using LastResistance.Player;
using UnityEngine;

namespace LastResistance.Lives
{
    /// <summary>
    /// Checkpoint (GDD A.8, 4.3, 9.2): aktif otomatis saat dilewati, menjadi titik respawn,
    /// dan menjadi batas satu arah sehingga pemain tidak bisa kembali melewatinya.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Checkpoint : MonoBehaviour
    {
        [SerializeField] SpriteRenderer beacon;
        [SerializeField] Sprite offSprite;
        [SerializeField] Sprite onSprite;
        [Tooltip("Dinding tak terlihat di sisi kiri checkpoint, aktif setelah checkpoint dilewati")]
        [SerializeField] Collider2D oneWayBarrier;

        public bool IsActive { get; private set; }

        /// <summary>Posisi tengah badan pemain saat respawn (kaki di lantai checkpoint).</summary>
        public Vector2 RespawnPosition => (Vector2)transform.position + Vector2.up;

        void Awake() => SetActive(false);

        void OnTriggerEnter2D(Collider2D other)
        {
            if (IsActive || other.GetComponentInParent<PlayerMovement>() == null) return;
            SetActive(true);
            LastResistance.Core.GameAudio.Play(LastResistance.Core.SfxId.Checkpoint);
            if (LivesManager.Instance != null) LivesManager.Instance.SetCheckpoint(this);
        }

        void SetActive(bool active)
        {
            IsActive = active;
            if (beacon != null) beacon.sprite = active ? onSprite : offSprite;
            if (oneWayBarrier != null) oneWayBarrier.enabled = active;
        }
    }
}
