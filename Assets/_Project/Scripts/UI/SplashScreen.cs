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
    /// Layar pembuka dan loading (GDD 6.14, revisi 23 Desember 2026): logo, adegan Rex dan zombie, bar yang mengikuti proses muat Main Menu, lalu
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
        [SerializeField] SplashLogo logo;
        [SerializeField] SplashStage stage;
        [SerializeField] SplashBar bar;
        [Tooltip("\"MEMUAT\" dan angka persen: diganti tulisan petunjuk setelah bar penuh")]
        [SerializeField] GameObject loadingText;
        [SerializeField] Text percentText;
        [Tooltip("Tulisan \"TEKAN TOMBOL APA SAJA\": tampil berdenyut setelah bar penuh")]
        [SerializeField] CanvasGroup prompt;
        [Tooltip("Suara angin (opsional): ikut hilang saat layar menggelap")]
        [SerializeField] AudioSource ambience;

        const float ReadyProgress = 0.9f; // Unity berhenti di 0,9 selama allowSceneActivation = false
        const float MaxStep = 0.05f;      // frame yang tersendat saat memuat tidak membuat transisi melompat

        static float Step => Mathf.Min(Time.unscaledDeltaTime, MaxStep);

        IEnumerator Start()
        {
            prompt.gameObject.SetActive(false);
            SetCover(1f);
            Animate(0f, 0f, false);
            yield return null; // layar pembuka digambar dulu sebelum mulai memuat

            var load = SceneManager.LoadSceneAsync(nextScene);
            load.allowSceneActivation = false;

            float dark = 1f, shown = 0f, waited = 0f;
            while (true)
            {
                float dt = Step;
                dark = Mathf.MoveTowards(dark, 0f, Rate(dt, data.fadeInTime));
                SetCover(dark);

                shown = Mathf.MoveTowards(shown, Mathf.Clamp01(load.progress / ReadyProgress), Rate(dt, data.minBarTime));

                bool ready = load.progress >= ReadyProgress;
                Animate(dt, shown, ready && shown >= 1f);
                if (ready && AnyPress()) break;
                if (ready && shown >= 1f)
                {
                    loadingText.SetActive(false);
                    prompt.gameObject.SetActive(true);
                    prompt.alpha = 0.65f + 0.35f * Mathf.Cos(waited / data.promptBlinkTime * Mathf.PI * 2f);
                    waited += dt;
                    if (waited >= data.autoContinueTime) break;
                }
                yield return null;
            }

            while (dark < 1f)
            {
                Animate(Step, shown, shown >= 1f);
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

        void Animate(float dt, float value, bool ready)
        {
            logo.Tick(dt);
            stage.Tick(dt, value, ready);
            bar.Tick(dt, value);
            percentText.text = Mathf.FloorToInt(value * 100f) + "%";
        }

        void SetCover(float alpha)
        {
            var c = cover.color;
            c.a = alpha * alpha * (3f - 2f * alpha);
            cover.color = c;
            stage.SoundLevel = 1f - c.a;
            if (ambience != null) ambience.volume = data.ambienceVolume * GameSettings.SfxVolume * (1f - c.a);
        }
    }
}
