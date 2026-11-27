using LastResistance.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastResistance.Player
{
    /// <summary>
    /// Jalan kiri/kanan dan lompat (GDD 4.1): tinggi lompat bergantung lama Spasi ditahan,
    /// dengan coyote time dan jump buffer. Semua angka dari PlayerData (Tabel Data 1, GDD 9.1).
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
        ContactFilter2D groundFilter;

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

        void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            bodyCollider = GetComponent<Collider2D>();
            moveAction = InputSystem.actions.FindAction("Gameplay/Move", true);
            jumpAction = InputSystem.actions.FindAction("Gameplay/Jump", true);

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

        /// <summary>Terdorong sejauh PlayerData.knockbackDistance ke arah <paramref name="direction"/> (−1 kiri, 1 kanan).</summary>
        public void ApplyKnockback(float direction)
        {
            knockbackVelocityX = Mathf.Sign(direction) * data.knockbackDistance / data.knockbackDuration;
            knockbackUntil = Time.time + data.knockbackDuration;
        }

        /// <summary>Pindah langsung ke posisi (tengah badan) dan hentikan semua gerak, misalnya saat respawn.</summary>
        public void Teleport(Vector2 position)
        {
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
            if (locked) lastJumpPressedTime = float.NegativeInfinity;
        }
    }
}
