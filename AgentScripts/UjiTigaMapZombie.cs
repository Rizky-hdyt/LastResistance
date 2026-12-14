using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Enemies;
using LastResistance.Player;
using LastResistance.UI;
using LastResistance.Weapons;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
// Uji 14 Desember 2026: zombie mati dengan 2 peluru rifle (tembakan sungguhan di Level 1 dan HP di tiap level), dan Area Selesai
// Level 3 membuka layar Ending. Argumen: zombie | akhir. Username dikosongkan agar tidak ada yang tersimpan.
public static class UjiTigaMapZombie
{
    static async Task Wait(float s) { float end = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < end) await Task.Yield(); }
    public static async Task<string> Run(string mode)
    {
        var log = new StringBuilder();
        EditorApplication.isPaused = false;
        LastResistance.Meta.PlayerSession.Username = null;
        if (mode == "zombie")
        {
            foreach (var scene in new[] { "Level1_RuinedCity", "Level2_Factory", "Level3_ContaminatedZone" })
            {
                SceneManager.LoadScene(scene); await Wait(2.5f);
                var z = Object.FindObjectsByType<Zombie>().First();
                log.AppendLine($"{scene}: HP zombie {z.MaxHP}, peluru rifle Common untuk mati: {Mathf.CeilToInt(z.MaxHP / 8f)}");
            }
            // Tembakan sungguhan: satu klik = satu peluru, hitung klik sampai zombie pertama Level 1 mati.
            SceneManager.LoadScene("Level1_RuinedCity"); await Wait(5f);
            var player = Object.FindAnyObjectByType<PlayerMovement>();
            var target = Object.FindObjectsByType<Zombie>().OrderBy(q => q.transform.position.x).First();
            foreach (var mb in Object.FindObjectsByType<MonoBehaviour>())
                if ((mb is Zombie && mb != target) || mb is Soldier || mb is LastResistance.Level.FallingDebris) mb.gameObject.SetActive(false);
            target.enabled = false; // zombie diam agar tidak menerjang selama uji
            player.Teleport((Vector2)target.transform.position + new Vector2(-4f, 0.5f)); await Wait(0.8f);
            var mouse = InputSystem.GetDevice<Mouse>();
            Vector2 screen = Camera.main.WorldToScreenPoint((Vector2)target.transform.position + Vector2.up * 1f);
            int shots = 0;
            while (!target.IsDead && shots < 6)
            {
                InputSystem.QueueStateEvent(mouse, new MouseState { position = screen, buttons = 1 }); await Wait(0.05f);
                InputSystem.QueueStateEvent(mouse, new MouseState { position = screen }); await Wait(0.4f);
                shots++;
            }
            log.AppendLine($"Tembak sungguhan Level 1: zombie mati {target.IsDead} setelah {shots} klik, peluru tersisa {player.GetComponent<PlayerWeapons>().ActiveRanged.ammoInMagazine}");
            return log.ToString();
        }
        SceneManager.LoadScene("Level3_ContaminatedZone"); await Wait(3f);
        var panel = Object.FindAnyObjectByType<AreaResultPanel>(FindObjectsInactive.Include);
        panel.Show(LastResistance.Level.AreaContext.Current.Data, 300f, 900f, true, 1);
        await Wait(1.2f);
        EditorApplication.isPaused = true;
        return "Area Selesai Level 3 tampil";
    }
}
