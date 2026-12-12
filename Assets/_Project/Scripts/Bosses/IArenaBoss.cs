using System;

namespace LastResistance.Bosses
{
    /// <summary>
    /// Boss yang dimulai oleh <see cref="BossArena"/> (uji coba boss area, 12 Desember 2026): Mutant Zombie (Level 1)
    /// dan Sang Jagal (Level 2).
    /// </summary>
    public interface IArenaBoss : IBoss
    {
        bool IsDefeated { get; }
        event Action Defeated;
        void BeginBattle();
    }
}
