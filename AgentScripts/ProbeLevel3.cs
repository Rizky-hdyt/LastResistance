using System.Linq;
using System.Threading.Tasks;
using LastResistance.Combat;
using LastResistance.Enemies;
using LastResistance.Health;
using LastResistance.Inventory;
using LastResistance.Level;
using LastResistance.Player;
using UnityEngine;

// Uji Level3_ContaminatedZone di Play mode.
public static class ProbeLevel3
{
    public static async Task<string> Run(string step, float x, float y)
    {
        var player = Object.FindAnyObjectByType<PlayerMovement>();
        var storage = player.GetComponent<PlayerStorage>();
        var hp = player.GetComponent<PlayerHealth>();
        if (step == "count")
            return $"zombie {Object.FindObjectsByType<Zombie>().Length}, soldier {Object.FindObjectsByType<Soldier>().Length}, peti {Object.FindObjectsByType<ItemChest>().Length}, gas {Object.FindObjectsByType<GasHazard>().Length}, katup {Object.FindObjectsByType<Lever>().Length}";
        if (step == "go")
        {
            player.Teleport(new Vector2(x, y)); await Task.Delay(1200);
            return $"pemain {player.transform.position}, HP {hp.CurrentHP}";
        }
        if (step == "puzzle")
        {
            var keyDoor = Object.FindObjectsByType<KeyGate>().First(k => k.name == "PintuKeycard");
            var group = Object.FindAnyObjectByType<LeverGroupGate>();
            player.Teleport(new Vector2(254.5f, 1.01f)); await Task.Delay(300);
            keyDoor.Interact(player.gameObject);
            string locked = $"pintu katup tanpa keycard terbuka {keyDoor.IsOpened}";
            var npc = Object.FindAnyObjectByType<NpcSurvivor>();
            player.Teleport(new Vector2(228f, 1.01f)); await Task.Delay(300);
            foreach (var z in Object.FindObjectsByType<Zombie>().Where(z => z.transform.position.x > 216 && z.transform.position.x < 250)) z.TakeHit(999, z.transform.position, HitKind.Melee);
            await Task.Delay(300);
            npc.Interact(player.gameObject);
            string got = string.Join(",", storage.KeyItems.Select(k => k.itemName));
            player.Teleport(new Vector2(254.5f, 1.01f)); await Task.Delay(300);
            keyDoor.Interact(player.gameObject); await Task.Delay(800);
            var valves = Object.FindObjectsByType<Lever>().Where(l => l.name.StartsWith("Katup")).ToArray();
            string beforeValves = $"gerbang keluar terbuka sebelum katup {group.IsOpen}";
            foreach (var v in valves) v.Interact(player.gameObject);
            await Task.Delay(900);
            var vents = Object.FindObjectsByType<GasHazard>().Where(g => g.name.StartsWith("Semburan_Keluar")).ToArray();
            player.Teleport(new Vector2(289.5f, 1.01f)); await Task.Delay(800);
            return $"{locked} | keycard {got} | pintu katup terbuka {keyDoor.IsOpened} | {beforeValves} | katup diputar {valves.Count(v => v.IsPulled)}, semburan aktif {vents.Count(g => g.IsActive)}, gerbang terbuka {group.IsOpen} | area selesai {AreaExit.AreaFinished}";
        }
        if (step == "lab")
        {
            player.Teleport(new Vector2(154f, 1.01f)); await Task.Delay(300);
            Object.FindObjectsByType<SecretMissionDoor>().First(d => d.name == "PintuLab_C3").Interact(player.gameObject);
            await Task.Delay(1200);
            return $"pemain {player.transform.position}, Secret ditemukan {SecretMission.FoundThisArea}";
        }
        return "?";
    }
}
