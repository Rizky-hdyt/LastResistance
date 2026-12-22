using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

// Merapikan sheet boss Level 1-3 (17 Desember 2026, permintaan tim): sheet hasil generate punya bintik terang di tepi
// siluet, tekstur berbintik, dan nada terlalu terang dibanding Rex, Zombie, Soldier (ronde 2). Semua warna tetap di
// palet master 51 warna (Assets/02_palet_master.png). Per frame:
//  1. bintik lepas (komponen 8-tetangga <= 3 px) dihapus;
//  2. "duri" terang 1 piksel yang menempel di tepi badan dihapus (2 kali);
//  3. piksel acak di dalam badan (tidak ada tetangga sewarna) diganti warna mayoritas tetangganya (>= 4 dari 8);
//  4. piksel tepi siluet yang tidak gelap diganti outline #1B1A20 jika di belakangnya ada bagian dalam badan
//     (bagian setipis 1-2 px seperti cakar, rantai, golok tidak diubah);
//  5. nada terang (luminans > batas) turun satu tingkat di ramp paletnya.
// Warna aksen (mata, percikan, bulan sabit) dan mustard (uap limbah) dilindungi dari langkah 1-4; aksen juga dari langkah 5.
// Sheet asli disalin sekali ke _Cadangan/BossSebelumRapi_17Des. Menjalankan ulang selalu mulai dari salinan itu.
// Argumen: mode "pratinjau" (tulis hasil ke folder keluaran saja) atau "tulis" (timpa sheet di Assets), folder keluaran.
// unity command script run --file AgentScripts/RapikanSheetBoss.cs --entry RapikanSheetBoss.Run --args '["pratinjau", "<folder>"]'
public static class RapikanSheetBoss
{
    const string Backup = "_Cadangan/BossSebelumRapi_17Des/";
    static readonly string[] Dirs = { "SatpamMutan", "SangJagal", "Subject07" };
    const float DarkenAbove = 0.40f; // luminans: nada di atas ini turun satu tingkat

    // Ramp palet master, gelap → terang (baris di gambar palet).
    static readonly string[][] Ramps =
    {
        new[] { "1B1A20","2B2A31","3C3B43","55545C","75747B","9C9BA0","C9C8C8","E6E3DA" },
        new[] { "4B2D25","7A4A38","A8704F","CF9B76","EBC39C" },
        new[] { "2C201C","4A3529","6A4D39" },
        new[] { "3D241C","66392A","8D5537","B07650" },
        new[] { "2C3022","444B32","636B45","868D5F" },
        new[] { "1F2535","2F3A52","46587A","6A7FA0" },
        new[] { "3E443C","5D6658","7F8A78","A6AE9C" },
        new[] { "5E4D2A","8A7444","B09A63" },
        new[] { "3A1A1C","5E2A28","844038","A85F4E" },
        new[] { "4A3E44","6A5A60","8B7A7E","AD9C9C" },
        new[] { "8E8574","B5AC95","DCD4BE" },
    };
    static readonly string[] Accent = { "7A3F1C", "B0602A", "D99A45", "F2D88A", "FFF6DC" };
    static readonly string[] Mustard = { "5E4D2A", "8A7444", "B09A63" };

    static HashSet<int> accent, guarded;
    static Dictionary<int, int> darken;
    static readonly int Outline = Key(Hex("1B1A20"));
    static float darkEdge;

