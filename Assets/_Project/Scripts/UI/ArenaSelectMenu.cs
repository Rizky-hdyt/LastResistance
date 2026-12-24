using System;
using LastResistance.Meta;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Layar Pilih Map (GDD 6.13). Revisi 13 Desember 2026: langsung muncul setelah Start Game (tanpa Input Username dan Pilih
    /// Karakter). Revisi 14 Desember 2026 (desain "Pilih map@1x"): empat kartu map dengan gambar kecil, nomor, nama, dan status
    /// (SELESAI + waktu terbaik, BARU belum dimainkan, atau terkunci "Selesaikan map sebelumnya"), panel rincian map yang
    /// sedang dipilih (subjudul, nama, kesulitan, rekor, ruang rahasia ditemukan atau belum) dan tombol MULAI. A/D atau panah
    /// memilih kartu, Enter memulai, Esc kembali ke Main Menu, N = New Game (hapus progres, Time Record tetap). Cutscene
    /// pembuka dihapus (14 Desember 2026): Ruined City langsung dimulai.
    /// </summary>
    public class ArenaSelectMenu : MonoBehaviour
    {
        [Serializable]
        public class Card
        {
            public Button button;
            public Image thumbnail;
            [Tooltip("Gembok besar di atas gambar kecil, tampil saat map terkunci")]
            public GameObject lockOverlay;
            public Text number;
            public Text title;
            public Text status;
            [Tooltip("Ikon kecil sebelum status: centang (selesai) atau gembok (terkunci)")]
            public Image statusIcon;
            [Tooltip("Lencana BARU untuk map terbuka yang belum pernah diselesaikan")]
            public GameObject newBadge;
        }

        [SerializeField] ArenaCatalog catalog;
        [SerializeField] Text header;
        [SerializeField] Card[] cards;
        [Header("Panel rincian")]
        [SerializeField] Text detailSubtitle;
        [SerializeField] Text detailName;
        [SerializeField] Image[] difficultyIcons;
        [SerializeField] Sprite difficultyOn;
        [SerializeField] Sprite difficultyOff;
        [SerializeField] Text recordText;
        [SerializeField] Text secretText;
        [SerializeField] Button startButton;
        [Header("Ikon status")]
        [SerializeField] Sprite checkIcon;
        [SerializeField] Sprite lockIcon;
        [Header("Tombol lain")]
        [SerializeField] Button backButton;
        [SerializeField] Button newGameButton;
        [Header("Konfirmasi New Game")]
        [SerializeField] GameObject confirmPanel;
        [SerializeField] Text confirmText;
        [SerializeField] Button confirmYes;
        [SerializeField] Button confirmNo;
        [SerializeField] string menuScene = "MainMenu";

        static readonly Color Light = new Color32(0xF4, 0xE9, 0xD8, 0xFF), Dim = new Color32(0x8E, 0x82, 0x99, 0xFF);
        static readonly Color Green = new Color32(0x5B, 0xD1, 0x7A, 0xFF);
        static readonly Color LockedTint = new Color(0.22f, 0.2f, 0.27f);
        const float StatusGap = 5f; // jarak ikon atau lencana ke tulisan status, piksel

        static string User => string.IsNullOrEmpty(PlayerSession.Username) ? PlayerSession.DefaultUsername : PlayerSession.Username;
        static string Character => CharacterSelection.Selected != null ? CharacterSelection.Selected.characterName : "Rex";

        int selected = -1;
        InputAction cancelAction;

        void Awake()
        {
            Time.timeScale = 1f;
            PlayerSession.Username = User;
            for (int i = 0; i < cards.Length; i++)
            {
                int k = i;
                cards[i].button.onClick.AddListener(() => Play(k));
            }
            startButton.onClick.AddListener(() => Play(selected));
            newGameButton.onClick.AddListener(AskNewGame);
            backButton.onClick.AddListener(Back);
            confirmYes.onClick.AddListener(NewGame);
            confirmNo.onClick.AddListener(CloseConfirm);
            confirmPanel.SetActive(false);
            cancelAction = InputSystem.actions != null ? InputSystem.actions.FindAction("System/Pause", false) : null;
            Refresh();
        }

        void Start()
        {
            // Mulai dari map terbuka terakhir (map yang paling mungkin dimainkan berikutnya).
            int last = 0;
            for (int i = 0; i < cards.Length && i < catalog.arenas.Length; i++) if (Unlocked(i)) last = i;
            Select(cards[last].button);
            ShowDetail(last);
        }

        void Update()
        {
            var es = EventSystem.current;
            if (confirmPanel.activeSelf)
            {
                if (Pressed(cancelAction, Key.Escape)) CloseConfirm();
                return;
            }
            if (Pressed(cancelAction, Key.Escape)) { Back(); return; }
            if (Keyboard.current != null && Keyboard.current.nKey.wasPressedThisFrame) { AskNewGame(); return; }
            if (es == null) return;
            var go = es.currentSelectedGameObject;
            int i = Array.FindIndex(cards, c => c.button.gameObject == go);
            if (i >= 0 && i != selected) ShowDetail(i);
            if (go == null && selected >= 0) Select(cards[selected].button); // klik di tempat kosong: pilihan tidak hilang
        }

        static bool Pressed(InputAction action, Key key) =>
            (action != null && action.enabled && action.WasPressedThisFrame()) || (Keyboard.current != null && Keyboard.current[key].wasPressedThisFrame);

        static void Select(Selectable s)
        {
            if (EventSystem.current != null && s != null) EventSystem.current.SetSelectedGameObject(s.gameObject);
        }

        bool Unlocked(int i) => i == 0 || SaveSystem.IsUnlocked(User, Character, catalog.arenas[i].name);
        bool Available(int i) => !string.IsNullOrEmpty(catalog.arenas[i].scene) && Application.CanStreamedLevelBeLoaded(catalog.arenas[i].scene);
        string ShortName(int i) => (string.IsNullOrEmpty(catalog.arenas[i].shortName) ? catalog.arenas[i].name : catalog.arenas[i].shortName).ToUpperInvariant();

        void Refresh()
        {
            int opened = 0, total = Mathf.Min(cards.Length, catalog.arenas.Length);
            for (int i = 0; i < total; i++) if (Unlocked(i)) opened++;
            header.text = $"{opened} DARI {total} MAP TERBUKA";
            for (int i = 0; i < total; i++)
            {
                var a = catalog.arenas[i];
                var c = cards[i];
                bool open = Unlocked(i), ready = Available(i);
                float best = SaveSystem.BestTime(User, a.name);
                c.number.text = $"MAP {i + 1:00}";
                c.title.text = ShortName(i);
                c.title.color = open ? Light : Dim;
                if (c.thumbnail != null) { c.thumbnail.sprite = a.thumbnail; c.thumbnail.color = open ? Color.white : LockedTint; }
                if (c.lockOverlay != null) c.lockOverlay.SetActive(!open);
                c.newBadge.SetActive(open && ready && best < 0f);
                Sprite icon = !open ? lockIcon : best >= 0f ? checkIcon : null;
                c.statusIcon.gameObject.SetActive(icon != null);
                c.statusIcon.sprite = icon;
                c.statusIcon.color = !open ? Dim : Green;
                c.status.color = Light;
                if (!open) { c.status.text = $"SELESAIKAN MAP {i:00}"; c.status.color = Dim; }
                else if (!ready) { c.status.text = "BELUM TERSEDIA"; c.status.color = Dim; }
                else if (best >= 0f) c.status.text = $"<color=#5BD17A>SELESAI</color> <color=#F5B041>{AreaTimer.Format(best)}</color>";
                else c.status.text = "BELUM DIMAINKAN";
                // Tulisan status mulai sesudah ikon atau lencana BARU.
                var badge = (RectTransform)c.newBadge.transform;
                var mark = c.statusIcon.rectTransform;
                var p = c.status.rectTransform.anchoredPosition;
                p.x = badge.anchoredPosition.x + (c.newBadge.activeSelf ? badge.sizeDelta.x + StatusGap : icon != null ? mark.sizeDelta.x + StatusGap : 0f);
                c.status.rectTransform.anchoredPosition = p;
            }
        }

        void ShowDetail(int i)
        {
            selected = i;
            var a = catalog.arenas[i];
            bool open = Unlocked(i), ready = Available(i);
            detailSubtitle.text = $"MAP {i + 1:00} - {(string.IsNullOrEmpty(a.subtitle) ? a.name : a.subtitle).ToUpperInvariant()}";
            detailName.text = ShortName(i);
            detailName.color = open ? Light : Dim;
            for (int k = 0; k < difficultyIcons.Length; k++) difficultyIcons[k].sprite = k < a.difficulty ? difficultyOn : difficultyOff;
            float best = SaveSystem.BestTime(User, a.name);
            recordText.text = best >= 0f ? AreaTimer.Format(best) : "--:--.--";
            secretText.text = SaveSystem.SecretFound(User, Character, a.name) ? "DITEMUKAN" : "BELUM DITEMUKAN";
            startButton.interactable = open && ready;
            // Dari MULAI, W kembali ke kartu map yang sedang dipilih (bukan ke kartu yang letaknya paling dekat).
            startButton.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = cards[i].button };
        }

        // Map dipilih: sesi baru dengan bekal tersimpan map itu. Hanya permainan dari Ruined City yang dihitung sebagai
        // permainan utuh untuk waktu total (GDD A.8).
        void Play(int i)
        {
            if (i < 0 || i >= catalog.arenas.Length || !Unlocked(i) || !Available(i)) return;
            var a = catalog.arenas[i];
            RunSession.StartNewRun();
            RunSession.FullRun = i == 0;
            RunSession.PendingLoadout = i == 0 ? null : SaveSystem.GetLoadout(User, Character, a.name);
            SceneManager.LoadScene(a.scene);
        }

        void Back() => SceneManager.LoadScene(menuScene);

        void AskNewGame()
        {
            confirmText.text = "Progres akan dihapus.\nTime Record tetap tersimpan. Lanjut?";
            confirmPanel.SetActive(true);
            Select(confirmNo);
        }

        void CloseConfirm()
        {
            confirmPanel.SetActive(false);
            Select(cards[Mathf.Max(0, selected)].button);
        }

        void NewGame()
        {
            SaveSystem.DeleteProgress(User, Character);
            RunSession.StartNewRun();
            RunSession.FullRun = true;
            SceneManager.LoadScene(catalog.arenas[0].scene);
        }
    }
}
