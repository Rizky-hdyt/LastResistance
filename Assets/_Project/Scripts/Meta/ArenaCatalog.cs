using UnityEngine;

namespace LastResistance.Meta
{
    /// <summary>
    /// Daftar 4 arena untuk layar Pilih Arena (GDD 6.13, 9.3): nama (sama dengan AreaData.areaName), scene, dan ciri khas
    /// yang ditampilkan di kartu. Scene kosong = arena belum dibuat di prototipe. Sejak 14 Desember 2026 juga nama pendek,
    /// subjudul, tingkat kesulitan, dan gambar kecil untuk menu Pilih Map dan layar Area Selesai.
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
            [Header("Menu Pilih Map (desain Pilih map@1x, 14 Desember 2026)")]
            [Tooltip("Nama pendek di kartu dan panel rincian, misalnya FACTORY")]
            public string shortName = "";
            [Tooltip("Keterangan di atas nama pada panel rincian, misalnya KAWASAN PABRIK (usulan)")]
            public string subtitle = "";
            [Tooltip("Tingkat kesulitan 1–4 (ikon tengkorak, usulan: naik mengikuti urutan map)")]
            [Range(1, 4)] public int difficulty = 1;
            [Tooltip("Gambar kecil map di kartu dan layar Area Selesai")]
            public Sprite thumbnail;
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
