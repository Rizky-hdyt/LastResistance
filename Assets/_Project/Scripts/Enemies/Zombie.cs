using LastResistance.Combat;
using LastResistance.Core;
using LastResistance.Health;
using LastResistance.Level;
using LastResistance.Lives;
using UnityEngine;

namespace LastResistance.Enemies
{
    /// <summary>
    /// Zombie (GDD 5.1, Tabel Data 6, revisi 9 Desember 2026: menggantikan Mutant). Satu perilaku untuk Zombie Man, Zombie
    /// Woman, dan Wild Zombie; bedanya di <see cref="ZombieData"/>. Diam sampai pemain terlihat, mendekat, memberi tanda,
    /// menerjang dan mencakar, lalu jeda. Hanya jenis dengan <c>canRage</c> (Wild Zombie) yang mengamuk saat HP ≤ 20%:
    /// lebih cepat, tanda dan jeda lebih singkat, tubuh menyala dan bergetar.
    /// Menyentuh tubuhnya memberi damage sentuhan area. Jatuh ke lubang langsung kalah. Tidak menjatuhkan item.
    /// Muncul kembali di posisi awal saat pemain respawn (GDD A.8).
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class Zombie : MonoBehaviour, IDamageable, IKnockback, ICheckpointState
    {
        public enum State { Idle, Chase, Telegraph, Lunge, Recover, Dead }

        [SerializeField] ZombieData data;
        [SerializeField] Collider2D bodyCollider;
        [SerializeField] Collider2D contactTrigger;
        [SerializeField] Transform visual;
        [SerializeField] SpriteRenderer sprite;
        [SerializeField] Animator animator;
        [Tooltip("Kecepatan jalan yang pas dengan klip Walk, tile/detik. Zombie yang lebih cepat melangkah lebih cepat, jadi kakinya " +
                 "tidak meluncur di lantai (25 Desember 2026, usulan tampilan)")]
        [Min(0.1f)] [SerializeField] float walkClipSpeed = 2.2f;
        [Tooltip("Layer yang menghalangi pandangan (tanah, puing)")]
        [SerializeField] LayerMask sightBlockers;

        static readonly int AnimIdle = Animator.StringToHash("Idle");
        static readonly int AnimWalk = Animator.StringToHash("Walk");
        static readonly int AnimTelegraph = Animator.StringToHash("Telegraph");
        static readonly int AnimLunge = Animator.StringToHash("Lunge");
        static readonly int AnimDeath = Animator.StringToHash("Death");

        Rigidbody2D body;
        PlayerHealth player;
        Collider2D playerCollider;
        Vector3 spawnPosition;
        float stateUntil;
        bool hitThisLunge;
        float flashUntil;
        float deadAt;
        int currentAnim;
        float knockUntil, knockVelocity, stunUntil;
        NpcSurvivor npcTarget;  // zombie penjaga NPC (GDD 5.4): ikut mengincar NPC selama pertarungan
        bool attackingNpc;      // sasaran terjangan yang sedang berjalan

        public State CurrentState { get; private set; } = State.Idle;
        public int MaxHP { get; private set; }
        public int HP { get; private set; }
        public bool IsRaging { get; private set; }
        public bool IsDead => CurrentState == State.Dead;
        public int Facing { get; private set; } = -1;

        float Speed => IsRaging ? data.rageMoveSpeed : data.moveSpeed;
        float TelegraphTime => IsRaging ? data.rageTelegraphTime : data.telegraphTime;
        float Cooldown => IsRaging ? data.rageAttackCooldown : data.attackCooldown;
        int TouchDamage => AreaContext.Current != null ? AreaContext.Current.Data.touchDamage : 0;

        void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            spawnPosition = transform.position;
        }

