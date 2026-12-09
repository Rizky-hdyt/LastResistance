using System.Linq;
using System.Threading.Tasks;
using LastResistance.Enemies;
using LastResistance.Player;
using UnityEngine;
public static class ProbeTahap2
{
    // Pindahkan pemain ke kiri musuh pertama (zombie atau soldier), tunggu, lalu laporkan keadaannya.
    public static async Task<string> Run(string kind, float offset)
    {
        var player = Object.FindAnyObjectByType<PlayerMovement>();
        Transform target = kind == "zombie" ? Object.FindObjectsByType<Zombie>().OrderBy(z => z.transform.position.x).First().transform
                                            : Object.FindObjectsByType<Soldier>().OrderBy(z => z.transform.position.x).First().transform;
        var rb = player.GetComponent<Rigidbody2D>();
        rb.position = new Vector2(target.position.x - offset, target.position.y + 1.1f);
        rb.linearVelocity = Vector2.zero;
        await Task.Delay(1500);
        string Desc(MonoBehaviour m) => m is Zombie z ? $"zombie {z.name} {z.CurrentState} HP {z.HP}/{z.MaxHP} di {z.transform.position}"
                                                         : m is Soldier s ? $"soldier {s.name} {s.CurrentState} di {s.transform.position}" : "";
        var t = target.GetComponent<Zombie>() as MonoBehaviour ?? target.GetComponent<Soldier>();
        var anim = target.GetComponentInChildren<Animator>();
        return $"pemain {player.transform.position} | {Desc(t)} | sprite {target.GetComponentInChildren<SpriteRenderer>().sprite?.name} | HP pemain {player.GetComponent<LastResistance.Health.PlayerHealth>().CurrentHP}";
    }
}
