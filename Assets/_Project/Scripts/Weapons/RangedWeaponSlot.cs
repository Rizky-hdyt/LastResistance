using System;

namespace LastResistance.Weapons
{
    /// <summary>
    /// Satu slot senjata tembak: datanya (senjata tetap pada tingkat saat ini), jenis amunisi yang dipakai slot ini, dan isi
    /// magazine. Slot 1 memakai amunisi biasa senjata; slot 2 memakai senjata yang sama dengan amunisi khusus (GDD A.4).
    /// </summary>
    [Serializable]
    public class RangedWeaponSlot
    {
        public RangedWeaponData data;
        public int ammoInMagazine;
        /// <summary>Jenis amunisi slot ini (cadangan di storage dan reload).</summary>
        public AmmoType ammo;
        /// <summary>Amunisi khusus slot 2; null untuk slot amunisi biasa.</summary>
        public SpecialAmmoData special;

        public RangedWeaponSlot(RangedWeaponData data, int ammoInMagazine, SpecialAmmoData special = null)
        {
            this.data = data;
            this.ammoInMagazine = ammoInMagazine;
            this.special = special;
            ammo = special != null ? special.ammoType : data.ammoType;
        }

        public RangedWeaponSlot Clone() => new RangedWeaponSlot(data, ammoInMagazine, special);
    }
}
