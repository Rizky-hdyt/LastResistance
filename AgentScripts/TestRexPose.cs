using System.Threading.Tasks;
using LastResistance.Player;
using UnityEngine;

// Bekukan Rex pada pose tertentu untuk screenshot: "melee" (tengah ayunan) atau "jump" (lompat sungguhan, saat naik).
public static class TestRexPose
{
    static async Task W(float s) { float e = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < e) await Task.Yield(); }

    public static async Task<string> Run(string pose, float wait)
    {
        var move = Object.FindAnyObjectByType<PlayerMovement>();
        var anim = move.GetComponent<PlayerAnimator>();
        if (pose == "melee") anim.PlayMelee(0.4f);
        if (pose == "jump")
        {
            var rb = move.GetComponent<Rigidbody2D>();
            rb.linearVelocity = new Vector2(0f, 12f);
        }
        await W(wait);
        Debug.Break();
        await W(0.1f);
        return move.transform.Find("Visual").GetComponent<SpriteRenderer>().sprite.name + " y=" + move.transform.position.y.ToString("0.00");
    }
}
