using System;
using System.Collections;
using System.Collections.Generic;
using LastResistance.Combat;
using LastResistance.Core;
using LastResistance.Health;
using LastResistance.Level;
using LastResistance.Lives;
using UnityEngine;
using Random = UnityEngine.Random;

namespace LastResistance.Bosses
{
    /// <summary>
    /// Boss Level 1 Mutant Zombie (uji coba 12 Desember 2026, pola dari The Mutated Brute, GDD 5.2 dan Tabel Data 7).
    /// Dipakai boss Level 1 Satpam Mutan dan, sejak 17 Desember 2026, boss Level 3 SUBJECT-07 (aset data sendiri).
    /// Jika ada animasi "walk", boss berjalan mendekati pemain di sela serangan (Tabel Data 7: 2 tile/detik);
    /// tanpa animasi itu boss berdiri di tempat dan berpindah lewat terjangan.
    /// <list type="bullet">
    /// <item>Cakar: pemain dekat → tangan terangkat (tanda) → sabetan di depan tubuh.</item>
    /// <item>Terjang: ancang-ancang → menerjang sampai menabrak dinding → terdiam (celah menyerang).</item>
    /// <item>Hantam tanah: kedua tangan terangkat → damage di sekitar titik hantaman + dua gelombang yang bisa dilompati.</item>
    /// <item>Sembur spora (mulai fase 2): bola spora melengkung ke posisi pemain, juga mengenai pemain di platform.</item>
    /// <item>Serangan khusus (mulai fase 2): komponen SatpamSpecials atau LabSpecials di objek yang sama, masing-masing tiga
    /// serangan (24 Desember 2026).</item>
    /// <item>Fase 3: Rage Mode, damage ×1,2, hantam dua kali, sembur tiga bola.</item>
    /// </list>
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class MutantZombieBoss : MonoBehaviour, IArenaBoss, IBossBody, IDamageable, ICheckpointState
    {
        [Serializable]
        public class FrameAnim
        {
            public string name;
            public Sprite[] frames;
            [Min(1f)] public float fps = 12f;
            [Tooltip("Lama tiap frame, milidetik (opsional, dari panduan paket sprite). Kosong = pakai fps")]
            public float[] frameMs;
            public bool loop;
            [Tooltip("Frame yang ditahan selama tanda serangan (pose ancang-ancang). -1 = 2 (sheet 8 frame lama)")]
            public int tellFrame = -1;
            [Tooltip("Frame saat serangan kena (cakar, hantaman, semburan) atau pose ditahan saat berlari menerjang. -1 = 4 / 3")]
            public int hitFrame = -1;
            [Tooltip("Frame terakhir siklus lari saat menerjang (siklus: hitFrame..loopEndFrame). 0 atau kurang = otomatis")]
            public int loopEndFrame = -1;
            [Tooltip("Frame kejadian serangan khusus, berurutan; artinya ditulis di SatpamSpecials / LabSpecials")]
            public int[] marks;
        }

        [SerializeField] BossData common;
        [SerializeField] MutantBossData data;
        [SerializeField] Collider2D bodyCollider;
        [SerializeField] Collider2D contactTrigger;
        [SerializeField] Transform visual;
        [SerializeField] SpriteRenderer sprite;
        [SerializeField] BossShockwave shockwavePrefab;
        [SerializeField] BossSpore sporePrefab;
        [Tooltip("Percikan asam di pemain saat cakar mengenai (opsional)")]
        [SerializeField] BossVfx acidSplashPrefab;
        [Tooltip("Debu saat hantaman dan tabrakan (opsional)")]
        [SerializeField] BossVfx slamVfxPrefab;
        [Tooltip("Efek cambuk sulur di depan boss saat cakar kena (opsional, sprite ronde 3)")]
        [SerializeField] BossVfx clawVfxPrefab;
        [Tooltip("Jarak efek cambuk sulur di depan kaki boss, unit")]
        [SerializeField] float clawVfxAhead = 2.2f;
        [Tooltip("Layer yang menghentikan terjangan dan menjadi pijakan: tanah dan dinding ruang boss")]
        [SerializeField] LayerMask solidMask;
        [Tooltip("Objek ruang boss yang dilewati boss seolah tidak ada (kolam air mancur, alas patung, atap kios). Tetap padat bagi pemain")]
        [SerializeField] Collider2D[] passThrough = new Collider2D[0];
        [Tooltip("Titik keluarnya bola spora dari mulut, relatif terhadap kaki boss saat menghadap kanan, unit")]
        [SerializeField] Vector2 mouthOffset = new Vector2(2.6f, 2.9f);
        [SerializeField] Color rageTint = new Color(1f, 0.55f, 0.5f);
        [SerializeField] Color stunTint = new Color(0.75f, 0.85f, 1f);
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
        Collider2D playerCollider;
        BossSpecials specials;
        Vector3 spawnPosition;
        float desiredVx, flashUntil, defeatedAt, fadeFrom;
        bool hasDeathAnim;
        Coroutine loop;
        readonly Dictionary<string, FrameAnim> lookup = new Dictionary<string, FrameAnim>();
        readonly HashSet<Collider2D> ignored = new HashSet<Collider2D>();
        int dedupeFrame = -1; HitKind dedupeKind; int dedupeApplied;

        FrameAnim anim;
        int frame, holdFrame = -1, loopStart = -1, loopEnd = -1;
        float frameStart;
        bool animDone;
        string lastAttack;

        float DamageScale => Phase >= 3 ? data.rageDamageMultiplier : 1f;
        int Dmg(int baseDamage) => GameRound.ToInt(baseDamage * DamageScale);
        int TouchDamage => Dmg(AreaContext.Current != null ? AreaContext.Current.Data.touchDamage : 11);
        float HalfWidth => bodyCollider.bounds.extents.x;

        void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            spawnPosition = transform.position;
            specials = GetComponent<BossSpecials>();
            foreach (var a in animations) lookup[a.name] = a;
            HP = data.maxHP;
        }

