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

        [Header("Tampilan dan kartu Pilih Karakter (GDD 6.4)")]
        [Tooltip("Animasi karakter (sprite craftpix Raider): Rex Raider_1, Kai Raider_2")]
        public RuntimeAnimatorController animator;
        [Tooltip("Lama animasi terkena serangan dan lempar granat, detik (panjang klip Hit dan Grenade karakter ini)")]
        [Min(0.01f)] public float hitAnimDuration = 0.2f;
        [Min(0.01f)] public float grenadeAnimDuration = 0.3f;
        [Tooltip("Data melee: Rex pukulan popor dan tinju, Kai ayunan popor (angka sama, Tabel Data 2)")]
        public LastResistance.Combat.MeleeData melee;
        [Tooltip("Gambar karakter di kartu Pilih Karakter")]
        public Sprite portrait;
        [Tooltip("Potret kepala 24 × 24 di panel kiri atas HUD (dipotong dari gambar karakter, HUD kit 12 Desember 2026)")]
        public Sprite hudPortrait;
        [Tooltip("Peran singkat, misalnya Assault atau Specialist")]
        public string role = "Assault";
        [Tooltip("Skill dan kelebihan di kartu (GDD 6.4)")]
        [TextArea] public string skills = "";
    }
}