        void Start()
        {
            player = FindAnyObjectByType<PlayerHealth>();
            playerCollider = player.GetComponent<Collider2D>();
            Physics2D.IgnoreCollision(bodyCollider, playerCollider); // pemain tidak mendorong/berdiri di atas zombie
            MaxHP = GameRound.ToInt(AreaContext.Current.Data.enemyBaseHP * data.hpMultiplier);
            HP = MaxHP;
        }

        void FixedUpdate()
        {
            if (IsDead || player == null) return;
            float now = Time.time;
            if (now < knockUntil) { body.linearVelocity = new Vector2(knockVelocity, body.linearVelocity.y); return; } // Amunisi Kejut
            Vector2 pos = transform.position;
            Vector2 target = player.transform.position;
            float dx = target.x - pos.x;
            float vx = 0f;

            switch (CurrentState)
            {
                case State.Idle:
                    if (CanSeePlayer()) StartChase();
                    break;

                case State.Chase:
                    // Penjaga NPC mengincar sasaran terdekat: NPC (selama pertarungan) atau pemain.
                    bool toNpc = npcTarget != null && npcTarget.IsTargetable
                        && Mathf.Abs(npcTarget.Center.x - pos.x) < Mathf.Abs(dx);
                    float reachY = 1.5f;
                    if (toNpc) { target = npcTarget.Center; dx = target.x - pos.x; reachY = 2.1f; } // NPC di atas mobil/blok: dicakar dari bawah
                    Facing = dx >= 0f ? 1 : -1;
                    if (Mathf.Abs(dx) <= data.lungeDistance && Mathf.Abs(target.y - (pos.y + 1f)) < reachY)
                    {
                        attackingNpc = toNpc;
                        Enter(State.Telegraph, TelegraphTime);
                        GameAudio.Play(SfxId.MutantAttack); // tanda suara sebelum menyerang (GDD 5.1)
                    }
                    else
                    {
                        vx = Facing * Speed;
                        TryClimb();
                    }
                    break;

                case State.Telegraph:
                    if (now >= stateUntil) { hitThisLunge = false; Enter(State.Lunge, data.lungeDuration); }
                    break;

                case State.Lunge:
                    vx = Facing * data.lungeDistance / data.lungeDuration;
                    TryClaw();
                    if (now >= stateUntil) Enter(State.Recover, Cooldown);
                    break;

                case State.Recover:
                    if (now >= stateUntil) CurrentState = State.Chase;
                    break;
            }
            body.linearVelocity = new Vector2(vx, body.linearVelocity.y);
        }

        void StartChase()
        {
            CurrentState = State.Chase;
            GameAudio.Play(SfxId.MutantAlert);
        }

        void Enter(State s, float duration)
        {
            CurrentState = s;
            stateUntil = Time.time + duration;
        }

        bool CanSeePlayer()
        {
            Vector2 eye = (Vector2)transform.position + Vector2.up * 1.5f;
            Vector2 target = player.transform.position;
            if (Vector2.Distance(eye, target) > data.sightRange) return false;
            return Physics2D.Linecast(eye, target, sightBlockers).collider == null;
        }

        bool IsGrounded()
        {
            var filter = new ContactFilter2D { useLayerMask = true, layerMask = sightBlockers, useNormalAngle = true, minNormalAngle = 45f, maxNormalAngle = 135f };
            return bodyCollider.IsTouching(filter);
        }