        void Start()
        {
            player = FindAnyObjectByType<PlayerHealth>();
            playerCollider = player.GetComponent<Collider2D>();
            Physics2D.IgnoreCollision(bodyCollider, playerCollider); // pemain tidak berdiri di atas atau mendorong boss
            foreach (var c in passThrough)
            {
                if (c == null) continue;
                ignored.Add(c);
                Physics2D.IgnoreCollision(bodyCollider, c);
            }
            Dormant();
        }

        void Dormant()
        {
            CurrentAction = "Dormant";
            Facing = -1;
            lastAttack = null;
            PlayAnim("idle");
        }

        // ---------- Alur pertarungan ----------

        /// <summary>Dipanggil BossArena saat pemain masuk ruang boss.</summary>
        public void BeginBattle()
        {
            if (InBattle || IsDefeated) return;
            InBattle = true;
            loop = StartCoroutine(Battle(true));
        }

        IEnumerator Battle(bool roar)
        {
            if (roar)
            {
                FacePlayer();
                CurrentAction = "Roar";
                PlayAnim(lookup.ContainsKey("roar") ? "roar" : "idle"); // Satpam Mutan: animasi aum
                GameAudio.Play(SfxId.BruteRoar);
                CameraFollow.Shake(0.12f, 0.6f);
                yield return Wait(common.phaseChangeTime);
            }
            bool canWalk = lookup.ContainsKey("walk") && data.walkSpeed > 0f;
            while (!IsDefeated)
            {
                // Jeda antar serangan (GDD 5.2): mendekati pemain dengan berjalan (jika ada animasi jalan), atau diam.
                CurrentAction = "Idle";
                PlayAnim("idle");
                float until = Time.time + common.Cooldown(Phase);
                while (Time.time < until)
                {
                    FacePlayer();
                    float dist = Mathf.Abs(player.transform.position.x - transform.position.x);
                    bool walk = canWalk && dist > HalfWidth + data.clawRange * 0.8f && !BlockedAhead() && GroundAhead();
                    desiredVx = walk ? Facing * data.walkSpeed : 0f;
                    if (walk) TryClimb();
                    PlayLoop(walk ? "walk" : "idle");
                    yield return null;
                }
                desiredVx = 0f;
                yield return ChooseAttack();
            }
        }

