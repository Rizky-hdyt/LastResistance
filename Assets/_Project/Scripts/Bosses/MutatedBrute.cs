using System;
using System.Collections;
using System.Collections.Generic;
using LastResistance.Combat;
using LastResistance.Core;
using LastResistance.Enemies;
using LastResistance.Health;
using LastResistance.Level;
using LastResistance.Lives;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Random = UnityEngine.Random;

namespace LastResistance.Bosses
{
    /// <summary>
    /// The Mutated Brute, boss Ruined City (GDD 5.2, LDD 1.4, Tabel Data 7).
    /// <list type="bullet">
    /// <item>Fase 1: Charge Attack (menunduk dan menghentak kaki → menyeruduk 9 tile/detik sampai menabrak mobil atau dinding
    /// arena → terdiam 2 detik, titik lemah aktif) dan Ground Slam (mengangkat kedua tangan → damage radius 3 tile + dua
    /// gelombang tanah setinggi 1 tile yang bisa dilompati).</item>
    /// <item>Fase 2 (HP ≤ 67%): ditambah Grab &amp; Throw jika pemain terlalu dekat (membuka tangan dan mencondongkan badan).</item>
    /// <item>Fase 3 (HP ≤ 33%): Rage Mode, organ menyala merah dan tubuh bergetar, tanda 0,6 detik, jeda 1 detik, damage ×1,2,
    /// Ground Slam dua kali berturut-turut.</item>
    /// </list>
    /// Pindah fase: mengaum 1 detik dan kebal. Tidak terdorong serangan. Menyentuh tubuhnya memberi damage sentuhan area.
    /// Titik lemah (kepala dan organ punggung) memberi damage ×1,5 saat Brute terdiam.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class MutatedBrute : MonoBehaviour, IDamageable, ICheckpointState
    {
        [Serializable]
        public class FrameAnim
        {
            public string name;
            public Sprite[] frames;
            [Tooltip("Lama setiap frame, detik (info.json, usulan)")]
            public float[] durations;
            public bool loop;
        }

        [SerializeField] BossData common;
        [SerializeField] BruteData data;
        [SerializeField] Collider2D bodyCollider;
        [SerializeField] Collider2D contactTrigger;
        [SerializeField] Transform visual;
        [SerializeField] SpriteRenderer sprite;
        [Tooltip("Lapisan menyala: organ merah (Rage Mode) dan titik lemah (terdiam)")]
        [SerializeField] SpriteGlow glow;
        [Tooltip("Siluet putih saat terkena serangan")]
        [SerializeField] SpriteGlow hitFlash;
        [SerializeField] Collider2D[] weakPoints;
        [SerializeField] BruteShockwave shockwavePrefab;
        [Tooltip("Debu saat Ground Slam dan tabrakan (opsional)")]
        [SerializeField] GameObject impactDustPrefab;
        [Tooltip("Cahaya lembut di sekitar Brute agar warna aslinya terbaca di level malam, seperti cahaya di sekitar Rex. " +
                 "Berdenyut merah saat Rage Mode (usulan tampilan)")]
        [SerializeField] Light2D bodyLight;
        [SerializeField] Color rageLightColor = new Color(1f, 0.25f, 0.15f);
        [Tooltip("Layer yang menghentikan Charge dan menjadi pijakan: tanah, mobil, dinding arena")]
        [SerializeField] LayerMask solidMask;
        [SerializeField] FrameAnim[] animations;

        public event Action Defeated;

        public string BossName => data.bossName;
        public int MaxHP => data.maxHP;
        public int HP { get; private set; }
        public int Phase { get; private set; } = 1;
        public bool InBattle { get; private set; }
        public bool IsDefeated { get; private set; }
        public bool IsInvulnerable { get; private set; }
        public bool IsStunned { get; private set; }
        public bool IsCharging { get; private set; }
        public int Facing { get; private set; } = -1;
        public string CurrentAction { get; private set; } = "Dormant";

        Rigidbody2D body;
        PlayerHealth player;
        PlayerMovement playerMove;
        Collider2D playerCollider;
        Vector3 spawnPosition;
        float desiredVx;
        float flashUntil;
        Coroutine loop;
        bool holdingPlayer;
        readonly Dictionary<string, FrameAnim> lookup = new Dictionary<string, FrameAnim>();
        // Melee dan ledakan bisa mengenai tubuh dan titik lemah sekaligus: dalam satu frame hanya damage terbesar yang dihitung.
        int dedupeFrame = -1; HitKind dedupeKind; int dedupeApplied;

        // ---------- Animasi bingkai ----------
        FrameAnim anim;
        int frame, holdFrame = -1;
        float frameStart;
        bool animDone;

        float DamageScale => Phase >= 3 ? data.rageDamageMultiplier : 1f;
        int Dmg(int baseDamage) => GameRound.ToInt(baseDamage * DamageScale);
        int TouchDamage => Dmg(AreaContext.Current != null ? AreaContext.Current.Data.touchDamage : 11);
        float HalfWidth => bodyCollider.bounds.extents.x;

        void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            spawnPosition = transform.position;
            foreach (var a in animations) lookup[a.name] = a;
            HP = data.maxHP;
        }

