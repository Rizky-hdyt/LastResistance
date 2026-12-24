using System;
using LastResistance.Combat;
using LastResistance.Core;
using LastResistance.Health;
using LastResistance.Level;
using LastResistance.Lives;
using UnityEngine;

namespace LastResistance.Enemies
{
    /// <summary>
    /// Dominion Soldier (GDD 5.1, Tabel Data 6). Berpatroli di platformnya sendiri: berbalik di tepi platform dan dinding,
    /// tidak pernah turun atau mengejar ke platform lain. Saat pemain terlihat: berhenti, menghadap pemain, membidik
    /// (tanda 0,4 detik: senapan terangkat dan kilau merah di laras), lalu menembakkan peluru lurus ke arah pemain.
    /// Soldier terakhir di kelompoknya bisa memakai radio untuk memanggil bantuan (SoldierSquad). Soldier bantuan
    /// keluar dari pintu gedung (ReinforcementDoor), tidak bisa memanggil bantuan, dan mayatnya memudar.
    /// Menyentuh tubuhnya memberi damage sentuhan area. Jatuh ke lubang langsung kalah. Muncul kembali di posisi awal saat
    /// pemain respawn (GDD A.8); Soldier bantuan dihapus.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class Soldier : MonoBehaviour, IDamageable, IKnockback, ICheckpointState
    {
        public enum State { Patrol, Engage, Radio, Emerge, Dead }

        [SerializeField] SoldierData data;
        [SerializeField] Collider2D bodyCollider;
        [SerializeField] Collider2D contactTrigger;
        [SerializeField] Transform visual;
        [SerializeField] SpriteRenderer sprite;
        [SerializeField] Animator animator;
        [Tooltip("Ujung laras saat membidik (anak Visual, ikut terbalik saat menghadap kiri)")]
        [SerializeField] Transform muzzle;
        [SerializeField] SpriteRenderer muzzleFlash;
        [Tooltip("Kilau merah di laras selama tanda membidik (usulan tampilan)")]
        [SerializeField] SpriteRenderer aimGlint;
        [Tooltip("Warna tubuh (revisi 29 Nov 2026: jangan terlalu gelap agar detail armor terlihat; bagian merah menyala lewat SpriteGlow, usulan tampilan)")]
        [SerializeField] Color bodyTint = new Color(0.92f, 0.92f, 1f);
        [Tooltip("Cahaya kecil di badan agar detail armor terbaca di malam hari (boleh kosong). Ikut redup saat muncul dari kegelapan dan padam setelah kalah")]
        [SerializeField] UnityEngine.Rendering.Universal.Light2D bodyLight;
        [Tooltip("Lapisan menyala: visor, lampu armor, dan garis tepi merah (boleh kosong)")]
        [SerializeField] SpriteGlow glow;
        [SerializeField] EnemyBullet bulletPrefab;
        [Tooltip("Granat Soldier granat (data.throwsGrenades)")]
        [SerializeField] EnemyGrenade grenadePrefab;
        [Tooltip("Sumber suara panggilan radio: terputus saat Soldier kalah sebelum radio selesai")]
        [SerializeField] AudioSource radioVoice;
        [Tooltip("Layer yang menghalangi pandangan dan peluru (tanah, platform, puing)")]
        [SerializeField] LayerMask sightBlockers;
        [Tooltip("Arah hadap awal: -1 kiri, 1 kanan")]
        [SerializeField] int startFacing = -1;

        static readonly int AnimIdle = Animator.StringToHash("Idle");
        static readonly int AnimWalk = Animator.StringToHash("Walk");
        static readonly int AnimAlert = Animator.StringToHash("Alert");
        static readonly int AnimAim = Animator.StringToHash("Aim");
        static readonly int AnimShoot = Animator.StringToHash("Shoot");
        static readonly int AnimHurt = Animator.StringToHash("Hurt");
        static readonly int AnimRadio = Animator.StringToHash("Radio");
        static readonly int AnimDeath = Animator.StringToHash("Death");

        const float MuzzleFlashTime = 0.06f;
        static readonly Color EmergeDark = new Color(0.07f, 0.07f, 0.1f);
        float bodyLightBase = -1f;

        Rigidbody2D body;
        PlayerHealth player;
        Collider2D playerCollider;
        Vector3 spawnPosition;
        float patrolMin, patrolMax;
        float pauseUntil, lastSeen, aimUntil, nextShotTime, radioUntil, hurtUntil, shootPoseUntil, flashUntil, muzzleUntil;
        float knockUntil, knockVelocity, stunUntil;
        float emergeStart, emergeUntil, deadAt;
        bool aiming;
        int currentAnim;
        int burstLeft;          // sisa peluru rentetan (revisi 13 Desember 2026)
        float nextBurstTime;
        Vector2 burstDir;

        public State CurrentState { get; private set; } = State.Patrol;
        public int MaxHP { get; private set; }
        public int HP { get; private set; }
        public bool IsDead => CurrentState == State.Dead;
        public bool IsAiming => aiming;
        public int Facing { get; private set; } = -1;
        /// <summary>Soldier bantuan: tidak memanggil bantuan, tidak menjatuhkan item, tidak dihitung di C.4 (GDD 5.1).</summary>
        public bool IsReinforcement { get; private set; }
        public SoldierData Data => data;

        public event Action<Soldier> Died;
        public event Action<Soldier> RadioFinished;

        int TouchDamage => AreaContext.Current != null ? AreaContext.Current.Data.touchDamage : 0;

        void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            spawnPosition = transform.position;
            Facing = startFacing >= 0 ? 1 : -1;
            SetPatrolOrigin(spawnPosition.x);
        }

