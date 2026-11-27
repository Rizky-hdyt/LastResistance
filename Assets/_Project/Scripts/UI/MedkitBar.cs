using LastResistance.Player;
using UnityEngine;

namespace LastResistance.UI
{
    /// <summary>Bar progres medkit di atas karakter dengan ikon palang (GDD A.4 status medkit, 6.5). Hilang jika batal.</summary>
    public class MedkitBar : MonoBehaviour
    {
        [SerializeField] PlayerMedkit medkit;
        [SerializeField] SpriteRenderer background;
        [SerializeField] SpriteRenderer icon;
        [SerializeField] Transform fill;
        [Tooltip("Lebar bar penuh, tile")]
        [SerializeField] float width = 1f;

        void LateUpdate()
        {
            bool show = medkit.IsUsing;
            background.enabled = show;
            icon.enabled = show;
            fill.gameObject.SetActive(show);
            if (!show) return;
            float p = medkit.Progress;
            fill.localScale = new Vector3(width * p, fill.localScale.y, 1f);
            fill.localPosition = new Vector3(-width * 0.5f + width * p * 0.5f, 0f, 0f);
            transform.rotation = Quaternion.identity;
        }
    }
}