        void Start()
        {
            player = FindAnyObjectByType<PlayerHealth>();
            playerMove = player.GetComponent<PlayerMovement>();
            playerCollider = player.GetComponent<Collider2D>();
            Physics2D.IgnoreCollision(bodyCollider, playerCollider); // pemain tidak berdiri di atas atau mendorong Brute
            Dormant();
        }

        void Dormant()
        {
            CurrentAction = "Dormant";
            Facing = -1;
            PlayAnim("idle");
        }

        // ---------- Alur pertarungan ----------

        /// <summary>Dipanggil BossArena saat pemain masuk arena.</summary>
        public void BeginBattle()
        {
            if (InBattle || IsDefeated) return;
            InBattle = true;
            loop = StartCoroutine(Battle());
        }

        IEnumerator Battle()
        {
            // Mengaum saat pertarungan dimulai.
            FacePlayer();
            CurrentAction = "Roar";
            PlayAnim("roar");
            GameAudio.Play(SfxId.BruteRoar);
            CameraFollow.Shake(0.12f, 0.6f);
            yield return WaitAnim();
            while (!IsDefeated)
            {
                // Jeda antar serangan: mendekat pelan ke pemain.
                CurrentAction = "Approach";
                float until = Time.time + common.Cooldown(Phase);
                while (Time.time < until)
                {
                    Approach();
                    yield return null;
                }
                desiredVx = 0f;
                yield return ChooseAttack();
            }
        }

        IEnumerator ChooseAttack()
        {
            FacePlayer();
            float dx = player.transform.position.x - transform.position.x;
            float dist = Mathf.Abs(dx);
            bool close = dist <= HalfWidth + data.grabRange;
            if (Phase >= 2 && close) return Grab();
            if (dist >= data.chargePreferDistance || ObstacleBetween()) return Random.value < 0.75f ? Charge() : Slam();
            return Random.value < 0.6f ? Slam() : Charge();
        }

        // Ada mobil di antara Brute dan pemain: Charge akan menabraknya (pemain berlindung, LDD 1.4).
        bool ObstacleBetween()
        {
            Vector2 from = (Vector2)transform.position + Vector2.up * 0.5f;
            Vector2 to = new Vector2(player.transform.position.x, from.y);
            var hit = Physics2D.Linecast(from, to, solidMask);
            return hit.collider != null;
        }

        void Approach()
        {
            float dx = player.transform.position.x - transform.position.x;
            FacePlayer();
            bool walk = Mathf.Abs(dx) > HalfWidth + data.stopDistance;
            desiredVx = walk ? Facing * data.walkSpeed : 0f;
            string idle = Phase >= 3 ? "rage" : "idle";
            if (walk) { if (anim == null || anim.name != "walk") PlayAnim("walk"); TryClimb(); }
            else if (anim == null || anim.name != idle) PlayAnim(idle);
        }

        void FacePlayer()
        {
            float dx = player.transform.position.x - transform.position.x;
            if (Mathf.Abs(dx) > 0.1f) Facing = dx > 0f ? 1 : -1;
        }

