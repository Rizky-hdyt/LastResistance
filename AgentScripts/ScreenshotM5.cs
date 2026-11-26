using System.Threading.Tasks;
using LastResistance.Level;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Pose untuk screenshot M5. Setiap pemanggilan membersihkan perangkat virtual sebelumnya (statis tidak bertahan).
public static class ScreenshotM5
{
    static void Clean()
    {
        foreach (var d in InputSystem.devices.ToArray()) if (d.name.StartsWith("Agent")) InputSystem.RemoveDevice(d);
    }

    static (Keyboard, Mouse) Devices()
    {
        Clean();
        var s = InputSystem.settings;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        return (InputSystem.AddDevice<Keyboard>("AgentShotKb"), InputSystem.AddDevice<Mouse>("AgentShotMouse"));
    }

    static async Task Wait(float t) { float e = Time.realtimeSinceStartup + t; while (Time.realtimeSinceStartup < e) await Task.Yield(); }

    public static async Task<string> NearChest()
    {
        var (_, mouse) = Devices();
        var move = Object.FindAnyObjectByType<PlayerMovement>();
        move.Teleport(new Vector2(42.9f, 1.02f));
        InputSystem.QueueStateEvent(mouse, new MouseState { position = Camera.main.WorldToScreenPoint(new Vector3(50f, 1.5f, 0f)) });
        await Wait(0.3f);
        return "dekat peti";
    }

    public static async Task<string> Fire(float dx, float dy)
    {
        var (_, mouse) = Devices();
        var move = Object.FindAnyObjectByType<PlayerMovement>();
        var chest = Object.FindAnyObjectByType<WeaponChest>();
        if (!chest.IsOpened) chest.Interact(move.gameObject);
        Vector2 target = (Vector2)move.transform.position + new Vector2(dx, dy);
        var sp = (Vector2)Camera.main.WorldToScreenPoint(target);
        InputSystem.QueueStateEvent(mouse, new MouseState { position = sp });
        await Wait(0.15f);
        InputSystem.QueueStateEvent(mouse, new MouseState { position = sp }.WithButton(MouseButton.Left, true));
        await Wait(0.03f);
        InputSystem.QueueStateEvent(mouse, new MouseState { position = sp });
        await Wait(0.1f);
        Debug.Break(); // jeda Editor agar peluru masih terlihat saat screenshot
        return "tembak (Editor dijeda)";
    }

    public static async Task<string> Melee()
    {
        var (kb, _) = Devices();
        InputSystem.QueueStateEvent(kb, new KeyboardState(Key.F));
        await Wait(0.05f);
        InputSystem.QueueStateEvent(kb, new KeyboardState());
        await Wait(0.1f);
        Debug.Break();
        return "melee (Editor dijeda)";
    }

    public static string Done()
    {
        Clean();
        var s = InputSystem.settings;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.PointersAndKeyboardsRespectGameViewFocus;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.ResetAndDisableNonBackgroundDevices;
        return "bersih";
    }
}
