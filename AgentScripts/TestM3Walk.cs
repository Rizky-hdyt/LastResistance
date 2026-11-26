using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Uji M3: bot berjalan dari spawn ke ujung S2 dengan keyboard virtual, melompati mobil, lubang, duri, dan puing.
public static class TestM3Walk
{
    public static async Task<string> Run()
    {
        var move = Object.FindAnyObjectByType<PlayerMovement>();
        var body = move.GetComponent<Rigidbody2D>();
        var playerCol = move.GetComponent<Collider2D>();
        var spikes = GameObject.FindObjectsByType<BoxCollider2D>(FindObjectsInactive.Exclude)
            .Where(c => c.isTrigger && c.name.StartsWith("Spike")).ToArray();

        var s = InputSystem.settings;
        var oldEditor = s.editorInputBehaviorInPlayMode; var oldBg = s.backgroundBehavior;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        var kb = InputSystem.AddDevice<Keyboard>("AgentWalkKeyboard");
        var sb = new StringBuilder();

        // Titik lompat (x tengah badan) sebelum tiap rintangan.
        var jumpAt = new Queue<(float x, string what)>(new[]
        {
            (7.6f, "mobil 1"), (16.6f, "mobil 2"), (33.2f, "lubang"), (38.7f, "duri"),
            (55.8f, "puing 1"), (66.8f, "puing 2"), (76.8f, "puing 3"),
        });

        float minFeet = float.MaxValue, maxFeet = float.MinValue;
        bool touchedSpike = false;
        var events = new List<string>();
        try
        {
            body.position = new Vector2(3f, 1f); body.linearVelocity = Vector2.zero;
            InputSystem.QueueStateEvent(kb, new KeyboardState());
            float t = Time.time + 0.4f; while (Time.time < t) await Task.Yield();

            InputSystem.QueueStateEvent(kb, new KeyboardState(Key.D));
            float timeout = Time.time + 25f, jumpRelease = -1f;
            while (Time.time < timeout && body.position.x < 88f)
            {
                float x = body.position.x, feet = body.position.y - 1f;
                if (jumpAt.Count > 0 && x >= jumpAt.Peek().x)
                {
                    var j = jumpAt.Dequeue();
                    events.Add($"lompat '{j.what}' di x={x:0.0}");
                    InputSystem.QueueStateEvent(kb, new KeyboardState(Key.D, Key.Space));
                    jumpRelease = Time.time + 0.5f;
                }
                if (jumpRelease > 0 && Time.time >= jumpRelease) { InputSystem.QueueStateEvent(kb, new KeyboardState(Key.D)); jumpRelease = -1f; }
                minFeet = Mathf.Min(minFeet, feet); maxFeet = Mathf.Max(maxFeet, feet);
                foreach (var sp in spikes) if (playerCol.IsTouching(sp)) touchedSpike = true;
                if (feet < -3f) { events.Add($"JATUH ke lubang di x={x:0.0}"); break; }
                await Task.Yield();
            }
            sb.AppendLine(string.Join(" | ", events));
            sb.AppendLine($"Akhir: x={body.position.x:0.0} (target ≥ 88), kaki terendah {minFeet:0.00}, tertinggi {maxFeet:0.00}, kena duri: {(touchedSpike ? "YA" : "tidak")}, jumlah duri di scene: {spikes.Length}");
            var cam = Camera.main;
            sb.AppendLine($"Kamera di x={cam.transform.position.x:0.0} y={cam.transform.position.y:0.0}");
        }
        finally
        {
            InputSystem.QueueStateEvent(kb, new KeyboardState());
            InputSystem.RemoveDevice(kb);
            s.editorInputBehaviorInPlayMode = oldEditor; s.backgroundBehavior = oldBg;
        }
        return sb.ToString();
    }
}
