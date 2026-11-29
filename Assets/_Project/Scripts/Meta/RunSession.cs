using System;
using System.Collections.Generic;
using UnityEngine;

namespace LastResistance.Meta
{
    /// <summary>
    /// Data satu sesi permainan (GDD 6.9 Area Result): total waktu sementara dari area yang sudah selesai dan jumlah
    /// Game Over di area yang sedang dimainkan. Hanya di memori: tidak disimpan saat game ditutup (tidak ada Continue).
    /// Bertahan saat scene dimuat ulang (Ulangi Area) karena statis.
    /// </summary>
    public static class RunSession
    {
        static string currentArea;
        static int gameOvers;

        /// <summary>Jumlah split time semua area yang sudah selesai pada sesi ini, detik.</summary>
        public static float TotalTime { get; private set; }

        /// <summary>Dipanggil saat Start Game di Main Menu: sesi baru dari nol.</summary>
        public static void StartNewRun()
        {
            TotalTime = 0f;
            currentArea = null;
            gameOvers = 0;
            chestRolls.Clear();
        }

        // Hasil undian jenis isi peti biasa per area (GDD 4.3): diundi sekali saat pertama kali masuk area, tetap sama
        // setelah mati, respawn, dan Game Over (Ulangi Area), agar Game Over tidak dipakai untuk mengundi ulang.
        static readonly Dictionary<string, int> chestRolls = new Dictionary<string, int>();

        /// <summary>Hasil undian peti <paramref name="key"/>; diundi dengan <paramref name="roll"/> hanya jika belum ada.</summary>
        public static int ChestRoll(string key, Func<int> roll)
        {
            if (!chestRolls.TryGetValue(key, out int value))
            {
                value = roll();
                chestRolls[key] = value;
            }
            return value;
        }

        public static void RegisterGameOver(string area)
        {
            if (currentArea != area) { currentArea = area; gameOvers = 0; }
            gameOvers++;
        }

        public static int GameOverCount(string area) => currentArea == area ? gameOvers : 0;

        /// <summary>Area selesai: split time ditambahkan ke total sementara, hitungan Game Over dimulai lagi di area berikutnya.</summary>
        public static void FinishArea(float splitTime)
        {
            TotalTime += splitTime;
            currentArea = null;
            gameOvers = 0;
            chestRolls.Clear(); // area berikutnya mengundi petinya sendiri
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnPlay() => StartNewRun(); // Editor tanpa domain reload: mulai bersih setiap Play
    }
}
