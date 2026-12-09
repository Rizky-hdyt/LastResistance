using System.Reflection;
using System.Threading.Tasks;
using LastResistance.Enemies;
using LastResistance.Inventory;
using LastResistance.Level;
using LastResistance.Player;
using LastResistance.UI;
using UnityEditor;
using UnityEngine;
// Bonus medkit untuk NPC yang selamat (GDD 5.4). full=1: tumpukan medkit sudah penuh sebelum menyelamatkan.
public static class ProbeNpcBonus
{
    const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Instance;
    public static async Task<string> Run(int full)
    {
        var npc = Object.FindAnyObjectByType<NpcSurvivor>();
        var player = Object.FindAnyObjectByType<PlayerMovement>();
        var storage = player.GetComponent<PlayerStorage>();
        var medkit = AssetDatabase.LoadAssetAtPath<ItemData>("Assets/_Project/Data/Items/Item_Medkit.asset");
        var guards = (Zombie[])typeof(NpcSurvivor).GetField("guards", F).GetValue(npc);
        if (full == 1) storage.TryAdd(medkit, 3, out _);
        int m0 = storage.Count(medkit);
        player.Teleport(new Vector2(npc.transform.position.x - 10f, 1.01f));
        await Task.Delay(600);
        foreach (var z in guards) while (!z.IsDead) z.TakeHit(1000, z.transform.position, LastResistance.Combat.HitKind.Ranged);
        await Task.Delay(300);
        npc.Interact(player.gameObject);
        string b1 = HintBanner.CurrentText;
        await Task.Delay(2300);
        string b2 = HintBanner.CurrentText;
        int m1 = storage.Count(medkit);
        string r = $"medkit {m0} → {m1}; banner: '{b1}' lalu '{b2}'; masih bisa E: {npc.CanInteract}";
        if (full == 1)
        {
            storage.Remove(medkit, 1); // pemain memakai 1 medkit
            npc.Interact(player.gameObject);
            r += $" | setelah pakai 1 medkit lalu E: medkit {storage.Count(medkit)}, banner '{HintBanner.CurrentText}', masih bisa E: {npc.CanInteract}";
        }
        return r;
    }
}
