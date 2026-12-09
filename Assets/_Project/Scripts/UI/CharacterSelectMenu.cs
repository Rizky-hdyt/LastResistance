using LastResistance.Meta;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Layar Pilih Karakter (GDD 6.4, revisi 9 Desember 2026): dua kartu, Rex dan Kai, masing-masing menampilkan sprite,
    /// senjata, HP, serta skill dan kelebihannya. Klik kartu untuk memilih, lalu Mulai: sesi baru dimulai dan cutscene
    /// pembuka diputar sebelum Ruined City, atau ke Pilih Arena jika sudah punya progres.
    /// </summary>
    public class CharacterSelectMenu : MonoBehaviour
    {
        [SerializeField] CharacterData[] characters;
        [Tooltip("Kartu yang bisa diklik, urutan sama dengan characters")]
        [SerializeField] Button[] cards;
        [Tooltip("Bingkai sorot kartu terpilih, urutan sama dengan characters")]
        [SerializeField] Image[] highlights;
        [SerializeField] Image[] portraits;
        [SerializeField] Text[] names;
        [SerializeField] Text[] details;
        [SerializeField] Button startButton;
        [SerializeField] Button backButton;
        [SerializeField] string nextScene = "Cutscene_Opening";
        [SerializeField] string menuScene = "MainMenu";
        [Tooltip("Layar Pilih Arena, jika username + karakter sudah punya progres (GDD 6.13)")]
        [SerializeField] string arenaScene = "LevelSelect";
        [Tooltip("Tombol Kembali menuju layar Input Username")]
        [SerializeField] string usernameScene = "UsernameInput";

        int selected;

        void Awake()
        {
            Time.timeScale = 1f;
            for (int i = 0; i < cards.Length; i++)
            {
                int k = i;
                cards[i].onClick.AddListener(() => Choose(k));
                Fill(i);
            }
            startButton.onClick.AddListener(StartGame);
            backButton.onClick.AddListener(() => SceneManager.LoadScene(usernameScene));
            int prev = System.Array.IndexOf(characters, CharacterSelection.Selected);
            Choose(prev >= 0 ? prev : 0);
        }

        void Start()
        {
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(cards[selected].gameObject);
        }

        void Fill(int i)
        {
            var c = characters[i];
            if (portraits[i] != null) portraits[i].sprite = c.portrait;
            names[i].text = c.characterName.ToUpperInvariant();
            string weapon = c.weaponLevels != null && c.weaponLevels.Length > 0 && c.weaponLevels[0] != null ? c.weaponLevels[0].weaponName : "-";
            details[i].text = $"{c.role}\nSenjata: {weapon}\nHP {c.maxHP}\n{c.skills}";
        }

        void Choose(int i)
        {
            selected = i;
            // Kartu terpilih terang dengan bingkai sorot; kartu lain diredupkan (usulan tampilan).
            var dim = new Color(0.45f, 0.43f, 0.48f);
            for (int k = 0; k < cards.Length; k++)
            {
                bool on = k == i;
                if (k < highlights.Length && highlights[k] != null) highlights[k].enabled = on;
                if (cards[k].targetGraphic != null) cards[k].targetGraphic.color = on ? Color.white : dim;
                if (k < portraits.Length && portraits[k] != null) portraits[k].color = on ? Color.white : dim;
            }
        }

        // GDD 3.1: jika username + karakter ini sudah punya progres, ke Pilih Arena. Jika belum, permainan baru dari
        // cutscene pembuka dan Ruined City (permainan utuh).
        void StartGame()
        {
            CharacterSelection.Selected = characters[selected];
            RunSession.StartNewRun();
            if (SaveSystem.HasProgress(PlayerSession.Username, characters[selected].characterName))
            {
                SceneManager.LoadScene(arenaScene);
                return;
            }
            RunSession.FullRun = true;
            SceneManager.LoadScene(nextScene);
        }
    }
}