        // Melangkahi mobil saat berjalan (usulan): rintangan ≤ maxClimbHeight di depan kaki.
        void TryClimb()
        {
            if (Mathf.Abs(body.linearVelocity.y) > 0.1f) return;
            Vector2 feet = transform.position;
            var wall = Physics2D.Raycast(feet + new Vector2(0f, 0.15f), new Vector2(Facing, 0f), HalfWidth + 0.2f, solidMask);
            if (wall.collider == null || wall.collider.isTrigger) return;
            var down = Physics2D.Raycast(new Vector2(wall.point.x + Facing * 0.1f, feet.y + data.maxClimbHeight + 0.1f), Vector2.down, data.maxClimbHeight + 0.2f, solidMask);
            if (down.collider == null || down.distance <= 0f) return; // terlalu tinggi (dinding arena)
            float h = down.point.y - feet.y + 0.3f;
            float g = body.gravityScale * Mathf.Abs(Physics2D.gravity.y);
            body.linearVelocity = new Vector2(body.linearVelocity.x, Mathf.Sqrt(2f * g * h) + g * Time.fixedDeltaTime);
        }

        // ---------- Charge Attack ----------

        IEnumerator Charge()
        {
            CurrentAction = "ChargeTell";
            PlayAnim("charge_windup", 3);
            GameAudio.Play(SfxId.BruteStomp); // menghentak kaki (LDD 1.4)
            yield return Wait(common.Telegraph(Phase));
            CurrentAction = "Charge";
            PlayAnim("charge_run");
            GameAudio.Play(SfxId.BruteGrowl);
            IsCharging = true;
            float started = Time.time;
            while (!BlockedAhead() && Time.time - started < 8f)
            {
                desiredVx = Facing * data.chargeSpeed;
                yield return null;
            }
            IsCharging = false;
            desiredVx = 0f;
            body.linearVelocity = new Vector2(0f, body.linearVelocity.y);

            // Menabrak penghalang atau dinding arena → terdiam, titik lemah aktif (GDD 5.2).
            CurrentAction = "Crash";
            PlayAnim("crash");
            GameAudio.Play(SfxId.BruteCrash);
            CameraFollow.Shake(0.18f, 0.45f);
            Dust(transform.position + new Vector3(Facing * (HalfWidth + 0.3f), 0f, 0f));
            IsStunned = true;
            yield return WaitAnim();
            CurrentAction = "Stunned";
            PlayAnim("stunned");
            yield return Wait(common.stunTime);
            IsStunned = false;
        }

        bool BlockedAhead()
        {
            Vector2 feet = transform.position;
            float dist = HalfWidth + 0.15f;
            foreach (float y in new[] { 0.3f, 1.0f, 2.5f })
            {
                var hit = Physics2D.Raycast(feet + new Vector2(0f, y), new Vector2(Facing, 0f), dist, solidMask);
                if (hit.collider != null && !hit.collider.isTrigger) return true;
            }
            return false;
        }

        // ---------- Ground Slam ----------

        IEnumerator Slam()
        {
            int count = Phase >= 3 ? data.ragedSlamCount : 1;
            for (int i = 0; i < count; i++)
            {
                FacePlayer();
                CurrentAction = "SlamTell";
                PlayAnim("slam", 2); // kedua tangan terangkat, ditahan (LDD 1.4)
                GameAudio.Play(SfxId.BruteGrowl);
                yield return Wait(common.Telegraph(Phase));
                CurrentAction = "Slam";
                ReleaseHold();
                while (frame < 4 && !animDone) yield return null; // frame 4 = tangan menghantam tanah
                SlamImpact();
                yield return WaitAnim();
            }
        }

        void SlamImpact()
        {
            Vector2 point = (Vector2)transform.position + new Vector2(Facing * (HalfWidth + 0.6f), 0f);
            GameAudio.Play(SfxId.BruteSlam);
            CameraFollow.Shake(0.22f, 0.5f);
            Dust(point);
            // Damage area di sekitar titik hantaman, termasuk di atas mobil yang dekat (LDD 1.4).
            var closest = playerCollider.ClosestPoint(point);
            if (Vector2.Distance(closest, point) <= data.slamRadius) player.TakeDamage(Dmg(data.slamDamage), point);
            // Dua gelombang tanah ke kiri dan kanan.
            for (int d = -1; d <= 1; d += 2)
            {
                var w = Instantiate(shockwavePrefab, new Vector3(point.x + d * 0.3f, transform.position.y, 0f), Quaternion.identity);
                w.Launch(d, data.waveSpeed, Dmg(data.waveDamage), data.waveHeight);
            }
        }