        /// <summary>
        /// Jika kaki terhalang rintangan rendah (≤ maxClimbHeight), lompat setinggi rintangan + ruang tambahan.
        /// Gravitasi zombie sama dengan pemain; kecepatan lompat dikoreksi untuk langkah fisika (seperti PlayerData).
        /// </summary>
        void TryClimb()
        {
            if (!IsGrounded() || body.linearVelocity.y > 0.1f) return;
            Vector2 feet = transform.position;
            float halfWidth = bodyCollider.bounds.extents.x;
            const float probe = 0.15f;
            var wall = Physics2D.Raycast(feet + new Vector2(0f, 0.1f), new Vector2(Facing, 0f), halfWidth + probe, sightBlockers);
            if (wall.collider == null) return;

            // Ukur tinggi rintangan dari atas: sinar ke bawah tepat di depan badan, mulai dari batas tinggi panjat.
            Vector2 top = new Vector2(wall.point.x + Facing * 0.05f, feet.y + data.maxClimbHeight + 0.15f);
            var down = Physics2D.Raycast(top, Vector2.down, data.maxClimbHeight + 0.2f, sightBlockers);
            if (down.collider == null || down.distance <= 0f) return; // mulai di dalam rintangan → terlalu tinggi (dinding)
            float height = down.point.y - feet.y;
            // Toleransi 0,1: kaki sedikit tenggelam (contact offset fisika), jadi rintangan tepat setinggi batas terukur ±2,01.
            if (height <= 0.05f || height > data.maxClimbHeight + 0.1f) return;

            float g = body.gravityScale * Mathf.Abs(Physics2D.gravity.y);
            float a = g * Time.fixedDeltaTime * 0.5f;
            float h = height + data.climbClearance;
            float vy = a + Mathf.Sqrt(a * a + 2f * g * h);
            body.linearVelocity = new Vector2(body.linearVelocity.x, vy);
        }

        void TryClaw()
        {
            if (hitThisLunge) return;
            float halfWidth = bodyCollider.bounds.extents.x;
            Vector2 center = (Vector2)transform.position + new Vector2(Facing * (halfWidth + data.clawRange * 0.5f), 1f);
            var hit = Physics2D.OverlapBox(center, new Vector2(data.clawRange, 2f), 0f, 1 << playerCollider.gameObject.layer);
            if (hit != null)
            {
                hitThisLunge = true;
                player.TakeDamage(TouchDamage, transform.position);
                return;
            }
            // Cakaran ke NPC penyintas (GDD 5.4): kaki NPC paling tinggi ±2 tile di atas kaki zombie.
            if (attackingNpc && npcTarget != null && npcTarget.IsTargetable)
            {
                Vector2 n = npcTarget.transform.position;
                float dy = n.y - transform.position.y;
                if (Mathf.Abs(n.x - center.x) <= data.clawRange * 0.5f + 0.5f && dy > -0.5f && dy < 2.2f)
                {
                    hitThisLunge = true;
                    npcTarget.TakeZombieHit(TouchDamage);
                }
            }
        }

        /// <summary>Penjaga NPC mulai (atau berhenti, null) mengincar NPC penyintas (GDD 5.4).</summary>
        public void EngageNpc(NpcSurvivor npc)
        {
            npcTarget = npc;
            attackingNpc = false;
            if (npc != null && CurrentState == State.Idle) StartChase();
        }

        void OnTriggerStay2D(Collider2D other)
        {
            if (IsDead) return;
            var h = other.GetComponentInParent<PlayerHealth>();
            if (h != null) h.TakeDamage(TouchDamage, transform.position); // menyentuh tubuh musuh (GDD C.4, 5.1)
        }

        public bool TakeHit(int damage, Vector2 sourcePosition, HitKind kind)
        {
            if (IsDead) return false;
            HP = Mathf.Max(0, HP - damage);
            flashUntil = Time.time + data.hitFlashTime;
            GameAudio.Play(SfxId.MutantHit); // bunyi benturan di setiap serangan, juga yang mematikan
            if (HP == 0) { Die(true); return true; }
            GameAudio.Play(SfxId.MutantPain); // erangan, dibatasi minInterval di SoundLibrary
            if (CurrentState == State.Idle) StartChase(); // diserang dari jauh → bereaksi
            if (data.canRage && !IsRaging && HP <= MaxHP * data.rageHpFraction)
            {
                IsRaging = true;
                GameAudio.Play(SfxId.MutantRage); // tanda suara mengamuk (GDD 5.1)
            }
            return true;
        }

