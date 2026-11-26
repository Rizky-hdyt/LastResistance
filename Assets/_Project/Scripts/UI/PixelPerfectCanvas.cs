using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Menyamakan UI dengan area game Pixel Perfect Camera (GDD Technical Specs: bilah hitam untuk layar yang bukan
    /// kelipatan 640 × 360). Skala UI = skala bulat game (×1, ×2, ×3), dan HUD diletakkan di dalam area kamera,
    /// bukan di bilah hitam.
    /// </summary>
    [RequireComponent(typeof(CanvasScaler))]
    public class PixelPerfectCanvas : MonoBehaviour
    {
        [Tooltip("Elemen yang harus berada di dalam area game (misalnya HUD)")]
        [SerializeField] RectTransform[] fitToGameArea;

        CanvasScaler scaler;
        Camera cam;
        PixelPerfectCamera ppc;

        void Awake()
        {
            scaler = GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
        }

        void LateUpdate()
        {
            if (cam == null) { cam = Camera.main; if (cam != null) ppc = cam.GetComponent<PixelPerfectCamera>(); }
            if (cam == null) return;

            float refHeight = ppc != null ? ppc.refResolutionY : 360f;
            scaler.scaleFactor = Mathf.Max(0.01f, cam.pixelRect.height / refHeight);

            Rect r = cam.rect; // area kamera dalam koordinat layar 0..1
            foreach (var rt in fitToGameArea)
            {
                if (rt == null) continue;
                rt.anchorMin = r.min;
                rt.anchorMax = r.max;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
            }
        }
    }
}
