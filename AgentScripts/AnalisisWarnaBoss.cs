using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

// Hanya membaca (17 Desember 2026): membandingkan sheet boss dengan sheet acuan Rex, Zombie, Soldier (ronde 2) terhadap
// palet master 51 warna (Assets/02_palet_master.png): kepatuhan palet, kecerahan, warna tepi siluet, piksel setengah
// transparan, dan bintik yang terpisah dari badan.
// unity command script run --file AgentScripts/AnalisisWarnaBoss.cs --entry AnalisisWarnaBoss.Run
public static class AnalisisWarnaBoss
{
    public static readonly string[] PaletteHex =
    {
        "1B1A20","2B2A31","3C3B43","55545C","75747B","9C9BA0","C9C8C8","E6E3DA",
        "4B2D25","7A4A38","A8704F","CF9B76","EBC39C",
        "2C201C","4A3529","6A4D39",
        "3D241C","66392A","8D5537","B07650",
        "2C3022","444B32","636B45","868D5F",
        "1F2535","2F3A52","46587A","6A7FA0",
        "3E443C","5D6658","7F8A78","A6AE9C",
        "5E4D2A","8A7444","B09A63",
        "3A1A1C","5E2A28","844038","A85F4E",
        "4A3E44","6A5A60","8B7A7E","AD9C9C",
        "8E8574","B5AC95","DCD4BE",
        "7A3F1C","B0602A","D99A45","F2D88A","FFF6DC",
    };

    public static Color32 Hex(string h) => new Color32(System.Convert.ToByte(h.Substring(0, 2), 16), System.Convert.ToByte(h.Substring(2, 2), 16), System.Convert.ToByte(h.Substring(4, 2), 16), 255);
    public static float Lum(Color32 c) => (0.299f * c.r + 0.587f * c.g + 0.114f * c.b) / 255f;
    public static float Sat(Color32 c) { float mx = Mathf.Max(c.r, Mathf.Max(c.g, c.b)), mn = Mathf.Min(c.r, Mathf.Min(c.g, c.b)); return mx <= 0 ? 0 : (mx - mn) / mx; }

    public static string Run() => RunDirs("");

