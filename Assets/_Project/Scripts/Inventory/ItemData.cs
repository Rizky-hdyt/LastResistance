using LastResistance.Weapons;
using UnityEngine;

namespace LastResistance.Inventory
{
    /// <summary>Jenis item storage (GDD A.5, 4.3).</summary>
    public enum ItemKind
    {
        Ammo,
        Medkit,
        Grenade,
        /// <summary>Keycard, fuse, item objektif: disimpan terpisah, tidak memakai slot storage (GDD A.4).</summary>
        Key
    }

    /// <summary>
    /// Satu jenis item yang bisa masuk storage 6 slot (GDD A.4, A.5, 4.3). Setiap jenis menempati satu slot dengan batas
    /// tumpukan sendiri: amunisi 60 per jenis, medkit 3, granat 5 (nilai awal GDD A.5).
    /// </summary>
    [CreateAssetMenu(menuName = "Last Resistance/Item Data", fileName = "Item_")]
    public class ItemData : ScriptableObject
    {
        [Tooltip("Nama di inventory dan pesan \"[nama item] penuh\"")]
        public string itemName = "Item";
        public ItemKind kind = ItemKind.Ammo;
        [Tooltip("Hanya untuk amunisi: jenis amunisi senjata yang diisi")]
        public AmmoType ammoType = AmmoType.Pistol;

        [Tooltip("Ikon di slot inventory dan HUD (Art & Audio Guide 6)")]
        public Sprite icon;
        [Tooltip("Gambar item tergeletak di tanah. Jika kosong memakai ikon")]
        public Sprite worldSprite;

        [Tooltip("Batas tumpukan dalam satu slot. GDD A.5: amunisi 60, medkit 3, granat 5")]
        [Min(1)] public int maxStack = 60;
    }
}
