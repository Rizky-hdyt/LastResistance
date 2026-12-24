using UnityEngine;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Petunjuk singkat di tengah atas layar (GDD 6.5), misalnya "Kalahkan Soldier sebelum bantuan datang!" yang muncul
    /// satu kali saat Soldier pertama kali memakai radio di Ruined City. Memudar masuk, tampil sebentar, lalu memudar keluar.
    /// Lebar kotak mengikuti tulisan; kalimat yang terlalu panjang dibagi dua baris (revisi 23 Desember 2026).
    /// </summary>
    public class HintBanner : MonoBehaviour
    {
        [SerializeField] CanvasGroup group;
        [SerializeField] Text label;
        [Header("Ukuran kotak, piksel (usulan tampilan)")]
        [Tooltip("Ruang di kiri tulisan (termasuk ikon) dan di kanan tulisan")]
        [Min(0)] [SerializeField] int padLeft = 20, padRight = 10;
        [Tooltip("Tulisan yang lebih lebar dari ini dibagi dua baris")]
        [Min(50)] [SerializeField] int maxTextWidth = 380;
        [Min(1)] [SerializeField] int oneLineHeight = 21, twoLineHeight = 33;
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
            instance.SetText(text);
            instance.shownAt = Time.time;
        }

        void SetText(string text)
        {
            int width = PixelText.Width(label.font, text);
            bool split = width > maxTextWidth && text.Contains(" ");
            if (split)
            {
                // Potong di spasi yang paling dekat ke tengah kalimat.
                int best = -1, mid = text.Length / 2;
                for (int i = 1; i < text.Length - 1; i++)
                    if (text[i] == ' ' && (best < 0 || Mathf.Abs(i - mid) < Mathf.Abs(best - mid))) best = i;
                string a = text.Substring(0, best), b = text.Substring(best + 1);
                width = Mathf.Max(PixelText.Width(label.font, a), PixelText.Width(label.font, b));
                text = a + "\n" + b;
            }
            label.text = text;
            int total = padLeft + width + padRight;
            ((RectTransform)transform).sizeDelta = new Vector2(total + total % 2, split ? twoLineHeight : oneLineHeight); // lebar genap: kotak tetap di kisi piksel
        }

        void Update()
        {
            float t = Time.time - shownAt;
            float a = t < fadeTime ? t / fadeTime : t < fadeTime + holdTime ? 1f : 1f - (t - fadeTime - holdTime) / fadeTime;
            group.alpha = Mathf.Clamp01(a);
        }
    }
}
