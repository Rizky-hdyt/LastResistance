using System.Linq;
using System.Threading.Tasks;
using LastResistance.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Buka satu layar UI di Play mode lalu jeda untuk tangkapan layar (14 Desember 2026, pemeriksaan petunjuk tombol).
// Layar: menu, pengaturan, pilih, ranking, pause, gameover. Tidak ada yang disimpan.
public static class FotoUI
{
    static async Task Wait(float s) { float end = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < end) await Task.Yield(); }

    public static async Task<string> Run(string screen)
    {
        EditorApplication.isPaused = false;
        LastResistance.Meta.PlayerSession.Username = null;
        Time.timeScale = 1f;
        string scene = screen == "menu" || screen == "pengaturan" ? "MainMenu" : screen == "pilih" ? "LevelSelect" : screen == "ranking" ? "Ranking" : "Level1_RuinedCity";
        SceneManager.LoadScene(scene); await Wait(1.5f);
        if (screen == "pengaturan") Object.FindAnyObjectByType<SettingsMenu>(FindObjectsInactive.Include).Open();
        if (screen == "pause") Object.FindAnyObjectByType<PauseMenu>(FindObjectsInactive.Include).Pause();
        if (screen == "gameover")
        {
            var go = Object.FindAnyObjectByType<GameOverPanel>(FindObjectsInactive.Include);
            typeof(GameOverPanel).GetMethod("Show", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(go, null);
        }
        await Wait(0.5f);
        EditorApplication.isPaused = true;
        return screen + " siap difoto";
    }
}
