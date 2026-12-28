using LastResistance.Health;
using UnityEngine;

namespace LastResistance.Player
{
    /// <summary>
    /// Memilih animasi karakter. Aksi (mati, bangun, terkena serangan, melee, granat, medkit) didahulukan selama durasinya;
    /// selain itu Jump (naik), Fall (turun), Run, Idle. Saat memegang senjata tembak dipakai versi "Gun". Untuk sprite badan
    /// penuh (craftpix Raider, revisi 9 Desember 2026) versi "Gun" memakai klip yang sama, dan ada dua pose tambahan:
    /// Shot (menembak) dan Reload. Keduanya hanya tampil saat berdiri diam di tanah; saat bergerak atau melompat, animasi
    /// gerak tetap dipakai agar karakter tidak terlihat meluncur. Sprite Rex ronde 2 (13 Desember 2026) punya pose per arah
    /// bidik (atas, serong atas, depan, serong bawah, bawah): tembak saat diam, lari membidik, dan membidik di udara, masing-
    /// masing ditahan selama jeda tembak. Juga pose memanjat tangga.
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

        [Header("Gerak halus (25 Desember 2026, usulan)")]
        [Tooltip("Pengali kecepatan klip lari saat berlari penuh, supaya telapak kaki tidak meluncur di lantai")]
        [Min(0.1f)] [SerializeField] float runClipRate = 1.42f;
        [Tooltip("Lama pose jongkok singkat setelah mendarat sambil diam, detik")]
        [Min(0f)] [SerializeField] float landPoseDuration = 0.08f;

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
        static readonly int Shot = Animator.StringToHash("Shot");
        static readonly int Reload = Animator.StringToHash("Reload");
        static readonly int RunShot = Animator.StringToHash("RunShot"); // lari sambil membidik (sprite Rex ronde 2)
        static readonly int Climb = Animator.StringToHash("Climb");     // memanjat tangga (sprite Rex ronde 2)
        static readonly int RunSpeed = Animator.StringToHash("RunSpeed"); // pengali kecepatan state Run/GunRun (−1 = mundur)

        // Pose tembak per arah bidik PlayerGun.AimPose: 0 atas, 1 serong atas, 2 depan, 3 serong bawah, 4 bawah (di udara).
        // Revisi 13 Desember 2026: sprite Rex ronde 2 punya tembak 4 arah dan lari tembak 4 arah.
        static readonly int[] ShotByPose = Hashes("ShotUp", "ShotUpDiag", "Shot", "ShotDownDiag", "ShotDown");
        static readonly int[] RunShotByPose = Hashes("RunShotUp", "RunShotUpDiag", "RunShot", "RunShotDownDiag", "RunShotDownDiag");
        static readonly int[] AimByPose = Hashes("AimUp", "AimUpDiag", "AimFwd", "AimDownDiag", "AimDown"); // di udara
        static int[] Hashes(params string[] names) { var h = new int[names.Length]; for (int i = 0; i < h.Length; i++) h[i] = Animator.StringToHash(names[i]); return h; }

        int current;
        int action;                       // 0 = tidak ada aksi
        float actionUntil = float.NegativeInfinity;
        float aimUntil = float.NegativeInfinity; // pose membidik (lari/udara) ditahan sampai jeda tembak selesai
        int aimPose = 2;
        bool liveAim;                     // pose bidik mengikuti crosshair walau belum menembak (revisi 14 Desember 2026)
        int liveAimPose = 2;
        bool armed;
        RuntimeAnimatorController checkedController;
        bool hasRunShot, hasClimb, hasDirectional;

        public bool IsMeleePlaying => action == Melee && Time.time < actionUntil;
        /// <summary>Animasi aksi sedang tampil (badan atas bidik disembunyikan).</summary>
        public bool IsActionPlaying => action != 0 && Time.time < actionUntil;
        public bool IsDeadPose => action == Death;
        /// <summary>Sedang mati, bangun saat respawn, atau memanjat tangga: tidak boleh menyerang atau menembak.</summary>
        public bool BlocksActions => Busy || action == Death || (action == Rise && Time.time < actionUntil) || movement.IsClimbing;
        /// <summary>Tangan sedang dipakai (medkit): tidak bisa menyerang, badan memakai pose tanpa senjata.</summary>
        public bool Busy { get; set; }
        /// <summary>Badan atas bidik boleh tampil: memegang senjata tembak dan tidak sedang beraksi.</summary>
        public bool ShowsGunArm => armed && !Busy && !IsActionPlaying;
        /// <summary>Pose tembak badan penuh sedang tampil (kilatan sudah digambar di sprite).</summary>
        public bool IsShotPlaying => IsShotState(action) && Time.time < actionUntil;
        /// <summary>Sedang reload (diisi PlayerGun): pose Reload tampil saat berdiri diam.</summary>
        public bool Reloading { get; set; }

