using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Combat;
using LastResistance.Enemies;
using LastResistance.Inventory;
using LastResistance.Level;
using LastResistance.Meta;
using LastResistance.Player;
using UnityEngine;
public static class ProbeTahap3
{
    static Rigidbody2D rb;
    static async Task Go(float x, float y = 1.1f) { rb.position = new Vector2(x, y); rb.linearVelocity = Vector2.zero; await Task.Delay(400); }

    public static async Task<string> Run(string step)
    {
        var sb = new StringBuilder();
        var player = Object.FindAnyObjectByType<PlayerMovement>();
        rb = player.GetComponent<Rigidbody2D>();
        var storage = player.GetComponent<PlayerStorage>();
        var lever = Object.FindAnyObjectByType<Lever>();
        var npc = Object.FindAnyObjectByType<NpcSurvivor>();
        var gate = Object.FindAnyObjectByType<KeyGate>();
        var barricade = GameObject.Find("Barikade_S1").GetComponent<ArenaGate>();
        if (step == "lever")
        {
            await Go(42f);
            sb.Append($"barikade tertutup {barricade.IsClosed}; ");
            lever.Interact(player.gameObject);
            await Task.Delay(800);
            sb.Append($"tuas ditarik {lever.IsPulled}, barikade tertutup {barricade.IsClosed}");
        }
        else if (step == "gate_locked")
        {
            await Go(301f);
            gate.Interact(player.gameObject);
            sb.Append($"gerbang terbuka {gate.IsOpened} (harus False tanpa kunci)");
        }
        else if (step == "npc")
        {
            await Go(249f);
            sb.Append($"NPC bisa diajak bicara sebelum zombie kalah: {npc.CanInteract}; ");
            foreach (var z in Object.FindObjectsByType<Zombie>().Where(z => z.transform.position.x > 233 && z.transform.position.x < 262))
                z.TakeHit(999, z.transform.position, default(HitKind));
            await Task.Delay(300);
            sb.Append($"setelah zombie kalah: {npc.CanInteract}; ");
            npc.Interact(player.gameObject);
            sb.Append($"diselamatkan {npc.IsRescued}, key item: {string.Join(",", storage.KeyItems.Select(k => k.itemName))}");
        }
        else if (step == "exit")
        {
            await Go(301f);
            gate.Interact(player.gameObject);
            await Task.Delay(900);
            sb.Append($"gerbang terbuka {gate.IsOpened}, key tersisa {storage.KeyItems.Count}; ");
            var timer = Object.FindAnyObjectByType<AreaTimer>();
            await Go(307f);
            await Task.Delay(600);
            sb.Append($"area selesai {AreaExit.AreaFinished}, timer jalan {timer.IsRunning}, split {AreaTimer.Format(timer.Elapsed)}, total sesi {AreaTimer.Format(RunSession.TotalTime)}");
        }
        return sb.ToString();
    }
}
