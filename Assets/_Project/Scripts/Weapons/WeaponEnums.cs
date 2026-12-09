namespace LastResistance.Weapons
{
    /// <summary>Tingkat senjata (GDD A.4, revisi 9 Desember 2026: Common → Uncommon → Rare lewat kit upgrade).</summary>
    public enum WeaponRarity
    {
        Common,
        Uncommon,
        Rare,
        /// <summary>Tidak dipakai lagi sejak Unique Weapon diganti amunisi khusus. Nilai dibiarkan agar data lama tidak bergeser.</summary>
        Unique
    }

    /// <summary>
    /// Jenis amunisi. Setiap senjata memakai amunisinya sendiri (GDD A.4). Tiga nilai terakhir adalah amunisi khusus dari
    /// Secret Mission (revisi 9 Desember 2026, menggantikan amunisi Unique Weapon; nilai int sama dengan nama lamanya).
    /// </summary>
    public enum AmmoType
    {
        Pistol,
        Rifle,
        Shotgun,
        /// <summary>Amunisi Kejut (Shelter B-12): mendorong musuh dan menghentikan serangannya sesaat.</summary>
        Kejut,
        /// <summary>Amunisi Listrik (Hidden Armory): petir ke musuh di dekatnya, turret mati sesaat.</summary>
        Listrik,
        /// <summary>Amunisi CORE (CORE Laboratory): menembus semua musuh biasa dalam satu garis.</summary>
        Core
    }
}
