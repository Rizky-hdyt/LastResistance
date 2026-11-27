using System.Text;
using System.Threading.Tasks;
using LastResistance.Health;
using LastResistance.Player;
using UnityEngine;
public static class TestRiseTrace
{
    public static async Task<string> Run()
    {
        var m = Object.FindAnyObjectByType<PlayerMovement>();
        var sr = m.transform.Find("Visual").GetComponent<SpriteRenderer>();
        var anim = m.GetComponent<PlayerAnimator>();
        var data = m.Data;
        var sb = new StringBuilder($"deathDuration {data.deathDuration}, rise {data.respawnRiseDuration}\n");
        m.GetComponent<PlayerHealth>().TakeDamage(1000, (Vector2)m.transform.position + Vector2.right);
        float t0 = Time.time;
        while (Time.time - t0 < 2.4f)
        {
            sb.Append($"{Time.time - t0:0.0}:{sr.sprite.name.Replace("Rex_", "")}{(anim.BlocksActions ? "*" : "")} ");
            float e = Time.time + 0.1f; while (Time.time < e) await Task.Yield();
        }
        return sb.ToString();
    }
}
