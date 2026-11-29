using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Combat;
using LastResistance.Enemies;
using LastResistance.Lives;
using UnityEngine;
using UnityEngine.SceneManagement;

// Mayat musuh memudar lalu hilang ±2 detik setelah kalah, dan muncul lagi saat respawn.
public static class TestCorpseFade
{
    static async Task W(float s) { float e = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < e) await Task.Yield(); }

    public static async Task<string> Run()
    {
        SceneManager.LoadScene("Level1_RuinedCity"); await W(1.5f);
        var sb = new StringBuilder(); int ok = 0, total = 0;
        void Check(bool c, string what) { total++; if (c) ok++; sb.AppendLine((c ? "OK   " : "GAGAL ") + what); }
        var mutant = Object.FindObjectsByType<Mutant>().First();
        var soldier = Object.FindObjectsByType<Soldier>().First(s => !s.IsReinforcement);
        foreach (var (name, comp) in new (string, MonoBehaviour)[] { ("Mutant", mutant), ("Soldier", soldier) })
        {
            var sr = comp.transform.Find("Visual").GetComponent<SpriteRenderer>();
            var dmg = (IDamageable)comp;
            for (int i = 0; i < 20 && sr.enabled && (name == "Mutant" ? !mutant.IsDead : !soldier.IsDead); i++) { dmg.TakeHit(999, comp.transform.position + Vector3.left, HitKind.Melee); await W(0.05f); }
            await W(1.0f);
            Check(sr.enabled && sr.color.a > 0.99f, $"{name} 1 detik setelah kalah: mayat masih terlihat (alpha {sr.color.a:0.00})");
            await W(0.75f);
            Check(sr.enabled && sr.color.a < 0.9f, $"{name} 1,75 detik: memudar (alpha {sr.color.a:0.00})");
            await W(0.45f);
            Check(!sr.enabled, $"{name} 2,2 detik: hilang dari map");
            ((ICheckpointState)comp).RestoreState();
            await W(0.1f);
            Check(sr.enabled && sr.color.a > 0.99f, $"{name} respawn: muncul lagi utuh");
        }
        sb.Insert(0, $"{ok}/{total} OK\n");
        return sb.ToString();
    }
}
