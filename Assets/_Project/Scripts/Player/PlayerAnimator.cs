using UnityEngine;

namespace LastResistance.Player
{
    /// <summary>
    /// Memilih animasi Rex: Melee (selama serangan), lalu Jump (naik), Fall (turun), Run, Idle.
    /// State lain (tembak, terkena serangan, mati) ditambahkan bersama sistemnya.
    /// </summary>
    public class PlayerAnimator : MonoBehaviour
    {
        [SerializeField] PlayerMovement movement;
        [SerializeField] Animator animator;

        static readonly int Idle = Animator.StringToHash("Idle");
        static readonly int Run = Animator.StringToHash("Run");
        static readonly int Jump = Animator.StringToHash("Jump");
        static readonly int Fall = Animator.StringToHash("Fall");
        static readonly int Melee = Animator.StringToHash("Melee");

        int current;
        float meleeUntil = float.NegativeInfinity;

        public bool IsMeleePlaying => Time.time < meleeUntil;

        /// <summary>Mainkan animasi melee selama <paramref name="duration"/> detik (jeda melee).</summary>
        public void PlayMelee(float duration)
        {
            meleeUntil = Time.time + duration;
            animator.Play(Melee, 0, 0f);
            current = Melee;
        }

        void Update()
        {
            if (IsMeleePlaying) return;

            Vector2 v = movement.Velocity;
            int next;
            if (!movement.IsGrounded) next = v.y > 0f ? Jump : Fall;
            else next = Mathf.Abs(v.x) > 0.01f ? Run : Idle;

            if (next != current)
            {
                animator.Play(next, 0, 0f);
                current = next;
            }
        }
    }
}
