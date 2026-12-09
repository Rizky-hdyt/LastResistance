using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using LastResistance.Enemies;
using LastResistance.Health;
using LastResistance.Inventory;
using LastResistance.Level;
using LastResistance.Player;
using UnityEngine;

// Uji NPC penyintas yang ikut bertarung (GDD 5.4 revisi 9 Desember 2026).
public static class ProbeNpc
{
    const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Instance;

    public static async Task<string> Run(string step)
    {
        var npc = Object.FindAnyObjectByType<NpcSurvivor>();
        var player = Object.FindAnyObjectByType<PlayerMovement>();
        var storage = player.GetComponent<PlayerStorage>();
        var guards = (Zombie[])typeof(NpcSurvivor).GetField("guards", F).GetValue(npc);
        var reward = (ItemData)typeof(NpcSurvivor).GetField("reward", F).GetValue(npc);
        string Keys() => string.Join(",", storage.KeyItems.Select(k => k.itemName));

        if (step == "alone")
        {
            // Pemain jauh dari zona; pertarungan dimulai paksa → NPC melawan zombie sendirian.
            player.Teleport(new Vector2(npc.transform.position.x - 25f, 1.01f));
            await Task.Delay(300);
            typeof(NpcSurvivor).GetMethod("StartFight", F).Invoke(npc, null);
            float t0 = Time.time; int lastHp = npc.HP; string trace = "";
            while (!npc.IsDead && Time.time - t0 < 60f)
            {
                await Task.Delay(1000);
                trace += $"{Time.time - t0:0}s:{npc.HP}[{string.Join("/", guards.Select(z => z.IsDead ? "x" : z.HP.ToString()))}] ";
            }
            string g = string.Join(",", guards.Select(z => z.IsDead ? "kalah" : $"{z.HP}/{z.MaxHP}"));
            if (!npc.IsDead) return $"NPC masih hidup setelah 60 s, HP {npc.HP}. {trace} | penjaga {g}";
            float died = Time.time - t0;
            // Ambil barang yang jatuh.
            player.Teleport((Vector2)npc.transform.position + new Vector2(-0.8f, 0.2f));
            await Task.Delay(400);
            bool can = npc.CanInteract;
            var icon = (SpriteRenderer)typeof(NpcSurvivor).GetField("dropIcon", F).GetValue(npc);
            bool iconOn = icon.enabled && icon.sprite != null;
            npc.Interact(player.gameObject);
            return $"NPC gugur setelah {died:0.0} s ({trace}) | penjaga {g} | ikon barang {iconOn}, bisa diambil {can}, key item: {Keys()}";
        }
        if (step == "rescue")
        {
            player.Teleport(new Vector2(npc.transform.position.x - 10f, 1.01f)); // dalam jarak 12 → pertarungan mulai
            await Task.Delay(600);
            var phase = typeof(NpcSurvivor).GetField("phase", F).GetValue(npc);
            foreach (var z in guards) while (!z.IsDead) z.TakeHit(1000, z.transform.position, LastResistance.Combat.HitKind.Ranged);
            await Task.Delay(400);
            bool can = npc.CanInteract;
            npc.Interact(player.gameObject);
            return $"fase setelah mendekat {phase}, HP NPC {npc.HP}/{npc.MaxHP}; penjaga kalah → bisa bicara {can}, key item: {Keys()}";
        }
        if (step == "respawn")
        {
            player.Teleport(new Vector2(npc.transform.position.x - 25f, 1.01f));
            await Task.Delay(300);
            typeof(NpcSurvivor).GetMethod("StartFight", F).Invoke(npc, null);
            await Task.Delay(4000);
            int hpMid = npc.HP;
            var hp = player.GetComponent<PlayerHealth>();
            hp.TakeDamage(10000, player.transform.position); // pemain mati → respawn di checkpoint
            await Task.Delay(4500);
            var phase = typeof(NpcSurvivor).GetField("phase", F).GetValue(npc);
            return $"HP NPC sebelum pemain mati {hpMid}; setelah respawn: fase {phase}, HP {npc.HP}/{npc.MaxHP}, penjaga hidup {guards.Count(z => !z.IsDead)}/{guards.Length}, posisi penjaga {string.Join(",", guards.Select(z => z.transform.position.x.ToString("0")))}";
        }
        return "?";
    }
}
