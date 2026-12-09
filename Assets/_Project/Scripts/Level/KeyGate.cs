using LastResistance.Core;
using LastResistance.Interaction;
using LastResistance.Inventory;
using LastResistance.Lives;
using LastResistance.UI;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Gerbang keluar area yang terkunci (GDD 5.3, revisi 9 Desember 2026): dibuka dengan E jika pemain membawa key item
    /// yang sesuai (dipakai otomatis, GDD 4.3). Tanpa kunci, muncul pesan "Pintu terkunci" (GDD 6.5, usulan). Setelah
    /// terbuka, pintu keluar area aktif: melewatinya menghentikan timer dan menampilkan Area Result (<see cref="AreaExit"/>).
    /// </summary>
    public class KeyGate : Interactable, ICheckpointState
    {
        [SerializeField] ItemData key;
        [SerializeField] ArenaGate gate;
        [SerializeField] AreaExit exit;
        [Tooltip("Pesan saat pemain belum membawa kunci")]
        [SerializeField] string lockedMessage = "Gerbang terkunci. Butuh kunci gerbang";

        bool opened, savedOpened;

        public bool IsOpened => opened;
        public override bool CanInteract => !opened;

        public override void Interact(GameObject player)
        {
            if (opened) return;
            var storage = player.GetComponent<PlayerStorage>();
            if (storage == null || storage.Count(key) == 0)
            {
                GameAudio.Play(SfxId.GunEmpty); // bunyi terkunci (klip khusus menyusul, GDD 8.3)
                HintBanner.Show(lockedMessage);
                return;
            }
            storage.RemoveKey(key);
            HintBanner.Show($"{key.itemName} dipakai");
            Open(false);
            SetPromptVisible(false);
        }

        void Open(bool instant)
        {
            opened = true;
            gate.Set(false, instant);
            exit.Unlock();
        }

        public void SaveState() => savedOpened = opened;

        public void RestoreState()
        {
            if (savedOpened) { Open(true); return; }
            opened = false;
            if (!gate.IsClosed) gate.Set(true, true);
            exit.Lock();
        }
    }
}
