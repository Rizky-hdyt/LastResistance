using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Level;
using LastResistance.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Ruined City malam hari (GDD 7.3, usulan) dan awal area di kamp pengungsian tepi hutan (LDD S0, usulan):
// latar malam (langit berbintang, bulan, kota gelap dengan jendela menyala), cahaya global redup kebiruan,
// cahaya 2D di setiap sumber cahaya, cahaya sekitar Rex dan kilatan tembakan; S0 berisi pohon, tenda, api unggun,
// lentera, peti, tong, papan "POS PENGUNGSIAN", tanah berumput. Jalankan sebelum BuildRuinedCityReskin (tile rumput).
public static class BuildNightCamp
{
    const string Root = "Assets/_Project";
    const string BgP = Root + "/Art/Environment/RuinedCity/Pixel/BG/";
    const string NightP = Root + "/Art/Environment/RuinedCity/Pixel/Night/";
    const string CampP = Root + "/Art/Environment/RuinedCity/Pixel/Camp/";
    const string ScenePath = Root + "/Scenes/Level1_RuinedCity.unity";

    class Img
    {
        public int w, h; public Color32[] px;
        public Img(int w, int h) { this.w = w; this.h = h; px = new Color32[w * h]; }
        public Color32 Get(int x, int y) => px[y * w + x];
        public void Set(int x, int y, Color32 c) { if (x >= 0 && y >= 0 && x < w && y < h) px[y * w + x] = c; }
        public void Rect(int x0, int y0, int x1, int y1, Color32 c) { for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) Set(x, y, c); }
    }
    static Color32 C(int r, int g, int b, int a = 255) => new Color32((byte)Mathf.Clamp(r, 0, 255), (byte)Mathf.Clamp(g, 0, 255), (byte)Mathf.Clamp(b, 0, 255), (byte)a);
    static readonly Color32 Clear = C(0, 0, 0, 0);
    static int Hash(int a, int b) { unchecked { int h = a * 73856093 ^ b * 19349663; return h & 0x7fffffff; } }

    static Img Load(string path)
    {
        var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false); tex.LoadImage(File.ReadAllBytes(path));
        var raw = tex.GetPixels32(); var img = new Img(tex.width, tex.height);
        for (int y = 0; y < img.h; y++) for (int x = 0; x < img.w; x++) img.px[y * img.w + x] = raw[(img.h - 1 - y) * img.w + x];
        Object.DestroyImmediate(tex); return img;
    }

    static readonly List<(string path, Vector2 pivot)> Written = new List<(string, Vector2)>();
    static void Save(Img img, string path, Vector2 pivot)
    {
        var tex = new Texture2D(img.w, img.h, TextureFormat.RGBA32, false); var raw = new Color32[img.w * img.h];
        for (int y = 0; y < img.h; y++) for (int x = 0; x < img.w; x++) raw[(img.h - 1 - y) * img.w + x] = img.px[y * img.w + x];
        tex.SetPixels32(raw); File.WriteAllBytes(path, tex.EncodeToPNG()); Object.DestroyImmediate(tex);
        Written.Add((path, pivot));
    }

    // ---------- Gambar ----------
    static void NightBackground()
    {
        var sky = Load(BgP + "bg_rc_0_sky.png");
        var n = new Img(sky.w, sky.h);
        var rng = new System.Random(11);
        for (int y = 0; y < n.h; y++)
            for (int x = 0; x < n.w; x++)
            {
                float t = Mathf.Clamp01(y / 300f);
                Color grad = Color.Lerp(new Color(0.02f, 0.03f, 0.08f), new Color(0.13f, 0.11f, 0.22f), t * t);
                Color orig = sky.Get(x, y);
                Color c = Color.Lerp(grad, new Color(orig.r * 0.22f, orig.g * 0.24f, orig.b * 0.42f), 0.35f); // bentuk awan tetap samar
                n.Set(x, y, c);
            }
        for (int i = 0; i < 520; i++)                                                                       // bintang
        {
            int x = rng.Next(n.w), y = rng.Next(230);
            float b = (float)rng.NextDouble();
            var c = b > 0.85f ? C(235, 240, 255) : b > 0.5f ? C(150, 160, 200) : C(90, 96, 130);
            n.Set(x, y, c);
            if (b > 0.97f) { n.Set(x + 1, y, C(120, 130, 170)); n.Set(x - 1, y, C(120, 130, 170)); n.Set(x, y + 1, C(120, 130, 170)); n.Set(x, y - 1, C(120, 130, 170)); }
        }
        var moon = new Vector2(500, 72);                                                                    // bulan dan halonya
        for (int y = 30; y < 115; y++)
            for (int x = 455; x < 545; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), moon);
                if (d < 15f)
                {
                    var c = C(214, 220, 236);
                    if (Vector2.Distance(new Vector2(x, y), moon + new Vector2(-4, -3)) < 3.5f || Vector2.Distance(new Vector2(x, y), moon + new Vector2(5, 4)) < 2.5f) c = C(176, 182, 204);
                    if (x > moon.x + 9) c = C(186, 192, 212);
                    n.Set(x, y, c);
                }
                else if (d < 40f)
                {
                    float a = Mathf.Round((1f - (d - 15f) / 25f) * 3f) / 3f * 0.18f;
                    Color o = n.Get(x, y); n.Set(x, y, Color.Lerp(o, new Color(0.55f, 0.6f, 0.8f), a));
                }
            }
        Save(n, NightP + "bg_rc_0_sky_night.png", new Vector2(0.5f, 0.5f));

        string[] layers = { "bg_rc_1_far", "bg_rc_2_mid", "bg_rc_3_near" };
        float[] dark = { 0.34f, 0.27f, 0.2f };
        for (int l = 0; l < 3; l++)
        {
            var src = Load(BgP + layers[l] + ".png");
            var o = new Img(src.w, src.h);
            for (int y = 0; y < src.h; y++)
                for (int x = 0; x < src.w; x++)
                {
                    var c = src.Get(x, y);
                    if (c.a < 128) continue;
                    bool lamp = c.r > 150 && c.r > c.b + 30;
                    if (lamp && Hash(x / 3, y / 3 + l * 101) % 10 < 6) { o.Set(x, y, C((int)(c.r * 0.95f), (int)(c.g * 0.72f), (int)(c.b * 0.45f))); continue; } // jendela masih menyala
                    float k = dark[l];
                    o.Set(x, y, C((int)(c.r * k * 0.8f), (int)(c.g * k * 0.85f), (int)(c.b * k * 1.25f)));
                }
            Save(o, NightP + layers[l] + "_night.png", new Vector2(0.5f, 0.5f));
        }
    }

    static Img Pine(int w, int h, int seed)
    {
        var p = new Img(w, h);
        int cx = w / 2, trunkTop = h - 14;
        p.Rect(cx - 2, trunkTop, cx + 1, h - 1, C(34, 24, 20)); p.Rect(cx + 1, trunkTop, cx + 1, h - 1, C(22, 16, 14));
        int tiers = 5;
        for (int t = 0; t < tiers; t++)
        {
            int top = t * (trunkTop - 6) / tiers, bottom = top + (trunkTop - 6) / tiers + 14;
            int half = (w / 2 - 2) * (t + 2) / (tiers + 1);
            for (int y = top; y <= Mathf.Min(bottom, trunkTop); y++)
            {
                float k = (y - top) / (float)(bottom - top);
                int hw = Mathf.RoundToInt(half * k) + (Hash(y, seed + t) % 3) - 1;
                for (int x = -hw; x <= hw; x++)
                {
                    Color32 c = x > hw - 2 ? C(46, 70, 64) : (x < -hw / 2 ? C(10, 20, 20) : C(18, 34, 31)); // tepi kanan terkena cahaya bulan
                    if (Hash(x + cx, y * 7 + seed) % 11 == 0) c = C(24, 44, 38);
                    p.Set(cx + x, y, c);
                }
            }
        }
        return p;
    }

    static Img DeadTree(int w, int h)
    {
        var p = new Img(w, h); int cx = w / 2;
        void Line(int x0, int y0, int x1, int y1, int th, Color32 c)
        {
            int steps = Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0));
            for (int i = 0; i <= steps; i++) { int x = x0 + (x1 - x0) * i / Mathf.Max(1, steps), y = y0 + (y1 - y0) * i / Mathf.Max(1, steps); p.Rect(x, y, x + th - 1, y, c); }
        }
        Line(cx - 3, h - 1, cx - 1, 20, 5, C(30, 24, 22)); Line(cx + 1, h - 1, cx + 1, 22, 1, C(52, 44, 40));
        Line(cx - 1, 60, cx - 22, 30, 3, C(30, 24, 22)); Line(cx - 18, 36, cx - 28, 26, 2, C(30, 24, 22));
        Line(cx, 45, cx + 20, 18, 3, C(30, 24, 22)); Line(cx + 14, 26, cx + 24, 22, 2, C(30, 24, 22));
        Line(cx - 1, 30, cx - 8, 8, 2, C(30, 24, 22)); Line(cx + 1, 80, cx + 16, 64, 2, C(30, 24, 22));
        return p;
    }

    static Img Bush(int w, int h, int seed)
    {
        var p = new Img(w, h);
        for (int k = 0; k < 5; k++)
        {
            float cx = w * (0.15f + 0.7f * k / 4f), cy = h * 0.7f, r = h * (0.45f + 0.2f * (Hash(k, seed) % 3) / 2f);
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
                    if (d < r) p.Set(x, y, x > cx + r * 0.4f && y < cy ? C(40, 62, 46) : (Hash(x, y + seed) % 9 == 0 ? C(26, 44, 34) : C(16, 30, 24)));
                }
        }
        return p;
    }

    static Img Tent(int w, int h, Color32 tarp, Color32 tarpDark, bool patch)
    {
        var p = new Img(w, h);
        int cx = w / 2, peak = 4, ground = h - 3;
        for (int y = peak; y <= ground; y++)
        {
            float k = (y - peak) / (float)(ground - peak);
            int hw = Mathf.RoundToInt((w / 2 - 4) * k);
            for (int x = -hw; x <= hw; x++)
            {
                var c = x < 0 ? tarpDark : tarp;
                if (Mathf.Abs(x) >= hw - 1) c = C(tarp.r / 3, tarp.g / 3, tarp.b / 3);
                if ((y + Mathf.Abs(x)) % 9 == 0) c = C(c.r * 9 / 10, c.g * 9 / 10, c.b * 9 / 10);           // lipatan kain
                p.Set(cx + x, y, c);
            }
        }
        for (int y = ground - (ground - peak) / 2; y <= ground; y++) { int hw = (y - (ground - (ground - peak) / 2)) / 3; for (int x = -hw; x <= hw; x++) p.Set(cx + x, y, C(8, 7, 10)); } // pintu tenda
        if (patch) p.Rect(cx + 8, ground - 18, cx + 16, ground - 11, C(120, 96, 60));
        for (int i = 0; i < 6; i++) { p.Set(cx - (w / 2 - 4) - i, ground - 6 + i, C(150, 140, 120)); p.Set(cx + (w / 2 - 4) + i, ground - 6 + i, C(150, 140, 120)); } // tali
        p.Rect(1, ground - 1, 2, ground + 2, C(70, 56, 44)); p.Rect(w - 3, ground - 1, w - 2, ground + 2, C(70, 56, 44)); // pasak
        p.Rect(cx, 0, cx, peak, C(70, 56, 44));
        return p;
    }

    static readonly Dictionary<char, string[]> Glyph = new Dictionary<char, string[]>
    {
        ['P'] = new[] { "###.", "#..#", "#..#", "###.", "#...", "#..." }, ['O'] = new[] { ".##.", "#..#", "#..#", "#..#", "#..#", ".##." },
        ['S'] = new[] { ".###", "#...", ".##.", "...#", "...#", "###." }, ['E'] = new[] { "####", "#...", "###.", "#...", "#...", "####" },
        ['N'] = new[] { "#..#", "##.#", "#.##", "#..#", "#..#", "#..#" }, ['G'] = new[] { ".###", "#...", "#.##", "#..#", "#..#", ".###" },
        ['U'] = new[] { "#..#", "#..#", "#..#", "#..#", "#..#", ".##." }, ['I'] = new[] { "###", ".#.", ".#.", ".#.", ".#.", "###" },
        ['A'] = new[] { ".##.", "#..#", "#..#", "####", "#..#", "#..#" }, [' '] = new[] { "..", "..", "..", "..", "..", ".." },
    };

    static void Text(Img img, string s, int x, int y, Color32 c)
    {
        foreach (var ch in s) { var g = Glyph[ch]; for (int gy = 0; gy < g.Length; gy++) for (int gx = 0; gx < g[gy].Length; gx++) if (g[gy][gx] == '#') img.Set(x + gx, y + gy, c); x += g[0].Length + 1; }
    }
    static int TextW(string s) { int w = 0; foreach (var ch in s) w += Glyph[ch][0].Length + 1; return w - 1; }

    static void CampArt()
    {
        Save(Pine(56, 150, 1), CampP + "Pine_A.png", new Vector2(0.5f, 0f));
        Save(Pine(44, 118, 7), CampP + "Pine_B.png", new Vector2(0.5f, 0f));
        Save(Pine(80, 230, 13), CampP + "Pine_Big.png", new Vector2(0.5f, 0f));
        Save(DeadTree(64, 128), CampP + "DeadTree.png", new Vector2(0.5f, 0f));
        Save(Bush(48, 18, 3), CampP + "Bush.png", new Vector2(0.5f, 0f));
        Save(Tent(96, 66, C(104, 112, 80), C(74, 80, 58), true), CampP + "Tent_A.png", new Vector2(0.5f, 0f));
        Save(Tent(78, 54, C(120, 98, 70), C(86, 70, 50), false), CampP + "Tent_B.png", new Vector2(0.5f, 0f));

        var logs = new Img(32, 12);                                                                           // kayu api unggun
        for (int i = 0; i < 3; i++) for (int x = 2; x < 30; x++) { int y = 6 + i * 2 - (i == 1 ? (x - 16) / 6 : (16 - x) / 6); logs.Rect(x, y, x, y + 2, i == 1 ? C(70, 46, 30) : C(56, 36, 24)); }
        foreach (var (x, y) in new[] { (4, 10), (8, 11), (24, 10), (28, 11), (14, 11), (18, 10) }) logs.Rect(x, y, x + 2, y + 1, C(80, 80, 86)); // batu
        Save(logs, CampP + "Campfire_Logs.png", new Vector2(0.5f, 0f));
        for (int f = 0; f < 4; f++)                                                                           // nyala api 4 bingkai
        {
            var fl = new Img(24, 28);
            for (int y = 0; y < 28; y++)
                for (int x = 0; x < 24; x++)
                {
                    float sway = Mathf.Sin((y * 0.45f) + f * 1.6f) * (28 - y) / 14f;
                    float dx = Mathf.Abs(x - 12 - sway) / (2f + (28 - y) * 0.36f);
                    float hot = 1f - dx - (28 - y) / 34f * (0.6f + 0.15f * ((f + y) % 2));
                    if (hot < 0.05f) continue;
                    fl.Set(x, y, hot > 0.6f ? C(255, 240, 170) : hot > 0.35f ? C(255, 180, 60) : C(220, 80, 30));
                }
            Save(fl, CampP + $"Fire_{f}.png", new Vector2(0.5f, 0f));
        }
        var crate = new Img(32, 30);
        crate.Rect(0, 0, 31, 29, C(30, 22, 16)); crate.Rect(1, 1, 30, 28, C(108, 78, 48));
        for (int y = 1; y < 29; y += 7) crate.Rect(1, y, 30, y, C(70, 50, 32));
        for (int i = 0; i < 28; i++) { crate.Set(2 + i, 2 + i * 26 / 28, C(70, 50, 32)); crate.Set(3 + i, 2 + i * 26 / 28, C(70, 50, 32)); }
        Save(crate, CampP + "Crate.png", new Vector2(0.5f, 0f));
        var barrel = new Img(22, 30);
        for (int y = 0; y < 30; y++) for (int x = 0; x < 22; x++) { float d = Mathf.Abs(x - 10.5f) / 10.5f; if (d > 1f) continue; var c = d > 0.85f ? C(30, 40, 46) : x > 13 ? C(52, 72, 82) : C(70, 96, 108); if (y == 3 || y == 15 || y == 26) c = C(40, 46, 50); barrel.Set(x, y, c); }
        barrel.Rect(4, 8, 7, 11, C(130, 70, 40));
        Save(barrel, CampP + "Barrel.png", new Vector2(0.5f, 0f));
        var lantern = new Img(10, 16);
        lantern.Rect(4, 0, 5, 2, C(40, 40, 46)); lantern.Rect(1, 3, 8, 4, C(50, 50, 58)); lantern.Rect(1, 13, 8, 15, C(50, 50, 58));
        lantern.Rect(1, 5, 1, 12, C(50, 50, 58)); lantern.Rect(8, 5, 8, 12, C(50, 50, 58)); lantern.Rect(2, 5, 7, 12, C(255, 210, 120)); lantern.Rect(4, 7, 5, 10, C(255, 245, 210));
        Save(lantern, CampP + "Lantern.png", new Vector2(0.5f, 0f));

        string s = "POS PENGUNGSIAN";                                                                         // papan kayu
        int sw = TextW(s) + 12;
        var sign = new Img(sw, 44);
        sign.Rect(sw / 2 - 2, 14, sw / 2 + 1, 43, C(58, 40, 28));
        sign.Rect(0, 0, sw - 1, 15, C(28, 20, 14)); sign.Rect(1, 1, sw - 2, 14, C(112, 82, 52));
        sign.Rect(1, 7, sw - 2, 7, C(92, 66, 42));
        Text(sign, s, 6, 4, C(238, 226, 196));
        Save(sign, CampP + "Sign_Pengungsian.png", new Vector2(0.5f, 0f));

        var grass = Load(Root + "/Art/Environment/RuinedCity/Pixel/Tiles/tile_rc_ground_fill.png");          // tanah berumput
        for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++)
            {
                var c = grass.Get(x, y);
                grass.Set(x, y, C((int)(c.r * 0.7f + 22), (int)(c.g * 0.6f + 14), (int)(c.b * 0.45f + 6)));  // tanah kecokelatan
            }
        for (int x = 0; x < 32; x++)
        {
            int blade = 2 + Hash(x, 5) % 4;
            for (int y = 0; y < blade + 3; y++) grass.Set(x, y, y < blade ? (Hash(x, y) % 3 == 0 ? C(70, 104, 52) : C(46, 80, 40)) : C(36, 60, 32));
        }
        Save(grass, CampP + "tile_grass_top.png", new Vector2(0.5f, 0.5f));
    }

    // ---------- Scene ----------
    static Material unlit;
    static SpriteRenderer Deco(Transform parent, string name, string sprite, Vector3 pos, int order, Color color, bool flip = false)
    {
        var go = new GameObject(name); go.transform.SetParent(parent, false); go.transform.position = pos;
        var sr = go.AddComponent<SpriteRenderer>(); sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(CampP + sprite + ".png");
        sr.sortingOrder = order; sr.color = color; sr.flipX = flip; return sr;
    }

    static Light2D AddLight(Transform parent, string name, Vector3 pos, float radius, float intensity, Color color, float inner = 0.3f)
    {
        var old = parent.Find(name); if (old != null) Object.DestroyImmediate(old.gameObject);
        var go = new GameObject(name); go.transform.SetParent(parent, false); go.transform.position = pos;
        var l = go.AddComponent<Light2D>();
        l.lightType = Light2D.LightType.Point;
        l.pointLightOuterRadius = radius; l.pointLightInnerRadius = inner;
        l.intensity = intensity; l.color = color; l.falloffIntensity = 0.65f;
        return l;
    }

    static void AddFlickerLight(LightFlicker f, Behaviour light)
    {
        var so = new SerializedObject(f); var arr = so.FindProperty("lightComponents");
        arr.arraySize = 1; arr.GetArrayElementAtIndex(0).objectReferenceValue = light; so.ApplyModifiedPropertiesWithoutUndo();
    }

    public static string Run()
    {
        var log = new StringBuilder();
        Written.Clear();
        Directory.CreateDirectory(NightP); Directory.CreateDirectory(CampP);
        NightBackground();
        CampArt();
        AssetDatabase.Refresh();
        foreach (var (p, pivot) in Written)
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(p);
            ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single; ti.spritePixelsPerUnit = 32;
            ti.filterMode = FilterMode.Point; ti.textureCompression = TextureImporterCompression.Uncompressed; ti.mipmapEnabled = false;
            ti.wrapMode = p.Contains("tile_") ? TextureWrapMode.Clamp : TextureWrapMode.Clamp;
            var s = new TextureImporterSettings(); ti.ReadTextureSettings(s);
            s.spriteMeshType = SpriteMeshType.FullRect; s.spriteAlignment = (int)SpriteAlignment.Custom; s.spritePivot = pivot;
            ti.SetTextureSettings(s); ti.SaveAndReimport();
        }
        log.AppendLine($"Gambar: {Written.Count} (latar malam, pohon, tenda, api unggun 4 bingkai, peti, tong, lentera, papan, tile rumput)");

        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var mg = AssetDatabase.FindAssets("Sprite-Unlit-Default t:Material").FirstOrDefault();
        unlit = mg != null ? AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(mg)) : null;

        // Latar malam (unlit: warna persis seperti digambar, tidak ikut redup cahaya global).
        string[] layers = { "bg_rc_1_far", "bg_rc_2_mid", "bg_rc_3_near" };
        for (int l = 0; l < 3; l++)
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(NightP + layers[l] + "_night.png");
            foreach (var sr in GameObject.Find($"Background/BG_Layer_{l + 1}").GetComponentsInChildren<SpriteRenderer>()) { sr.sprite = sp; if (unlit) sr.sharedMaterial = unlit; }
        }
        var sky = Camera.main.transform.Find("BG_Sky").GetComponent<SpriteRenderer>();
        sky.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(NightP + "bg_rc_0_sky_night.png"); if (unlit) sky.sharedMaterial = unlit;
        var fill = GameObject.Find("Background/BG_FillBawah"); if (fill != null) fill.GetComponent<SpriteRenderer>().color = new Color(0.02f, 0.02f, 0.05f);
        Camera.main.backgroundColor = new Color(0.02f, 0.03f, 0.07f);

        // Cahaya global malam: redup kebiruan (cahaya bulan).
        var global = Object.FindObjectsByType<Light2D>(FindObjectsInactive.Exclude).First(g => g.lightType == Light2D.LightType.Global);
        global.intensity = 0.42f; global.color = new Color(0.62f, 0.7f, 1f);

        // ---- Kamp pengungsian di tepi hutan (S0) ----
        var s0 = GameObject.Find("Level/S0_Start").transform;
        var oldCamp = s0.Find("Kamp"); if (oldCamp != null) Object.DestroyImmediate(oldCamp.gameObject);
        var camp = new GameObject("Kamp").transform; camp.SetParent(s0, false);
        var farTint = new Color(0.55f, 0.6f, 0.72f);
        float[] farX = { -2f, 0.4f, 2.6f, 5.1f, 7.9f, 10.2f, 12.8f, 15.6f, 17.9f, 20.6f, 23.1f, 25.8f, 28.6f, 31.2f };
        for (int i = 0; i < farX.Length; i++) Deco(camp, $"PohonJauh_{i}", i % 3 == 1 ? "Pine_B" : "Pine_A", new Vector3(farX[i], -0.1f, 0f), -7, farTint, i % 2 == 0);
        Deco(camp, "PohonMati", "DeadTree", new Vector3(33.5f, -0.1f, 0f), -6, farTint);
        Deco(camp, "PohonMati_2", "DeadTree", new Vector3(36.8f, -0.1f, 0f), -6, farTint, true);
        foreach (var (x, n) in new[] { (11.6f, "Pine_A"), (26.6f, "Pine_B"), (29.4f, "Pine_A") }) Deco(camp, $"PohonDekat_{x}", n, new Vector3(x, -0.05f, 0f), -3, Color.white);
        Deco(camp, "PohonDepan", "Pine_Big", new Vector3(-1.2f, -0.2f, 0f), 15, new Color(0.45f, 0.5f, 0.6f)); // menutupi tembok kiri
        Deco(camp, "Tenda_1", "Tent_A", new Vector3(1.4f, 0f, 0f), -1, Color.white);
        Deco(camp, "Tenda_2", "Tent_B", new Vector3(4.9f, 0f, 0f), -1, Color.white);
        Deco(camp, "Tenda_3", "Tent_A", new Vector3(14.8f, 0f, 0f), -1, Color.white, true);
        var logs = Deco(camp, "ApiUnggun", "Campfire_Logs", new Vector3(7.6f, 0f, 0f), 0, Color.white);
        var flame = Deco(logs.transform, "Api", "Fire_0", new Vector3(7.6f, 0.12f, 0f), 1, Color.white);
        var fireLight = AddLight(logs.transform, "Cahaya", new Vector3(7.6f, 0.8f, 0f), 7.5f, 1.8f, new Color(1f, 0.6f, 0.28f), 0.8f);
        var ff = logs.gameObject.AddComponent<FireFlicker>();
        var fso = new SerializedObject(ff);
        fso.FindProperty("flame").objectReferenceValue = flame;
        var fr = fso.FindProperty("frames"); fr.arraySize = 4;
        for (int i = 0; i < 4; i++) fr.GetArrayElementAtIndex(i).objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>(CampP + $"Fire_{i}.png");
        fso.FindProperty("fireLight").objectReferenceValue = fireLight;
        fso.ApplyModifiedPropertiesWithoutUndo();
        Deco(camp, "Peti_1", "Crate", new Vector3(22.4f, 0f, 0f), -1, Color.white);
        Deco(camp, "Peti_2", "Crate", new Vector3(23.4f, 0f, 0f), -1, new Color(0.85f, 0.85f, 0.85f));
        Deco(camp, "Peti_3", "Crate", new Vector3(22.9f, 0.94f, 0f), -1, Color.white);
        Deco(camp, "Tong", "Barrel", new Vector3(24.5f, 0f, 0f), -1, Color.white);
        Deco(camp, "Lentera", "Lantern", new Vector3(22.9f, 1.88f, 0f), 0, Color.white);
        AddLight(camp, "CahayaLentera", new Vector3(22.9f, 2.1f, 0f), 4f, 0.9f, new Color(1f, 0.82f, 0.5f));
        Deco(camp, "PapanPengungsian", "Sign_Pengungsian", new Vector3(27.6f, 0f, 0f), -1, Color.white);
        foreach (var x in new[] { 8.9f, 17.6f, 26.2f, 31.5f }) Deco(camp, $"Semak_{x}", "Bush", new Vector3(x, -0.08f, 0f), 12, Color.white, x > 20f);
        log.AppendLine("Kamp S0: 14 pohon jauh, 3 pohon dekat, 2 pohon mati, pohon depan, 3 tenda, api unggun, lentera, peti, tong, papan, 4 semak");

        // ---- Cahaya 2D sumber cahaya level ----
        int nLights = 0;
        var bangunan = GameObject.Find("Level/Bangunan").transform;
        foreach (Transform t in bangunan)
        {
            if (t.name.StartsWith("Jendela_"))
            {
                var l = AddLight(t, "Cahaya", t.position, 2.8f, 1.15f, new Color(1f, 0.72f, 0.42f));
                var f = t.GetComponent<LightFlicker>(); if (f != null) AddFlickerLight(f, l); nLights++;
            }
            else if (t.name.StartsWith("LampuDinding_") || t.name == "Pabrik_LampuKanopi")
            {
                var l = AddLight(t, "Cahaya", t.position + new Vector3(0f, -0.2f, 0f), 4.5f, 1.4f, new Color(1f, 0.78f, 0.5f));
                var f = t.GetComponent<LightFlicker>(); if (f != null) AddFlickerLight(f, l); nLights++;
            }
            else if (t.name == "Pabrik_CahayaPintu") { AddLight(t, "Cahaya", new Vector3(305.8f, 1.3f, 0f), 4f, 1.1f, new Color(1f, 0.58f, 0.28f), 0.8f); nLights++; }
        }
        var lamp = GameObject.Find("Level/S4_PetunjukSecret/Lampu_Petunjuk");
        if (lamp != null) { var sr = lamp.GetComponent<SpriteRenderer>(); AddLight(lamp.transform, "Cahaya", new Vector3(lamp.transform.position.x, sr.bounds.max.y - 0.3f, 0f), 5.5f, 1.15f, new Color(1f, 0.86f, 0.55f), 0.5f); nLights++; }
        log.AppendLine($"Cahaya 2D: {nLights} sumber di gedung/lampu + api unggun + lentera. Cahaya global {global.intensity} kebiruan");

        // Sprite yang memancarkan cahaya tidak ikut diredupkan (unlit): pendar, bohlam nyala, kaca jendela menyala,
        // cahaya pintu pabrik, papan, api, lentera.
        int emissive = 0;
        if (unlit != null)
        {
            foreach (var sr in bangunan.GetComponentsInChildren<SpriteRenderer>(true))
                if (sr.name == "Pendar" || sr.name == "Nyala" || sr.name.StartsWith("Jendela_") || sr.name == "Pabrik_CahayaPintu")
                {
                    sr.sharedMaterial = unlit; emissive++;
                    if (sr.name == "Pabrik_CahayaPintu") sr.color = new Color(1f, 1f, 1f, 0.35f);   // tipis: cahaya 2D yang menerangi
                    if (sr.name == "Pendar") sr.color = new Color(1f, 1f, 1f, 0.5f);
                }
            foreach (var n in new[] { "Api", "Lentera" })
                foreach (var sr in camp.GetComponentsInChildren<SpriteRenderer>(true)) if (sr.name == n) { sr.sharedMaterial = unlit; emissive++; }
        }
        log.AppendLine($"Sprite bercahaya (unlit): {emissive}");

        // ---- Rex: cahaya sekitar (agar terbaca di malam hari) dan kilatan tembakan ----
        var prefabPath = Root + "/Prefabs/Player_Rex.prefab";
        var pr = PrefabUtility.LoadPrefabContents(prefabPath);
        AddLight(pr.transform, "CahayaSekitar", pr.transform.position + new Vector3(0f, 0.3f, 0f), 4.2f, 0.55f, new Color(1f, 0.93f, 0.82f), 0.8f);
        var muzzle = pr.transform.Find("AimPivot/Muzzle");
        var ml = AddLight(muzzle, "CahayaKilatan", muzzle.position, 3f, 1.6f, new Color(1f, 0.82f, 0.45f), 0.2f);
        ml.enabled = false;
        var gso = new SerializedObject(pr.GetComponent<PlayerGun>()); gso.FindProperty("muzzleLight").objectReferenceValue = ml; gso.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.SaveAsPrefabAsset(pr, prefabPath);
        PrefabUtility.UnloadPrefabContents(pr);
        log.AppendLine("Rex: cahaya sekitar (radius 4,2) dan kilatan tembakan");

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        return log.ToString();
    }
}
