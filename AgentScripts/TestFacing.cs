using System.Text;
using System.Threading.Tasks;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Uji GDD A.4 (revisi): bergerak → hadap arah gerak; diam → hadap kursor; saat menyerang → hadap kursor.
public static class TestFacing
{
    public static async Task<string> Run()
    {
        var s = InputSystem.settings;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        var kb = InputSystem.AddDevice<Keyboard>("AgentFacingKeyboard");
        var mouse = InputSystem.AddDevice<Mouse>("AgentFacingMouse");
        var sb = new StringBuilder();
        try
        {
            var facing = Object.FindAnyObjectByType<PlayerFacing>();
            var move = facing.GetComponent<PlayerMovement>();
            move.Teleport(new Vector2(20f, 1.02f));
            async Task W(float t) { float e = Time.realtimeSinceStartup + t; while (Time.realtimeSinceStartup < e) await Task.Yield(); }
            void Cursor(float dx)
            {
                var screen = Camera.main.WorldToScreenPoint(facing.transform.position + new Vector3(dx, 0.5f, 0f));
                InputSystem.QueueStateEvent(mouse, new MouseState { position = screen });
            }

            Cursor(4f); InputSystem.QueueStateEvent(kb, new KeyboardState()); await W(0.2f);
            sb.AppendLine($"Diam, kursor kanan → hadap {facing.Direction} (harap 1)");
            Cursor(4f); InputSystem.QueueStateEvent(kb, new KeyboardState(Key.A)); await W(0.2f);
            sb.AppendLine($"Jalan ke kiri, kursor kanan → hadap {facing.Direction} (harap -1, ikut arah gerak)");
            facing.FaceCursorFor(0.4f); await W(0.1f);
            sb.AppendLine($"Jalan ke kiri sambil menyerang → hadap {facing.Direction} (harap 1, ke kursor)");
            await W(0.5f);
            sb.AppendLine($"Setelah serangan selesai, masih jalan ke kiri → hadap {facing.Direction} (harap -1)");
            InputSystem.QueueStateEvent(kb, new KeyboardState()); Cursor(4f); await W(0.2f);
            sb.AppendLine($"Berhenti, kursor kanan → hadap {facing.Direction} (harap 1)");
            Cursor(-4f); InputSystem.QueueStateEvent(kb, new KeyboardState(Key.D)); await W(0.2f);
            sb.AppendLine($"Jalan ke kanan, kursor kiri → hadap {facing.Direction} (harap 1)");
            InputSystem.QueueStateEvent(kb, new KeyboardState()); await W(0.1f);
        }
        finally
        {
            InputSystem.RemoveDevice(kb); InputSystem.RemoveDevice(mouse);
            s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.PointersAndKeyboardsRespectGameViewFocus;
            s.backgroundBehavior = InputSettings.BackgroundBehavior.ResetAndDisableNonBackgroundDevices;
        }
        return sb.ToString();
    }
}
