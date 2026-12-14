using System.Linq;
using System.Threading.Tasks;
using LastResistance.Level;
using LastResistance.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
// Level 3: pintu LAB membawa ke ruang boss SUBJECT-07, pintu keluar area di ujung kanan ruang itu (14 Desember 2026).
public static class UjiPintuLab
{
    static async Task Wait(float s) { float end = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < end) await Task.Yield(); }
    public static async Task<string> Run()
    {
        EditorApplication.isPaused = false;
        // Tanpa username, pintu keluar area tidak menyimpan Time Record dan progres (AreaExit.SaveProgress) ke file simpan pemain.
        LastResistance.Meta.PlayerSession.Username = null;
        SceneManager.LoadScene("Level3_ContaminatedZone"); await Wait(3f);
        foreach (var mb in Object.FindObjectsByType<MonoBehaviour>()) if (mb is LastResistance.Enemies.Zombie || mb is LastResistance.Enemies.Soldier) mb.gameObject.SetActive(false);
        var player = Object.FindAnyObjectByType<PlayerMovement>();
        var door = Object.FindObjectsByType<MapDoor>().First();
        var exit = Object.FindObjectsByType<AreaExit>(FindObjectsInactive.Include).First();
        var s = $"Pintu {door.name} di {(Vector2)door.transform.position}; pintu keluar area di {(Vector2)exit.transform.position}\n";
        player.Teleport((Vector2)door.transform.position + Vector2.up * 0.6f); await Wait(0.3f);
        await Wait(1.5f); // MapDoor memindahkan pemain saat masuk pemicunya
        s += $"Sesudah masuk pintu LAB: pemain di {(Vector2)player.transform.position}, grounded {player.IsGrounded}, kamera {(Vector2)Camera.main.transform.position}\n";
        player.Teleport((Vector2)exit.transform.position + Vector2.left * 0.2f + Vector2.up * 0.4f); await Wait(1.5f);
        s += $"Di pintu keluar area: area selesai {AreaExit.AreaFinished}";
        EditorApplication.isPaused = true;
        return s;
    }
}
