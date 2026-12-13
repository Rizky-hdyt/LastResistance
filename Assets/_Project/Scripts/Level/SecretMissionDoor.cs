using LastResistance.Core;
using LastResistance.Interaction;
using LastResistance.Inventory;
using LastResistance.Lives;
using LastResistance.Player;
using LastResistance.UI;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Pintu Secret Mission (GDD 2 Transisi ke Secret Mission, 4.1 Interaksi): pintu tersembunyi di area utama untuk masuk,
    /// dan pintu di dalam Secret Mission untuk kembali ke area utama. Dipakai dengan E.
    /// Usulan revisi 13 Desember 2026 (map ruang rahasia): pintu masuk bisa terkunci dan baru terbuka dengan key item yang
    /// ditemukan di level itu (sekring, kunci palka, kartu ID). E pertama memakai kuncinya dan memutar animasi membuka,
    /// E berikutnya masuk. Kondisi terkunci/terbuka mengikuti checkpoint saat respawn (GDD A.8).
    /// </summary>
    public class SecretMissionDoor : Interactable, ICheckpointState
    {
        [SerializeField] SecretMission mission;
        [Tooltip("True: pintu masuk di area utama. False: pintu keluar di dalam Secret Mission")]
        [SerializeField] bool entrance = true;

        [Header("Kunci (pintu masuk saja, boleh kosong)")]
        [Tooltip("Key item yang membuka pintu. Kosong = tidak terkunci")]
        [SerializeField] ItemData requiredKey;
        [SerializeField] string lockedMessage = "Terkunci";
        [SerializeField] string unlockedMessage = "Pintu rahasia terbuka";
        [Tooltip("Gambar pintu: terkunci (diulang), membuka (sekali), terbuka (diulang)")]
        [SerializeField] SpriteSequence doorVisual;
        [SerializeField] Sprite[] lockedFrames;
        [SerializeField] Sprite[] openingFrames;
        [SerializeField] Sprite[] openFrames;
        [Tooltip("Penanda di samping pintu (kotak sekring, pembaca kartu): terkunci dan diterima")]
        [SerializeField] SpriteSequence indicator;
        [SerializeField] Sprite[] indicatorLockedFrames;
        [SerializeField] Sprite[] indicatorOpenFrames;

        bool unlocked, savedUnlocked;

        bool Locked => entrance && requiredKey != null && !unlocked;

        void Start() => Show(true);

        public override void Interact(GameObject player)
        {
            var move = player.GetComponent<PlayerMovement>();
            if (move == null || mission == null) return;
            if (Locked)
            {
                var storage = player.GetComponent<PlayerStorage>();
                if (storage == null || !storage.RemoveKey(requiredKey))
                {
                    GameAudio.Play(SfxId.GunEmpty); // bunyi terkunci
                    HintBanner.Show(lockedMessage);
                    return;
                }
                unlocked = true;
                Show(false);
                GameAudio.Play(SfxId.DoorOpen);
                HintBanner.Show($"{requiredKey.itemName} dipakai. {unlockedMessage}");
                return;
            }
            SetPromptVisible(false);
            if (entrance) mission.Enter(move);
            else mission.Exit(move);
        }

        void Show(bool instant)
        {
            if (doorVisual != null && lockedFrames != null && lockedFrames.Length > 0)
            {
                if (Locked) doorVisual.Play(lockedFrames);
                else if (instant || openingFrames == null || openingFrames.Length == 0) doorVisual.Play(openFrames);
                else doorVisual.Play(openingFrames, false, openFrames);
            }
            if (indicator != null && indicatorLockedFrames != null && indicatorLockedFrames.Length > 0)
                indicator.Play(Locked ? indicatorLockedFrames : indicatorOpenFrames);
        }

        public void SaveState() => savedUnlocked = unlocked;

        public void RestoreState()
        {
            if (unlocked == savedUnlocked) return;
            unlocked = savedUnlocked;
            Show(true);
        }
    }
}
