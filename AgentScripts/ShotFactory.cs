using System.Threading.Tasks;
using LastResistance.Player;
using UnityEngine;
// Rex di depan / di dalam pintu pabrik (pintu keluar area 1), lalu bekukan untuk screenshot.
public static class ShotFactory
{
    public static async Task<string> Run(float x)
    {
        foreach (var m in Object.FindObjectsByType<LastResistance.Enemies.Mutant>(FindObjectsSortMode.None)) m.gameObject.SetActive(false);
        var mv = Object.FindAnyObjectByType<PlayerMovement>();
        mv.Teleport(new Vector2(x, 1.02f));
        float e = Time.realtimeSinceStartup + 1.5f; while (Time.realtimeSinceStartup < e) await Task.Yield();
        Debug.Break();
        return $"Rex x {mv.transform.position.x:0.0}, kamera x {Camera.main.transform.position.x:0.0}";
    }
}
