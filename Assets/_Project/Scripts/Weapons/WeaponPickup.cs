using LastResistance.Core;
using LastResistance.Interaction;
using LastResistance.Lives;
using LastResistance.UI;
using UnityEngine;

namespace LastResistance.Weapons
{
    /// <summary>
    /// Senjata tergeletak (GDD 4.2: senjata yang dibuang jatuh sebagai pickup lengkap dengan sisa amunisinya). Diambil
    /// dengan E. Jika kedua slot penuh, senjata yang sedang dipegang ditukar (PlayerWeapons.Receive).
    /// Respawn (GDD A.8): pickup yang muncul setelah checkpoint terakhir dihapus, karena senjata pemain ikut dipulihkan.
    /// </summary>
    public class WeaponPickup : Interactable, ICheckpointState
    {
        [SerializeField] SpriteRenderer sprite;

        RangedWeaponData data;
        int ammo;
        bool existedAtSave;
        bool savedActive = true;

        public RangedWeaponData Data => data;
        public int Ammo => ammo;
        public override bool CanInteract => data != null;

        public void Init(RangedWeaponData weapon, int ammoInMagazine)
        {
            data = weapon;
            ammo = ammoInMagazine;
            sprite.sprite = weapon.worldSprite != null ? weapon.worldSprite : weapon.icon;
        }

        public override void Interact(GameObject player)
        {
            var weapons = player.GetComponent<PlayerWeapons>();
            if (weapons == null || data == null) return;
            var result = weapons.Receive(data, ammo, transform.position, out var replaced);
            if (result == PlayerWeapons.ReceiveResult.Full)
            {
                HintBanner.Show("Slot senjata penuh! Pegang senjata yang mau ditukar (2/3), lalu tekan E");
                return;
            }
            GameAudio.Play(SfxId.WeaponPickup);
            HintBanner.Show(replaced != null ? $"{replaced.weaponName} ditukar dengan {data.weaponName}" : $"{data.weaponName} diambil (tombol {weapons.KeyOf(data)})");
            gameObject.SetActive(false);
        }

        public void SaveState()
        {
            existedAtSave = true;
            savedActive = gameObject.activeSelf;
        }

        public void RestoreState()
        {
            if (!existedAtSave) { Destroy(gameObject); return; }
            gameObject.SetActive(savedActive);
        }
    }
}
