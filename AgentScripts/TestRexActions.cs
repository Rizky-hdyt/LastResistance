using System.Linq;
using System.Threading.Tasks;
using LastResistance.Health;
using LastResistance.Level;
using LastResistance.Lives;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Uji Rex: lari sambil membidik (badan bersenjata + bahu), terkena serangan, mati, respawn + bangun.
// Tiap langkah membekukan Editor (Debug.Break) agar bisa di-screenshot; lanjutkan dengan isPaused = false.
public static class TestRexActions
{
    static async Task W(float s) { float e = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < e) await Task.Yield(); }
    static PlayerMovement Move => Object.FindAnyObjectByType<PlayerMovement>();
    static string Body => Move.transform.Find("Visual").GetComponent<SpriteRenderer>().sprite.name;
    static string Arm
    {
        get
        {
            var g = Move.transform.Find("Visual/BadanAtas").GetComponent<SpriteRenderer>();
            return g.enabled ? $"lengan tampil, bahu y {Move.transform.Find("AimPivot").localPosition.y:0.000}" : "lengan tersembunyi";
        }
    }

    public static async Task<string> Run(string step)
    {
        var s = InputSystem.settings;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        var kb = InputSystem.AddDevice<Keyboard>("AgentActKb");
        var mouse = InputSystem.AddDevice<Mouse>("AgentActMouse");
        try
        {
            var m = Move;
            var hp = m.GetComponent<PlayerHealth>();
            if (step == "run")
            {
                var chest = Object.FindAnyObjectByType<WeaponChest>();
                m.Teleport((Vector2)chest.transform.position + new Vector2(-1.5f, 0f));
                await W(0.3f);
                chest.Interact(m.gameObject);
                await W(0.2f);
                var shots = new System.Text.StringBuilder();
                for (int i = 0; i < 6; i++)
                {
                    var pos = (Vector2)Camera.main.WorldToScreenPoint(m.transform.position + new Vector3(6f, 1.5f, 0f));
                    InputSystem.QueueStateEvent(mouse, new MouseState { position = pos });
                    InputSystem.QueueStateEvent(kb, new KeyboardState(Key.D));
                    await W(0.083f);
                    shots.Append($"{Body}({m.transform.Find("AimPivot").localPosition.y:0.00}) ");
                }
                Debug.Break();
                await W(0.1f);
                return $"Lari bersenjata: {shots}\n{Arm}";
            }
            if (step == "hit")
            {
                hp.TakeDamage(11, (Vector2)m.transform.position + Vector2.right);
                await W(0.08f);
                Debug.Break(); await W(0.1f);
                return $"Kena serangan: badan {Body}, {Arm}";
            }
            if (step == "death")
            {
                await W(1.1f); // kebal 1 detik habis
                hp.TakeDamage(1000, (Vector2)m.transform.position + Vector2.right);
                await W(0.7f);
                Debug.Break(); await W(0.1f);
                return $"Mati (0,7 s): badan {Body}, {Arm}, nyawa {LivesManager.Instance.Lives}, sedang mati {LivesManager.Instance.IsDying}";
            }
            if (step == "rise")
            {
                await W(0.85f); // sisa animasi mati → respawn
                await W(0.25f);
                Debug.Break(); await W(0.1f);
                return $"Respawn: badan {Body}, {Arm}, nyawa {LivesManager.Instance.Lives}, posisi x {m.transform.position.x:0.0}";
            }
            if (step == "after")
            {
                await W(0.6f);
                return $"Setelah bangun: badan {Body}, {Arm}";
            }
            return "langkah tidak dikenal";
        }
        finally
        {
            foreach (var d in InputSystem.devices.ToArray()) if (d.name.StartsWith("Agent")) InputSystem.RemoveDevice(d);
            s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.PointersAndKeyboardsRespectGameViewFocus;
            s.backgroundBehavior = InputSettings.BackgroundBehavior.ResetAndDisableNonBackgroundDevices;
        }
    }
}
