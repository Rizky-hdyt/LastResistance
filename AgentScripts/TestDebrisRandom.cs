using System.Text;
using System.Threading.Tasks;
using LastResistance.Health;
using LastResistance.Level;
using LastResistance.Lives;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

// Reruntuhan jatuh dengan waktu acak: pemain berlari terus melewati satu reruntuhan berkali-kali; hitung berapa kali kena.
public static class TestDebrisRandom
{
    static async Task W(float s) { float e = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < e) await Task.Yield(); }

    public static async Task<string> Run(string debrisName, int trials)
    {
        SceneManager.LoadScene("Level1_RuinedCity"); await W(1.5f);
        var move = Object.FindAnyObjectByType<PlayerMovement>();
        var health = move.GetComponent<PlayerHealth>();
        var deb = GameObject.Find(debrisName).GetComponent<FallingDebris>();
        // Musuh dimatikan agar damage hanya dari reruntuhan.
        foreach (var e in Object.FindObjectsByType<LastResistance.Enemies.Soldier>()) e.gameObject.SetActive(false);
        foreach (var t in Object.FindObjectsByType<Transform>()) if (t.name.StartsWith("Mutant_")) t.gameObject.SetActive(false);
        var s = InputSystem.settings;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        var kb = InputSystem.AddDevice<Keyboard>("AgentKbDebris");
        int hits = 0; var sb = new StringBuilder();
        try
        {
            for (int i = 0; i < trials; i++)
            {
                ((ICheckpointState)deb).RestoreState();
                health.RestoreFull();
                move.Teleport(new Vector2(deb.transform.position.x - 4.5f, 0.05f));
                await W(1.7f); // kebal habis
                int hp = health.CurrentHP; float hitX = 0f;
                System.Action<int> onDmg = _ => hitX = move.transform.position.x - deb.transform.position.x;
                health.Damaged += onDmg;
                InputSystem.QueueStateEvent(kb, new KeyboardState(Key.D));
                await W(1.4f);
                InputSystem.QueueStateEvent(kb, new KeyboardState());
                health.Damaged -= onDmg;
                bool hit = health.CurrentHP < hp;
                if (hit) hits++;
                var wt = (float)typeof(FallingDebris).GetField("warningTime", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(deb);
                sb.Append($"{(hit ? "K" : ".")}{wt:0.00}@{hitX:0.0} ");
            }
        }
        finally
        {
            InputSystem.RemoveDevice(kb);
            s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.PointersAndKeyboardsRespectGameViewFocus;
            s.backgroundBehavior = InputSettings.BackgroundBehavior.ResetAndDisableNonBackgroundDevices;
        }
        return $"{debrisName}: kena {hits}/{trials} kali saat berlari terus ({sb})";
    }
}
