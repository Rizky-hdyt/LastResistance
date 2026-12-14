using System;
using System.Collections.Generic;
using LastResistance.Core;
using LastResistance.Health;
using LastResistance.Level;
using LastResistance.Lives;
using LastResistance.UI;
using UnityEngine;

namespace LastResistance.Enemies
{
    /// <summary>
    /// Kelompok Soldier dan kemampuan tersembunyi "memanggil bantuan" (GDD 5.1, Tabel Data 6):
    /// - Kelompok berisi minimal 2 Soldier. Jika tinggal 1 dan Soldier itu tidak dikalahkan dalam 3 detik, ia memakai radio
    ///   selama 1,5 detik. Jika ia kalah sebelum selesai, bantuan batal. Setiap kelompok hanya memanggil bantuan satu kali.
    /// - Setelah radio selesai, Soldier bantuan keluar bertahap dari pintu gedung (Level Design Document) yang berada di
    ///   depan pemain, tidak pernah dari belakang pemain, paling banyak 3 di layar pada saat yang sama.
    /// - Saat Soldier pertama kali memakai radio di Ruined City, petunjuk muncul satu kali (GDD 6.5).
    /// Respawn pemain (GDD A.8): Soldier bantuan dihapus dan kelompok kembali seperti semula.
    /// </summary>
    public class SoldierSquad : MonoBehaviour, ICheckpointState
    {
        [SerializeField] SoldierData data;
        [Tooltip("Anggota kelompok. Soldier yang berjaga sendiri tidak memakai SoldierSquad (tidak memanggil bantuan)")]
        [SerializeField] Soldier[] members;
        [Tooltip("Titik masuk Soldier bantuan: pintu gedung (Level Design Document 1.2a). Kosong = masuk dari luar tepi kanan layar")]
        [SerializeField] ReinforcementDoor[] doors;
        [SerializeField] Soldier reinforcementPrefab;
        [Tooltip("Lapisan pijakan untuk Soldier bantuan yang masuk dari tepi layar (kosong = layer Ground)")]
        [SerializeField] LayerMask groundMask;

        [Header("Petunjuk sekali tampil (GDD 6.5). Revisi 29 Nov 2026: dimatikan, tanpa tulisan penjelas di dalam gim")]
        [SerializeField] bool showRadioHint;
        [SerializeField] string radioHint = "Kalahkan Soldier sebelum bantuan datang!";

        static bool hintShown;

        // Nilai statis dikosongkan setiap game dimulai (Editor bisa tanpa domain reload saat masuk Play mode).
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            hintShown = false;
            RadioStarted = null;
        }

        readonly List<Soldier> spawned = new List<Soldier>();
        Transform player;
        Soldier caller;
        float lastStandingSince = -1f;
        float nextSpawnTime;
        int spawnIndex;

        /// <summary>Radio Soldier terakhir sudah selesai: bantuan sedang/sudah datang.</summary>
        public bool HasCalled { get; private set; }
        public bool IsCalling => caller != null;
        public int PendingReinforcements { get; private set; }
        public int SpawnedCount => spawnIndex;
        public IReadOnlyList<Soldier> Reinforcements => spawned;
        public IReadOnlyList<Soldier> Members => members;

        /// <summary>(kelompok) Soldier terakhir mulai memakai radio.</summary>
        public static event Action<SoldierSquad> RadioStarted;

        void Start()
        {
            player = FindAnyObjectByType<PlayerHealth>().transform;
            foreach (var m in members)
            {
                m.Died += OnMemberDied;
                m.RadioFinished += OnRadioFinished;
            }
        }

        void OnDestroy()
        {
            foreach (var m in members)
                if (m != null) { m.Died -= OnMemberDied; m.RadioFinished -= OnRadioFinished; }
        }

        int AliveReinforcements()
        {
            int n = 0;
            foreach (var r in spawned) if (r != null && !r.IsDead) n++;
            return n;
        }

        void Update()
        {
            if (members.Length >= 2 && !HasCalled && caller == null) WatchLastStanding();
            if (PendingReinforcements > 0 && Time.time >= nextSpawnTime) TrySpawn();
        }

        void WatchLastStanding()
        {
            int alive = 0; Soldier last = null;
            foreach (var m in members) if (!m.IsDead) { alive++; last = m; }
            if (alive != 1) { lastStandingSince = -1f; return; }
            if (lastStandingSince < 0f) { lastStandingSince = Time.time; return; }
            if (Time.time - lastStandingSince < data.callDelay) return;
            if (!last.StartRadio(data.radioTime)) return;
            caller = last;
            RadioStarted?.Invoke(this);
            if (showRadioHint && !hintShown && !string.IsNullOrEmpty(radioHint))
            {
                hintShown = true;
                HintBanner.Show(radioHint);
            }
        }

