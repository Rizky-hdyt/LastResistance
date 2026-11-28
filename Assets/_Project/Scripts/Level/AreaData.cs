using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Angka per area dari rumus GDD C.4 (n = nomor area). Semua nilai awal untuk playtest.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Resistance/Area Data", fileName = "Area_")]
    public class AreaData : ScriptableObject
    {
        public string areaName = "Ruined City";

        [Tooltip("Nomor area n di GDD C.4: Ruined City 1, Abandoned Factory 2, Contaminated Zone 3, The CORE Facility 4")]
        [Min(1)] public int areaNumber = 1;

        [Tooltip("Damage sentuhan = 8 + 3n (GDD C.4). Dipakai duri, sentuhan musuh, serangan musuh biasa. Ruined City: 11")]
        [Min(0)] public int touchDamage = 11;

        [Tooltip("HP dasar musuh = 20 + 10n (GDD C.4), dikali pengali jenis musuh (GDD 5.1). Ruined City: 30")]
        [Min(1)] public int enemyBaseHP = 30;

        [Header("Area berikutnya (GDD 2 Transisi antar-level, PRD 4.1)")]
        [Tooltip("Nama scene area berikutnya. Ruined City: Level2_Factory")]
        public string nextScene = "Level2_Factory";
        [Tooltip("Nama area berikutnya untuk layar Area Result")]
        public string nextAreaName = "Abandoned Factory";
    }
}
