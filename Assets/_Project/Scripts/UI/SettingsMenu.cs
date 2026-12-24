using System;
using LastResistance.Meta;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Layar Settings (GDD 6.8), tampilan dari desain "Pengaturan" (12 Desember 2026): tab Audio (volume musik dan efek
    /// suara), Tampilan (layar penuh atau jendela), dan Kontrol (ubah tombol), tombol Atur Ulang (kembali ke default) dan
    /// Kembali. Perubahan langsung berlaku dan tersimpan. Dipakai dari Main Menu dan menu Pause; Esc juga menutupnya.
    /// Tab berganti begitu dipilih dengan A/D, sama seperti layar Ranking (revisi 23 Desember 2026).
    /// </summary>
    public class SettingsMenu : MonoBehaviour
    {
        [SerializeField] GameObject root;

        [Header("Tab")]
        [SerializeField] Button[] tabButtons;
        [SerializeField] GameObject[] tabPages;
        [SerializeField] Image[] tabBackgrounds;
        [SerializeField] Text[] tabLabels;
        [SerializeField] Sprite tabActive;
        [SerializeField] Sprite tabIdle;
        [SerializeField] Color tabTextActive = new Color32(0x16, 0x10, 0x24, 0xFF);
        [SerializeField] Color tabTextIdle = new Color32(0xB8, 0xA9, 0xD9, 0xFF);
        [Tooltip("Petunjuk di kiri bawah panel, satu per tab")]
        [SerializeField] Text footerHint;
        [SerializeField] string[] tabHints;

        [Header("Isi")]
        [SerializeField] VolumeStepper musicStepper;
        [SerializeField] VolumeStepper sfxStepper;
        [SerializeField] OptionSwitch fullscreenSwitch;
        [SerializeField] RebindRow[] rebindRows;
        [SerializeField] Button resetButton;
        [SerializeField] Button backButton;

        InputAction pauseAction;
        int currentTab;

        public bool IsOpen => root.activeSelf;
        /// <summary>Frame saat Settings ditutup (Esc yang sama tidak boleh ikut memicu menu lain).</summary>
        public int ClosedFrame { get; private set; } = -1;
        public event Action Closed;

        void Awake()
        {
            pauseAction = InputSystem.actions.FindAction("System/Pause", true);
            musicStepper.Changed += v => GameSettings.MusicVolume = v;
            sfxStepper.Changed += v => GameSettings.SfxVolume = v;
            fullscreenSwitch.Changed += v => GameSettings.Fullscreen = v;
            resetButton.onClick.AddListener(() => { GameSettings.ResetDefaults(); LoadValues(); });
            backButton.onClick.AddListener(Close);
            for (int i = 0; i < tabButtons.Length; i++)
            {
                int k = i;
                tabButtons[i].onClick.AddListener(() => ShowTab(k));
            }
            root.SetActive(false);
        }

        void FollowSelection()
        {
            var es = EventSystem.current;
            if (es == null || RebindRow.AnyRebinding) return;
            var go = es.currentSelectedGameObject;
            if (go == null || !go.activeInHierarchy) { es.SetSelectedGameObject(tabButtons[currentTab].gameObject); return; } // klik di tempat kosong: pilihan tidak hilang
            for (int i = 0; i < tabButtons.Length; i++) if (i != currentTab && tabButtons[i].gameObject == go) ShowTab(i);
        }

        void LoadValues()
        {
            musicStepper.SetValueWithoutNotify(GameSettings.MusicVolume);
            sfxStepper.SetValueWithoutNotify(GameSettings.SfxVolume);
            fullscreenSwitch.SetValueWithoutNotify(GameSettings.Fullscreen);
            foreach (var r in rebindRows) r.Refresh();
        }

        void ShowTab(int index)
        {
            currentTab = Mathf.Clamp(index, 0, tabPages.Length - 1);
            for (int i = 0; i < tabPages.Length; i++)
            {
                bool on = i == currentTab;
                tabPages[i].SetActive(on);
                if (i < tabBackgrounds.Length) tabBackgrounds[i].sprite = on ? tabActive : tabIdle;
                if (i < tabLabels.Length) tabLabels[i].color = on ? tabTextActive : tabTextIdle;
            }
            if (footerHint != null && currentTab < tabHints.Length) footerHint.text = tabHints[currentTab];
        }

        public void Open()
        {
            root.SetActive(true);
            LoadValues();
            ShowTab(0);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(tabButtons[0].gameObject);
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
            if (!IsOpen) return;
            FollowSelection();
            if (!pauseAction.WasPressedThisFrame()) return;
            if (RebindRow.AnyRebinding || RebindRow.EndedFrame == Time.frameCount) return; // Esc membatalkan ubah tombol, bukan menutup
            Close();
        }
    }
}