        IEnumerator Pick(string key, Func<IEnumerator> attack)
        {
            lastAttack = key;
            return attack();
        }

        IEnumerator ChooseAttack()
        {
            FacePlayer();
            float dx = player.transform.position.x - transform.position.x;
            float dy = player.transform.position.y - transform.position.y;
            float dist = Mathf.Abs(dx);
            int spitIdx = data.spitCount != null && data.spitCount.Length > 0
                ? Mathf.Clamp(Phase - 1, 0, data.spitCount.Length - 1) : -1;
            bool canSpit = spitIdx >= 0 && data.spitCount[spitIdx] > 0 && lookup.ContainsKey("spit") && sporePrefab != null;
            bool canSlam = lookup.ContainsKey("slam") && shockwavePrefab != null;

            // Serangan khusus didahulukan agar mudah terlihat; peluang dan syarat jaraknya di komponen specials.
            var special = specials != null ? specials.Choose() : null;
            if (special != null) return Pick("Special", () => special);

            // Jarak dekat: cakar bergantian dengan hantam tanah.
            if (dist <= HalfWidth + data.clawRange && dy < 4f)
            {
                if (lastAttack != "Claw") return Pick("Claw", Claw);
                if (canSlam) return Pick("Slam", Slam);
                return Pick("Claw", Claw);
            }

            // Pemain di platform tinggi: sembur spora sebagai prioritas, lalu terjang/hantam tanpa mengulang terjang terus-menerus.
            if (dy > 2.5f)
            {
                if (canSpit && lastAttack != "Spit") return Pick("Spit", Spit);
                if (lastAttack != "Charge") return Pick("Charge", Charge);
                if (canSlam) return Pick("Slam", Slam);
                return canSpit ? Pick("Spit", Spit) : Pick("Charge", Charge);
            }

            // Jarak menengah dan jauh: rotasi seimbang antara Hantam (gelombang tanah), Sembur (bola parasit), dan Terjang
            // tanpa pernah mengulang serangan yang sama dua kali berturut-turut.
            var pool = new List<(string key, Func<IEnumerator> fn)>(3);
            if (canSlam && lastAttack != "Slam") pool.Add(("Slam", Slam));
            if (canSpit && lastAttack != "Spit") pool.Add(("Spit", Spit));
            if (lastAttack != "Charge") pool.Add(("Charge", Charge));
            if (pool.Count == 0) return Pick("Charge", Charge);
            var chosen = pool[UnityEngine.Random.Range(0, pool.Count)];
            return Pick(chosen.key, chosen.fn);
        }

        void FacePlayer()
        {
            float dx = player.transform.position.x - transform.position.x;
            if (Mathf.Abs(dx) > 0.1f) Facing = dx > 0f ? 1 : -1;
        }

        // ---------- Cakar ----------

        IEnumerator Claw()
        {
            CurrentAction = "ClawTell";
            PlayAnim("claw", Tell("claw")); // tangan/sulur terangkat = tanda serangan
            GameAudio.Play(SfxId.BruteGrowl);
            yield return Wait(common.Telegraph(Phase));
            CurrentAction = "Claw";
            ReleaseHold();
            int hit = Hit("claw", 4);
            while (frame < hit && !animDone) yield return null;
            Spawn(clawVfxPrefab, transform.position + new Vector3(Facing * clawVfxAhead, 0f, 0f), Facing);
            float dx = (player.transform.position.x - transform.position.x) * Facing;
            float dy = player.transform.position.y - transform.position.y;
            if (dx > -0.3f && dx <= HalfWidth + data.clawRange && dy > -1f && dy < 4.5f)
            {
                if (player.TakeDamage(Dmg(data.clawDamage), transform.position))
                {
                    GameAudio.Play(SfxId.BruteGrab);
                    Spawn(acidSplashPrefab, playerCollider.bounds.center, Facing);
                }
            }
            yield return WaitAnim();
        }

        // ---------- Terjang ----------

