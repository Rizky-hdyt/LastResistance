using UnityEngine;

namespace LastResistance.Meta
{
    /// <summary>
    /// Timer area (GDD A.8 Time Record): mulai saat pemain bisa mengendalikan karakter di awal area,
    /// berhenti saat pemain melewati pintu keluar area (revisi 9 Des 2026; Final Area: boss final kalah). Berhenti selama pause, settings, cutscene, dan Game Over
    /// (semuanya menghentikan Time.timeScale). Tetap berjalan saat pemain mati dan respawn.
    /// Saat Game Over → Ulangi Area, scene dimuat ulang sehingga timer kembali ke nol.
    /// </summary>
    public class AreaTimer : MonoBehaviour
    {
        public float Elapsed { get; private set; }
        public bool IsRunning { get; private set; }

        bool held;

        void Start() => IsRunning = !held;

        /// <summary>Tahan timer sampai pemain bisa mengendalikan karakter (misalnya selama animasi masuk level). Panggil di Awake.</summary>
        public void HoldUntilReady()
        {
            held = true;
            IsRunning = false;
        }

        /// <summary>Pemain mulai bisa mengendalikan karakter: timer berjalan.</summary>
        public void Release()
        {
            held = false;
            IsRunning = true;
        }

        void Update()
        {
            if (IsRunning) Elapsed += Time.deltaTime; // 0 saat timeScale 0
        }

        /// <summary>Hentikan timer (pintu keluar area dilewati). Split time disimpan ke Ranking oleh sistem Meta.</summary>
        public void Stop() => IsRunning = false;

        /// <summary>Format mm:ss.cc, misalnya 03:07.45.</summary>
        public static string Format(float seconds)
        {
            int total = Mathf.FloorToInt(seconds * 100f);
            return $"{total / 6000:00}:{total / 100 % 60:00}.{total % 100:00}";
        }
    }
}
