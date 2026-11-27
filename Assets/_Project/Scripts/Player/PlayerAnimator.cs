using LastResistance.Health;
using UnityEngine;

namespace LastResistance.Player
{
    /// <summary>
    /// Memilih animasi Rex. Aksi (mati, bangun, terkena serangan, melee, granat, medkit) didahulukan selama durasinya;
    /// selain itu Jump (naik), Fall (turun), Run, Idle. Saat memegang senjata tembak dipakai versi "Gun" (badan tanpa
    /// lengan depan, karena lengan bidik digambar terpisah dan diputar ke kursor).
    /// </summary>
    public class PlayerAnimator : MonoBehaviour
    {
        [SerializeField] PlayerMovement movement;
        [SerializeField] Animator animator;
        [SerializeField] PlayerHealth health;
        [SerializeField] PlayerFacing facing;
        [Tooltip("Lama animasi terkena serangan, detik (panjang klip Hit)")]
        [SerializeField] float hitDuration = 0.2f;
        [Tooltip("Lama animasi lempar granat, detik (panjang klip Grenade)")]
        [SerializeField] float grenadeDuration = 0.7f;

        static readonly int Idle = Animator.StringToHash("Idle");
        static readonly int Run = Animator.StringToHash("Run");
        static readonly int Jump = Animator.StringToHash("Jump");
        static readonly int Fall = Animator.StringToHash("Fall");
        static readonly int GunIdle = Animator.StringToHash("GunIdle");
        static readonly int GunRun = Animator.StringToHash("GunRun");
        static readonly int GunJump = Animator.StringToHash("GunJump");
        static readonly int GunFall = Animator.StringToHash("GunFall");
        static readonly int Melee = Animator.StringToHash("Melee");
        static readonly int Hit = Animator.StringToHash("Hit");
        static readonly int Death = Animator.StringToHash("Death");
        static readonly int Rise = Animator.StringToHash("Rise");
        static readonly int Medkit = Animator.StringToHash("Medkit");
        static readonly int Grenade = Animator.StringToHash("Grenade");
        static readonly int RunSpeed = Animator.StringToHash("RunSpeed"); // pengali kecepatan state Run/GunRun (−1 = mundur)

        int current;
        int action;                       // 0 = tidak ada aksi
        float actionUntil = float.NegativeInfinity;
        bool armed;

        public bool IsMeleePlaying => action == Melee && Time.time < actionUntil;
        /// <summary>Animasi aksi sedang tampil (lengan bidik disembunyikan).</summary>
        public bool IsActionPlaying => action != 0 && Time.time < actionUntil;
        public bool IsDeadPose => action == Death;
        /// <summary>Sedang mati atau bangun saat respawn: tidak boleh menyerang atau menembak.</summary>
        public bool BlocksActions => Busy || action == Death || (action == Rise && Time.time < actionUntil);
        /// <summary>Tangan sedang dipakai (medkit): tidak bisa menyerang, badan memakai pose tanpa senjata.</summary>
        public bool Busy { get; set; }
        /// <summary>Lengan bidik boleh tampil: memegang senjata tembak dan tidak sedang beraksi.</summary>
        public bool ShowsGunArm => armed && !Busy && !IsActionPlaying;

        void OnEnable() { if (health != null) health.Damaged += OnDamaged; }
        void OnDisable() { if (health != null) health.Damaged -= OnDamaged; }

        void OnDamaged(int _) { if (!health.IsDead) PlayHit(); }

        /// <summary>Memegang senjata tembak (slot ranged aktif).</summary>
        public void SetArmed(bool value) => armed = value;

        void PlayAction(int state, float duration)
        {
            if (action == Death && state != Rise) return; // pose mati ditahan sampai respawn
            action = state;
            actionUntil = Time.time + duration;
            animator.Play(state, 0, 0f);
            current = state;
        }

        /// <summary>Mainkan animasi melee selama <paramref name="duration"/> detik (jeda melee).</summary>
        public void PlayMelee(float duration) => PlayAction(Melee, duration);
        public void PlayHit() => PlayAction(Hit, hitDuration);
        public void PlayGrenade() => PlayAction(Grenade, grenadeDuration);
        /// <summary>Medkit diulang selama <paramref name="duration"/> detik (GDD: 3 detik).</summary>
        public void PlayMedkit(float duration) => PlayAction(Medkit, duration);
        /// <summary>Pose mati ditahan sampai <see cref="PlayRise"/>.</summary>
        public void PlayDeath() { action = 0; PlayAction(Death, float.PositiveInfinity); }
        public void PlayRise(float duration) => PlayAction(Rise, duration);

        /// <summary>Hentikan aksi apa pun (misalnya medkit dibatalkan).</summary>
        public void StopAction() { if (action != Death) actionUntil = float.NegativeInfinity; }

        void Update()
        {
            if (IsActionPlaying) return;
            if (action == Death) return;
            action = 0;

            Vector2 v = movement.Velocity;
            bool gun = armed && !Busy;
            int next;
            if (!movement.IsGrounded) next = v.y > 0f ? (gun ? GunJump : Jump) : (gun ? GunFall : Fall);
            else next = Mathf.Abs(v.x) > 0.01f ? (gun ? GunRun : Run) : (gun ? GunIdle : Idle);

            // Menembak ke belakang sambil bergerak: badan menghadap kursor, kaki melangkah mundur (animasi lari dibalik).
            bool backwards = facing != null && Mathf.Abs(v.x) > 0.01f && Mathf.Sign(v.x) != facing.Direction;
            animator.SetFloat(RunSpeed, backwards ? -1f : 1f);

            if (next != current)
            {
                // Ganti antara versi biasa dan bersenjata di tengah langkah: lanjutkan dari waktu yang sama.
                float t = (next == GunRun && current == Run) || (next == Run && current == GunRun)
                    ? animator.GetCurrentAnimatorStateInfo(0).normalizedTime % 1f : 0f;
                animator.Play(next, 0, t);
                current = next;
            }
        }
    }
}