        // ---------- Grab & Throw ----------

        IEnumerator Grab()
        {
            CurrentAction = "GrabTell";
            PlayAnim("grab_throw", 1); // membuka tangan dan mencondongkan badan (LDD 1.4)
            GameAudio.Play(SfxId.BruteGrowl);
            yield return Wait(common.Telegraph(Phase));
            CurrentAction = "Grab";
            ReleaseHold();
            while (frame < 2 && !animDone) yield return null;

            float dx = (player.transform.position.x - transform.position.x) * Facing;
            float dy = player.transform.position.y - transform.position.y;
            bool inReach = dx > -0.3f && dx <= HalfWidth + data.grabRange && dy < 3f && dy > -1f;
            if (!inReach || player.IsDead || player.IsInvulnerable)
            {
                yield return WaitAnim(); // luput
                yield break;
            }

            GameAudio.Play(SfxId.BruteGrab);
            holdingPlayer = true;
            playerMove.SetMovementLocked(true);
            float holdEnd = Time.time + data.grabHoldTime;
            while (Time.time < holdEnd || frame < 4)
            {
                playerMove.Teleport(HandPosition());
                if (animDone) break;
                yield return null;
            }

            // Lempar 4 tile ke arah hadap, berhenti sebelum dinding atau mobil.
            player.TakeDamage(Dmg(data.grabDamage), transform.position);
            if (player.IsDead) { ReleasePlayer(); yield return WaitAnim(); yield break; }
            Vector2 start = HandPosition();
            float distance = data.throwDistance;
            var wall = Physics2D.Raycast(start, new Vector2(Facing, 0f), distance + 0.6f, solidMask);
            if (wall.collider != null) distance = Mathf.Max(0f, wall.distance - 0.6f);
            float landX = start.x + Facing * distance;
            var ground = Physics2D.Raycast(new Vector2(landX, start.y + 2f), Vector2.down, 12f, solidMask);
            float landY = (ground.collider != null ? ground.point.y : transform.position.y) + 1f; // tengah badan pemain ±1 tile di atas kaki
            for (float t = 0f; t < data.throwFlightTime; t += Time.deltaTime)
            {
                float k = t / data.throwFlightTime;
                float y = Mathf.Lerp(start.y, landY, k) + data.throwArcHeight * 4f * k * (1f - k);
                playerMove.Teleport(new Vector2(Mathf.Lerp(start.x, landX, k), y));
                yield return null;
            }
            playerMove.Teleport(new Vector2(landX, landY));
            ReleasePlayer();
            yield return WaitAnim();
        }

        Vector2 HandPosition() => (Vector2)transform.position + new Vector2(Facing * (HalfWidth + 0.7f), 3.2f);

        void ReleasePlayer()
        {
            if (!holdingPlayer) return;
            holdingPlayer = false;
            bool dying = LivesManager.Instance != null && LivesManager.Instance.IsDying;
            if (!player.IsDead && !dying) playerMove.SetMovementLocked(false);
        }

        // ---------- Pindah fase ----------

        IEnumerator PhaseChange(int next)
        {
            IsInvulnerable = true;
            CurrentAction = "PhaseChange";
            desiredVx = 0f;
            PlayAnim("roar");
            GameAudio.Play(SfxId.BruteRoar);
            CameraFollow.Shake(0.12f, 0.6f);
            float end = Time.time + common.phaseChangeTime;
            while (Time.time < end) yield return null;
            Phase = next;
            IsInvulnerable = false;
            loop = StartCoroutine(Battle2());
        }

        // Lanjut bertarung setelah pindah fase (tanpa auman awal).
        IEnumerator Battle2()
        {
            while (!IsDefeated)
            {
                CurrentAction = "Approach";
                float until = Time.time + common.Cooldown(Phase) * 0.5f;
                while (Time.time < until) { Approach(); yield return null; }
                desiredVx = 0f;
                yield return ChooseAttack();
                CurrentAction = "Approach";
                until = Time.time + common.Cooldown(Phase);
                while (Time.time < until) { Approach(); yield return null; }
            }
        }

        void Interrupt()
        {
            if (loop != null) StopCoroutine(loop);
            StopAllCoroutines();
            loop = null;
            ReleasePlayer();
            IsCharging = false;
            IsStunned = false;
            desiredVx = 0f;
            holdFrame = -1;
        }

