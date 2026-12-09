using LastResistance.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Main Menu (GDD 6.2, 3.1): Start Game, Ranking, Settings, Exit. Dipilih dengan mouse (atau keyboard).
    /// Start Game → Input Username → Pilih Karakter → (Pilih Arena) → cutscene → Ruined City (GDD 3.1).
    /// Ranking menampilkan Top 10 lokal (GDD 6.12).
    /// </summary>
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] GameObject buttons;
        [SerializeField] Button startButton;
        [SerializeField] Button rankingButton;
        [SerializeField] Button settingsButton;
        [SerializeField] Button exitButton;
        [SerializeField] SettingsMenu settings;
        [Tooltip("Scene setelah Start Game: cutscene pembuka, lalu Ruined City (GDD Game Flow). Input Username dan Pilih Karakter menyusul")]
        [SerializeField] string firstAreaScene = "UsernameInput";
        [SerializeField] string rankingScene = "Ranking";

        void Awake()
        {
            Time.timeScale = 1f;
            GameplayInput.SetEnabled(true);
            rankingButton.onClick.AddListener(() => SceneManager.LoadScene(rankingScene)); // GDD 6.12
            startButton.onClick.AddListener(() => { LastResistance.Meta.RunSession.StartNewRun(); SceneManager.LoadScene(firstAreaScene); });
            settingsButton.onClick.AddListener(() => { buttons.SetActive(false); settings.Open(); });
            exitButton.onClick.AddListener(Quit);
            settings.Closed += () => { buttons.SetActive(true); Select(settingsButton); };
        }

        void Start() => Select(startButton);

        static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        static void Select(Button b)
        {
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(b.gameObject);
        }
    }
}
