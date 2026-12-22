using LastResistance.Core;
using LastResistance.Level;
using LastResistance.Lives;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Layar Game Over (GDD 6.10): teks "GAME OVER", nama area, tombol Ulangi Area dan Main Menu.
    /// </summary>
    public class GameOverPanel : MonoBehaviour
    {
        [SerializeField] GameObject panel;
        [SerializeField] Text areaNameText;
        [SerializeField] Button retryButton;
        [SerializeField] Button mainMenuButton;
        [SerializeField] string mainMenuScene = "MainMenu";

        void Awake()
        {
            panel.SetActive(false);
            retryButton.onClick.AddListener(() =>
            {
                GameAudio.Play(SfxId.UiClick);
                LivesManager.Instance.RestartArea();
            });
            if (mainMenuButton != null)
                mainMenuButton.onClick.AddListener(() =>
                {
                    GameAudio.Play(SfxId.UiClick);
                    Time.timeScale = 1f;
                    GameplayInput.SetEnabled(true);
                    SceneManager.LoadScene(mainMenuScene);
                });
        }

        void OnEnable()
        {
            if (LivesManager.Instance != null) LivesManager.Instance.GameOver += Show;
        }

        void Start()
        {
            // LivesManager bisa Awake setelah panel ini; daftar ulang dengan aman.
            LivesManager.Instance.GameOver -= Show;
            LivesManager.Instance.GameOver += Show;
        }

        void OnDisable()
        {
            if (LivesManager.Instance != null) LivesManager.Instance.GameOver -= Show;
        }

        void Show()
        {
            if (AreaContext.Current != null) areaNameText.text = AreaContext.Current.Data.areaName.ToUpperInvariant();
            panel.SetActive(true);
            retryButton.Select();
        }
    }
}
