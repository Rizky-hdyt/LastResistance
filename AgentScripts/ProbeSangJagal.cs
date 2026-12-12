using System.Text;
using System.Threading.Tasks;
using LastResistance.Bosses;
using LastResistance.Combat;
using LastResistance.Health;
using UnityEngine;

// Play mode, Uji_Pabrik: pindahkan pemain ke arena (opsional), beri damage ke Sang Jagal, lalu catat aksi, fase, dan damage
// yang diterima pemain selama beberapa detik. HP pemain dipulihkan tiap frame agar tidak mati. Tidak mengubah scene.
public static class ProbeSangJagal
{
    public static async Task<string> Run(bool enter, int damage, float seconds, float px, float py)
    {
        UnityEditor.EditorApplication.isPaused = false;
        var boss = Object.FindAnyObjectByType<SangJagalBoss>();
        var player = Object.FindAnyObjectByType<PlayerHealth>();
        var sb = new StringBuilder();
        if (boss == null || player == null) return "boss/pemain tidak ada (scene Uji_Pabrik belum dimuat?)";
        if (enter)
        {
            var rb = player.GetComponent<Rigidbody2D>();
            var p = px != 0f ? new Vector2(px, py) : new Vector2(66.5f, 1.6f);
            player.transform.position = p; rb.position = p; rb.linearVelocity = Vector2.zero;
            await Task.Delay(300);
        }
        if (damage > 0)
        {
            bool ok = boss.TakeHit(damage, boss.transform.position, HitKind.Ranged);
            sb.Append($"TakeHit({damage}) diterima {ok} → HP {boss.HP} fase {boss.Phase}\n");
        }
        int hits = 0, total = 0;
        void OnDamaged(int d) { hits++; total += d; sb.Append($"   pemain kena {d}\n"); }
        player.Damaged += OnDamaged;
        string last = "";
        float end = Time.realtimeSinceStartup + seconds;
        float t0 = Time.time;
        while (Time.realtimeSinceStartup < end)
        {
            string now = $"{boss.CurrentAction} f{boss.Phase}";
            if (now != last)
            {
                sb.Append($"{Time.time - t0:0.00}s {now} boss x {boss.transform.position.x:0.0} y {boss.transform.position.y:0.00}  pemain x {player.transform.position.x:0.0}\n");
                last = now;
            }
            if (player.CurrentHP < player.MaxHP / 2) player.Heal(player.MaxHP); // Heal tidak menghapus status kebal
            await Task.Yield();
        }
        player.Damaged -= OnDamaged;
        int zombies = Object.FindObjectsByType<LastResistance.Enemies.Zombie>().Length;
        UnityEditor.EditorApplication.isPaused = true;
        sb.Append($"akhir: HP boss {boss.HP}/{boss.MaxHP}, kalah {boss.IsDefeated}, pemain kena {hits}x total {total}, zombie di scene {zombies}, waktu game {Time.time - t0:0.0}s");
        return sb.ToString();
    }
}
