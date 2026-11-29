using System.Reflection;
using System.Threading.Tasks;
using LastResistance.Bosses;
using UnityEngine;
using UnityEngine.SceneManagement;
// Brute yang kalah: animasi kalah (1,66 s), tergeletak, memudar, lalu hilang dari arena.
public static class TestBossCorpse
{
    static async Task W(float s) { float e = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < e) await Task.Yield(); }
    public static async Task<string> Run()
    {
        SceneManager.LoadScene("Level1_RuinedCity"); await W(1.5f);
        var b = Object.FindAnyObjectByType<MutatedBrute>();
        var sr = b.transform.Find("Visual").GetComponent<SpriteRenderer>();
        b.BeginBattle(); await W(0.5f);
        typeof(MutatedBrute).GetMethod("Die", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(b, null);
        string log = "";
        await W(1.0f); log += $"1,0 s: tampil {sr.gameObject.activeInHierarchy}, alpha {sr.color.a:0.00}; ";
        await W(2.0f); log += $"3,0 s: tampil {sr.gameObject.activeInHierarchy}, alpha {sr.color.a:0.00}; ";
        await W(0.4f); log += $"3,4 s: tampil {sr.gameObject.activeInHierarchy}, alpha {sr.color.a:0.00}; ";
        await W(0.5f); log += $"3,9 s: tampil {sr.gameObject.activeInHierarchy}, hilang {b.CorpseGone}, collider {b.GetComponent<Rigidbody2D>().simulated}";
        return log;
    }
}
