using System.Collections.Generic;
using LastResistance.Core;
using LastResistance.Level;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastResistance.Player
{
    /// <summary>
    /// Jalan kiri/kanan dan lompat (GDD 4.1): tinggi lompat bergantung lama Spasi ditahan,
    /// dengan coyote time dan jump buffer. Semua angka dari PlayerData (Tabel Data 1, GDD 9.1).
    /// Memanjat tangga (revisi 13 Desember 2026): di depan <see cref="Ladder"/>, W naik dan S turun tanpa gravitasi;
    /// platform satu arah di jalur tangga dilewati. Spasi melompat dari tangga. Di puncak, pemain berdiri di pijakan atasnya.
    /// Revisi 25 Desember 2026 (gerak lebih halus): percepatan dan pengereman singkat, tangga miring (<see cref="StairSlope"/>)
    /// dijalani tepat di garisnya mulai dari lantai, dan badan bergeser halus ke tengah tangga. Selama di tangga posisi diatur
    /// lewat kecepatan (bukan dipindah langsung), jadi interpolasi Rigidbody2D tetap bekerja.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] PlayerData data;

        [Tooltip("Layer yang dianggap tanah/platform")]
        [SerializeField] LayerMask groundMask;

        Rigidbody2D body;
        Collider2D bodyCollider;
        float standHeight;     // jarak tengah badan ke lantai saat berdiri
        float normalBodyWidth; // lebar badan sebelum dirampingkan untuk memanjat (0 = tidak sedang dirampingkan)
        InputAction moveAction;
        InputAction jumpAction;
        InputAction climbAction;
        ContactFilter2D groundFilter;
        readonly List<Collider2D> ignored = new List<Collider2D>(); // pijakan yang dilewati selama di tangga
        readonly ContactPoint2D[] contacts = new ContactPoint2D[8];

        float lastGroundedTime = float.NegativeInfinity;
        float lastJumpPressedTime = float.NegativeInfinity;
        bool isJumping;
        bool movementLocked;
        float knockbackUntil = float.NegativeInfinity;
        float knockbackVelocityX;
        bool wasKnockedBack;
        float carriedX; // kecepatan dari platform bergerak pada langkah sebelumnya
        bool wasGrounded = true;
        float airborneSince;
        float nextStepTime;

        public PlayerData Data => data;
        public bool IsGrounded { get; private set; }
        /// <summary>Di tanah, atau baru lepas beberapa milidetik tanpa melompat (sambungan lantai, turun dari tangga). Untuk animasi,
        /// supaya pose jatuh tidak berkedip.</summary>
        public bool OnFloor => IsGrounded || (!isJumping && Time.time - lastGroundedTime < 0.06f);
        /// <summary>Waktu pendaratan terakhir setelah melompat atau jatuh, untuk pose mendarat.</summary>
        public float LandedAt { get; private set; } = float.NegativeInfinity;
        /// <summary>Sedang memakai medkit: kecepatan gerak memakai PlayerData.medkitMoveSpeed (Tabel Data 1).</summary>
        public bool SlowedByMedkit { get; set; }
        public Vector2 Velocity => body.linearVelocity;
        /// <summary>Kecepatan langkah kaki, tile/detik (di tangga miring dihitung sepanjang tangga, tanpa gerak platform).</summary>
        public float StrideSpeed => OnStairs ? stairSpeed : body.linearVelocity.x - carriedX;
        public bool IsClimbing => ladder != null;
        public bool OnStairs => stairs != null;
        /// <summary>Arah panjat saat ini (1 naik, −1 turun, 0 diam di tangga), untuk animasi.</summary>
        public float ClimbDirection { get; private set; }
        /// <summary>Bagian putaran animasi panjat (0..1): telapak kaki tepat di anak tangga, yang berjarak setengah tile dari dasar tangga.</summary>
        public float ClimbPhase => ladder != null ? Mathf.Repeat(Feet - ladder.Bottom + 0.125f, 1f) : 0f;
        /// <summary>Tinggi telapak kaki (dunia).</summary>
        public float Feet => body.position.y - standHeight;

        void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            bodyCollider = GetComponent<Collider2D>();
            moveAction = InputSystem.actions.FindAction("Gameplay/Move", true);
            jumpAction = InputSystem.actions.FindAction("Gameplay/Jump", true);
            climbAction = InputSystem.actions.FindAction("Gameplay/Climb", false);
            standHeight = bodyCollider is BoxCollider2D box
                ? box.size.y * 0.5f - box.offset.y + box.edgeRadius + Physics2D.defaultContactOffset
                : bodyCollider.bounds.extents.y + Physics2D.defaultContactOffset;

            // Hanya permukaan yang menghadap ke atas yang dihitung sebagai tanah (bukan dinding atau langit-langit).
            groundFilter = new ContactFilter2D { useLayerMask = true, layerMask = groundMask, useNormalAngle = true, minNormalAngle = 40f, maxNormalAngle = 140f };
            ApplyGravity();
        }

        void OnValidate()
        {
            if (data != null && body != null) ApplyGravity();
        }

        void ApplyGravity()
        {
            // Gravitasi lompat diturunkan dari GDD 9.1 (lihat PlayerData.JumpGravity).
            body.gravityScale = data.JumpGravity / Mathf.Abs(Physics2D.gravity.y);
        }

        void Update()
        {
            // Spasi juga melewati tutorial awal: penekanan yang menutup tutorial tidak dihitung lompat (revisi 14 Desember 2026).
            if (!movementLocked && jumpAction.WasPressedThisFrame() && !LastResistance.UI.TutorialHint.ConsumesJump)
                lastJumpPressedTime = Time.time;
        }

        void FixedUpdate()
        {
            float now = Time.time, dt = Time.fixedDeltaTime;
            bool knockedBack = now < knockbackUntil;
            Vector2 v = body.linearVelocity;

            IsGrounded = OnStairs || steppingOff || bodyCollider.IsTouching(groundFilter);
            if (IsGrounded && (v.y <= 0.01f || !isJumping)) // berjalan naik tangga miring: v.y > 0 tetapi tetap di tanah
            {
                lastGroundedTime = now;
                isJumping = false;
            }

            // Suara mendarat (GDD 8.3); lompatan/jatuh sangat singkat tidak berbunyi.
            if (!IsGrounded && wasGrounded) airborneSince = now;
            if (IsGrounded && !wasGrounded && now - airborneSince > 0.15f)
            {
                LandedAt = now;
                GameAudio.Play(SfxId.PlayerLand);
                nextStepTime = now + 0.22f;
            }
            wasGrounded = IsGrounded;

            float climb = climbAction == null || movementLocked || knockedBack ? 0f : Mathf.Round(climbAction.ReadValue<float>());
            float move = movementLocked || knockedBack ? 0f : moveAction.ReadValue<float>();

            if (steppingOff && StepOff(now, dt, knockedBack)) return;
            if (!IsClimbing && !OnStairs && climb != 0f) TryStartClimb(climb);
            if (IsClimbing && ClimbStep(climb, move, now, dt)) return;
            if (!OnStairs && !knockedBack) TryBoardStairs(move, climb, body.linearVelocity, dt);
            if (OnStairs && StairsStep(move, climb, now, dt, knockedBack)) return;
            v = body.linearVelocity;

            // Berdiri di platform bergerak: ikut terbawa (GDD 5.3).
            var platform = isJumping ? null : GroundPlatform();
            float carry = platform != null ? platform.Velocity.x : 0f;
            if (platform != null && platform.Velocity.y < 0f && v.y <= 0f) v.y = platform.Velocity.y;

            if (knockedBack) v.x = knockbackVelocityX + carry;
            else
            {
                if (wasKnockedBack) v.x = carriedX; // selesai terdorong: jarak dorongan tetap persis PlayerData.knockbackDistance
                v.x = Approach(v.x - carriedX, move * MaxSpeed, dt) + carry;
            }
            wasKnockedBack = knockedBack;
            carriedX = carry;

            bool buffered = now - lastJumpPressedTime <= data.jumpBufferTime;
            bool canJump = now - lastGroundedTime <= data.coyoteTime && !isJumping;
            if (buffered && canJump)
            {
                v.y = data.JumpVelocityForHeight(data.maxJumpHeight, dt);
                isJumping = true;
                lastJumpPressedTime = float.NegativeInfinity;
                lastGroundedTime = float.NegativeInfinity;
                GameAudio.Play(SfxId.PlayerJump);
            }

            // Lompatan pendek: jika Spasi tidak ditahan saat naik, sisa naiknya dibatasi agar total ≥ tinggi minimum.
            if (isJumping && !jumpAction.IsPressed())
            {
                float cutVelocity = data.JumpVelocityForHeight(data.minJumpHeight, dt);
                if (v.y > cutVelocity) v.y = cutVelocity;
            }

            body.linearVelocity = v;
            StepSound(now, IsGrounded && !isJumping ? Mathf.Abs(v.x - carry) : 0f);
        }

        float MaxSpeed => SlowedByMedkit ? data.medkitMoveSpeed : data.moveSpeed;

        /// <summary>Kecepatan mendatar mendekati <paramref name="target"/> dengan percepatan atau pengereman dari PlayerData.</summary>
        float Approach(float current, float target, float dt)
        {
            bool braking = target * current < 0f || Mathf.Abs(target) < Mathf.Abs(current);
            float time = !IsGrounded ? data.airAccelTime : braking ? data.groundDecelTime : data.groundAccelTime;
            return time <= 0f ? target : Mathf.MoveTowards(current, target, data.moveSpeed / time * dt);
        }

        // Suara langkah lari pemain berirama saat berlari di tanah.
        void StepSound(float now, float speed)
        {
            if (speed > 0.5f)
            {
                if (now < nextStepTime) return;
                GameAudio.Play(SfxId.PlayerStep);
                nextStepTime = now + (SlowedByMedkit ? 0.36f : 0.25f);
            }
            else if (nextStepTime > now + 0.08f) nextStepTime = now + 0.08f;
        }

        // ---------- Tangga miring ----------

        StairSlope stairs;
        float stairSpeed; // kecepatan sepanjang tangga, > 0 ke kanan

        /// <summary>Mulai berjalan di tangga miring: W di kaki tangga, S atau berjalan melewati ujung atasnya, atau jatuh ke atasnya.
        /// Tanpa W, pemain di lantai bawah lewat di depan tangga.</summary>
        void TryBoardStairs(float move, float climb, Vector2 v, float dt)
        {
            float x = body.position.x, feet = Feet;
            foreach (var s in StairSlope.All)
            {
                float along = s.Along(x), line = s.SurfaceY(x), way = move * s.Direction; // way > 0 = berjalan ke arah naik
                if (IsGrounded && !isJumping)
                {
                    bool fromFloor = Mathf.Abs(feet - s.Foot.y) < 0.3f && along >= -data.stairMountReach && line - s.Foot.y <= data.stairStepUp
                                     && (climb > 0f && way >= 0f || s.AutoBoard && way > 0f && along > -0.2f);
                    bool fromTop = Mathf.Abs(feet - s.Top.y) < 0.3f && along >= s.Run - 0.5f
                                   && (way < 0f && along <= s.Run + 0.15f || climb < 0f && way <= 0f && along <= s.Run + data.stairMountReach);
                    if (!fromFloor && !fromTop) continue;
                }
                else
                {
                    // Jatuh melewati garis tangga dari atas pada langkah ini.
                    if (v.y > 0f || along < 0f || along > s.Run || line - s.Foot.y < data.stairStepUp) continue;
                    float nextFeet = feet + (v.y - data.JumpGravity * dt) * dt;
                    if (feet < line - 0.05f || nextFeet > s.SurfaceY(x + v.x * dt)) continue;
                }
                stairs = s;
                stairSpeed = v.x;
                isJumping = false;
                IsGrounded = true;
                body.gravityScale = 0f;
                // Lantai atas tidak menahan badan saat Rex naik dari bawahnya.
                IgnorePlatforms(new Vector2(s.Top.x + s.Direction * 0.6f, s.Top.y - 0.3f), new Vector2(1.4f, 0.5f), false);
                s.SetRider(true);
                return;
            }
        }

        /// <summary>Satu langkah di tangga miring: badan digerakkan tepat ke garis tangga. False = sudah turun dari tangga (di salah
        /// satu ujungnya, atau melompat) dan gerak biasa berlanjut.</summary>
        bool StairsStep(float move, float climb, float now, float dt, bool knockedBack)
        {
            var s = stairs;
            float x = body.position.x, along = s.Along(x);
            float wish = Mathf.Abs(move) > 0.01f ? move : climb * s.Direction, way = wish * s.Direction;
            bool jump = !knockedBack && now - lastJumpPressedTime <= data.jumpBufferTime;
            if (jump || along <= 0.001f && way <= 0f || along >= s.Run - 0.001f && way >= 0f)
            {
                LeaveStairs();
                body.linearVelocity = new Vector2(stairSpeed, 0f);
                return false;
            }

            stairSpeed = knockedBack ? knockbackVelocityX : wasKnockedBack ? 0f : Approach(stairSpeed, wish * MaxSpeed, dt);
            wasKnockedBack = knockedBack;
            float nextX = x + stairSpeed * (along > 0f && along < s.Run ? s.Cos : 1f) * dt;
            float lift = s.SurfaceY(nextX) + standHeight - body.position.y;
            // Baru naik dari lantai di dalam tangga: badan diangkat halus, tidak dipindah langsung.
            float maxLift = Mathf.Max(data.stairLiftSpeed, Mathf.Abs(stairSpeed) * 1.5f) * dt;
            body.linearVelocity = new Vector2(nextX - x, Mathf.Clamp(lift, -maxLift, maxLift)) / dt;
            StepSound(now, Mathf.Abs(stairSpeed));
            return true;
        }

        void LeaveStairs()
        {
            if (stairs == null) return;
            stairs.SetRider(false);
            stairs = null;
            ApplyGravity();
            RestorePlatforms();
        }

        // ---------- Memanjat tangga ----------

        Ladder ladder;
        float climbTop;    // tinggi pijakan di puncak tangga
        float climbExitX;  // tempat berdiri di pijakan itu
        bool steppingOff;  // melangkah dari puncak tangga ke pijakannya
        float stepOffUntil;

        void TryStartClimb(float dir)
        {
            var l = Ladder.Find(new Vector2(body.position.x, Feet), data.ladderReach, groundMask);
            if (l == null) return;
            l.Landing(groundMask, out climbTop, out climbExitX);
            if (dir > 0f && Feet >= climbTop - 0.05f) return; // sudah di puncak
            if (dir < 0f && Feet <= l.Bottom + 0.05f) return; // sudah di dasar
            ladder = l;
            isJumping = false;
            steppingOff = false;
            body.gravityScale = 0f;
            // Badan dirampingkan selama memanjat agar bisa lewat lubang lantai selebar 1 tile (14 Desember 2026).
            if (bodyCollider is BoxCollider2D box && box.size.x > data.climbBodyWidth)
            {
                normalBodyWidth = box.size.x;
                box.size = new Vector2(data.climbBodyWidth, box.size.y);
            }
            // Platform satu arah di sepanjang tangga (termasuk pijakan puncak) dilewati selama memanjat.
            var b = l.Bounds;
            IgnorePlatforms(new Vector2(b.center.x, b.center.y + 0.5f), new Vector2(b.size.x + 0.5f, b.size.y + 1.5f), true);
        }

        /// <summary>Satu langkah di tangga. False = sudah lepas dari tangga dan gerak biasa berlanjut.</summary>
        bool ClimbStep(float climb, float move, float now, float dt)
        {
            // Lompat dari tangga.
            if (now - lastJumpPressedTime <= data.jumpBufferTime)
            {
                StopClimb();
                body.linearVelocity = new Vector2(move * data.moveSpeed, data.JumpVelocityForHeight(data.maxJumpHeight, dt));
                isJumping = true;
                lastJumpPressedTime = float.NegativeInfinity;
                GameAudio.Play(SfxId.PlayerJump);
                return true;
            }
            var l = ladder;
            float feet = Feet;
            if (climb > 0f && l.TopExit != null && feet >= l.TopExitFeet)
            {
                StopClimb();
                body.linearVelocity = Vector2.zero;
                l.TopExit.Interact(gameObject);
                return true;
            }
            if (climb >= 0f && feet >= climbTop - 0.01f)
            {
                // Sampai di puncak: melangkah ke pijakannya.
                StopClimb();
                body.linearVelocity = Vector2.zero;
                lastGroundedTime = now;
                steppingOff = Mathf.Abs(climbExitX - body.position.x) > 0.05f;
                stepOffUntil = now + 0.5f;
                return steppingOff && StepOff(now, dt, false);
            }
            if (climb <= 0f && feet <= l.Bottom + 0.01f) { LetGo(now); return false; } // sampai di lantai

            float vy = climb * data.climbSpeed;
            if (Mathf.Abs(move) > 0.01f && SideFloor(feet, vy * dt, out float floor))
            {
                // A/D di dekat pijakan samping: naik atau turun sampai sejajar, lalu melangkah ke sana.
                if (Mathf.Abs(floor - feet) <= 0.01f) { LetGo(now); return false; }
                vy = Mathf.Clamp((floor - feet) / dt, -data.climbSpeed, data.climbSpeed);
            }
            else if (vy > 0f) vy = Mathf.Min(vy, (climbTop - feet) / dt);
            else if (vy < 0f)
            {
                vy = Mathf.Max(vy, (l.Bottom - feet) / dt);
                if (Mathf.Abs(l.CenterX - body.position.x) > 0.3f && feet > climbTop - 0.1f) vy = 0f; // dari pijakan samping: ke tangga dulu
            }

            ClimbDirection = Mathf.Abs(vy) < 0.01f ? 0f : Mathf.Sign(vy);
            float vx = Mathf.Clamp((l.CenterX - body.position.x) / dt, -data.ladderAlignSpeed, data.ladderAlignSpeed);
            body.linearVelocity = new Vector2(vx, vy);
            return true;
        }

        void LetGo(float now)
        {
            StopClimb();
            body.linearVelocity = Vector2.zero;
            lastGroundedTime = now;
        }

        /// <summary>Pijakan terdekat yang bisa dituju dari tangga dengan A/D: dasar tangga, puncaknya, atau lantai yang dilewati tangga.
        /// Sambil memanjat (<paramref name="step"/> bukan 0) hanya pijakan yang dilewati kaki pada langkah ini.</summary>
        bool SideFloor(float feet, float step, out float floor)
        {
            float best = float.MaxValue, found = 0f, x = body.position.x;
            void Consider(float y)
            {
                float gap = y - feet;
                if (step != 0f && (gap * step < 0f || Mathf.Abs(gap) > Mathf.Abs(step))) return;
                if (Mathf.Abs(gap) > data.ladderSideReach || Mathf.Abs(gap) >= best) return;
                best = Mathf.Abs(gap);
                found = y;
            }
            Consider(ladder.Bottom);
            Consider(climbTop);
            foreach (var c in ignored)
            {
                if (c == null) continue;
                var b = c.bounds;
                if (x > b.min.x - 0.3f && x < b.max.x + 0.3f) Consider(b.max.y);
            }
            floor = found;
            return best < float.MaxValue;
        }

        /// <summary>Melangkah dari puncak tangga sampai kedua kaki di atas pijakan. False = selesai.</summary>
        bool StepOff(float now, float dt, bool knockedBack)
        {
            float d = climbExitX - body.position.x;
            if (knockedBack || movementLocked || now > stepOffUntil || Mathf.Abs(d) < 0.03f)
            {
                steppingOff = false;
                ApplyGravity();
                body.linearVelocity = Vector2.zero;
                return false;
            }
            body.gravityScale = 0f;
            body.linearVelocity = new Vector2(Mathf.Clamp(d / dt, -data.ladderAlignSpeed, data.ladderAlignSpeed), 0f);
            return true;
        }

        void StopClimb()
        {
            if (steppingOff) { steppingOff = false; ApplyGravity(); }
            if (ladder == null) return;
            ladder = null;
            ClimbDirection = 0f;
            ApplyGravity();
            if (normalBodyWidth > 0f && bodyCollider is BoxCollider2D box)
            {
                box.size = new Vector2(normalBodyWidth, box.size.y);
                normalBodyWidth = 0f;
            }
            RestorePlatforms();
        }

        /// <summary>Tangga yang bisa dipakai dari tempat berdiri sekarang, untuk penanda tombol (GDD 6.5): x tengahnya, dan true = naik (W)
        /// atau false = turun (S). Tangga miring hanya ditandai di kakinya, karena dari atas cukup berjalan.</summary>
        public bool CanUseLadder(out float x, out bool up)
        {
            x = 0f;
            up = true;
            if (movementLocked || IsClimbing || OnStairs || steppingOff || !IsGrounded) return false;
            Vector2 feet = new Vector2(body.position.x, Feet);
            var l = Ladder.Find(feet, data.ladderReach, groundMask);
            if (l != null)
            {
                l.Landing(groundMask, out float top, out _);
                x = l.CenterX;
                up = feet.y < top - 0.05f;
                if (up || feet.y > l.Bottom + 0.05f) return true;
            }
            foreach (var s in StairSlope.All)
            {
                if (s.AutoBoard || Mathf.Abs(feet.y - s.Foot.y) > 0.3f || s.Along(feet.x) < -data.stairMountReach) continue;
                if (s.SurfaceY(feet.x) - s.Foot.y > data.stairStepUp) continue;
                x = s.Foot.x;
                up = true;
                return true;
            }
            return false;
        }

        // ---------- Pijakan yang dilewati ----------

        void IgnorePlatforms(Vector2 center, Vector2 size, bool oneWayOnly)
        {
            RestorePlatforms();
            foreach (var c in Physics2D.OverlapBoxAll(center, size, 0f, groundMask))
            {
                if (oneWayOnly && (!c.usedByEffector || c.GetComponent<PlatformEffector2D>() == null)) continue;
                Physics2D.IgnoreCollision(bodyCollider, c, true);
                ignored.Add(c);
            }
        }

        void RestorePlatforms()
        {
            foreach (var c in ignored) if (c != null) Physics2D.IgnoreCollision(bodyCollider, c, false);
            ignored.Clear();
        }

        // Platform bergerak yang sedang dipijak (kontak dengan normal ke atas), atau null.
        MovingPlatform GroundPlatform()
        {
            if (!IsGrounded) return null;
            int n = bodyCollider.GetContacts(groundFilter, contacts);
            for (int i = 0; i < n; i++)
            {
                var mp = contacts[i].collider.GetComponentInParent<MovingPlatform>();
                if (mp != null) return mp;
            }
            return null;
        }

        // ---------- Dipakai sistem lain ----------

        /// <summary>Terdorong sejauh PlayerData.knockbackDistance ke arah <paramref name="direction"/> (−1 kiri, 1 kanan). Di tangga
        /// miring, dorongannya mengikuti tangga.</summary>
        public void ApplyKnockback(float direction)
        {
            StopClimb(); // terkena serangan: lepas dari tangga
            knockbackVelocityX = Mathf.Sign(direction) * data.knockbackDistance / data.knockbackDuration;
            knockbackUntil = Time.time + data.knockbackDuration;
        }

        /// <summary>Terseret mendatar dengan kecepatan <paramref name="velocityX"/> selama <paramref name="duration"/> detik, 0 = tertahan
        /// di tempat (kait Sang Jagal, 24 Desember 2026). Tombol gerak dan lompat diabaikan selama itu.</summary>
        public void ApplyPull(float velocityX, float duration)
        {
            StopClimb();
            lastJumpPressedTime = float.NegativeInfinity;
            knockbackVelocityX = velocityX;
            knockbackUntil = Time.time + duration;
        }

        /// <summary>Pindah langsung ke posisi (tengah badan) dan hentikan semua gerak, misalnya saat respawn.</summary>
        public void Teleport(Vector2 position)
        {
            StopClimb();
            LeaveStairs();
            body.position = position;
            transform.position = position;
            body.linearVelocity = Vector2.zero;
            isJumping = false;
            wasKnockedBack = false;
            carriedX = 0f;
            knockbackUntil = float.NegativeInfinity;
            lastJumpPressedTime = float.NegativeInfinity;
            lastGroundedTime = float.NegativeInfinity;
        }

        /// <summary>Menghentikan input gerak (dipakai sistem lain, misalnya saat mati atau respawn).</summary>
        public void SetMovementLocked(bool locked)
        {
            movementLocked = locked;
            if (locked) { lastJumpPressedTime = float.NegativeInfinity; StopClimb(); }
        }
    }
}
