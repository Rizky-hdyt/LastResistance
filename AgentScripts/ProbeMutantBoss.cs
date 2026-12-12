using System.Text;
using System.Threading.Tasks;
using LastResistance.Bosses;
using LastResistance.Combat;
using UnityEngine;

// Play mode, Uji_Kota: beri damage ke boss Mutant Zombie dan catat aksi/fase selama beberapa detik. Tidak mengubah scene.
public static class ProbeMutantBoss
{
    public static async Task<string> Run(int damage, float seconds)
    {
        UnityEditor.EditorApplication.isPaused = false;
        var boss = Object.FindAnyObjectByType<MutantZombieBoss>();
        var sb = new StringBuilder();
        if (damage > 0)
        {
            bool ok = boss.TakeHit(damage, boss.transform.position, HitKind.Ranged);
            sb.Append($"TakeHit({damage}) diterima {ok} → HP {boss.HP} fase {boss.Phase}\n");
        }
        string last = "";
        float end = Time.realtimeSinceStartup + seconds;
        while (Time.realtimeSinceStartup < end)
        {
            string now = $"{boss.CurrentAction} f{boss.Phase}";
            if (now != last) { sb.Append($"{Time.time:0.00}s {now} x {boss.transform.position.x:0.0}\n"); last = now; }
            await Task.Yield();
        }
        int spores = Object.FindObjectsByType<BossSpore>(FindObjectsSortMode.None).Length;
        int waves = Object.FindObjectsByType<BossShockwave>(FindObjectsSortMode.None).Length;
        UnityEditor.EditorApplication.isPaused = true;
        sb.Append($"akhir: HP {boss.HP}, kalah {boss.IsDefeated}, spora aktif {spores}, gelombang aktif {waves}");
        return sb.ToString();
    }
}
