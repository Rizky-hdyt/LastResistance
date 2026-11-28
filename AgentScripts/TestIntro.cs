using System.Linq;
using System.Threading.Tasks;
using LastResistance.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

// Screenshot masuk level: lewati opening dengan Spasi, lalu bekukan editor pada detik tertentu animasi kabut + zoom out.
public static class TestIntro
{
    public static async Task<string> Run(string step, float seconds)
    {
        if (step == "skip_freeze")
        {
            var s = InputSystem.settings;
            s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            var kb = InputSystem.AddDevice<Keyboard>("AgentIntroKb");
            InputSystem.QueueStateEvent(kb, new KeyboardState(Key.Space));
            float e = Time.realtimeSinceStartup + 0.1f; while (Time.realtimeSinceStartup < e) await Task.Yield();
            InputSystem.QueueStateEvent(kb, new KeyboardState());
            foreach (var d in InputSystem.devices.ToArray()) if (d.name.StartsWith("Agent")) InputSystem.RemoveDevice(d);
            s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.PointersAndKeyboardsRespectGameViewFocus;
            s.backgroundBehavior = InputSettings.BackgroundBehavior.ResetAndDisableNonBackgroundDevices;
            float t0 = Time.realtimeSinceStartup;
            while (SceneManager.GetActiveScene().name != "Level1_RuinedCity" && Time.realtimeSinceStartup - t0 < 10f) await Task.Yield();
            while (!LevelIntro.Active && Time.realtimeSinceStartup - t0 < 12f) await Task.Yield();
        }
        float start = Time.time;
        while (Time.time - start < seconds) await Task.Yield();
        Debug.Break();
        return $"dibekukan pada {Time.time - start:0.00} s, animasi aktif={LevelIntro.Active}, ukuran kamera {Camera.main.orthographicSize:0.00}, kamera x {Camera.main.transform.position.x:0.0}";
    }
}
