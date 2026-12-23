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
    /// Boss Level 2 Sang Jagal / Spesimen-01 (uji coba boss area, 12 Desember 2026). Pola serangan dari paket map pabrik,
    /// angka dari acuan Brute (Tabel Data 7), tanda serangan dan jeda dari angka umum boss (GDD 5.2).
    /// <list type="bullet">
    /// <item>Tebasan golok beruntun: dari atas lalu menyamping, jarak dekat (fase 3: dua rangkaian).</item>
    /// <item>Terjang: lari sampai menabrak dinding → pusing (celah menyerang, damage titik lemah ×1,5).</item>
    /// <item>Lompat hantam: mendarat di posisi pemain → damage di sekitar + dua gelombang batu yang bisa dilompati.</item>
    /// <item>Lempar racun (mulai fase 2): bola melengkung ke sekitar pemain dari ayunan golok, meninggalkan genangan.</item>
    /// <item>Lempar kait (mulai fase 2): rantai diputar lalu dilempar lurus, jangkauan lebih jauh dari golok.</item>
    /// <item>Lompat tebas (serangan khusus, mulai fase 2): melompat mendekati pemain lalu membelah lantai lurus ke depan,
    /// bisa dilompati. Angka Ground Slam Brute (keputusan 17 Desember 2026).</item>
    /// <item>Fase 3 (mengamuk): lebih cepat, damage ×1,2, memanggil zombie, hujan asam dari langit-langit.</item>
    /// </list>
    /// Boss hanya berjalan di lantai ruang boss: platform satu arah diabaikan.
    /// Sprite v4 (zombie tukang jagal, 118 px) dipasang AgentScripts/PasangJagalV4.cs (23 Desember 2026).
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class SangJagalBoss : MonoBehaviour, IArenaBoss, IDamageable, ICheckpointState
    {
        [Serializable]
        public class FrameAnim
        {
            public string name;
            public Sprite[] frames;
            [Min(1f)] public float fps = 8f;
            [Tooltip("Lama tiap frame, milidetik (opsional, dari panduan paket sprite). Kosong = pakai fps")]
            public float[] frameMs;
            public bool loop;
            [Tooltip("Frame tanda serangan yang ditahan. -1 = bawaan kode (sheet sebelum 17 Desember 2026)")]
            public int tellFrame = -1;
            [Tooltip("Selama tanda serangan, ulangi frame ini sampai tellFrame (rantai diputar). 0 atau kurang = tahan satu frame")]
            public int tellLoopFrom = -1;
            [Tooltip("Frame saat serangan mengenai, berurutan. Kosong = bawaan kode (sheet sebelum 17 Desember 2026)")]
            public int[] hitFrames;
            [Tooltip("Rentang tinggi kaki pemain yang terkena per frame hitFrames, unit dari kaki boss sebelum dikali " +
                     "spriteScale (x = bawah, y = atas). Kosong = rentang bawaan serangan")]
            public Vector2[] hitBands;
        }

        [SerializeField] BossData common;
        [SerializeField] SangJagalData data;
        [SerializeField] Collider2D bodyCollider;
        [SerializeField] Collider2D contactTrigger;
        [SerializeField] Transform visual;
        [SerializeField] SpriteRenderer sprite;
        [Tooltip("Aura hijau saat mengamuk (opsional)")]
        [SerializeField] SpriteRenderer aura;
        [SerializeField] Sprite[] auraFrames;
        [SerializeField] BossShockwave shockwavePrefab;
        [SerializeField] BossSpore spitPrefab;
        [Tooltip("Tetes hujan asam (BossSpore yang jatuh lurus)")]
        [SerializeField] BossSpore acidDropPrefab;
        [SerializeField] BossVfx slashVfx;
        [Tooltip("Satu efek per tebasan cakar beruntun (opsional, sprite ronde 3). Kosong = slashVfx")]
        [SerializeField] BossVfx[] slashCombo;
        [SerializeField] BossVfx dustVfx;
        [Tooltip("Jejak debu saat menerjang (opsional). Kosong = dustVfx")]
        [SerializeField] BossVfx trailVfx;
        [Tooltip("Semburan tanah penanda ujung jangkauan serangan khusus Lompat Tebas (opsional, kosong = dustVfx)")]
        [SerializeField] BossVfx specialVfx;
        [SerializeField] BossVfx splashVfx;
        [Tooltip("Penanda merah di lantai sebelum tetes asam jatuh")]
        [SerializeField] BossVfx markerVfx;
        [SerializeField] BossVfx roarVfx;
        [Tooltip("Letak roarVfx dari kaki boss (x ke arah hadap), unit")]
        [SerializeField] Vector2 roarOffset = new Vector2(0.5f, 1.85f);
        [Tooltip("Zombie yang dipanggil saat masuk fase 3 (opsional)")]
        [SerializeField] GameObject zombiePrefab;
        [Tooltip("Layer tanah dan dinding: menghentikan terjangan, menjadi sasaran bola racun")]
        [SerializeField] LayerMask solidMask;
        [Tooltip("Batas lantai ruang boss (x kiri dan kanan) dan langit-langit (y), dunia")]
        [SerializeField] float arenaLeft, arenaRight, ceilingY;
        [Tooltip("Titik keluarnya bola racun relatif terhadap kaki saat menghadap kanan, unit. Paket: (1,2; 1,5)")]
        [SerializeField] Vector2 mouthOffset = new Vector2(1.2f, 1.5f);
        [Tooltip("Pengali ukuran tubuh terhadap sprite paket pertama (70 px). Sprite v2 (14 Desember 2026, 96 px): 1,37. " +
                 "Dipakai untuk letak efek tebasan, tinggi sabetan cakar dan rantai, dan debu mendarat")]
        [Min(0.1f)] [SerializeField] float spriteScale = 1f;
        [SerializeField] Color rageTint = new Color(0.75f, 1f, 0.6f);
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
        Vector3 spawnPosition;
        float floorY, desiredVx, flashUntil, defeatedAt, nextAcidAt;
        Coroutine loop;
        readonly Dictionary<string, FrameAnim> lookup = new Dictionary<string, FrameAnim>();
        readonly List<GameObject> summoned = new List<GameObject>();
        int dedupeFrame = -1; HitKind dedupeKind; int dedupeApplied;

        FrameAnim anim;
        int frame, holdFrame = -1;
        float frameStart;
        bool animDone;

        bool Raging => Phase >= 3;
        float Speed => Raging ? data.rageSpeedMultiplier : 1f;
        int Dmg(int baseDamage) => GameRound.ToInt(baseDamage * (Raging ? data.rageDamageMultiplier : 1f));
        int TouchDamage => Dmg(AreaContext.Current != null ? AreaContext.Current.Data.touchDamage : 11);
        float HalfWidth => bodyCollider.bounds.extents.x;
        Vector2 Feet => transform.position;

        void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            spawnPosition = transform.position;
            floorY = spawnPosition.y;
            foreach (var a in animations) lookup[a.name] = a;
            HP = data.maxHP;
            if (aura != null) aura.enabled = false;
        }

        void Start()
        {
            player = FindAnyObjectByType<PlayerHealth>();
            playerCollider = player.GetComponent<Collider2D>();
            Physics2D.IgnoreCollision(bodyCollider, playerCollider); // pemain tidak berdiri di atas atau mendorong boss
            // Boss tetap di lantai: balkon, catwalk, dan platform gantung (satu arah) tidak dipijak.
            foreach (var eff in FindObjectsByType<PlatformEffector2D>())
                foreach (var col in eff.GetComponents<Collider2D>())
                    if (col.usedByEffector) Physics2D.IgnoreCollision(bodyCollider, col);
            Dormant();
        }

        void Dormant()
        {
            CurrentAction = "Dormant";
            Facing = -1;
            PlayAnim("diam");
        }

        // ---------- Alur pertarungan ----------

        /// <summary>Dipanggil BossArena saat pemain masuk ruang boss.</summary>
        public void BeginBattle()
        {
            if (InBattle || IsDefeated) return;
            InBattle = true;
            nextAcidAt = 0f;
            loop = StartCoroutine(Battle(true));
        }

        IEnumerator Battle(bool roar)
        {
            if (roar) yield return Roar(common.phaseChangeTime);
            while (!IsDefeated)
            {
                // Jeda antar serangan (GDD 5.2): mendekati pemain dengan berjalan, atau diam jika sudah dekat.
                CurrentAction = "Idle";
                float until = Time.time + common.Cooldown(Phase);
                while (Time.time < until)
                {
                    FacePlayer();
                    float dist = Mathf.Abs(player.transform.position.x - transform.position.x);
                    bool walk = dist > HalfWidth + data.clawRange * 0.8f && !EdgeAhead();
                    desiredVx = walk ? Facing * data.walkSpeed * Speed : 0f;
                    PlayLoop(walk ? "jalan" : "diam");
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
            float dy = player.transform.position.y - transform.position.y;
            float dist = Mathf.Abs(dx);
            bool late = Phase >= 2;
            float r = Random.value;

            if (Raging && Time.time >= nextAcidAt && r < 0.35f) return AcidRain();
            bool canLeap = Phase >= data.specialFromPhase && lookup.ContainsKey(LeapAnim);
            if (canLeap && dy < 1.5f && dist <= HalfWidth + data.specialRange && Random.value < 0.3f) return LeapSlash();
            if (dy > 1.5f) // pemain di balkon atau platform: gelombang tanah tidak sampai
            {
                if (!late) return r < 0.5f ? JumpSlam() : Charge();
                return dist <= HalfWidth + data.chainRange && r < 0.4f ? Chain() : Spit();
            }
            if (dist <= HalfWidth + data.clawRange)
            {
                if (late && r < 0.25f) return Chain();
                return r < 0.85f ? Claw() : JumpSlam();
            }
            if (dist >= data.farDistance)
            {
                if (late && r < 0.3f) return Spit();
                return r < 0.65f ? Charge() : JumpSlam();
            }
            if (late && r < 0.25f) return Spit();
            if (late && r < 0.45f && dist <= HalfWidth + data.chainRange) return Chain();
            return r < 0.75f ? JumpSlam() : Charge();
        }

        void FacePlayer()
        {
            float dx = player.transform.position.x - transform.position.x;
            if (Mathf.Abs(dx) > 0.1f) Facing = dx > 0f ? 1 : -1;
        }

        // ---------- Tebasan golok beruntun ----------

        IEnumerator Claw()
        {
            int combos = Raging ? data.ragedClawCombos : 1;
            for (int c = 0; c < combos; c++)
            {
                FacePlayer();
                CurrentAction = "ClawTell";
                PlayAnim("cakar", Tell("cakar", 0)); // golok terangkat = tanda serangan
                GameAudio.Play(SfxId.BruteGrowl);
                yield return Wait(c == 0 ? common.Telegraph(Phase) : common.Telegraph(Phase) * 0.5f);
                CurrentAction = "Claw";
                ReleaseHold();
                // Satu pemeriksaan kena per tebasan: hitFrames dan hitBands di scene (v4: dari atas, lalu menyamping).
                int k = 0;
                var reach = new Vector2(-0.5f, 2.8f);
                foreach (var (f, band) in Zones("cakar", (2, reach), (5, reach), (6, reach)))
                {
                    while (frame < f && !animDone) yield return null;
                    var fx = slashCombo != null && slashCombo.Length > 0 ? slashCombo[k++ % slashCombo.Length] : slashVfx;
                    Spawn(fx, Feet + new Vector2(Facing * 1.6f, 1.3f) * spriteScale, Facing);
                    MeleeHit(data.clawRange, band.x * spriteScale, band.y * spriteScale, data.slashDamage);
                }
                yield return WaitAnim();
            }
        }

        bool MeleeHit(float range, float minDy, float maxDy, int damage)
        {
            float dx = (player.transform.position.x - transform.position.x) * Facing;
            float dy = player.transform.position.y - transform.position.y;
            if (dx < -0.3f || dx > HalfWidth + range || dy < minDy || dy > maxDy) return false;
            if (!player.TakeDamage(Dmg(damage), transform.position)) return false;
            GameAudio.Play(SfxId.BruteGrab);
            Spawn(splashVfx, playerCollider.bounds.center, Facing);
            return true;
        }

        // ---------- Terjang ----------

        IEnumerator Charge()
        {
            CurrentAction = "ChargeTell";
            PlayAnim("terjang_siap", Tell("terjang_siap", 1)); // badan merunduk = ancang-ancang
            GameAudio.Play(SfxId.BruteStomp);
            Spawn(dustVfx, Feet + new Vector2(-Facing * 0.6f, 0.1f), Facing);
            yield return Wait(common.Telegraph(Phase));
            CurrentAction = "Charge";
            PlayAnim("terjang_lari");
            GameAudio.Play(SfxId.BruteGrowl);
            IsCharging = true;
            float started = Time.time, dustAt = 0f;
            while (!BlockedAhead() && Time.time - started < 6f)
            {
                desiredVx = Facing * data.chargeSpeed * Speed;
                if (Time.time >= dustAt)
                {
                    Spawn(trailVfx != null ? trailVfx : dustVfx, Feet + new Vector2(-Facing * 0.8f, 0.1f), Facing);
                    dustAt = Time.time + (trailVfx != null ? 0.2f : 0.1f); // jejak debu ronde 3 lebih lebar, jadi lebih jarang
                }
                yield return null;
            }
            IsCharging = false;
            desiredVx = 0f;
            body.linearVelocity = new Vector2(0f, body.linearVelocity.y);

            CurrentAction = "Crash";
            PlayAnim("tabrak");
            GameAudio.Play(SfxId.BruteCrash);
            CameraFollow.Shake(0.18f, 0.35f);
            Spawn(dustVfx, Feet + new Vector2(Facing * (HalfWidth + 0.3f), 0.5f), Facing);
            yield return Wait(0.35f);
            // Pusing setelah menabrak dinding: celah terbaik menyerang (GDD 5.2, Tabel Data 7: 2 detik).
            CurrentAction = "Stunned";
            IsStunned = true;
            PlayAnim("pusing");
            yield return Wait(common.stunTime);
            IsStunned = false;
        }

        bool BlockedAhead()
        {
            float x = transform.position.x + Facing * HalfWidth;
            if (Facing > 0 ? x >= arenaRight - 0.05f : x <= arenaLeft + 0.05f) return true;
            float dist = HalfWidth + 0.15f;
            foreach (float y in new[] { 0.5f, 1.6f })
                if (Solid(Physics2D.Raycast(Feet + new Vector2(0f, y), new Vector2(Facing, 0f), dist, solidMask))) return true;
            return false;
        }

        bool EdgeAhead()
        {
            float x = transform.position.x + Facing * (HalfWidth + 0.2f);
            return Facing > 0 ? x >= arenaRight : x <= arenaLeft;
        }

        static bool Solid(RaycastHit2D hit) => hit.collider != null && !hit.collider.isTrigger && !hit.collider.usedByEffector;

        // ---------- Lompat hantam ----------

        IEnumerator JumpSlam()
        {
            FacePlayer();
            CurrentAction = "JumpTell";
            PlayAnim("lompat_siap");
            GameAudio.Play(SfxId.BruteGrowl);
            yield return Wait(common.Telegraph(Phase));

            CurrentAction = "Jump";
            float x0 = transform.position.x;
            float x1 = Mathf.Clamp(player.transform.position.x, arenaLeft + HalfWidth, arenaRight - HalfWidth);
            float duration = data.jumpTime / Speed;
            PlayAnim("lompat_naik");
            Spawn(dustVfx, Feet + new Vector2(0f, 0.1f), Facing);
            body.bodyType = RigidbodyType2D.Kinematic;
            body.linearVelocity = Vector2.zero;
            bool falling = false;
            for (float t = 0f; t < duration; t += Time.fixedDeltaTime)
            {
                float u = Mathf.Clamp01(t / duration);
                if (u > 0.5f && !falling) { falling = true; PlayAnim("lompat_turun"); }
                body.MovePosition(new Vector2(Mathf.Lerp(x0, x1, u), floorY + 4f * data.jumpHeight * u * (1f - u)));
                yield return new WaitForFixedUpdate();
            }
            body.MovePosition(new Vector2(x1, floorY));
            yield return new WaitForFixedUpdate();
            body.bodyType = RigidbodyType2D.Dynamic;

            CurrentAction = "Slam";
            PlayAnim("hantam");
            SlamImpact();
            yield return WaitAnim();
            yield return Wait(0.3f / Speed);
        }

        void SlamImpact()
        {
            Vector2 point = Feet;
            GameAudio.Play(SfxId.BruteSlam);
            CameraFollow.Shake(0.22f, 0.4f);
            Spawn(dustVfx, point + new Vector2(0.9f * spriteScale, 0.1f), 1);
            Spawn(dustVfx, point + new Vector2(-0.9f * spriteScale, 0.1f), -1);
            var closest = playerCollider.ClosestPoint(point);
            if (Vector2.Distance(closest, point) <= data.slamRadius) player.TakeDamage(Dmg(data.slamDamage), point);
            for (int d = -1; d <= 1; d += 2)
            {
                var w = Instantiate(shockwavePrefab, new Vector3(point.x + d * (HalfWidth + 0.2f), floorY, 0f), Quaternion.identity);
                w.Launch(d, data.waveSpeed, Dmg(data.waveDamage), data.waveHeight);
            }
        }

        // ---------- Lempar racun ----------

        IEnumerator Spit()
        {
            CurrentAction = "SpitTell";
            PlayAnim("ludah", Tell("ludah", 1)); // golok ditarik ke belakang = tanda serangan
            GameAudio.Play(SfxId.BruteGrowl);
            yield return Wait(common.Telegraph(Phase));
            CurrentAction = "Spit";
            ReleaseHold();
            int spitAt = Hits("ludah", 2)[0];
            while (frame < spitAt && !animDone) yield return null;
            FacePlayer();
            int n = data.spitCount[Mathf.Clamp(Phase - 1, 0, data.spitCount.Length - 1)];
            Vector2 mouth = Feet + new Vector2(mouthOffset.x * Facing, mouthOffset.y);
            Vector2 target = (Vector2)player.transform.position + new Vector2(0f, 0.3f);
            float mid = (n - 1) * 0.5f;
            for (int i = 0; i < n; i++)
            {
                var s = Instantiate(spitPrefab, mouth, Quaternion.identity);
                s.Launch(target + new Vector2((i - mid) * 1.3f, 0f), data.spitFlightTime + 0.12f * Mathf.Abs(i - mid),
                    data.spitGravity, Dmg(data.spitDamage), solidMask);
            }
            yield return WaitAnim();
        }

        // ---------- Lempar kait ----------

        IEnumerator Chain()
        {
            FacePlayer();
            CurrentAction = "ChainTell";
            PlayAnim("rantai", Tell("rantai", 0)); // rantai diputar di atas kepala = tanda serangan
            GameAudio.Play(SfxId.BruteGrowl);
            yield return Wait(common.Telegraph(Phase));
            CurrentAction = "Chain";
            ReleaseHold();
            // Bawaan kode untuk sheet lama; sheet v4 memakai hitFrames + hitBands. Paling banyak sekali kena.
            var zones = Zones("rantai", (2, new Vector2(1.2f, 3.4f)), (3, new Vector2(0.3f, 2.2f)), (4, new Vector2(-0.5f, 1.2f)));
            foreach (var (f, band) in zones)
            {
                while (frame < f && !animDone) yield return null;
                if (MeleeHit(data.chainRange, band.x * spriteScale, band.y * spriteScale, data.chainDamage)) break;
            }
            yield return WaitAnim();
        }

        // ---------- Lompat tebas (serangan khusus) ----------

        const string LeapAnim = "lompat_tebas";

        IEnumerator LeapSlash()
        {
            FacePlayer();
            CurrentAction = "SpecialTell";
            int tell = Tell(LeapAnim, 3);
            PlayAnim(LeapAnim, tell); // merunduk, golok ditarik ke belakang = tanda serangan
            GameAudio.Play(SfxId.BruteGrowl);
            yield return Wait(common.Telegraph(Phase));

            CurrentAction = "Special";
            // Setelah mendarat: lurus ke depan sejauh specialRange dari tepi tubuh, setinggi pinggang (bisa dilompati).
            var waist = new Vector2(-0.5f, 1.5f);
            var zones = Zones(LeapAnim, (10, waist), (11, waist), (12, waist));
            int land = zones[0].Item1;
            // Lompat maju sampai pemain specialLandDistance di depan tepi tubuh. Lama di udara = lama frame di udara.
            float x0 = transform.position.x;
            float ahead = (player.transform.position.x - x0) * Facing - HalfWidth - data.specialLandDistance;
            float x1 = Mathf.Clamp(x0 + Facing * Mathf.Clamp(ahead, 0f, data.specialRange), arenaLeft + HalfWidth, arenaRight - HalfWidth);
            float duration = 0f;
            for (int i = tell + 1; i < land; i++) duration += FrameTime(i);
            ReleaseHold();
            Spawn(dustVfx, Feet + new Vector2(0f, 0.1f), Facing);
            body.bodyType = RigidbodyType2D.Kinematic;
            body.linearVelocity = Vector2.zero;
            for (float t = 0f; t < duration; t += Time.fixedDeltaTime)
            {
                float u = Mathf.Clamp01(t / duration);
                body.MovePosition(new Vector2(Mathf.Lerp(x0, x1, u), floorY + 4f * data.specialJumpHeight * u * (1f - u)));
                yield return new WaitForFixedUpdate();
            }
            body.MovePosition(new Vector2(x1, floorY));
            yield return new WaitForFixedUpdate();
            body.bodyType = RigidbodyType2D.Dynamic;

            bool hit = false; // paling banyak sekali kena
            for (int i = 0; i < zones.Length; i++)
            {
                var (f, band) = zones[i];
                while (frame < f && !animDone) yield return null;
                if (i == 0)
                {
                    GameAudio.Play(SfxId.BruteSlam);
                    CameraFollow.Shake(0.2f, 0.5f);
                    Spawn(specialVfx != null ? specialVfx : dustVfx, Feet + new Vector2(Facing * (HalfWidth + data.specialRange), 0f), Facing);
                }
                if (!hit) hit = MeleeHit(data.specialRange, band.x * spriteScale, band.y * spriteScale, data.specialDamage);
            }
            yield return WaitAnim();
        }

        // ---------- Hujan asam (fase 3) ----------

        IEnumerator AcidRain()
        {
            nextAcidAt = Time.time + data.acidCooldown;
            yield return Roar(0.7f);
            CurrentAction = "AcidRain";
            PlayAnim("diam");
            for (int i = 0; i < data.acidDrops && !IsDefeated; i++)
            {
                float x = i % 2 == 0 ? player.transform.position.x + Random.Range(-0.5f, 0.5f) : Random.Range(arenaLeft, arenaRight);
                StartCoroutine(AcidDrop(Mathf.Clamp(x, arenaLeft + 0.5f, arenaRight - 0.5f)));
                yield return Wait(data.acidInterval);
            }
            yield return Wait(0.5f);
        }

        IEnumerator AcidDrop(float x)
        {
            var marker = SpawnVfx(markerVfx, new Vector2(x, floorY + 0.05f), 1);
            yield return Wait(data.acidWarnTime);
            if (marker != null) Destroy(marker.gameObject);
            const float fallSpeed = 16f; // paket: 16 unit/detik
            var drop = Instantiate(acidDropPrefab, new Vector3(x, ceilingY, 0f), Quaternion.identity);
            drop.Launch(new Vector2(x, floorY), (ceilingY - floorY) / fallSpeed, 0f, Dmg(data.acidDamage), solidMask);
        }

        // ---------- Aum, pindah fase, panggil zombie ----------

        IEnumerator Roar(float seconds)
        {
            FacePlayer();
            CurrentAction = "Roar";
            desiredVx = 0f;
            PlayAnim("aum");
            GameAudio.Play(SfxId.BruteRoar);
            CameraFollow.Shake(0.12f, 0.6f);
            Spawn(roarVfx, Feet + new Vector2(Facing * roarOffset.x, roarOffset.y), Facing);
            yield return Wait(seconds);
        }

        IEnumerator PhaseChange(int next)
        {
            IsInvulnerable = true;
            // Terhuyung lalu aum: jumlah lamanya tetap phaseChangeTime.
            float until = Time.time + common.phaseChangeTime;
            CurrentAction = "Hurt";
            PlayAnim("sakit");
            yield return WaitAnim();
            yield return Roar(Mathf.Max(0f, until - Time.time));
            Phase = next;
            if (Raging)
            {
                if (aura != null) aura.enabled = true;
                SummonZombies();
            }
            IsInvulnerable = false;
            loop = StartCoroutine(Battle(false));
        }

        void SummonZombies()
        {
            if (zombiePrefab == null) return;
            for (int i = 0; i < data.summonCount; i++)
            {
                float x = i % 2 == 0 ? arenaLeft + 1.5f : arenaRight - 1.5f;
                var z = Instantiate(zombiePrefab, new Vector3(x, floorY + 0.05f, 0f), Quaternion.identity);
                summoned.Add(z);
                Spawn(dustVfx, new Vector2(x, floorY + 0.1f), 1);
            }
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
            if (body.bodyType != RigidbodyType2D.Dynamic)
            {
                body.bodyType = RigidbodyType2D.Dynamic;
                body.linearVelocity = Vector2.zero;
            }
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
            IsDefeated = true;
            defeatedAt = -1f;
            InBattle = false;
            CurrentAction = "Defeated";
            body.linearVelocity = Vector2.zero;
            contactTrigger.enabled = false;
            if (aura != null) aura.enabled = false;
            PlayAnim("mati");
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
            if (body.bodyType != RigidbodyType2D.Dynamic) return;
            body.linearVelocity = new Vector2(IsDefeated ? 0f : desiredVx, body.linearVelocity.y);
        }

        void Update()
        {
            StepAnim();
            if (IsDefeated)
            {
                // Animasi mati (8 frame) selesai → tubuh memudar lalu hilang dari ruang boss.
                if (!animDone) { if (Time.time >= flashUntil) sprite.color = Color.white; return; } // kilasan terkena tidak menetap
                if (defeatedAt < 0f) defeatedAt = Time.time;
                float k = Mathf.Clamp01((Time.time - defeatedAt) / data.corpseTime);
                sprite.color = new Color(1f, 1f, 1f, 1f - k);
                if (k >= 1f && visual.gameObject.activeSelf)
                {
                    visual.gameObject.SetActive(false);
                    bodyCollider.enabled = false;
                    body.simulated = false;
                }
                return;
            }

            Vector3 s = visual.localScale;
            s.x = Mathf.Abs(s.x) * Facing;
            visual.localScale = s;

            if (aura != null && aura.enabled && auraFrames != null && auraFrames.Length > 0)
                aura.sprite = auraFrames[Mathf.FloorToInt(Time.time * 8f) % auraFrames.Length];

            // Mengamuk: berdenyut kehijauan. Pusing: kebiruan. Kebal: berkedip. Terkena: kilasan merah.
            Color c = Color.white;
            if (Raging) c = Color.Lerp(Color.white, rageTint, 0.5f + 0.5f * Mathf.Sin(Time.time * 6f));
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
            frameStart = Time.time;
            animDone = false;
            sprite.sprite = a.frames[0];
        }

        // Tanda selesai: lepas frame yang ditahan dan lanjut ke frame berikutnya.
        void ReleaseHold()
        {
            if (holdFrame > frame) frame = holdFrame; // tanda yang berulang bisa sedang di frame sebelum holdFrame
            holdFrame = -1;
            frameStart = Time.time;
            if (anim != null && frame + 1 < anim.frames.Length) { frame++; sprite.sprite = anim.frames[frame]; }
        }

        void StepAnim()
        {
            if (anim == null || anim.frames.Length == 0) return;
            float dur = FrameTime(frame);
            if (holdFrame >= 0 && frame >= holdFrame)
            {
                frame = holdFrame;
                if (anim.tellLoopFrom > 0 && anim.tellLoopFrom < holdFrame && Time.time - frameStart >= dur) { frameStart += dur; frame = anim.tellLoopFrom; }
                sprite.sprite = anim.frames[frame];
                return;
            }
            if (Time.time - frameStart >= dur)
            {
                frameStart += dur;
                if (frame + 1 < anim.frames.Length) frame++;
                else if (anim.loop) frame = 0;
                else animDone = true;
                sprite.sprite = anim.frames[frame];
            }
        }

        // Lama frame ke-i animasi sekarang: frameMs jika diisi, selain itu fps. Fase 3 lebih cepat.
        float FrameTime(int i) =>
            (anim.frameMs != null && i < anim.frameMs.Length && anim.frameMs[i] > 0f ? anim.frameMs[i] / 1000f : 1f / anim.fps) / Speed;

        int Tell(string name, int fallback) => lookup.TryGetValue(name, out var a) && a.tellFrame >= 0 ? a.tellFrame : fallback;

        int[] Hits(string name, params int[] fallback) =>
            lookup.TryGetValue(name, out var a) && a.hitFrames != null && a.hitFrames.Length > 0 ? a.hitFrames : fallback;

        // Frame kena + rentang tinggi: dari hitFrames/hitBands animasi jika diisi, selain itu bawaan kode.
        (int, Vector2)[] Zones(string name, params (int, Vector2)[] fallback)
        {
            if (!lookup.TryGetValue(name, out var a) || a.hitFrames == null || a.hitFrames.Length == 0) return fallback;
            var zones = new (int, Vector2)[a.hitFrames.Length];
            for (int i = 0; i < zones.Length; i++)
            {
                Vector2 band = a.hitBands != null && a.hitBands.Length > 0
                    ? a.hitBands[Mathf.Min(i, a.hitBands.Length - 1)] : fallback[Mathf.Min(i, fallback.Length - 1)].Item2;
                zones[i] = (a.hitFrames[i], band);
            }
            return zones;
        }

        IEnumerator WaitAnim() { while (!animDone) yield return null; }
        IEnumerator Wait(float seconds) { float end = Time.time + seconds; while (Time.time < end) yield return null; }

        static void Spawn(BossVfx prefab, Vector2 at, int facing) => SpawnVfx(prefab, at, facing);

        static BossVfx SpawnVfx(BossVfx prefab, Vector2 at, int facing)
        {
            if (prefab == null) return null;
            var v = Instantiate(prefab, at, Quaternion.identity);
            var sc = v.transform.localScale; sc.x = Mathf.Abs(sc.x) * facing; v.transform.localScale = sc;
            return v;
        }

        // ---------- Respawn ----------

        public void SaveState() { }

        public void RestoreState()
        {
            if (IsDefeated) return; // boss yang sudah kalah tetap kalah
            Interrupt();
            foreach (var z in summoned) if (z != null) Destroy(z);
            summoned.Clear();
            InBattle = false;
            IsInvulnerable = false;
            HP = data.maxHP;
            Phase = 1;
            if (aura != null) aura.enabled = false;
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
            Gizmos.DrawWireSphere(transform.position, data.slamRadius);
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(new Vector3(arenaLeft, transform.position.y), new Vector3(arenaRight, transform.position.y));
        }
    }
}
