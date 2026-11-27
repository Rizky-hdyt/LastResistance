using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Health;
using LastResistance.Level;
using LastResistance.Player;
using LastResistance.Weapons;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Uji: lengan saat lari menjauhi kursor, menembak ke belakang sambil mundur, dan medkit (selesai + batal).
public static class TestMedkitGun
{
    static async Task W(float s) { float e = Time.time + s; while (Time.time < e) await Task.Yield(); }
    static PlayerMovement M => Object.FindAnyObjectByType<PlayerMovement>();
    static string Body => M.transform.Find("Visual").GetComponent<SpriteRenderer>().sprite.name.Replace("Rex_", "");

    public static async Task<string> Run(string step)
    {
        var sb = new StringBuilder();
        var s = InputSystem.settings;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        var kb = InputSystem.AddDevice<Keyboard>("AgentMgKb");
        var mouse = InputSystem.AddDevice<Mouse>("AgentMgMouse");
        try
        {
            var m = M; var hp = m.GetComponent<PlayerHealth>(); var facing = m.GetComponent<PlayerFacing>();
            var pivot = m.transform.Find("AimPivot"); var visual = m.transform.Find("Visual");
            Vector2 Screen(Vector3 world) => Camera.main.WorldToScreenPoint(world);
            if (step == "gun")
            {
                var chest = Object.FindAnyObjectByType<WeaponChest>();
                m.Teleport((Vector2)chest.transform.position + new Vector2(-1.5f, 0f)); await W(0.3f);
                chest.Interact(m.gameObject); await W(0.2f);
                // Lari ke kanan, kursor di kiri, tanpa menembak.
                for (int i = 0; i < 8; i++)
                {
                    InputSystem.QueueStateEvent(mouse, new MouseState { position = Screen(m.transform.position + new Vector3(-5f, 1f)) });
                    InputSystem.QueueStateEvent(kb, new KeyboardState(Key.D)); await W(0.05f);
                }
                sb.AppendLine($"Lari kanan, kursor kiri: hadap {facing.Direction}, lengan sudut {pivot.eulerAngles.z:0} (harap 0 = ke depan), bahu x {pivot.localPosition.x:0.00}, badan {Body}");
                // Tahan tembak: badan berbalik ke kursor, kaki mundur.
                float x0 = m.transform.position.x;
                var bullets0 = Object.FindObjectsByType<Projectile>(FindObjectsSortMode.None).Length;
                for (int i = 0; i < 10; i++)
                {
                    var st = new MouseState { position = Screen(m.transform.position + new Vector3(-5f, 1f)) }.WithButton(MouseButton.Left, i % 6 < 2);
                    InputSystem.QueueStateEvent(mouse, st);
                    InputSystem.QueueStateEvent(kb, new KeyboardState(Key.D)); await W(0.05f);
                }
                var anim = visual.GetComponent<Animator>();
                var bullet = Object.FindObjectsByType<Projectile>(FindObjectsSortMode.None).FirstOrDefault();
                sb.AppendLine($"Tembak ke kiri sambil jalan ke kanan: hadap {facing.Direction} (harap -1), maju x {m.transform.position.x - x0:0.00} (harap > 0), RunSpeed {anim.GetFloat("RunSpeed")} (harap -1), lengan sudut {pivot.eulerAngles.z:0} (harap ±180), badan {Body}" +
                    (bullet != null ? $", peluru di x {bullet.transform.position.x - m.transform.position.x:0.00} dari badan" : ", peluru: -"));
                InputSystem.QueueStateEvent(kb, new KeyboardState()); InputSystem.QueueStateEvent(mouse, new MouseState { position = Screen(m.transform.position + new Vector3(-5f, 1f)) });
                await W(0.4f);
            }
            if (step == "medkit")
            {
                var med = m.GetComponent<PlayerMedkit>();
                var bar = m.transform.Find("MedkitBar/Fill").gameObject;
                med.Add(2);
                await W(1.1f); // kebal habis
                hp.TakeDamage(60, (Vector2)m.transform.position + Vector2.right); await W(1.1f);
                int before = hp.CurrentHP;
                InputSystem.QueueStateEvent(kb, new KeyboardState(Key.C)); await W(0.05f);
                InputSystem.QueueStateEvent(kb, new KeyboardState(Key.D)); await W(0.3f);
                float xk = m.transform.position.x;
                await W(0.2f);
                sb.AppendLine($"Tekan C (HP {before}): memakai={med.IsUsing}, badan {Body}, bar tampil={bar.activeSelf}, jongkok bergerak {m.transform.position.x - xk:0.00} tile (harap 0)");
                await W(0.4f);
                float x1 = m.transform.position.x; await W(0.5f);
                sb.AppendLine($"Setelah jongkok: badan {Body}, kecepatan {(m.transform.position.x - x1) / 0.5f:0.00} tile/s (harap 2,75), progres {med.Progress:0.00}");
                await W(2.0f);
                sb.AppendLine($"Selesai 3 s: HP {before} → {hp.CurrentHP} (harap +50), sisa medkit {med.Count} (harap 1), memakai={med.IsUsing}, bar tampil={bar.activeSelf}");
                InputSystem.QueueStateEvent(kb, new KeyboardState()); await W(0.3f);
                float x2 = m.transform.position.x;
                InputSystem.QueueStateEvent(kb, new KeyboardState(Key.A)); await W(0.4f);
                sb.AppendLine($"Kecepatan normal lagi: {(x2 - m.transform.position.x) / 0.4f:0.00} tile/s (harap ±5,5)");
                InputSystem.QueueStateEvent(kb, new KeyboardState()); await W(1.1f);
                // Batal saat terkena serangan
                InputSystem.QueueStateEvent(kb, new KeyboardState(Key.C)); await W(0.05f);
                InputSystem.QueueStateEvent(kb, new KeyboardState()); await W(1.0f);
                hp.TakeDamage(11, (Vector2)m.transform.position + Vector2.right); await W(0.05f);
                sb.AppendLine($"Kena serangan saat memakai: memakai={med.IsUsing} (harap False), sisa medkit {med.Count} (harap 1, tidak terpakai), bar tampil={bar.activeSelf}");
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
