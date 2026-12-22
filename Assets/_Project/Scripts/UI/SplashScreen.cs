using System.Collections;
using LastResistance.Meta;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Layar pembuka dan loading (GDD 6.14, revisi 22 Desember 2026): judul, bar yang mengikuti proses muat Main Menu, lalu
    /// "TEKAN TOMBOL APA SAJA". Scene ini hanya scene pertama di Build Settings dan tidak dimuat dari scene lain, jadi
    /// layar ini hanya tampil saat game dibuka. Kanvasnya ikut ke Main Menu sebentar untuk transisi, lalu dihapus.
    /// </summary>
    public class SplashScreen : MonoBehaviour
    {
        [SerializeField] SplashData data;
        [SerializeField] string nextScene = "MainMenu";
        [Tooltip("Judul, bar, dan tulisan: disembunyikan saat Main Menu muncul")]
        [SerializeField] GameObject content;
        [Tooltip("Lapisan gelap untuk transisi, juga menahan klik ke Main Menu selama transisi")]
        [SerializeField] Image cover;
        [SerializeField] SegmentBar bar;
        [Min(1)] [SerializeField] int barSegments = 30;
        [SerializeField] Text percentText;
        [Tooltip("Tulisan \"TEKAN TOMBOL APA SAJA\": tampil setelah bar penuh")]
        [SerializeField] GameObject prompt;
        [Tooltip("Suara angin (opsional): ikut hilang saat layar menggelap")]
        [SerializeField] AudioSource ambience;

        const float ReadyProgress = 0.9f; // Unity berhenti di 0,9 selama allowSceneActivation = false
        const float MaxStep = 0.05f;      // frame yang tersendat saat memuat tidak membuat transisi melompat

        static float Step => Mathf.Min(Time.unscaledDeltaTime, MaxStep);

        IEnumerator Start()
        {
            prompt.SetActive(false);
            SetCover(1f);
            ShowProgress(0f);
            yield return null; // layar pembuka digambar dulu sebelum mulai memuat

            var load = SceneManager.LoadSceneAsync(nextScene);
            load.allowSceneActivation = false;

            float dark = 1f, shown = 0f, waited = 0f, blink = 0f;
            while (true)
            {
                float dt = Step;
                dark = Mathf.MoveTowards(dark, 0f, Rate(dt, data.fadeInTime));
                SetCover(dark);

                shown = Mathf.MoveTowards(shown, Mathf.Clamp01(load.progress / ReadyProgress), Rate(dt, data.minBarTime));
                ShowProgress(shown);

                bool ready = load.progress >= ReadyProgress;
                if (ready && AnyPress()) break;
                if (ready && shown >= 1f)
                {
                    prompt.SetActive(Mathf.Repeat(blink, data.promptBlinkTime) < data.promptBlinkTime * 0.6f);
                    blink += dt;
                    waited += dt;
                    if (waited >= data.autoContinueTime) break;
                }
                yield return null;
            }

            while (dark < 1f)
            {
                dark = Mathf.MoveTowards(dark, 1f, Rate(Step, data.fadeOutTime));
                SetCover(dark);
                yield return null;
            }

            if (ambience != null) ambience.Stop(); // musik Main Menu mulai saat Main Menu muncul
            DontDestroyOnLoad(gameObject);
            load.allowSceneActivation = true;
            yield return load;
            content.SetActive(false);

            var events = EventSystem.current;
            if (events != null) events.sendNavigationEvents = false; // Enter untuk melewati layar tidak ikut memilih Start Game
            yield return null;
            while (dark > 0f)
            {
                dark = Mathf.MoveTowards(dark, 0f, Rate(Step, data.menuFadeInTime));
                SetCover(dark);
                yield return null;
            }
            if (events != null) events.sendNavigationEvents = true;
            Destroy(gameObject);
        }

        static float Rate(float dt, float duration) => duration > 0f ? dt / duration : 1f;

        static bool AnyPress()
        {
            var k = Keyboard.current;
            var m = Mouse.current;
            return (k != null && k.anyKey.wasPressedThisFrame)
                || (m != null && (m.leftButton.wasPressedThisFrame || m.rightButton.wasPressedThisFrame));
        }

        void ShowProgress(float value)
        {
            bar.Set(value, 1f, barSegments);
            percentText.text = Mathf.FloorToInt(value * 100f) + "%";
        }

        void SetCover(float alpha)
        {
            var c = cover.color;
            c.a = alpha * alpha * (3f - 2f * alpha);
            cover.color = c;
            if (ambience != null) ambience.volume = data.ambienceVolume * GameSettings.SfxVolume * (1f - c.a);
        }
    }
}
