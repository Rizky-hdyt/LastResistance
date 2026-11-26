using UnityEngine;

namespace LastResistance.Combat
{
    /// <summary>Jenis serangan; dipakai musuh yang bereaksi berbeda (misalnya shield Robot dibatalkan melee, GDD 5.1).</summary>
    public enum HitKind
    {
        Melee,
        Ranged,
        Explosion
    }

    /// <summary>Sesuatu yang bisa menerima damage dari serangan pemain (musuh, turret, boss).</summary>
    public interface IDamageable
    {
        /// <summary>Kembalikan true jika serangan diterima (misalnya tidak sedang kebal).</summary>
        bool TakeHit(int damage, Vector2 sourcePosition, HitKind kind);
    }
}
