using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Enemies;
using LastResistance.Level;
using LastResistance.Player;
using UnityEngine;
public static class ProbeNpcState
{
    const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Instance;
    public static async Task<string> Run()
    {
        var npc = Object.FindAnyObjectByType<NpcSurvivor>();
        var player = Object.FindAnyObjectByType<PlayerMovement>();
        var guards = (Zombie[])typeof(NpcSurvivor).GetField("guards", F).GetValue(npc);
        player.Teleport(new Vector2(npc.transform.position.x - 25f, 1.01f));
        await Task.Delay(300);
        typeof(NpcSurvivor).GetMethod("StartFight", F).Invoke(npc, null);
        var sb = new StringBuilder();
        for (int i = 0; i < 10; i++)
        {
            await Task.Delay(500);
            sb.Append($"{(i + 1) * 0.5f:0.0}s NPC{npc.HP}: " + string.Join(" ", guards.Select(z => $"{z.name.Replace("Zombie", "Z")}:{z.CurrentState} ({z.transform.position.x:0.0},{z.transform.position.y:0.0}) f{z.Facing}")) + " | ");
        }
        return sb.ToString();
    }
}
