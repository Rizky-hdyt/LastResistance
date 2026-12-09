using UnityEngine;

namespace LastResistance.Meta
{
    /// <summary>Username yang dimasukkan di layar Input Username (GDD 6.3). Kosong saat scene level dibuka langsung di Editor.</summary>
    public static class PlayerSession
    {
        public const int MaxUsernameLength = 10; // GDD A.1, 6.3

        public static string Username { get; set; } = "";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnPlay() => Username = "";
    }
}
