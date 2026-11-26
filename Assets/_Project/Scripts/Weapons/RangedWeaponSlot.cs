using System;

namespace LastResistance.Weapons
{
    /// <summary>Satu senjata tembak yang dibawa: datanya dan isi magazine saat ini.</summary>
    [Serializable]
    public class RangedWeaponSlot
    {
        public RangedWeaponData data;
        public int ammoInMagazine;

        public RangedWeaponSlot(RangedWeaponData data, int ammoInMagazine)
        {
            this.data = data;
            this.ammoInMagazine = ammoInMagazine;
        }

        public RangedWeaponSlot Clone() => new RangedWeaponSlot(data, ammoInMagazine);
    }
}
