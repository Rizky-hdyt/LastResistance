using System.Collections.Generic;
using LastResistance.Core;
using LastResistance.Interaction;
using LastResistance.Inventory;
using LastResistance.Lives;
using LastResistance.UI;
using LastResistance.Weapons;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Peti senjata dengan isi tetap (GDD A.4, 4.3): senjata dengan magazine penuh + cadangan amunisi yang masuk storage.
    /// Peti senjata awal Ruined City: pistol + 1 magazine (Tabel Data 4). Jika kedua slot senjata penuh, muncul
    /// "slot senjata penuh" dan peti tetap tertutup. Isi yang tidak muat di storage tetap di dalam peti (GDD 4.3) dan bisa
    /// diambil lagi dengan E. Peti yang dibuka setelah checkpoint tertutup kembali saat respawn dengan isi yang sama.
    /// </summary>
    public class WeaponChest : Interactable, ICheckpointState
    {
        [SerializeField] RangedWeaponData weapon;
        [Tooltip("Cadangan amunisi yang masuk storage. Tabel Data 4: 1 magazine (pistol 12, rifle 30, shotgun 6)")]
        [Min(0)] [SerializeField] int reserveAmmo = 12;
        [Tooltip("Granat di dalam peti. USULAN (revisi 28 Nov 2026): peti rifle S3 berisi 3 granat sampai peti biasa dibuat")]
        [Min(0)] [SerializeField] int grenades;
        [SerializeField] SpriteRenderer sprite;
        [SerializeField] Sprite closedSprite;
        [SerializeField] Sprite openSprite;

        bool opened, weaponTaken;
        int ammoLeft, grenadesLeft;
        bool savedOpened, savedWeaponTaken;
        int savedAmmoLeft, savedGrenadesLeft;

        public bool IsOpened => opened;
        public RangedWeaponData Weapon => weapon;
        public override bool CanInteract => !weaponTaken || ammoLeft > 0 || grenadesLeft > 0;

        void Awake()
        {
            ammoLeft = reserveAmmo;
            grenadesLeft = grenades;
        }

        public override void Interact(GameObject player)
        {
            if (!CanInteract) return;
            var weapons = player.GetComponent<PlayerWeapons>();
            var storage = player.GetComponent<PlayerStorage>();
            if (weapons == null || storage == null) return;
            var got = new List<string>();

            if (!weaponTaken)
            {
                if (!weapons.TryAddWeapon(weapon, weapon.magazineSize))
                {
                    HintBanner.Show(WeaponPickup.WeaponFullMessage); // GDD A.4, 6.5
                    return;
                }
                weaponTaken = true;
                got.Add($"{weapon.weaponName} didapat (tombol {weapons.KeyOf(weapon)})");
                GameAudio.Play(SfxId.WeaponPickup);
            }

            string full = null;
            if (ammoLeft > 0)
            {
                var r = weapons.AddAmmo(weapon.ammoType, ammoLeft, out int added);
                ammoLeft -= added;
                if (added > 0) got.Add($"+{added} amunisi");
                full ??= FullText(r, storage.Catalog.Ammo(weapon.ammoType));
            }
            if (grenadesLeft > 0)
            {
                var item = storage.Catalog.First(ItemKind.Grenade);
                var r = storage.TryAdd(item, grenadesLeft, out int added);
                grenadesLeft -= added;
                if (added > 0) got.Add($"+{added} granat (Q)");
                full ??= FullText(r, item);
            }

            if (!opened) GameAudio.Play(SfxId.ChestOpen);
            SetOpened(true);
            string msg = string.Join(", ", got);
            if (full != null) msg = msg.Length > 0 ? $"{msg}. {full}" : full;
            if (msg.Length > 0) HintBanner.Show(msg);
        }

        // Pesan saat isi peti tidak muat (GDD A.4); sisanya tetap di dalam peti.
        static string FullText(PlayerStorage.AddResult r, ItemData item) => r switch
        {
            PlayerStorage.AddResult.StorageFull => "Storage penuh, sisa isi tetap di peti",
            PlayerStorage.AddResult.StackFull => $"{(item != null ? item.itemName : "Item")} penuh, sisa isi tetap di peti",
            PlayerStorage.AddResult.Partial => "Sebagian tidak muat, sisa isi tetap di peti",
            _ => null
        };

        void SetOpened(bool value)
        {
            opened = value;
            sprite.sprite = opened ? openSprite : closedSprite;
            SetPromptVisible(false);
        }

        public void SaveState()
        {
            savedOpened = opened;
            savedWeaponTaken = weaponTaken;
            savedAmmoLeft = ammoLeft;
            savedGrenadesLeft = grenadesLeft;
        }

        public void RestoreState()
        {
            weaponTaken = savedWeaponTaken;
            ammoLeft = savedAmmoLeft;
            grenadesLeft = savedGrenadesLeft;
            SetOpened(savedOpened);
        }
    }
}