    /// <summary>extra: daftar tambahan "nama=folder=pola" dipisah ";" (misalnya hasil pratinjau rapikan).</summary>
    public static string RunDirs(string extra)
    {
        var pal = new HashSet<int>(PaletteHex.Select(h => Key(Hex(h))));
        var log = new StringBuilder();
        var groups = new List<(string name, string dir, string pattern)>
        {
            ("Rex", "Assets/_Project/Art/Characters/Rex/Ronde2", "*.png"),
            ("Zombie", "Assets/_Project/Art/Enemies/Zombies/Ronde2", "*.png"),
            ("Soldier", "Assets/_Project/Art/Enemies/Soldiers/Ronde2", "*.png"),
            ("Satpam", "Assets/_Project/Art/Bosses/SatpamMutan", "*.png"),
            ("Jagal", "Assets/_Project/Art/Bosses/SangJagal", "*.png"),
            ("Subject07", "Assets/_Project/Art/Bosses/Subject07", "*.png"),
        };
        foreach (var e in extra.Split(';').Where(s => s.Contains("=")))
        {
            var p = e.Split('='); groups.Add((p[0], p[1], p[2]));
        }
        log.AppendLine("grup: opaque | diLuarPalet | alphaSetengah | L rata | L>0,75 | sat rata | tepiGelap(<=#3C3B43) | tepiTerang(L>0,6) | bintik(<6px,terpisah) | warna dipakai | acak% (dalam badan tanpa tetangga sewarna) | titikTerang (L>0,45, <=2px, dikelilingi gelap)");
        foreach (var g in groups)
        {
            long opaque = 0, offPal = 0, semi = 0, bright = 0, edge = 0, edgeDark = 0, edgeLight = 0, specks = 0, isolated = 0, interior = 0, lightDots = 0;
            double lum = 0, sat = 0;
            var used = new Dictionary<int, long>();
            foreach (var f in Directory.GetFiles(g.dir, g.pattern))
            {
                var t = new Texture2D(2, 2); t.LoadImage(File.ReadAllBytes(f));
                var px = t.GetPixels32(); int w = t.width, h = t.height;
                int n = FrameCount(Path.GetFileName(f)); int fw = w / n;
                for (int i = 0; i < px.Length; i++)
                {
                    var c = px[i];
                    if (c.a == 0) continue;
                    if (c.a < 255) semi++;
                    if (c.a < 128) continue;
                    opaque++;
                    int k = Key(c);
                    if (!pal.Contains(k)) offPal++;
                    used[k] = used.TryGetValue(k, out var u) ? u + 1 : 1;
                    float L = Lum(c); lum += L; sat += Sat(c); if (L > 0.75f) bright++;
                    int x = i % w, y = i / w;
                    bool isEdge = false;
                    for (int dy = -1; dy <= 1 && !isEdge; dy++)
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            if ((dx == 0 && dy == 0) || (dx != 0 && dy != 0)) continue;
                            int nx = x + dx, ny = y + dy;
                            if (nx < 0 || ny < 0 || nx >= w || ny >= h || nx / fw != x / fw || px[ny * w + nx].a < 128) { isEdge = true; break; }
                        }
                    if (isEdge) { edge++; if (L <= Lum(Hex("3C3B43")) + 0.01f) edgeDark++; if (L > 0.6f) edgeLight++; }
                }
                specks += Specks(px, w, h, fw, 6);
                var (iso, inner, dots) = Noise(px, w, h, fw);
                isolated += iso; interior += inner; lightDots += dots;
                Object.DestroyImmediate(t);
            }
            var top = string.Join(" ", used.OrderByDescending(kv => kv.Value).Take(10).Select(kv => $"{kv.Key:X6}:{100.0 * kv.Value / opaque:0.#}%"));
            log.AppendLine($"{g.name}: {opaque} | {100.0 * offPal / opaque:0.##}% | {semi} | {lum / opaque:0.###} | {100.0 * bright / opaque:0.#}% | {sat / opaque:0.###} | " +
                           $"{100.0 * edgeDark / edge:0.#}% | {100.0 * edgeLight / edge:0.#}% | {specks} | {used.Count} | {100.0 * isolated / interior:0.#}% | {1000.0 * lightDots / opaque:0.##}‰\n    teratas: {top}");
        }
        return log.ToString();
    }

    /// <summary>
    /// iso = piksel dalam badan (tidak bersebelahan dengan transparan) tanpa tetangga 8 sewarna; inner = jumlah piksel dalam badan;
    /// dots = piksel terang (L > 0,45) yang semua tetangga buramnya jauh lebih gelap (selisih L > 0,2) dan punya
    /// paling banyak 1 tetangga terang: titik terang 1-2 px, termasuk di tepi siluet.
    /// </summary>
    public static (long iso, long inner, long dots) Noise(Color32[] px, int w, int h, int fw)
    {
        long iso = 0, inner = 0, dots = 0;
        for (int i = 0; i < px.Length; i++)
        {
            if (px[i].a < 128) continue;
            int x = i % w, y = i / w, frame = x / fw; int k = Key(px[i]); float L = Lum(px[i]);
            bool edge = false, same = false; int lightNb = 0; bool allDarker = true;
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    if (dx == 0 && dy == 0) continue;
                    int nx = x + dx, ny = y + dy;
                    if (nx < 0 || ny < 0 || nx >= w || ny >= h || nx / fw != frame || px[ny * w + nx].a < 128) { if (dx == 0 || dy == 0) edge = true; continue; }
                    var c = px[ny * w + nx];
                    if (Key(c) == k) same = true;
                    float nl = Lum(c);
                    if (nl > 0.45f) lightNb++;
                    if (L - nl < 0.2f && nl <= 0.45f) allDarker = false;
                }
            if (!edge) { inner++; if (!same) iso++; }
            if (L > 0.45f && lightNb <= 1 && allDarker) dots++;
        }
        return (iso, inner, dots);
    }

    public static int FrameCount(string name)
    {
        var m = Regex.Match(name, @"_(\d+)frame");
        return m.Success ? int.Parse(m.Groups[1].Value) : 1;
    }

    public static int Key(Color32 c) => (c.r << 16) | (c.g << 8) | c.b;

    /// <summary>Komponen 8-tetangga yang lebih kecil dari maxSize piksel per frame (bukan komponen terbesar).</summary>
    public static int Specks(Color32[] px, int w, int h, int fw, int maxSize)
    {
        var seen = new bool[px.Length]; int count = 0;
        var stack = new Stack<int>();
        for (int i = 0; i < px.Length; i++)
        {
            if (seen[i] || px[i].a < 128) continue;
            int size = 0; stack.Push(i); seen[i] = true; int frame = (i % w) / fw;
            while (stack.Count > 0)
            {
                int j = stack.Pop(); size++;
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
            if (size < maxSize) count++;
        }
        return count;
    }
}
