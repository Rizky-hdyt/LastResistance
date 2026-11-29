using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Enemies;
using LastResistance.Health;
using LastResistance.Inventory;
using LastResistance.Level;
using LastResistance.Player;
using LastResistance.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

// Uji revisi 29 Nov 2026 (3): reruntuhan jatuh mengenai pemain yang terus berlari, drop Soldier, medkit dari inventory,
// lubang S5 dengan 2 platform.
public static class TestRevisi18
{
    static async Task W(float s) { float e = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < e) await Task.Yield(); }
    const BindingFlags NP = BindingFlags.NonPublic | BindingFlags.Instance;

    public static async Task<string> Run()
    {
        var sb = new StringBuilder();
        int ok = 0, total = 0;
        void Check(bool c, string what) { total++; if (c) ok++; sb.AppendLine((c ? "OK   " : "GAGAL ") + what); }
        SceneManager.LoadScene("Level1_RuinedCity");
        await W(1.5f);
        var move = Object.FindAnyObjectByType<PlayerMovement>();
        var health = move.GetComponent<PlayerHealth>();

        // 1. Reruntuhan jatuh: berlari terus dari kiri melewati Reruntuhan_S3 (x 128) → kena.
        var s = InputSystem.settings;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        var kb = InputSystem.AddDevice<Keyboard>("AgentKb18");
        try
        {
            int hits = 0;
            foreach (var name in new[] { "Reruntuhan_S3", "Reruntuhan_4" })
            {
                var deb = GameObject.Find(name).GetComponent<FallingDebris>();
                float x0 = deb.transform.position.x;
                move.Teleport(new Vector2(x0 - 4.5f, 0.05f));
                await W(1.6f); // kebal setelah uji sebelumnya habis
                int hp = health.CurrentHP;
                InputSystem.QueueStateEvent(kb, new KeyboardState(Key.D));
                await W(1.3f);
                InputSystem.QueueStateEvent(kb, new KeyboardState());
                bool hit = health.CurrentHP < hp;
                if (hit) hits++;
                sb.AppendLine($"     {name}: berlari terus → {(hit ? $"kena ({hp - health.CurrentHP} damage)" : "lolos")}, x akhir {move.transform.position.x:0.0}");
                await W(0.3f);
            }
            Check(hits == 2, "reruntuhan jatuh mengenai pemain yang terus berlari");
        }
        finally
        {
            InputSystem.RemoveDevice(kb);
            s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.PointersAndKeyboardsRespectGameViewFocus;
            s.backgroundBehavior = InputSettings.BackgroundBehavior.ResetAndDisableNonBackgroundDevices;
        }

        // 2. Drop Soldier: peluang undian dan isi drop.
        var soldier = Object.FindObjectsByType<Soldier>().First(x => !x.IsReinforcement);
        var drop = soldier.GetComponent<SoldierDrop>();
        Check(drop != null, "SoldierDrop terpasang di Soldier");
        var roll = typeof(SoldierDrop).GetMethod("Roll", NP);
        var counts = new int[5];
        for (int i = 0; i < 20000; i++) counts[(int)roll.Invoke(drop, null)]++;
        float P(int k) => counts[k] / 200f;
        sb.AppendLine($"     undian 20.000×: tidak ada {P(0):0.0}%, rifle {P(1):0.0}%, amunisi {P(2):0.0}%, medkit {P(3):0.0}%, granat {P(4):0.0}%");
        // Target: rifle 4%; item 96% × 30% = 28,8% → amunisi 17,3%, medkit 5,8%, granat 5,8%.
        Check(Mathf.Abs(P(1) - 4f) < 0.8f && Mathf.Abs(P(2) + P(3) + P(4) - 28.8f) < 1.5f, "peluang drop sesuai GDD 4.3 (senjata 4%, item 30%)");
        var spawn = typeof(SoldierDrop).GetMethod("Spawn", NP);
        int before = Object.FindObjectsByType<ItemPickup>().Length;
        spawn.Invoke(drop, new object[] { 3 });
        var pick = Object.FindObjectsByType<ItemPickup>().FirstOrDefault(p => p.Item != null && p.Item.kind == ItemKind.Medkit && Vector2.Distance(p.transform.position, soldier.transform.position) < 3f);
        Check(Object.FindObjectsByType<ItemPickup>().Length == before + 1 && pick != null, "drop medkit muncul di tanah dekat Soldier");
        if (pick != null) Object.Destroy(pick.gameObject);

        // 3. Medkit dari inventory.
        var medkit = move.GetComponent<PlayerMedkit>();
        var panel = Object.FindAnyObjectByType<InventoryPanel>(FindObjectsInactive.Include);
        move.Teleport(new Vector2(20f, 1f));
        await W(1.6f);
        medkit.Add(1);
        health.TakeDamage(60, (Vector2)move.transform.position + Vector2.left);
        await W(1.6f);
        int hpBefore = health.CurrentHP;
        typeof(InventoryPanel).GetMethod("SetOpen", NP).Invoke(panel, new object[] { true });
        var dim = (GameObject)typeof(InventoryPanel).GetField("dimmer", NP).GetValue(panel);
        Check(InventoryPanel.IsOpen && dim.activeSelf, "inventory dibuka → layar digelapkan");
        var slot = (InventorySlotView)typeof(InventoryPanel).GetMethod("FirstMedkitSlot", NP).Invoke(panel, null);
        panel.UseItem(slot);
        await W(0.1f);
        Check(!InventoryPanel.IsOpen && !dim.activeSelf && medkit.IsUsing, "pakai medkit dari inventory → panel tertutup, medkit dipakai");
        await W(3.3f);
        Check(health.CurrentHP == Mathf.Min(health.MaxHP, hpBefore + 50) && medkit.Count == 0, $"medkit selesai: HP {hpBefore} → {health.CurrentHP}, sisa medkit {medkit.Count}");

        // 4. Lubang S5: 2 platform bergerak, celah selalu 1 tile.
        var a = GameObject.Find("PlatformBergerak_S5").GetComponent<Collider2D>();
        var b = GameObject.Find("PlatformBergerak_S5_B").GetComponent<Collider2D>();
        float minGap = 99, maxGap = 0;
        for (int i = 0; i < 30; i++) { float g = b.bounds.min.x - a.bounds.max.x; minGap = Mathf.Min(minGap, g); maxGap = Mathf.Max(maxGap, g); await W(0.1f); }
        Check(minGap > 0.9f && maxGap < 1.1f, $"2 platform bergerak bersamaan, celah {minGap:0.00}–{maxGap:0.00} tile");

        sb.Insert(0, $"{ok}/{total} OK\n");
        return sb.ToString();
    }
}
