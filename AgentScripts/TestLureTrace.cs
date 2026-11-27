using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Enemies;
using LastResistance.Lives;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
public static class TestLureTrace
{
    public static async Task<string> Run()
    {
        var sb = new StringBuilder();
        var s = InputSystem.settings;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        var kb = InputSystem.AddDevice<Keyboard>("AgentLureKb");
        var move = Object.FindAnyObjectByType<PlayerMovement>(); var body = move.GetComponent<Rigidbody2D>();
        var ms = Object.FindObjectsByType<Mutant>(FindObjectsSortMode.None);
        foreach (var m in ms) if (m.name != "Mutant_2" && m.name != "Mutant_3") m.gameObject.SetActive(false);
        var pair = ms.Where(m => m.name == "Mutant_2" || m.name == "Mutant_3").OrderBy(m => m.name).ToArray();
        try
        {
            move.Teleport(new Vector2(85.5f, 2.02f));
            float t0 = Time.time; int phase = 0;
            while (Time.time - t0 < 8f)
            {
                float t = Time.time - t0, x = body.position.x;
                if (phase == 0 && t > 0.4f) { InputSystem.QueueStateEvent(kb, new KeyboardState(Key.A)); phase = 1; }
                if (phase == 1 && x <= 77.4f) { InputSystem.QueueStateEvent(kb, new KeyboardState(Key.A, Key.Space)); phase = 2; }
                if (phase == 2 && x <= 74.5f) { InputSystem.QueueStateEvent(kb, new KeyboardState(Key.A)); phase = 3; }
                if (phase == 3 && x <= 70f) { InputSystem.QueueStateEvent(kb, new KeyboardState()); phase = 4; }
                if (Mathf.Abs(t * 4 - Mathf.Round(t * 4)) < 0.02f)
                    sb.Append($"t{t:0.0} Rex({x:0.0},{body.position.y:0.0}) " + string.Join(" ", pair.Select(m => $"{m.name.Substring(7)}:{m.CurrentState}({m.transform.position.x:0.0},{m.transform.position.y:0.0})")) + $" nyawa {LivesManager.Instance.Lives}\n");
                await Task.Yield();
            }
        }
        finally
        {
            foreach (var d in InputSystem.devices.ToArray()) if (d.name.StartsWith("Agent")) InputSystem.RemoveDevice(d);
            s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.PointersAndKeyboardsRespectGameViewFocus;
            s.backgroundBehavior = InputSettings.BackgroundBehavior.ResetAndDisableNonBackgroundDevices;
        }
        return sb.ToString();
    }
}