        void Start()
        {
            player = FindAnyObjectByType<PlayerHealth>();
            playerCollider = player.GetComponent<Collider2D>();
            Physics2D.IgnoreCollision(bodyCollider, playerCollider); // pemain tidak mendorong/berdiri di atas Soldier
            MaxHP = GameRound.ToInt(AreaContext.Current.Data.enemyBaseHP * data.hpMultiplier);
            HP = MaxHP;
            if (muzzleFlash != null) muzzleFlash.enabled = false;
            if (aimGlint != null) aimGlint.enabled = false;
        }

        void SetPatrolOrigin(float x)
        {
            patrolMin = x - data.patrolDistance;
            patrolMax = x + data.patrolDistance;
        }

        void FixedUpdate()
        {
            if (IsDead || player == null) { burstLeft = 0; return; }
            if (burstLeft > 0 && Time.time >= nextBurstTime && Time.time >= stunUntil) FireBullet(); // sisa rentetan
            float now = Time.time;
            // Amunisi Kejut (GDD 4.1): terdorong, lalu diam tanpa menyerang sampai stunUntil.
            if (now < knockUntil) { body.linearVelocity = new Vector2(knockVelocity, body.linearVelocity.y); return; }
            if (now < stunUntil) { body.linearVelocity = new Vector2(0f, body.linearVelocity.y); return; }
            float dx = player.transform.position.x - transform.position.x;
            float vx = 0f;

            switch (CurrentState)
            {
                case State.Patrol:
                    if (CanSeePlayer()) { StartEngage(); break; }
                    if (now < pauseUntil) break;
                    float x = body.position.x;
                    bool atEnd = (Facing > 0 && x >= patrolMax) || (Facing < 0 && x <= patrolMin) || BlockedAhead() || LedgeAhead();
                    if (atEnd) { Facing = -Facing; pauseUntil = now + data.patrolPause; break; }
                    vx = Facing * data.patrolSpeed;
                    break;

                case State.Engage:
                    if (!aiming) Facing = dx >= 0f ? 1 : -1; // bidikan terkunci ke satu sisi selama tanda
                    bool sees = CanSeePlayer();
                    if (sees) lastSeen = now;
                    if (aiming)
                    {
                        if (now >= aimUntil) Fire();
                    }
                    else if (!sees && now - lastSeen > data.loseSightDelay)
                    {
                        CurrentState = State.Patrol; // kembali berpatroli di platformnya
                        pauseUntil = now + data.patrolPause;
                    }
                    else if (sees && now >= nextShotTime) StartAim();
                    break;

                case State.Radio:
                    if (now >= radioUntil)
                    {
                        CurrentState = State.Engage;
                        lastSeen = now;
                        nextShotTime = now + data.telegraphTime;
                        RadioFinished?.Invoke(this);
                    }
                    break;

                case State.Emerge:
                    vx = Facing * data.patrolSpeed; // melangkah keluar dari pintu
                    if (now >= emergeUntil || BlockedAhead() || LedgeAhead())
                    {
                        SetPatrolOrigin(body.position.x);
                        StartEngage();
                    }
                    break;
            }
            body.linearVelocity = new Vector2(vx, body.linearVelocity.y);
        }

