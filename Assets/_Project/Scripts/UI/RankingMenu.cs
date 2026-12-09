using LastResistance.Meta;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Layar Ranking (GDD A.8, 6.12): tab Ruined City, Abandoned Factory, Contaminated Zone, The CORE Facility, dan Total.
    /// Setiap tab menampilkan Top 10 lokal: peringkat, username, karakter (usulan), dan waktu terbaik. Tab Total hanya berisi
    /// waktu dari permainan utuh. Tanpa internet.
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

        int current;

        void Awake()
        {
            Time.timeScale = 1f;
            for (int i = 0; i < tabs.Length; i++) { int k = i; tabs[i].onClick.AddListener(() => Show(k)); }
            backButton.onClick.AddListener(() => SceneManager.LoadScene(menuScene));
            Show(0);
        }

        void Start()
        {
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(tabs[0].gameObject);
        }

        void Show(int tab)
        {
            current = tab;
            for (int i = 0; i < tabs.Length; i++)
                if (tabs[i].targetGraphic != null) tabs[i].targetGraphic.color = i == tab ? Color.white : new Color(0.55f, 0.53f, 0.58f);
            var top = SaveSystem.Top(tabIds[tab]);
            for (int r = 0; r < rankTexts.Length; r++)
            {
                bool has = r < top.Count;
                rankTexts[r].text = has ? $"{r + 1}." : "";
                nameTexts[r].text = has ? top[r].username : "";
                characterTexts[r].text = has ? top[r].character : "";
                timeTexts[r].text = has ? AreaTimer.Format(top[r].seconds) : "";
            }
            emptyText.text = top.Count == 0 ? "Belum ada catatan waktu" : "";
        }
    }
}
