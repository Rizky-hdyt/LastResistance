using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

// Sprite menu (GDD 7.5: panel gelap berbingkai, tombol): diambil dari sheet UI yang ada, diperkecil ¼ agar piksel
// serasi dengan game, panel/tombol diberi batas 9-slice. Logo dan kabut Main Menu (GDD 6.2). File asli tidak diubah.
public static class ProcessMenuSprites
{
    const string Src = "Assets/_Project/Art/UI/";
    const string Out = Src + "Prototype/";
    const float Scale = 0.25f;

    class Img { public int w, h; public Color32[] px; public Color32 Get(int x, int y) => px[y * w + x]; }

    static Img Load(string path, byte alphaCut)
    {
        var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        tex.LoadImage(File.ReadAllBytes(path));
        var raw = tex.GetPixels32();
        var img = new Img { w = tex.width, h = tex.height, px = new Color32[raw.Length] };
        for (int y = 0; y < img.h; y++) for (int x = 0; x < img.w; x++) img.px[y * img.w + x] = raw[(img.h - 1 - y) * img.w + x];
        Object.DestroyImmediate(tex);
        if (alphaCut > 0) for (int i = 0; i < img.px.Length; i++) if (img.px[i].a < alphaCut) img.px[i] = new Color32(0, 0, 0, 0);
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
        return new RectInt(minX, minY, maxX - minX + 1, maxY - minY + 1);
    }

    static List<(int a, int b)> Bands(Img img, bool rows, RectInt win, int minSize, int minGap)
    {
        var list = new List<(int, int)>();
        int n = rows ? win.height : win.width, start = -1, gap = 0;
        for (int i = 0; i <= n; i++)
        {
            bool any = false;
            if (i < n) for (int j = 0; j < (rows ? win.width : win.height) && !any; j++)
                    any = rows ? img.Get(win.x + j, win.y + i).a > 0 : img.Get(win.x + i, win.y + j).a > 0;
            if (any) { if (start < 0) start = i; gap = 0; }
            else if (start >= 0 && (++gap >= minGap || i == n))
            {
                int end = i - gap + 1;
                if (end - start >= minSize) list.Add((start + (rows ? win.y : win.x), end + (rows ? win.y : win.x)));
                start = -1; gap = 0;
            }
        }
        return list;
    }

    static bool softAlpha;

    static Color32[] Downscale(Img img, RectInt src, int tw, int th)
    {
        var o = new Color32[tw * th];
        for (int ty = 0; ty < th; ty++) for (int tx = 0; tx < tw; tx++)
            {
                int x0 = src.xMin + tx * src.width / tw, x1 = Mathf.Max(x0 + 1, src.xMin + (tx + 1) * src.width / tw);
                int y0 = src.yMin + ty * src.height / th, y1 = Mathf.Max(y0 + 1, src.yMin + (ty + 1) * src.height / th);
                double r = 0, g = 0, b = 0, a = 0; int n = 0;
                for (int y = y0; y < y1; y++) for (int x = x0; x < x1; x++) { var c = img.Get(x, y); double w = c.a / 255.0; r += c.r * w; g += c.g * w; b += c.b * w; a += w; n++; }
                if (softAlpha) // kabut: alpha bertingkat (6 langkah), tepi lembut
                {
                    float sa = Mathf.Round((float)(a / n) * 6f) / 6f;
                    o[ty * tw + tx] = sa <= 0f ? new Color32(0, 0, 0, 0) : new Color32((byte)(r / a), (byte)(g / a), (byte)(b / a), (byte)(sa * 255));
                    continue;
                }
                o[ty * tw + tx] = a / n < 0.5 ? new Color32(0, 0, 0, 0) : new Color32((byte)(r / a), (byte)(g / a), (byte)(b / a), (byte)Mathf.Clamp((float)(a / n * 255), 0f, 255f));
            }
        return o;
    }

    static readonly List<(string path, Vector4 border, int ppu)> Written = new List<(string, Vector4, int)>();

    static void Emit(Img img, RectInt crop, string name, Vector4 border, StringBuilder log, float scale = Scale, int ppu = 32)
    {
        int w = Mathf.Max(1, Mathf.RoundToInt(crop.width * scale)), h = Mathf.Max(1, Mathf.RoundToInt(crop.height * scale));
        string p = Out + name + ".png";
        Save(p, w, h, Downscale(img, crop, w, h));
        Written.Add((p, border, ppu));
        log.AppendLine($"{name}: {crop.width}x{crop.height} → {w}x{h}");
    }

