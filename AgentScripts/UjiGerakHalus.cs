using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Core;
using LastResistance.Level;
using LastResistance.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

// Uji gerak halus (25 Desember 2026), Play mode, Level 1. Mengukur setiap frame: letak gambar Rex di layar saat berlari tetap (harus diam),
// waktu dari diam ke lari penuh dan dari lari ke berhenti, kamera tidak naik turun saat melompat, jarak langkah kaki, dan jongkok mendarat.
public static class UjiGerakHalus
{
    static async Task Main(float s) { float end = Time.time + s; while (Time.time < end) await Task.Yield(); }
    static Keyboard kb;
    static void Tekan(params Key[] k) => InputSystem.QueueStateEvent(kb, new KeyboardState(k));

    public static async Task<string> Run(string x0)
    {
        if (!EditorApplication.isPlaying) return "Jalankan dari Play mode";
        var log = new StringBuilder(); int bad = 0;
        void Cek(bool ok, string s) { log.AppendLine((ok ? "  " : "! ") + s); if (!ok) bad++; }
        string profil = LastResistance.Meta.PlayerSession.Username; LastResistance.Meta.PlayerSession.Username = "UjiTanpaProgres";
        var set = InputSystem.settings; var bg = set.backgroundBehavior; var ed = set.editorInputBehaviorInPlayMode;
        set.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; set.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        kb = InputSystem.AddDevice<Keyboard>("KeyboardUji");
        try
        {
            SceneManager.LoadScene("Level1_RuinedCity"); await Task.Yield();
            float end = Time.realtimeSinceStartup + 9f; Time.timeScale = 8f; await Task.Yield();
            while (LevelIntro.Active && Time.realtimeSinceStartup < end) await Task.Yield();
            Time.timeScale = 1f;
            foreach (var mb in Object.FindObjectsByType<MonoBehaviour>()) if (mb is LastResistance.Enemies.Zombie || mb is LastResistance.Enemies.Soldier || mb is FallingDebris) mb.gameObject.SetActive(false);
            foreach (var h in Object.FindObjectsByType<Hazard>()) h.enabled = false;
            Tekan(Key.Space); await Main(0.15f); Tekan(); await Main(0.3f); Tekan(Key.Space); await Main(0.15f); Tekan(); await Main(0.8f);
            var p = Object.FindAnyObjectByType<PlayerMovement>(); var body = p.GetComponent<Rigidbody2D>(); var gambar = p.transform.Find("Visual"); var cam = Camera.main; var an = gambar.GetComponent<Animator>();
            var pp = cam.GetComponent<UnityEngine.Rendering.Universal.PixelPerfectCamera>(); float px = 1f / (32f * pp.pixelRatio);
            log.AppendLine($"zoom {pp.pixelRatio}, piksel layar {px:0.####} tile, fps {1f / Time.smoothDeltaTime:0}");
            p.Teleport(new Vector2(float.Parse(x0, System.Globalization.CultureInfo.InvariantCulture), 2.9f)); _ = Last.cx; await Main(0.6f);
            Cek(Mathf.Abs(gambar.position.y - 1.875f) < px * 0.6f, $"telapak kaki {gambar.position.y:0.####}, lantai 1.875");

            // Mulai lari. (uji dengan posisi setelah LateUpdate: dibaca di awal frame berikutnya sebelum gambar diatur lagi)
            bool terhalang = false; float t0 = Time.time, penuh = -1f; Tekan(Key.D); var lay = new List<float>(); var kam = new List<float>();
            var langkah = new List<(float t, float x, int f)>(); 
            while (Time.time < t0 + 1.8f)
            {
                await Task.Yield(); float v = body.linearVelocity.x; if (penuh < 0f && v > p.Data.moveSpeed * 0.98f) penuh = Time.time - t0;
                if (Time.time > t0 + 0.9f) { lay.Add(Last.gx - Last.cx); kam.Add(Last.cx); if (v < p.Data.moveSpeed * 0.98f) terhalang = true; }
            }
            Cek(!terhalang, $"berlari dari x {x0} sampai {body.position.x:0.#}, laju tetap {(terhalang ? "TIDAK (terhalang, ukuran di bawah tidak sah)" : "ya")}");
            Cek(penuh > 0f && penuh < 0.16f, $"diam ke lari penuh {penuh:0.###} s"); float g = lay.Max() - lay.Min(); int ganti = lay.Zip(lay.Skip(1), (a, b) => Mathf.Abs(b - a) > px * 0.5f ? 1 : 0).Sum();
            Cek(g < px * 0.5f, $"lari tetap {lay.Count} frame: gambar Rex bergeser {g / px:0.##} piksel layar ({ganti} kali), tertinggal {lay.Average():0.##} tile");
            var d = kam.Zip(kam.Skip(1), (a, b) => (b - a) / px).ToList(); Cek(d.All(q => q >= -0.01f), $"kamera per frame {d.Min():0.#}..{d.Max():0.#} piksel, tidak pernah mundur");
            Cek(d.All(q => Mathf.Abs(q - Mathf.Round(q)) < 0.05f), "kamera selalu di piksel utuh");

            Tekan(); t0 = Time.time; float henti = -1f, maju = 0f, x1 = body.position.x; float cam1 = Last.cx, camMax = cam1; bool mundur = false; float cp = cam1;
            while (Time.time < t0 + 0.8f) { await Task.Yield(); if (henti < 0f && Mathf.Abs(body.linearVelocity.x) < 0.05f) { henti = Time.time - t0; maju = body.position.x - x1; } if (Last.cx < cp - px * 1.5f) mundur = true; cp = Last.cx; }
            Cek(henti > 0f && henti < 0.14f, $"lepas tombol: berhenti {henti:0.###} s, meluncur {maju:0.##} tile"); Cek(!mundur && Mathf.Abs(Last.cx - body.position.x) < 0.03f, $"kamera berhenti di tengah, selisih {Last.cx - body.position.x:0.###}");

            // Lompat di tempat: kamera tidak boleh naik.
            p.Teleport(new Vector2(float.Parse(x0, System.Globalization.CultureInfo.InvariantCulture), 2.9f)); await Main(0.8f);
            float cy0 = Last.cy, cy1 = cy0, tinggi = 0f, y0 = p.Feet; Tekan(Key.Space); t0 = Time.time; var pose = new List<string>(); string lama = ""; bool jongkok = false;
            while (Time.time < t0 + 1.5f) { await Task.Yield(); if (Time.time > t0 + 0.45f) Tekan(); cy1 = Mathf.Max(cy1, Last.cy); tinggi = Mathf.Max(tinggi, p.Feet - y0); string s = gambar.GetComponent<SpriteRenderer>().sprite.name; if (s != lama) { pose.Add(s); lama = s; } if (p.OnFloor && s == "rex_lompat_0") jongkok = true; }
            Cek(cy1 - cy0 < px * 1.5f, $"lompat {tinggi:0.##} tile: kamera naik {cy1 - cy0:0.###}"); Cek(jongkok, $"jongkok mendarat {(jongkok ? "tampil" : "TIDAK tampil")}; pose: " + string.Join(" ", pose));

            // Bolak-balik cepat: tidak ada loncatan posisi gambar terhadap badan.
            float maks = 0f; for (int i = 0; i < 10; i++) { Tekan(i % 2 == 0 ? Key.D : Key.A); float e = Time.time + 0.12f; while (Time.time < e) { await Task.Yield(); maks = Mathf.Max(maks, Mathf.Abs(Last.gx - p.transform.position.x)); } } Tekan();
            Cek(maks < 0.2f, $"bolak-balik: gambar terhadap badan maksimal {maks:0.###} tile");
        }
        finally { Tekan(); await Task.Yield(); await Task.Yield(); InputSystem.RemoveDevice(kb); set.backgroundBehavior = bg; set.editorInputBehaviorInPlayMode = ed; Time.timeScale = 1f; LastResistance.Meta.PlayerSession.Username = profil; }
        return $"{bad} masalah\n" + log;
    }

    // Posisi gambar dan kamera seperti yang benar-benar dirender (setelah semua LateUpdate).
    static class Last
    {
        public static float gx, cx, cy; static Transform g;
        static Last() { UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += (c, cam) => { if (cam != Camera.main) return; if (g == null) { var p = Object.FindAnyObjectByType<PlayerMovement>(); if (p == null) return; g = p.transform.Find("Visual"); } gx = g.position.x; cx = cam.transform.position.x; cy = cam.transform.position.y; }; }
    }
}