        IEnumerator Charge()
        {
            CurrentAction = "ChargeTell";
            PlayAnim("lunge", Tell("lunge")); // ancang-ancang
            GameAudio.Play(SfxId.BruteStomp);
            yield return Wait(common.Telegraph(Phase));
            CurrentAction = "Charge";
            ReleaseHold();
            // Putar siklus langkah kaki lari selama menerjang (frame 2..5 pada sheet 8 frame, atau 2..4 pada sheet 6 frame).
            int sprintStart = Hit("lunge", 2);
            int sprintEnd = anim != null && anim.loopEndFrame > 0 ? Mathf.Clamp(anim.loopEndFrame, sprintStart, anim.frames.Length - 1)
                : anim != null && anim.frames.Length >= 8 ? 5 : (anim != null ? Mathf.Max(sprintStart, anim.frames.Length - 2) : 4);
            SetSubLoop(sprintStart, sprintEnd);
            GameAudio.Play(SfxId.BruteGrowl);
            IsCharging = true;
            float started = Time.time;
            while (!BlockedAhead() && Time.time - started < 6f)
            {
                desiredVx = Facing * data.chargeSpeed;
                TryClimb();
                yield return null;
            }
            IsCharging = false;
            desiredVx = 0f;
            body.linearVelocity = new Vector2(0f, body.linearVelocity.y);

            CurrentAction = "Crash";
            ClearSubLoop();
            holdFrame = -1;
            if (anim != null && sprintEnd + 1 < anim.frames.Length)
            {
                frame = sprintEnd + 1;
                sprite.sprite = anim.frames[frame];
            }
            frameStart = Time.time;
            GameAudio.Play(SfxId.BruteCrash);
            CameraFollow.Shake(0.18f, 0.45f);
            Spawn(slamVfxPrefab, transform.position + new Vector3(Facing * (HalfWidth + 0.3f), 0f, 0f), Facing);
            yield return WaitAnim();
            // Terdiam setelah menabrak dinding: celah terbaik menyerang (GDD 5.2, Tabel Data 7: 2 detik).
            CurrentAction = "Stunned";
            IsStunned = true;
            PlayAnim(lookup.ContainsKey("stun") ? "stun" : "idle"); // Satpam Mutan: animasi pusing
            yield return Wait(common.stunTime);
            IsStunned = false;
        }

        // Dinding atau rintangan yang lebih tinggi dari batas langkah. Platform satu arah bukan penghalang.
        bool BlockedAhead()
        {
            Vector2 feet = transform.position;
            float dist = HalfWidth + 0.15f;
            foreach (float y in new[] { data.maxClimbHeight + 0.2f, 3f })
                if (Solid(Cast(feet + new Vector2(0f, y), new Vector2(Facing, 0f), dist))) return true;
            return false;
        }

        // Raycast ke lantai dan dinding tanpa objek yang dilewati boss (passThrough).
        RaycastHit2D Cast(Vector2 origin, Vector2 dir, float dist)
        {
            if (ignored.Count == 0) return Physics2D.Raycast(origin, dir, dist, solidMask);
            foreach (var h in Physics2D.RaycastAll(origin, dir, dist, solidMask)) // urut dari yang terdekat
                if (!ignored.Contains(h.collider)) return h;
            return default;
        }

        static bool Solid(RaycastHit2D hit) => hit.collider != null && !hit.collider.isTrigger && !hit.collider.usedByEffector;

        // Melangkahi rintangan rendah (≤ maxClimbHeight) di depan kaki saat menerjang, pola dari Brute.
        void TryClimb()
        {
            if (Mathf.Abs(body.linearVelocity.y) > 0.1f) return;
            Vector2 feet = transform.position;
            var wall = Cast(feet + new Vector2(0f, 0.15f), new Vector2(Facing, 0f), HalfWidth + 0.3f);
            if (!Solid(wall)) return;
            var down = Cast(new Vector2(wall.point.x + Facing * 0.1f, feet.y + data.maxClimbHeight + 0.1f), Vector2.down, data.maxClimbHeight + 0.2f);
            if (down.collider == null || down.distance <= 0f) return;
            float h = down.point.y - feet.y + 0.3f;
            float g = body.gravityScale * Mathf.Abs(Physics2D.gravity.y);
            body.linearVelocity = new Vector2(body.linearVelocity.x, Mathf.Sqrt(2f * g * h) + g * Time.fixedDeltaTime);
        }

