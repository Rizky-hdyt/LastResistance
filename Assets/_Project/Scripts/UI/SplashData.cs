using UnityEngine;

namespace LastResistance.UI
{
    /// <summary>
    /// Angka layar pembuka dan loading (GDD 6.14). Waktu dalam detik, jarak dalam piksel. Sumber: Docs/Tabel-Data.md bagian 13.
    /// Semua nilai usulan.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Resistance/Splash Data", fileName = "SplashData")]
    public class SplashData : ScriptableObject
    {
        [Tooltip("Layar gelap menjadi terang di awal. Usulan: 0,6")]
        [Min(0f)] public float fadeInTime = 0.6f;

        [Tooltip("Waktu tercepat bar dari 0 ke 100% agar geraknya terlihat walau muatan sudah siap. Usulan: 3 (sebelumnya 1,5)")]
        [Min(0f)] public float minBarTime = 3f;

        [Tooltip("Setelah bar penuh, masuk ke Main Menu sendiri jika tidak ada tombol ditekan. Usulan: 4 (sebelumnya 3)")]
        [Min(0f)] public float autoContinueTime = 4f;

        [Tooltip("Layar menggelap sebelum Main Menu. Usulan: 0,4")]
        [Min(0f)] public float fadeOutTime = 0.4f;

        [Tooltip("Main Menu muncul dari gelap. Usulan: 0,6")]
        [Min(0f)] public float menuFadeInTime = 0.6f;

        [Tooltip("Satu denyut tulisan \"TEKAN TOMBOL APA SAJA\" (terang, redup, terang). Usulan: 1,2 (sebelumnya 1)")]
        [Min(0.1f)] public float promptBlinkTime = 1.2f;

        [Tooltip("Volume suara angin, dikali volume efek suara dari Settings. Usulan: 0,8")]
        [Range(0f, 1f)] public float ambienceVolume = 0.8f;

        [Header("Logo (revisi 23 Desember 2026, usulan)")]
        [Min(0f)] public float logoDelay = 0.3f;
        [Tooltip("Lama jatuh setiap kata; kata kedua mulai saat kata pertama mendarat")]
        [Min(0f)] public float logoDropTime = 0.3f;
        [Min(0.01f)] public float logoShakeTime = 0.25f;
        [Min(0f)] public float logoShakePixels = 3f;
        [Tooltip("Jarak antar-kilau dan lama satu kilau")]
        [Min(0.1f)] public float logoGlintEvery = 3f;
        [Min(0.1f)] public float logoGlintTime = 0.7f;

        [Header("Bar (revisi 23 Desember 2026, usulan)")]
        [Tooltip("Lama kilau melintasi bar")]
        [Min(0.1f)] public float barGlintTime = 1.4f;
        [Min(0f)] public float tipPulseSpeed = 9f;

        [Header("Adegan Rex dan zombie (revisi 23 Desember 2026, usulan)")]
        [Min(1f)] public float runFps = 14f;
        [Min(1f)] public float idleFps = 6f;
        [Min(1f)] public float shotFps = 12f;
        [Min(1f)] public float zombieFps = 11f;
        [Min(1f)] public float fireFps = 10f;
        [Tooltip("Zombie tetap maju setelah bar penuh, piksel/detik")]
        [Min(0f)] public float zombieWalkSpeed = 26f;
        [Tooltip("Jeda antar-tembakan Rex")]
        [Min(0.05f)] public float shotInterval = 0.5f;
        [Min(1f)] public float tracerSpeed = 1100f;
        [Tooltip("Volume tembakan, dikali volume efek suara dari Settings")]
        [Range(0f, 1f)] public float shotVolume = 0.45f;
    }
}
