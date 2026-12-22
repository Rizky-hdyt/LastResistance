using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LastResistance.Core.EditorTools
{
    /// <summary>
    /// Tombol Play di Editor selalu mulai dari scene pertama di Build Settings (SplashScreen lalu MainMenu, GDD 3.1, 6.14), sama seperti
    /// game hasil build, apa pun scene yang sedang dibuka. Bisa dimatikan lewat menu
    /// "Last Resistance/Play Mulai dari Main Menu" untuk menguji satu level langsung. Hanya ada di Editor.
    /// </summary>
    [InitializeOnLoad]
    static class PlayFromMainMenu
    {
        const string Pref = "LR.PlayFromMainMenu";
        const string MenuPath = "Last Resistance/Play Mulai dari Main Menu";

        static PlayFromMainMenu()
        {
            EditorApplication.delayCall += Apply;
            // Dipasang ulang tepat sebelum Play: scene MainMenu bisa dibuat ulang oleh builder sehingga rujukan lama tidak berlaku.
            EditorApplication.playModeStateChanged += s => { if (s == PlayModeStateChange.ExitingEditMode) Apply(); };
        }

        static bool Enabled
        {
            get => EditorPrefs.GetBool(Pref, true);
            set => EditorPrefs.SetBool(Pref, value);
        }

        [MenuItem(MenuPath, false, 0)]
        static void Toggle()
        {
            Enabled = !Enabled;
            Apply();
            Debug.Log(Enabled ? "Play mulai dari Main Menu." : "Play mulai dari scene yang sedang dibuka.");
        }

        [MenuItem(MenuPath, true)]
        static bool ToggleValidate()
        {
            Menu.SetChecked(MenuPath, Enabled);
            return true;
        }

        public static void Apply()
        {
            SceneAsset first = null;
            foreach (var s in EditorBuildSettings.scenes)
                if (s.enabled) { first = AssetDatabase.LoadAssetAtPath<SceneAsset>(s.path); break; }
            EditorSceneManager.playModeStartScene = Enabled ? first : null;
        }
    }
}
