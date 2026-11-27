using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

// Skin UI Last Resistance (GDD 7.5: panel gelap berbingkai logam): pelat logam gelap berbaut, aksen oranye senja,
// pita hazard kuning-hitam seperti platform Ruined City. Digambar langsung dalam pixel art ukuran asli (1 px = 1 px game).
public static class BuildUiSkin
{
    const string Out = "Assets/_Project/Art/UI/Skin/";

    static readonly Color32 Clear = new Color32(0, 0, 0, 0);
    static readonly Color32 Outline = C(11, 9, 16);
    static readonly Color32 MetalDark = C(38, 34, 47);
    static readonly Color32 MetalMid = C(52, 48, 65);
    static readonly Color32 MetalLight = C(78, 72, 92);
    static readonly Color32 MetalShadow = C(24, 21, 31);
    static readonly Color32 Inner = C(19, 17, 26, 245);
    static readonly Color32 Orange = C(232, 134, 42);
    static readonly Color32 OrangeLight = C(247, 180, 82);
    static readonly Color32 OrangeDark = C(168, 86, 26);
    static readonly Color32 HazardY = C(232, 180, 42);
    static readonly Color32 HazardK = C(22, 19, 26);
    static readonly Color32 Rivet = C(122, 116, 136);
    static readonly Color32 RivetHi = C(170, 163, 184);
    static readonly Color32 Rust = C(107, 63, 42);
    static readonly Color32 GreyDark = C(34, 32, 40);
    static readonly Color32 GreyMid = C(48, 46, 54);
    static readonly Color32 GreyLight = C(62, 60, 68);

    static Color32 C(byte r, byte g, byte b, byte a = 255) => new Color32(r, g, b, a);

