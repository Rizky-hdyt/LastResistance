using System;
using LastResistance.Health;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastResistance.Lives
{
    /// <summary>
    /// Nyawa, checkpoint, respawn, dan Game Over (GDD A.8, 2, 3.5, 6.10).
    /// HP habis atau jatuh ke lubang → nyawa −1 → respawn di checkpoint terakhir (atau awal area) dengan HP penuh.
    /// Nyawa habis → Game Over → area diulang dari awal.
    /// </summary>
    public class LivesManager : MonoBehaviour
    {
        [SerializeField] PlayerData data;
        [SerializeField] PlayerHealth playerHealth;
        [SerializeField] PlayerMovement playerMovement;
        [Tooltip("Titik awal area (tengah badan pemain)")]
        [SerializeField] Transform areaStart;

        public static LivesManager Instance { get; private set; }

        public int Lives { get; private set; }
        public bool IsGameOver { get; private set; }
        public Checkpoint CurrentCheckpoint { get; private set; }

        /// <summary>(nyawa tersisa)</summary>
        public event Action<int> LivesChanged;
        public event Action Respawned;
        public event Action GameOver;

        void Awake()
        {
            Instance = this;
            Lives = data.livesPerArea;
            Time.timeScale = 1f;
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        void OnEnable() => playerHealth.Died += LoseLife;
        void OnDisable() => playerHealth.Died -= LoseLife;

        void Start()
        {
            SaveAllStates(); // kondisi saat masuk area = titik pulih sebelum checkpoint pertama
            LivesChanged?.Invoke(Lives);
        }

        public void SetCheckpoint(Checkpoint checkpoint)
        {
            CurrentCheckpoint = checkpoint;
            SaveAllStates();
        }

        static void SaveAllStates()
        {
            foreach (var mb in FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include))
                if (mb is ICheckpointState s) s.SaveState();
        }

        static void RestoreAllStates()
        {
            foreach (var mb in FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include))
                if (mb is ICheckpointState s) s.RestoreState();
        }

        /// <summary>Kehilangan 1 nyawa (HP habis atau jatuh ke lubang).</summary>
        public void LoseLife()
        {
            if (IsGameOver) return;
            Lives = Mathf.Max(0, Lives - 1);
            LivesChanged?.Invoke(Lives);

            if (Lives == 0)
            {
                IsGameOver = true;
                playerMovement.SetMovementLocked(true);
                Time.timeScale = 0f; // gameplay berhenti selama layar Game Over (GDD 6.10)
                LastResistance.Core.GameAudio.StopMusic();
                LastResistance.Core.GameAudio.Play(LastResistance.Core.SfxId.UiGameOver); // jingle Game Over (GDD 8.2)
                GameOver?.Invoke();
                return;
            }
            Respawn();
        }

        void Respawn()
        {
            Vector2 pos = CurrentCheckpoint != null ? CurrentCheckpoint.RespawnPosition : (Vector2)areaStart.position;
            playerMovement.Teleport(pos);
            playerHealth.RestoreFull();
            RestoreAllStates(); // senjata, amunisi, peti kembali seperti saat checkpoint dilewati (GDD A.8)
            Respawned?.Invoke();
        }

        /// <summary>Ulangi Area: mulai lagi dari awal area dengan kondisi saat pertama masuk (GDD 6.10).</summary>
        public void RestartArea()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
