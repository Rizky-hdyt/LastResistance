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
    /// NPC penyintas (GDD 5.4, revisi 9 Desember 2026). Terjebak dan dikepung zombie penjaga. Saat pemain mendekat
    /// (activationRange), zombie penjaga menyerang NPC dan NPC membalas dengan bat. Sejak 13 Desember 2026 (malam) NPC dihapus dari
    /// Level 1–3 dan sprite craftpix Raider_3 dihapus; script ini disimpan untuk sprite NPC baru dari tim.
    /// - NPC selamat (semua penjaga kalah selagi NPC hidup): bicara dengannya (E) untuk menerima key item.
    /// - NPC gugur: key item jatuh di tempatnya (ikon di atas jasad) dan bisa diambil (E), jadi pemain tidak pernah buntu.
    /// Hanya cakaran zombie yang melukai NPC; serangan pemain dan Soldier tidak. Jika pemain mati sebelum key item
    /// diambil, NPC kembali hidup dengan HP penuh dan zombie penjaga muncul kembali (GDD A.8).
    /// </summary>
    public class NpcSurvivor : Interactable, ICheckpointState
    {
        enum Phase { Waiting, Fighting, Dead }

        [SerializeField] NpcSurvivorData data;
        [Tooltip("Zombie yang mengepung NPC")]
        [SerializeField] Zombie[] guards;
        [Tooltip("Key item hadiah penyelamatan, atau barang yang jatuh jika NPC gugur")]
        [SerializeField] ItemData reward;
        [SerializeField] Transform visual;
        [SerializeField] Animator animator;
        [Tooltip("Ikon key item yang jatuh saat NPC gugur")]
        [SerializeField] SpriteRenderer dropIcon;
        [SerializeField] string thanksText = "Terima kasih! Ini kunci gerbang kota";
        [SerializeField] string freedText = "Penyintas aman. Bicara dengannya (E)";
        [SerializeField] string attackedText = "Penyintas diserang! Bantu dia";
        [SerializeField] string fallenText = "Penyintas gugur. Ambil barangnya (E)";

        static readonly int AnimIdle = Animator.StringToHash("Idle");
        static readonly int AnimAlert = Animator.StringToHash("Alert");
        static readonly int AnimDefend = Animator.StringToHash("Defend");
        static readonly int AnimHurt = Animator.StringToHash("Hurt");
        static readonly int AnimDead = Animator.StringToHash("Dead");

        Phase phase, savedPhase;
        bool rewardTaken, savedRewardTaken, announcedFree;
        int bonusLeft, savedBonusLeft;   // bonus NPC selamat yang belum muat di storage
        string bonusMessage; float bonusMessageAt;
        float nextSwing, hurtUntil, swingUntil;
        int currentAnim, faceDir = 1;
        Transform player;
        SpriteRenderer body;

        public int HP { get; private set; }
        public int MaxHP => data.maxHP;
        public bool IsDead => phase == Phase.Dead;
        /// <summary>Zombie penjaga boleh mengincar NPC: pertarungan berjalan dan NPC masih hidup.</summary>
        public bool IsTargetable => phase == Phase.Fighting && !rewardTaken;
        public Vector2 Center => (Vector2)transform.position + Vector2.up;
        public bool GuardsDown
        {
            get
            {
                foreach (var z in guards) if (z != null && !z.IsDead) return false;
                return true;
            }
        }
        public override bool CanInteract => !rewardTaken ? (phase == Phase.Dead || GuardsDown) : (phase != Phase.Dead && bonusLeft > 0);

        void Start()
        {
            var p = FindAnyObjectByType<LastResistance.Player.PlayerMovement>();
            if (p != null) player = p.transform;
            body = visual != null ? visual.GetComponent<SpriteRenderer>() : null;
            HP = data.maxHP;
            if (dropIcon != null) { dropIcon.sprite = reward != null ? (reward.worldSprite != null ? reward.worldSprite : reward.icon) : null; dropIcon.enabled = false; }
        }

        void Update()
        {
            if (player == null) return;
            if (bonusMessage != null && Time.time >= bonusMessageAt) { HintBanner.Show(bonusMessage); bonusMessage = null; }
            if (phase == Phase.Waiting && !rewardTaken && Mathf.Abs(player.position.x - transform.position.x) <= data.activationRange
                && Mathf.Abs(player.position.y - transform.position.y) < 6f)
                StartFight();

            if (phase == Phase.Dead) { if (dropIcon != null) dropIcon.enabled = !rewardTaken; return; }

            bool down = GuardsDown;
            if (phase == Phase.Fighting && down && !rewardTaken && !announcedFree)
            {
                announcedFree = true;
                HintBanner.Show(freedText);
            }

            Zombie target = phase == Phase.Fighting && !down ? NearestGuard() : null;
            if (target != null) faceDir = target.transform.position.x >= transform.position.x ? 1 : -1;
            else faceDir = player.position.x >= transform.position.x ? 1 : -1;
            if (visual != null) { var s = visual.localScale; s.x = Mathf.Abs(s.x) * faceDir; visual.localScale = s; }

            if (target != null && Time.time >= nextSwing && InReach(target))
            {
                nextSwing = Time.time + data.batInterval;
                swingUntil = Time.time + 0.4f;
                Play(AnimDefend);
                target.TakeHit(data.batDamage, transform.position, LastResistance.Combat.HitKind.Melee);
            }

            if (Time.time < hurtUntil || Time.time < swingUntil) return;
            int anim = phase == Phase.Fighting && !down ? AnimAlert : phase == Phase.Waiting ? AnimAlert : AnimIdle;
            if (anim != currentAnim) Play(anim);
        }

        void StartFight()
        {
            phase = Phase.Fighting;
            HP = data.maxHP;
            nextSwing = Time.time + data.batInterval * 0.5f;
            foreach (var z in guards) if (z != null && !z.IsDead) z.EngageNpc(this);
            if (!GuardsDown) HintBanner.Show(attackedText);
        }

        Zombie NearestGuard()
        {
            Zombie best = null; float bd = float.MaxValue;
            foreach (var z in guards)
            {
                if (z == null || z.IsDead) continue;
                float d = Mathf.Abs(z.transform.position.x - transform.position.x);
                if (d < bd) { bd = d; best = z; }
            }
            return best;
        }

        bool InReach(Zombie z)
        {
            float dx = Mathf.Abs(z.transform.position.x - transform.position.x);
            float dy = z.transform.position.y - transform.position.y;
            return dx <= 0.5f + data.batReach && dy > -2.5f && dy < 1.5f;
        }

        /// <summary>Cakaran zombie penjaga. Hanya zombie yang bisa melukai NPC.</summary>
        public void TakeZombieHit(int damage)
        {
            if (!IsTargetable) return;
            HP = Mathf.Max(0, HP - damage);
            GameAudio.Play(SfxId.PlayerHit);
            if (HP == 0) { Die(); return; }
            hurtUntil = Time.time + data.hurtTime;
            Play(AnimHurt);
        }

        void Die()
        {
            phase = Phase.Dead;
            Play(AnimDead);
            if (dropIcon != null) dropIcon.enabled = true;
            HintBanner.Show(fallenText);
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
            GameAudio.Play(SfxId.WeaponPickup);
            if (!rewardTaken)
            {
                storage.TryAdd(reward, 1, out _);
                rewardTaken = true;
                if (dropIcon != null) dropIcon.enabled = false;
                if (phase == Phase.Dead) { HintBanner.Show(reward.itemName + " diambil"); SetPromptVisible(false); return; }
                HintBanner.Show(thanksText); // banner muat ±40 huruf
                bonusLeft = data.rescueBonusItem != null ? data.rescueBonusAmount : 0;
                if (bonusLeft > 0) GiveBonus(storage, 2f);
            }
            else GiveBonus(storage, 0f); // bonus yang tadi tidak muat
            SetPromptVisible(false);
        }

        // Bonus NPC selamat (GDD 5.4): seperti peti, sisa yang tidak muat tetap dipegang NPC dan bisa diambil lagi (E).
        void GiveBonus(PlayerStorage storage, float delay)
        {
            var r = storage.TryAdd(data.rescueBonusItem, bonusLeft, out int added);
            bonusLeft -= added;
            string msg = added > 0 ? $"+{added} {data.rescueBonusItem.itemName} dari penyintas" : "";
            if (bonusLeft > 0)
            {
                string problem = r == PlayerStorage.AddResult.StackFull ? $"{data.rescueBonusItem.itemName} penuh" : "Storage penuh";
                msg = (msg.Length > 0 ? msg + ". " : "") + problem + ", ambil lagi nanti (E)";
            }
            if (delay <= 0f) HintBanner.Show(msg);
            else { bonusMessage = msg; bonusMessageAt = Time.time + delay; }
        }

        public void SaveState()
        {
            savedPhase = phase == Phase.Fighting ? Phase.Waiting : phase;
            savedRewardTaken = rewardTaken;
            savedBonusLeft = bonusLeft;
        }

        public void RestoreState()
        {
            rewardTaken = savedRewardTaken;
            bonusLeft = savedBonusLeft;
            bonusMessage = null;
            phase = rewardTaken ? savedPhase : Phase.Waiting;
            if (!rewardTaken) HP = data.maxHP;
            announcedFree = rewardTaken;
            hurtUntil = swingUntil = 0f;
            foreach (var z in guards) if (z != null) z.EngageNpc(null);
            if (dropIcon != null) dropIcon.enabled = false;
            currentAnim = 0;
            if (phase == Phase.Dead) Play(AnimDead);
        }
    }
}
