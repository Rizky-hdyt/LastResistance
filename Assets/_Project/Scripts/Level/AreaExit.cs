using LastResistance.Core;
using LastResistance.Meta;
using LastResistance.Player;
using LastResistance.UI;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Pintu keluar arena boss (GDD 2 Transisi antar-level, 6.9, 9.5): saat pemain melewatinya, timer area berhenti,
    /// split time dicatat, dan layar Area Result tampil. Menurut GDD pintu baru terbuka setelah boss kalah dan peti
    /// persediaan dibuka; selama boss belum ada di prototipe, pintu sudah terbuka (<see cref="unlocked"/>).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class AreaExit : MonoBehaviour
    {
        [Tooltip("Pintu sudah terbuka. Nanti dibuka oleh boss kalah + peti persediaan dibuka (GDD 9.5); sementara terbuka")]
        [SerializeField] bool unlocked = true;
        [SerializeField] AreaTimer timer;
        [SerializeField] AreaResultPanel resultPanel;

        /// <summary>Area sudah selesai (pause dan input gameplay tidak lagi dipakai).</summary>
        public static bool AreaFinished { get; private set; }

        void Awake() => AreaFinished = false;

        public void Unlock() => unlocked = true;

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
            resultPanel.Show(area, split, RunSession.TotalTime, false, gameOvers);
        }
    }
}
