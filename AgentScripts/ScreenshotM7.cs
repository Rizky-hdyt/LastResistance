using System.Threading.Tasks;
using LastResistance.Health;
using LastResistance.Level;
using LastResistance.Player;
using LastResistance.Weapons;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Pose screenshot M7: pistol di S2, 1 tembakan, kena 1 serangan, lalu reload (Editor dijeda di tengah reload).
public static class ScreenshotM7
{
    static async Task W(float s) { float e = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < e) await Task.Yield(); }

    public static async Task<string> Run()
    {
        var move = Object.FindAnyObjectByType<PlayerMovement>();
        var hp = move.GetComponent<PlayerHealth>();
        Object.FindAnyObjectByType<WeaponChest>().Interact(move.gameObject);
        move.Teleport(new Vector2(57f, 1.02f));
        await W(0.3f);
        hp.TakeDamage(11, (Vector2)move.transform.position + Vector2.right);
        foreach (var d in InputSystem.devices.ToArray()) if (d.name.StartsWith("Agent")) InputSystem.RemoveDevice(d);
        var s = InputSystem.settings;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        var mouse = InputSystem.AddDevice<Mouse>("AgentShotMouse");
        var kb = InputSystem.AddDevice<Keyboard>("AgentShotKb");
        var pos = (Vector2)Camera.main.WorldToScreenPoint(new Vector3(64f, 1.6f, 0f));
        InputSystem.QueueStateEvent(mouse, new MouseState { position = pos }); await W(0.1f);
        for (int i = 0; i < 3; i++)
        {
            InputSystem.QueueStateEvent(mouse, new MouseState { position = pos }.WithButton(MouseButton.Left, true)); await W(0.04f);
            InputSystem.QueueStateEvent(mouse, new MouseState { position = pos }); await W(0.3f);
        }
        InputSystem.QueueStateEvent(kb, new KeyboardState(Key.R)); await W(0.05f);
        InputSystem.QueueStateEvent(kb, new KeyboardState()); await W(0.8f);
        Debug.Break();
        InputSystem.RemoveDevice(mouse); InputSystem.RemoveDevice(kb);
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.PointersAndKeyboardsRespectGameViewFocus;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.ResetAndDisableNonBackgroundDevices;
        return "reload (Editor dijeda)";
    }
}
