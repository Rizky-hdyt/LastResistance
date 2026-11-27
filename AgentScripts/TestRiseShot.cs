using System.Threading.Tasks;
using LastResistance.Health;
using LastResistance.Player;
using UnityEngine;
public static class TestRiseShot
{
    public static async Task<string> Run(float at)
    {
        var m = Object.FindAnyObjectByType<PlayerMovement>();
        m.GetComponent<PlayerHealth>().TakeDamage(1000, (Vector2)m.transform.position + Vector2.right);
        float t0 = Time.time; while (Time.time - t0 < at) await Task.Yield();
        Debug.Break();
        return m.transform.Find("Visual").GetComponent<SpriteRenderer>().sprite.name;
    }
}
