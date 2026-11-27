using System.Linq;
using System.Threading.Tasks;
using LastResistance.Level;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Uji visual Rex baru: ambil pistol, bidik ke arah tertentu, lalu bekukan untuk screenshot.
public static class TestRexArm
{
    static async Task W(float s) { float e = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < e) await Task.Yield(); }

    // args: dx, dy (arah kursor dari bahu, tile), langkah: "pick" ambil pistol dulu
    public static async Task<string> Run(float dx, float dy, bool pick)
    {
        var move = Object.FindAnyObjectByType<PlayerMovement>();
        if (pick)
        {
            var chest = Object.FindAnyObjectByType<WeaponChest>();
            move.Teleport((Vector2)chest.transform.position + new Vector2(-1.5f, 1f));
            await W(0.3f);
            chest.Interact(move.gameObject);
            await W(0.2f);
        }
        var s = InputSystem.settings;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        var mouse = InputSystem.AddDevice<Mouse>("AgentArmMouse");
        try
        {
            var shoulder = move.transform.Find("AimPivot").position;
            var pos = (Vector2)Camera.main.WorldToScreenPoint(shoulder + new Vector3(dx, dy, 0f));
            InputSystem.QueueStateEvent(mouse, new MouseState { position = pos }); await W(0.1f);
            InputSystem.QueueStateEvent(mouse, new MouseState { position = pos }.WithButton(MouseButton.Left, true)); await W(0.03f);
            Debug.Break(); // bekukan saat kilatan laras terlihat
            await W(0.2f);
            var gun = move.transform.Find("AimPivot/Gun").GetComponent<SpriteRenderer>();
            var body = move.transform.Find("Visual").GetComponent<SpriteRenderer>();
            return $"lengan {(gun.enabled ? "tampil" : "tersembunyi")} order {gun.sortingOrder} (badan {body.sortingOrder}), sudut {move.transform.Find("AimPivot").eulerAngles.z:0}, sprite badan {body.sprite.name}";
        }
        finally
        {
            foreach (var d in InputSystem.devices.ToArray()) if (d.name.StartsWith("Agent")) InputSystem.RemoveDevice(d);
            s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.PointersAndKeyboardsRespectGameViewFocus;
            s.backgroundBehavior = InputSettings.BackgroundBehavior.ResetAndDisableNonBackgroundDevices;
        }
    }
}
