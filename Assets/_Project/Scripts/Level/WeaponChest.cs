using LastResistance.Interaction;
using LastResistance.Lives;
using LastResistance.UI;
using LastResistance.Weapons;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Peti senjata dengan isi tetap (GDD A.4, 4.3): senjata dengan magazine penuh + cadangan amunisi.
    /// Peti senjata awal Ruined City: pistol + 1 magazine (Tabel Data 4). Peti yang dibuka setelah checkpoint
    /// tertutup kembali saat respawn dengan isi yang sama (GDD 4.3). Jika kedua slot penuh, senjata yang sedang
    /// dipegang ditukar dan jatuh sebagai pickup (usulan, sampai inventory dibuat).
    /// </summary>
    public class WeaponChest : Interactable, ICheckpointState
    {
        [SerializeField] RangedWeaponData weapon;
        [Tooltip("Cadangan amunisi yang masuk storage. Tabel Data 4: 1 magazine (pistol 12, rifle 30, shotgun 6)")]
        [Min(0)] [SerializeField] int reserveAmmo = 12;
        [Tooltip("Granat di dalam peti. USULAN (revisi 28 Nov 2026): peti rifle S3 berisi 3 granat sampai storage dan peti biasa dibuat")]
        [Min(0)] [SerializeField] int grenades;
        [SerializeField] SpriteRenderer sprite;
        [SerializeField] Sprite closedSprite;
        [SerializeField] Sprite openSprite;

        bool opened;
        bool savedOpened;

        public bool IsOpened => opened;
        public RangedWeaponData Weapon => weapon;
        public override bool CanInteract => !opened;

        public override void Interact(GameObject player)
        {
            if (opened) return;
            var weapons = player.GetComponent<PlayerWeapons>();
            if (weapons == null) return;
            var result = weapons.Receive(weapon, weapon.magazineSize, DropPoint(player), out var replaced);
            if (result == PlayerWeapons.ReceiveResult.Full)
            {
                // Notifikasi slot penuh (GDD 4.2, 6.5). Pilihan lewat inventory menyusul; sementara pegang senjata yang mau ditukar.
                HintBanner.Show("Slot senjata penuh! Pegang senjata yang mau ditukar (2/3), lalu tekan E");
                return;
            }
            weapons.AddAmmo(weapon.ammoType, reserveAmmo);
            var grenadeBag = player.GetComponent<PlayerGrenade>();
            if (grenades > 0 && grenadeBag != null) grenadeBag.Add(grenades);
            SetOpened(true);
            LastResistance.Core.GameAudio.Play(LastResistance.Core.SfxId.ChestOpen);
            LastResistance.Core.GameAudio.Play(LastResistance.Core.SfxId.WeaponPickup);
            string extra = grenades > 0 ? $" + {grenades} granat (Q)" : "";
            HintBanner.Show(replaced != null ? $"{replaced.weaponName} ditukar dengan {weapon.weaponName}{extra}" : $"{weapon.weaponName} didapat (tombol {weapons.KeyOf(weapon)}){extra}");
        }

        // Senjata yang ditukar jatuh di depan kaki pemain, di atas tanah.
        static Vector2 DropPoint(GameObject player)
        {
            Vector2 p = player.transform.position;
            var hit = Physics2D.Raycast(p, Vector2.down, 4f, 1 << 6);
            return hit.collider != null ? hit.point : p + Vector2.down;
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
