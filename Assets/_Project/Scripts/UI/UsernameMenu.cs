using LastResistance.Meta;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Input Username (GDD A.1, 6.3): kolom teks maksimal 10 karakter dan tombol Lanjut. Jika kolom kosong, Lanjut tidak
    /// aktif dan muncul pesan "Username tidak boleh kosong". Username dipakai untuk Time Record dan progres arena.
    /// </summary>
    public class UsernameMenu : MonoBehaviour
    {
        [SerializeField] InputField field;
        [SerializeField] Button nextButton;
        [SerializeField] Button backButton;
        [SerializeField] Text message;
        [SerializeField] string nextScene = "CharacterSelect";
        [SerializeField] string menuScene = "MainMenu";

        void Awake()
        {
            Time.timeScale = 1f;
            field.characterLimit = PlayerSession.MaxUsernameLength;
            field.text = PlayerSession.Username;
            field.onValueChanged.AddListener(_ => Refresh());
            field.onSubmit.AddListener(_ => { if (nextButton.interactable) Next(); });
            nextButton.onClick.AddListener(Next);
            backButton.onClick.AddListener(() => SceneManager.LoadScene(menuScene));
            Refresh();
        }

        void Start()
        {
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(field.gameObject);
            field.ActivateInputField();
        }

        string Clean => field.text.Trim();

        void Refresh()
        {
            bool ok = Clean.Length > 0;
            nextButton.interactable = ok;
            message.text = ok ? "" : "Username tidak boleh kosong";
        }

        void Next()
        {
            if (Clean.Length == 0) return;
            PlayerSession.Username = Clean;
            SceneManager.LoadScene(nextScene);
        }
    }
}
