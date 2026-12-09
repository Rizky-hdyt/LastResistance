using LastResistance.Core;
using LastResistance.Meta;
using LastResistance.Player;
using LastResistance.UI;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Pintu keluar area (GDD 2 Transisi antar-level, 6.9, revisi 9 Desember 2026): saat pemain melewatinya, timer area
    /// berhenti, split time dicatat, dan layar Area Result tampil. Pintu baru terbuka setelah puzzle area selesai
    /// (<see cref="Unlock"/>, dipanggil <see cref="KeyGate"/>). Simpan progres menyusul di Tahap 6.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class AreaExit : MonoBehaviour
    {
        [Tooltip("Pintu sudah terbuka. Dibuka KeyGate setelah puzzle area selesai (GDD 5.3)")]
        [SerializeField] bool unlocked;
        [SerializeField] AreaTimer timer;
        [SerializeField] AreaResultPanel resultPanel;

        /// <summary>Area sudah selesai (pause dan input gameplay tidak lagi dipakai).</summary>
        public static bool AreaFinished { get; private set; }

        void Awake() => AreaFinished = false;

        public void Unlock() => unlocked = true;

        /// <summary>Kunci lagi saat pemain respawn ke checkpoint sebelum gerbang dibuka (GDD A.8).</summary>
        public void Lock() => unlocked = false;

        void OnTriggerEnter2D(Collider2D other)
        {
            if (!unlocked || AreaFinished) return;
            var player = other.GetComponentInParent<PlayerMovement>();
            if (player == null) return;
            AreaFinished = true;
            timer.Stop();                                            // split time area (GDD A.8)
            float split = timer.Elapsed;
            var area = AreaContext.Current != null ? AreaContext.Current.Data : null;
            string areaName = area != null ? area.areaName : "";
            int gameOvers = RunSession.GameOverCount(areaName);
            RunSession.FinishArea(split);
            player.SetMovementLocked(true);
            GameplayInput.SetEnabled(false);
            GameAudio.Play(SfxId.Checkpoint);
            resultPanel.Show(area, split, RunSession.TotalTime, SecretMission.FoundThisArea, gameOvers);
        }
    }
}
