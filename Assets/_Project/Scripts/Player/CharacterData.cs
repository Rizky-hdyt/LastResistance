using UnityEngine;

namespace LastResistance.Player
{
    /// <summary>
    /// Angka yang membedakan Rex, Nova, dan Kai.
    /// Sumber: GDD B.4, 4.1, 4.2 (modifier karakter). Semua nilai awal untuk playtest.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Resistance/Character Data", fileName = "Character_")]
    public class CharacterData : ScriptableObject
    {
        public string characterName = "Rex";

        [Tooltip("HP awal. GDD B.4: Rex 150, Nova 100, Kai 90")]
        [Min(1)] public int maxHP = 150;

        [Header("Modifier (GDD 4.2)")]
        [Tooltip("Pengali damage melee. Rex 1,3 (+30%)")]
        [Min(0f)] public float meleeDamageMultiplier = 1f;

        [Tooltip("Pengali damage yang diterima. Rex 0,85 (-15%)")]
        [Min(0f)] public float damageTakenMultiplier = 1f;

        [Tooltip("Pengali damage senjata tembak. Kai 1,25 (+25%)")]
        [Min(0f)] public float rangedDamageMultiplier = 1f;

        [Tooltip("Pengali jangkauan senjata tembak. Kai 1,15 (+15%)")]
        [Min(0f)] public float rangedRangeMultiplier = 1f;

        [Header("Kemampuan khusus (GDD B.4)")]
        [Tooltip("Dash. Khusus Nova")]
        public bool canDash;

        [Tooltip("Double jump. Khusus Nova")]
        public bool canDoubleJump;
    }
}