        void StartEngage()
        {
            CurrentState = State.Engage;
            lastSeen = Time.time;
            nextShotTime = Mathf.Max(nextShotTime, Time.time); // tanda membidik langsung dimulai
        }

        void StartAim()
        {
            aiming = true;
            aimUntil = Time.time + data.telegraphTime;
            GameAudio.Play(SfxId.SoldierAim); // tanda suara sebelum menembak (GDD 5.1, 8.3)
        }

        void Fire()
        {
            aiming = false;
            nextShotTime = Time.time + data.fireInterval;
            shootPoseUntil = Time.time + data.shootPoseTime;
            if (data.throwsGrenades) { ThrowGrenade(); return; }

            // Peluru lurus ke arah pemain saat menembak, dibatasi sudut bidik dari arah hadap (usulan). Revisi 13 Desember
            // 2026 (permintaan tim): satu tembakan = rentetan burstCount peluru berjarak burstSpacing detik, semua searah.
            Vector2 to = (Vector2)player.transform.position - (Vector2)muzzle.position;
            float angle = Mathf.Atan2(to.y, Mathf.Abs(to.x)) * Mathf.Rad2Deg;
            angle = Mathf.Clamp(angle, -data.maxAimAngle, data.maxAimAngle) * Mathf.Deg2Rad;
            burstDir = new Vector2(Facing * Mathf.Cos(angle), Mathf.Sin(angle));
            burstLeft = Mathf.Max(1, data.burstCount);
            FireBullet();
        }

        void FireBullet()
        {
            burstLeft--;
            nextBurstTime = Time.time + data.burstSpacing;
            muzzleUntil = Time.time + MuzzleFlashTime;
            shootPoseUntil = Time.time + data.shootPoseTime;
            int mask = sightBlockers | (1 << player.gameObject.layer);
            Instantiate(bulletPrefab, muzzle.position, Quaternion.identity).Launch(burstDir, data.bulletSpeed, data.bulletRange, TouchDamage, mask, transform.position);
            GameAudio.Play(SfxId.SoldierFire);
        }

        /// <summary>Soldier terakhir di kelompoknya memakai radio (SoldierSquad). False jika tidak bisa.</summary>
        public bool StartRadio(float duration)
        {
            if (IsDead || IsReinforcement || CurrentState == State.Emerge) return false;
            CurrentState = State.Radio;
            aiming = false;
            radioUntil = Time.time + duration;
            Facing = player.transform.position.x >= transform.position.x ? 1 : -1;
            // Tanda suara (GDD 5.1, 8.1): radio berderak dan panggilan bantuan.
            var clip = GameAudio.Pick(SfxId.SoldierRadio, out float volume);
            if (radioVoice != null && clip != null) { radioVoice.clip = clip; radioVoice.volume = volume; radioVoice.Play(); }
            else GameAudio.Play(SfxId.SoldierRadio);
            return true;
        }

        /// <summary>Soldier bantuan mulai keluar dari pintu gedung: siluet gelap yang melangkah ke arah <paramref name="facing"/>.</summary>
        public void BeginEmerge(int facing, float walkOutDistance)
        {
            IsReinforcement = true;
            Facing = facing >= 0 ? 1 : -1;
            CurrentState = State.Emerge;
            emergeStart = Time.time;
            emergeUntil = Time.time + Mathf.Max(walkOutDistance, 0.5f) / Mathf.Max(0.1f, data.patrolSpeed);
            nextShotTime = emergeUntil + data.telegraphTime; // belum menembak saat masih di ambang pintu
        }

