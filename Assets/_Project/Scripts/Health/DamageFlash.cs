using LastResistance.Player;
using UnityEngine;

namespace LastResistance.Health
{
    /// <summary>Karakter berkedip selama kebal setelah terkena serangan (GDD 4.2, 7.4).</summary>
    public class DamageFlash : MonoBehaviour
    {
        [SerializeField] PlayerHealth health;
        [SerializeField] PlayerData data;
        [SerializeField] SpriteRenderer target;

        void Update()
        {
            if (!health.IsInvulnerable)
            {
                target.enabled = true;
                return;
            }
            // Ganti tampil/sembunyi setiap interval kedip.
            int phase = Mathf.FloorToInt(health.InvulnerableRemaining / data.hitFlashInterval);
            target.enabled = phase % 2 == 0;
        }
    }
}
