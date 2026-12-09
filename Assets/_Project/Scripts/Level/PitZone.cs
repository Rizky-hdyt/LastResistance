using LastResistance.Enemies;
using LastResistance.Lives;
using LastResistance.Player;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>Jatuh ke lubang: pemain kehilangan 1 nyawa (GDD A.4), musuh langsung kalah (GDD 5.1, 5.3).</summary>
    [RequireComponent(typeof(Collider2D))]
    public class PitZone : MonoBehaviour
    {
        void OnTriggerEnter2D(Collider2D other)
        {
            var zombie = other.GetComponentInParent<Zombie>();
            if (zombie != null) { zombie.FallIntoPit(); return; }
            var soldier = other.GetComponentInParent<Soldier>();
            if (soldier != null) { soldier.FallIntoPit(); return; }

            if (other.GetComponentInParent<PlayerMovement>() == null) return;
            if (LivesManager.Instance != null) LivesManager.Instance.LoseLife();
        }
    }
}
