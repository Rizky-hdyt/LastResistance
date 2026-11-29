using LastResistance.Combat;
using UnityEngine;

namespace LastResistance.Bosses
{
    /// <summary>
    /// Bagian tubuh boss yang menjadi titik lemah (GDD 5.2, LDD 1.4: organ mutasi di punggung dan kepala Brute). Serangan
    /// yang mengenai collider ini diteruskan ke boss. Saat boss terdiam, damage-nya dikali pengali titik lemah (Tabel Data 7).
    /// </summary>
    public class BossWeakPoint : MonoBehaviour, IDamageable
    {
        [SerializeField] MutatedBrute boss;

        public bool TakeHit(int damage, Vector2 sourcePosition, HitKind kind) => boss.ReceiveHit(damage, sourcePosition, kind, true);
    }
}
