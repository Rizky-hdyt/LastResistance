using LastResistance.Health;
using UnityEngine;

namespace LastResistance.Bosses
{
    /// <summary>
    /// Bagian boss yang dipakai komponen serangan khususnya (<see cref="BossSpecials"/>, 24 Desember 2026): animasi, gerak,
    /// arah hadap, dan sasaran. Diisi oleh MutantZombieBoss dan SangJagalBoss.
    /// </summary>
    public interface IBossBody
    {
        BossData Common { get; }
        PlayerHealth Target { get; }
        Collider2D TargetBody { get; }
        /// <summary>Layer tanah dan dinding.</summary>
        LayerMask SolidMask { get; }
        float HalfWidth { get; }
        /// <summary>1 = kanan, −1 = kiri.</summary>
        int Facing { get; }
        int Phase { get; }
        /// <summary>Pengali kecepatan gerak di fase sekarang.</summary>
        float SpeedScale { get; }
        /// <summary>Frame animasi yang sedang tampil, mulai dari 0.</summary>
        int Frame { get; }
        bool AnimDone { get; }
        /// <summary>Ada dinding tepat di depan badan.</summary>
        bool Blocked { get; }

        string Action { set; }
        /// <summary>Kecepatan mendatar, tile/detik.</summary>
        float MoveX { set; }
        /// <summary>True = menyentuh badan boss memberi damage terjang, bukan damage sentuhan.</summary>
        bool Charging { set; }

        /// <summary>Damage setelah pengali fase 3.</summary>
        int Dmg(int damage);
        void FacePlayer();
        /// <summary>Mulai animasi dan tahan di frame tandanya. Mengembalikan frame kejadian (marks) animasi itu.</summary>
        int[] Begin(string anim, out int tell);
        float FrameSeconds(int frame);
        void ReleaseHold();
        /// <summary>Ulangi frame from..to sampai <see cref="JumpTo"/> dipanggil.</summary>
        void LoopFrames(int from, int to);
        void JumpTo(int frame);
    }
}
