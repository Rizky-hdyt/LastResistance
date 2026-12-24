using LastResistance.Meta;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Layar Ranking (GDD A.8, 6.12): tab Ruined City, Abandoned Factory, Contaminated Zone, The CORE Facility, dan Total.
    /// Setiap tab menampilkan Top 10 lokal: peringkat, username, karakter (usulan), dan waktu terbaik. Tab Total hanya berisi
    /// waktu dari permainan utuh. Tanpa internet. Revisi 14 Desember 2026 (desain "Ranking@1x"): tab aktif oranye, tab map yang
    /// belum terbuka bergembok, medali untuk peringkat 1–3, baris kosong "---", Esc kembali ke Main Menu. A/D atau panah
    /// berpindah tab.
    /// </summary>
    public class RankingMenu : MonoBehaviour
    {
        [Tooltip("Penanda tab, urutan sama dengan tabs. Total = SaveSystem.TotalId")]
        [SerializeField] string[] tabIds = { "Ruined City", "Abandoned Factory", "Contaminated Zone", "The CORE Facility", SaveSystem.TotalId };
        [SerializeField] Button[] tabs;
        [SerializeField] Text[] rankTexts;
        [SerializeField] Text[] nameTexts;
        [SerializeField] Text[] characterTexts;
        [SerializeField] Text[] timeTexts;
        [SerializeField] Text emptyText;
        [SerializeField] Button backButton;
        [SerializeField] string menuScene = "MainMenu";
        [Header("Desain 14 Desember 2026 (opsional)")]
        [SerializeField] Text[] tabLabels;
        [Tooltip("Gembok di tab map yang belum terbuka (kosong untuk tab Total)")]
        [SerializeField] GameObject[] tabLocks;
        [SerializeField] Sprite tabActive;
        [SerializeField] Sprite tabIdle;
        [Tooltip("Ikon medali di baris 1, 2, 3")]
        [SerializeField] Image[] medals;
        [Tooltip("Sorot baris peringkat 1")]
        [SerializeField] GameObject firstRowHighlight;

        static readonly Color Light = new Color32(0xF4, 0xE9, 0xD8, 0xFF), Dim = new Color32(0x6E, 0x63, 0x80, 0xFF);
        static readonly Color Orange = new Color32(0xF5, 0xB0, 0x41, 0xFF), Ink = new Color32(0x16, 0x10, 0x24, 0xFF);

        const float LockShift = 6f; // tulisan tab bergeser memberi tempat gembok, piksel

        int current = -1;
        InputAction cancelAction;
        bool Styled => tabLabels != null && tabLabels.Length == tabs.Length;

        void Awake()
        {
            Time.timeScale = 1f;
            for (int i = 0; i < tabs.Length; i++) { int k = i; tabs[i].onClick.AddListener(() => Show(k)); }
            backButton.onClick.AddListener(Back);
            cancelAction = InputSystem.actions != null ? InputSystem.actions.FindAction("System/Pause", false) : null;
            string user = string.IsNullOrEmpty(PlayerSession.Username) ? PlayerSession.DefaultUsername : PlayerSession.Username;
            if (tabLocks != null)
                for (int i = 0; i < tabLocks.Length && i < tabIds.Length; i++)
                    if (tabLocks[i] != null)
                        tabLocks[i].SetActive(i > 0 && tabIds[i] != SaveSystem.TotalId && !SaveSystem.IsUnlocked(user, "Rex", tabIds[i]));
            Show(0);
        }

        void Start()
        {
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(tabs[0].gameObject);
        }

        void Update()
        {
            if ((cancelAction != null && cancelAction.enabled && cancelAction.WasPressedThisFrame())
                || (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)) { Back(); return; }
            var es = EventSystem.current;
            if (es == null) return;
            var go = es.currentSelectedGameObject;
            for (int i = 0; i < tabs.Length; i++) if (tabs[i].gameObject == go && i != current) Show(i); // pindah tab dengan A/D
            if (go == null && current >= 0) es.SetSelectedGameObject(tabs[current].gameObject);
        }

        void Back() => SceneManager.LoadScene(menuScene);

        void Show(int tab)
        {
            current = tab;
            for (int i = 0; i < tabs.Length; i++)
            {
                if (Styled)
                {
                    if (tabs[i].targetGraphic is Image img) img.sprite = i == tab ? tabActive : tabIdle;
                    bool locked = tabLocks != null && i < tabLocks.Length && tabLocks[i] != null && tabLocks[i].activeSelf;
                    tabLabels[i].color = i == tab ? Ink : locked ? Dim : Light;
                    var rt = tabLabels[i].rectTransform;
                    rt.anchoredPosition = new Vector2(locked ? LockShift : 0f, rt.anchoredPosition.y); // tinggi tulisan tetap seperti di scene
                }
                else if (tabs[i].targetGraphic != null) tabs[i].targetGraphic.color = i == tab ? Color.white : new Color(0.55f, 0.53f, 0.58f);
            }
            var top = SaveSystem.Top(tabIds[tab]);
            for (int r = 0; r < rankTexts.Length; r++)
            {
                bool has = r < top.Count;
                rankTexts[r].text = has || Styled ? $"{r + 1}." : "";
                nameTexts[r].text = has ? top[r].username : Styled ? "---" : "";
                characterTexts[r].text = has ? top[r].character.ToUpperInvariant() : Styled ? "---" : "";
                timeTexts[r].text = has ? AreaTimer.Format(top[r].seconds) : Styled ? "--:--.--" : "";
                if (Styled)
                {
                    var c = has ? Light : Dim;
                    rankTexts[r].color = nameTexts[r].color = characterTexts[r].color = c;
                    timeTexts[r].color = has && r == 0 ? Orange : c;
                }
                if (medals != null && r < medals.Length && medals[r] != null) medals[r].enabled = has;
            }
            if (firstRowHighlight != null) firstRowHighlight.SetActive(top.Count > 0);
            emptyText.text = top.Count == 0 && !Styled ? "Belum ada catatan waktu" : "";
        }
    }
}
