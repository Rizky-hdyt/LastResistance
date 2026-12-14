using System;
using System.Collections.Generic;

namespace LastResistance.Meta
{
    // Bentuk data file simpan lokal (GDD A.1, A.8, 2 Game Design Definitions, revisi 9 Desember 2026). Bukan MonoBehaviour,
    // jadi beberapa kelas data boleh berada di satu file. Disimpan sebagai JSON oleh SaveSystem.

    /// <summary>Isi file simpan: progres per username + karakter, dan Time Record semua pemain di perangkat ini.</summary>
    [Serializable]
    public class SaveFile
    {
        public int version = 1;
        public List<ProgressProfile> profiles = new List<ProgressProfile>();
        public List<TimeEntry> times = new List<TimeEntry>();
    }

    /// <summary>Progres satu username dengan satu karakter: arena yang terbuka dan bekal saat masuk tiap arena.</summary>
    [Serializable]
    public class ProgressProfile
    {
        public string username;
        public string character;
        public List<string> unlocked = new List<string>();
        public List<Loadout> loadouts = new List<Loadout>();
        /// <summary>Arena yang ruang rahasianya pernah ditemukan saat area itu diselesaikan (menu Pilih Map, 14 Desember 2026,
        /// usulan). File simpan lama tanpa daftar ini tetap terbaca (daftar kosong).</summary>
        public List<string> secrets = new List<string>();
    }

    /// <summary>
    /// Bekal saat masuk satu arena (GDD 2): isi storage, isi magazine, tingkat senjata, dan amunisi khusus. Key item tidak
    /// dibawa ke area berikutnya (GDD 2), jadi tidak disimpan.
    /// </summary>
    [Serializable]
    public class Loadout
    {
        public string arena;
        public int weaponLevel;
        public int magazine;
        public string special;      // nama aset SpecialAmmoData slot 2, kosong jika slot 2 kosong
        public int specialMagazine;
        public List<StackEntry> storage = new List<StackEntry>();
    }

    [Serializable]
    public class StackEntry
    {
        public string item;         // nama aset ItemData
        public int count;
    }

    /// <summary>Satu Time Record (GDD A.8): split time satu area, atau waktu total (arena = SaveSystem.TotalId).</summary>
    [Serializable]
    public class TimeEntry
    {
        public string username;
        public string character;
        public string arena;
        public float seconds;
    }
}
