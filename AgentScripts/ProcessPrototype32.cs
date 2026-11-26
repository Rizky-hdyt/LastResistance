using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

// Opsi a (disetujui 26 Nov 2026): membuat versi 32 px dari aset lingkungan/objek untuk prototipe.
// File asli tidak diubah; hasil ditulis sebagai PNG baru di subfolder Prototype32/.
public static class ProcessPrototype32
{
    const string EnvSrc = "Assets/_Project/Art/Environment/RuinedCity/";
    const string ObjSrc = "Assets/_Project/Art/Objects/";
    const string EnvOut = EnvSrc + "Prototype32/";
    const string ObjOut = ObjSrc + "Prototype32/";

    // Gambar dengan baris 0 = atas (sama seperti editor gambar), agar koordinat crop mudah dibaca.
    class Img
    {
        public int w, h;
        public Color32[] px;
        public Color32 Get(int x, int y) => px[y * w + x];
        public void Set(int x, int y, Color32 c) => px[y * w + x] = c;
    }

    static Img Load(string path)
    {
        var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        tex.LoadImage(File.ReadAllBytes(path));
        var raw = tex.GetPixels32();
        var img = new Img { w = tex.width, h = tex.height, px = new Color32[raw.Length] };
        for (int y = 0; y < img.h; y++)
            for (int x = 0; x < img.w; x++)
                img.px[y * img.w + x] = raw[(img.h - 1 - y) * img.w + x];
        Object.DestroyImmediate(tex);
        return img;
    }

    static void Save(string path, int w, int h, Color32[] topDown)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        var raw = new Color32[w * h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                raw[(h - 1 - y) * w + x] = topDown[y * w + x];
        tex.SetPixels32(raw);
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }

    static int Bright(Color32 c) => c.r + c.g + c.b;

    // Kotak terkecil yang memuat piksel "isi" di dalam jendela pencarian.
    static RectInt Bounds(Img img, RectInt win, bool byAlpha, int brightThr = 60)
    {
        int minX = int.MaxValue, minY = int.MaxValue, maxX = -1, maxY = -1;
        for (int y = win.yMin; y < win.yMax; y++)
            for (int x = win.xMin; x < win.xMax; x++)
            {
                var c = img.Get(x, y);
                bool on = byAlpha ? c.a > 128 : (c.a > 128 && Bright(c) > brightThr);
                if (!on) continue;
                if (x < minX) minX = x; if (y < minY) minY = y;
                if (x > maxX) maxX = x; if (y > maxY) maxY = y;
            }
        return new RectInt(minX, minY, maxX - minX + 1, maxY - minY + 1);
    }

    // Hapus latar hitam pekat yang tersambung ke tepi jendela (flood fill), tanpa menyentuh garis gelap di dalam objek.
    static void RemoveBorderBlack(Img img, RectInt win, int thr)
    {
        var seen = new bool[img.w * img.h];
        var q = new Queue<Vector2Int>();
        void Try(int x, int y)
        {
            if (x < win.xMin || y < win.yMin || x >= win.xMax || y >= win.yMax) return;
            int i = y * img.w + x;
            if (seen[i]) return;
            seen[i] = true;
            if (Bright(img.px[i]) > thr) return;
            img.px[i] = new Color32(0, 0, 0, 0);
            q.Enqueue(new Vector2Int(x, y));
        }
        for (int x = win.xMin; x < win.xMax; x++) { Try(x, win.yMin); Try(x, win.yMax - 1); }
        for (int y = win.yMin; y < win.yMax; y++) { Try(win.xMin, y); Try(win.xMax - 1, y); }
        while (q.Count > 0)
        {
            var p = q.Dequeue();
            Try(p.x + 1, p.y); Try(p.x - 1, p.y); Try(p.x, p.y + 1); Try(p.x, p.y - 1);
        }
    }

    // Perkecil dengan rata-rata area (berbobot alpha), lalu alpha dibuat tegas (0 atau 255) agar tetap pixel art.
    static Color32[] Downscale(Img img, RectInt src, int tw, int th)
    {
        var outPx = new Color32[tw * th];
        for (int ty = 0; ty < th; ty++)
            for (int tx = 0; tx < tw; tx++)
            {
                int x0 = src.xMin + tx * src.width / tw, x1 = Mathf.Max(x0 + 1, src.xMin + (tx + 1) * src.width / tw);
                int y0 = src.yMin + ty * src.height / th, y1 = Mathf.Max(y0 + 1, src.yMin + (ty + 1) * src.height / th);
                double r = 0, g = 0, b = 0, a = 0; int n = 0;
                for (int y = y0; y < y1; y++)
                    for (int x = x0; x < x1; x++)
                    {
                        var c = img.Get(x, y);
                        double wgt = c.a / 255.0;
                        r += c.r * wgt; g += c.g * wgt; b += c.b * wgt; a += wgt; n++;
                    }
                if (a / n < 0.5) { outPx[ty * tw + tx] = new Color32(0, 0, 0, 0); continue; }
                outPx[ty * tw + tx] = new Color32((byte)(r / a), (byte)(g / a), (byte)(b / a), 255);
            }
        return outPx;
    }

