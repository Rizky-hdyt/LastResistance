using LastResistance.Inventory;
using UnityEngine;

namespace LastResistance.Weapons
{
    /// <summary>
    /// Satu jenis amunisi khusus dari Secret Mission (GDD 4.1, Tabel Data 3, revisi 9 Desember 2026). Dipakai lewat slot 2
    /// pada senjata tetap karakter. Damage mengikuti senjata dan tingkatnya; data ini hanya menambah efek. Di senjata
    /// otomatis (rifle Kai) efek dibatasi waktu agar tidak terlalu kuat. Semua nilai awal untuk playtest.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Resistance/Special Ammo Data", fileName = "SpecialAmmo_")]
    public class SpecialAmmoData : ScriptableObject
    {
        public AmmoType ammoType = AmmoType.Kejut;
        public string displayName = "Amunisi Kejut";
        [Tooltip("Item storage amunisi ini (satu slot storage, GDD A.5)")]
        public ItemData item;
        [Tooltip("Warna peluru dan label HUD (usulan tampilan)")]
        public Color tint = new Color(1f, 0.75f, 0.35f);

        [Header("Kejut (Tabel Data 3)")]
        [Tooltip("Jarak dorong untuk senjata satu tembakan per klik (shotgun Rex), tile: 3")]
        [Min(0f)] public float knockback = 0f;
        [Tooltip("Jarak dorong untuk senjata otomatis (rifle Kai), tile: 1")]
        [Min(0f)] public float knockbackAutomatic = 0f;
        [Tooltip("Musuh berhenti menyerang selama ini, detik: 0,6. Dorongan pada musuh yang sama tidak terjadi lagi selama " +
                 "musuh masih berhenti, jadi shotgun mendorong sekali per tembakan dan rifle paling sering sekali per 0,6 detik")]
        [Min(0f)] public float stunTime = 0.6f;
        [Tooltip("Lama gerak terdorong, detik. Usulan: 0,15 (dorongan 3 tile terlihat sebagai hentakan cepat)")]
        [Min(0.01f)] public float pushDuration = 0.15f;

        [Header("CORE (Tabel Data 3)")]
        [Tooltip("Peluru menembus semua musuh biasa sampai batas jangkauan; berhenti di boss, turret, dan dinding")]
        public bool pierce;

        [Header("Listrik (Tabel Data 3)")]
        [Tooltip("Jumlah musuh lain yang tersambar petir: 2 (0 = bukan Amunisi Listrik)")]
        [Min(0)] public int chainTargets = 0;
        [Tooltip("Jarak sambaran dari musuh yang terkena, tile: 3")]
        [Min(0f)] public float chainRange = 3f;
        [Tooltip("Damage setiap sambaran: 15")]
        [Min(0)] public int chainDamage = 15;
        [Tooltip("Senjata otomatis (rifle): sambaran paling sering sekali per jeda ini, detik: 0,6")]
        [Min(0f)] public float chainCooldownAutomatic = 0.6f;
        [Tooltip("Turret yang terkena mati selama ini, detik: 3 (0 = tidak mematikan turret)")]
        [Min(0f)] public float shockTime = 0f;
    }
}
