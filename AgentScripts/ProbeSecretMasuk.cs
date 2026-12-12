using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using LastResistance.Level;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// Play mode: buka scene level, masuk pintu Secret Mission (Interact), laporkan posisi, kamera, cahaya global; keluar lagi lewat
// pintu keluar terdekat lalu laporkan lagi. inside=true: berhenti (jeda) saat masih di dalam untuk screenshot.
public static class ProbeSecretMasuk
{
    public static async Task<string> Run(string scene, bool stopInside)
    {
        UnityEditor.EditorApplication.isPaused = false;
        if (SceneManager.GetActiveScene().name != scene) { SceneManager.LoadScene(scene); await Wait(4f); }
        var m = Object.FindAnyObjectByType<PlayerMovement>();
        var light = Object.FindObjectsByType<Light2D>().First(l => l.lightType == Light2D.LightType.Global);
        var doors = Object.FindObjectsByType<SecretMissionDoor>();
        var f = typeof(SecretMissionDoor).GetField("entrance", BindingFlags.NonPublic | BindingFlags.Instance);
        var enter = doors.First(d => (bool)f.GetValue(d));
        m.Teleport((Vector2)enter.transform.position + Vector2.up);
        await Wait(0.5f);
        string before = $"luar: cahaya {light.color} x{light.intensity:0.00}";
        enter.Interact(m.gameObject);
        await Wait(1.5f);
        string inside = $"dalam: Rex ({m.transform.position.x:0.0}, {m.transform.position.y:0.0}), kamera ({Camera.main.transform.position.x:0.0}, {Camera.main.transform.position.y:0.0}), cahaya {light.color} x{light.intensity:0.00}";
        if (stopInside) { UnityEditor.EditorApplication.isPaused = true; return before + "\n" + inside; }
        var exit = doors.Where(d => !(bool)f.GetValue(d)).OrderBy(d => Vector2.Distance(d.transform.position, m.transform.position)).First();
        exit.Interact(m.gameObject);
        await Wait(1.5f);
        UnityEditor.EditorApplication.isPaused = true;
        return before + "\n" + inside + $"\nkeluar lewat {exit.name}: Rex ({m.transform.position.x:0.0}, {m.transform.position.y:0.0}), kamera ({Camera.main.transform.position.x:0.0}, {Camera.main.transform.position.y:0.0}), cahaya x{light.intensity:0.00}";
    }

    static async Task Wait(float s) { float e = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < e) await Task.Yield(); }
}
