using LastResistance.Weapons;
using UnityEngine;

namespace LastResistance.Player
{
    /// <summary>
    /// Angka yang membedakan Rex dan Kai (revisi GDD 9 Desember 2026: Nova dihapus).
    /// Sumber: GDD B.4, 4.1, 4.2 (modifier karakter). Semua nilai awal untuk playtest.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Resistance/Character Data", fileName = "Character_")]
    public class CharacterData : ScriptableObject
    {
        public string characterName = "Rex";

        [Tooltip("HP awal. GDD B.4: Rex 150, Kai 90")]
        [Min(1)] public int maxHP = 150;

        [Header("Senjata tetap (GDD A.4, 4.1)")]
        [Tooltip("Senjata tembak karakter per tingkat: 0 Common, 1 Uncommon, 2 Rare. Rex shotgun, Kai rifle. " +
                 "Kit upgrade menaikkan 1 tingkat")]
        public RangedWeaponData[] weaponLevels = new RangedWeaponData[3];

        [Tooltip("Amunisi cadangan di storage saat awal permainan, dalam magazine. GDD 4.1: sekitar 1 magazine")]
        [Min(0)] public int startingReserveMagazines = 1;

        [Tooltip("Jumlah peluru amunisi khusus dari peti Secret Mission. Tabel Data 4: Rex 18 (3 magazine shotgun), " +
                 "Kai 60 (2 magazine rifle)")]
        [Min(1)] public int specialAmmoRounds = 18;

        [Header("Modifier (GDD 4.2)")]
        [Tooltip("Pengali damage melee. Rex 1,3 (+30%)")]
        [Min(0f)] public float meleeDamageMultiplier = 1f;

        [Tooltip("Pengali damage yang diterima. Rex 0,85 (-15%)")]
        [Min(0f)] public float damageTakenMultiplier = 1f;

        [Tooltip("Pengali damage senjata tembak. Kai 1,25 (+25%)")]
        [Min(0f)] public float rangedDamageMultiplier = 1f;

        [Tooltip("Pengali jangkauan senjata tembak. Kai 1,15 (+15%)")]
        [Min(0f)] public float rangedRangeMultiplier = 1f;
    }
}
