using LastResistance.Level;
using LastResistance.Lives;
using UnityEngine;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Layar Game Over sederhana (GDD 6.10): teks "GAME OVER", nama area, dan tombol Ulangi Area.
    /// Tombol Main Menu ditambahkan setelah scene MainMenu ada.
    /// </summary>
    public class GameOverPanel : MonoBehaviour
    {
        [SerializeField] GameObject panel;
        [SerializeField] Text areaNameText;
        [SerializeField] Button retryButton;

        void Awake()
        {
            panel.SetActive(false);
            retryButton.onClick.AddListener(() =>
            {
                LastResistance.Core.GameAudio.Play(LastResistance.Core.SfxId.UiClick);
                LivesManager.Instance.RestartArea();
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
            if (AreaContext.Current != null) areaNameText.text = AreaContext.Current.Data.areaName;
            panel.SetActive(true);
            retryButton.Select();
        }
    }
}
