using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace LastResistance.Meta
{
    /// <summary>
    /// Simpan lokal (GDD A.1, A.8, Design Guidelines 1, revisi 9 Desember 2026): Time Record dan Ranking, serta progres
    /// arena per username + karakter. Satu file JSON di Application.persistentDataPath, tanpa internet. Progres disimpan
    /// hanya saat pemain melewati pintu keluar area (AreaExit), bukan di checkpoint.
    /// </summary>
    public static class SaveSystem
    {
        /// <summary>Penanda waktu total di daftar Time Record.</summary>
        public const string TotalId = "Total";
        const string FileName = "lastresistance_save.json";

        static SaveFile data;

        public static string FilePath => Path.Combine(Application.persistentDataPath, FileName);

        static SaveFile Data
        {
            get
            {
                if (data != null) return data;
                try { data = File.Exists(FilePath) ? JsonUtility.FromJson<SaveFile>(File.ReadAllText(FilePath)) : null; }
                catch (Exception e) { Debug.LogWarning("File simpan tidak bisa dibaca, mulai baru: " + e.Message); }
                data ??= new SaveFile();
                return data;
            }
        }

        static void Write()
        {
            try { File.WriteAllText(FilePath, JsonUtility.ToJson(Data, true)); }
            catch (Exception e) { Debug.LogWarning("File simpan tidak bisa ditulis: " + e.Message); }
        }

        static bool Same(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

        // ---------- Progres ----------

        public static ProgressProfile GetProfile(string username, string character) =>
            Data.profiles.FirstOrDefault(p => Same(p.username, username) && p.character == character);

        /// <summary>Username + karakter ini punya progres (sudah pernah menyelesaikan minimal satu area).</summary>
        public static bool HasProgress(string username, string character)
        {
            var p = GetProfile(username, character);
            return p != null && p.unlocked.Count > 0;
        }

        public static bool IsUnlocked(string username, string character, string arena)
        {
            var p = GetProfile(username, character);
            return p != null && p.unlocked.Contains(arena);
        }

        public static Loadout GetLoadout(string username, string character, string arena) =>
            GetProfile(username, character)?.loadouts.FirstOrDefault(l => l.arena == arena);

        /// <summary>
        /// Pintu keluar area dilewati: arena berikutnya terbuka dan bekalnya disimpan (GDD 2). Arena pertama selalu dianggap
        /// terbuka. Jika arena sesudahnya sudah punya bekal, bekal itu diganti dengan yang baru (usulan).
        /// </summary>
        public static void SaveAreaCleared(string username, string character, string firstArena, string clearedArena, string nextArena, Loadout nextLoadout,
            bool secretFound = false)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(character)) return;
            var p = GetProfile(username, character);
            if (p == null) { p = new ProgressProfile { username = username, character = character }; Data.profiles.Add(p); }
            foreach (var a in new[] { firstArena, clearedArena, nextArena })
                if (!string.IsNullOrEmpty(a) && !p.unlocked.Contains(a)) p.unlocked.Add(a);
            if (p.secrets == null) p.secrets = new List<string>();
            if (secretFound && !string.IsNullOrEmpty(clearedArena) && !p.secrets.Contains(clearedArena)) p.secrets.Add(clearedArena);
            if (!string.IsNullOrEmpty(nextArena) && nextLoadout != null)
            {
                nextLoadout.arena = nextArena;
                p.loadouts.RemoveAll(l => l.arena == nextArena);
                p.loadouts.Add(nextLoadout);
            }
            Write();
        }

        /// <summary>Ruang rahasia arena ini pernah ditemukan (dicatat saat area selesai, usulan 14 Desember 2026).</summary>
        public static bool SecretFound(string username, string character, string arena)
        {
            var p = GetProfile(username, character);
            return p != null && p.secrets != null && p.secrets.Contains(arena);
        }

        /// <summary>Waktu terbaik username ini di satu arena (detik), atau -1 jika belum pernah menyelesaikannya.</summary>
        public static float BestTime(string username, string arena)
        {
            var mine = Data.times.Where(t => t.arena == arena && Same(t.username, username)).ToList();
            return mine.Count > 0 ? mine.Min(t => t.seconds) : -1f;
        }

        /// <summary>New Game: hapus progres username + karakter ini. Time Record tidak ikut terhapus (GDD 2).</summary>
        public static void DeleteProgress(string username, string character)
        {
            Data.profiles.RemoveAll(p => Same(p.username, username) && p.character == character);
            Write();
        }

        // ---------- Time Record dan Ranking ----------

        public static void AddTime(string username, string character, string arena, float seconds)
        {
            if (string.IsNullOrEmpty(username)) return;
            Data.times.Add(new TimeEntry { username = username, character = character, arena = arena, seconds = seconds });
            Write();
        }

        /// <summary>
        /// Top 10 lokal satu area atau Total (GDD A.8, 6.12): gabungan semua karakter, setiap username sekali dengan waktu
        /// terbaiknya (karakter yang dipakai pada waktu itu ikut ditampilkan).
        /// </summary>
        public static List<TimeEntry> Top(string arena, int count = 10) =>
            Data.times.Where(t => t.arena == arena)
                .GroupBy(t => t.username.ToLowerInvariant())
                .Select(g => g.OrderBy(t => t.seconds).First())
                .OrderBy(t => t.seconds).Take(count).ToList();

        /// <summary>Muat ulang dari disk (untuk uji).</summary>
        public static void Reload() => data = null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnPlay() => data = null;
    }
}
