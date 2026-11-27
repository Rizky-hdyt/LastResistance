using LastResistance.Health;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Rintangan yang mengurangi HP dan mendorong pemain saat disentuh (duri, GDD 5.3).
    /// Damage = damage sentuhan area (GDD C.4) × pengali. Kebal 1 detik setelah terkena mencegah damage beruntun.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Hazard : MonoBehaviour
    {
        [Tooltip("Pengali damage sentuhan area. Duri: 1 (Tabel Data 8)")]
        [Min(0f)] [SerializeField] float touchDamageMultiplier = 1f;

        void OnTriggerStay2D(Collider2D other)
        {
            var health = other.GetComponentInParent<PlayerHealth>();
            if (health == null || AreaContext.Current == null) return;
            // Duri berdiri di atas pijakannya (pivot di dasar). Pemain yang kakinya masih di bawah dasar duri datang dari
            // bawah pijakan (misalnya melompat menembus platform satu arah), jadi terhalang dan tidak terluka.
            if (other.bounds.min.y < transform.position.y - 0.1f) return;
            int damage = LastResistance.Core.GameRound.ToInt(AreaContext.Current.Data.touchDamage * touchDamageMultiplier);
            health.TakeDamage(damage, transform.position);
        }
    }
}
