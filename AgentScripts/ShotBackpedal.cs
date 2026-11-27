using System.Linq;
using System.Threading.Tasks;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
// Bekukan saat Rex menembak ke kiri sambil berjalan mundur ke kanan (untuk screenshot).
public static class ShotBackpedal
{
    public static async Task<string> Run()
    {
        var s = InputSystem.settings;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        var kb = InputSystem.AddDevice<Keyboard>("AgentBpKb"); var mouse = InputSystem.AddDevice<Mouse>("AgentBpMouse");
        var m = Object.FindAnyObjectByType<PlayerMovement>();
        var chest = Object.FindAnyObjectByType<LastResistance.Level.WeaponChest>();
        m.Teleport((Vector2)chest.transform.position + new Vector2(-1.5f, 0f));
        { float e0 = Time.time + 0.3f; while (Time.time < e0) await Task.Yield(); }
        chest.Interact(m.gameObject);
        try
        {
            for (int i = 0; i < 9; i++)
            {
                var pos = (Vector2)Camera.main.WorldToScreenPoint(m.transform.position + new Vector3(-5f, 2f));
                InputSystem.QueueStateEvent(mouse, new MouseState { position = pos }.WithButton(MouseButton.Left, i % 6 < 2));
                InputSystem.QueueStateEvent(kb, new KeyboardState(Key.D));
                float e = Time.time + 0.05f; while (Time.time < e) await Task.Yield();
            }
            Debug.Break();
            return m.transform.Find("Visual").GetComponent<SpriteRenderer>().sprite.name;
        }
        finally
        {
            foreach (var d in InputSystem.devices.ToArray()) if (d.name.StartsWith("Agent")) InputSystem.RemoveDevice(d);
            s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.PointersAndKeyboardsRespectGameViewFocus;
            s.backgroundBehavior = InputSettings.BackgroundBehavior.ResetAndDisableNonBackgroundDevices;
        }
    }
}
