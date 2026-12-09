using UnityEngine;

namespace LastResistance.Meta
{
    /// <summary>
    /// Daftar 4 arena untuk layar Pilih Arena (GDD 6.13, 9.3): nama (sama dengan AreaData.areaName), scene, dan ciri khas
    /// yang ditampilkan di kartu. Scene kosong = arena belum dibuat di prototipe.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Resistance/Arena Catalog", fileName = "ArenaCatalog")]
    public class ArenaCatalog : ScriptableObject
    {
        [System.Serializable]
        public class Arena
        {
            public string name = "Ruined City";
            public string scene = "Level1_RuinedCity";
            [Tooltip("Ciri khas di kartu: musuh baru, rintangan, puzzle, hadiah Secret Mission (GDD 9.3)")]
            [TextArea] public string features = "";
        }

        public Arena[] arenas;

        public Arena First => arenas != null && arenas.Length > 0 ? arenas[0] : null;

        public int IndexOf(string arenaName)
        {
            for (int i = 0; i < arenas.Length; i++) if (arenas[i].name == arenaName) return i;
            return -1;
        }
    }
}
