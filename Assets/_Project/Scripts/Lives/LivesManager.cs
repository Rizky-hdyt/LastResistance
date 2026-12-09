using System;
using System.Collections;
using LastResistance.Health;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastResistance.Lives
{
    /// <summary>
    /// Nyawa, checkpoint, respawn, dan Game Over (GDD A.8, 2, 3.5, 6.10).
    /// HP habis → animasi mati → nyawa −1 → respawn di checkpoint terakhir (atau awal area) dengan HP penuh, lalu
    /// animasi bangun. Jatuh ke lubang langsung kehilangan nyawa. Nyawa habis → Game Over → area diulang dari awal.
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
        /// <summary>Animasi mati sedang berjalan (nyawa belum dikurangi).</summary>
        public bool IsDying { get; private set; }
        public Checkpoint CurrentCheckpoint { get; private set; }

        /// <summary>(nyawa tersisa)</summary>
        public event Action<int> LivesChanged;
        public event Action Respawned;
        public event Action GameOver;

        PlayerAnimator playerAnimator;
        PlayerFacing playerFacing;
        Coroutine riseRoutine;

        void Awake()
        {
            Instance = this;
            Lives = data.livesPerArea;
            Time.timeScale = 1f;
            LastResistance.Core.GameplayInput.SetEnabled(true);
            playerAnimator = playerMovement.GetComponent<PlayerAnimator>();
            playerFacing = playerMovement.GetComponent<PlayerFacing>();
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        void OnEnable() => playerHealth.Died += OnPlayerDied;
        void OnDisable() => playerHealth.Died -= OnPlayerDied;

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

        /// <summary>
        /// Pindahkan titik respawn tanpa menyimpan kondisi (keluar dari Secret Mission): kondisi saat respawn tetap kondisi
        /// checkpoint terakhir, jadi amunisi khusus yang baru didapat hilang jika pemain mati sebelum checkpoint berikutnya
        /// (GDD A.8).
        /// </summary>
        public void SetRespawnPoint(Checkpoint point) => CurrentCheckpoint = point;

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

        // HP habis: tampilkan animasi mati dulu (timer area tetap berjalan, GDD A.8), baru kurangi nyawa.
        void OnPlayerDied() => StartCoroutine(DeathSequence());

        IEnumerator DeathSequence()
        {
            IsDying = true;
            SetControlLocked(true);
            if (playerAnimator != null) playerAnimator.PlayDeath();
            yield return new WaitForSeconds(data.deathDuration);
            IsDying = false;
            LoseLife();
        }

        void SetControlLocked(bool locked)
        {
            playerMovement.SetMovementLocked(locked);
            if (playerFacing != null) playerFacing.Frozen = locked;
        }

        /// <summary>Kehilangan 1 nyawa (setelah animasi mati, atau langsung saat jatuh ke lubang).</summary>
        public void LoseLife()
        {
            if (IsGameOver || IsDying) return;
            Lives = Mathf.Max(0, Lives - 1);
            LivesChanged?.Invoke(Lives);

            if (Lives == 0)
            {
                IsGameOver = true;
                if (LastResistance.Level.AreaContext.Current != null) LastResistance.Meta.RunSession.RegisterGameOver(LastResistance.Level.AreaContext.Current.Data.areaName); // GDD 6.9
                playerMovement.SetMovementLocked(true);
                Time.timeScale = 0f; // gameplay berhenti selama layar Game Over (GDD 6.10)
                LastResistance.Core.GameplayInput.SetEnabled(false); // tombol tembak dsb. tidak bekerja di balik layar Game Over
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
            if (riseRoutine != null) StopCoroutine(riseRoutine);
            riseRoutine = StartCoroutine(RiseSequence());
            Respawned?.Invoke();
        }

        // Animasi bangun di checkpoint; gerak dikunci selama animasi (usulan).
        IEnumerator RiseSequence()
        {
            SetControlLocked(true);
            if (playerAnimator != null) playerAnimator.PlayRise(data.respawnRiseDuration);
            yield return new WaitForSeconds(data.respawnRiseDuration);
            SetControlLocked(false);
            riseRoutine = null;
        }

        /// <summary>Ulangi Area: mulai lagi dari awal area dengan kondisi saat pertama masuk (GDD 6.10).</summary>
        public void RestartArea()
        {
            Time.timeScale = 1f;
            LastResistance.Core.GameplayInput.SetEnabled(true);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
