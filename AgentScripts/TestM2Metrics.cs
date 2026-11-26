using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Uji metrik lompat GDD 9.1 di Play mode dengan keyboard virtual (input lewat Input System seperti pemain asli).
public static class TestM2Metrics
{
    static Keyboard kb;
    static Rigidbody2D body;
    static PlayerMovement move;

    static void Keys(params Key[] keys)
    {
        InputSystem.QueueStateEvent(kb, new KeyboardState(keys));
    }

    static async Task Frames(int n)
    {
        for (int i = 0; i < n; i++) await Task.Yield();
    }

    static async Task WaitFixed(float seconds)
    {
        float end = Time.time + seconds;
        while (Time.time < end) await Task.Yield();
    }

    static async Task Reset(float x, float feetY)
    {
        Keys();
        body.position = new Vector2(x, feetY + 1f);
        body.linearVelocity = Vector2.zero;
        await WaitFixed(0.4f);
    }

    // Melompat di tempat; kembalikan tinggi kaki maksimal di atas lantai awal.
    static async Task<float> JumpInPlace(float holdSeconds)
    {
        await Reset(-4f, 0f);
        float startFeet = body.position.y - 1f, maxFeet = startFeet;
        Keys(Key.Space);
        float releaseAt = Time.time + holdSeconds;
        bool released = holdSeconds <= 0f;
        if (released) { await Frames(1); Keys(); }
        float end = Time.time + 1.5f;
        while (Time.time < end)
        {
            if (!released && Time.time >= releaseAt) { Keys(); released = true; }
            maxFeet = Mathf.Max(maxFeet, body.position.y - 1f);
            await Task.Yield();
        }
        Keys();
        return maxFeet - startFeet;
    }

    // Lari ke kanan dan lompat (tahan penuh) di x = jumpX. Tombol dilepas saat pertama kali mendarat.
    // Kembalikan posisi kaki di titik pendaratan.
    static async Task<Vector2> RunAndJump(float startX, float jumpX)
    {
        await Reset(startX, 0f);
        Keys(Key.D);
        while (body.position.x < jumpX) await Task.Yield();
        Keys(Key.D, Key.Space);
        float timeout = Time.time + 3f;
        while (move.IsGrounded && Time.time < timeout) await Task.Yield();   // lepas landas
        while (!move.IsGrounded && Time.time < timeout) await Task.Yield();  // mendarat
        Keys();
        await WaitFixed(0.2f);
        return new Vector2(body.position.x, body.position.y - 1f);
    }

    static async Task<bool> CoyoteJump(float delayAfterEdge)
    {
        await Reset(30f, 0f);
        Keys(Key.D);
        while (body.position.x < 33.6f) await Task.Yield(); // badan sudah lewat tepi lantai (x = 33)
        await WaitFixed(delayAfterEdge);
        Keys(Key.D, Key.Space);
        await WaitFixed(0.06f); // dicek sebelum sempat jatuh ke dasar lubang (±0,3 s)
        bool jumped = body.linearVelocity.y > 1f;
        Keys();
        await WaitFixed(1.2f);
        return jumped;
    }

