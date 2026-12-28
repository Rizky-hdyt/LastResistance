using System.Collections.Generic;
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
// Uji semua tangga panjat dan tangga miring satu level (25 Desember 2026), jalankan di Play mode.
// Argumen: nomor level (1-3) | "panjat", "miring", atau "semua" | dari x | sampai x. Baris yang bermasalah diawali "!".
// Tangga panjat: naik, turun, turun di lantai tengah dengan A/D, lompat. Tangga miring: arah + W, W saja, turun jalan, S saja, jatuh ke
// tengah, lompat, lewat tanpa W, terdorong.
// Tidak ada progres yang disimpan (profil dikosongkan selama uji).
public static class UjiTangga
{
    static readonly string[] Scenes = { "Level1_RuinedCity", "Level2_Factory", "Level3_ContaminatedZone" };
    static Keyboard kb; static PlayerMovement p; static Collider2D col; static StringBuilder log; static int salah;

    static async Task Main(float s) { float end = Time.time + s; float nyata = Time.realtimeSinceStartup + s * 3f + 2f; while (Time.time < end && Time.realtimeSinceStartup < nyata) await Task.Yield(); }
    static void Tekan(params Key[] k) => InputSystem.QueueStateEvent(kb, new KeyboardState(k));
    static float Kaki => p.Feet;
    static void Catat(bool ok, string s) { if (!ok) salah++; log.AppendLine((ok ? "  " : "! ") + s); }

    public static async Task<string> Run(string level, string mode, string dariX, string sampaiX)
    {
        float xa = float.Parse(dariX, System.Globalization.CultureInfo.InvariantCulture), xb = float.Parse(sampaiX, System.Globalization.CultureInfo.InvariantCulture);
        if (!EditorApplication.isPlaying) return "Jalankan dari Play mode";
        log = new StringBuilder(); salah = 0; float t0 = Time.realtimeSinceStartup;
        string profil = LastResistance.Meta.PlayerSession.Username; LastResistance.Meta.PlayerSession.Username = "UjiTanpaProgres";
        // Tombol uji tetap masuk walau jendela Game tidak dipilih; pengaturan dikembalikan di akhir.
        var set = InputSystem.settings; var bg = set.backgroundBehavior; var ed = set.editorInputBehaviorInPlayMode;
        set.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; set.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        kb = InputSystem.AddDevice<Keyboard>("KeyboardUji"); // papan ketik asli mati selama jendela Unity tidak aktif
        try
        {
            Time.timeScale = 1f; SceneManager.LoadScene(Scenes[int.Parse(level) - 1]); await Task.Yield();
            float end = Time.realtimeSinceStartup + 9f; Time.timeScale = 8f; await Task.Yield();
            while (LastResistance.Core.LevelIntro.Active && Time.realtimeSinceStartup < end) await Task.Yield();
            Time.timeScale = 1f;
            foreach (var mb in Object.FindObjectsByType<MonoBehaviour>())
                if (mb is LastResistance.Enemies.Zombie || mb is LastResistance.Enemies.Soldier || mb is LastResistance.Bosses.IBossBody || mb is FallingDebris) mb.gameObject.SetActive(false);
            foreach (var h in Object.FindObjectsByType<Hazard>()) h.enabled = false;
            p = Object.FindAnyObjectByType<PlayerMovement>(); col = p.GetComponent<Collider2D>();
            for (int i = 0; i < 2; i++) { Tekan(Key.Space); await Main(0.15f); Tekan(); await Main(0.6f); } // menutup tutorial Level 1
            Time.timeScale = 3f;
            if (mode != "miring") foreach (var l in Object.FindObjectsByType<Ladder>().Where(l => l.CenterX >= xa && l.CenterX < xb).OrderBy(l => l.CenterX)) await Panjat(l);
            if (mode != "panjat") foreach (var s in Object.FindObjectsByType<StairSlope>().Where(s => s.Foot.x >= xa && s.Foot.x < xb).OrderBy(s => s.Foot.x)) await Miring(s);
        }
        finally { Tekan(); await Task.Yield(); await Task.Yield(); InputSystem.RemoveDevice(kb); set.backgroundBehavior = bg; set.editorInputBehaviorInPlayMode = ed; Time.timeScale = 1f; LastResistance.Meta.PlayerSession.Username = profil; }
        log.AppendLine($"level {level}: {salah} masalah, {Time.realtimeSinceStartup - t0:0} detik");
        return log.ToString();
    }

