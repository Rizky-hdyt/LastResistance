using System;
using LastResistance.Meta;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Layar Settings (GDD 6.8): volume musik dan efek suara, layar penuh/windowed, ubah tombol, dan kembali ke default.
    /// Dipakai dari Main Menu dan menu Pause. Esc atau tombol Kembali menutupnya.
    /// </summary>
    public class SettingsMenu : MonoBehaviour
    {
        [SerializeField] GameObject root;
        [SerializeField] Slider musicSlider;
        [SerializeField] Text musicValue;
        [SerializeField] Slider sfxSlider;
        [SerializeField] Text sfxValue;
        [SerializeField] Toggle fullscreenToggle;
        [SerializeField] Button resetButton;
        [SerializeField] Button backButton;
        [SerializeField] RebindRow[] rebindRows;

        InputAction pauseAction;
        bool loading;

        public bool IsOpen => root.activeSelf;
        /// <summary>Frame saat Settings ditutup (Esc yang sama tidak boleh ikut memicu menu lain).</summary>
        public int ClosedFrame { get; private set; } = -1;
        public event Action Closed;

        void Awake()
        {
            pauseAction = InputSystem.actions.FindAction("System/Pause", true);
            musicSlider.onValueChanged.AddListener(v => { if (!loading) GameSettings.MusicVolume = v; musicValue.text = Percent(v); });
            sfxSlider.onValueChanged.AddListener(v => { if (!loading) GameSettings.SfxVolume = v; sfxValue.text = Percent(v); });
            fullscreenToggle.onValueChanged.AddListener(v => { if (!loading) GameSettings.Fullscreen = v; });
            resetButton.onClick.AddListener(() => { GameSettings.ResetDefaults(); LoadValues(); });
            backButton.onClick.AddListener(Close);
            root.SetActive(false);
        }

        static string Percent(float v) => Mathf.RoundToInt(v * 100f) + "%";

        void LoadValues()
        {
            loading = true;
            musicSlider.value = GameSettings.MusicVolume;
            sfxSlider.value = GameSettings.SfxVolume;
            fullscreenToggle.isOn = GameSettings.Fullscreen;
            musicValue.text = Percent(musicSlider.value);
            sfxValue.text = Percent(sfxSlider.value);
            foreach (var r in rebindRows) r.Refresh();
            loading = false;
        }

        public void Open()
        {
            root.SetActive(true);
            LoadValues();
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(backButton.gameObject);
        }

        public void Close()
        {
            if (!IsOpen) return;
            root.SetActive(false);
            ClosedFrame = Time.frameCount;
            Closed?.Invoke();
        }

        void Update()
        {
            if (!IsOpen || !pauseAction.WasPressedThisFrame()) return;
            if (RebindRow.AnyRebinding || RebindRow.EndedFrame == Time.frameCount) return; // Esc membatalkan ubah tombol, bukan menutup
            Close();
        }
    }
}
