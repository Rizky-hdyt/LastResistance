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

        /// <summary>Sedang di fase sembunyi kedipan. Bagian badan lain (badan atas bersenjata) ikut disembunyikan.</summary>
        public bool Hidden { get; private set; }

        void Update()
        {
            if (!health.IsInvulnerable)
            {
                Hidden = false;
                target.enabled = true;
                return;
            }
            // Ganti tampil/sembunyi setiap interval kedip.
            int phase = Mathf.FloorToInt(health.InvulnerableRemaining / data.hitFlashInterval);
            Hidden = phase % 2 != 0;
            target.enabled = !Hidden;
        }
    }
}
