using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
// Ukur setiap frame Brute: kotak piksel terisi, rata-rata warna (RGB, HSV), dan jumlah warna unik, untuk menyamakan
// palet antar animasi dan menentukan skala. Juga ringkasan warna Mutant sebagai pembanding.
public static class InspectBruteFrames
{
    const string Dir = "Assets/brute_animasi_gpt_lengkap/brute_animasi_gpt/";
    public static string Run()
    {
        var sb = new StringBuilder();
        foreach (var anim in Directory.GetDirectories(Dir).Select(Path.GetFileName).OrderBy(n => n))
        {
            foreach (var f in Directory.GetFiles(Dir + anim, "*.png").OrderBy(n => n))
            {
                var t = new Texture2D(2, 2); t.LoadImage(File.ReadAllBytes(f));
                var px = t.GetPixels32();
                int minX = 9999, minY = 9999, maxX = -1, maxY = -1, n = 0, semi = 0; double r = 0, g = 0, b = 0, s = 0, v = 0;
                var uniq = new System.Collections.Generic.HashSet<int>();
                for (int y = 0; y < t.height; y++) for (int x = 0; x < t.width; x++)
                {
                    var p = px[y * t.width + x];
                    if (p.a == 0) continue;
                    if (p.a < 255) semi++;
                    minX = Mathf.Min(minX, x); maxX = Mathf.Max(maxX, x); minY = Mathf.Min(minY, y); maxY = Mathf.Max(maxY, y);
                    n++; r += p.r; g += p.g; b += p.b; uniq.Add(p.r << 16 | p.g << 8 | p.b);
                    Color.RGBToHSV(p, out _, out var ss, out var vv); s += ss; v += vv;
                }
                sb.AppendLine($"{Path.GetFileNameWithoutExtension(f)} {t.width}x{t.height} box x{minX}-{maxX} y{minY}-{maxY} (h {maxY - minY + 1}, w {maxX - minX + 1}) rgb {r / n:0} {g / n:0} {b / n:0} sat {s / n:0.00} val {v / n:0.00} warna {uniq.Count} semi {semi}");
                Object.DestroyImmediate(t);
            }
        }
        foreach (var f in Directory.GetFiles("Assets/_Project/Art/Enemies/Mutant/Prototype72", "*.png").OrderBy(x => x).Take(2))
        {
            var t = new Texture2D(2, 2); t.LoadImage(File.ReadAllBytes(f));
            var op = t.GetPixels32().Where(p => p.a > 0).ToArray();
            sb.AppendLine($"MUTANT {Path.GetFileName(f)} {t.width}x{t.height} rgb {op.Average(p => p.r):0} {op.Average(p => p.g):0} {op.Average(p => p.b):0}");
        }
        return sb.ToString();
    }
}
