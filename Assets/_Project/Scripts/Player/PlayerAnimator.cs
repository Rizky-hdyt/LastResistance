using UnityEngine;

namespace LastResistance.Player
{
    /// <summary>
    /// Memilih animasi Rex dari keadaan gerak: Idle, Run, Jump (naik), Fall (turun).
    /// State lain (melee, tembak, terkena serangan, mati) ditambahkan bersama sistemnya.
    /// </summary>
    public class PlayerAnimator : MonoBehaviour
    {
        [SerializeField] PlayerMovement movement;
        [SerializeField] Animator animator;

        static readonly int Idle = Animator.StringToHash("Idle");
        static readonly int Run = Animator.StringToHash("Run");
        static readonly int Jump = Animator.StringToHash("Jump");
        static readonly int Fall = Animator.StringToHash("Fall");

        int current;

        void Update()
        {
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
