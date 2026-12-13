using LastResistance.Core;
using LastResistance.Lives;
using LastResistance.UI;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Kumpulan objek misi satu ruang rahasia (usulan revisi 13 Desember 2026). Hadiah tetap peti amunisi khusus (GDD A.7,
    /// 4.3): peti terkunci sampai semua objek selesai. Bisa juga mematikan bahaya (misalnya semburan uap mati setelah 3
    /// katup ditutup) dan menampilkan jumlah objek selesai (panel lampu katup).
    /// </summary>
    public class SecretObjectiveGroup : MonoBehaviour, ICheckpointState
    {
        [SerializeField] SecretObjective[] objectives;
        [Tooltip("Peti amunisi khusus, terkunci sampai semua objek selesai")]
        [SerializeField] ItemChest rewardChest;
        [Tooltip("Bahaya yang mati setelah semua objek selesai (IPuzzleSwitchable). Boleh kosong")]
        [SerializeField] MonoBehaviour[] switchOff;
        [Tooltip("Penanda jumlah objek selesai: frame ke-n = n objek selesai. Boleh kosong")]
        [SerializeField] SpriteRenderer progressDisplay;
        [SerializeField] Sprite[] progressFrames;
        [SerializeField] string completeMessage = "Misi rahasia selesai. Peti amunisi khusus terbuka";

        bool complete;
        bool dirty = true;

        void Start()
        {
            foreach (var o in objectives) if (o != null) o.Completed += OnCompleted;
        }

        void OnCompleted(SecretObjective _)
        {
            bool was = complete;
            Refresh();
            if (complete && !was)
            {
                GameAudio.Play(SfxId.Checkpoint);
                HintBanner.Show(completeMessage);
            }
        }

        // Urutan RestoreState antar-objek tidak tentu, jadi dihitung ulang di frame berikutnya.
        void Update() { if (dirty) Refresh(); }

        void Refresh()
        {
            dirty = false;
            int n = 0;
            foreach (var o in objectives) if (o != null && o.IsDone) n++;
            complete = n == objectives.Length;
            if (progressDisplay != null && progressFrames != null && progressFrames.Length > 0)
                progressDisplay.sprite = progressFrames[Mathf.Min(n, progressFrames.Length - 1)];
            if (rewardChest != null) rewardChest.Locked = !complete;
            if (switchOff != null) foreach (var s in switchOff) if (s is IPuzzleSwitchable p) p.SetDisabled(complete);
        }

        public void SaveState() { }
        public void RestoreState() => dirty = true;
    }
}
