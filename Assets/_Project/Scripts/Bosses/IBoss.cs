namespace LastResistance.Bosses
{
    /// <summary>
    /// Data boss yang dibaca bar HP boss (GDD 6.5). Revisi 9 Desember 2026: hanya ada 1 boss final, yang dibuat setelah
    /// sprite-nya dipilih (GDD 5.2, keputusan terbuka). Boss final mengimplementasikan interface ini.
    /// </summary>
    public interface IBoss
    {
        string BossName { get; }
        int MaxHP { get; }
        int HP { get; }
        int Phase { get; }
        bool InBattle { get; }
        bool IsInvulnerable { get; }
    }
}
