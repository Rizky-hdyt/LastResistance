using LastResistance.Combat;
using LastResistance.Health;
using LastResistance.Meta;
using LastResistance.Weapons;
using UnityEngine;

namespace LastResistance.Player
{
    /// <summary>
    /// Memasang karakter pilihan (Rex atau Kai, GDD 6.4) ke prefab pemain sebelum komponen lain berjalan: HP, modifier,
    /// senjata tetap, melee, dan animasi. Satu prefab pemain dipakai untuk kedua karakter.
    /// </summary>
    [DefaultExecutionOrder(-200)]
    public class PlayerCharacterApplier : MonoBehaviour
    {
        [Tooltip("Karakter bawaan jika belum ada pilihan (scene level dibuka langsung)")]
        [SerializeField] CharacterData defaultCharacter;
        [SerializeField] Animator animator;
        [SerializeField] PlayerHealth health;
        [SerializeField] PlayerGun gun;
        [SerializeField] PlayerWeapons weapons;
        [SerializeField] MeleeAttack melee;
        [SerializeField] PlayerAnimator playerAnimator;

        public CharacterData Current { get; private set; }

        void Awake()
        {
            Current = CharacterSelection.Selected != null ? CharacterSelection.Selected : defaultCharacter;
            if (Current == null) return;
            if (Current.animator != null) animator.runtimeAnimatorController = Current.animator;
            health.SetCharacter(Current);
            gun.SetCharacter(Current);
            weapons.SetCharacter(Current);
            melee.SetCharacter(Current);
            playerAnimator.SetDurations(Current.hitAnimDuration, Current.grenadeAnimDuration);
        }
    }
}
