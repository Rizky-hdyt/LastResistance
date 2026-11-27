using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

// Aset pixel art tambahan Ruined City, digambar langsung (1 px = 1 px game) dengan warna dari tile tembok paket env:
// duri gantung (duri jatuh, GDD 5.3), jendela gelap/pecah/menyala, pintu gedung rusak, lampu dinding.
public static class BuildCityProps
{
    const string Root = "Assets/_Project";
    const string Out = Root + "/Art/Environment/RuinedCity/Pixel/Building/";
    const string ObjOut = Root + "/Art/Objects/Pixel/";

    class Img
    {
        public int w, h; public Color32[] px;
        public Img(int w, int h) { this.w = w; this.h = h; px = new Color32[w * h]; }
        public Color32 Get(int x, int y) => px[y * w + x];
        public void Set(int x, int y, Color32 c) { if (x >= 0 && y >= 0 && x < w && y < h) px[y * w + x] = c; } // y dari atas
        public void Rect(int x0, int y0, int x1, int y1, Color32 c) { for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) Set(x, y, c); }
    }

    static Img Load(string path)
    {
        var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        tex.LoadImage(File.ReadAllBytes(path));
        var raw = tex.GetPixels32();
        var img = new Img(tex.width, tex.height);
        for (int y = 0; y < img.h; y++) for (int x = 0; x < img.w; x++) img.px[y * img.w + x] = raw[(img.h - 1 - y) * img.w + x];
        Object.DestroyImmediate(tex);
        return img;
    }

    static readonly List<(string path, Vector2 pivot)> Written = new List<(string, Vector2)>();
    static void Save(Img img, string path, Vector2 pivot)
    {
        var tex = new Texture2D(img.w, img.h, TextureFormat.RGBA32, false);
        var raw = new Color32[img.w * img.h];
        for (int y = 0; y < img.h; y++) for (int x = 0; x < img.w; x++) raw[(img.h - 1 - y) * img.w + x] = img.px[y * img.w + x];
        tex.SetPixels32(raw);
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        Written.Add((path, pivot));
    }

    static Color32 C(int r, int g, int b, int a = 255) => new Color32((byte)r, (byte)g, (byte)b, (byte)a);
    static readonly Color32 Clear = C(0, 0, 0, 0);
    static readonly Color32 Outline = C(14, 12, 20);
    static readonly Color32 FrameHi = C(70, 65, 84);
    static readonly Color32 FrameLo = C(30, 27, 38);
    static readonly Color32 Glass = C(20, 18, 29);
    static readonly Color32 GlassHi = C(38, 35, 50);
    static readonly Color32 Sill = C(76, 70, 88);
    static readonly Color32 Rust = C(120, 70, 44);
    static readonly Color32 RustDark = C(74, 46, 34);

    static int Hash(int a, int b) { unchecked { int h = a * 73856093 ^ b * 19349663; return h & 0x7fffffff; } }

    // Bingkai jendela pada tile 32×32 (koordinat dari atas). Kaca di x 10–21, y 8–23.
    static void WindowFrame(Img t)
    {
        t.Rect(8, 6, 23, 25, Outline);
        t.Rect(9, 7, 22, 7, FrameHi); t.Rect(9, 7, 9, 24, FrameHi);
        t.Rect(9, 24, 22, 24, FrameLo); t.Rect(22, 7, 22, 24, FrameLo);
        t.Rect(7, 26, 24, 26, Sill); t.Rect(7, 27, 24, 27, FrameLo);
    }

    static void Mullions(Img t, Color32 c) { t.Rect(15, 8, 16, 23, c); t.Rect(10, 15, 21, 15, c); }

    public static string Run()
    {
        Written.Clear();
        Directory.CreateDirectory(Out); Directory.CreateDirectory(ObjOut);
        var log = new StringBuilder();
        var wall = Load("Assets/env_ruined_city/tiles/tile_rc_wall.png");

        // ---- Jendela gelap ----
        var dark = Load("Assets/env_ruined_city/tiles/tile_rc_wall.png");
        WindowFrame(dark);
        dark.Rect(10, 8, 21, 23, Glass);
        for (int i = 0; i < 6; i++) { dark.Set(11 + i, 18 - i, GlassHi); dark.Set(12 + i, 18 - i, GlassHi); } // pantulan miring
        Mullions(dark, Outline);
        Save(dark, Out + "Wall_Window_Dark.png", new Vector2(0.5f, 0.5f));

        // ---- Jendela pecah: kaca berlubang bergerigi, serpihan terang ----
        var broken = Load("Assets/env_ruined_city/tiles/tile_rc_wall.png");
        WindowFrame(broken);
        broken.Rect(10, 8, 21, 23, Glass);
        for (int y = 8; y <= 23; y++)
            for (int x = 10; x <= 21; x++)
            {
                float dx = x - 15.5f, dy = y - 16f;
                float r = 5.5f + (Hash(x, y) % 3) * 0.7f;
                if (dx * dx + dy * dy * 0.8f < r * r) broken.Set(x, y, C(7, 6, 11));
            }
        foreach (var (x, y) in new[] { (10, 8), (11, 9), (21, 8), (20, 9), (10, 23), (21, 22), (12, 23) }) broken.Set(x, y, C(96, 92, 112));
        broken.Rect(15, 8, 16, 11, Outline); broken.Rect(10, 15, 12, 15, Outline); // sisa kusen
        Save(broken, Out + "Wall_Window_Broken.png", new Vector2(0.5f, 0.5f));

        // ---- Cahaya jendela (lapisan di atas jendela gelap; bisa berkedip) ----
        var lit = new Img(32, 32);
        for (int y = 8; y <= 23; y++)
            for (int x = 10; x <= 21; x++)
            {
                float t = (y - 8) / 15f;
                lit.Set(x, y, Color32.Lerp(C(255, 222, 140), C(226, 140, 58), t));
            }
        Mullions(lit, Clear);
        for (int i = 0; i < 4; i++) lit.Set(12 + i, 12 - i, C(255, 244, 200)); // kilau
        Save(lit, Out + "Window_Lit.png", new Vector2(0.5f, 0.5f));

        // ---- Pintu gedung rusak 64 × 96 (2 × 3 tile): bingkai beton, rolling door bengkok, lorong gelap ----
        var door = new Img(64, 96);
        door.Rect(4, 6, 59, 95, Outline);
        door.Rect(5, 7, 58, 95, FrameHi);
        door.Rect(5, 7, 58, 8, C(96, 90, 110));                     // tepi atas kusen terkena cahaya
        door.Rect(9, 14, 54, 95, Outline);                          // tepi lubang pintu
        for (int y = 15; y <= 95; y++)                              // lorong gelap bergradasi
        {
            var c = Color32.Lerp(C(18, 16, 25), C(6, 5, 10), (y - 15) / 80f);
            door.Rect(10, y, 53, y, c);
        }
        for (int y = 15; y <= 36; y++)                              // rolling door setengah terbuka
            for (int x = 10; x <= 53; x++)
            {
                int edge = 32 + (x * 7 % 5) - (x > 38 ? (x - 38) / 2 : 0); // tepi bawah bengkok
                if (y > edge) continue;
                bool slat = (y - 15) % 4 == 3;
                var c = slat ? C(40, 32, 30) : ((y - 15) % 4 == 0 ? C(96, 80, 70) : C(74, 62, 56));
                if (Hash(x, y) % 13 == 0) c = Rust;
                door.Set(x, y, c);
            }
        for (int x = 10; x <= 53; x++) { int b = 33 + (x * 7 % 5) - (x > 38 ? (x - 38) / 2 : 0); door.Set(x, b, Outline); }
        foreach (var (x, y) in new[] { (12, 92), (13, 92), (14, 93), (44, 93), (45, 92), (46, 93), (30, 94), (31, 94) }) door.Set(x, y, C(60, 56, 70)); // puing di lantai
        door.Rect(18, 9, 19, 12, RustDark); door.Rect(40, 10, 43, 11, RustDark);                                   // noda karat di ambang
        for (int i = 0; i < 6; i++) door.Set(46 + i % 3, 7 + i, Outline);                                              // retak
        Save(door, Out + "Door_Ruined.png", new Vector2(0f, 0f));

        // ---- Lampu dinding 12 × 10, mati dan nyala, plus pendar ----
        Img Lamp(bool on)
        {
            var l = new Img(12, 10);
            l.Rect(0, 1, 2, 2, Outline); l.Rect(2, 1, 4, 1, FrameLo);           // braket
            l.Rect(3, 0, 11, 4, Outline); l.Rect(4, 1, 10, 3, FrameHi);           // kap
            l.Rect(4, 5, 10, 7, Outline);
            l.Rect(5, 5, 9, 6, on ? C(255, 226, 150) : C(44, 42, 54));             // bohlam
            if (on) l.Set(6, 5, C(255, 248, 220));
            return l;
        }
        Save(Lamp(false), Out + "WallLamp_Off.png", new Vector2(0.5f, 0.5f));
        Save(Lamp(true), Out + "WallLamp_On.png", new Vector2(0.5f, 0.5f));
        var glow = new Img(40, 32);
        for (int y = 0; y < 32; y++)
            for (int x = 0; x < 40; x++)
            {
                float dx = (x - 19.5f) / 20f, dy = (y - 6f) / 26f;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Clamp01(1f - d) * (y >= 4 ? 1f : 0.3f);
                a = Mathf.Round(a * 4f) / 4f * 0.16f;                         // pendar bertingkat (pixel art)
                glow.Set(x, y, a <= 0f ? Clear : C(255, 196, 110, (int)(a * 255)));
            }
        Save(glow, Out + "Lamp_Glow.png", new Vector2(0.5f, 0.85f));

        // ---- Duri gantung 64 × n: dua lempeng duri paket env dibalik ke bawah ----
        var sp = Load("Assets/env_ruined_city/props/spr_rc_spikes.png");
        int top = sp.h, bottom = -1;
        for (int y = 0; y < sp.h; y++) for (int x = 0; x < sp.w; x++) if (sp.Get(x, y).a > 128) { top = Mathf.Min(top, y); bottom = Mathf.Max(bottom, y); }
        int sh = bottom - top + 1;
        var hang = new Img(64, sh);
        for (int k = 0; k < 2; k++)
            for (int y = 0; y < sh; y++)
                for (int x = 0; x < 32; x++)
                    hang.Set(k * 32 + x, sh - 1 - y, sp.Get(x, top + y)); // dibalik vertikal: alas di atas, ujung ke bawah
        Save(hang, ObjOut + "Spike_Hanging.png", new Vector2(0.5f, 0f)); // pivot di ujung duri (bawah)
        log.AppendLine($"Duri gantung 64×{sh}");

        AssetDatabase.Refresh();
        foreach (var (p, pivot) in Written)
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
            s.spriteAlignment = (int)SpriteAlignment.Custom;
            s.spritePivot = pivot;
            ti.SetTextureSettings(s);
            ti.SaveAndReimport();
        }
        log.AppendLine("Aset: " + string.Join(", ", Written.ConvertAll(w => Path.GetFileNameWithoutExtension(w.path))));
        return log.ToString();
    }
}
