using System.Threading.Tasks;
using LastResistance.Bosses;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

// Play mode: buka scene uji map (jika belum), pindahkan Rex ke (x, y) unit, tunggu kamera menyusul, lalu jeda untuk screenshot.
public static class ShotUji
{
    public static async Task<string> Run(string scene, float x, float y, float wait)
    {
        UnityEditor.EditorApplication.isPaused = false;
        if (SceneManager.GetActiveScene().name != scene)
        {
            SceneManager.LoadScene(scene);
            float t = Time.realtimeSinceStartup + 4f; while (Time.realtimeSinceStartup < t) await Task.Yield();
        }
        var m = Object.FindAnyObjectByType<PlayerMovement>();
        if (x > -999f) m.Teleport(new Vector2(x, y));
        float e = Time.realtimeSinceStartup + wait; while (Time.realtimeSinceStartup < e) await Task.Yield();
        UnityEditor.EditorApplication.isPaused = true;
        var boss = Object.FindAnyObjectByType<MutantZombieBoss>();
        string b = boss != null ? $", boss {boss.CurrentAction} HP {boss.HP}/{boss.MaxHP} fase {boss.Phase} di ({boss.transform.position.x:0.0}, {boss.transform.position.y:0.0})" : "";
        var h = m.GetComponent<LastResistance.Health.PlayerHealth>();
        return $"{scene}: Rex ({m.transform.position.x:0.0}, {m.transform.position.y:0.0}) HP {h.CurrentHP}, grounded {m.IsGrounded}, kamera ({Camera.main.transform.position.x:0.0}, {Camera.main.transform.position.y:0.0}){b}";
    }
}
