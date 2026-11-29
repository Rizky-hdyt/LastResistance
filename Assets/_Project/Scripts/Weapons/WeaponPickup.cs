using LastResistance.Core;
using LastResistance.Interaction;
using LastResistance.Lives;
using LastResistance.UI;
using UnityEngine;

namespace LastResistance.Weapons
{
    /// <summary>
    /// Senjata tergeletak (GDD A.4: senjata yang dibuang jatuh sebagai pickup lengkap dengan sisa amunisi magazine-nya).
    /// Diambil dengan E. Jika kedua slot penuh muncul "slot senjata penuh": pemain membuang senjata lewat inventory dulu.
    /// Senjata buangan hanya bisa diambil lagi selama pemain belum melewati checkpoint berikutnya (GDD A.4). Respawn
    /// (GDD A.8): pickup yang muncul setelah checkpoint terakhir dihapus, karena senjata pemain ikut dipulihkan.
    /// </summary>
    public class WeaponPickup : Interactable, ICheckpointState
    {
        [SerializeField] SpriteRenderer sprite;

        RangedWeaponData data;
        int ammo;
        bool dropped;
        bool existedAtSave;
        bool savedActive = true;

        public RangedWeaponData Data => data;
        public int Ammo => ammo;
        public override bool CanInteract => data != null;

        public void Init(RangedWeaponData weapon, int ammoInMagazine)
        {
            data = weapon;
            ammo = ammoInMagazine;
            dropped = true;
            sprite.sprite = weapon.worldSprite != null ? weapon.worldSprite : weapon.icon;
        }

        public override void Interact(GameObject player)
        {
            var weapons = player.GetComponent<PlayerWeapons>();
            if (weapons == null || data == null) return;
            if (!weapons.TryAddWeapon(data, ammo))
            {
                HintBanner.Show(WeaponFullMessage);
                return;
            }
            GameAudio.Play(SfxId.WeaponPickup);
            HintBanner.Show($"{data.weaponName} diambil (tombol {weapons.KeyOf(data)})");
            gameObject.SetActive(false);
        }

        /// <summary>Notifikasi "slot senjata penuh" (GDD A.4, 6.5) dengan petunjuk cara membuang senjata (GDD 6.6).</summary>
        public const string WeaponFullMessage = "Slot senjata penuh! Buka inventory (Tab), buang senjata (G), lalu tekan E";

        public void SaveState()
        {
            if (dropped) { Destroy(gameObject); return; } // senjata buangan hilang setelah checkpoint berikutnya (GDD A.4)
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
