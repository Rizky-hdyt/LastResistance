using System.Linq;
using System.Threading.Tasks;
using LastResistance.Level;
using LastResistance.Player;
using UnityEditor;
using UnityEngine;
// Masuk Secret Mission lewat pintu di level utama, lalu keluar lewat pintu di ruang peti.
public static class ProbeSMDoors
{
    public static async Task<string> Run(float shotX, float shotY)
    {
        var player = Object.FindAnyObjectByType<PlayerMovement>();
        var doors = Object.FindObjectsByType<SecretMissionDoor>(FindObjectsSortMode.None);
        var entrance = doors.First(d => new SerializedObject(d).FindProperty("entrance").boolValue);
        var exit = doors.Where(d => !new SerializedObject(d).FindProperty("entrance").boolValue).OrderByDescending(d => d.transform.position.x).First();
        player.Teleport((Vector2)entrance.transform.position + new Vector2(-0.6f, 1.05f));
        await Task.Delay(300);
        entrance.Interact(player.gameObject);
        await Task.Delay(1500);
        string a = $"masuk → ({player.transform.position.x:0.0}, {player.transform.position.y:0.0})";
        player.Teleport((Vector2)exit.transform.position + new Vector2(-0.8f, 1.05f));
        await Task.Delay(500);
        exit.Interact(player.gameObject);
        await Task.Delay(1500);
        string b = $"keluar → ({player.transform.position.x:0.0}, {player.transform.position.y:0.0})";
        // Kembali ke dalam untuk screenshot.
        entrance.Interact(player.gameObject); await Task.Delay(1200);
        player.Teleport(new Vector2(shotX, shotY)); await Task.Delay(900);
        UnityEditor.EditorApplication.isPaused = true;
        return a + ", " + b;
    }
}
