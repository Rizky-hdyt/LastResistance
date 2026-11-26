using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

// Sprite Mutant sementara: 6 sheet → frame setinggi 72 px (GDD 7.2). Latar kotak-kotak palsu dibuang. File asli tidak diubah.
public static class ProcessMutantSprites
{
    const string Src = "Assets/_Project/Art/Enemies/Mutant/";
    const string Out = Src + "Prototype72/";
    const int TargetHeight = 72;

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

    static bool IsChecker(Color32 c)
    {
        int max = Mathf.Max(c.r, Mathf.Max(c.g, c.b)), min = Mathf.Min(c.r, Mathf.Min(c.g, c.b));
        return min > 175 && max - min < 30;
    }

    static void RemoveChecker(Img img)
    {
        var seen = new bool[img.w * img.h];
        for (int start = 0; start < img.px.Length; start++)
        {
            if (seen[start] || !IsChecker(img.px[start])) continue;
            var comp = new List<int>(); var q = new Queue<int>();
            seen[start] = true; q.Enqueue(start); bool border = false;
            while (q.Count > 0)
            {
                int i = q.Dequeue(); comp.Add(i);
                int x = i % img.w, y = i / img.w;
                if (x == 0 || y == 0 || x == img.w - 1 || y == img.h - 1) border = true;
                foreach (var (nx, ny) in new[] { (x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1) })
                {
                    if (nx < 0 || ny < 0 || nx >= img.w || ny >= img.h) continue;
                    int j = ny * img.w + nx;
                    if (seen[j] || !IsChecker(img.px[j])) continue;
                    seen[j] = true; q.Enqueue(j);
                }
            }
            if (border || comp.Count >= 150) foreach (int i in comp) img.px[i] = new Color32(0, 0, 0, 0);
        }
    }

    static void ClearSoft(Img img, byte thr) { for (int i = 0; i < img.px.Length; i++) if (img.px[i].a < thr) img.px[i] = new Color32(0, 0, 0, 0); }

    static RectInt Bounds(Img img, RectInt win)
    {
        int minX = int.MaxValue, minY = int.MaxValue, maxX = -1, maxY = -1;
        for (int y = win.yMin; y < win.yMax; y++) for (int x = win.xMin; x < win.xMax; x++)
                if (img.Get(x, y).a > 0) { if (x < minX) minX = x; if (y < minY) minY = y; if (x > maxX) maxX = x; if (y > maxY) maxY = y; }
        return maxX < 0 ? new RectInt(0, 0, 0, 0) : new RectInt(minX, minY, maxX - minX + 1, maxY - minY + 1);
    }

    // Pisah frame lewat kolom kosong; jika jumlahnya tidak cocok, bagi rata per slot.
    static List<RectInt> Frames(Img img, int expected)
    {
        var colHas = new bool[img.w];
        for (int x = 0; x < img.w; x++) { int n = 0; for (int y = 0; y < img.h; y++) if (img.Get(x, y).a > 0) n++; colHas[x] = n > 2; }
        var runs = new List<(int a, int b)>();
        int s = -1;
        for (int x = 0; x <= img.w; x++)
        {
            bool on = x < img.w && colHas[x];
            if (on && s < 0) s = x;
            else if (!on && s >= 0) { runs.Add((s, x)); s = -1; }
        }
        // Buang serpihan kecil dan gabungkan run yang terlalu dekat dengan tetangganya.
        runs.RemoveAll(r => r.b - r.a < img.w / (expected * 8));
        var list = new List<RectInt>();
        if (runs.Count == expected)
            foreach (var r in runs) list.Add(Bounds(img, new RectInt(r.a, 0, r.b - r.a, img.h)));
        else
        {
            int sw = img.w / expected;
            for (int i = 0; i < expected; i++) list.Add(Bounds(img, new RectInt(i * sw, 0, i == expected - 1 ? img.w - i * sw : sw, img.h)));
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

    public static string Run()
    {
        var log = new StringBuilder();
        Directory.CreateDirectory(Out);
        var sheets = new (string anim, string file, int frames, bool checker)[]
        {
            ("Walk", "Sprite Mutan Berjalan dalam Enam Pose.png", 6, false),
            ("Idle", "Sprite Mutan Amukan Empat Pose.png", 4, true),
            ("Attack", "Lembar Animasi Mutan Zombie Pixel Art.png", 4, false), // 0 ancang-ancang, 1 terjang, 2 cakar, 3 berdiri
            ("Hit", "Sprite Monster Mutan_ Recoil dan Mengamuk.png", 2, false),
            ("Rage", "Urutan Mutasi Monster Mengamuk.png", 3, false),
            ("Death", "Urutan Jatuh Mutan Piksel.png", 5, true),
        };
        var paths = new List<string>();
        foreach (var (anim, file, n, checker) in sheets)
        {
            var img = Load(Src + file);
            if (checker) RemoveChecker(img);
            ClearSoft(img, 160);
            var frames = Frames(img, n);
            // Skala per sheet: frame berdiri tertinggi = 72 px (Death memakai frame pertama yang masih berdiri).
            int refH = 0;
            foreach (var f in frames) refH = Mathf.Max(refH, f.height);
            if (anim == "Death") refH = frames[0].height;
            float scale = TargetHeight / (float)refH;
            for (int i = 0; i < frames.Count; i++)
            {
                var c = frames[i];
                int w = Mathf.Max(1, Mathf.RoundToInt(c.width * scale)), h = Mathf.Max(1, Mathf.RoundToInt(c.height * scale));
                string p = $"{Out}Mutant_{anim}_{i}.png";
                Save(p, w, h, Downscale(img, c, w, h));
                paths.Add(p);
            }
            log.AppendLine($"{anim}: {frames.Count} frame, skala {scale:0.000}, frame 0 → {Mathf.RoundToInt(frames[0].width * scale)}x{Mathf.RoundToInt(frames[0].height * scale)}");
        }

        AssetDatabase.Refresh();
        foreach (var p in paths)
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
            s.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            ti.SetTextureSettings(s);
            ti.SaveAndReimport();
        }
        return log.ToString();
    }
}
