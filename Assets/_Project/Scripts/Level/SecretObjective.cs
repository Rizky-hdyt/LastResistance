using System;
using LastResistance.Core;
using LastResistance.Interaction;
using LastResistance.Inventory;
using LastResistance.Lives;
using LastResistance.UI;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Objek misi di dalam ruang rahasia (usulan revisi 13 Desember 2026, map ruang rahasia): genset, meja siaran, katup,
    /// lemari serum, terminal data. Dipakai dengan E. Bisa butuh key item (misalnya jeriken bensin, dipakai habis) atau
    /// objek lain yang harus selesai lebih dulu (misalnya siaran butuh genset menyala). Setelah semua objek satu
    /// <see cref="SecretObjectiveGroup"/> selesai, peti amunisi khusus terbuka. Kondisinya mengikuti checkpoint (GDD A.8):
    /// mati di dalam Secret Mission mengulang dari awal.
    /// </summary>
    public class SecretObjective : Interactable, ICheckpointState
    {
        [Tooltip("Key item yang dipakai saat objek digunakan. Kosong = tidak perlu item")]
        [SerializeField] ItemData requiredItem;
        [SerializeField] string missingMessage = "Butuh item";
        [Tooltip("Objek yang harus selesai lebih dulu. Boleh kosong")]
        [SerializeField] SecretObjective prerequisite;
        [SerializeField] string prerequisiteMessage = "Belum bisa dipakai";
        [SerializeField] string doneMessage = "";

        [Header("Gambar")]
        [SerializeField] SpriteSequence visual;
        [Tooltip("Saat prasyarat belum selesai (boleh kosong = memakai frame siap)")]
        [SerializeField] Sprite[] waitingFrames;
        [Tooltip("Siap dipakai")]
        [SerializeField] Sprite[] idleFrames;
        [Tooltip("Diputar sekali saat dipakai (boleh kosong)")]
        [SerializeField] Sprite[] workingFrames;
        [Tooltip("Selesai (diulang)")]
        [SerializeField] Sprite[] doneFrames;
        [Tooltip("Ditampilkan setelah selesai, misalnya layer lampu menyala")]
        [SerializeField] GameObject[] showWhenDone;

        bool done, savedDone, shownReady;

        public bool IsDone => done;
        public event Action<SecretObjective> Completed;
        public override bool CanInteract => !done;

        void Start() => Show(true);

        void Update()
        {
            // Gambar "menunggu" berganti ke "siap" begitu prasyaratnya selesai (misalnya layar siaran setelah genset menyala).
            if (!done && prerequisite != null && prerequisite.IsDone != shownReady) Show(true);
        }

        public override void Interact(GameObject player)
        {
            if (done) return;
            if (prerequisite != null && !prerequisite.IsDone)
            {
                GameAudio.Play(SfxId.GunEmpty);
                HintBanner.Show(prerequisiteMessage);
                return;
            }
            if (requiredItem != null)
            {
                var storage = player.GetComponent<PlayerStorage>();
                if (storage == null || !storage.RemoveKey(requiredItem))
                {
                    GameAudio.Play(SfxId.GunEmpty);
                    HintBanner.Show(missingMessage);
                    return;
                }
            }
            done = true;
            SetPromptVisible(false);
            Show(false);
            GameAudio.Play(SfxId.DoorOpen);
            if (!string.IsNullOrEmpty(doneMessage)) HintBanner.Show(doneMessage);
            Completed?.Invoke(this);
        }

        void Show(bool instant)
        {
            shownReady = prerequisite == null || prerequisite.IsDone;
            if (showWhenDone != null) foreach (var g in showWhenDone) if (g != null) g.SetActive(done);
            if (visual == null) return;
            if (done)
            {
                if (instant || workingFrames == null || workingFrames.Length == 0) visual.Play(doneFrames);
                else visual.Play(workingFrames, false, doneFrames);
            }
            else visual.Play(!shownReady && waitingFrames != null && waitingFrames.Length > 0 ? waitingFrames : idleFrames);
        }

        public void SaveState() => savedDone = done;

        public void RestoreState()
        {
            done = savedDone;
            Show(true);
        }
    }
}
