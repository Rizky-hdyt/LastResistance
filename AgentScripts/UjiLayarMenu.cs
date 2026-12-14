using System.Linq;
using System.Threading.Tasks;
using LastResistance.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
// Siapkan layar UI baru untuk tangkapan layar (14 Desember 2026), lalu jeda Editor. Argumen: pilih | pilih2 | ranking | pause | hasil
public static class UjiLayarMenu
{
    static async Task Wait(float s) { float end = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < end) await Task.Yield(); }
    public static async Task<string> Run(string mode)
    {
        EditorApplication.isPaused = false;
        string info = "";
        if (mode.StartsWith("pilih"))
        {
            SceneManager.LoadScene("LevelSelect"); await Wait(1.2f);
            var menu = Object.FindAnyObjectByType<ArenaSelectMenu>();
            if (mode == "pilih2")
            {
                var card = GameObject.Find("Kartu_3");
                EventSystem.current.SetSelectedGameObject(card); await Wait(0.3f);
            }
            info = "selected " + EventSystem.current.currentSelectedGameObject?.name;
        }
        else if (mode == "ranking") { SceneManager.LoadScene("Ranking"); await Wait(1.2f); }
        else
        {
            SceneManager.LoadScene("Level1_RuinedCity"); await Wait(5f);
            if (mode == "pause") { Object.FindAnyObjectByType<PauseMenu>().Pause(); await Wait(0.3f); }
            else
            {
                var area = LastResistance.Level.AreaContext.Current.Data;
                Object.FindAnyObjectByType<AreaResultPanel>(FindObjectsInactive.Include).Show(area, 135.51f, 135.51f, false, 0);
                await Wait(1.2f);
            }
        }
        EditorApplication.isPaused = true;
        return "siap " + mode + " " + info;
    }
}