    class Canvas
    {
        public readonly int w, h; readonly Color32[] px;
        public Canvas(int w, int h) { this.w = w; this.h = h; px = new Color32[w * h]; }
        public void Set(int x, int y, Color32 c) { if (x >= 0 && y >= 0 && x < w && y < h) px[y * w + x] = c; }  // y dari atas
        public void Rect(int x0, int y0, int x1, int y1, Color32 c) { for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) Set(x, y, c); }
        public void HLine(int x0, int x1, int y, Color32 c) => Rect(x0, y, x1, y, c);
        public void VLine(int x, int y0, int y1, Color32 c) => Rect(x, y0, x, y1, c);
        public void Save(string path)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var raw = new Color32[w * h];
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) raw[(h - 1 - y) * w + x] = px[y * w + x];
            tex.SetPixels32(raw);
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }
    }

    static readonly List<(string path, Vector4 border)> Written = new List<(string, Vector4)>();
    static void Emit(Canvas c, string name, Vector4 border) { string p = Out + name + ".png"; c.Save(p); Written.Add((p, border)); }

    // Pelat dengan sudut terpotong 1 px, bevel terang di atas/kiri, bayangan di bawah/kanan.
    static void Plate(Canvas c, Color32 outline, Color32 fill, Color32 light, Color32 shadow)
    {
        int w = c.w, h = c.h;
        c.Rect(1, 1, w - 2, h - 2, fill);
        c.HLine(1, w - 2, 0, outline); c.HLine(1, w - 2, h - 1, outline);
        c.VLine(0, 1, h - 2, outline); c.VLine(w - 1, 1, h - 2, outline);
        c.HLine(2, w - 3, 1, light); c.VLine(1, 2, h - 3, light);
        c.HLine(2, w - 3, h - 2, shadow); c.VLine(w - 2, 2, h - 3, shadow);
        c.Set(1, 1, outline); c.Set(w - 2, 1, outline); c.Set(1, h - 2, outline); c.Set(w - 2, h - 2, outline);
    }

    static void Rivets(Canvas c, int inset, Color32 body, Color32 hi)
    {
        foreach (var (x, y) in new[] { (inset, inset), (c.w - 1 - inset, inset), (inset, c.h - 1 - inset), (c.w - 1 - inset, c.h - 1 - inset) })
        { c.Set(x, y, body); c.Set(x - 1, y - 1, hi); }
    }

    // Pita hazard diagonal (periode 6 px) dalam kotak.
    static void Hazard(Canvas c, int x0, int y0, int x1, int y1, int phase = 0)
    {
        for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) c.Set(x, y, ((x + y + phase) % 6) < 3 ? HazardY : HazardK);
    }

    static void Button(string name, bool hover, bool pressed, bool disabled)
    {
        var c = new Canvas(48, 20);
        if (disabled) Plate(c, C(20, 18, 24), GreyDark, GreyMid, C(26, 24, 30));
        else if (pressed) Plate(c, OrangeDark, C(28, 25, 35), MetalShadow, MetalMid); // bevel terbalik = tertekan
        else Plate(c, hover ? Orange : Outline, hover ? MetalMid : MetalDark, hover ? OrangeLight : MetalLight, MetalShadow);
        if (hover || pressed)
        {
            // Ujung pita hazard di kiri dan kanan (di dalam batas 9-slice, tidak ikut melar).
            Hazard(c, 2, 3, 4, c.h - 4); Hazard(c, c.w - 5, 3, c.w - 3, c.h - 4, 3);
            c.VLine(5, 3, c.h - 4, Outline); c.VLine(c.w - 6, 3, c.h - 4, Outline);
        }
        else Rivets(c, 3, disabled ? GreyLight : Rivet, disabled ? GreyMid : RivetHi);
        if (!disabled && !hover && !pressed) { c.Set(9, c.h - 3, Rust); c.Set(10, c.h - 3, Rust); c.Set(c.w - 12, 2, Rust); } // bercak karat
        Emit(c, name, new Vector4(7, 5, 7, 5));
    }

    static void Panel()
    {
        // 40 × 40: tepi 12 di atas (bingkai + pita hazard), 8 di sisi lain. Gambar Tiled: pita diulang, tidak melar.
        var c = new Canvas(40, 40);
        c.Rect(0, 0, 39, 39, Inner);
        // Bingkai logam 4 px
        for (int i = 0; i < 4; i++)
        {
            var col = i == 0 ? Outline : i == 1 ? MetalLight : i == 2 ? MetalMid : MetalShadow;
            c.HLine(i, 39 - i, i, col); c.HLine(i, 39 - i, 39 - i, i == 1 ? MetalShadow : col);
            c.VLine(i, i, 39 - i, col); c.VLine(39 - i, i, 39 - i, i == 1 ? MetalShadow : col);
        }
        c.HLine(4, 35, 4, Outline); c.HLine(4, 35, 35, Outline); c.VLine(4, 4, 35, Outline); c.VLine(35, 4, 35, Outline);
        // Pita hazard di dalam bingkai atas (periode 6 tidak membagi 24 → pakai fase agar sambungan tile mulus)
        for (int y = 5; y <= 9; y++) for (int x = 5; x <= 34; x++) c.Set(x, y, ((x + y) % 8) < 4 ? HazardY : HazardK);
        c.HLine(5, 34, 10, Outline);
        // Baut di sudut bingkai, karat tipis
        foreach (var (x, y) in new[] { (2, 2), (37, 2), (2, 37), (37, 37) }) { c.Set(x, y, Rivet); c.Set(x - 1 < 0 ? 0 : x - 1, y - 1 < 0 ? 0 : y - 1, RivetHi); }
        c.Set(12, 37, Rust); c.Set(13, 37, Rust); c.Set(27, 2, Rust);
        Emit(c, "UI_Panel", new Vector4(8, 8, 8, 12)); // kiri, bawah, kanan, atas
    }

    static void Slider()
    {
        var t = new Canvas(24, 8);
        t.Rect(1, 1, 22, 6, C(13, 11, 18));
        t.HLine(1, 22, 0, Outline); t.HLine(1, 22, 7, Outline); t.VLine(0, 1, 6, Outline); t.VLine(23, 1, 6, Outline);
        t.HLine(1, 22, 1, C(6, 5, 9)); t.HLine(1, 22, 6, MetalMid); // ceruk: bayangan atas, pantulan bawah
        Emit(t, "UI_SliderTrack", new Vector4(3, 3, 3, 3));

        var f = new Canvas(24, 8);
        f.Rect(1, 1, 22, 6, Orange);
        f.HLine(1, 22, 0, Outline); f.HLine(1, 22, 7, Outline); f.VLine(0, 1, 6, Outline); f.VLine(23, 1, 6, Outline);
        f.HLine(1, 22, 2, OrangeLight); f.HLine(1, 22, 6, OrangeDark);
        Emit(f, "UI_SliderFill", new Vector4(3, 3, 3, 3));

        var k = new Canvas(8, 14);
        Plate(k, Outline, MetalMid, RivetHi, MetalShadow);
        for (int y = 4; y <= 9; y += 2) k.HLine(2, 5, y, Outline); // alur pegangan
        Emit(k, "UI_SliderKnob", Vector4.zero);
    }

    static void Toggle()
    {
        var off = new Canvas(16, 16);
        Plate(off, Outline, MetalDark, MetalLight, MetalShadow);
        off.Rect(4, 4, 11, 11, C(13, 11, 18)); off.HLine(4, 11, 4, C(6, 5, 9));
        Emit(off, "UI_Toggle_Off", Vector4.zero);

        var on = new Canvas(16, 16);
        Plate(on, Outline, MetalDark, MetalLight, MetalShadow);
        on.Rect(4, 4, 11, 11, Orange); on.HLine(4, 11, 4, OrangeLight); on.HLine(4, 11, 11, OrangeDark);
        // tanda centang gelap
        foreach (var (x, y) in new[] { (5, 8), (6, 9), (7, 10), (8, 9), (9, 8), (10, 7), (10, 6) }) on.Set(x, y, HazardK);
        Emit(on, "UI_Toggle_On", Vector4.zero);
    }

    public static string Run()
    {
        Written.Clear();
        Directory.CreateDirectory(Out);
        Button("UI_Button", false, false, false);
        Button("UI_Button_Hover", true, false, false);
        Button("UI_Button_Pressed", false, true, false);
        Button("UI_Button_Disabled", false, false, true);
        Panel(); Slider(); Toggle();
        AssetDatabase.Refresh();
        var log = new StringBuilder();
        foreach (var (p, border) in Written)
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(p);
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 32;
            ti.filterMode = FilterMode.Point;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.mipmapEnabled = false;
            ti.wrapMode = TextureWrapMode.Clamp;
            var s = new TextureImporterSettings();
            ti.ReadTextureSettings(s);
            s.spriteMeshType = SpriteMeshType.FullRect;
            s.spriteBorder = border;
            ti.SetTextureSettings(s);
            ti.SaveAndReimport();
            log.Append(Path.GetFileNameWithoutExtension(p)).Append(' ');
        }
        return "Skin UI: " + log;
    }
}
