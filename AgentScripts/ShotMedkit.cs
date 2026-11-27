using System.Linq;
using System.Threading.Tasks;
using LastResistance.Health;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
// Bekukan saat Rex memakai medkit: at = detik setelah C ditekan (jongkok < 0,6; berjalan pelan setelahnya).
public static class ShotMedkit
{
    public static async Task<string> Run(float at)
    {
        var s = InputSystem.settings;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        var kb = InputSystem.AddDevice<Keyboard>("AgentShMk");
        var m = Object.FindAnyObjectByType<PlayerMovement>();
        try
        {
            m.Teleport(new Vector2(24f, 1f));
            m.GetComponent<PlayerMedkit>().Add(1);
            m.GetComponent<PlayerHealth>().TakeDamage(60, new Vector2(30f, 1f));
            float e = Time.time + 1.1f; while (Time.time < e) await Task.Yield();
            InputSystem.QueueStateEvent(kb, new KeyboardState(Key.C));
            e = Time.time + 0.05f; while (Time.time < e) await Task.Yield();
            InputSystem.QueueStateEvent(kb, new KeyboardState(Key.D));
            e = Time.time + at; while (Time.time < e) await Task.Yield();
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
