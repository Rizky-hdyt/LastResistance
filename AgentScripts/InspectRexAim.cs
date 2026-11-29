using System.IO;
using System.Text;
using UnityEngine;
// Ukur batas piksel (atas/bawah/kiri/kanan, baris kepala) sprite Rex lama dan sprite bidik baru untuk menyejajarkan.
public static class InspectRexAim
{
    static Color32[] Load(string p, out int w, out int h)
    {
        var t = new Texture2D(2, 2); t.LoadImage(File.ReadAllBytes(p)); w = t.width; h = t.height;
        var raw = t.GetPixels32(); var o = new Color32[raw.Length];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) o[y * w + x] = raw[(h - 1 - y) * w + x];
        return o;
    }
    public static string Run(string[] files)
    {
        var sb = new StringBuilder();
        foreach (var f in files)
        {
            var px = Load(f, out int w, out int h);
            int top = -1, bot = -1, l = w, r = -1;
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) if (px[y * w + x].a >= 128) { if (top < 0) top = y; bot = y; l = Mathf.Min(l, x); r = Mathf.Max(r, x); }
            // baris kepala: x-range di top+2, dan x-range per baris di sekitar sabuk
            string rows = "";
            foreach (int yy in new[] { top, top + 3, top + 8, bot - 30, bot - 27, bot - 24, bot - 10 })
            { int a = -1, b = -1; for (int x = 0; x < w; x++) if (px[yy * w + x].a >= 128) { if (a < 0) a = x; b = x; } rows += $" y{yy}:[{a}-{b}]"; }
            sb.AppendLine($"{Path.GetFileName(f)} {w}x{h} top {top} bot {bot} x {l}-{r} |{rows}");
        }
        return sb.ToString();
    }
}
