using System.Linq;
using LastResistance.Inventory;
using LastResistance.Weapons;

namespace LastResistance.Meta
{
    /// <summary>
    /// Mengambil dan memasang bekal pemain (GDD 2: storage, amunisi di magazine, tingkat senjata, amunisi khusus) untuk
    /// disimpan per arena. Item dan amunisi khusus dicatat dengan nama asetnya.
    /// </summary>
    public static class LoadoutSnapshot
    {
        public static Loadout Capture(PlayerWeapons weapons, PlayerStorage storage)
        {
            var l = new Loadout { weaponLevel = weapons.WeaponLevel };
            var s1 = weapons.GetRanged(0); var s2 = weapons.GetRanged(1);
            if (s1 != null) l.magazine = s1.ammoInMagazine;
            if (s2 != null && s2.special != null) { l.special = s2.special.name; l.specialMagazine = s2.ammoInMagazine; }
            for (int i = 0; i < storage.SlotCount; i++)
            {
                var slot = storage.GetSlot(i);
                if (slot != null) l.storage.Add(new StackEntry { item = slot.item.name, count = slot.count });
            }
            return l;
        }

        public static void Apply(Loadout l, PlayerWeapons weapons, PlayerStorage storage)
        {
            if (l == null) return;
            var items = l.storage.Select(e => (storage.Catalog.items.FirstOrDefault(it => it != null && it.name == e.item), e.count))
                                 .Where(e => e.Item1 != null).ToList();
            storage.ImportSlots(items);
            weapons.ApplyLoadout(l.weaponLevel, l.magazine, l.special, l.specialMagazine);
        }
    }
}
