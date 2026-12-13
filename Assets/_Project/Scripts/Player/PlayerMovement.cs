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

            // Hanya permukaan yang menghadap ke atas yang dihitung sebagai tanah (bukan dinding atau langit-langit).
            groundFilter = new ContactFilter2D { useLayerMask = true, layerMask = groundMask, useNormalAngle = true, minNormalAngle = 45f, maxNormalAngle = 135f };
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
            if (!movementLocked && jumpAction.WasPressedThisFrame())
                lastJumpPressedTime = Time.time;
        }

        void FixedUpdate()
        {
            float now = Time.time;
            Vector2 v = body.linearVelocity;

            IsGrounded = bodyCollider.IsTouching(groundFilter);
            if (IsGrounded && v.y <= 0.01f)
            {
                lastGroundedTime = now;
                isJumping = false;
            }

            // Suara mendarat (GDD 8.3); lompatan/jatuh sangat singkat tidak berbunyi.
            if (!IsGrounded && wasGrounded) airborneSince = now;
            if (IsGrounded && !wasGrounded && now - airborneSince > 0.15f) GameAudio.Play(SfxId.PlayerLand);
            wasGrounded = IsGrounded;

            bool knockedBack = now < knockbackUntil;
            float climb = climbAction == null || movementLocked || knockedBack ? 0f : Mathf.Round(climbAction.ReadValue<float>());
            if (!IsClimbing && climb != 0f) TryStartClimb(climb);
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

            bool buffered = now - lastJumpPressedTime <= data.jumpBufferTime;
            bool canJump = now - lastGroundedTime <= data.coyoteTime && !isJumping;
            if (buffered && canJump)
            {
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
