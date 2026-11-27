using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastResistance.Meta
{
    /// <summary>
    /// Pengaturan pemain (GDD 6.8): volume musik, volume efek suara, layar penuh/windowed, dan pemetaan tombol.
    /// Disimpan di perangkat (PlayerPrefs) agar tidak hilang saat game ditutup (USULAN; bukan progres permainan).
    /// </summary>
    public static class GameSettings
    {
        const string KMusic = "lr.musicVolume", KSfx = "lr.sfxVolume", KFull = "lr.fullscreen", KBind = "lr.bindings";
        public const float DefaultMusic = 0.6f, DefaultSfx = 1f;
        public const bool DefaultFullscreen = true;
        /// <summary>Ukuran jendela saat windowed (GDD Technical Specs, usulan).</summary>
        public const int WindowedWidth = 1280, WindowedHeight = 720;

        /// <summary>Dipanggil setiap ada pengaturan yang berubah.</summary>
        public static event Action Changed;

        public static float MusicVolume
        {
            get => PlayerPrefs.GetFloat(KMusic, DefaultMusic);
            set { PlayerPrefs.SetFloat(KMusic, Mathf.Clamp01(value)); Changed?.Invoke(); }
        }

        public static float SfxVolume
        {
            get => PlayerPrefs.GetFloat(KSfx, DefaultSfx);
            set { PlayerPrefs.SetFloat(KSfx, Mathf.Clamp01(value)); Changed?.Invoke(); }
        }

        public static bool Fullscreen
        {
            get => PlayerPrefs.GetInt(KFull, DefaultFullscreen ? 1 : 0) == 1;
            set { PlayerPrefs.SetInt(KFull, value ? 1 : 0); ApplyDisplay(); Changed?.Invoke(); }
        }

        /// <summary>Layar penuh memakai resolusi layar laptop; windowed 1280 × 720 (GDD Technical Specs).</summary>
        public static void ApplyDisplay()
        {
            if (Application.isEditor) return; // di Editor ukuran diatur oleh jendela Game
            if (Fullscreen) Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, FullScreenMode.FullScreenWindow);
            else Screen.SetResolution(WindowedWidth, WindowedHeight, FullScreenMode.Windowed);
        }

        public static void SaveBindings()
        {
            PlayerPrefs.SetString(KBind, InputSystem.actions.SaveBindingOverridesAsJson());
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        public static void LoadBindings()
        {
            string json = PlayerPrefs.GetString(KBind, "");
            if (!string.IsNullOrEmpty(json)) InputSystem.actions.LoadBindingOverridesFromJson(json);
        }

        /// <summary>Kembalikan semua pengaturan ke bawaan (GDD 6.8, usulan).</summary>
        public static void ResetDefaults()
        {
            PlayerPrefs.DeleteKey(KMusic);
            PlayerPrefs.DeleteKey(KSfx);
            PlayerPrefs.DeleteKey(KFull);
            PlayerPrefs.DeleteKey(KBind);
            InputSystem.actions.RemoveAllBindingOverrides();
            PlayerPrefs.Save();
            ApplyDisplay();
            Changed?.Invoke();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Init()
        {
            LoadBindings();
            ApplyDisplay();
        }
    }
}
