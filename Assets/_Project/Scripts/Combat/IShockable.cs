namespace LastResistance.Combat
{
    /// <summary>Objek yang mati sesaat saat terkena Amunisi Listrik (GDD 4.1, 5.3): turret.</summary>
    public interface IShockable
    {
        void Shock(float duration);
    }
}
