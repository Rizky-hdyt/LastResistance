using System.Collections;
using LastResistance.Core;
using LastResistance.Level;
using LastResistance.Meta;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Layar Area Result (GDD 6.9): nama area, waktu area (split time), total waktu sementara, Secret Mission
    /// ditemukan atau tidak, dan jumlah Game Over di area itu. Tombol Lanjut ke area berikutnya. Jika scene area
    /// berikutnya belum ada di prototipe, pemain kembali ke Main Menu dan diberi keterangan. Revisi 14 Desember 2026 (desain
    /// "Area selesai@1x"): nama area di bawah judul, dan kotak "Berikutnya" berisi gambar kecil serta nama area berikutnya.
    /// </summary>
    public class AreaResultPanel : MonoBehaviour
    {
        [SerializeField] GameObject root;
        [SerializeField] CanvasGroup group;
        [SerializeField] Text areaTitle;
        [SerializeField] Text splitText;
        [SerializeField] Text totalText;
        [SerializeField] Text secretText;
        [SerializeField] Text gameOverText;
        [SerializeField] Text noteText;
        [SerializeField] Button continueButton;
        [Header("Desain 14 Desember 2026 (opsional)")]
        [SerializeField] Text areaSubtitle;
        [SerializeField] GameObject nextBox;
        [SerializeField] Image nextThumbnail;
        [SerializeField] Text nextLabel;
        [SerializeField] Text nextName;
        [SerializeField] ArenaCatalog catalog;
        [SerializeField] string mainMenuScene = "MainMenu";
        [Tooltip("Lama layar muncul perlahan, detik (usulan tampilan)")]
        [SerializeField] float fadeTime = 0.6f;

        string nextScene;
        bool nextAvailable;

        void Awake()
        {
            root.SetActive(false);
            continueButton.onClick.AddListener(Continue);
        }

        public void Show(AreaData area, float split, float total, bool secretFound, int gameOvers)
        {
            areaTitle.text = area != null ? $"AREA {area.areaNumber} SELESAI" : "AREA SELESAI";
            bool styled = areaSubtitle != null;
            if (styled) areaSubtitle.text = area != null ? area.areaName.ToUpperInvariant() : "";
            splitText.text = styled ? AreaTimer.Format(split) : $"{(area != null ? area.areaName : "")}   {AreaTimer.Format(split)}";
            totalText.text = RunSession.FullRun ? AreaTimer.Format(total) : "-"; // hanya permainan utuh dari Ruined City (GDD 6.9)
            secretText.text = styled ? (secretFound ? "DITEMUKAN" : "TIDAK DITEMUKAN") : (secretFound ? "Ditemukan" : "Tidak ditemukan");
            gameOverText.text = gameOvers.ToString();
            nextScene = area != null ? area.nextScene : "";
            nextAvailable = !string.IsNullOrEmpty(nextScene) && Application.CanStreamedLevelBeLoaded(nextScene);
            // Area terakhir: Lanjut membuka layar Ending (waktu total dan waktu tiap area), tanpa kotak area berikutnya.
            bool lastArea = area != null && string.IsNullOrEmpty(area.nextAreaName) && nextAvailable;
            noteText.text = lastArea ? "SEMUA MAP SELESAI. LANJUT KE LAYAR AKHIR"
                : nextAvailable ? (styled ? "" : $"Berikutnya: {area.nextAreaName}")
                : $"{(area != null && !string.IsNullOrEmpty(area.nextAreaName) ? area.nextAreaName : "Area berikutnya")} belum tersedia di prototipe. Lanjut kembali ke Main Menu.";
            if (nextBox != null)
            {
                nextBox.SetActive(nextAvailable && !lastArea);
                if (nextAvailable && !lastArea)
                {
                    nextLabel.text = $"BERIKUTNYA - AREA {area.areaNumber + 1}";
                    nextName.text = area.nextAreaName.ToUpperInvariant();
                    int k = catalog != null ? catalog.IndexOf(area.nextAreaName) : -1;
                    nextThumbnail.sprite = k >= 0 ? catalog.arenas[k].thumbnail : null;
                    nextThumbnail.enabled = nextThumbnail.sprite != null;
                }
            }
            root.SetActive(true);
            StartCoroutine(FadeIn());
        }

        IEnumerator FadeIn()
        {
            group.alpha = 0f;
            for (float t = 0f; t < fadeTime; t += Time.unscaledDeltaTime) { group.alpha = t / fadeTime; yield return null; }
            group.alpha = 1f;
            Time.timeScale = 0f;
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(continueButton.gameObject);
        }

        void Continue()
        {
            GameAudio.Play(SfxId.UiClick);
            Time.timeScale = 1f;
            GameplayInput.SetEnabled(true);
            if (!nextAvailable) RunSession.PendingLoadout = null; // kembali ke Main Menu: sesi berakhir (GDD A.8)
            SceneManager.LoadScene(nextAvailable ? nextScene : mainMenuScene);
        }
    }
}
