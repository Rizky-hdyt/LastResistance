using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Level;
using LastResistance.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
// Semua tangga di ruang rahasia Level 1–3: dari dasar tahan W sampai berhenti, lalu tahan S kembali ke dasar.
public static class UjiSemuaTanggaRahasia
{
    static async Task Wait(float s) { float end = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < end) await Task.Yield(); }
    public static async Task<string> Run()
    {
        var log = new StringBuilder();
        EditorApplication.isPaused = false;
        LastResistance.Meta.PlayerSession.Username = null;
        var kb = InputSystem.GetDevice<Keyboard>();
        foreach (var scene in new[] { "Level1_RuinedCity", "Level2_Factory", "Level3_ContaminatedZone" })
        {
            SceneManager.LoadScene(scene); await Wait(3f);
            foreach (var mb in Object.FindObjectsByType<MonoBehaviour>())
                if (mb is LastResistance.Enemies.Zombie || mb is LastResistance.Enemies.Soldier || mb is FallingDebris) mb.gameObject.SetActive(false);
            foreach (var h in Object.FindObjectsByType<Hazard>()) h.enabled = false;
            var player = Object.FindAnyObjectByType<PlayerMovement>();
            var col = player.GetComponent<Collider2D>();
            foreach (var ld in Object.FindObjectsByType<Ladder>().Where(l => l.transform.position.x > 190f).OrderBy(l => l.CenterX))
            {
                player.Teleport(new Vector2(ld.CenterX, ld.Bottom + 0.6f)); await Wait(0.5f);
                InputSystem.QueueStateEvent(kb, new KeyboardState(Key.W));
                float t0 = Time.realtimeSinceStartup; bool climbed = false;
                while (Time.realtimeSinceStartup - t0 < 7f) { await Task.Yield(); if (player.IsClimbing) climbed = true; if (climbed && !player.IsClimbing) break; }
                InputSystem.QueueStateEvent(kb, new KeyboardState()); await Wait(0.3f);
                float top = col.bounds.min.y; bool topGround = player.IsGrounded, stillClimbing = player.IsClimbing;
                InputSystem.QueueStateEvent(kb, new KeyboardState(Key.S));
                await Wait((ld.Top - ld.Bottom) / player.Data.climbSpeed + 1f);
                InputSystem.QueueStateEvent(kb, new KeyboardState()); await Wait(0.3f);
                string ok = !stillClimbing && topGround && top > ld.Top - 1f ? "OK" : "MACET";
                log.AppendLine($"{scene} {ld.name} ({ld.Bottom:0.##}..{ld.Top:0.##}): naik → kaki {top:0.##} grounded {topGround} {ok}; turun → kaki {col.bounds.min.y:0.##} grounded {player.IsGrounded}");
            }
        }
        EditorApplication.isPaused = true;
        return log.ToString();
    }
}
