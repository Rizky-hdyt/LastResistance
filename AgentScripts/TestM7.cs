using System.Text;
using System.Threading.Tasks;
using LastResistance.Health;
using LastResistance.Level;
using LastResistance.Lives;
using LastResistance.Meta;
using LastResistance.Player;
using LastResistance.Weapons;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

// Uji M7: HUD mengikuti HP, nyawa, senjata, amunisi, reload, dan timer area.
public static class TestM7
{
    static async Task W(float s) { float e = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < e) await Task.Yield(); }
    static T Find<T>(string path) where T : Component => GameObject.Find(path).GetComponent<T>();

    static string Hud()
    {
        var hpText = Find<Text>("UI/HUD/KiriAtas/HP_Text").text;
        var fill = Find<Image>("UI/HUD/KiriAtas/HP_Fill");
        int livesShown = 0;
        for (int i = 1; i <= 3; i++) if (Find<Image>($"UI/HUD/KiriAtas/Nyawa_{i}").sprite.name == "Hud_Heart") livesShown++; // hati penuh
        var icon = Find<Image>("UI/HUD/KiriBawah/IkonSenjata").sprite;
        var ammo = Find<Text>("UI/HUD/KiriBawah/Amunisi").text;
        var timer = Find<Text>("UI/HUD/KananAtas/Timer").text;
        string col = fill.color.g > fill.color.r ? "hijau" : "merah";
        return $"HP '{hpText}' bar {fill.fillAmount:0.00} {col}, nyawa {livesShown} ikon, senjata {(icon != null ? icon.name : "-")} '{ammo}', timer {timer}";
    }

    public static async Task<string> Run()
    {
        var sb = new StringBuilder();
        var move = Object.FindAnyObjectByType<PlayerMovement>();
        var hp = move.GetComponent<PlayerHealth>();
        var weapons = move.GetComponent<PlayerWeapons>();
        var gun = move.GetComponent<PlayerGun>();
        var timer = Object.FindAnyObjectByType<AreaTimer>();
        var lives = LivesManager.Instance;

        await W(1.0f);
        sb.AppendLine("Awal: " + Hud());

        hp.TakeDamage(11, (Vector2)move.transform.position + Vector2.right);
        await W(0.05f);
        sb.AppendLine("Kena 11 (Rex −9): " + Hud());

        await W(1.05f);
        hp.TakeDamage(130, (Vector2)move.transform.position + Vector2.right);
        await W(0.05f);
        sb.AppendLine("HP menipis: " + Hud());

        float tBefore = timer.Elapsed;
        await W(1.05f);
        hp.TakeDamage(1000, Vector2.zero); // mati → respawn
        await W(2.2f); // animasi mati + bangun
        sb.AppendLine($"Mati dan respawn (timer {AreaTimer.Format(tBefore)} → tidak di-reset): " + Hud());

        // Ambil pistol, tembak, reload
        Object.FindAnyObjectByType<WeaponChest>().Interact(move.gameObject);
        await W(0.05f);
        sb.AppendLine("Ambil pistol: " + Hud());

        var s = InputSystem.settings;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        var mouse = InputSystem.AddDevice<Mouse>("AgentM7Mouse");
        var kb = InputSystem.AddDevice<Keyboard>("AgentM7Kb");
        try
        {
            var pos = (Vector2)Camera.main.WorldToScreenPoint(move.transform.position + new Vector3(5f, 0.5f, 0f));
            InputSystem.QueueStateEvent(mouse, new MouseState { position = pos }); await W(0.1f);
            InputSystem.QueueStateEvent(mouse, new MouseState { position = pos }.WithButton(MouseButton.Left, true)); await W(0.04f);
            InputSystem.QueueStateEvent(mouse, new MouseState { position = pos }); await W(0.1f);
            sb.AppendLine("Tembak 1: " + Hud());
            InputSystem.QueueStateEvent(kb, new KeyboardState(Key.R)); await W(0.05f);
            InputSystem.QueueStateEvent(kb, new KeyboardState()); await W(1.0f);
            var bar = move.transform.Find("ReloadBar");
            var barBg = bar.Find("BG").GetComponent<SpriteRenderer>();
            var barFill = bar.Find("Fill");
            sb.AppendLine($"Reload setengah jalan: bar tampil={barBg.enabled && barFill.gameObject.activeSelf}, isi {barFill.localScale.x:0.00} (harap ±0,5)");
            await W(1.2f);
            sb.AppendLine($"Reload selesai: bar tampil={barBg.enabled} " + Hud());
        }
        finally
        {
            InputSystem.RemoveDevice(mouse); InputSystem.RemoveDevice(kb);
            s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.PointersAndKeyboardsRespectGameViewFocus;
            s.backgroundBehavior = InputSettings.BackgroundBehavior.ResetAndDisableNonBackgroundDevices;
        }

        // Game Over: timer berhenti
        while (lives.Lives > 0 && !lives.IsGameOver) { hp.RestoreFull(); hp.TakeDamage(1000, Vector2.zero); await W(2.2f); }
        float g0 = timer.Elapsed;
        await W(1.0f);
        sb.AppendLine($"Game Over: timer {AreaTimer.Format(g0)} → {AreaTimer.Format(timer.Elapsed)} setelah 1 s (harap sama), " + Hud());

        GameObject.Find("UI/GameOver/Panel/RetryButton").GetComponent<Button>().onClick.Invoke();
        await W(0.6f);
        sb.AppendLine("Ulangi Area: " + Hud());
        return sb.ToString();
    }
}
