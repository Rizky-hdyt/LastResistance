using System.Linq;
using System.Threading.Tasks;
using LastResistance.Lives;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.SceneManagement;
// Setelah collider map lama dibuang: pemain berdiri di tiap checkpoint, titik kembali, dan titik awal; boss dan musuh tidak jatuh.
public static class CekPijakanRuntime
{
    static async Task Wait(float s) { float end = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < end) await Task.Yield(); }
    public static async Task<string> Run()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var scene in new[] { "Level1_RuinedCity", "Level2_Factory", "Level3_ContaminatedZone" })
        {
            SceneManager.LoadScene(scene); await Wait(2f);
            var player = Object.FindAnyObjectByType<PlayerMovement>();
            foreach (var mb in Object.FindObjectsByType<MonoBehaviour>())
                if (mb is LastResistance.Enemies.Zombie || mb is LastResistance.Enemies.Soldier || mb is LastResistance.Level.FallingDebris) mb.enabled = false;
            var spots = Object.FindObjectsByType<Checkpoint>(FindObjectsInactive.Include).Select(c => (c.name, (Vector2)c.transform.position))
                .Concat(Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).Where(t => t.name.StartsWith("TitikKembali") || t.name == "PlayerSpawn").Select(t => (t.name, (Vector2)t.position)))
                .ToList();
            sb.Append($"{scene}: ");
            foreach (var (n, p) in spots)
            {
                player.Teleport(p + Vector2.up * 0.5f); await Wait(0.6f);
                float drop = p.y - player.transform.position.y;
                if (!player.IsGrounded || drop > 0.6f) sb.Append($"[{n} di {p}: grounded {player.IsGrounded}, turun {drop:0.0}] ");
            }
            sb.Append($"{spots.Count} titik dicek. ");
            await Wait(1f);
            foreach (var mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include).Where(m => m is LastResistance.Bosses.IArenaBoss || m is LastResistance.Enemies.Zombie || m is LastResistance.Enemies.Soldier))
            {
                var rb = mb.GetComponent<Rigidbody2D>();
                if (rb != null && mb.transform.position.y < -2f) sb.Append($"[jatuh: {mb.name} y {mb.transform.position.y:0.0}] ");
            }
            sb.AppendLine();
        }
        return sb.ToString();
    }
}
