using LastResistance.Interaction;
using LastResistance.Lives;
using LastResistance.Weapons;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Peti senjata dengan isi tetap (GDD A.4, 4.3): senjata dengan magazine penuh + cadangan amunisi.
    /// Peti senjata awal Ruined City: pistol + 1 magazine (Tabel Data 4). Peti yang dibuka setelah checkpoint
    /// tertutup kembali saat respawn dengan isi yang sama (GDD 4.3).
    /// </summary>
    public class WeaponChest : Interactable, ICheckpointState
    {
        [SerializeField] RangedWeaponData weapon;
        [Tooltip("Cadangan amunisi yang masuk storage. Tabel Data 4: 1 magazine (pistol 12)")]
        [Min(0)] [SerializeField] int reserveAmmo = 12;
        [SerializeField] SpriteRenderer sprite;
        [SerializeField] Sprite closedSprite;
        [SerializeField] Sprite openSprite;

        bool opened;
        bool savedOpened;

        public bool IsOpened => opened;
        public override bool CanInteract => !opened;

        public override void Interact(GameObject player)
        {
            if (opened) return;
            var weapons = player.GetComponent<PlayerWeapons>();
            if (weapons == null) return;
            if (!weapons.TryAddWeapon(weapon, weapon.magazineSize))
            {
                Debug.Log("Slot senjata penuh"); // notifikasi HUD (GDD 6.5) ditambahkan bersama inventory
                return;
            }
            weapons.AddAmmo(weapon.ammoType, reserveAmmo);
            SetOpened(true);
            LastResistance.Core.GameAudio.Play(LastResistance.Core.SfxId.ChestOpen);
            LastResistance.Core.GameAudio.Play(LastResistance.Core.SfxId.WeaponPickup);
        }

        void SetOpened(bool value)
        {
            opened = value;
            sprite.sprite = opened ? openSprite : closedSprite;
            SetPromptVisible(false);
        }

        public void SaveState() => savedOpened = opened;
        public void RestoreState() => SetOpened(savedOpened);
    }
}
