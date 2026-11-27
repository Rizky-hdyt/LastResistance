using System.Threading.Tasks;
using LastResistance.Player;
using UnityEngine;
// Pindahkan Rex ke x (tile), tunggu kamera menyusul, lalu bekukan untuk screenshot.
public static class ShotAt
{
    public static async Task<string> Run(float x, float y)
    {
        var m = Object.FindAnyObjectByType<PlayerMovement>();
        m.Teleport(new Vector2(x, y));
        float e = Time.realtimeSinceStartup + 1.2f; while (Time.realtimeSinceStartup < e) await Task.Yield();
        Debug.Break();
        return $"Rex di ({m.transform.position.x:0.0}, {m.transform.position.y:0.0}), kamera ({Camera.main.transform.position.x:0.0}, {Camera.main.transform.position.y:0.0})";
    }
}
