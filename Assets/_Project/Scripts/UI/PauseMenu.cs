using LastResistance.Core;
using LastResistance.Level;
using LastResistance.Lives;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Menu Pause (GDD 6.7): Esc membuka/menutup, layar diredupkan, timer berhenti. Tombol Lanjutkan, Settings,
    /// Main Menu (dengan konfirmasi "Kemajuan di area ini akan hilang. Arena yang terbuka tetap tersimpan. Lanjut?", GDD 6.7 usulan). Tidak ada Restart.
    /// Revisi 14 Desember 2026 (desain "Pause@1x"): di bawah judul tampil nama area dan waktu area saat ini.
    /// </summary>
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] GameObject panel;
        [SerializeField] GameObject buttons;
        [SerializeField] Button resumeButton;
        [SerializeField] Button settingsButton;
        [SerializeField] Button mainMenuButton;
        [SerializeField] GameObject confirm;
        [SerializeField] Button confirmYes;
        [SerializeField] Button confirmNo;
        [SerializeField] SettingsMenu settings;
        [SerializeField] string mainMenuScene = "MainMenu";
        [Tooltip("Nama area di bawah judul (opsional)")]
        [SerializeField] Text areaText;
        [Tooltip("Waktu area saat dijeda (opsional)")]
        [SerializeField] Text timeText;

        InputAction pauseAction;

        public bool IsPaused { get; private set; }

        void Awake()
        {
            pauseAction = InputSystem.actions.FindAction("System/Pause", true);
            resumeButton.onClick.AddListener(Resume);
            settingsButton.onClick.AddListener(OpenSettings);
            mainMenuButton.onClick.AddListener(() => { confirm.SetActive(true); Select(confirmNo); });
            confirmNo.onClick.AddListener(() => { confirm.SetActive(false); Select(mainMenuButton); });
            confirmYes.onClick.AddListener(GoToMainMenu);
            settings.Closed += () => { if (IsPaused) { buttons.SetActive(true); Select(settingsButton); } };
            panel.SetActive(false);
            confirm.SetActive(false);
        }

        void Update()
        {
            if (!pauseAction.WasPressedThisFrame()) return;
            if (settings.IsOpen || settings.ClosedFrame == Time.frameCount) return;           // Settings menangani Esc sendiri
            if (RebindRow.AnyRebinding || RebindRow.EndedFrame == Time.frameCount) return;
            if (confirm.activeSelf) { confirm.SetActive(false); Select(mainMenuButton); return; }
            if (IsPaused) Resume();
            else if ((LivesManager.Instance == null || !LivesManager.Instance.IsGameOver) && !LastResistance.Level.AreaExit.AreaFinished) Pause();
        }

        public void Pause()
        {
            IsPaused = true;
            InventoryPanel.CloseIfOpen();
            Time.timeScale = 0f;             // gameplay dan timer area berhenti (GDD 6.7, A.8)
            GameplayInput.SetEnabled(false);
            if (areaText != null) areaText.text = AreaContext.Current != null ? AreaContext.Current.Data.areaName.ToUpperInvariant() : "";
            if (timeText != null)
            {
                var timer = FindAnyObjectByType<LastResistance.Meta.AreaTimer>();
                timeText.text = LastResistance.Meta.AreaTimer.Format(timer != null ? timer.Elapsed : 0f);
            }
            panel.SetActive(true);
            buttons.SetActive(true);
            confirm.SetActive(false);
            GameAudio.Play(SfxId.UiPause);
            Select(resumeButton);
        }

        public void Resume()
        {
            IsPaused = false;
            panel.SetActive(false);
            confirm.SetActive(false);
            Time.timeScale = 1f;
            GameplayInput.SetEnabled(true);
            GameAudio.Play(SfxId.UiResume);
        }

        void OpenSettings()
        {
            buttons.SetActive(false);
            settings.Open();
        }

        void GoToMainMenu()
        {
            Time.timeScale = 1f;
            GameplayInput.SetEnabled(true);
            SceneManager.LoadScene(mainMenuScene); // kemajuan area ini hilang; progres arena tersimpan di pintu keluar area (GDD A.8)
        }

        static void Select(Button b)
        {
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(b.gameObject);
        }
    }
}
