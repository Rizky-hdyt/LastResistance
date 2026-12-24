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
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] PlayerData data;

        [Tooltip("Layer yang dianggap tanah/platform")]
        [SerializeField] LayerMask groundMask;

        Rigidbody2D body;
        Collider2D bodyCollider;
        float normalBodyWidth; // lebar badan sebelum dirampingkan untuk memanjat (0 = tidak sedang dirampingkan)
        InputAction moveAction;
        InputAction jumpAction;
        InputAction climbAction;
        ContactFilter2D groundFilter;
        Ladder ladder;
        readonly List<Collider2D> ignoredWhileClimbing = new List<Collider2D>();

        float lastGroundedTime = float.NegativeInfinity;
        float lastJumpPressedTime = float.NegativeInfinity;
        bool isJumping;
        bool movementLocked;
        float knockbackUntil = float.NegativeInfinity;
        float knockbackVelocityX;
        bool wasGrounded = true;
        float airborneSince;

        public PlayerData Data => data;
        public bool IsGrounded { get; private set; }
        /// <summary>Sedang memakai medkit: kecepatan gerak memakai PlayerData.medkitMoveSpeed (Tabel Data 1).</summary>
        public bool SlowedByMedkit { get; set; }
        public Vector2 Velocity => body.linearVelocity;
        public bool IsClimbing => ladder != null;
        /// <summary>Arah panjat saat ini (1 naik, −1 turun, 0 diam di tangga), untuk animasi.</summary>
        public float ClimbDirection { get; private set; }

        void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            bodyCollider = GetComponent<Collider2D>();
            moveAction = InputSystem.actions.FindAction("Gameplay/Move", true);
            jumpAction = InputSystem.actions.FindAction("Gameplay/Jump", true);
            climbAction = InputSystem.actions.FindAction("Gameplay/Climb", false);
            visual = transform.Find("Visual");
            if (visual != null) visualBaseY = visual.localPosition.y;

            // Hanya permukaan yang menghadap ke atas yang dihitung sebagai tanah (bukan dinding atau langit-langit). Batas 40–140°
            // agar lereng tangga miring 45° (14 Desember 2026) tetap dihitung tanah.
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
            // Di lereng badan kotak bertumpu di sudut atas lereng, jadi kaki tampak melayang setengah lebar badan × kemiringan.
            // Gambar diturunkan sebanyak itu (halus, agar tidak melompat saat masuk/keluar lereng).
            if (visual != null)
            {
                var lp = visual.localPosition;
                lp.y = Mathf.MoveTowards(lp.y, visualBaseY - slopeHover, 4f * Time.deltaTime);
                visual.localPosition = lp;
            }
            // Spasi juga melewati tutorial awal: penekanan yang menutup tutorial tidak dihitung lompat (revisi 14 Desember 2026).
            if (!movementLocked && jumpAction.WasPressedThisFrame() && !LastResistance.UI.TutorialHint.ConsumesJump)
                lastJumpPressedTime = Time.time;
        }

        void FixedUpdate()
        {
            float now = Time.time;
            Vector2 v = body.linearVelocity;

            IsGrounded = bodyCollider.IsTouching(groundFilter);
            if (IsGrounded && (v.y <= 0.01f || !isJumping)) // berjalan naik lereng: v.y > 0 tetapi tetap di tanah
            {
                lastGroundedTime = now;
                isJumping = false;
            }

            // Suara mendarat (GDD 8.3); lompatan/jatuh sangat singkat tidak berbunyi.
            if (!IsGrounded && wasGrounded) airborneSince = now;
            if (IsGrounded && !wasGrounded && now - airborneSince > 0.15f)
            {
                GameAudio.Play(SfxId.PlayerLand);
                nextStepTime = now + 0.22f;
            }
            wasGrounded = IsGrounded;

            bool knockedBack = now < knockbackUntil;
            float climb = climbAction == null || movementLocked || knockedBack ? 0f : Mathf.Round(climbAction.ReadValue<float>());
            if (!IsClimbing && climb != 0f) TryStartClimb(climb);
            if (!IsClimbing && climb > 0f) TryMountStairs();
            if (IsClimbing) { ClimbStep(climb, now); return; }

            float move = movementLocked || knockedBack ? 0f : moveAction.ReadValue<float>();
            v.x = knockedBack ? knockbackVelocityX : move * (SlowedByMedkit ? data.medkitMoveSpeed : data.moveSpeed);

            // Berdiri di platform bergerak: ikut terbawa (GDD 5.3).
            var platform = GroundPlatform();
            if (platform != null && !isJumping)
            {
                v.x += platform.Velocity.x;
                if (platform.Velocity.y < 0f && v.y <= 0f) v.y = platform.Velocity.y;
            }

            // Lereng tangga miring: gerak mengikuti permukaan (tidak melayang saat turun), diam tidak meluncur.
            slopeHover = 0f;
            if (IsGrounded && !isJumping && !knockedBack && platform == null && SlopeNormal(out var n))
            {
                slopeHover = bodyCollider.bounds.extents.x * Mathf.Abs(n.x / n.y);
                if (Mathf.Abs(v.x) < 0.01f)
                {
                    v = Vector2.zero;
                    if (!slopeHold) { body.gravityScale = 0f; slopeHold = true; }
                }
                else
                {
                    if (slopeHold) { ApplyGravity(); slopeHold = false; }
                    v.x *= n.y;                  // kecepatan sepanjang lereng = kecepatan gerak biasa
                    v.y = -v.x * n.x / n.y;
                }
            }
            else if (slopeHold) { ApplyGravity(); slopeHold = false; }

            bool buffered = now - lastJumpPressedTime <= data.jumpBufferTime;
            bool canJump = now - lastGroundedTime <= data.coyoteTime && !isJumping;
            if (buffered && canJump)
            {
                if (slopeHold) { ApplyGravity(); slopeHold = false; }
                v.y = data.JumpVelocityForHeight(data.maxJumpHeight, Time.fixedDeltaTime);
                isJumping = true;
                lastJumpPressedTime = float.NegativeInfinity;
                lastGroundedTime = float.NegativeInfinity;
                GameAudio.Play(SfxId.PlayerJump);
            }

            // Lompatan pendek: jika Spasi tidak ditahan saat naik, sisa naiknya dibatasi agar total ≥ tinggi minimum.
            if (isJumping && !jumpAction.IsPressed())
            {
                float cutVelocity = data.JumpVelocityForHeight(data.minJumpHeight, Time.fixedDeltaTime);
                if (v.y > cutVelocity) v.y = cutVelocity;
            }

            body.linearVelocity = v;

            // Suara langkah lari pemain berirama saat berlari di tanah.
            if (IsGrounded && !isJumping && Mathf.Abs(v.x) > 0.5f)
            {
                if (now >= nextStepTime)
                {
                    GameAudio.Play(SfxId.PlayerStep);
                    nextStepTime = now + (SlowedByMedkit ? 0.36f : 0.25f);
                }
            }
            else if (nextStepTime > now + 0.08f)
            {
                nextStepTime = now + 0.08f;
            }
        }

        float nextStepTime;

        // ---------- Tangga miring ----------

        bool slopeHold; // diam di lereng: gravitasi dimatikan agar tidak meluncur
        float slopeHover; // jarak kaki gambar di atas garis lereng saat berdiri di lereng
        Transform visual;
        float visualBaseY;

        /// <summary>Normal permukaan lereng yang diinjak (bukan lantai datar). Di ujung lereng yang menyentuh lantai datar juga,
        /// dianggap datar.</summary>
        bool SlopeNormal(out Vector2 normal)
        {
            normal = Vector2.up;
            int count = bodyCollider.GetContacts(groundFilter, contacts);
            bool found = false; float best = 0.2f;
            for (int i = 0; i < count; i++)
            {
                var c = contacts[i].normal;
                if (c.y > 0.99f) return false;
                if (c.y > 0.5f && Mathf.Abs(c.x) > best) { best = Mathf.Abs(c.x); normal = c; found = true; }
            }
            return found;
        }

        /// <summary>W di kaki tangga miring: langsung naik ke ujung bawah lereng (lereng mulai 1 tile di atas lantai agar lantai
        /// di bawah tangga tetap bisa dilewati).</summary>
        void TryMountStairs()
        {
            if (!IsGrounded || isJumping) return;
            float feetOffset = body.position.y - bodyCollider.bounds.min.y;
            var stairs = StairSlope.FindFoot(new Vector2(body.position.x, bodyCollider.bounds.min.y), data.stairMountReach);
            if (stairs == null) return;
            float x = stairs.Start.x + stairs.Direction * 0.2f;
            body.position = new Vector2(x, stairs.SurfaceY(x) + feetOffset + 0.03f);
            body.linearVelocity = Vector2.zero;
        }

        // ---------- Memanjat tangga ----------

        void TryStartClimb(float dir)
        {
            var l = Ladder.Find(bodyCollider.bounds, data.ladderReach);
            if (l == null) return;
            float feet = bodyCollider.bounds.min.y;
            if (dir > 0f && feet >= TopSurface(l) - 0.05f) return; // sudah di puncak
            if (dir < 0f && feet <= l.Bottom + 0.05f) return;      // sudah di dasar
            ladder = l;
            isJumping = false;
            body.gravityScale = 0f;
            // Badan dirampingkan selama memanjat agar bisa lewat lubang lantai selebar 1 tile (14 Desember 2026).
            if (bodyCollider is BoxCollider2D box && box.size.x > data.climbBodyWidth)
            {
                normalBodyWidth = box.size.x;
                box.size = new Vector2(data.climbBodyWidth, box.size.y);
            }
            body.position = new Vector2(l.CenterX, body.position.y);
            // Platform satu arah di sepanjang tangga (termasuk pijakan puncak) dilewati selama memanjat.
            var b = l.Bounds;
            var hits = Physics2D.OverlapBoxAll(new Vector2(b.center.x, b.center.y + 0.5f), new Vector2(b.size.x + 0.5f, b.size.y + 1.5f), 0f, groundMask);
            foreach (var c in hits)
            {
                if (!c.usedByEffector || c.GetComponent<PlatformEffector2D>() == null) continue;
                Physics2D.IgnoreCollision(bodyCollider, c, true);
                ignoredWhileClimbing.Add(c);
            }
        }

        // Permukaan pijakan di puncak tangga (bisa beberapa piksel di atas tepi tangga), atau tepi tangga jika tidak ada.
        float TopSurface(Ladder l)
        {
            var hit = Physics2D.Raycast(new Vector2(l.CenterX, l.Top + 0.6f), Vector2.down, 1.2f, groundMask);
            return hit.collider != null ? hit.point.y : l.Top;
        }

        void ClimbStep(float climb, float now)
        {
            ClimbDirection = climb;
            // Lompat dari tangga.
            if (now - lastJumpPressedTime <= data.jumpBufferTime)
            {
                StopClimb();
                float move = moveAction.ReadValue<float>();
                body.linearVelocity = new Vector2(move * data.moveSpeed, data.JumpVelocityForHeight(data.maxJumpHeight, Time.fixedDeltaTime));
                isJumping = true;
                lastJumpPressedTime = float.NegativeInfinity;
                GameAudio.Play(SfxId.PlayerJump);
                return;
            }
            float feet = bodyCollider.bounds.min.y;
            float top = TopSurface(ladder);
            if (climb > 0f && feet >= top - 0.02f)
            {
                // Sampai di puncak: berdiri di pijakan atas.
                body.position = new Vector2(body.position.x, body.position.y + (top + 0.02f - feet));
                StopClimb();
                body.linearVelocity = Vector2.zero;
                return;
            }
            if ((climb < 0f && IsGrounded && feet <= ladder.Bottom + 0.3f) || feet < ladder.Bottom - 0.3f) { StopClimb(); return; } // sampai di lantai
            body.position = new Vector2(ladder.CenterX, body.position.y);
            body.linearVelocity = new Vector2(0f, climb * data.climbSpeed);
        }

        void StopClimb()
        {
            if (ladder == null) return;
            ladder = null;
            ClimbDirection = 0f;
            ApplyGravity();
            if (normalBodyWidth > 0f && bodyCollider is BoxCollider2D box)
            {
                box.size = new Vector2(normalBodyWidth, box.size.y);
                normalBodyWidth = 0f;
            }
            foreach (var c in ignoredWhileClimbing) if (c != null) Physics2D.IgnoreCollision(bodyCollider, c, false);
            ignoredWhileClimbing.Clear();
        }

        /// <summary>Terdorong sejauh PlayerData.knockbackDistance ke arah <paramref name="direction"/> (−1 kiri, 1 kanan).</summary>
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
            body.position = position;
            transform.position = position;
            body.linearVelocity = Vector2.zero;
            isJumping = false;
            knockbackUntil = float.NegativeInfinity;
            lastJumpPressedTime = float.NegativeInfinity;
            lastGroundedTime = float.NegativeInfinity;
        }

        readonly ContactPoint2D[] contacts = new ContactPoint2D[8];

        // Platform bergerak yang sedang dipijak (kontak dengan normal ke atas), atau null.
        LastResistance.Level.MovingPlatform GroundPlatform()
        {
            if (!IsGrounded) return null;
            int n = bodyCollider.GetContacts(groundFilter, contacts);
            for (int i = 0; i < n; i++)
            {
                var mp = contacts[i].collider.GetComponentInParent<LastResistance.Level.MovingPlatform>();
                if (mp != null) return mp;
            }
            return null;
        }

        /// <summary>Menghentikan input gerak (dipakai sistem lain, misalnya saat mati atau respawn).</summary>
        public void SetMovementLocked(bool locked)
        {
            movementLocked = locked;
            if (locked) { lastJumpPressedTime = float.NegativeInfinity; StopClimb(); }
        }
    }
}
