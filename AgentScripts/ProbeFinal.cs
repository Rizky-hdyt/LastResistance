using System.Linq;
using System.Threading.Tasks;
using LastResistance.Enemies;
using LastResistance.Health;
using LastResistance.Inventory;
using LastResistance.Level;
using LastResistance.Player;
using UnityEngine;

// Uji Final_CoreFacility di Play mode.
public static class ProbeFinal
{
    public static async Task<string> Run(string step, float x, float y)
    {
        var player = Object.FindAnyObjectByType<PlayerMovement>();
        var storage = player.GetComponent<PlayerStorage>();
        var hp = player.GetComponent<PlayerHealth>();
        if (step == "count")
            return $"zombie {Object.FindObjectsByType<Zombie>().Length}, soldier {Object.FindObjectsByType<Soldier>().Length}, peti {Object.FindObjectsByType<ItemChest>().Length}, kunci {Object.FindObjectsByType<KeyGate>().Length}, tuas/katup {Object.FindObjectsByType<Lever>().Length}, turret {Object.FindObjectsByType<Turret>().Length}";
        if (step == "go")
        {
            player.Teleport(new Vector2(x, y)); await Task.Delay(1200);
            return $"pemain {player.transform.position}, HP {hp.CurrentHP}";
        }
        if (step == "puzzle")
        {
            ItemPickup P(string n) => Object.FindObjectsByType<ItemPickup>().First(p => p.name == n);
            KeyGate K(string n) => Object.FindObjectsByType<KeyGate>().First(k => k.name == n);
            P("Fuse_K2").Interact(player.gameObject);
            P("Keycard_K3").Interact(player.gameObject);
            string keys = string.Join(",", storage.KeyItems.Select(k => k.itemName));
            player.Teleport(new Vector2(193f, 1.01f)); await Task.Delay(300);
            K("PanelFuse_Kunci").Interact(player.gameObject); await Task.Delay(700);
            player.Teleport(new Vector2(201.5f, 1.01f)); await Task.Delay(300);
            K("PintuKeycard").Interact(player.gameObject); await Task.Delay(700);
            var group = Object.FindAnyObjectByType<LeverGroupGate>();
            bool before = group.IsOpen;
            foreach (var v in Object.FindObjectsByType<Lever>().Where(l => l.name.StartsWith("Katup"))) v.Interact(player.gameObject);
            await Task.Delay(900);
            return $"key item {keys} | panel fuse {K("PanelFuse_Kunci").IsOpened}, pintu keycard {K("PintuKeycard").IsOpened} | pintu C sebelum katup {before}, sesudah {group.IsOpen}";
        }
        return "?";
    }
}