        bool CanSeePlayer()
        {
            Vector2 eye = (Vector2)transform.position + Vector2.up * 1.6f;
            Vector2 target = player.transform.position;
            if (Vector2.Distance(eye, target) > data.sightRange) return false;
            if (player.IsDead) return false;
            return Physics2D.Linecast(eye, target, sightBlockers).collider == null;
        }

        bool BlockedAhead()
        {
            float half = bodyCollider.bounds.extents.x;
            return Physics2D.Raycast((Vector2)transform.position + new Vector2(0f, 0.6f), new Vector2(Facing, 0f), half + 0.15f, sightBlockers).collider != null;
        }

        // Tepi platform: tidak ada pijakan tepat di depan kaki → berbalik (tidak turun ke platform lain, GDD 5.1).
        bool LedgeAhead()
        {
            float half = bodyCollider.bounds.extents.x;
            Vector2 probe = (Vector2)transform.position + new Vector2(Facing * (half + 0.25f), 0.2f);
            return Physics2D.Raycast(probe, Vector2.down, 0.6f, sightBlockers).collider == null;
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
            GameAudio.Play(SfxId.SoldierHit); // bunyi benturan di setiap serangan, juga yang mematikan
            if (HP == 0) { Die(true); return true; }
            hurtUntil = Time.time + data.hurtTime;
            if (CurrentState == State.Patrol)
            {
                Facing = sourcePosition.x >= transform.position.x ? 1 : -1; // diserang dari jauh → menoleh dan bereaksi
                StartEngage();
            }
            return true;
        }

        // Soldier granat (GDD 5.1, Tabel Data 6): granat melengkung ke posisi pemain saat ini, paling jauh grenadeMaxRange.
        // Lama terbang dari 0,4 s (dekat) sampai 0,9 s (jarak terjauh). Titik jatuh = tanah di bawah posisi sasaran.
        void ThrowGrenade()
        {
            if (grenadePrefab == null || player == null) return;
            Vector2 from = muzzle.position;
            float dx = Mathf.Clamp(player.transform.position.x - from.x, -data.grenadeMaxRange, data.grenadeMaxRange);
            var down = Physics2D.Raycast(new Vector2(from.x + dx, player.transform.position.y + 0.5f), Vector2.down, 20f, sightBlockers);
            Vector2 target = down.collider != null ? down.point : new Vector2(from.x + dx, player.transform.position.y - 1f);
            float k = Mathf.Clamp01(Mathf.Abs(dx) / data.grenadeMaxRange);
            float flight = Mathf.Lerp(data.grenadeFlightTime.x, data.grenadeFlightTime.y, k);
            int dmg = GameRound.ToInt(TouchDamage * data.grenadeDamageMultiplier);
            Instantiate(grenadePrefab, from, Quaternion.identity).Launch(target, flight, data.grenadeGravity, data.grenadeRadius, dmg, sightBlockers);
            GameAudio.Play(SfxId.GrenadeThrow);
        }

        /// <summary>Jatuh ke lubang: langsung kalah (GDD 5.1).</summary>
        public void FallIntoPit() => Die(false);

        /// <summary>Amunisi Kejut (GDD 4.1): terdorong, bidikan yang sedang berjalan batal, lalu diam tanpa menembak.
        /// Diabaikan selama masih berhenti dari dorongan sebelumnya. Radio tidak batal (hanya batal jika Soldier kalah).</summary>
        public void Knockback(float directionX, float distance, float stunTime, float pushDuration)
        {
            if (IsDead || CurrentState == State.Emerge || Time.time < stunUntil) return;
            knockVelocity = directionX * distance / pushDuration;
            knockUntil = Time.time + pushDuration;
            stunUntil = Time.time + Mathf.Max(stunTime, pushDuration);
            aiming = false;
            nextShotTime = Mathf.Max(nextShotTime, stunUntil);
            if (CurrentState == State.Patrol) StartEngage();
        }

        void Die(bool playAnimation)
        {
            if (CurrentState == State.Radio && radioVoice != null) radioVoice.Stop(); // panggilan terputus: bantuan batal
            CurrentState = State.Dead;
            aiming = false;
            deadAt = Time.time;
            body.linearVelocity = Vector2.zero;
            body.simulated = false;
            bodyCollider.enabled = false;
            contactTrigger.enabled = false;
            GameAudio.Play(SfxId.SoldierDeath);
            if (playAnimation) Play(AnimDeath);
            else sprite.enabled = false;
            Died?.Invoke(this);
            if (IsReinforcement) Destroy(gameObject, data.corpseTime);
        }