        void OnMemberDied(Soldier s)
        {
            if (s == caller) caller = null; // dikalahkan sebelum radio selesai → bantuan batal (GDD 5.1)
        }

        void OnRadioFinished(Soldier s)
        {
            if (s != caller) return;
            caller = null;
            HasCalled = true;
            PendingReinforcements = data.reinforcementCount;
            nextSpawnTime = Time.time + data.reinforcementInterval * 0.5f;
        }

        // Pintu di depan pemain (arah level ke kanan) dan masih dekat layar; yang terdekat dipakai.
        ReinforcementDoor PickDoor()
        {
            ReinforcementDoor best = null;
            float bestDist = float.MaxValue;
            foreach (var d in doors)
            {
                if (d == null) continue;
                float ahead = d.SpawnPoint.x - player.position.x;
                if (ahead < data.doorMinAhead || ahead > data.doorMaxDistance) continue;
                if (ahead < bestDist) { bestDist = ahead; best = d; }
            }
            return best;
        }

        bool HasDoors()
        {
            if (doors != null) foreach (var d in doors) if (d != null) return true;
            return false;
        }

        // Revisi 14 Desember 2026 (usulan): pintu bantuan map lama dihapus dari Level 1–3. Tanpa pintu, Soldier bantuan berjalan
        // masuk dari luar tepi kanan layar (arah level, jadi tetap di depan pemain), di pijakan terdekat dengan tinggi pemain.
        bool EdgeSpawnPoint(out Vector2 point)
        {
            point = default;
            var cam = Camera.main;
            if (cam == null || !cam.orthographic) return false;
            int mask = groundMask.value != 0 ? groundMask.value : LayerMask.GetMask("Ground");
            float edge = cam.transform.position.x + cam.orthographicSize * cam.aspect + data.edgeSpawnOutside;
            for (float x = edge; x <= edge + 3f; x += 0.5f)
            {
                if (x - player.position.x > data.doorMaxDistance) break;
                var hit = Physics2D.Raycast(new Vector2(x, player.position.y + 3f), Vector2.down, 8f, mask);
                if (hit.collider == null || hit.normal.y < 0.7f || hit.distance <= 0f) continue;
                // Badan Soldier (±0,8 × 1,8 tile) harus muat di atas pijakan.
                if (Physics2D.OverlapBox(hit.point + new Vector2(0f, 1.1f), new Vector2(0.8f, 1.6f), 0f, mask) != null) continue;
                point = hit.point;
                return true;
            }
            return false;
        }

        void TrySpawn()
        {
            int alive = AliveReinforcements();
            if (alive >= data.maxReinforcementsOnScreen) return;
            Vector2 at;
            float extraWalk = 0f;
            if (HasDoors())
            {
                var door = PickDoor();
                if (door == null) return;             // tidak ada pintu di depan pemain: bantuan menunggu
                door.Open();
                if (!door.IsOpen) return;             // tunggu pintu terbuka dulu, baru Soldier melangkah keluar
                at = door.SpawnPoint;
            }
            else
            {
                if (!EdgeSpawnPoint(out at)) return;  // belum ada pijakan di luar tepi layar: bantuan menunggu
                extraWalk = data.edgeSpawnOutside;
            }

            var s = Instantiate(reinforcementPrefab, at, Quaternion.identity, transform);
            s.name = $"SoldierBantuan_{spawnIndex + 1}";
            int facing = player.position.x < at.x ? -1 : 1;
            // Melangkah keluar makin jauh untuk setiap Soldier yang masih berdiri agar tidak bertumpuk di ambang pintu.
            float walkOut = 1.4f + 1.2f * alive + extraWalk;
            s.BeginEmerge(facing, walkOut);
            spawned.Add(s);
            spawnIndex++;
            PendingReinforcements--;
            nextSpawnTime = Time.time + data.reinforcementInterval;
        }

        public void SaveState() { }

        public void RestoreState()
        {
            foreach (var r in spawned) if (r != null) Destroy(r.gameObject);
            spawned.Clear();
            spawnIndex = 0;
            caller = null;
            HasCalled = false;
            PendingReinforcements = 0;
            lastStandingSince = -1f;
            foreach (var d in doors) if (d != null) d.CloseNow();
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.5f, 0.1f);
            if (members != null) foreach (var m in members) if (m != null) Gizmos.DrawLine(transform.position, m.transform.position + Vector3.up);
            if (doors != null) foreach (var d in doors) if (d != null) Gizmos.DrawLine(transform.position, d.transform.position + Vector3.up);
        }
    }
}
