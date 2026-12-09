using System.Linq;
using System.Threading.Tasks;
using LastResistance.Combat;
using LastResistance.Enemies;
using LastResistance.Inventory;
using LastResistance.Level;
using LastResistance.Meta;
using LastResistance.Player;
using UnityEngine;

// Uji Level2_Factory di Play mode: pindahkan pemain ke titik tertentu, atau jalankan alur puzzle.
public static class ProbeLevel2
{
    public static async Task<string> Run(string step, float x, float y)
    {
        var player = Object.FindAnyObjectByType<PlayerMovement>();
        var storage = player.GetComponent<PlayerStorage>();
        if (step == "go")
        {
            player.Teleport(new Vector2(x, y)); await Task.Delay(1200);
            return $"pemain {player.transform.position}, HP {player.GetComponent<LastResistance.Health.PlayerHealth>().CurrentHP}";
        }
        if (step == "lever")
        {
            player.Teleport(new Vector2(63f, 1.01f)); await Task.Delay(300);
            var l = Object.FindAnyObjectByType<Lever>(); l.Interact(player.gameObject);
            var e = Object.FindObjectsByType<ElectricHazard>().Where(h => h.name.StartsWith("Genangan")).ToArray();
            await Task.Delay(100);
            return $"tuas {l.IsPulled}, genangan aktif: {string.Join(",", e.Select(h => h.IsActive))}";
        }
        if (step == "puzzle")
        {
            var gate = Object.FindAnyObjectByType<KeyGate>();
            player.Teleport(new Vector2(265f, 1.01f)); await Task.Delay(300);
            gate.Interact(player.gameObject);
            string locked = $"panel tanpa fuse terbuka {gate.IsOpened}";
            var npc = Object.FindAnyObjectByType<NpcSurvivor>();
            player.Teleport(new Vector2(224f, 1.01f)); await Task.Delay(300);
            foreach (var z in Object.FindObjectsByType<Zombie>().Where(z => z.transform.position.x > 211 && z.transform.position.x < 245)) z.TakeHit(999, z.transform.position, HitKind.Melee);
            await Task.Delay(300);
            bool can = npc.CanInteract;
            npc.Interact(player.gameObject);
            string got = string.Join(",", storage.KeyItems.Select(k => k.itemName));
            player.Teleport(new Vector2(265f, 1.01f)); await Task.Delay(300);
            string pre = $"sebelum panel: fuse {storage.KeyItems.Count}, posisi {player.transform.position}, nyawa {LastResistance.Lives.LivesManager.Instance.Lives}, CP {LastResistance.Lives.LivesManager.Instance.CurrentCheckpoint?.name}";
            gate.Interact(player.gameObject); await Task.Delay(900);
            player.Teleport(new Vector2(277.5f, 1.01f)); await Task.Delay(800);
            return $"{locked} | NPC bisa diajak bicara {can}, key item {got} | {pre} | panel terbuka {gate.IsOpened} | area selesai {AreaExit.AreaFinished}";
        }
        if (step == "armory")
        {
            player.Teleport(new Vector2(144f, 1.01f)); await Task.Delay(300);
            Object.FindObjectsByType<SecretMissionDoor>().First(d => d.name == "PintuServis_F3").Interact(player.gameObject);
            await Task.Delay(1200);
            return $"pemain {player.transform.position}, Secret ditemukan {SecretMission.FoundThisArea}";
        }
        return "?";
    }
}
