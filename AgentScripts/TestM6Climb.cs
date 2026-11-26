using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Combat;
using LastResistance.Enemies;
using LastResistance.Health;
using LastResistance.Player;
using UnityEngine;

// Uji GDD 5.1 (revisi): Mutant yang sedang mengejar melompati puing rendah (≤ 2 tile),
// tetapi tidak memanjat dinding tinggi (dinding ujung level 12 tile).
public static class TestM6Climb
{
    static async Task W(float s) { float e = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < e) await Task.Yield(); }

    public static async Task<string> Run()
    {
        var sb = new StringBuilder();
        var move = Object.FindAnyObjectByType<PlayerMovement>();
        var hp = move.GetComponent<PlayerHealth>();
        var ms = Object.FindObjectsByType<Mutant>(FindObjectsInactive.Exclude).OrderBy(m => m.transform.position.x).ToArray();
        var m2 = ms[1]; var m3 = ms[2];

        // 1. Mutant_2 melihat Rex (x 81), lalu Rex bersembunyi di balik puing x 78–80.
        hp.RestoreFull();
        move.Teleport(new Vector2(81.5f, 1.02f));
        await W(0.15f);
        string st = m2.CurrentState.ToString();
        move.Teleport(new Vector2(76.5f, 1.02f));
        int hp0 = hp.CurrentHP;
        float maxY = 0f, minX = 99f;
        float end = Time.realtimeSinceStartup + 4f;
        while (Time.realtimeSinceStartup < end)
        {
            maxY = Mathf.Max(maxY, m2.transform.position.y);
            minX = Mathf.Min(minX, m2.transform.position.x);
            await Task.Yield();
        }
        sb.AppendLine($"Mutant_2 ({st}) mengejar Rex ke balik puing: kaki naik sampai y={maxY:0.00} (puncak puing 1,22), mencapai x={minX:0.00} (puing x 78–80), HP Rex {hp0} → {hp.CurrentHP}");

        // 2. Rex di atas dinding ujung level (x 91, puncak y 13); Mutant_3 sudah mengejar.
        foreach (var m in ms) m.RestoreState();
        hp.RestoreFull();
        m3.TakeHit(1, m3.transform.position, HitKind.Ranged); // memicu kejar
        move.Teleport(new Vector2(91f, 14.1f));
        float maxY3 = 0f;
        end = Time.realtimeSinceStartup + 2.5f;
        while (Time.realtimeSinceStartup < end) { maxY3 = Mathf.Max(maxY3, m3.transform.position.y); await Task.Yield(); }
        sb.AppendLine($"Dinding 12 tile: Mutant_3 ({m3.CurrentState}) kaki tertinggi y={maxY3:0.00} di x={m3.transform.position.x:0.00} (harap tetap ±0, tidak memanjat)");

        foreach (var m in ms) m.RestoreState();
        move.Teleport(new Vector2(3f, 1.02f));
        return sb.ToString();
    }
}
