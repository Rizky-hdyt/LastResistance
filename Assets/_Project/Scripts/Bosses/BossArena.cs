using LastResistance.Core;
using LastResistance.Level;
using LastResistance.Lives;
using LastResistance.Meta;
using LastResistance.Player;
using UnityEngine;

namespace LastResistance.Bosses
{
    /// <summary>
    /// Alur Boss Battle (GDD 2 Transisi antar-level, 5.2, 9.5):
    /// 1. Pemain masuk arena → pintu arena tertutup, kamera dibatasi di dalam arena, Brute mengaum dan mulai menyerang.
    /// 2. Brute kalah → timer area berhenti (split time), kamera kembali bebas, peti persediaan muncul di arena.
    /// 3. Peti persediaan dibuka → pintu keluar arena terbuka; melewatinya menampilkan Area Result (AreaExit).
    /// Pemain mati saat Boss Battle → pintu terbuka lagi, kamera bebas, Brute kembali HP penuh di fase 1 (GDD A.8).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class BossArena : MonoBehaviour, ICheckpointState
    {
        [SerializeField] MutatedBrute boss;
        [Tooltip("Barikade di pintu masuk arena")]
        [SerializeField] ArenaGate entranceGate;
        [Tooltip("Rolling door pintu keluar arena (pintu masuk pabrik)")]
        [SerializeField] ArenaGate exitGate;
        [SerializeField] AreaExit exit;
        [SerializeField] ItemChest supplyChest;
        [SerializeField] AreaTimer timer;
        [SerializeField] CameraFollow cameraFollow;
        [Tooltip("Batas kamera selama Boss Battle (tepi kiri dan kanan arena), tile")]
        [SerializeField] Vector2 cameraMin = new Vector2(263.5f, -3f);
        [SerializeField] Vector2 cameraMax = new Vector2(305f, 30f);

        bool savedMin;
        Vector2 levelMin, levelMax;
        bool levelBounds;
        bool finished;

        public bool BattleStarted { get; private set; }

        void Awake()
        {
            levelBounds = cameraFollow.UseBounds; levelMin = cameraFollow.BoundsMin; levelMax = cameraFollow.BoundsMax;
            supplyChest.gameObject.SetActive(false);
            supplyChest.Opened += OnSupplyOpened;
            boss.Defeated += OnBossDefeated;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (BattleStarted || finished || boss.IsDefeated) return;
            if (other.GetComponentInParent<PlayerMovement>() == null) return;
            BattleStarted = true;
            entranceGate.Set(true);
            cameraFollow.SetBounds(cameraMin, cameraMax);
            boss.BeginBattle();
        }

        void OnBossDefeated()
        {
            finished = true;
            timer.Stop(); // GDD 2: setelah boss kalah timer area berhenti dan split time disimpan
            RestoreCamera();
            entranceGate.Set(false);
            supplyChest.gameObject.SetActive(true);
            GameAudio.Play(SfxId.Checkpoint);
        }

        void OnSupplyOpened()
        {
            exitGate.Set(false);
            exit.Unlock();
        }

        void RestoreCamera()
        {
            if (levelBounds) cameraFollow.SetBounds(levelMin, levelMax);
        }

        public void SaveState() { savedMin = true; }

        public void RestoreState()
        {
            if (!savedMin || finished) return;
            // Pemain mati saat Boss Battle: arena kembali seperti sebelum masuk.
            BattleStarted = false;
            entranceGate.Set(false, true);
            RestoreCamera();
        }
    }
}