        /// <summary>Amunisi Kejut (GDD 4.1): terdorong lalu berhenti menyerang sesaat (state Recover). Diabaikan selama masih
        /// berhenti dari dorongan sebelumnya, jadi semua butir satu tembakan shotgun hanya mendorong sekali.</summary>
        public void Knockback(float directionX, float distance, float stunTime, float pushDuration)
        {
            if (IsDead || Time.time < stunUntil) return;
            knockVelocity = directionX * distance / pushDuration;
            knockUntil = Time.time + pushDuration;
            stunUntil = Time.time + Mathf.Max(stunTime, pushDuration);
            hitThisLunge = true; // cakaran yang sedang berjalan batal
            Enter(State.Recover, stunUntil - Time.time);
        }

        /// <summary>Jatuh ke lubang: langsung kalah (GDD 5.1).</summary>
        public void FallIntoPit() => Die(false);

        void Die(bool playAnimation)
        {
            CurrentState = State.Dead;
            deadAt = Time.time;
            body.linearVelocity = Vector2.zero;
            body.simulated = false;
            bodyCollider.enabled = false;
            contactTrigger.enabled = false;
            GameAudio.Play(SfxId.MutantDeath);
            if (playAnimation) Play(AnimDeath);
            else sprite.enabled = false;
        }

        void Update()
        {
            // Hadap
            Vector3 s = visual.localScale;
            s.x = Mathf.Abs(s.x) * Facing;
            visual.localScale = s;

            // Animasi
            int anim = CurrentState switch
            {
                State.Chase => AnimWalk,
                State.Telegraph => AnimTelegraph,
                State.Lunge => AnimLunge,
                State.Dead => AnimDeath,
                _ => AnimIdle,
            };
            if (anim != currentAnim) Play(anim);
            animator.speed = anim == AnimWalk ? Mathf.Clamp(Mathf.Abs(body.linearVelocity.x) / walkClipSpeed, 0.5f, 2f) : 1f;

            // Warna: kilasan saat terkena; menyala dan bergetar saat mengamuk (USULAN tampilan, GDD 5.1 tanda mengamuk).
            if (IsDead)
            {
                // Mayat memudar lalu hilang dari map setelah corpseTime; kembali saat respawn (RestoreState).
                float since = Time.time - deadAt;
                sprite.color = new Color(1f, 1f, 1f, 1f - Mathf.Clamp01((since - (data.corpseTime - data.corpseFadeTime)) / data.corpseFadeTime));
                if (since >= data.corpseTime) sprite.enabled = false;
                visual.localPosition = Vector3.zero;
                return;
            }
            Color c = Color.white;
            if (IsRaging)
            {
                float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 20f);
                c = Color.Lerp(new Color(1f, 0.55f, 0.35f), new Color(1f, 0.25f, 0.15f), pulse);
                visual.localPosition = new Vector3((Mathf.PingPong(Time.time * 40f, 2f) - 1f) / 32f, 0f, 0f); // getar ±1 piksel
            }
            else visual.localPosition = Vector3.zero;
            if (Time.time < flashUntil) c = new Color(1f, 0.4f, 0.4f);
            sprite.color = c;
        }

        void Play(int anim)
        {
            animator.Play(anim, 0, 0f);
            currentAnim = anim;
        }

        public void SaveState() { }

        public void RestoreState()
        {
            knockUntil = stunUntil = 0f;
            transform.position = spawnPosition;
            body.position = spawnPosition;
            body.simulated = true;
            body.linearVelocity = Vector2.zero;
            bodyCollider.enabled = true;
            contactTrigger.enabled = true;
            sprite.enabled = true;
            HP = MaxHP;
            IsRaging = false;
            Facing = -1;
            CurrentState = State.Idle;
            currentAnim = 0;
            npcTarget = null;
            attackingNpc = false;
        }

        void OnDrawGizmosSelected()
        {
            if (data == null) return;
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position + Vector3.up * 1.5f, data.sightRange);
        }
    }
}
