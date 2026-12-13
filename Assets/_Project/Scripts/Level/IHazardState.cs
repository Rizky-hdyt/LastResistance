namespace LastResistance.Level
{
    /// <summary>Bahaya berselang yang bisa dibaca kondisinya (aktif atau sedang memberi tanda), untuk animasi sprite.</summary>
    public interface IHazardState
    {
        bool IsActive { get; }
        bool IsWarning { get; }
    }
}
