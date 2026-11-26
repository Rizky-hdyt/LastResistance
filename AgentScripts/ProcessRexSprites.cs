using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

// Sprite Rex sementara (desain A, folder Rex): sheet resolusi tinggi diperkecil ke tinggi 64 px (GDD 7.2).
// Satu skala untuk semua animasi (dihitung dari tinggi idle). File asli tidak diubah.
public static class ProcessRexSprites
{
    const string Src = "Assets/_Project/Art/Characters/Rex/";
    const string Out = "Assets/_Project/Art/Characters/Rex/Prototype64/";
    const int TargetHeight = 64;

    class Img { public int w, h; public Color32[] px; public Color32 Get(int x, int y) => px[y * w + x]; }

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
        for (int i = 0; i < img.px.Length; i++) if (img.px[i].a < 160) img.px[i] = new Color32(0, 0, 0, 0); // buang pendar
        return img;
    }

    static RectInt Bounds(Img img, RectInt win)
    {
        int minX = int.MaxValue, minY = int.MaxValue, maxX = -1, maxY = -1;
        for (int y = win.yMin; y < win.yMax; y++)
            for (int x = win.xMin; x < win.xMax; x++)
                if (img.Get(x, y).a > 0)
                {
                    if (x < minX) minX = x; if (y < minY) minY = y;
                    if (x > maxX) maxX = x; if (y > maxY) maxY = y;
                }
        return maxX < 0 ? new RectInt(0, 0, 0, 0) : new RectInt(minX, minY, maxX - minX + 1, maxY - minY + 1);
    }

    // Frame berjajar horizontal dengan jarak sama: bagi lebar sheet menjadi n slot.
    static List<(RectInt crop, float slotCenter)> Frames(Img img, int n)
    {
        var list = new List<(RectInt, float)>();
        float slotW = img.w / (float)n;
        for (int i = 0; i < n; i++)
        {
            var win = new RectInt(Mathf.RoundToInt(i * slotW), 0, Mathf.RoundToInt(slotW), img.h);
            win.width = Mathf.Min(win.width, img.w - win.x);
            list.Add((Bounds(img, win), (i + 0.5f) * slotW));
        }
        return list;
    }

    static Color32[] Downscale(Img img, RectInt src, int tw, int th)
    {
        var o = new Color32[tw * th];
        for (int ty = 0; ty < th; ty++)
            for (int tx = 0; tx < tw; tx++)
            {
                int x0 = src.xMin + tx * src.width / tw, x1 = Mathf.Max(x0 + 1, src.xMin + (tx + 1) * src.width / tw);
                int y0 = src.yMin + ty * src.height / th, y1 = Mathf.Max(y0 + 1, src.yMin + (ty + 1) * src.height / th);
                double r = 0, g = 0, b = 0, a = 0; int n = 0;
                for (int y = y0; y < y1; y++)
                    for (int x = x0; x < x1; x++)
                    {
                        var c = img.Get(x, y); double w = c.a / 255.0;
                        r += c.r * w; g += c.g * w; b += c.b * w; a += w; n++;
                    }
                o[ty * tw + tx] = a / n < 0.5 ? new Color32(0, 0, 0, 0) : new Color32((byte)(r / a), (byte)(g / a), (byte)(b / a), 255);
            }
        return o;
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

    public static string Run()
    {
        var log = new StringBuilder();
        Directory.CreateDirectory(Out);
        // Desain B (tali ransel), dipilih tim 26 Nov 2026. Desain B tidak punya sheet lompat:
        // Jump = frame 0 sheet Fall B (lutut terangkat), Fall = frame 1 (kaki lurus).
        var sheets = new (string anim, string file, int frames)[]
        {
            ("Idle", "Four-Frame Mercenary Idle Animation.png", 4),
            ("Run", "Pixel Soldier Running Sprite Sheet.png", 6),
            ("Jump", "Pixel Soldier Fall Animation Sprites.png", 2),
            ("Fall", "Pixel Soldier Fall Animation Sprites.png", 2),
        };

        // Skala dari tinggi idle (berdiri tegak) → 64 px.
        var idle = Load(Src + sheets[0].file);
        int idleH = 0;
        foreach (var f in Frames(idle, sheets[0].frames)) idleH = Mathf.Max(idleH, f.crop.height);
        float idleScale = TargetHeight / (float)idleH;
        log.AppendLine($"Tinggi idle {idleH} px → skala {idleScale:0.0000}");

        // Sheet lompat dan jatuh digambar pada skala lain. Acuannya Fall_1 (kaki lurus, postur hampir sama dengan berdiri)
        // disamakan dengan tinggi idle frame biasa (62 px). Jump memakai skala yang sama (pose Jump_1 ≈ Fall_0).
        var fallImg = Load(Src + sheets[3].file);
        var fallFrames = Frames(fallImg, sheets[3].frames);
        float airScale = 62f / fallFrames[1].crop.height;
        log.AppendLine($"Skala sheet lompat/jatuh {airScale:0.0000} (acuan Fall_1 {fallFrames[1].crop.height} px → 62 px)");

        var pivots = new Dictionary<string, Vector2>();
        foreach (var (anim, file, n) in sheets)
        {
            var img = anim == "Idle" ? idle : anim == "Fall" ? fallImg : Load(Src + file);
            float scale = (anim == "Jump" || anim == "Fall") ? airScale : idleScale;
            var frames = Frames(img, n);
            if (anim == "Run")
            {
                // Sheet lari desain B digambar lebih kecil dari sheet idle-nya. Pose lari ≈ 0,89 × tinggi berdiri
                // (rasio desain A: 57 / 64 px), jadi frame lari tertinggi disetel 57 px.
                int runH = 0;
                foreach (var f in frames) runH = Mathf.Max(runH, f.crop.height);
                scale = 57f / runH;
                log.AppendLine($"Skala sheet lari {scale:0.0000} (frame tertinggi {runH} px → 57 px)");
            }
            // Jump dan Fall memakai satu frame masing-masing dari sheet yang sama.
            int[] pick;
            if (anim == "Jump") pick = new[] { 0 };
            else if (anim == "Fall") pick = new[] { 1 };
            else { pick = new int[frames.Count]; for (int p = 0; p < pick.Length; p++) pick[p] = p; }
            for (int k = 0; k < pick.Length; k++)
            {
                int i = k;
                var (crop, slotCenter) = frames[pick[k]];
                int w = Mathf.Max(1, Mathf.RoundToInt(crop.width * scale));
                int h = Mathf.Max(1, Mathf.RoundToInt(crop.height * scale));
                string path = $"{Out}Rex_{anim}_{i}.png";
                Save(path, w, h, Downscale(img, crop, w, h));
                // Pivot: kaki (bawah crop), horizontal di tengah slot frame agar tidak bergeser antar-frame.
                pivots[path] = new Vector2(Mathf.Clamp01((slotCenter - crop.x) / crop.width), 0f);
                log.AppendLine($"{anim}_{i}: crop {crop.width}x{crop.height} → {w}x{h}");
            }
        }

        // Frame lama desain A yang tidak dipakai lagi.
        foreach (var stale in new[] { "Rex_Jump_1.png", "Rex_Fall_1.png" })
            if (File.Exists(Out + stale)) { AssetDatabase.DeleteAsset(Out + stale); log.AppendLine("Dihapus (desain A): " + stale); }

        AssetDatabase.Refresh();
        foreach (var kv in pivots)
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(kv.Key);
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 32;
            ti.filterMode = FilterMode.Point;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.mipmapEnabled = false;
            var s = new TextureImporterSettings();
            ti.ReadTextureSettings(s);
            s.spriteMeshType = SpriteMeshType.FullRect;
            s.spriteAlignment = (int)SpriteAlignment.Custom;
            s.spritePivot = kv.Value;
            ti.SetTextureSettings(s);
            ti.SaveAndReimport();
        }
        log.AppendLine("Import: PPU 32, Point, pivot di kaki");
        return log.ToString();
    }
}
