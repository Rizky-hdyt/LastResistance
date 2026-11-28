using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Core;
using LastResistance.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Cutscene pembuka (GDD Story Synopsis, 4 panel, usulan) versi berlapis: setiap panel terdiri dari lapisan pixel art
// (parallax) dan elemen bergerak (CutsceneMotion): ledakan CORE berdenyut + gelombang kejut, lampu kamp padam dan
// monster berjalan, radio dengan jarum bergetar dan gelombang suara, Rex berjalan menuju kota malam. Kamera halus,
// bilah sinematik, narasi (BuildOpeningAudio), kartu judul di akhir. Naskah: AgentScripts/_naskah_opening.json.
public static class BuildOpening
{
    const string Root = "Assets/_Project";
    const string Out = Root + "/Art/Cutscenes/Opening/Layers/";
    const string ScenePath = Root + "/Scenes/Cutscene_Opening.unity";
    const string BgP = Root + "/Art/Environment/RuinedCity/Pixel/BG/";
    const string NightP = Root + "/Art/Environment/RuinedCity/Pixel/Night/";
    const int W = 800, H = 360;

    class Img
    {
        public int w, h; public Color32[] px;
        public Img(int w, int h) { this.w = w; this.h = h; px = new Color32[w * h]; }
        public Color32 Get(int x, int y) => px[y * w + x];
        public void Set(int x, int y, Color32 c) { if (x >= 0 && y >= 0 && x < w && y < h) px[y * w + x] = c; }
        public void Rect(int x0, int y0, int x1, int y1, Color32 c) { for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) Set(x, y, c); }
    }
    static Color32 C(int r, int g, int b, int a = 255) => new Color32((byte)Mathf.Clamp(r, 0, 255), (byte)Mathf.Clamp(g, 0, 255), (byte)Mathf.Clamp(b, 0, 255), (byte)Mathf.Clamp(a, 0, 255));
    static Color Mul(Color c, float r, float g, float b) => new Color(c.r * r, c.g * g, c.b * b, 1f);

    static Img Load(string path)
    {
        var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false); tex.LoadImage(File.ReadAllBytes(path));
        var raw = tex.GetPixels32(); var img = new Img(tex.width, tex.height);
        for (int y = 0; y < img.h; y++) for (int x = 0; x < img.w; x++) img.px[y * img.w + x] = raw[(img.h - 1 - y) * img.w + x];
        Object.DestroyImmediate(tex); return img;
    }

    static readonly List<string> Written = new List<string>();
    static string Save(Img img, string name)
    {
        var tex = new Texture2D(img.w, img.h, TextureFormat.RGBA32, false); var raw = new Color32[img.w * img.h];
        for (int y = 0; y < img.h; y++) for (int x = 0; x < img.w; x++) raw[(img.h - 1 - y) * img.w + x] = img.px[y * img.w + x];
        tex.SetPixels32(raw); string p = Out + name + ".png"; File.WriteAllBytes(p, tex.EncodeToPNG()); Object.DestroyImmediate(tex);
        Written.Add(p); return p;
    }

    // Lapisan 640 lebar diulang ke W, tiap piksel diwarnai.
    static Img Tile(Img src, System.Func<Color, int, int, Color> tint)
    {
        var o = new Img(W, H);
        for (int y = 0; y < H && y < src.h; y++) for (int x = 0; x < W; x++) { var c = src.Get(x % src.w, y); if (c.a < 128) continue; o.Set(x, y, tint(c, x, y)); }
        return o;
    }

    // Siluet sprite (dibalik/diperbesar), tepi menghadap cahaya diberi garis terang, mata merah opsional.
    static Img Silhouette(Img spr, int scale, bool flip, Color32 body, Color32? rim, int rimDir, bool eyes)
    {
        int bx0 = spr.w, bx1 = -1, by0 = spr.h, by1 = -1;
        for (int y = 0; y < spr.h; y++) for (int x = 0; x < spr.w; x++) if (spr.Get(x, y).a > 128) { bx0 = Mathf.Min(bx0, x); bx1 = Mathf.Max(bx1, x); by0 = Mathf.Min(by0, y); by1 = Mathf.Max(by1, y); }
        var o = new Img(spr.w * scale, spr.h * scale);
        bool Solid(int x, int y) => x >= bx0 && x <= bx1 && y >= by0 && y <= by1 && spr.Get(flip ? bx1 - (x - bx0) : x, y).a > 128;
        for (int y = by0; y <= by1; y++) for (int x = bx0; x <= bx1; x++)
            {
                if (!Solid(x, y)) continue;
                var c = rim.HasValue && !Solid(x + rimDir, y) ? rim.Value : body;
                for (int sy = 0; sy < scale; sy++) for (int sx = 0; sx < scale; sx++) o.Set(x * scale + sx, y * scale + sy, c);
            }
        if (eyes)
        {
            int ey = by0 + (by1 - by0 + 1) / 9;
            for (int x = bx0; x <= bx1; x++) if (Solid(x, ey)) { int ex = x + 2; for (int sy = 0; sy < scale; sy++) for (int sx = 0; sx < scale * 2; sx++) o.Set(ex * scale + sx, ey * scale + sy, C(255, 40, 30)); break; }
        }
        return o;
    }

    // Sprite asli diwarnai malam (gelap kebiruan), tepi kanan dan atas terkena cahaya bulan.
    static Img Moonlit(Img spr)
    {
        var o = new Img(spr.w, spr.h);
        bool Solid(int x, int y) => x >= 0 && y >= 0 && x < spr.w && y < spr.h && spr.Get(x, y).a > 128;
        for (int y = 0; y < spr.h; y++) for (int x = 0; x < spr.w; x++)
            {
                if (!Solid(x, y)) continue;
                Color c = spr.Get(x, y);
                bool rim = !Solid(x + 1, y) || !Solid(x, y - 1);
                o.Set(x, y, rim ? (Color32)new Color(0.42f + c.r * 0.3f, 0.47f + c.g * 0.3f, 0.65f + c.b * 0.3f, 1f) : (Color32)Mul(c, 0.34f, 0.38f, 0.56f));
            }
        return o;
    }

    static Img Radial(int size, Color32 col, float maxA, int steps)
    {
        var o = new Img(size, size); float r = size / 2f;
        for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r)) / r;
                float a = Mathf.Round(Mathf.Clamp01(1f - d) * steps) / steps * maxA;
                if (a > 0f) o.Set(x, y, C(col.r, col.g, col.b, (int)(a * 255)));
            }
        return o;
    }

    static Img Ring(int size, Color32 col, int thick)
    {
        var o = new Img(size, size); float r = size / 2f - 1;
        for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(size / 2f, size / 2f));
                if (Mathf.Abs(d - r + thick) < thick) o.Set(x, y, col);
            }
        return o;
    }

    // ---------- Panel ----------
    static void Panel1(Img sky, Img far, Img mid, Img near)
    {
        Vector2 core = new Vector2(500, 170);
        Save(Tile(sky, (c, x, y) => Mul(c, 0.3f, 0.34f, 0.6f)), "P1_Sky");
        Color CityLit(Color c, int x, int y, float dark)
        {
            float k = Mathf.Clamp01(1f - Vector2.Distance(new Vector2(x, y), core) / 340f);
            var b = Mul(c, 0.26f * dark, 0.28f * dark, 0.48f * dark);
            return new Color(Mathf.Min(1, b.r + 0.08f * k), Mathf.Min(1, b.g + 0.22f * k), Mathf.Min(1, b.b + 0.42f * k), 1f);
        }
        Save(Tile(far, (c, x, y) => CityLit(c, x, y, 1.2f)), "P1_Far");
        Save(Tile(mid, (c, x, y) => CityLit(c, x, y, 0.9f)), "P1_Mid");
        Save(Tile(near, (c, x, y) => CityLit(c, x, y, 0.6f)), "P1_Near");
        Save(Radial(520, C(90, 160, 255), 0.55f, 6), "P1_Glow");
        var rays = new Img(520, 520);
        for (int y = 0; y < 520; y++) for (int x = 0; x < 520; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(260, 260)); if (d < 30 || d > 255) continue;
                float ang = Mathf.Atan2(y - 260, x - 260) * Mathf.Rad2Deg;
                if (Mathf.Abs(Mathf.DeltaAngle(ang, Mathf.Round(ang / 30f) * 30f)) < 0.8f) rays.Set(x, y, C(220, 240, 255, (int)(110 * (1f - d / 255f))));
            }
        Save(rays, "P1_Rays");
        Save(Ring(200, C(220, 240, 255, 200), 2), "P1_Ring");
        var orb = new Img(56, 56);
        for (int y = 0; y < 56; y++) for (int x = 0; x < 56; x++) { float d = Vector2.Distance(new Vector2(x, y), new Vector2(28, 28)); if (d < 26) orb.Set(x, y, d < 14 ? C(236, 246, 255) : (Color32)Color.Lerp(new Color(0.86f, 0.95f, 1f), new Color(0.35f, 0.65f, 1f), (d - 14) / 12f)); }
        Save(orb, "P1_Core");
    }

    static void Panel2(Img night, Img far, Img fence)
    {
        Save(Tile(night, (c, x, y) => c), "P2_Sky");
        Save(Tile(far, (c, x, y) => Mul(c, 0.55f, 0.55f, 0.65f)), "P2_Far");
        var camp = new Img(W, H);
        camp.Rect(0, 296, W - 1, H - 1, C(18, 16, 24));
        for (int x = 0; x < W; x += 7) camp.Set(x + (x * 13 % 5), 300 + (x * 7 % 40), C(34, 30, 42));
        for (int k = 0; k < 7; k++) for (int y = 0; y < fence.h; y++) for (int x = 0; x < fence.w; x++) { var c = fence.Get(x, y); if (c.a > 128) camp.Set(k * 64 + x - 10, 300 - fence.h + y, (Color32)Mul(c, 0.4f, 0.38f, 0.5f)); }
        void Tent(int cx, int baseY, int half, int hgt)
        {
            for (int y = 0; y < hgt; y++) { int hw = half * y / hgt; for (int x = -hw; x <= hw; x++) camp.Set(cx + x, baseY - hgt + y, Mathf.Abs(x) >= hw - 1 ? C(70, 62, 66) : (x < 0 ? C(48, 42, 50) : C(38, 34, 42))); }
            for (int y = 0; y < hgt / 2; y++) for (int x = -y / 3; x <= y / 3; x++) camp.Set(cx + x, baseY - hgt / 2 + y, C(10, 8, 12));
        }
        Tent(140, 300, 50, 64); Tent(260, 300, 38, 48); Tent(350, 300, 30, 38);
        camp.Rect(418, 180, 420, 300, C(30, 28, 38)); camp.Rect(412, 176, 430, 180, C(30, 28, 38)); camp.Rect(424, 181, 430, 184, C(255, 220, 150));
        Save(camp, "P2_Camp");
        Save(Radial(120, C(255, 200, 120), 0.45f, 4), "P2_LampGlow");
    }

    static void Panel3()
    {
        var room = new Img(W, H);
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) room.Set(x, y, (Color32)Color.Lerp(new Color(0.11f, 0.09f, 0.14f), new Color(0.05f, 0.04f, 0.07f), y / (float)H));
        for (int y = 262; y < H; y++) for (int x = 0; x < W; x++) room.Set(x, y, (y - 262) % 18 == 0 ? C(30, 20, 16) : (y == 262 ? C(96, 68, 50) : C(60, 42, 32)));
        int rx = 290, ry = 128, rw = 280, rh = 140;
        room.Rect(rx - 2, ry - 2, rx + rw + 1, ry + rh + 1, C(14, 12, 16));
        room.Rect(rx, ry, rx + rw - 1, ry + rh - 1, C(70, 74, 58));
        room.Rect(rx, ry, rx + rw - 1, ry + 2, C(104, 108, 86)); room.Rect(rx, ry + rh - 3, rx + rw - 1, ry + rh - 1, C(44, 46, 36));
        for (int y = ry + 22; y < ry + 118; y += 6) for (int x = rx + 18; x < rx + 118; x += 6) room.Rect(x, y, x + 2, y + 2, C(26, 26, 22));
        room.Rect(rx + 140, ry + 22, rx + 262, ry + 64, C(14, 12, 16));
        for (int y = ry + 24; y <= ry + 62; y++) for (int x = rx + 142; x <= rx + 260; x++) room.Set(x, y, (Color32)Color.Lerp(new Color(1f, 0.78f, 0.36f), new Color(0.85f, 0.5f, 0.18f), (y - ry - 24) / 38f));
        for (int x = rx + 148; x < rx + 258; x += 10) room.Rect(x, ry + 26, x, ry + (x / 10 % 2 == 0 ? 36 : 32), C(70, 40, 18));
        void Knob(int cx, int cy, int r) { for (int y = -r; y <= r; y++) for (int x = -r; x <= r; x++) { float d = Mathf.Sqrt(x * x + y * y); if (d <= r) room.Set(cx + x, cy + y, d > r - 1.5f ? C(14, 12, 16) : (y < -r / 3 ? C(120, 116, 104) : C(80, 78, 70))); } room.Rect(cx - 1, cy - r + 2, cx, cy - 2, C(20, 18, 16)); }
        Knob(rx + 170, ry + 100, 14); Knob(rx + 230, ry + 100, 14);
        for (int i = 0; i < 150; i++) { int x = rx + rw - 20 + i * 3 / 5, y = ry - i; room.Set(x, y, C(150, 150, 140)); room.Set(x + 1, y, C(60, 60, 56)); }
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(rx + 200, ry + 44));
                bool outside = y > ry + rh || x > rx + rw || y < ry || x < rx;
                if (d < 240 && outside) { Color o = room.Get(x, y); float k = Mathf.Round((1f - d / 240f) * 4f) / 4f * 0.12f; room.Set(x, y, new Color(Mathf.Min(1, o.r + k), Mathf.Min(1, o.g + k * 0.6f), Mathf.Min(1, o.b + k * 0.25f), 1f)); }
            }
        Save(room, "P3_Room");
        Save(Radial(160, C(255, 170, 70), 0.35f, 4), "P3_DialGlow");
        var needle = new Img(2, 38); needle.Rect(0, 0, 1, 37, C(210, 34, 26)); Save(needle, "P3_Needle");
        var led = new Img(5, 5); led.Rect(0, 0, 4, 4, C(255, 60, 40)); Save(led, "P3_Led");
        var wave = new Img(120, 120);
        for (int a = -55; a <= 55; a++) { float rad = (180 + a) * Mathf.Deg2Rad; for (int th = 0; th < 2; th++) wave.Set(Mathf.RoundToInt(60 + Mathf.Cos(rad) * (56 - th)), Mathf.RoundToInt(60 + Mathf.Sin(rad) * (56 - th)), C(150, 210, 255, th == 0 ? 220 : 120)); }
        Save(wave, "P3_Wave");
        var dust = new Img(2, 2); dust.Rect(0, 0, 1, 1, C(220, 200, 170, 150)); Save(dust, "P3_Dust");
    }

    static void Panel4(Img night, Img far, Img mid, Img near)
    {
        Save(Tile(night, (c, x, y) => c), "P4_Sky");
        Save(Tile(far, (c, x, y) => c), "P4_Far");
        Save(Tile(mid, (c, x, y) => c), "P4_Mid");
        Save(Tile(near, (c, x, y) => c), "P4_Near");
        var road = new Img(W * 2, 60);
        road.Rect(0, 0, W * 2 - 1, 59, C(22, 20, 30));
        road.Rect(0, 0, W * 2 - 1, 1, C(44, 40, 52));
        for (int x = 0; x < W * 2; x += 40) road.Rect(x, 26, x + 18, 27, C(64, 60, 58));
        Save(road, "P4_Road");
    }

    // ---------- Scene ----------
    static Sprite S(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(Out + name + ".png");

    class Motion
    {
        public float follow, pulseScale, pulseAlpha, pulseSpeed = 1f, rotate, ring, ringStart = 0.2f, ringEnd = 2f, ringDelay, fps = 8f, jitter, blink, dieAt;
        public Vector2 velocity; public Sprite[] frames; public Color color = Color.white;
        public void Apply(CutsceneMotion c)
        {
            c.follow = follow; c.velocity = velocity; c.pulseScale = pulseScale; c.pulseAlpha = pulseAlpha; c.pulseSpeed = pulseSpeed;
            c.rotateSpeed = rotate; c.ringPeriod = ring; c.ringStartScale = ringStart; c.ringEndScale = ringEnd; c.ringDelay = ringDelay;
            c.frames = frames; c.fps = fps; c.jitter = jitter; c.blinkPeriod = blink; c.dieAt = dieAt;
            c.GetComponent<SpriteRenderer>().color = color;
        }
    }

    static SpriteRenderer Layer(Transform parent, string name, Vector2 offset, int order, Motion m)
    {
        var go = new GameObject(name); go.transform.SetParent(parent, false); go.transform.localPosition = offset;
        var sr = go.AddComponent<SpriteRenderer>(); sr.sprite = S(name.Split('#')[0]); sr.sortingOrder = order;
        m.Apply(go.AddComponent<CutsceneMotion>());
        return sr;
    }

    // Pixel (px, py) gambar 800×360 → posisi lokal (tile) relatif tengah gambar.
    static Vector2 P(float px, float py) => new Vector2((px - W / 2f) / 32f, (H / 2f - py) / 32f);

    class Line { public string id; public string text; public bool radio; public int[] pauses; }
    class Script { public Line[] lines; }

    public static string Run()
    {
        var log = new StringBuilder();
        Written.Clear();
        Directory.CreateDirectory(Out);
        var sky = Load(BgP + "bg_rc_0_sky.png"); var far = Load(BgP + "bg_rc_1_far.png"); var mid = Load(BgP + "bg_rc_2_mid.png"); var near = Load(BgP + "bg_rc_3_near.png");
        var nSky = Load(NightP + "bg_rc_0_sky_night.png"); var nFar = Load(NightP + "bg_rc_1_far_night.png"); var nMid = Load(NightP + "bg_rc_2_mid_night.png"); var nNear = Load(NightP + "bg_rc_3_near_night.png");
        var fence = Load("Assets/env_ruined_city/props/prop_rc_fence.png");
        Panel1(sky, far, mid, near);
        Panel2(nSky, nFar, fence);
        Panel3();
        Panel4(nSky, nFar, nMid, nNear);
        // Bingkai siluet: Mutant berjalan (menghadap kiri, mata merah) dan Rex berlari (tepi terkena cahaya bulan).
        for (int i = 0; i < 6; i++)
        {
            var m = Load($"{Root}/Art/Enemies/Mutant/Prototype72/Mutant_Walk_{i}.png");
            Save(Silhouette(m, 2, true, C(8, 6, 10), C(60, 40, 52), -1, true), $"P2_Mutant2x_{i}");
            Save(Silhouette(m, 1, true, C(8, 6, 10), C(60, 40, 52), -1, true), $"P2_Mutant1x_{i}");
        }
        for (int i = 0; i < 8; i++) Save(Moonlit(Load($"{Root}/Art/Characters/Rex/Pixel/Rex_Run_{i}.png")), $"P4_Rex_{i}");
        AssetDatabase.Refresh();
        foreach (var p in Written)
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(p);
            ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single; ti.spritePixelsPerUnit = 32;
            ti.filterMode = FilterMode.Point; ti.textureCompression = TextureImporterCompression.Uncompressed; ti.mipmapEnabled = false; ti.wrapMode = TextureWrapMode.Clamp;
            var s = new TextureImporterSettings(); ti.ReadTextureSettings(s);
            s.spriteMeshType = SpriteMeshType.FullRect; s.spriteAlignment = (int)(p.Contains("Mutant") || p.Contains("P4_Rex") ? SpriteAlignment.BottomCenter : SpriteAlignment.Center);
            ti.SetTextureSettings(s); ti.SaveAndReimport();
        }
        log.AppendLine($"Lapisan dan bingkai: {Written.Count}");
        BuildScene(log);
        return log.ToString();
    }

    static readonly (string amb, float vol)[] PanelAmb = { ("amb_opening_drone_loop", 0.55f), ("amb_opening_wind_loop", 0.45f), ("amb_opening_radio_loop", 0.4f), ("amb_opening_wind_loop", 0.35f) };

    static void BuildScene(StringBuilder log)
    {
        var script = Newtonsoft.Json.JsonConvert.DeserializeObject<Script>(File.ReadAllText("AgentScripts/_naskah_opening.json"));
        AssetDatabase.DeleteAsset(ScenePath);
        AssetDatabase.CopyAsset("Assets/Settings/Scenes/URP2DSceneTemplate.unity", ScenePath);
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        // Aset dimuat setelah OpenScene (OpenScene membuang aset yang belum dirujuk).
        var camGo = scene.GetRootGameObjects().First(g => g.GetComponent<Camera>() != null);
        var cam = camGo.GetComponent<Camera>();
        cam.orthographic = true; cam.orthographicSize = 5.625f; cam.backgroundColor = Color.black; cam.clearFlags = CameraClearFlags.SolidColor;
        foreach (var ppc in camGo.GetComponents<MonoBehaviour>().Where(b => b.GetType().Name.Contains("PixelPerfect"))) Object.DestroyImmediate(ppc);
        // Tanpa Pixel Perfect Camera di cutscene: kamera bisa bergeser dan mendekat dengan mulus (sub-piksel).

        var unlitGuid = AssetDatabase.FindAssets("Sprite-Unlit-Default t:Material").FirstOrDefault();
        var unlit = unlitGuid != null ? AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(unlitGuid)) : null;
        Transform PanelRoot(int i) { var t = new GameObject($"Panel_{i + 1}").transform; t.position = new Vector3(i * 60f, 0f, 0f); return t; }
        AudioClip Voice(string id) => AssetDatabase.LoadAssetAtPath<AudioClip>($"{Root}/Audio/Voice/vo_opening_{id}.wav");
        string Amb(string n) => $"{Root}/Audio/SFX/Cutscene/{n}.wav";
        float TypeTime(string s) => s.Length / 30f + 1.2f;
        float LineTime(string id, string text) { var c = Voice(id); return c != null ? Mathf.Max(c.length + 0.5f, Mathf.Min(TypeTime(text), c.length + 1.2f)) : TypeTime(text); }
        float StartOf(string panel, int k) { float t = 0.9f; foreach (var l in script.lines.Where(l => l.id.StartsWith(panel + "_")).Take(k)) t += LineTime(l.id, l.text); return t; }
        Sprite[] Frames(string prefix, int n) => Enumerable.Range(0, n).Select(i => S($"{prefix}_{i}")).ToArray();

        // Panel 1: The Collapse
        var p1 = PanelRoot(0);
        Layer(p1, "P1_Sky", Vector2.zero, -50, new Motion { follow = 0.9f });
        var core = P(500, 170);
        Layer(p1, "P1_Glow", core, -45, new Motion { follow = 0.75f, pulseScale = 0.05f, pulseAlpha = 0.3f, pulseSpeed = 0.45f });
        Layer(p1, "P1_Rays", core, -44, new Motion { follow = 0.75f, rotate = 3f, pulseAlpha = 0.3f, pulseSpeed = 0.3f });
        Layer(p1, "P1_Ring", core, -43, new Motion { follow = 0.75f, ring = 2.8f, ringStart = 0.25f, ringEnd = 2.6f, ringDelay = 0.3f });
        Layer(p1, "P1_Ring#2", core, -43, new Motion { follow = 0.75f, ring = 2.8f, ringStart = 0.25f, ringEnd = 2.6f, ringDelay = 1.7f });
        Layer(p1, "P1_Core", core, -42, new Motion { follow = 0.75f, pulseScale = 0.08f, pulseSpeed = 1.3f });
        Layer(p1, "P1_Far", Vector2.zero, -40, new Motion { follow = 0.6f });
        Layer(p1, "P1_Mid", Vector2.zero, -35, new Motion { follow = 0.35f });
        Layer(p1, "P1_Near", Vector2.zero, -30, new Motion { follow = 0.1f });

        // Panel 2: kamp, listrik padam, monster datang
        var p2 = PanelRoot(1);
        float powerOff = StartOf("2", 1) + 1.6f, theyCome = StartOf("2", 2);
        Layer(p2, "P2_Sky", Vector2.zero, -50, new Motion { follow = 0.92f });
        Layer(p2, "P2_Far", Vector2.zero, -40, new Motion { follow = 0.55f });
        Layer(p2, "P2_Camp", Vector2.zero, -30, new Motion());
        Layer(p2, "P2_LampGlow", P(427, 190), -29, new Motion { pulseAlpha = 0.1f, pulseSpeed = 2f, dieAt = powerOff });
        var fog = Layer(p2, "P2_Fog", P(400, 300), -28, new Motion { velocity = new Vector2(-0.25f, 0f), color = new Color(0.45f, 0.5f, 0.7f, 0.3f) });
        fog.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/UI/Prototype/Menu_Fog.png");
        var walk2 = Frames("P2_Mutant2x", 6); var walk1 = Frames("P2_Mutant1x", 6);
        float view = 10.5f, enter = theyCome - 3.5f; // monster mulai masuk layar sebelum "...dan mereka datang"
        foreach (var (x, y, big, speed) in new[] { (view + 2.2f, -3.95f, true, 0.75f), (view + 0.8f, -3.55f, false, 0.6f), (view + 4.2f, -3.6f, false, 0.65f) })
        {
            // Posisi awal digeser ke kanan sejauh gerak sebelum waktunya masuk layar.
            Layer(p2, big ? "P2_Mutant2x_0" : "P2_Mutant1x_0", new Vector2(x + speed * Mathf.Max(0f, enter), y), big ? -20 : -25, new Motion { velocity = new Vector2(-speed, 0f), frames = big ? walk2 : walk1, fps = 7f });
        }

        // Panel 3: radio
        var p3 = PanelRoot(2);
        Layer(p3, "P3_Room", Vector2.zero, -40, new Motion());
        Layer(p3, "P3_DialGlow", P(491, 172), -39, new Motion { pulseAlpha = 0.35f, pulseSpeed = 1.6f });
        Layer(p3, "P3_Needle", P(503, 173), -38, new Motion { jitter = 0.35f });
        Layer(p3, "P3_Led", P(553, 138), -38, new Motion { blink = 0.9f });
        Layer(p3, "P3_Wave", P(305, 198), -38, new Motion { ring = 2.0f, ringStart = 0.4f, ringEnd = 2.2f });
        Layer(p3, "P3_Wave#2", P(305, 198), -38, new Motion { ring = 2.0f, ringStart = 0.4f, ringEnd = 2.2f, ringDelay = 1.0f });
        var rng = new System.Random(5);
        for (int i = 0; i < 14; i++) Layer(p3, $"P3_Dust#{i}", P(rng.Next(80, 720), rng.Next(40, 300)), -37, new Motion { velocity = new Vector2((float)rng.NextDouble() * 0.12f - 0.04f, 0.03f + (float)rng.NextDouble() * 0.06f), pulseAlpha = 0.6f, pulseSpeed = 0.3f + (float)rng.NextDouble() * 0.5f });

        // Panel 4: penyintas berangkat menuju kota malam
        var p4 = PanelRoot(3);
        Layer(p4, "P4_Sky", Vector2.zero, -50, new Motion { follow = 0.94f });
        Layer(p4, "P4_Far", Vector2.zero, -40, new Motion { follow = 0.65f });
        Layer(p4, "P4_Mid", Vector2.zero, -35, new Motion { follow = 0.4f });
        Layer(p4, "P4_Near", Vector2.zero, -30, new Motion { follow = 0.15f });
        Layer(p4, "P4_Road", new Vector2(6f, -4.7f), -25, new Motion());
        Layer(p4, "P4_Rex_0", new Vector2(-6.5f, -4.05f), -20, new Motion { velocity = new Vector2(0.55f, 0f), frames = Frames("P4_Rex", 8), fps = 7f });

        if (unlit) foreach (var sr in new[] { p1, p2, p3, p4 }.SelectMany(t => t.GetComponentsInChildren<SpriteRenderer>())) sr.sharedMaterial = unlit;

        // UI
        var font = AssetDatabase.LoadAssetAtPath<Font>(Root + "/Art/UI/Fonts/LR_Pixel.fontsettings");
        var uiGo = new GameObject("UI", typeof(RectTransform));
        var canvas = uiGo.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        uiGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
        var area = new GameObject("Area", typeof(RectTransform)).GetComponent<RectTransform>(); area.SetParent(uiGo.transform, false);
        area.anchorMin = Vector2.zero; area.anchorMax = Vector2.one; area.sizeDelta = Vector2.zero;
        var pcc = uiGo.AddComponent<PixelPerfectCanvas>();
        var pso = new SerializedObject(pcc); var fit = pso.FindProperty("fitToGameArea"); fit.arraySize = 1; fit.GetArrayElementAtIndex(0).objectReferenceValue = area; pso.ApplyModifiedPropertiesWithoutUndo();
        RectTransform R(string n, Transform parent, Vector2 aMin, Vector2 aMax, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            var rt = new GameObject(n, typeof(RectTransform)).GetComponent<RectTransform>(); rt.SetParent(parent, false);
            rt.anchorMin = aMin; rt.anchorMax = aMax; rt.pivot = pivot; rt.anchoredPosition = pos; rt.sizeDelta = size; return rt;
        }
        Image Img(RectTransform rt, Color c) { var i = rt.gameObject.AddComponent<Image>(); i.color = c; i.raycastTarget = false; return i; }
        var flashImg = Img(R("Kilatan", area, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero), new Color(1f, 1f, 1f, 0f));
        var barTop = R("BilahAtas", area, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), Vector2.zero, new Vector2(0, 0)); Img(barTop, Color.black);
        var barBottom = R("BilahBawah", area, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0), Vector2.zero, new Vector2(0, 0)); Img(barBottom, Color.black);
        var cap = R("Teks", area, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0.5f), new Vector2(0, 17), new Vector2(500, 28)).gameObject.AddComponent<Text>();
        cap.font = font; cap.fontSize = font.fontSize; cap.alignment = TextAnchor.MiddleCenter; cap.color = new Color(0.95f, 0.91f, 0.82f);
        cap.horizontalOverflow = HorizontalWrapMode.Wrap; cap.verticalOverflow = VerticalWrapMode.Overflow; cap.raycastTarget = false;
        cap.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(1, -1);
        var hint = R("Lewati", area, new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-6, -4), new Vector2(120, 11)).gameObject.AddComponent<Text>();
        hint.font = font; hint.fontSize = font.fontSize; hint.alignment = TextAnchor.UpperRight; hint.text = "[Spasi] Lewati"; hint.color = new Color(0.55f, 0.52f, 0.5f); hint.raycastTarget = false;
        var fade = Img(R("Gelap", area, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero), Color.black);
        var logo = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/UI/Prototype/UI_Logo.png");
        var title = Img(R("Judul", area, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 8), logo != null ? logo.rect.size : new Vector2(300, 60)), new Color(1f, 1f, 1f, 0f));
        title.sprite = logo; // judul di atas layar gelap

        var player = new GameObject("CutscenePlayer").AddComponent<CutscenePlayer>();
        var vs = player.gameObject.AddComponent<AudioSource>(); vs.playOnAwake = false;
        var amb = player.gameObject.AddComponent<AudioSource>(); amb.playOnAwake = false; amb.loop = true;
        var sting = player.gameObject.AddComponent<AudioSource>(); sting.playOnAwake = false;
        var so = new SerializedObject(player);
        var roots = new[] { p1, p2, p3, p4 };
        var arr = so.FindProperty("panels"); arr.arraySize = 4;
        float[] pans = { 2.2f, 2.6f, 1.6f, 4.5f }, zooms = { 5.2f, 5.35f, 4.9f, 5.3f };
        for (int i = 0; i < 4; i++)
        {
            var e = arr.GetArrayElementAtIndex(i);
            var lines = script.lines.Where(l => l.id.StartsWith($"{i + 1}_")).ToArray();
            e.FindPropertyRelative("root").objectReferenceValue = roots[i].gameObject;
            var lp = e.FindPropertyRelative("lines"); lp.arraySize = lines.Length;
            var vp = e.FindPropertyRelative("voice"); vp.arraySize = lines.Length;
            for (int k = 0; k < lines.Length; k++) { lp.GetArrayElementAtIndex(k).stringValue = lines[k].text; vp.GetArrayElementAtIndex(k).objectReferenceValue = Voice(lines[k].id); }
            e.FindPropertyRelative("pan").floatValue = pans[i];
            e.FindPropertyRelative("zoomEnd").floatValue = zooms[i];
            e.FindPropertyRelative("flash").boolValue = i == 0;
            e.FindPropertyRelative("ambience").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(Amb(PanelAmb[i].amb));
            e.FindPropertyRelative("ambienceVolume").floatValue = PanelAmb[i].vol;
            (string clip, float t)[] st = i == 0 ? new[] { ("sfx_opening_boom", 0.45f) }
                : i == 1 ? new[] { ("sfx_opening_listrik_padam", powerOff - 0.2f), ("sfx_opening_geraman", theyCome + 0.6f) }
                : i == 3 ? new[] { ("sfx_opening_guntur", 1.8f) } : new (string, float)[0];
            var sp = e.FindPropertyRelative("stingers"); var stp = e.FindPropertyRelative("stingerTimes"); sp.arraySize = st.Length; stp.arraySize = st.Length;
            for (int k = 0; k < st.Length; k++) { sp.GetArrayElementAtIndex(k).objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(Amb(st[k].clip)); stp.GetArrayElementAtIndex(k).floatValue = st[k].t; }
        }
        so.FindProperty("cam").objectReferenceValue = cam;
        so.FindProperty("caption").objectReferenceValue = cap;
        so.FindProperty("fade").objectReferenceValue = fade;
        so.FindProperty("flash").objectReferenceValue = flashImg;
        so.FindProperty("barTop").objectReferenceValue = barTop;
        so.FindProperty("barBottom").objectReferenceValue = barBottom;
        so.FindProperty("title").objectReferenceValue = title;
        so.FindProperty("nextScene").stringValue = "Level1_RuinedCity";
        so.FindProperty("voiceSource").objectReferenceValue = vs;
        so.FindProperty("ambienceSource").objectReferenceValue = amb;
        so.FindProperty("stingerSource").objectReferenceValue = sting;
        so.ApplyModifiedPropertiesWithoutUndo();

        var ga = new GameObject("GameAudio").AddComponent<GameAudio>();
        var gso = new SerializedObject(ga);
        gso.FindProperty("library").objectReferenceValue = AssetDatabase.LoadAssetAtPath<SoundLibrary>(Root + "/Data/SoundLibrary.asset");
        gso.FindProperty("music").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Audio/BGM/bgm_main_menu_loop.ogg");
        gso.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        var list = EditorBuildSettings.scenes.Where(s => s.path != ScenePath).ToList();
        int menu = list.FindIndex(s => s.path.EndsWith("MainMenu.unity"));
        list.Insert(menu + 1, new EditorBuildSettingsScene(ScenePath, true));
        EditorBuildSettings.scenes = list.ToArray();
        var mm = EditorSceneManager.OpenScene(Root + "/Scenes/MainMenu.unity", OpenSceneMode.Single);
        var mso = new SerializedObject(Object.FindAnyObjectByType<MainMenu>()); mso.FindProperty("firstAreaScene").stringValue = "Cutscene_Opening"; mso.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.MarkSceneDirty(mm); EditorSceneManager.SaveScene(mm);
        log.AppendLine($"Scene Cutscene_Opening: 4 panel berlapis, {script.lines.Length} kalimat narasi, lampu padam di {powerOff:0.0} s panel 2");
    }
}
