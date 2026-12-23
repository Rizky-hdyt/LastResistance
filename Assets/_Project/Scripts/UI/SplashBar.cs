using UnityEngine;

namespace LastResistance.UI
{
    /// <summary>
    /// Bar loading layar pembuka (GDD 6.14, revisi 23 Desember 2026): satu batang mulus tanpa ruas. Isi dipotong oleh
    /// jendela (RectMask2D) selebar nilai bar, ujungnya diberi cahaya yang berdenyut, dan kilau lewat di atas isi.
    /// </summary>
    public class SplashBar : MonoBehaviour
    {
        [SerializeField] SplashData data;
        [Tooltip("Jendela isi bar (RectMask2D, pivot kiri): lebarnya mengikuti nilai bar")]
        [SerializeField] RectTransform window;
        [Tooltip("Cahaya di ujung isi, saudara dari jendela dengan jangkar kiri yang sama")]
        [SerializeField] CanvasGroup tip;
        [Tooltip("Kilau di dalam jendela")]
        [SerializeField] RectTransform glint;

        float full, time;

        void Awake() => full = window.sizeDelta.x;

        public void Tick(float dt, float value)
        {
            time += dt;
            float width = Mathf.Round(full * Mathf.Clamp01(value));
            window.sizeDelta = new Vector2(width, window.sizeDelta.y);
            var tipRt = (RectTransform)tip.transform;
            tipRt.anchoredPosition = new Vector2(window.anchoredPosition.x + width, tipRt.anchoredPosition.y);
            tip.alpha = 0.75f + 0.25f * Mathf.Sin(time * data.tipPulseSpeed);
            float w = glint.sizeDelta.x;
            glint.anchoredPosition = new Vector2(Mathf.Round(Mathf.Lerp(-w, full, Mathf.Repeat(time / data.barGlintTime, 1f))), 0f);
        }
    }
}