        [Tooltip("Controller punya state Shot dan Reload (sprite badan penuh)")]
        [SerializeField] bool fullBodyGun;

        void OnEnable() { if (health != null) health.Damaged += OnDamaged; }
        void OnDisable() { if (health != null) health.Damaged -= OnDamaged; }

        void OnDamaged(int _) { if (!health.IsDead) PlayHit(); }

        /// <summary>Memegang senjata tembak (slot ranged aktif).</summary>
        public void SetArmed(bool value) => armed = value;

        /// <summary>Bidik langsung ke crosshair (dipanggil PlayerGun tiap frame). Arah atas, serong, dan bawah langsung memakai pose
        /// bidik (tanpa kilatan) saat diam, lari, dan di udara; arah depan memakai pose biasa sampai menembak.</summary>
        public void SetLiveAim(bool on, int pose) { liveAim = on; liveAimPose = Mathf.Clamp(pose, 0, 4); }

        /// <summary>Lama klip terkena serangan dan lempar granat karakter pilihan (PlayerCharacterApplier).</summary>
        public void SetDurations(float hit, float grenade) { hitDuration = hit; grenadeDuration = grenade; }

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

        /// <summary>Menembak ke arah <paramref name="pose"/> (PlayerGun.AimPose). Saat berdiri diam di tanah: pose tembak badan
        /// penuh (kilatan di sprite) selama <paramref name="duration"/> detik. Saat lari atau di udara: pose membidik arah itu
        /// ditahan selama jeda tembak (kilatan dari PlayerGun).</summary>
        public void PlayShot(float duration, int pose = 2)
        {
            aimUntil = Time.time + duration;
            aimPose = Mathf.Clamp(pose, 0, 4);
            RefreshStates();
            int state = hasDirectional ? ShotByPose[aimPose] : Shot;
            if (!fullBodyGun || Busy || (IsActionPlaying && !IsShotState(action)) || !StandingStill) return;
            // Senjata otomatis: tembakan berikutnya ke arah yang sama datang sebelum pose selesai, jadi pose diperpanjang dan klip
            // tidak diulang dari awal.
            if (action == state && Time.time < actionUntil) { actionUntil = Time.time + duration; return; }
            action = 0; // pose tembak arah lain diganti
            PlayAction(state, duration);
        }

        static bool IsShotState(int s) { if (s == Shot) return true; foreach (var h in ShotByPose) if (h == s) return true; return false; }

        bool StandingStill => movement.OnFloor && Mathf.Abs(movement.StrideSpeed) <= 0.2f;
        /// <summary>Medkit diulang selama <paramref name="duration"/> detik (GDD: 3 detik).</summary>
        public void PlayMedkit(float duration) => PlayAction(Medkit, duration);
        /// <summary>Pose mati ditahan sampai <see cref="PlayRise"/>.</summary>
        public void PlayDeath() { action = 0; PlayAction(Death, float.PositiveInfinity); }
        public void PlayRise(float duration) => PlayAction(Rise, duration);

        /// <summary>Hentikan aksi apa pun (misalnya medkit dibatalkan).</summary>
        public void StopAction() { if (action != Death) actionUntil = float.NegativeInfinity; }

