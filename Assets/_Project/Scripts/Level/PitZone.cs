using LastResistance.Lives;
using LastResistance.Player;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>Jatuh ke lubang langsung menghilangkan 1 nyawa (GDD A.4, 5.3).</summary>
    [RequireComponent(typeof(Collider2D))]
    public class PitZone : MonoBehaviour
    {
        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponentInParent<PlayerMovement>() == null) return;
            if (LivesManager.Instance != null) LivesManager.Instance.LoseLife();
        }
    }
}