    // Potong objek yang berjajar horizontal (dipisah kolom transparan).
    static List<RectInt> SplitColumns(Img img, int minGap)
    {
        var runs = new List<RectInt>();
        int start = -1, gap = 0;
        for (int x = 0; x < img.w; x++)
        {
            bool any = false;
            for (int y = 0; y < img.h && !any; y++) any = img.Get(x, y).a > 128;
            if (any) { if (start < 0) start = x; gap = 0; }
            else if (start >= 0 && ++gap >= minGap) { runs.Add(Bounds(img, new RectInt(start, 0, x - gap + 1 - start, img.h), true)); start = -1; gap = 0; }
        }
        if (start >= 0) runs.Add(Bounds(img, new RectInt(start, 0, img.w - start, img.h), true));
        return runs;
    }

    static void ClearSoftAlpha(Img img)
    {
        for (int i = 0; i < img.px.Length; i++) if (img.px[i].a < 128) img.px[i] = new Color32(0, 0, 0, 0);
    }

    static int HeightFor(RectInt r, int w) => Mathf.Max(1, Mathf.RoundToInt(r.height * (float)w / r.width));
    static int WidthFor(RectInt r, int h) => Mathf.Max(1, Mathf.RoundToInt(r.width * (float)h / r.height));

    public static string Run()
    {
        var log = new StringBuilder();
        Directory.CreateDirectory(EnvOut);
        Directory.CreateDirectory(ObjOut);

        // --- Tileset (latar hitam pekat) ---
        var tiles = Load(EnvSrc + "Tata Letak Medan Kota Reruntuhan.png");
        int[] colX = { 30, 410, 790, 1170 };
        for (int i = 0; i < 4; i++)
        {
            var win = new RectInt(colX[i], 20, 340, 330);
            RemoveBorderBlack(tiles, win, 40);
            var r = Bounds(tiles, win, true);
            Save(EnvOut + $"Ground_Top_{i + 1}.png", 32, 32, Downscale(tiles, r, 32, 32));
            log.AppendLine($"Ground_Top_{i + 1}: crop {r.width}x{r.height} → 32x32");
        }
        {
            var win = new RectInt(30, 380, 340, 270);
            var r = Bounds(tiles, win, false);
            Save(EnvOut + "Ground_Fill.png", 32, 32, Downscale(tiles, r, 32, 32));
            log.AppendLine($"Ground_Fill: crop {r.width}x{r.height} → 32x32");
        }

        // --- Props (latar transparan) ---
        var props = Load(EnvSrc + "Pixel-Art Ruined City Prop Lineup.png");
        ClearSoftAlpha(props);
        var items = SplitColumns(props, 12);
        log.AppendLine("Prop terdeteksi: " + items.Count);
        if (items.Count >= 3)
        {
            var car = items[0]; int ch = HeightFor(car, 96);
            Save(EnvOut + "Car_Overturned.png", 96, ch, Downscale(props, car, 96, ch));
            log.AppendLine($"Car_Overturned: crop {car.width}x{car.height} → 96x{ch}");
            var rub = items[2]; int rh = HeightFor(rub, 64);
            Save(EnvOut + "Rubble.png", 64, rh, Downscale(props, rub, 64, rh));
            log.AppendLine($"Rubble: crop {rub.width}x{rub.height} → 64x{rh}");
        }

        // --- Duri ---
        var spike = Load(ObjSrc + "Industrial Spike Trap Tile.png");
        ClearSoftAlpha(spike);
        var sr = Bounds(spike, new RectInt(0, 0, spike.w, spike.h), true);
        Save(ObjOut + "Spike.png", 32, 16, Downscale(spike, sr, 32, 16));
        log.AppendLine($"Spike: crop {sr.width}x{sr.height} → 32x16");

        // --- Checkpoint (suar padam/menyala; pendar lembut dibuang) ---
        var beacon = Load(ObjSrc + "Industrial Beacon Lamp Sprite Variants.png");
        RemoveBorderBlack(beacon, new RectInt(0, 0, beacon.w, beacon.h), 40);
        ClearSoftAlpha(beacon);
        var halves = new[] { new RectInt(0, 0, beacon.w / 2, beacon.h), new RectInt(beacon.w / 2, 0, beacon.w / 2, beacon.h) };
        string[] names = { "Checkpoint_Off", "Checkpoint_On" };
        for (int i = 0; i < 2; i++)
        {
            var r = Bounds(beacon, halves[i], false);
            int w = WidthFor(r, 64);
            Save(ObjOut + names[i] + ".png", w, 64, Downscale(beacon, r, w, 64));
            log.AppendLine($"{names[i]}: crop {r.width}x{r.height} → {w}x64");
        }

        AssetDatabase.Refresh();
        foreach (var dir in new[] { EnvOut, ObjOut })
            foreach (var f in Directory.GetFiles(dir, "*.png"))
            {
                string p = f.Replace('\\', '/');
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
                // Tile: pivot tengah. Objek yang berdiri di tanah: pivot bawah-tengah.
                s.spriteAlignment = p.Contains("Ground_") ? (int)SpriteAlignment.Center : (int)SpriteAlignment.BottomCenter;
                ti.SetTextureSettings(s);
                ti.SaveAndReimport();
            }
        log.AppendLine("Import: PPU 32, Point, tanpa kompresi");
        return log.ToString();
    }
}
