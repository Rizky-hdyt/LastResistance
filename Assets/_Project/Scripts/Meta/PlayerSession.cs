using UnityEngine;

namespace LastResistance.Meta
{
    /// <summary>
    /// Nama profil untuk Time Record dan progres arena. Revisi 13 Desember 2026: layar Input Username dihapus, jadi Start Game
    /// memakai satu profil lokal <see cref="DefaultUsername"/> (usulan). Kosong saat scene level dibuka langsung di Editor
    /// (tidak menyimpan apa pun).
    /// </summary>
    public static class PlayerSession
    {
        public const int MaxUsernameLength = 10; // GDD A.1, 6.3
        /// <summary>Profil lokal satu-satunya (usulan revisi 13 Desember 2026), juga nama di Ranking.</summary>
        public const string DefaultUsername = "PEMAIN";

        public static string Username { get; set; } = "";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnPlay() => Username = "";
    }
}
