namespace LastResistance.Lives
{
    /// <summary>
    /// Objek yang kondisinya disimpan saat checkpoint dilewati (dan saat masuk area), lalu dipulihkan saat respawn
    /// (GDD A.8: storage, amunisi, senjata, peti, dan pickup kembali seperti saat checkpoint dilewati).
    /// </summary>
    public interface ICheckpointState
    {
        void SaveState();
        void RestoreState();
    }
}
