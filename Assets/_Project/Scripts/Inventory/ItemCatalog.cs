using LastResistance.Weapons;
using UnityEngine;

namespace LastResistance.Inventory
{
    /// <summary>Daftar semua jenis item storage, untuk mencari item amunisi sesuai jenis senjata, medkit, dan granat.</summary>
    [CreateAssetMenu(menuName = "Last Resistance/Item Catalog", fileName = "ItemCatalog")]
    public class ItemCatalog : ScriptableObject
    {
        public ItemData[] items;

        public ItemData Ammo(AmmoType type)
        {
            foreach (var it in items) if (it != null && it.kind == ItemKind.Ammo && it.ammoType == type) return it;
            return null;
        }

        public ItemData First(ItemKind kind)
        {
            foreach (var it in items) if (it != null && it.kind == kind) return it;
            return null;
        }
    }
}
