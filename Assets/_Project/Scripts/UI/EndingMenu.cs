using LastResistance.Meta;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Layar Ending (GDD 6.11): setelah cutscene CORE SYSTEM dihancurkan, menampilkan waktu total dan waktu setiap area.
    /// Waktu total hanya untuk permainan utuh dari Ruined City (GDD A.8). Tombol Lihat Ranking dan Main Menu.
    /// </summary>
    public class EndingMenu : MonoBehaviour
    {
        [SerializeField] Text totalText;
        [SerializeField] Text[] areaNames;
        [SerializeField] Text[] areaTimes;
        [Tooltip("Keterangan saat permainan tidak dimulai dari Ruined City: waktu total tidak dihitung (GDD A.8)")]
        [SerializeField] GameObject partialNote;
        [SerializeField] Button rankingButton;
        [SerializeField] Button menuButton;
        [SerializeField] string rankingScene = "Ranking";
        [SerializeField] string menuScene = "MainMenu";

        void Awake()
        {
            Time.timeScale = 1f;
            totalText.text = RunSession.FullRun ? AreaTimer.Format(RunSession.TotalTime) : "--:--.--";
            if (partialNote != null) partialNote.SetActive(!RunSession.FullRun);
            for (int i = 0; i < areaNames.Length; i++)
            {
                bool has = i < RunSession.Splits.Count;
                areaNames[i].text = has ? RunSession.Splits[i].area.ToUpperInvariant() : "---";
                areaTimes[i].text = has ? AreaTimer.Format(RunSession.Splits[i].time) : "--:--.--";
            }
            rankingButton.onClick.AddListener(() => SceneManager.LoadScene(rankingScene));
            menuButton.onClick.AddListener(() => SceneManager.LoadScene(menuScene));
        }

        void Start()
        {
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(rankingButton.gameObject);
        }
    }
}
