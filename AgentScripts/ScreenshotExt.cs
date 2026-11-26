using System.Linq;
using System.Threading.Tasks;
using LastResistance.Enemies;
using LastResistance.Level;
using LastResistance.Player;
using UnityEngine;

// Pose screenshot perpanjangan level. Mutant dinonaktifkan agar tidak mengganggu pose.
public static class ScreenshotExt
{
    static async Task W(float s) { float e = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < e) await Task.Yield(); }

    public static async Task<string> At(float x, float y)
    {
        foreach (var m in Object.FindObjectsByType<Mutant>(FindObjectsInactive.Exclude)) m.gameObject.SetActive(false);
        Object.FindAnyObjectByType<PlayerMovement>().Teleport(new Vector2(x, y));
        await W(0.5f);
        return $"Rex di ({x}, {y})";
    }

    public static async Task<string> DebrisWarning()
    {
        var d = Object.FindObjectsByType<FallingDebris>(FindObjectsInactive.Exclude).OrderBy(o => o.transform.position.x).First();
        d.RestoreState();
        Object.FindAnyObjectByType<PlayerMovement>().Teleport(new Vector2(d.transform.position.x - 0.3f, 1.02f));
        await W(0.55f);
        Debug.Break();
        return "tanda reruntuhan (Editor dijeda)";
    }
}
