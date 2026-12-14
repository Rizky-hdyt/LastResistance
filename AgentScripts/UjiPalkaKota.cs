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
// Ruang rahasia Kota: dari lantai atas naiki tangga palka (W), lalu tekan E di atas untuk keluar ke atap radio.
public static class UjiPalkaKota
{
    static async Task Wait(float s) { float end = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < end) await Task.Yield(); }
    public static async Task<string> Run()
    {
        var log = new StringBuilder();
        EditorApplication.isPaused = false;
        LastResistance.Meta.PlayerSession.Username = null;
        SceneManager.LoadScene("Level1_RuinedCity"); await Wait(3f);
        foreach (var mb in Object.FindObjectsByType<MonoBehaviour>())
            if (mb is LastResistance.Enemies.Zombie || mb is LastResistance.Enemies.Soldier || mb is FallingDebris) mb.gameObject.SetActive(false);
        var player = Object.FindAnyObjectByType<PlayerMovement>();
        var col = player.GetComponent<Collider2D>();
        var ld = Object.FindObjectsByType<Ladder>().Where(l => l.transform.position.x > 190f).OrderBy(l => l.CenterX).First();
        var mission = Object.FindAnyObjectByType<SecretMission>();
        player.Teleport(new Vector2(ld.CenterX, ld.Bottom + 0.6f)); await Wait(0.5f);
        log.AppendLine($"Tangga {ld.name} {ld.Bottom:0.##}..{ld.Top:0.##}; pemain kaki {col.bounds.min.y:0.##}, di dalam ruang {mission.PlayerInside}");
        var kb = InputSystem.GetDevice<Keyboard>();
        InputSystem.QueueStateEvent(kb, new KeyboardState(Key.W));
        await Wait(3f);
        log.AppendLine($"Sesudah W 3 detik: kaki {col.bounds.min.y:0.##}, kepala {col.bounds.max.y:0.##}, memanjat {player.IsClimbing}");
        InputSystem.QueueStateEvent(kb, new KeyboardState(Key.W, Key.E));
        await Wait(0.2f);
        InputSystem.QueueStateEvent(kb, new KeyboardState());
        await Wait(1.2f);
        log.AppendLine($"Sesudah E: pemain di {(Vector2)player.transform.position}, di dalam ruang {mission.PlayerInside}, grounded {player.IsGrounded}");
        EditorApplication.isPaused = true;
        return log.ToString();
    }
}
