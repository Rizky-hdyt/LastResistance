using LastResistance.Player;
using LastResistance.UI;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>Petunjuk singkat (GDD 6.5) yang muncul sekali saat pemain memasuki area pemicu.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class HintTrigger : MonoBehaviour
    {
        [SerializeField] string text = "";

        bool shown;

        void OnTriggerEnter2D(Collider2D other)
        {
            if (shown || other.GetComponentInParent<PlayerMovement>() == null) return;
            shown = true;
            HintBanner.Show(text);
        }
    }
}
