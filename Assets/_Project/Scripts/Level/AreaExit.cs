using LastResistance.Core;
using LastResistance.Meta;
using LastResistance.Inventory;
using LastResistance.Player;
using LastResistance.Weapons;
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

        [Tooltip("Arena pertama (selalu terbuka di Pilih Arena)")]
        [SerializeField] string firstArena = "Ruined City";

        /// <summary>
        /// GDD A.8 dan 2 (revisi 9 Desember 2026): split time masuk Time Record, arena berikutnya terbuka, dan bekal saat ini
        /// disimpan untuk arena berikutnya (per username + karakter). Bekal juga dibawa langsung jika pemain menekan Lanjut.
        /// Tidak menyimpan apa pun jika belum ada username (scene level dibuka langsung di Editor).
        /// </summary>
        void SaveProgress(PlayerMovement player, AreaData area, float split)
        {
            var weapons = player.GetComponent<PlayerWeapons>();
            var storage = player.GetComponent<PlayerStorage>();
            var applier = player.GetComponent<PlayerCharacterApplier>();
            if (area == null || weapons == null || storage == null) return;
            var loadout = LoadoutSnapshot.Capture(weapons, storage);
            RunSession.PendingLoadout = loadout;
            string user = PlayerSession.Username;
            string character = applier != null && applier.Current != null ? applier.Current.characterName : "";
            if (string.IsNullOrEmpty(user)) return;
            SaveSystem.AddTime(user, character, area.areaName, split);
            SaveSystem.SaveAreaCleared(user, character, firstArena, area.areaName, area.nextAreaName, loadout, SecretMission.FoundThisArea);
            // Area terakhir (tanpa area berikutnya; sejak 14 Desember 2026 Contaminated Zone, karena The CORE Facility disembunyikan
            // dulu): waktu total permainan utuh masuk Ranking, seperti GameVictory di Final Area (GDD A.8).
            if (string.IsNullOrEmpty(area.nextAreaName) && RunSession.FullRun)
                SaveSystem.AddTime(user, character, SaveSystem.TotalId, RunSession.TotalTime);
        }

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
            RunSession.FinishArea(areaName, split);
            SaveProgress(player, area, split);
            player.SetMovementLocked(true);
            GameplayInput.SetEnabled(false);
            GameAudio.StopMusic();
            GameAudio.Play(SfxId.AreaClear); // jingle Area Clear (GDD 8.2)
            resultPanel.Show(area, split, RunSession.TotalTime, SecretMission.FoundThisArea, gameOvers);
        }
    }
}
