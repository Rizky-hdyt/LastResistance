using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

// Tile tambahan dari tileset Ruined City (latar hitam pekat): platform girder (kiri/tengah/kanan) dan dinding gedung.
// File asli tidak diubah.
public static class ProcessLevelTiles
{
    const string Src = "Assets/_Project/Art/Environment/RuinedCity/Tata Letak Medan Kota Reruntuhan.png";
    const string Out = "Assets/_Project/Art/Environment/RuinedCity/Prototype32/";

    class Img { public int w, h; public Color32[] px; public Color32 Get(int x, int y) => px[y * w + x]; }

    static Img Load(string path)
    {
        var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        tex.LoadImage(File.ReadAllBytes(path));
        var raw = tex.GetPixels32();
        var img = new Img { w = tex.width, h = tex.height, px = new Color32[raw.Length] };
        for (int y = 0; y < img.h; y++) for (int x = 0; x < img.w; x++) img.px[y * img.w + x] = raw[(img.h - 1 - y) * img.w + x];
        Object.DestroyImmediate(tex);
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

    static int Bright(Color32 c) => c.r + c.g + c.b;

    static void RemoveBorderBlack(Img img, RectInt win, int thr)
    {
        var seen = new bool[img.w * img.h];
        var q = new Queue<int>();
        void Try(int x, int y)
        {
            if (x < win.xMin || y < win.yMin || x >= win.xMax || y >= win.yMax) return;
            int i = y * img.w + x;
            if (seen[i]) return;
            seen[i] = true;
            if (Bright(img.px[i]) > thr) return;
            img.px[i] = new Color32(0, 0, 0, 0);
            q.Enqueue(i);
        }
        for (int x = win.xMin; x < win.xMax; x++) { Try(x, win.yMin); Try(x, win.yMax - 1); }
        for (int y = win.yMin; y < win.yMax; y++) { Try(win.xMin, y); Try(win.xMax - 1, y); }
        while (q.Count > 0) { int i = q.Dequeue(); int x = i % img.w, y = i / img.w; Try(x + 1, y); Try(x - 1, y); Try(x, y + 1); Try(x, y - 1); }
    }

    static RectInt Bounds(Img img, RectInt win, bool byAlpha)
    {
        int minX = int.MaxValue, minY = int.MaxValue, maxX = -1, maxY = -1;
        for (int y = win.yMin; y < win.yMax; y++) for (int x = win.xMin; x < win.xMax; x++)
            {
                var c = img.Get(x, y);
                bool on = byAlpha ? c.a > 128 : c.a > 128 && Bright(c) > 60;
                if (!on) continue;
                if (x < minX) minX = x; if (y < minY) minY = y; if (x > maxX) maxX = x; if (y > maxY) maxY = y;
            }
        return new RectInt(minX, minY, maxX - minX + 1, maxY - minY + 1);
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

    public static string Run()
    {
        var log = new StringBuilder();
        var img = Load(Src);
        var written = new List<(string path, SpriteAlignment align)>();

        // Baris 2, kolom 2–4: girder (ujung kiri, tengah, ujung kanan). Ambil balok atasnya saja (±32% atas) → 32 × 10 px.
        int[] gx = { 410, 790, 1170 };
        string[] gname = { "Girder_L", "Girder_M", "Girder_R" };
        for (int i = 0; i < 3; i++)
        {
            var win = new RectInt(gx[i], 380, 340, 270);
            RemoveBorderBlack(img, win, 40);
            var full = Bounds(img, win, true);
            var top = new RectInt(full.x, full.y, full.width, Mathf.RoundToInt(full.height * 0.32f));
            string p = Out + gname[i] + ".png";
            Save(p, 32, 10, Downscale(img, top, 32, 10));
            written.Add((p, SpriteAlignment.TopCenter));
            log.AppendLine($"{gname[i]}: crop {top.width}x{top.height} → 32x10");
        }

        // Baris 3, kolom 1–2: dinding gedung berjendela → 32 × 32 (dekorasi latar depan, tanpa collider).
        int[] wx = { 30, 410 };
        string[] wname = { "Wall_A", "Wall_B" };
        for (int i = 0; i < 2; i++)
        {
            var win = new RectInt(wx[i], 690, 340, 300);
            var r = Bounds(img, win, false);
            string p = Out + wname[i] + ".png";
            Save(p, 32, 32, Downscale(img, r, 32, 32));
            written.Add((p, SpriteAlignment.Center));
            log.AppendLine($"{wname[i]}: crop {r.width}x{r.height} → 32x32");
        }

        // Lampu jalan menyala dan padam (petunjuk Secret Mission S4, GDD 7.3): setinggi 3 tile (96 px).
        var lamp = Load("Assets/_Project/Art/Environment/RuinedCity/Lit and Unlit Industrial Streetlamps.png");
        for (int i = 0; i < lamp.px.Length; i++) if (lamp.px[i].a < 128) lamp.px[i] = new Color32(0, 0, 0, 0);
        string[] lname = { "Streetlamp_Lit", "Streetlamp_Off" };
        for (int i = 0; i < 2; i++)
        {
            var r = Bounds(lamp, new RectInt(i * lamp.w / 2, 0, lamp.w / 2, lamp.h), true);
            int w = Mathf.RoundToInt(r.width * 96f / r.height);
            string p = Out + lname[i] + ".png";
            Save(p, w, 96, Downscale(lamp, r, w, 96));
            written.Add((p, SpriteAlignment.BottomCenter));
            log.AppendLine($"{lname[i]}: crop {r.width}x{r.height} → {w}x96");
        }

        AssetDatabase.Refresh();
        foreach (var (p, align) in written)
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(p);
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 32;
            ti.filterMode = FilterMode.Point;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.mipmapEnabled = false;
            var s = new TextureImporterSettings();
            ti.ReadTextureSettings(s);
            s.spriteMeshType = SpriteMeshType.FullRect;
            s.spriteAlignment = (int)align;
            ti.SetTextureSettings(s);
            ti.SaveAndReimport();
        }
        return log.ToString();
    }
}
