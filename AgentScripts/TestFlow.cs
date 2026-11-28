using System.Linq;
using System.Threading.Tasks;
using LastResistance.Level;
using LastResistance.Lives;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Uji alur: Main Menu → opening → (Spasi) → Ruined City → Game Over → Ulangi → pintu keluar → Area Result → Lanjut.
public static class TestFlow
{
    static async Task W(float s) { float e = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < e) await Task.Yield(); }
    static string Scene => SceneManager.GetActiveScene().name;

    public static async Task<string> Run(string step)
    {
        var s = InputSystem.settings;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        var kb = InputSystem.AddDevice<Keyboard>("AgentFlowKb");
        try
        {
            switch (step)
            {
                case "start":
                    GameObject.Find("UI/Area/Tombol/StartGame").GetComponent<Button>().onClick.Invoke();
                    await W(1.0f);
                    return $"Setelah Start Game: scene {Scene}";
                case "skip":
                    InputSystem.QueueStateEvent(kb, new KeyboardState(Key.Space)); await W(0.1f);
                    InputSystem.QueueStateEvent(kb, new KeyboardState()); await W(1.2f);
                    { float ti = Time.realtimeSinceStartup; while (LastResistance.Core.LevelIntro.Active && Time.realtimeSinceStartup - ti < 8f) await Task.Yield(); } // tunggu animasi masuk level
                    return $"Setelah Spasi: scene {Scene}";
                case "gameover":
                    for (int i = 0; i < 3; i++) { LivesManager.Instance.LoseLife(); await W(0.8f); }
                    bool go = LivesManager.Instance.IsGameOver;
                    LivesManager.Instance.RestartArea(); await W(1.0f);
                    return $"Game Over={go}, setelah Ulangi Area: scene {Scene}, nyawa {LivesManager.Instance.Lives}";
                case "exit":
                {
                    foreach (var m in Object.FindObjectsByType<LastResistance.Enemies.Mutant>(FindObjectsSortMode.None)) m.gameObject.SetActive(false);
                    var move = Object.FindAnyObjectByType<PlayerMovement>();
                    move.Teleport(new Vector2(296f, 1.02f)); await W(0.4f);
                    InputSystem.QueueStateEvent(kb, new KeyboardState(Key.D));
                    float t0 = Time.realtimeSinceStartup;
                    while (!AreaExit.AreaFinished && Time.realtimeSinceStartup - t0 < 5f) await Task.Yield();
                    InputSystem.QueueStateEvent(kb, new KeyboardState()); await W(1.0f);
                    string V(string n) => GameObject.Find("UI/AreaResult/Panel/Kotak/" + n).GetComponent<Text>().text;
                    return $"Masuk pintu di x {move.transform.position.x:0.0}: area selesai={AreaExit.AreaFinished}, timeScale {Time.timeScale}, input gameplay {(InputSystem.actions.FindActionMap("Gameplay").enabled ? "aktif" : "mati")}\n" +
                           $"Area Result: '{V("Judul")}' | waktu area {V("V_Waktu area")} | total {V("V_Total sementara")} | Secret {V("V_Secret Mission")} | Game Over {V("V_Game Over")}\n  catatan: {V("Catatan")}";
                }
                case "continue":
                    GameObject.Find("UI/AreaResult/Panel/Kotak/Lanjut").GetComponent<Button>().onClick.Invoke();
                    await W(1.2f);
                    return $"Setelah Lanjut: scene {Scene}, timeScale {Time.timeScale}";
            }
            return "?";
        }
        finally
        {
            foreach (var d in InputSystem.devices.ToArray()) if (d.name.StartsWith("Agent")) InputSystem.RemoveDevice(d);
            s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.PointersAndKeyboardsRespectGameViewFocus;
            s.backgroundBehavior = InputSettings.BackgroundBehavior.ResetAndDisableNonBackgroundDevices;
        }
    }
}
