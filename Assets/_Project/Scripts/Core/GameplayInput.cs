using UnityEngine.InputSystem;

namespace LastResistance.Core
{
    /// <summary>
    /// Menyalakan/mematikan input gameplay (peta aksi "Gameplay"). Dimatikan saat pause, settings, dan Game Over
    /// agar tombol tembak, lompat, dan lainnya tidak bekerja di balik layar menu. Peta "System" (Esc) tetap aktif.
    /// </summary>
    public static class GameplayInput
    {
        public static void SetEnabled(bool enabled)
        {
            var map = InputSystem.actions.FindActionMap("Gameplay", true);
            if (enabled) map.Enable(); else map.Disable();
        }
    }
}
