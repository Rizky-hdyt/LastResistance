namespace LastResistance.Level
{
    /// <summary>Rintangan yang bisa dimatikan lewat puzzle (tuas atau katup, GDD 5.3): aliran listrik dan gas beracun.</summary>
    public interface IPuzzleSwitchable
    {
        void SetDisabled(bool off);
    }
}
