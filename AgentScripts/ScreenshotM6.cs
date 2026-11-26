using System.Linq;
using System.Threading.Tasks;
using LastResistance.Combat;
using LastResistance.Enemies;
using LastResistance.Health;
using LastResistance.Player;
using UnityEngine;

// Pose untuk screenshot M6 (Editor dijeda dengan Debug.Break agar momen tertangkap).
public static class ScreenshotM6
{
    static async Task W(float s) { float e = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < e) await Task.Yield(); }

    public static async Task<string> Approach()
    {
        var move = Object.FindAnyObjectByType<PlayerMovement>();
        move.Teleport(new Vector2(60.2f, 1.02f));
        await W(0.75f);
        Debug.Break();
        var m1 = Object.FindObjectsByType<Mutant>(FindObjectsInactive.Exclude).OrderBy(m => m.transform.position.x).First();
        return $"Mutant_1 {m1.CurrentState} x={m1.transform.position.x:0.0}";
    }

    public static async Task<string> Rage()
    {
        var move = Object.FindAnyObjectByType<PlayerMovement>();
        move.GetComponent<PlayerHealth>().RestoreFull();
        var ms = Object.FindObjectsByType<Mutant>(FindObjectsInactive.Exclude).OrderBy(m => m.transform.position.x).ToArray();
        var m2 = ms[1];
        m2.TakeHit(24, m2.transform.position, HitKind.Ranged);
        move.Teleport(new Vector2(m2.transform.position.x + 3.5f, 1.02f));
        await W(0.35f);
        Debug.Break();
        return $"Mutant_2 {m2.CurrentState} HP {m2.HP} amuk={m2.IsRaging}";
    }
}
