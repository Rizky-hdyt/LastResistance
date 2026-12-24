using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
// Lembar contoh gambar kecil untuk ditinjau. Argumen: file tujuan | skala | lebar lembar | daftar file dipisah koma (boleh folder/)
public static class LembarGambar
{
    public static string Run(string file, string skala, string lebar, string daftar)
    {
        int s = int.Parse(skala), W = int.Parse(lebar); var log = new StringBuilder();
        var files = daftar.Split(',').SelectMany(f => f.EndsWith("/") ? Directory.GetFiles(f, "*.png").OrderBy(x => x) : (IEnumerable<string>)new[] { f }).ToList();
        var ts = files.Select(f => { var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); t.LoadImage(File.ReadAllBytes(f)); return t; }).ToList();
        var pos = new List<Vector2Int>(); int x = 8, y = 8, rowH = 0;
        foreach (var t in ts) { int w = t.width * s, h = t.height * s; if (x + w + 8 > W && x > 8) { x = 8; y += rowH + 8; rowH = 0; } pos.Add(new Vector2Int(x, y)); x += w + 8; rowH = Mathf.Max(rowH, h); }
        int H = y + rowH + 8; var o = new Texture2D(W, H, TextureFormat.RGBA32, false); var px = Enumerable.Repeat(new Color32(70, 62, 84, 255), W * H).ToArray();
        for (int i = 0; i < ts.Count; i++)
        {
            var t = ts[i]; var src = t.GetPixels32(); log.AppendLine($"{i + 1}. {Path.GetFileName(files[i])} {t.width}x{t.height}");
            for (int yy = 0; yy < t.height * s; yy++) for (int xx = 0; xx < t.width * s; xx++)
                {
                    var c = src[(t.height - 1 - yy / s) * t.width + xx / s]; int X = pos[i].x + xx, Y = H - 1 - pos[i].y - yy; if (X >= W || c.a == 0) continue;
                    var b = px[Y * W + X]; float a = c.a / 255f; px[Y * W + X] = new Color32((byte)(b.r + (c.r - b.r) * a), (byte)(b.g + (c.g - b.g) * a), (byte)(b.b + (c.b - b.b) * a), 255);
                }
        }
        o.SetPixels32(px); File.WriteAllBytes(file, o.EncodeToPNG()); foreach (var t in ts) Object.DestroyImmediate(t); Object.DestroyImmediate(o);
        return log.ToString();
    }
}