        void Update()
        {
            // Pose tembak berhenti begitu karakter bergerak atau melompat (animasi gerak didahulukan).
            if (IsShotState(action) && Time.time < actionUntil && !StandingStill) actionUntil = float.NegativeInfinity;
            if (IsActionPlaying) return;
            if (action == Death) return;
            action = 0;

            Vector2 v = movement.Velocity;
            bool gun = armed && !Busy;
            int next;
            if (movement.IsClimbing)
            {
                // Memanjat: klip panjat maju saat naik, mundur saat turun, berhenti di frame saat diam di tangga. Karakter tanpa
                // klip panjat (Kai) memakai pose diam.
                RefreshStates();
                next = hasClimb ? Climb : (gun ? GunIdle : Idle);
                animator.SetFloat(RunSpeed, 0f);
                // Satu putaran klip = 1 tile (dua anak tangga), jadi tangan dan kaki selalu tepat di anak tangga, naik maupun turun.
                animator.Play(next, 0, movement.ClimbPhase);
                current = next;
                return;
            }
            RefreshStates();
            bool live = gun && liveAim && hasDirectional && liveAimPose != 2;
            bool aimingNow = (gun && Time.time < aimUntil) || live;
            int pose = gun && liveAim ? liveAimPose : aimPose;
            float stride = movement.StrideSpeed;
            bool airPose = false;
            if (!movement.OnFloor)
            {
                bool aimed = gun && Time.time < aimUntil && hasDirectional;
                // Naik dan puncak lompatan; sesudahnya klip jatuh sampai menapak (kecepatan yang mendadak 0 saat menyentuh lantai tidak
                // mengembalikan pose puncak).
                bool falling = current == Fall || current == GunFall;
                airPose = !aimed && v.y > (falling ? 1f : -2.5f);
                next = aimed ? AimByPose[pose] : airPose ? (gun ? GunJump : Jump) : (gun ? GunFall : Fall);
            }
            else if (Mathf.Abs(stride) > 0.2f)
                next = gun ? (aimingNow && hasDirectional ? RunShotByPose[pose] : aimingNow && hasRunShot ? RunShot : GunRun) : Run;
            else if (fullBodyGun && !Reloading && !live && Time.time - movement.LandedAt < landPoseDuration) next = Medkit; // jongkok mendarat
            else next = gun ? (fullBodyGun && Reloading ? Reload : live ? AimByPose[pose] : GunIdle) : Idle;

            // Menembak ke belakang sambil bergerak: badan menghadap kursor, kaki melangkah mundur (animasi lari dibalik).
            // Irama langkah mengikuti kecepatan sebenarnya.
            bool backwards = facing != null && Mathf.Abs(stride) > 0.2f && Mathf.Sign(stride) != facing.Direction;
            float rate = Mathf.Max(0.45f, Mathf.Abs(stride) / movement.Data.moveSpeed * runClipRate);
            animator.SetFloat(RunSpeed, backwards ? -rate : rate);

            if (airPose)
            {
                // Pose lompat mengikuti kecepatan naik: lepas landas, naik, lalu kaki dilipat di puncak, sama untuk lompatan pendek dan tinggi.
                animator.Play(next, 0, Mathf.Clamp01(1f - v.y / movement.Data.JumpVelocityForHeight(movement.Data.maxJumpHeight, Time.fixedDeltaTime)) * 0.74f);
                current = next;
                return;
            }

            if (next != current)
            {
                // Ganti antara lari biasa, bersenjata, dan membidik di tengah langkah: lanjutkan dari waktu yang sama agar langkah
                // kaki tidak mulai dari awal (BACA_DULU sprite ronde 2).
                float t = IsRunState(next) && IsRunState(current)
                    ? Mathf.Repeat(animator.GetCurrentAnimatorStateInfo(0).normalizedTime, 1f) : 0f; // bisa minus saat lari mundur
                animator.Play(next, 0, t);
                current = next;
            }
        }

        static bool IsRunState(int s)
        {
            if (s == Run || s == GunRun || s == RunShot) return true;
            foreach (var h in RunShotByPose) if (h == s) return true;
            return false;
        }

        // Hanya controller sprite Rex ronde 2 yang punya state RunShot dan Climb (Kai belum), jadi dicek setiap kali controller
        // berganti.
        void RefreshStates()
        {
            if (animator.runtimeAnimatorController == checkedController) return;
            checkedController = animator.runtimeAnimatorController;
            hasRunShot = checkedController != null && animator.HasState(0, RunShot);
            hasClimb = checkedController != null && animator.HasState(0, Climb);
            hasDirectional = checkedController != null && animator.HasState(0, ShotByPose[0]);
        }
    }
}