    static Rigidbody2D Badan => p.GetComponent<Rigidbody2D>();
    static Vector2 PosKaki(float x, float y) => new Vector2(x, y + 1.01f);

    /// <summary>Pijakan puncak yang diharapkan: di tengah tangga, kalau tidak ada di sampingnya, kalau tidak ada ujung tangga.</summary>
    static float Pijakan(Ladder l)
    {
        var h = Physics2D.Raycast(new Vector2(l.CenterX, l.Top + 0.6f), Vector2.down, 1.2f, 1 << 6); if (h.collider != null) return h.point.y;
        float d = l.Bounds.extents.x + 0.5f, y = float.MinValue;
        foreach (float a in new[] { -d, d }) { h = Physics2D.Raycast(new Vector2(l.CenterX + a, l.Top + 0.3f), Vector2.down, 1.1f, 1 << 6); if (h.collider != null) y = Mathf.Max(y, h.point.y); }
        return y > float.MinValue ? y : l.Top;
    }

    static async Task Panjat(Ladder l)
    {
        string n = $"{l.name} x {l.CenterX:0.##} y {l.Bottom:0.##}..{l.Top:0.##}"; float atas = Pijakan(l), lama = (l.Top - l.Bottom) / p.Data.climbSpeed + 1.5f;
        // 1. Naik sampai puncak dari 0,4 tile di samping tengah tangga; gerak per langkah fisika dicatat (sentakan).
        p.Teleport(PosKaki(l.CenterX + 0.4f, l.Bottom)); await Main(0.35f); Vector2 awal = Badan.position;
        Tekan(Key.W); bool naik = false; float besar = 0f, end = Time.time + lama; Vector2 a = Badan.position; float tA = Time.fixedTime;
        while (Time.time < end)
        {
            await Task.Yield(); if (p.IsClimbing) naik = true; if (naik && !p.IsClimbing) break;
            if (Time.fixedTime > tA) { besar = Mathf.Max(besar, (Badan.position - a).magnitude / Mathf.Max(1, Mathf.RoundToInt((Time.fixedTime - tA) / Time.fixedDeltaTime))); a = Badan.position; tA = Time.fixedTime; }
        }
        bool masih = p.IsClimbing;
        if (l.TopExit != null)
        {
            await Main(1.2f); Tekan(); Catat(naik && !masih && (Badan.position - awal).magnitude > 20f, $"{n}: W sampai ujung → keluar lewat {l.TopExit.name}, x {Badan.position.x:0.#} kaki {Kaki:0.##}");
            return;
        }
        Tekan(); await Main(0.35f);
        Catat(naik && !masih && p.IsGrounded && Mathf.Abs(Kaki - atas) < 0.05f, $"{n}: naik → x {Badan.position.x:0.##} kaki {Kaki:0.##} (pijakan {atas:0.##}), berdiri {p.IsGrounded}, gerak terbesar {besar:0.###} per langkah{(masih ? ", MACET di tangga" : "")}{(naik ? "" : ", tidak memanjat")}");
        if (besar > 0.16f) Catat(false, $"{n}: tersentak {besar:0.##} tile dalam satu langkah");
        var ruang = Physics2D.OverlapBoxAll(new Vector2(Badan.position.x, atas + 1.05f), new Vector2(0.85f, 1.8f), 0f, 1 << 6).Where(c => !c.isTrigger && !c.usedByEffector).Select(c => c.name).ToArray();
        if (ruang.Length > 0) Catat(false, $"{n}: puncak tertutup {string.Join(", ", ruang)}");
        if (masih) { p.Teleport(PosKaki(l.CenterX, atas)); await Main(0.35f); }
        // 2. Turun dari tempat ia berdiri di puncak.
        Tekan(Key.S); end = Time.time + lama; bool turun = false; while (Time.time < end) { await Task.Yield(); if (p.IsClimbing) turun = true; if (turun && !p.IsClimbing) break; }
        masih = p.IsClimbing; Tekan(); await Main(0.35f);
        Catat(turun && !masih && p.IsGrounded && Mathf.Abs(Kaki - l.Bottom) < 0.05f, $"{n}: turun → kaki {Kaki:0.##} (dasar {l.Bottom:0.##}), berdiri {p.IsGrounded}{(turun ? "" : ", tidak mau turun")}{(masih ? ", MACET" : "")}");
        // 3. Lantai yang dilewati tangga: A/D saat kaki sejajar harus turun ke sana.
        var lantai = Physics2D.OverlapBoxAll(l.Bounds.center, new Vector2(l.Bounds.size.x + 0.4f, l.Bounds.size.y), 0f, 1 << 6).Where(c => c.usedByEffector && c.bounds.max.y > l.Bottom + 0.6f && c.bounds.max.y < atas - 0.6f).ToArray();
        foreach (var c in lantai)
        {
            float y = c.bounds.max.y; bool kanan = c.bounds.max.x - l.CenterX > l.CenterX - c.bounds.min.x; p.Teleport(PosKaki(l.CenterX, l.Bottom)); await Main(0.3f);
            Tekan(Key.W); end = Time.time + lama; while (Time.time < end && Kaki < y - 0.25f) await Task.Yield();
            Tekan(kanan ? Key.D : Key.A); await Main(0.3f); Tekan(); await Main(0.3f);
            Catat(!p.IsClimbing && p.IsGrounded && Mathf.Abs(Kaki - y) < 0.05f, $"{n}: {(kanan ? "D" : "A")} di lantai tengah {c.name} y {y:0.##} → x {Badan.position.x:0.##} kaki {Kaki:0.##}, memanjat {p.IsClimbing}");
        }
        // 4. Lompat dari tengah tangga.
        p.Teleport(PosKaki(l.CenterX, l.Bottom)); await Main(0.3f); Tekan(Key.W); await Main(Mathf.Min(0.6f, (atas - l.Bottom) / p.Data.climbSpeed * 0.5f)); float y0 = Kaki; Tekan(Key.Space); await Main(0.12f);
        Catat(!p.IsClimbing && Kaki > y0 + 0.5f, $"{n}: lompat dari tangga {y0:0.##} → {Kaki:0.##}"); Tekan(); await Main(0.9f);
    }

