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

    // Huruf 5 × 7 untuk papan pabrik.
    static readonly System.Collections.Generic.Dictionary<char, string[]> Glyph = new System.Collections.Generic.Dictionary<char, string[]>
    {
        ['A'] = new[] { ".###.", "#...#", "#...#", "#####", "#...#", "#...#", "#...#" },
        ['R'] = new[] { "####.", "#...#", "#...#", "####.", "#.#..", "#..#.", "#...#" },
        ['E'] = new[] { "#####", "#....", "#....", "####.", "#....", "#....", "#####" },
        ['2'] = new[] { ".###.", "#...#", "....#", "..##.", ".#...", "#....", "#####" },
        ['P'] = new[] { "####.", "#...#", "#...#", "####.", "#....", "#....", "#...." },
        ['B'] = new[] { "####.", "#...#", "#...#", "####.", "#...#", "#...#", "####." },
        ['I'] = new[] { "###", ".#.", ".#.", ".#.", ".#.", ".#.", "###" },
        ['K'] = new[] { "#...#", "#..#.", "#.#..", "##...", "#.#..", "#..#.", "#...#" },
        [' '] = new[] { "..", "..", "..", "..", "..", "..", ".." },
    };

    static void Text(Img img, string s, int x, int y, Color32 c)
    {
        foreach (var ch in s)
        {
            var g = Glyph[ch];
            for (int gy = 0; gy < 7; gy++) for (int gx = 0; gx < g[gy].Length; gx++) if (g[gy][gx] == '#') img.Set(x + gx, y + gy, c);
            x += g[0].Length + 1;
        }
    }

    static int TextWidth(string s) { int w = 0; foreach (var ch in s) w += Glyph[ch][0].Length + 1; return w - 1; }

    static Color32 Blend(Color32 a, Color32 b, float t) => Color32.Lerp(a, b, Mathf.Clamp01(t));

    // Pabrik dilihat dari samping, pintu masuk menghadap kiri (arah datang pemain). 288 × 320 px (9 × 10 tile),
    // pivot kiri bawah. Digambar DI DEPAN pemain: saat masuk, pemain tertutup dinding dan gelapnya pintu.
    static void DrawFactory()
    {
        const int Wd = 288, Ht = 320, Ground = 319, WallX = 48, DoorTop = 208, InX0 = 52, InX1 = 140, RoofY = 80;
        var f = new Img(Wd, Ht);
        Color32 steel = C(70, 80, 92), steelHi = C(98, 108, 120), steelLo = C(46, 52, 62), seam = C(30, 34, 42);
        // Dinding seng bergelombang (kanan pintu sampai tanah, dan di atas pintu).
        for (int y = RoofY; y <= Ground; y++)
            for (int x = WallX; x < Wd; x++)
            {
                if (x >= InX0 && x <= InX1 && y >= DoorTop) continue;              // lubang pintu
                int r = x % 6;
                var c = r == 0 ? steelHi : r >= 4 ? steelLo : steel;
                if ((y - RoofY) % 64 == 0) c = seam;                                // sambungan lembaran
                int streak = Hash(x / 6, 3) % 7;                                    // noda karat menetes
                if (streak == 0) c = Blend(c, Rust, 0.55f * Mathf.Clamp01(1f - (y - RoofY) / 140f));
                if (Hash(x, y) % 97 == 0) c = RustDark;
                f.Set(x, y, Blend(c, C(20, 18, 28), 0.25f));                        // sedikit gelap (senja)
            }
        // Atap gergaji dengan kaca di sisi tegak.
        for (int x = WallX; x < Wd; x++)
        {
            int t = (x - WallX) % 60;
            int top = RoofY - t * 22 / 60;
            for (int y = top; y < RoofY; y++) f.Set(x, y, y == top ? C(120, 126, 136) : C(58, 64, 74));
            if (t >= 56) for (int y = RoofY - 22; y < RoofY; y++) f.Set(x, y, (y % 4 == 0) ? C(40, 60, 84) : C(62, 92, 120)); // kaca atap
            f.Set(x, top - 1, Outline);
        }
        // Cerobong dengan pita merah-putih.
        for (int y = 0; y < RoofY; y++)
            for (int x = 230; x <= 256; x++)
            {
                bool band = (y >= 10 && y <= 20) || (y >= 30 && y <= 38);
                Color32 c = band ? ((y / 5) % 2 == 0 ? C(160, 44, 36) : C(206, 200, 192)) : C(84, 70, 64);
                if (x == 230 || x == 256) c = Outline; else if (x <= 233) c = Blend(c, C(255, 255, 255), 0.12f); else if (x >= 253) c = Blend(c, C(0, 0, 0), 0.3f);
                f.Set(x, y, c);
            }
        f.Rect(227, 0, 259, 4, C(30, 30, 36));
        // Jendela atas (sebagian menyala).
        for (int k = 0; k < 4; k++)
        {
            int x0 = 158 + k * 30, y0 = 104;
            f.Rect(x0 - 1, y0 - 1, x0 + 18, y0 + 14, Outline);
            bool lit = k != 2;
            for (int y = y0; y < y0 + 14; y++) for (int x = x0; x < x0 + 18; x++)
                    f.Set(x, y, lit ? Blend(C(255, 210, 120), C(220, 130, 50), (y - y0) / 14f) : C(18, 20, 28));
            f.Rect(x0 + 8, y0, x0 + 9, y0 + 13, Outline);
            if (!lit) { f.Set(x0 + 3, y0 + 2, C(90, 92, 110)); f.Set(x0 + 14, y0 + 10, C(90, 92, 110)); }
        }
        // Papan "AREA 2 / PABRIK".
        f.Rect(150, 136, 226, 178, Outline);
        f.Rect(151, 137, 225, 177, C(36, 34, 44));
        f.Rect(151, 137, 225, 138, C(232, 134, 42));
        Text(f, "AREA 2", 188 - TextWidth("AREA 2") / 2, 145, C(240, 228, 200));
        Text(f, "PABRIK", 188 - TextWidth("PABRIK") / 2, 162, C(232, 134, 42));
        // Pipa mendatar dan menurun.
        for (int x = InX1 + 1; x < Wd; x++) for (int y = 192; y <= 199; y++) f.Set(x, y, y == 192 ? C(140, 120, 100) : y >= 198 ? C(50, 40, 34) : C(104, 86, 70));
        for (int y = 199; y <= Ground; y++) for (int x = 262; x <= 268; x++) f.Set(x, y, x == 262 ? C(140, 120, 100) : x >= 267 ? C(50, 40, 34) : C(104, 86, 70));
        for (int x = InX1 + 10; x < Wd; x += 40) f.Rect(x, 190, x + 3, 201, C(36, 30, 28)); // klem
        // Pita hazard di kaki dinding.
        for (int y = Ground - 8; y <= Ground; y++) for (int x = InX1 + 1; x < Wd; x++) f.Set(x, y, ((x + y) % 8) < 4 ? C(214, 168, 40) : C(22, 19, 26));
        // Lubang pintu: kotak rolling door tergulung di atas, lorong gelap semi tembus dengan cahaya oranye mesin di dalam.
        for (int y = DoorTop - 12; y < DoorTop; y++) for (int x = InX0; x <= InX1; x++) f.Set(x, y, (y % 3 == 0) ? C(40, 44, 52) : C(66, 72, 82));
        for (int x = InX0; x <= InX1; x++) { int b = DoorTop + 2 + (x * 5 % 4); for (int y = DoorTop; y <= b; y++) f.Set(x, y, C(84, 72, 62)); f.Set(x, b + 1, Outline); }
        // Dua lapisan: bagian dalam pabrik yang pekat di BELAKANG pemain (latar kota tidak tembus), dan bayangan di DEPAN
        // pemain yang makin pekat ke dalam, sehingga pemain perlahan tenggelam dalam gelap saat masuk.
        var inner = new Img(Wd, Ht);
        for (int y = DoorTop - 12; y <= Ground; y++)
            for (int x = InX0; x <= InX1; x++)
            {
                float depth = (x - InX0) / (float)(InX1 - InX0);
                var c = Blend(C(30, 28, 38), C(10, 10, 16), depth);                                                      // lorong makin gelap
                if (y > Ground - 6) c = Blend(c, C(44, 40, 46), 0.6f);                                                   // lantai
                if (x > InX1 - 30 && y > 230) c = Blend(c, C(255, 140, 60), 0.4f * (1f - (InX1 - x) / 30f));             // cahaya mesin di dalam
                if (x >= 96 && x <= 120 && y >= 262) { c = C(16, 16, 22); if (y == 270 && x == 112) c = C(80, 255, 120); } // siluet mesin
                if (x >= 70 && x <= 74 && y >= 230) c = C(20, 20, 28);                                                    // tiang di dalam
                inner.Set(x, y, c);
            }
        Save(inner, Out + "Factory_Interior.png", new Vector2(0f, 0f));
        for (int y = DoorTop + 4; y <= Ground; y++)
            for (int x = InX0; x <= InX1; x++)
            {
                if (y <= DoorTop + 2 + (x * 5 % 4) + 1) continue;
                float depth = Mathf.Clamp01((x - InX0 - 6) / (float)(InX1 - InX0 - 6));
                float a = Mathf.Round(Mathf.Pow(depth, 0.8f) * 6f) / 6f * 0.92f;                                          // bertingkat (pixel art)
                if (a > 0f) f.Set(x, y, new Color32(6, 6, 10, (byte)(a * 255)));
            }
        // Kusen pintu (tepi dinding) dan kanopi baja bergaris hazard dengan penyangga miring.
        for (int y = DoorTop - 12; y <= Ground; y++) for (int x = 44; x <= 51; x++) f.Set(x, y, x == 44 ? Outline : x <= 46 ? C(112, 120, 132) : C(76, 84, 96));
        for (int y = 184; y <= 199; y++) for (int x = 0; x <= 100; x++) f.Set(x, y, y == 184 ? C(130, 138, 150) : y >= 196 ? (((x + y) % 8) < 4 ? C(214, 168, 40) : C(22, 19, 26)) : C(82, 90, 102));
        f.Rect(0, 183, 100, 183, Outline); f.Rect(0, 200, 100, 200, Outline);
        for (int i = 0; i < 40; i++) { int x = 8 + i, y = 182 - i; f.Rect(x, y, x + 2, y + 2, C(70, 78, 90)); }       // penyangga
        Save(f, Out + "Factory_Side.png", new Vector2(0f, 0f));

        // Cahaya oranye yang tumpah ke tanah di depan pintu (di belakang pemain).
        var spill = new Img(112, 40);
        for (int y = 0; y < 40; y++) for (int x = 0; x < 112; x++)
            {
                float a = Mathf.Clamp01(x / 112f) * Mathf.Clamp01(y / 40f);
                a = Mathf.Round(a * 4f) / 4f * 0.3f;
                spill.Set(x, y, a <= 0f ? Clear : C(255, 170, 90, (int)(a * 255)));
            }
        Save(spill, Out + "Factory_LightSpill.png", new Vector2(0f, 0f));

        // Kepulan asap 12 × 12 untuk partikel cerobong.
        var puff = new Img(12, 12);
        for (int y = 0; y < 12; y++) for (int x = 0; x < 12; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(5.5f, 5.5f)) / 6f;
                float a = Mathf.Round(Mathf.Clamp01(1f - d) * 3f) / 3f;
                puff.Set(x, y, a <= 0f ? Clear : C(150, 146, 150, (int)(a * 200)));
            }
        Save(puff, Out + "Smoke_Puff.png", new Vector2(0.5f, 0.5f));
    }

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

        // ---- Papan "KELUAR" 30 × 12: hijau menyala dengan panah putih (penanda pintu keluar arena) ----
        var sign = new Img(30, 12);
        sign.Rect(0, 0, 29, 11, Outline);
        sign.Rect(1, 1, 28, 10, C(34, 150, 84));
        sign.Rect(1, 1, 28, 1, C(90, 210, 130));
        string[] arrow = { "....#....", "....##...", "#######..", "########.", "#######..", "....##...", "....#...." };
        for (int y = 0; y < arrow.Length; y++) for (int x = 0; x < arrow[y].Length; x++) if (arrow[y][x] == '#') sign.Set(10 + x, 2 + y, C(236, 255, 236));
        Save(sign, Out + "Sign_Exit.png", new Vector2(0.5f, 0.5f));
        var signGlow = new Img(46, 28);
        for (int y = 0; y < 28; y++) for (int x = 0; x < 46; x++)
            {
                float dx = (x - 22.5f) / 23f, dy = (y - 13.5f) / 14f;
                float a = Mathf.Round(Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy)) * 3f) / 3f * 0.22f;
                signGlow.Set(x, y, a <= 0f ? Clear : C(90, 255, 150, (int)(a * 255)));
            }
        Save(signGlow, Out + "Sign_Glow.png", new Vector2(0.5f, 0.5f));

        DrawFactory();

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
