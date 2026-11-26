using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

// Sprite sementara untuk M5: tebas machete Rex (desain B, opsi a), pistol, peluru, kilatan moncong, peti senjata.
// File asli tidak diubah.
public static class ProcessM5Sprites
{
    const string Art = "Assets/_Project/Art/";

    class Img { public int w, h; public Color32[] px; public Color32 Get(int x, int y) => px[y * w + x]; public void Set(int x, int y, Color32 c) => px[y * w + x] = c; }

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

    // Hapus latar kotak-kotak: dari tepi gambar + kelompok besar yang tertutup.
    static void RemoveChecker(Img img)
    {
        var seen = new bool[img.w * img.h];
        for (int start = 0; start < img.px.Length; start++)
        {
            if (seen[start] || !IsChecker(img.px[start])) continue;
            var comp = new List<int>(); var q = new Queue<int>();
            seen[start] = true; q.Enqueue(start);
            bool touchesBorder = false;
            while (q.Count > 0)
            {
                int i = q.Dequeue(); comp.Add(i);
                int x = i % img.w, y = i / img.w;
                if (x == 0 || y == 0 || x == img.w - 1 || y == img.h - 1) touchesBorder = true;
                foreach (var (nx, ny) in new[] { (x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1) })
                {
                    if (nx < 0 || ny < 0 || nx >= img.w || ny >= img.h) continue;
                    int j = ny * img.w + nx;
                    if (seen[j] || !IsChecker(img.px[j])) continue;
                    seen[j] = true; q.Enqueue(j);
                }
            }
            if (touchesBorder || comp.Count >= 150) foreach (int i in comp) img.px[i] = new Color32(0, 0, 0, 0);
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

    static RectInt Slot(Img img, int i, int n) { int sw = img.w / n; return Bounds(img, new RectInt(i * sw, 0, (i == n - 1) ? img.w - i * sw : sw, img.h)); }

    static readonly Dictionary<string, Vector2> Pivots = new Dictionary<string, Vector2>();

    static void Out(string path, Img img, RectInt crop, int w, int h, Vector2 pivot, StringBuilder log)
    {
        Save(path, w, h, Downscale(img, crop, w, h));
        Pivots[path] = pivot;
        log.AppendLine($"{Path.GetFileName(path)}: crop {crop.width}x{crop.height} → {w}x{h}");
    }

    public static string Run()
    {
        var log = new StringBuilder();
        Pivots.Clear();
        string rexOut = Art + "Characters/Rex/Prototype64/";
        string wpnOut = Art + "Weapons/Prototype32/";
        string vfxOut = Art + "VFX/Prototype32/";
        string objOut = Art + "Objects/Prototype32/";
        Directory.CreateDirectory(wpnOut); Directory.CreateDirectory(vfxOut);

        // Machete (desain B): 4 frame, latar kotak-kotak palsu. Skala: frame 4 (kuda-kuda, badan tegak) → 62 px.
        var mach = Load(Art + "Characters/Rex/Pixel Soldier Machete Attack Sprite Sheet.png");
        RemoveChecker(mach);
        ClearSoft(mach, 160);
        var crops = new RectInt[4];
        for (int i = 0; i < 4; i++) crops[i] = Slot(mach, i, 4);
        float scale = 62f / crops[3].height;
        float slotW = mach.w / 4f;
        for (int i = 0; i < 4; i++)
        {
            var c = crops[i];
            int w = Mathf.RoundToInt(c.width * scale), h = Mathf.RoundToInt(c.height * scale);
            // Pivot di kaki: horizontal di tengah badan. Badan ada di sekitar tengah slot; kaki = dasar crop.
            float bodyX = (i + 0.5f) * slotW - slotW * 0.08f;
            Out($"{rexOut}Rex_Melee_{i}.png", mach, c, w, h, new Vector2(Mathf.Clamp01((bodyX - c.x) / c.width), 0f), log);
        }

        // Pistol: frame horizontal (slot 1 dari 3) → panjang 16 px (GDD 7.2). Pivot di genggaman.
        var pistol = Load(Art + "Weapons/Lembar Sprite Pistol Pixel Art Retro.png");
        ClearSoft(pistol, 128);
        var pc = Slot(pistol, 0, 3);
        int ph = Mathf.Max(1, Mathf.RoundToInt(pc.height * 16f / pc.width));
        Out(wpnOut + "Pistol_Held.png", pistol, pc, 16, ph, new Vector2(0.25f, 0.35f), log);

        // Peluru: frame pertama → 8 px (usulan).
        var bullet = Load(Art + "VFX/Peluru Piksel Berapi di Latar Transparan.png");
        ClearSoft(bullet, 128);
        var bc = Slot(bullet, 0, 2);
        Out(vfxOut + "Bullet.png", bullet, bc, 8, Mathf.Max(2, Mathf.RoundToInt(bc.height * 8f / bc.width)), new Vector2(0.5f, 0.5f), log);

        // Kilatan moncong: frame kecil (kedua) → 10 px (usulan). Pivot di pangkal kiri.
        var flash = Load(Art + "VFX/Sprite Kilatan Moncong Senjata Pixel Art.png");
        ClearSoft(flash, 128);
        var fc = Slot(flash, 1, 2);
        Out(vfxOut + "MuzzleFlash.png", flash, fc, 10, Mathf.Max(2, Mathf.RoundToInt(fc.height * 10f / fc.width)), new Vector2(0f, 0.5f), log);

        // Peti senjata (kotak abu-abu bergaris kuning): tertutup dan terbuka, lebar 48 px (usulan).
        var chest = Load(Art + "Objects/Pixel Art Hazard Gear Cases.png");
        ClearSoft(chest, 128);
        var cc = Slot(chest, 0, 2);
        float cs = 48f / cc.width;
        Out(objOut + "WeaponChest_Closed.png", chest, cc, 48, Mathf.RoundToInt(cc.height * cs), new Vector2(0.5f, 0f), log);
        var co = Slot(chest, 1, 2);
        Out(objOut + "WeaponChest_Open.png", chest, co, Mathf.RoundToInt(co.width * cs), Mathf.RoundToInt(co.height * cs), new Vector2(0.5f, 0f), log);

        AssetDatabase.Refresh();
        foreach (var kv in Pivots)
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
        return log.ToString();
    }
}
