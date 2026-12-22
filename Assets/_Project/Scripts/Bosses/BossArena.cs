using LastResistance.Core;
using LastResistance.Level;
using LastResistance.Lives;
using LastResistance.Player;
using UnityEngine;

namespace LastResistance.Bosses
{
    /// <summary>
    /// Pemicu pertarungan di ruang boss (uji coba boss area, 12 Desember 2026, pola GDD 5.2 dan 9.5):
    /// pemain masuk area pemicu → pintu masuk tertutup (jika ada) dan boss mulai menyerang. Boss kalah → pintu terbuka.
    /// Pemain mati saat bertarung → boss kembali HP penuh di fase 1 dan pertarungan dimulai lagi saat pemain masuk (GDD A.8).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class BossArena : MonoBehaviour, ICheckpointState
    {
        [Tooltip("Komponen boss yang mengimplementasikan IArenaBoss (MutantZombieBoss, SangJagalBoss)")]
        [SerializeField] MonoBehaviour boss;
        [Tooltip("Pintu masuk ruang boss (opsional)")]
        [SerializeField] ArenaGate entranceGate;
        [Tooltip("Pintu keluar ruang boss, terbuka setelah boss kalah (opsional)")]
        [SerializeField] ArenaGate exitGate;
        [Tooltip("Pintu keluar area (Area Result) yang baru aktif setelah boss kalah (opsional)")]
        [SerializeField] AreaExit areaExit;
        [Tooltip("Pesan setelah boss kalah (opsional, usulan)")]
        [SerializeField] string defeatedHint = "";

        IArenaBoss arenaBoss;

        public bool BattleStarted { get; private set; }

        void Awake()
        {
            arenaBoss = boss as IArenaBoss;
            if (arenaBoss == null) { Debug.LogError($"{name}: boss belum diisi atau bukan IArenaBoss", this); enabled = false; return; }
            arenaBoss.Defeated += OnBossDefeated;
        }

        // Stay, bukan Enter: setelah respawn di dalam area pemicu, pertarungan tetap bisa dimulai lagi.
        void OnTriggerStay2D(Collider2D other)
        {
            if (arenaBoss == null || BattleStarted || arenaBoss.IsDefeated) return;
            if (other.GetComponentInParent<PlayerMovement>() == null) return;
            BattleStarted = true;
            if (entranceGate != null) entranceGate.Set(true);
            arenaBoss.BeginBattle();
            GameAudio.PlayBossMusic(); // GDD 8.2
        }

        void OnBossDefeated()
        {
            GameAudio.PlayAreaMusic();
            if (entranceGate != null) entranceGate.Set(false);
            if (exitGate != null) exitGate.Set(false);
            if (areaExit != null) areaExit.Unlock();
            if (!string.IsNullOrEmpty(defeatedHint)) LastResistance.UI.HintBanner.Show(defeatedHint);
            GameAudio.Play(SfxId.Checkpoint);
        }

        public void SaveState() { }

        public void RestoreState()
        {
            if (arenaBoss == null || arenaBoss.IsDefeated) return;
            BattleStarted = false;
            GameAudio.PlayAreaMusic();
            if (entranceGate != null) entranceGate.Set(false, true);
            if (areaExit != null) areaExit.Lock();
        }
    }
}
