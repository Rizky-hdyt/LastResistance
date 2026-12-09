using LastResistance.Core;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Pintu yang terbuka setelah semua tuas atau katup dalam kelompoknya diputar (GDD 5.3, puzzle katup gas Contaminated
    /// Zone). Jika diberi pintu keluar area, pintu itu ikut terbuka. Kondisinya mengikuti tuas, jadi ikut checkpoint.
    /// </summary>
    public class LeverGroupGate : MonoBehaviour
    {
        [SerializeField] Lever[] levers;
        [SerializeField] ArenaGate gate;
        [Tooltip("Pintu keluar area yang ikut terbuka (boleh kosong)")]
        [SerializeField] AreaExit exit;
        [Tooltip("Pesan saat semua katup sudah diputar (usulan)")]
        [SerializeField] string openedMessage = "Semua katup tertutup. Jalan terbuka";

        bool open;

        public bool IsOpen => open;

        void Update()
        {
            bool all = levers.Length > 0;
            foreach (var l in levers) if (l == null || !l.IsPulled) { all = false; break; }
            if (all == open) return;
            open = all;
            if (gate != null) gate.Set(!open, Time.timeSinceLevelLoad < 0.1f);
            if (exit != null) { if (open) exit.Unlock(); else exit.Lock(); }
            if (open && Time.timeSinceLevelLoad > 0.5f) LastResistance.UI.HintBanner.Show(openedMessage);
        }
    }
}
