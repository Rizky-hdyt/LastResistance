using LastResistance.Meta;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Layar Pilih Arena / menu map (GDD 6.13). Revisi 13 Desember 2026: langsung muncul setelah Start Game (tanpa Input
    /// Username dan Pilih Karakter). Judul menampilkan jumlah map yang sudah terbuka. Empat kartu arena dengan ciri khasnya;
    /// arena terbuka bisa dipilih dan dimulai dengan bekal yang tersimpan untuknya, arena terkunci tampil gelap. Ruined City
    /// selalu dimulai dari cutscene pembuka (bisa dilewati). New Game menghapus progres setelah konfirmasi (Time Record
    /// tetap), lalu memutar cutscene pembuka dan Ruined City.
    /// </summary>
    public class ArenaSelectMenu : MonoBehaviour
    {
        [SerializeField] ArenaCatalog catalog;
        [SerializeField] Text header;
        [SerializeField] Button[] cards;
        [SerializeField] Text[] names;
        [SerializeField] Text[] features;
        [SerializeField] Text[] statuses;
        [SerializeField] Button newGameButton;
        [SerializeField] Button backButton;
        [Header("Konfirmasi New Game")]
        [SerializeField] GameObject confirmPanel;
        [SerializeField] Text confirmText;
        [SerializeField] Button confirmYes;
        [SerializeField] Button confirmNo;
        [SerializeField] string openingScene = "Cutscene_Opening";
        [SerializeField] string menuScene = "MainMenu";

        static string User => string.IsNullOrEmpty(PlayerSession.Username) ? PlayerSession.DefaultUsername : PlayerSession.Username;
        static string Character => CharacterSelection.Selected != null ? CharacterSelection.Selected.characterName : "Rex";

        void Awake()
        {
            Time.timeScale = 1f;
            PlayerSession.Username = User;
            for (int i = 0; i < cards.Length; i++)
            {
                int k = i;
                cards[i].onClick.AddListener(() => Play(k));
            }
            newGameButton.onClick.AddListener(AskNewGame);
            backButton.onClick.AddListener(() => SceneManager.LoadScene(menuScene));
            confirmYes.onClick.AddListener(NewGame);
            confirmNo.onClick.AddListener(() => { confirmPanel.SetActive(false); Select(newGameButton); });
            confirmPanel.SetActive(false);
            Refresh();
        }

        void Start() => Select(cards[0]);

        static void Select(Selectable s)
        {
            if (EventSystem.current != null && s != null) EventSystem.current.SetSelectedGameObject(s.gameObject);
        }

        bool Unlocked(int i) => i == 0 || SaveSystem.IsUnlocked(User, Character, catalog.arenas[i].name);
        bool Available(int i) => !string.IsNullOrEmpty(catalog.arenas[i].scene) && Application.CanStreamedLevelBeLoaded(catalog.arenas[i].scene);

        void Refresh()
        {
            var dim = new Color(0.35f, 0.34f, 0.38f);
            int opened = 0, total = Mathf.Min(cards.Length, catalog.arenas.Length);
            for (int i = 0; i < total; i++) if (Unlocked(i)) opened++;
            header.text = $"{opened} DARI {total} MAP TERBUKA";
            for (int i = 0; i < cards.Length && i < catalog.arenas.Length; i++)
            {
                var a = catalog.arenas[i];
                bool open = Unlocked(i), ready = Available(i);
                names[i].text = a.name.ToUpperInvariant();
                features[i].text = a.features;
                statuses[i].text = !open ? "TERKUNCI" : !ready ? "Belum tersedia" : "Main";
                cards[i].interactable = open && ready;
                if (cards[i].targetGraphic != null) cards[i].targetGraphic.color = open ? Color.white : dim;
                features[i].color = open ? new Color(0.93f, 0.87f, 0.76f) : new Color(0.55f, 0.53f, 0.56f);
            }
        }

        // Arena dipilih: sesi baru dengan bekal tersimpan arena itu. Hanya permainan dari Ruined City yang dihitung sebagai
        // permainan utuh untuk waktu total (GDD A.8).
        void Play(int i)
        {
            if (!Unlocked(i) || !Available(i)) return;
            var a = catalog.arenas[i];
            RunSession.StartNewRun();
            RunSession.FullRun = i == 0;
            RunSession.PendingLoadout = i == 0 ? null : SaveSystem.GetLoadout(User, Character, a.name);
            SceneManager.LoadScene(i == 0 ? openingScene : a.scene); // Ruined City lewat cutscene pembuka
        }

        void AskNewGame()
        {
            confirmText.text = $"Progres {Character} akan dihapus.\nTime Record tetap tersimpan. Lanjut?";
            confirmPanel.SetActive(true);
            Select(confirmNo);
        }

        void NewGame()
        {
            SaveSystem.DeleteProgress(User, Character);
            RunSession.StartNewRun();
            RunSession.FullRun = true;
            SceneManager.LoadScene(openingScene);
        }
    }
}
