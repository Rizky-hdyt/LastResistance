using System.Threading.Tasks;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Bantuan screenshot: menahan tombol lewat keyboard virtual di antara perintah capture.
public static class ScreenshotPose
{
    static Keyboard kb;
    static InputSettings.EditorInputBehaviorInPlayMode oldE;
    static InputSettings.BackgroundBehavior oldB;

    public static async Task<string> Hold(float x, string keys)
    {
        var s = InputSystem.settings;
        // Lepas keyboard virtual dari pemanggilan sebelumnya (statis tidak bertahan antar "script run").
        foreach (var d in InputSystem.devices.ToArray()) if (d.name.StartsWith("Agent")) InputSystem.RemoveDevice(d);
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        kb = InputSystem.AddDevice<Keyboard>("AgentShotKeyboard");
        var move = Object.FindAnyObjectByType<PlayerMovement>();
        if (x > -100f) move.Teleport(new Vector2(x, 1.02f));
        var list = new System.Collections.Generic.List<Key>();
        foreach (var k in keys.Split(',')) if (System.Enum.TryParse<Key>(k.Trim(), out var key)) list.Add(key);
        InputSystem.QueueStateEvent(kb, new KeyboardState(list.ToArray()));
        float end = Time.realtimeSinceStartup + 0.35f;
        while (Time.realtimeSinceStartup < end) await Task.Yield();
        return "tahan " + keys + " di x=" + move.transform.position.x.ToString("0.0");
    }

    // Setiap "script run" adalah assembly baru, jadi variabel statis tidak bertahan antar-pemanggilan.
    // Karena itu Release mencari perangkat lewat nama dan mengembalikan setelan bawaan Input System.
    public static string Release()
    {
        int n = 0;
        foreach (var d in InputSystem.devices.ToArray())
            if (d.name.StartsWith("Agent")) { InputSystem.RemoveDevice(d); n++; }
        var s = InputSystem.settings;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.PointersAndKeyboardsRespectGameViewFocus;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.ResetAndDisableNonBackgroundDevices;
        return $"{n} perangkat virtual dilepas, setelan input dikembalikan";
    }
}
