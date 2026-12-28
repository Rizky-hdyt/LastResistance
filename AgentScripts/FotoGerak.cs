using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Level;
using LastResistance.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
// Foto Rex saat memanjat atau di tangga miring, dari Play mode (25 Desember 2026). Setiap foto = potongan layar 640 x 360 (1x).
// Argumen: nomor level | folder | daftar "nama:x:y:tombol:detik" dipisah koma. Rex dipindahkan ke x,y (tengah badan), tombol ditahan
// selama sekian detik, lalu difoto. Tombol boleh lebih dari satu: W+D. Tidak ada progres yang disimpan.
public static class FotoGerak
{
    static readonly string[] Scenes = { "Level1_RuinedCity", "Level2_Factory", "Level3_ContaminatedZone" };
    static async Task Main(float s) { float end = Time.time + s; while (Time.time < end) await Task.Yield(); }

    public static async Task<string> Run(string level, string folder, string daftar)
    {
        if (!EditorApplication.isPlaying) return "Jalankan dari Play mode";
        var log = new StringBuilder(); Directory.CreateDirectory(folder);
        string profil = LastResistance.Meta.PlayerSession.Username; LastResistance.Meta.PlayerSession.Username = "UjiTanpaProgres";
        var set = InputSystem.settings; var bg = set.backgroundBehavior; var ed = set.editorInputBehaviorInPlayMode;
        set.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; set.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        var kb = InputSystem.AddDevice<Keyboard>("KeyboardUji");
        try
        {
            Time.timeScale = 1f; SceneManager.LoadScene(Scenes[int.Parse(level) - 1]); await Task.Yield();
            float end = Time.realtimeSinceStartup + 9f; Time.timeScale = 8f; await Task.Yield();
            while (LastResistance.Core.LevelIntro.Active && Time.realtimeSinceStartup < end) await Task.Yield();
            Time.timeScale = 1f;
            foreach (var mb in Object.FindObjectsByType<MonoBehaviour>())
                if (mb is LastResistance.Enemies.Zombie || mb is LastResistance.Enemies.Soldier || mb is FallingDebris || mb is LastResistance.UI.TutorialHint) mb.gameObject.SetActive(false);
            foreach (var h in Object.FindObjectsByType<Hazard>()) h.enabled = false;
            var p = Object.FindAnyObjectByType<PlayerMovement>();
            foreach (var item in daftar.Split(','))
            {
                var f = item.Split(':'); var inv = System.Globalization.CultureInfo.InvariantCulture;
                var at = new Vector2(float.Parse(f[1], inv), float.Parse(f[2], inv)); p.Teleport(at); Batas(at); await Main(0.35f);
                var keys = f[3] == "-" ? new Key[0] : f[3].Split('+').Select(k => (Key)System.Enum.Parse(typeof(Key), k)).ToArray();
                InputSystem.QueueStateEvent(kb, new KeyboardState(keys)); await Main(float.Parse(f[4], inv));
                await Foto(folder + "/" + f[0] + ".png");
                log.AppendLine($"{f[0]}: x {p.transform.position.x:0.###} y {p.transform.position.y:0.###} panjat {p.IsClimbing} tanah {p.IsGrounded}");
                InputSystem.QueueStateEvent(kb, new KeyboardState()); await Main(0.1f);
            }
        }
        finally { InputSystem.QueueStateEvent(kb, new KeyboardState()); await Task.Yield(); await Task.Yield(); InputSystem.RemoveDevice(kb); set.backgroundBehavior = bg; set.editorInputBehaviorInPlayMode = ed; Time.timeScale = 1f; LastResistance.Meta.PlayerSession.Username = profil; }
        return log.ToString();
    }

    // Batas kamera ruang rahasia kalau titiknya ada di dalamnya, selain itu batas level.
    static void Batas(Vector2 p)
    {
        var cam = Object.FindAnyObjectByType<LastResistance.Core.CameraFollow>(); Vector2? min = null, max = null;
        foreach (var m in Object.FindObjectsByType<SecretMission>())
        {
            var so = new SerializedObject(m); Vector2 a = so.FindProperty("cameraMin").vector2Value, b = so.FindProperty("cameraMax").vector2Value;
            if (p.x >= a.x && p.x <= b.x && p.y >= a.y && p.y <= b.y) { min = a; max = b; }
            else if (min == null) { var t = typeof(SecretMission); var bf = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance; min = (Vector2)t.GetField("levelMin", bf).GetValue(m); max = (Vector2)t.GetField("levelMax", bf).GetValue(m); }
        }
        if (min != null) cam.SetBounds(min.Value, max.Value);
    }

    static async Task Foto(string file)
    {
        string tmp = file + ".tmp.png"; if (File.Exists(tmp)) File.Delete(tmp);
        ScreenCapture.CaptureScreenshot(tmp); float end = Time.realtimeSinceStartup + 4f;
        while (!File.Exists(tmp) && Time.realtimeSinceStartup < end) await Task.Yield(); await Task.Yield(); await Task.Yield();
        var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); t.LoadImage(File.ReadAllBytes(tmp)); File.Delete(tmp);
        const int W = 640, H = 360; float sx = t.width / (float)W, sy = t.height / (float)H; var src = t.GetPixels32(); var o = new Color32[W * H];
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { var c = src[(int)((y + 0.5f) * sy) * t.width + (int)((x + 0.5f) * sx)]; c.a = 255; o[y * W + x] = c; }
        var r = new Texture2D(W, H, TextureFormat.RGBA32, false); r.SetPixels32(o); File.WriteAllBytes(file, r.EncodeToPNG()); Object.DestroyImmediate(t); Object.DestroyImmediate(r);
    }
}
