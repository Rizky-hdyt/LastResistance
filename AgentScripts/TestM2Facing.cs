using System.Text;
using System.Threading.Tasks;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Uji GDD A.4: karakter menghadap ke sisi kursor.
public static class TestM2Facing
{
    public static async Task<string> Run()
    {
        var facing = Object.FindAnyObjectByType<PlayerFacing>();
        var s = InputSystem.settings;
        var oldEditor = s.editorInputBehaviorInPlayMode; var oldBg = s.backgroundBehavior;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        var mouse = InputSystem.AddDevice<Mouse>("AgentTestMouse");
        var sb = new StringBuilder();
        try
        {
            var cam = Camera.main;
            foreach (float dx in new[] { 3f, -3f, 3f })
            {
                Vector3 world = facing.transform.position + new Vector3(dx, 1f, 0f);
                Vector2 screen = cam.WorldToScreenPoint(world);
                InputSystem.QueueStateEvent(mouse, new MouseState { position = screen });
                for (int i = 0; i < 5; i++) await Task.Yield();
                var visual = facing.transform.Find("Visual");
                sb.AppendLine($"Kursor {(dx > 0 ? "kanan" : "kiri")} → Direction={facing.Direction}, skala visual x={visual.localScale.x}");
            }
        }
        finally
        {
            InputSystem.RemoveDevice(mouse);
            s.editorInputBehaviorInPlayMode = oldEditor; s.backgroundBehavior = oldBg;
        }
        return sb.ToString();
    }
}