        // ---------- Damage ----------

        public bool TakeHit(int damage, Vector2 sourcePosition, HitKind kind) => ReceiveHit(damage, sourcePosition, kind, false);

        /// <summary>Damage dari tubuh atau titik lemah. Titik lemah saat terdiam: ×1,5 (Tabel Data 7).</summary>
        public bool ReceiveHit(int damage, Vector2 sourcePosition, HitKind kind, bool weakPoint)
        {
            if (!InBattle || IsDefeated || IsInvulnerable || damage <= 0) return false;
            int dmg = weakPoint && IsStunned ? GameRound.ToInt(damage * common.weakPointMultiplier) : damage;
            if (kind != HitKind.Ranged)
            {
                if (dedupeFrame == Time.frameCount && dedupeKind == kind)
                {
                    if (dmg <= dedupeApplied) return true;
                    int extra = dmg - dedupeApplied;
                    dedupeApplied = dmg;
                    dmg = extra;
                }
                else { dedupeFrame = Time.frameCount; dedupeKind = kind; dedupeApplied = dmg; }
            }
            HP = Mathf.Max(0, HP - dmg);
            flashUntil = Time.time + data.hitFlashTime;
            if (HP == 0) { Die(); return true; }
            GameAudio.Play(SfxId.BruteHit);

            int next = Phase;
            if (Phase == 1 && HP <= MaxHP * common.phaseHpFraction[0]) next = 2;
            if (Phase <= 2 && HP <= MaxHP * common.phaseHpFraction[1]) next = 3;
            if (next != Phase)
            {
                Interrupt();
                loop = StartCoroutine(PhaseChange(next));
            }
            return true;
        }

        float defeatedAt;
        bool corpseGone;

        /// <summary>Brute sudah hilang dari arena setelah kalah (mayat memudar).</summary>
        public bool CorpseGone => corpseGone;

        // Setelah animasi kalah selesai, mayat tergeletak corpseTime detik (memudar di akhir), lalu hilang dari arena.
        // Boss yang sudah kalah tetap kalah (tidak kembali saat respawn), jadi tidak perlu dikembalikan.
        void UpdateCorpse()
        {
            if (corpseGone) return;
            float animLength = 0f;
            if (lookup.TryGetValue("defeat", out var d) && d.durations != null) foreach (var t in d.durations) animLength += t;
            float since = Time.time - defeatedAt - animLength;
            float a = 1f - Mathf.Clamp01((since - (data.corpseTime - data.corpseFadeTime)) / data.corpseFadeTime);
            var c = sprite.color; c.a = a; sprite.color = c;
            if (bodyLight != null) bodyLight.intensity *= a;
            if (since < data.corpseTime) return;
            corpseGone = true;
            visual.gameObject.SetActive(false);
            if (bodyLight != null) bodyLight.enabled = false;
            bodyCollider.enabled = false;
            body.simulated = false; // pemain tidak menabrak boss yang sudah hilang
        }

        void Die()
        {
            Interrupt();
            IsDefeated = true;
            defeatedAt = Time.time;
            InBattle = false;
            CurrentAction = "Defeated";
            body.linearVelocity = Vector2.zero;
            contactTrigger.enabled = false;
            foreach (var w in weakPoints) w.enabled = false;
            PlayAnim("defeat");
            GameAudio.Play(SfxId.BruteDeath);
            CameraFollow.Shake(0.2f, 0.8f);
            Defeated?.Invoke();
        }

        void OnTriggerStay2D(Collider2D other)
        {
            if (!InBattle || IsDefeated) return;
            var h = other.GetComponentInParent<PlayerHealth>();
            if (h == null) return;
            // Serudukan memberi damage Charge, menyentuh tubuh memberi damage sentuhan area (GDD 5.2, C.4).
            h.TakeDamage(IsCharging ? Dmg(data.chargeDamage) : TouchDamage, transform.position);
        }

        // ---------- Frame ----------

        void FixedUpdate()
        {
            body.linearVelocity = new Vector2(IsDefeated ? 0f : desiredVx, body.linearVelocity.y);
        }

