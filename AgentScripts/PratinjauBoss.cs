using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// Pratinjau (17 Desember 2026): frame sprite dipotong ke badan, diperbesar (nearest), dijajarkan di atas latar gelap game,
// lalu disimpan ke file PNG di luar Assets. Argumen: path keluaran, skala, daftar "path_sheet:frame" dipisah ";".
// unity command script run --file AgentScripts/PratinjauBoss.cs --entry PratinjauBoss.Run --args '["out.png", 4, "a.png:0;b.png:1"]'
public static class PratinjauBoss
{
    public static string Run(string output, int scale, string items) => RunBg(output, scale, items, "1B1D24");

    public static string RunBg(string output, int scale, string items, string bgHex)
    {
        var crops = new List<(Color32[] px, int w, int h)>();
        foreach (var it in items.Split(';'))
        {
            int colon = it.LastIndexOf(':');
            string path = it.Substring(0, colon); int frame = int.Parse(it.Substring(colon + 1));
            var t = new Texture2D(2, 2); t.LoadImage(File.ReadAllBytes(path));
            int n = AnalisisFrame(path); int fw = t.width / n, fh = t.height;
            var px = t.GetPixels32();
            // Potong ke kotak badan (piksel buram) + 2 piksel.
            int x0 = fw, x1 = -1, y0 = fh, y1 = -1;
            for (int y = 0; y < fh; y++) for (int x = 0; x < fw; x++)
                    if (px[y * t.width + frame * fw + x].a >= 128) { x0 = Mathf.Min(x0, x); x1 = Mathf.Max(x1, x); y0 = Mathf.Min(y0, y); y1 = Mathf.Max(y1, y); }
            x0 = Mathf.Max(0, x0 - 2); x1 = Mathf.Min(fw - 1, x1 + 2); y0 = 0; y1 = Mathf.Min(fh - 1, y1 + 2);
            int cw = x1 - x0 + 1, ch = y1 - y0 + 1;
            var c = new Color32[cw * ch];
            for (int y = 0; y < ch; y++) for (int x = 0; x < cw; x++) c[y * cw + x] = px[(y0 + y) * t.width + frame * fw + x0 + x];
            crops.Add((c, cw, ch));
            Object.DestroyImmediate(t);
        }
        int pad = 8;
        int W = crops.Sum(c => c.w * scale + pad) + pad, H = crops.Max(c => c.h) * scale + pad * 2;
        var bg = new Color32(System.Convert.ToByte(bgHex.Substring(0, 2), 16), System.Convert.ToByte(bgHex.Substring(2, 2), 16), System.Convert.ToByte(bgHex.Substring(4, 2), 16), 255);
        var outPx = Enumerable.Repeat(bg, W * H).ToArray();
        int ox = pad;
        foreach (var (px, w, h) in crops)
        {
            for (int y = 0; y < h * scale; y++)
                for (int x = 0; x < w * scale; x++)
                {
                    var p = px[(y / scale) * w + x / scale];
                    if (p.a < 128) continue;
                    outPx[(pad + y) * W + ox + x] = new Color32(p.r, p.g, p.b, 255);
                }
            ox += w * scale + pad;
        }
        var o = new Texture2D(W, H, TextureFormat.RGBA32, false);
        o.SetPixels32(outPx); o.Apply();
        File.WriteAllBytes(output, o.EncodeToPNG());
        Object.DestroyImmediate(o);
        return $"{output} {W}x{H}";
    }

    static int AnalisisFrame(string path)
    {
        var m = System.Text.RegularExpressions.Regex.Match(Path.GetFileName(path), @"_(\d+)frame");
        return m.Success ? int.Parse(m.Groups[1].Value) : 1;
    }
}
