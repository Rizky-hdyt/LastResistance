using LastResistance.Player;
using UnityEngine;

namespace LastResistance.Meta
{
    /// <summary>
    /// Karakter yang dipilih di layar Pilih Karakter (GDD 6.4). Bertahan antar-scene selama game berjalan. Kosong = level
    /// memakai karakter bawaan prefab pemain (Rex), misalnya saat scene level dibuka langsung di Editor.
    /// </summary>
    public static class CharacterSelection
    {
        public static CharacterData Selected { get; set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnPlay() => Selected = null; // Editor tanpa domain reload: mulai bersih setiap Play
    }
}
