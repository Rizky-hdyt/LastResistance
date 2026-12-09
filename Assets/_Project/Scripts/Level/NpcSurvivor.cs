using LastResistance.Core;
using LastResistance.Enemies;
using LastResistance.Interaction;
using LastResistance.Inventory;
using LastResistance.Lives;
using LastResistance.UI;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// NPC penyintas (GDD 5.4, revisi 9 Desember 2026): terjebak di atas mobil atau di balik barikade dan dikepung zombie.
    /// NPC tidak bisa mati dan tidak bisa terkena serangan. Setelah semua zombie penjaga kalah, pemain berbicara dengannya
    /// (E) dan menerima key item untuk puzzle area. Jika pemain mati sebelum itu, zombie penjaga muncul kembali bersama
    /// musuh lain (GDD A.8), jadi penyelamatan diulang. Key item yang sudah diterima mengikuti checkpoint.
    /// Sprite craftpix Raider_3: diam gelisah saat terjebak, sesekali mengayunkan bat untuk membela diri (usulan).
    /// </summary>
    public class NpcSurvivor : Interactable, ICheckpointState
    {
        [Tooltip("Zombie yang mengepung NPC. Semua harus kalah sebelum NPC bisa diajak bicara")]
        [SerializeField] Zombie[] guards;
        [Tooltip("Key item hadiah penyelamatan")]
        [SerializeField] ItemData reward;
        [SerializeField] Transform visual;
        [SerializeField] Animator animator;
        [Tooltip("Ucapan saat diselamatkan (GDD 8.3 NPC, usulan)")]
        [SerializeField] string thanksText = "Terima kasih! Ini kunci gerbang kota";
        [Tooltip("Pesan sekali saat zombie penjaga terakhir kalah (usulan)")]
        [SerializeField] string freedText = "Penyintas aman. Bicara dengannya (E)";
        [Tooltip("Jeda rata-rata antar ayunan bat saat terjebak, detik (usulan tampilan)")]
        [SerializeField] float defendInterval = 2.5f;

        static readonly int AnimIdle = Animator.StringToHash("Idle");
        static readonly int AnimAlert = Animator.StringToHash("Alert");
        static readonly int AnimDefend = Animator.StringToHash("Defend");

        bool rescued, savedRescued, announcedFree;
        float nextDefend;
        int currentAnim;
        Transform player;

        public bool IsRescued => rescued;
        public bool GuardsDown
        {
            get
            {
                foreach (var z in guards) if (z != null && !z.IsDead) return false;
                return true;
            }
        }
        public override bool CanInteract => !rescued && GuardsDown;

        void Start()
        {
            var p = FindAnyObjectByType<LastResistance.Player.PlayerMovement>();
            if (p != null) player = p.transform;
            nextDefend = Time.time + defendInterval;
        }

        void Update()
        {
            bool down = GuardsDown;
            if (!rescued && down && !announcedFree)
            {
                announcedFree = true;
                HintBanner.Show(freedText);
            }

            // Menghadap pemain (sprite menghadap kanan).
            if (player != null && visual != null)
            {
                var s = visual.localScale;
                s.x = Mathf.Abs(s.x) * (player.position.x >= transform.position.x ? 1f : -1f);
                visual.localScale = s;
            }

            int anim = AnimIdle;
            if (!rescued && !down)
            {
                anim = AnimAlert;
                if (Time.time >= nextDefend)
                {
                    nextDefend = Time.time + defendInterval * Random.Range(0.7f, 1.3f);
                    Play(AnimDefend);
                    return;
                }
                var st = animator.GetCurrentAnimatorStateInfo(0);
                if (currentAnim == AnimDefend && st.normalizedTime < 1f) return; // selesaikan ayunan dulu
            }
            if (anim != currentAnim) Play(anim);
        }

        void Play(int anim)
        {
            animator.Play(anim, 0, 0f);
            currentAnim = anim;
        }

        public override void Interact(GameObject who)
        {
            if (!CanInteract) return;
            var storage = who.GetComponent<PlayerStorage>();
            if (storage == null) return;
            storage.TryAdd(reward, 1, out _);
            rescued = true;
            GameAudio.Play(SfxId.WeaponPickup);
            HintBanner.Show(thanksText); // bingkai banner muat ±40 huruf
            SetPromptVisible(false);
        }

        public void SaveState() => savedRescued = rescued;

        public void RestoreState()
        {
            rescued = savedRescued;
            announcedFree = rescued;
            currentAnim = 0;
        }
    }
}
