using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Player;
using UnityEngine;

// Uji lompat penuh di scene yang sedang dimainkan. Kecepatan awal lompat dan gravitasi sama dengan PlayerMovement
// (PlayerData.JumpVelocityForHeight(maxJumpHeight)), gerak samping 5,5 tile/detik lewat jalur knockback (v.x ditetapkan).
// route: "x,y;dir,moveMs;dir,moveMs;..." — pemain dipindah ke (x,y), setiap langkah: lompat penuh sambil bergerak
// ke arah dir (-1, 0, 1) selama moveMs, lalu tunggu mendarat.
public static class ProbeJump
{
    const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Instance;

    public static async Task<string> Run(string route)
    {
        var parts = route.Split(';');
        var start = parts[0].Split(',').Select(float.Parse).ToArray();
        var player = Object.FindAnyObjectByType<PlayerMovement>();
        var t = typeof(PlayerMovement);
        var data = (PlayerData)t.GetField("data", F).GetValue(player);
        var body = player.GetComponent<Rigidbody2D>();
        var col = player.GetComponent<Collider2D>();
        var hp = player.GetComponent<LastResistance.Health.PlayerHealth>();
        player.Teleport(new Vector2(start[0], start[1]));
        await Task.Delay(700);
        var sb = new StringBuilder($"mulai kaki {col.bounds.min.y:0.00} ");
        foreach (var step in parts.Skip(1))
        {
            var v = step.Split(',').Select(float.Parse).ToArray();
            if (v[0] == 9f) { await Task.Delay((int)v[1]); sb.Append($"| tunggu x {player.transform.position.x:0.0} kaki {col.bounds.min.y:0.00} "); continue; }
            t.GetField("knockbackVelocityX", F).SetValue(player, v[0] * data.moveSpeed);
            t.GetField("knockbackUntil", F).SetValue(player, Time.time + v[1] / 1000f);
            body.linearVelocity = new Vector2(v[0] * data.moveSpeed, data.JumpVelocityForHeight(data.maxJumpHeight, Time.fixedDeltaTime));
            float peak = -99f;
            for (int ms = 0; ms < v[1] + 700; ms += 20) { await Task.Delay(20); peak = Mathf.Max(peak, col.bounds.min.y); }
            sb.Append($"| x {player.transform.position.x:0.0} kaki {col.bounds.min.y:0.00} puncak {peak:0.00} tanah {player.IsGrounded} ");
        }
        sb.Append($"| HP {hp.CurrentHP}");
        return sb.ToString();
    }
}
