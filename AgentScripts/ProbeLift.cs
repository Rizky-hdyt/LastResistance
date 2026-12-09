using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using LastResistance.Level;
using LastResistance.Player;
using UnityEngine;
// Naik lift (MovingPlatform) dari bawah ke atas, lalu lompat penuh ke arah dir selama moveMs.
public static class ProbeLift
{
    const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Instance;
    public static async Task<string> Run(string liftName, int dir, int moveMs)
    {
        var lift = Object.FindObjectsByType<MovingPlatform>(FindObjectsSortMode.None).First(m => m.name == liftName);
        var player = Object.FindAnyObjectByType<PlayerMovement>();
        var col = player.GetComponent<Collider2D>();
        var start = (Vector2)typeof(MovingPlatform).GetField("start", F).GetValue(lift);
        var travel = (Vector2)typeof(MovingPlatform).GetField("travel", F).GetValue(lift);
        float w = lift.GetComponent<BoxCollider2D>().size.x;
        // Tunggu lift di bawah dan sedang diam.
        for (int i = 0; i < 300 && !(Vector2.Distance(lift.transform.position, start) < 0.05f && lift.Velocity == Vector2.zero); i++) await Task.Delay(50);
        player.Teleport(new Vector2(start.x + w / 2f, start.y + 1.05f));
        float peakLift = 0f;
        for (int i = 0; i < 300 && Vector2.Distance(lift.transform.position, start + travel) > 0.05f; i++) { await Task.Delay(50); }
        await Task.Delay(200);
        string onTop = $"lift di atas y {lift.transform.position.y:0.00}, kaki pemain {col.bounds.min.y:0.00}";
        var t = typeof(PlayerMovement);
        var data = (PlayerData)t.GetField("data", F).GetValue(player);
        t.GetField("knockbackVelocityX", F).SetValue(player, dir * data.moveSpeed);
        t.GetField("knockbackUntil", F).SetValue(player, Time.time + moveMs / 1000f);
        player.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(dir * data.moveSpeed, data.JumpVelocityForHeight(data.maxJumpHeight, Time.fixedDeltaTime));
        await Task.Delay(moveMs + 800);
        return $"{onTop} → setelah lompat x {player.transform.position.x:0.0} kaki {col.bounds.min.y:0.00} tanah {player.IsGrounded}";
    }
}
