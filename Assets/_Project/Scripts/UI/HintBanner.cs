using UnityEngine;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Petunjuk singkat di tengah atas layar (GDD 6.5), misalnya "Kalahkan Soldier sebelum bantuan datang!" yang muncul
    /// satu kali saat Soldier pertama kali memakai radio di Ruined City. Memudar masuk, tampil sebentar, lalu memudar keluar.
    /// </summary>
    public class HintBanner : MonoBehaviour
    {
        [SerializeField] CanvasGroup group;
        [SerializeField] Text label;
        [Tooltip("Lama memudar masuk/keluar, detik (usulan)")]
        [Min(0.01f)] [SerializeField] float fadeTime = 0.3f;
        [Tooltip("Lama tampil penuh, detik (usulan)")]
        [Min(0f)] [SerializeField] float holdTime = 3f;

        static HintBanner instance;
        float shownAt = float.NegativeInfinity;

        public static string CurrentText => instance != null && instance.group.alpha > 0f ? instance.label.text : "";

        void Awake()
        {
            instance = this;
            group.alpha = 0f;
        }

        void OnDestroy()
        {
            if (instance == this) instance = null;
        }

        public static void Show(string text)
        {
            if (instance == null) return;
            instance.label.text = text;
            instance.shownAt = Time.time;
        }

        void Update()
        {
            float t = Time.time - shownAt;
            float a = t < fadeTime ? t / fadeTime : t < fadeTime + holdTime ? 1f : 1f - (t - fadeTime - holdTime) / fadeTime;
            group.alpha = Mathf.Clamp01(a);
        }
    }
}