    public static string Run(string mode, string outDir)
    {
        accent = new HashSet<int>(Accent.Select(h => Key(Hex(h))));
        guarded = new HashSet<int>(Accent.Concat(Mustard).Select(h => Key(Hex(h))));
        darkEdge = Lum(Hex("3C3B43")) + 0.01f;
        darken = new Dictionary<int, int>();
        foreach (var r in Ramps)
            for (int i = 1; i < r.Length; i++)
                if (Lum(Hex(r[i])) > DarkenAbove) darken[Key(Hex(r[i]))] = Key(Hex(r[i - 1]));
        // Tulang 8E8574 (paling gelap di ramp tulang) ikut turun ke abu hangat terdekat.
        darken[Key(Hex("8E8574"))] = Key(Hex("75747B"));

        var log = new StringBuilder();
        Directory.CreateDirectory(outDir);
        var changed = new List<string>();
        foreach (var dir in Dirs)
        {
            string src = "Assets/_Project/Art/Bosses/" + dir;
            Directory.CreateDirectory(Backup + dir);
            foreach (var f in Directory.GetFiles(src, "*.png").Select(p => p.Replace('\\', '/')).OrderBy(p => p))
            {
                string name = Path.GetFileName(f);
                string bak = Backup + dir + "/" + name;
                if (!File.Exists(bak)) File.Copy(f, bak);
                var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); t.LoadImage(File.ReadAllBytes(bak));
                var px = t.GetPixels32(); int w = t.width, h = t.height;
                int n = FrameCount(name); int fw = w / n;
                var s = new int[5];
                s[0] = RemoveSpecks(px, w, h, fw, 3);
                s[1] = RemoveSpurs(px, w, h, fw) + RemoveSpurs(px, w, h, fw);
                s[2] = Denoise(px, w, h, fw);
                s[3] = OutlineEdges(px, w, h, fw);
                s[2] += LightDots(px, w, h, fw);
                s[4] = Darken(px);
                for (int i = 0; i < px.Length; i++) if (px[i].a < 128) px[i] = new Color32(0, 0, 0, 0); else px[i].a = 255;
                t.SetPixels32(px); t.Apply();
                var png = t.EncodeToPNG();
                Object.DestroyImmediate(t);
                File.WriteAllBytes(outDir + "/" + name, png);
                if (mode == "tulis") { File.WriteAllBytes(f, png); changed.Add(f); }
                log.AppendLine($"{dir}/{name}: bintik {s[0]}, duri {s[1]}, acak {s[2]}, outline {s[3]}, digelapkan {s[4]}");
            }
        }
        if (mode == "tulis")
        {
            foreach (var f in changed) AssetDatabase.ImportAsset(f, ImportAssetOptions.ForceUpdate);
            log.AppendLine($"{changed.Count} sheet ditimpa dan diimpor ulang (irisan sprite tetap).");
        }
        return log.ToString();
    }

    // ---------- Langkah ----------

    static int RemoveSpecks(Color32[] px, int w, int h, int fw, int maxSize)
    {
        var seen = new bool[px.Length]; int removed = 0;
        var stack = new Stack<int>(); var comp = new List<int>();
        for (int i = 0; i < px.Length; i++)
        {
            if (seen[i] || px[i].a < 128) continue;
            comp.Clear(); stack.Push(i); seen[i] = true; int frame = (i % w) / fw;
            while (stack.Count > 0)
            {
                int j = stack.Pop(); comp.Add(j);
                int x = j % w, y = j / w;
                for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int nx = x + dx, ny = y + dy;
                        if (nx < 0 || ny < 0 || nx >= w || ny >= h || nx / fw != frame) continue;
                        int k = ny * w + nx;
                        if (!seen[k] && px[k].a >= 128) { seen[k] = true; stack.Push(k); }
                    }
            }
            if (comp.Count > maxSize || comp.Any(j => guarded.Contains(Key(px[j])))) continue;
            foreach (int j in comp) { px[j] = new Color32(0, 0, 0, 0); removed++; }
        }
        return removed;
    }

    static int Opaque8(Color32[] px, int w, int h, int fw, int i)
    {
        int x = i % w, y = i / w, frame = x / fw, c = 0;
        for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
            {
                if (dx == 0 && dy == 0) continue;
                int nx = x + dx, ny = y + dy;
                if (nx < 0 || ny < 0 || nx >= w || ny >= h || nx / fw != frame) continue;
                if (px[ny * w + nx].a >= 128) c++;
            }
        return c;
    }

    // Piksel terang dengan satu tetangga saja, dan tetangga itu bagian badan (>= 4 tetangga): duri yang mencuat.
    static int RemoveSpurs(Color32[] px, int w, int h, int fw)
    {
        var kill = new List<int>();
        for (int i = 0; i < px.Length; i++)
        {
            if (px[i].a < 128 || guarded.Contains(Key(px[i])) || Lum(px[i]) <= 0.35f) continue;
            if (Opaque8(px, w, h, fw, i) != 1) continue;
            int x = i % w, y = i / w, frame = x / fw, nb = -1;
            for (int dy = -1; dy <= 1 && nb < 0; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    int nx = x + dx, ny = y + dy;
                    if ((dx == 0 && dy == 0) || nx < 0 || ny < 0 || nx >= w || ny >= h || nx / fw != frame) continue;
                    if (px[ny * w + nx].a >= 128) { nb = ny * w + nx; break; }
                }
            if (nb >= 0 && Opaque8(px, w, h, fw, nb) >= 4) kill.Add(i);
        }
        foreach (int i in kill) px[i] = new Color32(0, 0, 0, 0);
        return kill.Count;
    }

    static bool IsEdge(Color32[] px, int w, int h, int fw, int i)
    {
        int x = i % w, y = i / w, frame = x / fw;
        int[] ox = { 1, -1, 0, 0 }, oy = { 0, 0, 1, -1 };
        for (int d = 0; d < 4; d++)
        {
            int nx = x + ox[d], ny = y + oy[d];
            if (nx < 0 || ny < 0 || nx >= w || ny >= h || nx / fw != frame || px[ny * w + nx].a < 128) return true;
        }
        return false;
    }

    static int Denoise(Color32[] px, int w, int h, int fw)
    {
        var snap = (Color32[])px.Clone(); int changed = 0;
        var counts = new Dictionary<int, int>();
        for (int i = 0; i < px.Length; i++)
        {
            if (snap[i].a < 128) continue;
            int k = Key(snap[i]);
            if (guarded.Contains(k) || IsEdge(snap, w, h, fw, i)) continue;
            int x = i % w, y = i / w, frame = x / fw;
            counts.Clear(); bool same = false;
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    if (dx == 0 && dy == 0) continue;
                    int nx = x + dx, ny = y + dy;
                    if (nx < 0 || ny < 0 || nx >= w || ny >= h || nx / fw != frame) continue;
                    var c = snap[ny * w + nx]; if (c.a < 128) continue;
                    int nk = Key(c); if (nk == k) { same = true; break; }
                    counts[nk] = counts.TryGetValue(nk, out var v) ? v + 1 : 1;
                }
            if (same || counts.Count == 0) continue;
            var best = counts.OrderByDescending(kv => kv.Value).First();
            if (best.Value < 4) continue;
            px[i] = FromKey(best.Key); changed++;
        }
        return changed;
    }

    // Titik terang tunggal (L > 0,45) yang semua tetangganya jauh lebih gelap, termasuk di tepi siluet: bintik putih
    // hasil generate. Diganti warna terbanyak di sekitarnya. Ujung cakar/rantai masih punya tetangga terang, jadi aman.
    static int LightDots(Color32[] px, int w, int h, int fw)
    {
        var snap = (Color32[])px.Clone(); int changed = 0;
        var counts = new Dictionary<int, int>();
        for (int i = 0; i < px.Length; i++)
        {
            if (snap[i].a < 128 || guarded.Contains(Key(snap[i]))) continue;
            float L = Lum(snap[i]); if (L <= 0.45f) continue;
            int x = i % w, y = i / w, frame = x / fw; bool ok = true; counts.Clear();
            for (int dy = -1; dy <= 1 && ok; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    if (dx == 0 && dy == 0) continue;
                    int nx = x + dx, ny = y + dy;
                    if (nx < 0 || ny < 0 || nx >= w || ny >= h || nx / fw != frame) continue;
                    var c = snap[ny * w + nx]; if (c.a < 128) continue;
                    if (L - Lum(c) < 0.2f) { ok = false; break; }
                    int k = Key(c); counts[k] = counts.TryGetValue(k, out var v) ? v + 1 : 1;
                }
            if (!ok || counts.Count == 0) continue;
            px[i] = FromKey(counts.OrderByDescending(kv => kv.Value).First().Key); changed++;
        }
        return changed;
    }

    static int OutlineEdges(Color32[] px, int w, int h, int fw)
    {
        var snap = (Color32[])px.Clone(); int changed = 0;
        int[] ox = { 1, -1, 0, 0 }, oy = { 0, 0, 1, -1 };
        for (int i = 0; i < px.Length; i++)
        {
            if (snap[i].a < 128 || guarded.Contains(Key(snap[i])) || Lum(snap[i]) <= darkEdge) continue;
            if (!IsEdge(snap, w, h, fw, i)) continue;
            int x = i % w, y = i / w, frame = x / fw; bool inner = false;
            for (int d = 0; d < 4 && !inner; d++)
            {
                int nx = x + ox[d], ny = y + oy[d];
                if (nx < 0 || ny < 0 || nx >= w || ny >= h || nx / fw != frame) continue;
                int k = ny * w + nx;
                if (snap[k].a >= 128 && !IsEdge(snap, w, h, fw, k)) inner = true;
            }
            if (!inner) continue;
            px[i] = FromKey(Outline); changed++;
        }
        return changed;
    }

    static int Darken(Color32[] px)
    {
        int changed = 0;
        for (int i = 0; i < px.Length; i++)
        {
            if (px[i].a < 128) continue;
            int k = Key(px[i]);
            if (accent.Contains(k) || !darken.TryGetValue(k, out var to)) continue;
            px[i] = FromKey(to); changed++;
        }
        return changed;
    }

    // ---------- Warna ----------

    static Color32 Hex(string h) => new Color32(System.Convert.ToByte(h.Substring(0, 2), 16), System.Convert.ToByte(h.Substring(2, 2), 16), System.Convert.ToByte(h.Substring(4, 2), 16), 255);
    static float Lum(Color32 c) => (0.299f * c.r + 0.587f * c.g + 0.114f * c.b) / 255f;
    static int FrameCount(string name)
    {
        var m = System.Text.RegularExpressions.Regex.Match(name, @"_(\d+)frame");
        return m.Success ? int.Parse(m.Groups[1].Value) : 1;
    }
    static int Key(Color32 c) => (c.r << 16) | (c.g << 8) | c.b;
    static Color32 FromKey(int k) => new Color32((byte)(k >> 16), (byte)(k >> 8), (byte)k, 255);
}
