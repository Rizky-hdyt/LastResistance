using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

// Sprite HUD sementara dari aset UI: ikon nyawa, machete, pistol (32 px, Art & Audio Guide 6) dan bingkai bar HP.
// File asli tidak diubah.
public static class ProcessUISprites
{
    const string Src = "Assets/_Project/Art/UI/";
    const string Out = Src + "Prototype/";

    class Img { public int w, h; public Color32[] px; public Color32 Get(int x, int y) => px[y * w + x]; }

    static Img Load(string path)
    {
        var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        tex.LoadImage(File.ReadAllBytes(path));
        var raw = tex.GetPixels32();
        var img = new Img { w = tex.width, h = tex.height, px = new Color32[raw.Length] };
        for (int y = 0; y < img.h; y++) for (int x = 0; x < img.w; x++) img.px[y * img.w + x] = raw[(img.h - 1 - y) * img.w + x];
        Object.DestroyImmediate(tex);
        for (int i = 0; i < img.px.Length; i++) if (img.px[i].a < 160) img.px[i] = new Color32(0, 0, 0, 0);
        return img;
    }

    static void Save(string path, int w, int h, Color32[] topDown)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        var raw = new Color32[w * h];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) raw[(h - 1 - y) * w + x] = topDown[y * w + x];
        tex.SetPixels32(raw);
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }

    static RectInt Bounds(Img img, RectInt win)
    {
        int minX = int.MaxValue, minY = int.MaxValue, maxX = -1, maxY = -1;
        for (int y = win.yMin; y < win.yMax; y++) for (int x = win.xMin; x < win.xMax; x++)
                if (img.Get(x, y).a > 0) { if (x < minX) minX = x; if (y < minY) minY = y; if (x > maxX) maxX = x; if (y > maxY) maxY = y; }
        return maxX < 0 ? new RectInt(0, 0, 0, 0) : new RectInt(minX, minY, maxX - minX + 1, maxY - minY + 1);
    }

    // Pita baris (atau kolom) yang berisi piksel, dipisah oleh garis kosong.
    static List<(int a, int b)> Bands(Img img, bool rows, RectInt win, int minSize)
    {
        var list = new List<(int, int)>();
        int n = rows ? win.height : win.width, start = -1;
        for (int i = 0; i <= n; i++)
        {
            bool any = false;
            if (i < n)
                for (int j = 0; j < (rows ? win.width : win.height) && !any; j++)
                    any = rows ? img.Get(win.x + j, win.y + i).a > 0 : img.Get(win.x + i, win.y + j).a > 0;
            if (any && start < 0) start = i;
            else if (!any && start >= 0) { if (i - start >= minSize) list.Add((start + (rows ? win.y : win.x), i + (rows ? win.y : win.x))); start = -1; }
        }
        return list;
    }

    static Color32[] Downscale(Img img, RectInt src, int tw, int th)
    {
        var o = new Color32[tw * th];
        for (int ty = 0; ty < th; ty++) for (int tx = 0; tx < tw; tx++)
            {
                int x0 = src.xMin + tx * src.width / tw, x1 = Mathf.Max(x0 + 1, src.xMin + (tx + 1) * src.width / tw);
                int y0 = src.yMin + ty * src.height / th, y1 = Mathf.Max(y0 + 1, src.yMin + (ty + 1) * src.height / th);
                double r = 0, g = 0, b = 0, a = 0; int n = 0;
                for (int y = y0; y < y1; y++) for (int x = x0; x < x1; x++) { var c = img.Get(x, y); double w = c.a / 255.0; r += c.r * w; g += c.g * w; b += c.b * w; a += w; n++; }
                o[ty * tw + tx] = a / n < 0.5 ? new Color32(0, 0, 0, 0) : new Color32((byte)(r / a), (byte)(g / a), (byte)(b / a), 255);
            }
        return o;
    }

    static readonly List<string> Written = new List<string>();

    static void Fit(Img img, RectInt crop, int maxW, int maxH, string name, StringBuilder log)
    {
        float s = Mathf.Min(maxW / (float)crop.width, maxH / (float)crop.height);
        int w = Mathf.Max(1, Mathf.RoundToInt(crop.width * s)), h = Mathf.Max(1, Mathf.RoundToInt(crop.height * s));
        string p = Out + name + ".png";
        Save(p, w, h, Downscale(img, crop, w, h));
        Written.Add(p);
        log.AppendLine($"{name}: crop {crop.width}x{crop.height} → {w}x{h}");
    }

    public static string Run()
    {
        var log = new StringBuilder();
        Written.Clear();
        Directory.CreateDirectory(Out);

        // Ikon: grid 3×3 (nyawa, machete, pistol / rifle, peluru, magazine / medkit, granat, kursor bidik).
        var icons = Load(Src + "Ikon HUD dan kursor.png");
        var rowBands = Bands(icons, true, new RectInt(0, 0, icons.w, icons.h), 20);
        log.AppendLine("Baris ikon: " + rowBands.Count);
        string[,] names = { { "Icon_Life", "Icon_Machete", "Icon_Pistol" }, { "Icon_Rifle", "Icon_Bullet", "Icon_Magazine" }, { "Icon_Medkit", "Icon_Grenade", "Icon_Crosshair" } };
        for (int r = 0; r < Mathf.Min(3, rowBands.Count); r++)
        {
            var band = new RectInt(0, rowBands[r].a, icons.w, rowBands[r].b - rowBands[r].a);
            var cols = Bands(icons, false, band, 20);
            for (int c = 0; c < Mathf.Min(3, cols.Count); c++)
            {
                var crop = Bounds(icons, new RectInt(cols[c].a, band.y, cols[c].b - cols[c].a, band.height));
                int size = names[r, c] == "Icon_Life" ? 16 : 32; // ikon nyawa 16 px (usulan), ikon lain 32 px
                Fit(icons, crop, size, size, names[r, c], log);
            }
        }

        // Bar: baris kedua "Kontrol Settings dan bar" = [bar bersegmen, bar hijau, bar kosong, bar kuning].
        var bars = Load(Src + "Kontrol Settings dan bar.png");
        var barRows = Bands(bars, true, new RectInt(0, 0, bars.w, bars.h), 10);
        log.AppendLine("Baris bar: " + barRows.Count);
        if (barRows.Count >= 2)
        {
            var band = new RectInt(0, barRows[1].a, bars.w, barRows[1].b - barRows[1].a);
            var cols = Bands(bars, false, band, 20);
            log.AppendLine("Elemen bar baris 2: " + cols.Count);
            if (cols.Count >= 4)
            {
                var frame = Bounds(bars, new RectInt(cols[2].a, band.y, cols[2].b - cols[2].a, band.height));
                Fit(bars, frame, 100, 20, "Bar_Frame", log);
            }
        }

        AssetDatabase.Refresh();
        foreach (var p in Written)
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(p);
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 32;
            ti.filterMode = FilterMode.Point;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.mipmapEnabled = false;
            ti.SaveAndReimport();
        }
        return log.ToString();
    }
}