    public static async Task<string> Run()
    {
        if (!Application.isPlaying) return "Harus di Play mode";
        var sb = new StringBuilder();
        var settings = InputSystem.settings;
        var oldBehavior = settings.editorInputBehaviorInPlayMode;
        var oldBackground = settings.backgroundBehavior;
        settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; // tes berjalan saat jendela Unity tidak aktif
        kb = InputSystem.AddDevice<Keyboard>("AgentTestKeyboard");
        try
        {
            move = UnityEngine.Object.FindAnyObjectByType<PlayerMovement>();
            body = move.GetComponent<Rigidbody2D>();
            var d = move.Data;
            sb.AppendLine($"Turunan: waktu ke puncak {d.TimeToApex:0.000} s, gravitasi {d.JumpGravity:0.00} tile/s², v awal {d.JumpVelocityForHeight(d.maxJumpHeight, Time.fixedDeltaTime):0.00} tile/s, gravityScale {body.gravityScale:0.000}");

            // Kecepatan jalan
            await Reset(-6f, 0f);
            Keys(Key.D);
            await WaitFixed(0.2f);
            float x0 = body.position.x, t0 = Time.time;
            await WaitFixed(1.0f);
            float speed = (body.position.x - x0) / (Time.time - t0);
            Keys();
            sb.AppendLine($"Kecepatan jalan: {speed:0.00} tile/s (target 5,5)");

            float full = await JumpInPlace(2f);
            float tap = await JumpInPlace(0f);
            float half = await JumpInPlace(0.15f);
            sb.AppendLine($"Lompat ditahan penuh: {full:0.00} tile (target 3) | ditekan sebentar: {tap:0.00} tile (target 1) | ditahan 0,15 s: {half:0.00} tile");

            // Tinggi: jalan menuju tangga dan lompat sebelum menabrak dinding tangga.
            var s2 = await RunAndJump(2f, 4.0f);
            sb.AppendLine($"Tangga 2 tile  → kaki di y={s2.y:0.00} x={s2.x:0.00} : {(s2.y > 1.9f ? "NAIK" : "GAGAL")} (harus naik)");
            var s3 = await RunAndJump(9.5f, 11.2f);
            sb.AppendLine($"Tangga 3 tile  → kaki di y={s3.y:0.00} x={s3.x:0.00} : {(s3.y > 2.9f ? "NAIK" : "GAGAL")} (maksimal, idealnya naik)");
            var s35 = await RunAndJump(16.5f, 18.2f);
            sb.AppendLine($"Tangga 3,5 tile → kaki di y={s35.y:0.00} x={s35.x:0.00} : {(s35.y > 3.4f ? "NAIK" : "GAGAL")} (harus gagal)");

            // Celah: lompat tepat di tepi (tepi kanan lantai − setengah lebar badan).
            // Lewat = mendarat di lantai seberang (kaki di y≈0, bukan di dasar lubang y=-2).
            var g3 = await RunAndJump(23f, 25.5f);
            sb.AppendLine($"Celah 3 tile   → mendarat x={g3.x:0.00} y={g3.y:0.00} : {(g3.y > -0.1f ? "LEWAT" : "JATUH")} (harus lewat)");
            var g4 = await RunAndJump(30f, 32.5f);
            sb.AppendLine($"Celah 4 tile   → mendarat x={g4.x:0.00} y={g4.y:0.00} : {(g4.y > -0.1f ? "LEWAT" : "JATUH")} (maksimal, idealnya lewat)");
            var g45 = await RunAndJump(38f, 40.5f);
            sb.AppendLine($"Celah 4,5 tile → mendarat x={g45.x:0.00} y={g45.y:0.00} : {(g45.y > -0.1f ? "LEWAT" : "JATUH")} (harus jatuh)");

            // Coyote time 0,1 s: lompat sesaat setelah meninggalkan tepi harus bisa, terlambat harus gagal.
            bool coyoteEarly = await CoyoteJump(0.02f);
            bool coyoteLate = await CoyoteJump(0.2f);
            sb.AppendLine($"Coyote: lompat 0,02 s setelah tepi → {(coyoteEarly ? "BISA" : "TIDAK")} (harus bisa) | 0,2 s setelah tepi → {(coyoteLate ? "BISA" : "TIDAK")} (harus tidak)");

            // Jump buffer: tekan Spasi 0,08 s sebelum mendarat.
            await Reset(-4f, 0f);
            Keys(Key.Space); await WaitFixed(0.05f); Keys();
            while (body.linearVelocity.y > 0f) await Task.Yield();
            float landTime = EstimateLandTime();
            await WaitUntilTime(landTime - 0.08f);
            Keys(Key.Space); await Frames(2); Keys();
            await WaitFixed(0.25f);
            bool buffered = body.position.y - 1f > 0.3f;
            await WaitFixed(1.2f);
            sb.AppendLine($"Buffer 0,08 s sebelum mendarat: {(buffered ? "LOMPAT lagi" : "TIDAK lompat")} (harus lompat lagi)");
        }
        catch (Exception e) { sb.AppendLine("ERROR: " + e); }
        finally
        {
            Keys();
            await Reset(0f, 0f);
            InputSystem.RemoveDevice(kb);
            settings.editorInputBehaviorInPlayMode = oldBehavior;
            settings.backgroundBehavior = oldBackground;
        }
        return sb.ToString();
    }

    // Lompat penuh di bawah langit-langit 5 tile (x = 56, GDD 9.1). Kembalikan tinggi kaki maksimal.
    public static async Task<string> Ceiling()
    {
        move = UnityEngine.Object.FindAnyObjectByType<PlayerMovement>();
        body = move.GetComponent<Rigidbody2D>();
        var settings = InputSystem.settings;
        var oldBehavior = settings.editorInputBehaviorInPlayMode;
        var oldBackground = settings.backgroundBehavior;
        settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; // tes berjalan saat jendela Unity tidak aktif
        kb = InputSystem.AddDevice<Keyboard>("AgentTestKeyboard");
        float maxFeet = 0f;
        try
        {
            await Reset(56f, 0f);
            Keys(Key.A); await Frames(3); Keys(); await WaitFixed(0.3f); // pemanasan perangkat virtual
            await Reset(56f, 0f);
            Keys(Key.Space);
            float end = Time.time + 1.2f;
            while (Time.time < end) { maxFeet = Mathf.Max(maxFeet, body.position.y - 1f); await Task.Yield(); }
            Keys();
            await Reset(0f, 0f);
        }
        finally
        {
            InputSystem.RemoveDevice(kb);
            settings.editorInputBehaviorInPlayMode = oldBehavior;
            settings.backgroundBehavior = oldBackground;
        }
        return $"Langit-langit 5 tile: kaki naik maksimal {maxFeet:0.00} tile, kepala di {maxFeet + 2f:0.00} tile (target lompatan penuh 3 tile tidak terpotong)";
    }

    static bool IsOnGround() => move.IsGrounded;

    static float EstimateLandTime()
    {
        // Sedang turun dari puncak di lantai y=0: t = √(2h/g)
        float h = body.position.y - 1f;
        return Time.time + Mathf.Sqrt(2f * Mathf.Max(h, 0f) / move.Data.JumpGravity);
    }

    static async Task WaitUntilTime(float t)
    {
        while (Time.time < t) await Task.Yield();
    }
}
