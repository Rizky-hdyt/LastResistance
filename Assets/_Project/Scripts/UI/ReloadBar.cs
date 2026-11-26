using LastResistance.Weapons;
using UnityEngine;

namespace LastResistance.UI
{
    /// <summary>Bar progres reload di atas karakter (GDD 4.2 dan 6.5, usulan). Tampil hanya saat reload.</summary>
    public class ReloadBar : MonoBehaviour
    {
        [SerializeField] PlayerGun gun;
        [SerializeField] SpriteRenderer background;
        [SerializeField] Transform fill;
        [Tooltip("Lebar bar penuh, tile")]
        [SerializeField] float width = 1f;

        void LateUpdate()
        {
            bool show = gun.IsReloading;
            background.enabled = show;
            fill.gameObject.SetActive(show);
            if (!show) return;
            float p = gun.ReloadProgress;
            fill.localScale = new Vector3(width * p, fill.localScale.y, 1f);
            fill.localPosition = new Vector3(-width * 0.5f + width * p * 0.5f, 0f, 0f);
            // Bar tidak ikut terbalik/berputar dengan karakter.
            transform.rotation = Quaternion.identity;
        }
    }
}
