using UnityEngine;

namespace LastResistance.UI
{
    /// <summary>
    /// Logo layar pembuka (GDD 6.14, revisi 23 Desember 2026): "LAST" lalu "RESISTANCE" jatuh ke tempatnya dengan
    /// getaran kecil, sinar di belakangnya berdenyut, dan kilau lewat sesekali. Posisi dibulatkan ke piksel.
    /// </summary>
    public class SplashLogo : MonoBehaviour
    {
        [SerializeField] SplashData data;
        [Tooltip("Kata yang jatuh bergantian, urut")]
        [SerializeField] RectTransform[] words;
        [Tooltip("Kilau di dalam topeng setiap kata")]
        [SerializeField] RectTransform[] glints;
        [SerializeField] CanvasGroup glow;
        [Tooltip("Tinggi awal jatuh, piksel")]
        [SerializeField] float dropHeight = 170f;

        Vector2 home;
        Vector2[] wordHome;
        float time;

        void Awake()
        {
            home = ((RectTransform)transform).anchoredPosition;
            wordHome = System.Array.ConvertAll(words, w => w.anchoredPosition);
            Tick(0f);
        }

        public void Tick(float dt)
        {
            time += dt;
            float shake = 0f, landed = 0f;
            for (int i = 0; i < words.Length; i++)
            {
                float t = time - data.logoDelay - i * data.logoDropTime;
                float k = data.logoDropTime > 0f ? Mathf.Clamp01(t / data.logoDropTime) : 1f;
                words[i].anchoredPosition = wordHome[i] + new Vector2(0f, Mathf.Round(dropHeight * (1f - k * k)));
                words[i].gameObject.SetActive(t > 0f);
                landed = t - data.logoDropTime;
                if (landed >= 0f && landed < data.logoShakeTime) shake = data.logoShakePixels * (1f - landed / data.logoShakeTime);
            }
            ((RectTransform)transform).anchoredPosition = home + new Vector2(
                Mathf.Round(shake * Mathf.Sin(time * 71f)), Mathf.Round(shake * Mathf.Cos(time * 57f)));

            glow.alpha = Mathf.Clamp01(landed + data.logoDropTime) * (0.8f + 0.2f * Mathf.Sin(time * 1.7f));
            float sweep = landed > 0f ? Mathf.Repeat(landed, data.logoGlintEvery) / data.logoGlintTime : 0f;
            foreach (var g in glints)
            {
                float half = (((RectTransform)g.parent).sizeDelta.x + g.sizeDelta.x) * 0.5f;
                g.anchoredPosition = new Vector2(Mathf.Round(Mathf.Lerp(-half, half, sweep)), 0f);
            }
        }
    }
}
