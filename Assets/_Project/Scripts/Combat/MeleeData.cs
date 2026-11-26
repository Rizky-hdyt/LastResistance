using UnityEngine;

namespace LastResistance.Combat
{
    /// <summary>
    /// Angka senjata melee. Machete, dagger, dan tongkat besi memakai angka yang sama;
    /// modifier karakter (Rex +30%) ada di CharacterData.
    /// Sumber: Tabel Data 2, GDD A.4 dan 4.1. Semua nilai awal untuk playtest.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Resistance/Melee Data", fileName = "Melee_")]
    public class MeleeData : ScriptableObject
    {
        public string weaponName = "Machete";

        [Tooltip("Ikon 32×32 di HUD dan inventory (Art & Audio Guide 6)")]
        public Sprite icon;

        [Tooltip("Damage dasar sebelum modifier karakter. Tabel Data 2: 12")]
        [Min(0)] public int damage = 12;

        [Tooltip("Jangkauan di depan karakter, tile. Tabel Data 2: 1,5")]
        [Min(0f)] public float range = 1.5f;

        [Tooltip("Jeda antar serangan, detik. GDD A.4: 0,4")]
        [Min(0f)] public float cooldown = 0.4f;
    }
}