        // ---------- Hantam tanah ----------

        IEnumerator Slam()
        {
            int count = Phase >= 3 ? data.ragedSlamCount : 1;
            for (int i = 0; i < count; i++)
            {
                FacePlayer();
                CurrentAction = "SlamTell";
                PlayAnim("slam", Tell("slam")); // tangan terangkat
                GameAudio.Play(SfxId.BruteGrowl);
                yield return Wait(common.Telegraph(Phase));
                CurrentAction = "Slam";
                ReleaseHold();
                int hit = Hit("slam", 4);
                while (frame < hit && !animDone) yield return null;
                SlamImpact();
                yield return WaitAnim();
            }
        }

        void SlamImpact()
        {
            Vector2 point = (Vector2)transform.position + new Vector2(Facing * (HalfWidth + 0.4f), 0f);
            GameAudio.Play(SfxId.BruteSlam);
            CameraFollow.Shake(0.22f, 0.5f);
            Spawn(slamVfxPrefab, point, Facing);
            var closest = playerCollider.ClosestPoint(point);
            if (Vector2.Distance(closest, point) <= data.slamRadius) player.TakeDamage(Dmg(data.slamDamage), point);
            for (int d = -1; d <= 1; d += 2)
            {
                var w = Instantiate(shockwavePrefab, new Vector3(point.x + d * 0.3f, transform.position.y, 0f), Quaternion.identity);
                w.Launch(d, data.waveSpeed, Dmg(data.waveDamage), data.waveHeight);
            }
        }

        // ---------- Sembur spora ----------

        IEnumerator Spit()
        {
            CurrentAction = "SpitTell";
            PlayAnim("spit", Tell("spit")); // mulut terbuka / dada menggembung
            GameAudio.Play(SfxId.BruteGrowl);
            yield return Wait(common.Telegraph(Phase));
            CurrentAction = "Spit";
            ReleaseHold();
            int hit = Hit("spit", 4);
            while (frame < hit && !animDone) yield return null;
            int n = data.spitCount[Mathf.Clamp(Phase - 1, 0, data.spitCount.Length - 1)];
            Vector2 mouth = (Vector2)transform.position + new Vector2(mouthOffset.x * Facing, mouthOffset.y);
            Vector2 target = player.transform.position;
            for (int i = 0; i < n; i++)
            {
                var s = Instantiate(sporePrefab, mouth, Quaternion.identity);
                float spread = (i - (n - 1) * 0.5f) * 1.6f;
                s.Launch(target + new Vector2(spread, 0f), data.spitFlightTime, data.spitGravity, Dmg(data.spitDamage), solidMask);
            }
            yield return WaitAnim();
        }

        // Ada pijakan di depan kaki: boss tidak berjalan keluar dari lantai ruang boss.
        bool GroundAhead()
        {
            Vector2 probe = (Vector2)transform.position + new Vector2(Facing * (HalfWidth + 0.3f), 0.5f);
            return Cast(probe, Vector2.down, 1.5f).collider != null;
        }

        // ---------- Pindah fase ----------

        IEnumerator PhaseChange(int next)
        {
            IsInvulnerable = true;
            CurrentAction = "PhaseChange";
            desiredVx = 0f;
            PlayAnim(lookup.ContainsKey("roar") ? "roar" : "idle"); // Satpam Mutan: animasi aum
            GameAudio.Play(SfxId.BruteRoar);
            CameraFollow.Shake(0.12f, 0.6f);
            yield return Wait(common.phaseChangeTime);
            Phase = next;
            IsInvulnerable = false;
            loop = StartCoroutine(Battle(false));
        }

        void Interrupt()
        {
            if (loop != null) StopCoroutine(loop);
            StopAllCoroutines();
            loop = null;
            IsCharging = false;
            IsStunned = false;
            desiredVx = 0f;
            holdFrame = -1;
            ClearSubLoop();
            if (specials != null) specials.Cancel();
        }

        // ---------- Damage ----------

