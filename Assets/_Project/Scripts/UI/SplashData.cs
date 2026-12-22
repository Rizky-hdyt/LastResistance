using UnityEngine;

namespace LastResistance.UI
{
    /// <summary>
    /// Lama waktu layar pembuka dan loading (GDD 6.14). Satuan: detik. Sumber: Docs/Tabel-Data.md bagian 13.
    /// Semua nilai usulan.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Resistance/Splash Data", fileName = "SplashData")]
    public class SplashData : ScriptableObject
    {
        [Tooltip("Layar gelap menjadi terang di awal. Usulan: 0,6")]
        [Min(0f)] public float fadeInTime = 0.6f;

        [Tooltip("Waktu tercepat bar dari 0 ke 100% agar geraknya terlihat walau muatan sudah siap. Usulan: 1,5")]
        [Min(0f)] public float minBarTime = 1.5f;

        [Tooltip("Setelah bar penuh, masuk ke Main Menu sendiri jika tidak ada tombol ditekan. Usulan: 3")]
        [Min(0f)] public float autoContinueTime = 3f;

        [Tooltip("Layar menggelap sebelum Main Menu. Usulan: 0,4")]
        [Min(0f)] public float fadeOutTime = 0.4f;

        [Tooltip("Main Menu muncul dari gelap. Usulan: 0,6")]
        [Min(0f)] public float menuFadeInTime = 0.6f;

        [Tooltip("Satu kedipan tulisan \"TEKAN TOMBOL APA SAJA\" (tampil lalu hilang). Usulan: 1")]
        [Min(0.1f)] public float promptBlinkTime = 1f;

        [Tooltip("Volume suara angin, dikali volume efek suara dari Settings. Usulan: 0,8")]
        [Range(0f, 1f)] public float ambienceVolume = 0.8f;
    }
}