    static async Task Miring(StairSlope s)
    {
        int d = s.Direction; Key maju = d > 0 ? Key.D : Key.A, mundur = d > 0 ? Key.A : Key.D; float lari = Vector2.Distance(s.Foot, s.Top) / p.Data.moveSpeed;
        string n = $"{s.name} {s.Foot}→{s.Top}"; Vector2 bawah = new Vector2(s.Foot.x - d * 0.7f, s.Foot.y), puncak = new Vector2(s.Top.x + d * 1.2f, s.Top.y);
        async Task Ke(Vector2 v, float t = 0.35f) { Tekan(); p.Teleport(PosKaki(v.x, v.y)); await Main(t); }
        // 1. Arah + W dari lantai sampai atas, dan W saja.
        await Ke(bawah); Tekan(maju, Key.W); var (r, m) = await Ikuti(lari + 0.45f, s); Tekan(); await Main(0.3f);
        Catat(p.IsGrounded && Mathf.Abs(Kaki - s.Top.y) < 0.05f, $"{n}: arah + W → x {Badan.position.x:0.##} kaki {Kaki:0.##}, gerak terbesar {r:0.###}/langkah, meleset dari garis {m:0.###}"); Catat(r < 0.2f, $"{n}: tidak tersentak ({r:0.##})");
        await Ke(new Vector2(s.Foot.x + d * 0.3f, s.Foot.y)); Tekan(Key.W); (r, m) = await Ikuti(lari + 0.5f, s); Tekan(); await Main(0.3f);
        Catat(p.IsGrounded && Mathf.Abs(Kaki - s.Top.y) < 0.05f, $"{n}: W saja → x {Badan.position.x:0.##} kaki {Kaki:0.##}, gerak terbesar {r:0.###}");
        // 2. Turun: berjalan, dan S saja.
        await Ke(puncak); Tekan(mundur); (r, m) = await Ikuti(lari + 0.35f, s); Tekan(); await Main(0.3f);
        Catat(p.IsGrounded && Mathf.Abs(Kaki - s.Foot.y) < 0.05f, $"{n}: turun jalan → x {Badan.position.x:0.##} kaki {Kaki:0.##}, gerak terbesar {r:0.###}, meleset {m:0.###}");
        await Ke(new Vector2(s.Top.x + d * 0.5f, s.Top.y)); Tekan(Key.S); await Main(lari + 0.8f); Tekan(); await Main(0.3f);
        Catat(p.IsGrounded && Mathf.Abs(Kaki - s.Foot.y) < 0.05f, $"{n}: S saja → x {Badan.position.x:0.##} kaki {Kaki:0.##}");
        // 3. Jatuh ke tengah tangga, diam, lalu lompat.
        var mid = Vector2.Lerp(s.Foot, s.Top, 0.55f); await Ke(mid + Vector2.up * 0.8f, 0.6f); float yA = Kaki, xA = Badan.position.x; await Main(0.8f);
        Catat(p.OnStairs && Mathf.Abs(Kaki - mid.y) < 0.05f && Mathf.Abs(Kaki - yA) < 0.01f && Mathf.Abs(Badan.position.x - xA) < 0.01f, $"{n}: jatuh ke tengah → kaki {Kaki:0.##} (garis {mid.y:0.##}), diam");
        Tekan(Key.Space); await Main(0.3f); float yL = Kaki; Tekan(); await Main(0.8f); Catat(yL > mid.y + 1.5f && p.IsGrounded, $"{n}: lompat dari tengah → {yL:0.##}, mendarat {Kaki:0.##}");
        // 4. Lewat di depan tangga tanpa W; dari kolong, badan tidak ikut naik.
        await Ke(bawah); Tekan(maju); await Main(0.6f); yL = Kaki; xA = Badan.position.x; Tekan(); await Main(0.2f);
        Catat(s.AutoBoard ? yL > s.Foot.y + 0.5f : Mathf.Abs(yL - s.Foot.y) < 0.05f, $"{n}: jalan tanpa W → x {xA:0.##} kaki {yL:0.##}");
        // 5. Terdorong di tangga: tetap di garis.
        await Ke(mid + Vector2.up * 0.3f, 0.5f); p.ApplyKnockback(-1f); await Main(0.4f); Catat(p.OnStairs && Mathf.Abs(Kaki - s.SurfaceY(Badan.position.x)) < 0.05f, $"{n}: terdorong → x {mid.x:0.##}→{Badan.position.x:0.##} kaki {Kaki:0.##}, di tangga {p.OnStairs}");
    }

    /// <summary>Gerak terbesar per langkah fisika, dan jarak terbesar telapak kaki dari garis tangga.</summary>
    static async Task<(float, float)> Ikuti(float lama, StairSlope s)
    {
        float end = Time.time + lama, besar = 0f, meleset = 0f; Vector2 a = Badan.position; float tA = Time.fixedTime;
        while (Time.time < end)
        {
            await Task.Yield(); var b = Badan.position; int n = Mathf.Max(1, Mathf.RoundToInt((Time.fixedTime - tA) / Time.fixedDeltaTime));
            if (Time.fixedTime > tA) { besar = Mathf.Max(besar, (b - a).magnitude / n); a = b; tA = Time.fixedTime; }
            float g = s.Along(b.x); if (p.OnStairs && g > 0.4f) meleset = Mathf.Max(meleset, Mathf.Abs(p.Feet - s.SurfaceY(b.x)));
        }
        return (besar, meleset);
    }
}