        public bool TakeHit(int damage, Vector2 sourcePosition, HitKind kind)
        {
            if (!InBattle || IsDefeated || IsInvulnerable || damage <= 0) return false;
            int dmg = IsStunned ? GameRound.ToInt(damage * common.weakPointMultiplier) : damage;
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

        void Die()
        {
            Interrupt();
            if (specials != null) specials.Clear();
            IsDefeated = true;
            defeatedAt = Time.time;
            InBattle = false;
            CurrentAction = "Defeated";
            body.linearVelocity = Vector2.zero;
            contactTrigger.enabled = false;
            hasDeathAnim = lookup.ContainsKey("death");
            PlayAnim(hasDeathAnim ? "death" : "idle");
            GameAudio.Play(SfxId.BruteDeath);
            CameraFollow.Shake(0.2f, 0.8f);
            Defeated?.Invoke();
        }

        void OnTriggerStay2D(Collider2D other)
        {
            if (!InBattle || IsDefeated) return;
            var h = other.GetComponentInParent<PlayerHealth>();
            if (h == null) return;
            h.TakeDamage(IsCharging ? Dmg(data.chargeDamage) : TouchDamage, transform.position);
        }

        // ---------- Frame ----------

        void FixedUpdate()
        {
            body.linearVelocity = new Vector2(IsDefeated ? 0f : desiredVx, body.linearVelocity.y);
        }

        void Update()
        {
            if (IsDefeated)
            {
                // Kalah: animasi mati (jika ada) sampai rebah, lalu tubuh memudar dan hilang dari ruang boss.
                // Tanpa animasi mati: memudar dan tenggelam sedikit (sprite pack Mutant lama).
                if (hasDeathAnim && !animDone) { StepAnim(); visual.localPosition = Vector3.zero; sprite.color = Color.white; fadeFrom = Time.time; return; }
                float k = Mathf.Clamp01((Time.time - (hasDeathAnim ? fadeFrom : defeatedAt)) / data.corpseTime);
                sprite.color = hasDeathAnim ? new Color(1f, 1f, 1f, 1f - k) : new Color(1f, 1f - 0.4f * k, 1f - 0.4f * k, 1f - k);
                visual.localPosition = new Vector3(0f, hasDeathAnim ? 0f : -0.6f * k, 0f);
                if (k >= 1f && visual.gameObject.activeSelf)
                {
                    visual.gameObject.SetActive(false);
                    bodyCollider.enabled = false;
                    body.simulated = false;
                }
                return;
            }

            StepAnim();
            Vector3 s = visual.localScale;
            s.x = Mathf.Abs(s.x) * Facing;
            visual.localScale = s;

            // Rage Mode: tubuh bergetar ±1 piksel dan berdenyut merah. Terdiam: kebiruan. Terkena: kilasan terang.
            bool rage = Phase >= 3;
            visual.localPosition = rage ? new Vector3((Mathf.PingPong(Time.time * 40f, 2f) - 1f) / 32f, 0f, 0f) : Vector3.zero;
            Color c = Color.white;
            if (rage) c = Color.Lerp(Color.white, rageTint, 0.5f + 0.5f * Mathf.Sin(Time.time * 6f));
            if (IsStunned) c = stunTint;
            if (IsInvulnerable) c = Color.Lerp(c, new Color(1f, 1f, 1f, 0.6f), 0.5f + 0.5f * Mathf.Sin(Time.time * 25f));
            if (Time.time < flashUntil) c = new Color(1f, 0.45f, 0.45f);
            sprite.color = c;
        }

        void PlayLoop(string name)
        {
            if (anim != null && anim.name == name) return;
            PlayAnim(name);
        }

        void PlayAnim(string name, int hold = -1)
        {
            if (!lookup.TryGetValue(name, out var a) || a.frames.Length == 0) return;
            anim = a;
            frame = 0;
            holdFrame = hold;
            ClearSubLoop();
            frameStart = Time.time;
            animDone = false;
            sprite.sprite = a.frames[0];
        }

        void SetSubLoop(int start, int end)
        {
            if (anim == null || anim.frames.Length == 0) return;
            loopStart = Mathf.Clamp(start, 0, anim.frames.Length - 1);
            loopEnd = Mathf.Clamp(end, loopStart, anim.frames.Length - 1);
            if (frame < loopStart) { frame = loopStart; sprite.sprite = anim.frames[frame]; }
        }

        void ClearSubLoop() { loopStart = -1; loopEnd = -1; }

        // Tanda selesai: lepas frame yang ditahan dan lanjut ke frame berikutnya.
        void ReleaseHold()
        {
            holdFrame = -1;
            frameStart = Time.time;
            if (anim != null && frame + 1 < anim.frames.Length) { frame++; sprite.sprite = anim.frames[frame]; }
        }

        void StepAnim()
        {
            if (anim == null || anim.frames.Length == 0) return;
            if (holdFrame >= 0 && frame >= holdFrame) { frame = holdFrame; sprite.sprite = anim.frames[frame]; return; }
            float dur = FrameTime(frame);
            if (Time.time - frameStart >= dur)
            {
                frameStart += dur;
                if (loopStart >= 0 && loopEnd >= loopStart)
                {
                    frame = frame >= loopEnd ? loopStart : frame + 1;
                }
                else if (frame + 1 < anim.frames.Length) frame++;
                else if (anim.loop) frame = 0;
                else animDone = true;
                sprite.sprite = anim.frames[frame];
            }
        }

        // Lama frame ke-i animasi sekarang: frameMs jika diisi, selain itu fps. Fase 3 lebih cepat.
        float FrameTime(int i) =>
            (anim.frameMs != null && i < anim.frameMs.Length && anim.frameMs[i] > 0f ? anim.frameMs[i] / 1000f : 1f / anim.fps) / (Phase >= 3 ? 1.2f : 1f);

        int Tell(string name) => lookup.TryGetValue(name, out var a) && a.tellFrame >= 0 ? a.tellFrame : 2;
        int Hit(string name, int fallback) => lookup.TryGetValue(name, out var a) && a.hitFrame >= 0 ? a.hitFrame : fallback;

        IEnumerator WaitAnim() { while (!animDone) yield return null; }
        IEnumerator Wait(float seconds) { float end = Time.time + seconds; while (Time.time < end) yield return null; }

        static void Spawn(BossVfx prefab, Vector3 at, int facing)
        {
            if (prefab == null) return;
            var v = Instantiate(prefab, at, Quaternion.identity);
            var sc = v.transform.localScale; sc.x = Mathf.Abs(sc.x) * facing; v.transform.localScale = sc;
        }

        // ---------- Dipakai serangan khusus (BossSpecials) ----------

        BossData IBossBody.Common => common;
        PlayerHealth IBossBody.Target => player;
        Collider2D IBossBody.TargetBody => playerCollider;
        LayerMask IBossBody.SolidMask => solidMask;
        float IBossBody.HalfWidth => HalfWidth;
        float IBossBody.SpeedScale => 1f;
        int IBossBody.Frame => frame;
        bool IBossBody.AnimDone => animDone;
        bool IBossBody.Blocked => BlockedAhead();
        string IBossBody.Action { set => CurrentAction = value; }
        float IBossBody.MoveX { set => desiredVx = value; }
        bool IBossBody.Charging { set => IsCharging = value; }
        int IBossBody.Dmg(int damage) => Dmg(damage);
        void IBossBody.FacePlayer() => FacePlayer();
        float IBossBody.FrameSeconds(int i) => FrameTime(i);
        void IBossBody.ReleaseHold() => ReleaseHold();
        void IBossBody.LoopFrames(int from, int to) => SetSubLoop(from, to);

        int[] IBossBody.Begin(string name, out int tell)
        {
            tell = Tell(name);
            PlayAnim(name, tell);
            return lookup[name].marks;
        }

        void IBossBody.JumpTo(int to)
        {
            ClearSubLoop();
            frame = to;
            frameStart = Time.time;
            sprite.sprite = anim.frames[frame];
        }

        // ---------- Respawn ----------

        public void SaveState() { }

        public void RestoreState()
        {
            if (IsDefeated) return; // boss yang sudah kalah tetap kalah
            Interrupt();
            if (specials != null) specials.Clear();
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
            Gizmos.DrawWireSphere(transform.position + new Vector3(Facing * 1.6f, 0f, 0f), data.slamRadius);
        }
    }
}