    public static string Run()
    {
        var log = new StringBuilder();
        Written.Clear();
        Directory.CreateDirectory(Out);

        // Panel dan tombol: baris 1 = panel besar, baris 2 = [normal, disorot, ditekan, nonaktif].
        var pt = Load(Src + "Panel dan tombol.png", 170);
        var rows = Bands(pt, true, new RectInt(0, 0, pt.w, pt.h), 20, 6);
        log.AppendLine("Baris panel/tombol: " + rows.Count);
        var panel = Bounds(pt, new RectInt(0, rows[0].a, pt.w, rows[0].b - rows[0].a));
        Emit(pt, panel, "UI_Panel", new Vector4(6, 6, 6, 6), log);
        var btnRow = new RectInt(0, rows[1].a, pt.w, rows[1].b - rows[1].a);
        var btns = Bands(pt, false, btnRow, 30, 6);
        string[] bn = { "UI_Button", "UI_Button_Hover", "UI_Button_Pressed", "UI_Button_Disabled" };
        for (int i = 0; i < Mathf.Min(4, btns.Count); i++)
            Emit(pt, Bounds(pt, new RectInt(btns[i].a, btnRow.y, btns[i].b - btns[i].a, btnRow.height)), bn[i], new Vector4(8, 8, 8, 8), log);

        // Kontrol: baris 1 = [jalur slider, isi slider, pegangan, kotak kosong, kotak terisi, panah kiri, panah kanan].
        var ks = Load(Src + "Kontrol Settings dan bar.png", 170);
        var krows = Bands(ks, true, new RectInt(0, 0, ks.w, ks.h), 10, 6);
        var r1 = new RectInt(0, krows[0].a, ks.w, krows[0].b - krows[0].a);
        var items = Bands(ks, false, r1, 10, 6);
        log.AppendLine("Elemen kontrol baris 1: " + items.Count);
        string[] kn = { "UI_SliderTrack", "UI_SliderFill", "UI_SliderKnob", "UI_Toggle_Off", "UI_Toggle_On", "UI_Arrow_Left", "UI_Arrow_Right" };
        Vector4[] kb = { new Vector4(5, 5, 5, 5), new Vector4(5, 5, 5, 5), Vector4.zero, new Vector4(6, 6, 6, 6), new Vector4(6, 6, 6, 6), Vector4.zero, Vector4.zero };
        for (int i = 0; i < Mathf.Min(kn.Length, items.Count); i++)
            Emit(ks, Bounds(ks, new RectInt(items[i].a, r1.y, items[i].b - items[i].a, r1.height)), kn[i], kb[i], log);

        // Logo: lebar ±300 px.
        var logo = Load(Src + "Logo.png", 128);
        var lb = Bounds(logo, new RectInt(0, 0, logo.w, logo.h));
        Emit(logo, lb, "UI_Logo", Vector4.zero, log, 300f / lb.width);

        // Kabut Main Menu: latar hitam pekat → alpha dari kecerahan, warna kabut tetap.
        var fog = Load(Src + "Kabut Main Menu.png", 0);
        for (int i = 0; i < fog.px.Length; i++)
        {
            var c = fog.px[i];
            int m = Mathf.Max(c.r, Mathf.Max(c.g, c.b));
            float a = Mathf.Clamp01((m - 20f) / 200f);
            fog.px[i] = a <= 0.02f ? new Color32(0, 0, 0, 0) : new Color32(c.r, c.g, c.b, (byte)(a * 255));
        }
        var fb = Bounds(fog, new RectInt(0, 0, fog.w, fog.h));
        softAlpha = true;
        Emit(fog, fb, "Menu_Fog", Vector4.zero, log, 0.5f, 16);
        softAlpha = false;

        AssetDatabase.Refresh();
        foreach (var (p, border, ppu) in Written)
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(p);
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = ppu;
            ti.filterMode = FilterMode.Point;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.mipmapEnabled = false;
            ti.wrapMode = TextureWrapMode.Clamp;
            var s = new TextureImporterSettings();
            ti.ReadTextureSettings(s);
            s.spriteMeshType = SpriteMeshType.FullRect;
            s.spriteAlignment = (int)SpriteAlignment.Center;
            s.spriteBorder = border;
            ti.SetTextureSettings(s);
            ti.SaveAndReimport();
        }
        return log.ToString();
    }
}
