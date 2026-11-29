using System.Threading.Tasks;
using LastResistance.Bosses;
using LastResistance.Health;
using LastResistance.Player;
using UnityEngine;
// Untuk screenshot Brute: pindahkan pemain, tunggu aksi tertentu (opsional: atur fase/HP), lalu jeda Editor.
public static class ShotBrute
{
    static async Task Wait(float s) { float e = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < e) await Task.Yield(); }
    public static async Task<string> Run(float playerX, string action, float extraDelay, int setPhase)
    {
        UnityEditor.EditorApplication.isPaused = false;
        var b = Object.FindAnyObjectByType<MutatedBrute>();
        var hp = Object.FindAnyObjectByType<PlayerHealth>();
        if (playerX > 0) hp.GetComponent<PlayerMovement>().Teleport(new Vector2(playerX, 1f));
        if (setPhase > 0 && b.Phase < setPhase)
        {
            float frac = setPhase == 2 ? 0.6f : 0.3f;
            b.TakeHit(b.HP - Mathf.FloorToInt(b.MaxHP * frac), hp.transform.position, LastResistance.Combat.HitKind.Ranged);
            await Wait(1.2f);
        }
        float until = Time.realtimeSinceStartup + 20f;
        while (action != "" && b.CurrentAction != action && Time.realtimeSinceStartup < until) { if (hp.CurrentHP < 70) hp.RestoreFull(); await Task.Yield(); }
        await Wait(extraDelay);
        hp.RestoreFull();
        UnityEditor.EditorApplication.isPaused = true;
        return $"aksi {b.CurrentAction}, fase {b.Phase}, HP {b.HP}, x {b.transform.position.x:0.0}";
    }
}
