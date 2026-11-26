using LastResistance.Health;
using LastResistance.Lives;
using UnityEngine;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// SEMENTARA untuk menguji M4: menampilkan HP dan nyawa sebagai teks.
    /// Diganti HUD sesuai GDD 6.5 di M7.
    /// </summary>
    public class TempStatusText : MonoBehaviour
    {
        [SerializeField] Text label;
        [SerializeField] PlayerHealth health;
        [SerializeField] LivesManager lives;

        void Update()
        {
            label.text = $"HP {health.CurrentHP}/{health.MaxHP}   Nyawa {lives.Lives}";
        }
    }
}
