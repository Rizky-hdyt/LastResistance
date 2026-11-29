using System.Text;
using System.Threading.Tasks;
using LastResistance.Core;
using LastResistance.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Uji baris ubah tombol Inventory dan Buang item (GDD 6.8). Jalankan di Play mode dari Main Menu.
// Tahap "open": buka Settings untuk screenshot. Tahap "rebind": ganti Inventory ke I, uji tombol I di level, lalu kembalikan.
public static class TestSettingsRebind
{
    static async Task Frames(int n) { for (int i = 0; i < n; i++) await Task.Yield(); }
    static async Task Wait(float s) { float e = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < e) await Task.Yield(); }

    static async Task Press(Key key)
    {
        InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(key));
        await Wait(0.1f);
        InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState());
        await Wait(0.1f);
    }

    public static string Open()
    {
        var menu = Object.FindAnyObjectByType<SettingsMenu>(FindObjectsInactive.Include);
        menu.Open();
        var sb = new StringBuilder("Settings terbuka. Baris: ");
        foreach (var r in Object.FindObjectsByType<RebindRow>(FindObjectsInactive.Exclude))
            if (r.name == "B_Inventory" || r.name == "B_Buang item") sb.Append($"{r.name} = '{r.GetComponentInChildren<Text>().text}'; ");
        return sb.ToString();
    }

    public static async Task<string> Rebind()
    {
        var sb = new StringBuilder();
        var inv = InputSystem.actions.FindAction("Gameplay/Inventory", true);
        var drop = InputSystem.actions.FindAction("Gameplay/DropItem", true);
        sb.AppendLine($"Bawaan: Inventory {inv.bindings[0].effectivePath}, Buang item {drop.bindings[0].effectivePath}");

        inv.ApplyBindingOverride(0, "<Keyboard>/i");
        foreach (var r in Object.FindObjectsByType<RebindRow>(FindObjectsInactive.Include)) r.Refresh();
        var row = GameObject.Find("B_Inventory");
        sb.AppendLine($"Override Inventory → {inv.bindings[0].effectivePath}, teks tombol '{row?.GetComponentInChildren<Text>().text}'");
        Object.FindAnyObjectByType<SettingsMenu>(FindObjectsInactive.Include).Close();

        SceneManager.LoadScene("Level1_RuinedCity");
        await Wait(1f);
        while (LevelIntro.Active) await Task.Yield();
        await Wait(0.3f);
        await Press(Key.Tab);
        sb.AppendLine($"Tab setelah diganti → panel {(InventoryPanel.IsOpen ? "TERBUKA (salah)" : "tetap tertutup")}");
        await Press(Key.I);
        sb.AppendLine($"I → panel {(InventoryPanel.IsOpen ? "terbuka" : "TIDAK terbuka (salah)")}");
        await Press(Key.I);
        sb.AppendLine($"I lagi → panel {(InventoryPanel.IsOpen ? "MASIH terbuka (salah)" : "tertutup")}");

        inv.RemoveAllBindingOverrides(); // tidak disimpan ke PlayerPrefs, pengaturan pemain tidak berubah
        sb.AppendLine($"Override dihapus → Inventory {inv.bindings[0].effectivePath}");
        return sb.ToString();
    }
}