        void Update()
        {
            StepAnim();

            Vector3 s = visual.localScale;
            s.x = Mathf.Abs(s.x) * Facing;
            visual.localScale = s;

            // Rage Mode: tubuh bergetar ±1 piksel (LDD 1.4). Langkah kaki terdengar saat berjalan.
            bool shaking = Phase >= 3 && !IsDefeated && (anim?.name == "rage" || anim?.name == "walk");
            visual.localPosition = shaking ? new Vector3((Mathf.PingPong(Time.time * 40f, 2f) - 1f) / 32f, 0f, 0f) : Vector3.zero;

            // Organ menyala saat Rage Mode, titik lemah berdenyut saat terdiam; padam saat kalah.
            if (glow != null) glow.Brightness = IsDefeated ? Mathf.MoveTowards(glow.Brightness, 0f, Time.deltaTime) : 1f;
            if (hitFlash != null) hitFlash.Brightness = Time.time < flashUntil ? 0.75f : 0f;
            if (bodyLight != null)
            {
                if (lightColor.a == 0f) { lightColor = bodyLight.color; lightColor.a = 1f; lightIntensity = bodyLight.intensity; }
                float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 6f);
                bodyLight.color = Phase >= 3 && !IsDefeated ? Color.Lerp(lightColor, rageLightColor, 0.4f + 0.4f * pulse) : lightColor;
                bodyLight.intensity = IsDefeated ? Mathf.MoveTowards(bodyLight.intensity, lightIntensity * 0.4f, Time.deltaTime) : lightIntensity;
            }
            foreach (var w in weakPoints) w.enabled = !IsDefeated;
            if (IsDefeated) UpdateCorpse();
        }

        void PlayAnim(string name, int hold = -1)
        {
            if (!lookup.TryGetValue(name, out var a)) return;
            anim = a;
            frame = 0;
            holdFrame = hold;
            frameStart = Time.time;
            animDone = false;
            sprite.sprite = a.frames[0];
            if (name == "walk") lastStepFrame = -1;
        }

        // Tanda selesai: lepas frame yang ditahan dan langsung lanjut ke frame serangan berikutnya.
        void ReleaseHold()
        {
            holdFrame = -1;
            frameStart = Time.time;
            if (anim != null && frame + 1 < anim.frames.Length) { frame++; sprite.sprite = anim.frames[frame]; }
        }

        int lastStepFrame = -1;
        Color lightColor; float lightIntensity;

        void StepAnim()
        {
            if (anim == null || anim.frames.Length == 0) return;
            if (holdFrame >= 0 && frame >= holdFrame) { frame = holdFrame; sprite.sprite = anim.frames[frame]; return; }
            float speed = Phase >= 3 && anim.name != "defeat" ? 1.2f : 1f; // Rage Mode: semua gerak lebih cepat
            float dur = (anim.durations != null && frame < anim.durations.Length ? anim.durations[frame] : 0.12f) / speed;
            if (Time.time - frameStart >= dur)
            {
                frameStart += dur;
                if (frame + 1 < anim.frames.Length) frame++;
                else if (anim.loop) frame = 0;
                else animDone = true;
                sprite.sprite = anim.frames[frame];
                if (anim.name == "walk" && (frame == 1 || frame == 4) && lastStepFrame != frame) { lastStepFrame = frame; GameAudio.Play(SfxId.BruteStep); }
            }
        }

        IEnumerator WaitAnim() { while (!animDone) yield return null; }
        IEnumerator Wait(float seconds) { float end = Time.time + seconds; while (Time.time < end) yield return null; }

        void Dust(Vector3 at)
        {
            if (impactDustPrefab != null) Instantiate(impactDustPrefab, at, Quaternion.identity);
        }

        // ---------- Respawn ----------

        public void SaveState() { }

        public void RestoreState()
        {
            if (IsDefeated) return; // boss yang sudah kalah tetap kalah
            Interrupt();
            InBattle = false;
            IsInvulnerable = false;
            HP = data.maxHP;
            Phase = 1;
            transform.position = spawnPosition;
            body.position = spawnPosition;
            body.linearVelocity = Vector2.zero;
            contactTrigger.enabled = true;
            Dormant();
        }

        void OnDrawGizmosSelected()
        {
            if (data == null) return;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position + new Vector3(Facing * 1.8f, 0f, 0f), data.slamRadius);
        }
    }
}