        void Update()
        {
            float now = Time.time;
            Vector3 s = visual.localScale;
            s.x = Mathf.Abs(s.x) * Facing;
            visual.localScale = s;

            // Animasi: berjalan saat bergerak; siaga (senapan turun) saat menunggu; membidik saat tanda; hentakan setelah menembak.
            bool moving = Mathf.Abs(body.linearVelocity.x) > 0.05f;
            int anim = CurrentState switch
            {
                State.Dead => AnimDeath,
                State.Radio => AnimRadio,
                State.Emerge => AnimWalk,
                State.Engage => aiming ? AnimAim : now < shootPoseUntil ? AnimShoot : now < hurtUntil ? AnimHurt : AnimAlert,
                _ => now < hurtUntil ? AnimHurt : moving ? AnimWalk : AnimIdle,
            };
            if (anim != currentAnim) Play(anim);

            if (muzzleFlash != null) muzzleFlash.enabled = !IsDead && now < muzzleUntil;
            if (aimGlint != null)
            {
                aimGlint.enabled = aiming && !IsDead;
                if (aimGlint.enabled) aimGlint.color = new Color(1f, 0.25f, 0.2f, 0.55f + 0.45f * Mathf.PingPong(now * 12f, 1f));
            }

            // Warna: keluar dari kegelapan pintu, kilasan saat terkena, mayat memudar.
            // Glow ikut muncul dari kegelapan dan padam setelah Soldier kalah.
            Color c = bodyTint;
            float glowK = 1f;
            if (CurrentState == State.Emerge || (IsReinforcement && now - emergeStart < data.emergeFadeTime))
            {
                glowK = Mathf.Clamp01((now - emergeStart) / data.emergeFadeTime);
                c = Color.Lerp(EmergeDark, bodyTint, glowK);
            }
            if (IsDead) glowK = 1f - Mathf.Clamp01((now - deadAt) / 0.8f);
            if (glow != null) glow.Brightness = glowK;
            if (bodyLight != null)
            {
                if (bodyLightBase < 0f) bodyLightBase = bodyLight.intensity;
                bodyLight.intensity = bodyLightBase * glowK;
            }
            if (!IsDead && now < flashUntil) c = new Color(1f, 0.4f, 0.4f);
            // Mayat memudar lalu hilang dari map setelah corpseTime (semua Soldier). Kembali saat respawn (RestoreState).
            if (IsDead)
            {
                c.a = 1f - Mathf.Clamp01((now - deadAt - (data.corpseTime - data.corpseFadeTime)) / data.corpseFadeTime);
                if (now - deadAt >= data.corpseTime) sprite.enabled = false;
            }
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
            if (IsReinforcement) { Destroy(gameObject); return; } // SoldierSquad juga menghapusnya
            if (radioVoice != null) radioVoice.Stop();
            knockUntil = stunUntil = 0f;
            transform.position = spawnPosition;
            body.position = spawnPosition;
            body.simulated = true;
            body.linearVelocity = Vector2.zero;
            bodyCollider.enabled = true;
            contactTrigger.enabled = true;
            sprite.enabled = true;
            HP = MaxHP;
            Facing = startFacing >= 0 ? 1 : -1;
            SetPatrolOrigin(spawnPosition.x);
            CurrentState = State.Patrol;
            aiming = false;
            pauseUntil = nextShotTime = hurtUntil = shootPoseUntil = flashUntil = muzzleUntil = 0f;
            burstLeft = 0;
            currentAnim = 0;
        }

        void OnDrawGizmosSelected()
        {
            if (data == null) return;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position + Vector3.up * 1.6f, data.sightRange);
            Vector3 p = Application.isPlaying ? new Vector3((patrolMin + patrolMax) * 0.5f, transform.position.y) : transform.position;
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(p + Vector3.left * data.patrolDistance, p + Vector3.right * data.patrolDistance);
        }
    }
}
