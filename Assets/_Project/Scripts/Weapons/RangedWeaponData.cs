using LastResistance.Core;
using UnityEngine;

namespace LastResistance.Weapons
{
    /// <summary>
    /// Angka satu senjata tembak pada rarity tertentu.
    /// Sumber: Tabel Data 3, GDD A.4 dan 4.1. Semua nilai awal untuk playtest.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Resistance/Ranged Weapon Data", fileName = "Weapon_")]
    public class RangedWeaponData : ScriptableObject
    {
        public string weaponName = "Pistol";
        public WeaponRarity rarity = WeaponRarity.Common;
        public AmmoType ammoType = AmmoType.Pistol;

        [Tooltip("Ikon 32×32 di HUD dan inventory (Art & Audio Guide 6)")]
        public Sprite icon;

        [Header("Tampilan (GDD 7.2: senjata dipegang 16 px pistol sampai 40 px rifle)")]
        [Tooltip("Badan atas karakter memegang senjata, 5 arah bidik: 0 atas, 1 diagonal atas, 2 depan, 3 diagonal bawah, 4 bawah " +
                 "(menghadap kanan, pivot = kaki). Dipasang di atas layer kaki")]
        public Sprite[] aimSprites = new Sprite[5];
        [Tooltip("Ujung laras tiap arah bidik, tile dari kaki (pivot sprite), menghadap kanan")]
        public Vector2[] aimMuzzles = new Vector2[5];
        [Tooltip("Gambar senjata tergeletak di tanah (pickup). Jika kosong memakai ikon")]
        public Sprite worldSprite;

        [Header("Audio (GDD 8.3, Tabel Data 15). Klip dan volume ada di SoundLibrary")]
        public SfxId fireSfx = SfxId.RifleFire;
        [Tooltip("Saat magazine baru masuk, bagian dari lama reload (0 = mulai, 1 = selesai). Usulan: 0,5")]
        [Range(0f, 1f)] public float reloadInsertAt = 0.5f;
        [Tooltip("Bunyi kokang mulai sekian detik sebelum reload selesai. Usulan: 0,25")]
        [Min(0f)] public float reloadDoneLead = 0.25f;

        [Header("Tembakan (Tabel Data 3)")]
        [Tooltip("Damage per peluru/butir")]
        [Min(0)] public int damagePerProjectile = 12;

        [Tooltip("Jumlah peluru/butir per tembakan. Shotgun lebih dari 1")]
        [Min(1)] public int projectilesPerShot = 1;

        [Tooltip("Sudut sebaran total, derajat. 0 untuk pistol dan rifle")]
        [Min(0f)] public float spreadAngle = 0f;

        [Tooltip("Jeda tembak, detik")]
        [Min(0f)] public float fireInterval = 0.3f;

        [Tooltip("Otomatis selama klik ditahan (rifle). Jika false, satu tembakan per klik")]
        public bool automatic;

        [Tooltip("Jangkauan, tile")]
        [Min(0f)] public float range = 10f;

        [Tooltip("Kecepatan peluru, tile/detik")]
        [Min(0f)] public float projectileSpeed = 20f;

        [Header("Amunisi dan reload (Tabel Data 3, GDD A.4)")]
        [Tooltip("Isi magazine")]
        [Min(1)] public int magazineSize = 12;

        [Tooltip("Lama reload, detik")]
        [Min(0f)] public float reloadTime = 2f;
    }
}
