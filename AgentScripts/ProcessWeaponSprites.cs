using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

// Sprite senjata tambahan (GDD 4.1, 7.2: senjata dipegang 16 px pistol sampai 40 px rifle):
// - Rifle dari "Lembaran Sprite Tiga Senapan Piksel.png" (frame mendatar) diperkecil ke 40 px.
// - Shotgun dan granat digambar sendiri dalam pixel art (belum ada sheet-nya).
// - Lengan Rex + senjata: lengan dari Rex_Arm_Pistol (bahu, lengan, tangan) dengan pistol dibuang, senjata baru
//   diletakkan dengan laras setinggi laras pistol dan gagang di tangan. Pivot tetap di bahu.
// - Ledakan granat 3 frame dari "Urutan Ledakan Pixel Transparan.png".
// File asli tidak diubah.
public static class ProcessWeaponSprites
{
    const string Art = "Assets/_Project/Art/";
    const string WpnOut = Art + "Weapons/Prototype32/";
    const string VfxOut = Art + "VFX/Prototype32/";
    const string IconOut = Art + "UI/Prototype/";
    const string ArmPath = Art + "Characters/Rex/Pixel/Rex_Arm_Pistol.png";
    const int ArmCut = 13;          // kolom pertama pistol pada sprite lengan (tangan berakhir di kolom 12)
    const float BoreRow = 8.5f;     // baris laras pistol (dihitung dari atas) pada sprite lengan

    class Img
    {
        public int w, h; public Color32[] px;
        public Img(int w, int h) { this.w = w; this.h = h; px = new Color32[w * h]; }
        public Color32 Get(int x, int y) => px[y * w + x];
        public void Set(int x, int y, Color32 c) { if (x >= 0 && y >= 0 && x < w && y < h) px[y * w + x] = c; }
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

    static void Save(string path, Img img, Vector2 pivot, StringBuilder log)
    {
        var tex = new Texture2D(img.w, img.h, TextureFormat.RGBA32, false);
        var raw = new Color32[img.w * img.h];
        for (int y = 0; y < img.h; y++) for (int x = 0; x < img.w; x++) raw[(img.h - 1 - y) * img.w + x] = img.px[y * img.w + x];
        tex.SetPixels32(raw);
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path);
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = 32; ti.filterMode = FilterMode.Point; ti.textureCompression = TextureImporterCompression.Uncompressed; ti.mipmapEnabled = false;
        var s = new TextureImporterSettings(); ti.ReadTextureSettings(s);
        s.spriteMeshType = SpriteMeshType.FullRect; s.spriteAlignment = (int)SpriteAlignment.Custom; s.spritePivot = pivot;
        ti.SetTextureSettings(s); ti.SaveAndReimport();
        log?.AppendLine($"  {Path.GetFileName(path)} {img.w}×{img.h}");
    }

    // Latar polos (tanpa alpha) dibuang lewat isi-banjir dari tepi gambar dengan warna mirip sudut kiri atas.
    static void RemoveFlatBackground(Img img, int tolerance)
    {
        var bg = img.Get(0, 0);
        if (bg.a < 10) return; // sudah transparan
        bool Near(Color32 c) => Mathf.Abs(c.r - bg.r) + Mathf.Abs(c.g - bg.g) + Mathf.Abs(c.b - bg.b) <= tolerance;
        var seen = new bool[img.w * img.h]; var q = new Queue<int>();
        for (int x = 0; x < img.w; x++) { q.Enqueue(x); q.Enqueue((img.h - 1) * img.w + x); }
        for (int y = 0; y < img.h; y++) { q.Enqueue(y * img.w); q.Enqueue(y * img.w + img.w - 1); }
        while (q.Count > 0)
        {
            int i = q.Dequeue(); if (seen[i]) continue; seen[i] = true;
            if (!Near(img.px[i])) continue;
            img.px[i] = new Color32(0, 0, 0, 0);
            int x = i % img.w, y = i / img.w;
            if (x > 0) q.Enqueue(i - 1); if (x < img.w - 1) q.Enqueue(i + 1);
            if (y > 0) q.Enqueue(i - img.w); if (y < img.h - 1) q.Enqueue(i + img.w);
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

    static List<RectInt> Frames(Img img, int expected)
    {
        var colHas = new bool[img.w];
        for (int x = 0; x < img.w; x++) { int n = 0; for (int y = 0; y < img.h; y++) if (img.Get(x, y).a > 0) n++; colHas[x] = n > 2; }
        var runs = new List<(int a, int b)>(); int s = -1;
        for (int x = 0; x <= img.w; x++)
        {
            bool on = x < img.w && colHas[x];
            if (on && s < 0) s = x; else if (!on && s >= 0) { runs.Add((s, x)); s = -1; }
        }
        runs.RemoveAll(r => r.b - r.a < img.w / (expected * 10));
        // Gabungkan run yang berdekatan (serpihan ledakan) sampai jumlahnya sesuai.
        while (runs.Count > expected)
        {
            int best = 0, gap = int.MaxValue;
            for (int i = 0; i < runs.Count - 1; i++) { int g = runs[i + 1].a - runs[i].b; if (g < gap) { gap = g; best = i; } }
            runs[best] = (runs[best].a, runs[best + 1].b); runs.RemoveAt(best + 1);
        }
        var list = new List<RectInt>();
        foreach (var r in runs) list.Add(Bounds(img, new RectInt(r.a, 0, r.b - r.a, img.h)));
        return list;
    }

    static Img Downscale(Img img, RectInt src, int tw, int th)
    {
        var o = new Img(tw, th);
        for (int ty = 0; ty < th; ty++) for (int tx = 0; tx < tw; tx++)
            {
                int x0 = src.xMin + tx * src.width / tw, x1 = Mathf.Max(x0 + 1, src.xMin + (tx + 1) * src.width / tw);
                int y0 = src.yMin + ty * src.height / th, y1 = Mathf.Max(y0 + 1, src.yMin + (ty + 1) * src.height / th);
                double r = 0, g = 0, b = 0, a = 0; int n = 0;
                for (int y = y0; y < y1; y++) for (int x = x0; x < x1; x++) { var c = img.Get(x, y); double w = c.a / 255.0; r += c.r * w; g += c.g * w; b += c.b * w; a += w; n++; }
                o.px[ty * tw + tx] = a / n < 0.5 ? new Color32(0, 0, 0, 0) : new Color32((byte)(r / a), (byte)(g / a), (byte)(b / a), 255);
            }
        return o;
    }

    static Color32 C(int r, int g, int b) => new Color32((byte)r, (byte)g, (byte)b, 255);

    // Shotgun pompa 34 × 9 px menghadap kanan: popor kayu, gagang, receiver baja, laras ganda (laras + tabung), pompa kayu.
    static Img DrawShotgun()
    {
        var fill = new Img(32, 7);
        Color32 wood = C(150, 96, 52), woodD = C(104, 62, 34), metal = C(62, 64, 72), metalL = C(104, 108, 120), metalD = C(40, 41, 47);
        for (int x = 0; x <= 8; x++)                             // popor: melebar ke belakang
        {
            int top = 1, bottom = x <= 2 ? 5 : x <= 5 ? 4 : 3;
            for (int y = top; y <= bottom; y++) fill.Set(x, y, y >= bottom - 1 ? woodD : wood);
        }
        for (int y = 3; y <= 6; y++) fill.Set(9 + (y - 3) / 2, y, y >= 5 ? woodD : wood);      // gagang miring
        for (int x = 9; x <= 17; x++) for (int y = 0; y <= 3; y++) fill.Set(x, y, y == 0 ? metalL : y == 3 ? metalD : metal); // receiver
        for (int x = 18; x <= 31; x++) { fill.Set(x, 0, metalL); fill.Set(x, 1, metal); }        // laras
        for (int x = 18; x <= 28; x++) fill.Set(x, 2, metalD);                                   // tabung peluru
        for (int x = 20; x <= 27; x++) for (int y = 2; y <= 4; y++) fill.Set(x, y, y == 2 ? wood : woodD); // pompa
        fill.Set(12, 4, metalD); fill.Set(13, 5, metalD); fill.Set(14, 4, metalD);             // pelindung pelatuk
        // Garis tepi gelap 1 px.
        var o = new Img(34, 9); var outline = C(20, 18, 22);
        for (int y = 0; y < 7; y++) for (int x = 0; x < 32; x++) if (fill.Get(x, y).a > 0) o.Set(x + 1, y + 1, fill.Get(x, y));
        var src = (Color32[])o.px.Clone();
        for (int y = 0; y < 9; y++) for (int x = 0; x < 34; x++)
            {
                if (src[y * 34 + x].a > 0) continue;
                bool edge = false;
                for (int dy = -1; dy <= 1 && !edge; dy++) for (int dx = -1; dx <= 1; dx++)
                    {
                        int nx = x + dx, ny = y + dy;
                        if ((dx == 0) == (dy == 0)) continue;   // tetangga 4 arah
                        if (nx >= 0 && ny >= 0 && nx < 34 && ny < 9 && src[ny * 34 + nx].a > 0) { edge = true; break; }
                    }
                if (edge) o.Set(x, y, outline);
            }
        return o;
    }

    // Granat 8 × 9 px: badan zaitun bergerigi, tuas dan cincin pin abu-abu.
    static Img DrawGrenade()
    {
        string[] rows =
        {
            "..GGGRR.",
            ".G.KKR.R",
            "..KOOKRR",
            ".KOoOoK.",
            ".KOOOOK.",
            ".KoOoOK.",
            ".KOOOOK.",
            "..KOOK..",
            "...KK...",
        };
        var o = new Img(8, 9);
        for (int y = 0; y < 9; y++) for (int x = 0; x < 8; x++)
            {
                char ch = rows[y][x];
                Color32? c = ch switch { 'G' => C(150, 150, 158), 'R' => C(205, 205, 212), 'K' => C(25, 30, 20), 'O' => C(95, 110, 55), 'o' => C(130, 146, 74), _ => (Color32?)null };
                if (c.HasValue) o.Set(x, y, c.Value);
            }
        return o;
    }

    // Lengan Rex + senjata baru. Kembalikan gambar dan pivot (bahu) dalam koordinat 0..1.
    static (Img img, Vector2 pivot) ArmWith(Img arm, Vector2 armPivotPx, Img gun, int gunLeft, float gunBoreRow)
    {
        int gunTop = Mathf.RoundToInt(BoreRow - gunBoreRow);             // laras senjata setinggi laras pistol
        int top = Mathf.Min(0, gunTop), left = Mathf.Min(0, gunLeft);
        int right = Mathf.Max(arm.w, gunLeft + gun.w), bottom = Mathf.Max(arm.h, gunTop + gun.h);
        var o = new Img(right - left, bottom - top);
        for (int y = 0; y < gun.h; y++) for (int x = 0; x < gun.w; x++) { var c = gun.Get(x, y); if (c.a > 0) o.Set(gunLeft - left + x, gunTop - top + y, c); }
        for (int y = 0; y < arm.h; y++) for (int x = 0; x < ArmCut; x++) { var c = arm.Get(x, y); if (c.a > 0) o.Set(x - left, y - top, c); } // lengan + tangan di depan senjata
        // Pivot bahu: armPivotPx dihitung dari bawah gambar lengan (Unity). Ubah ke kanvas baru.
        float pivotX = armPivotPx.x - left;
        float pivotYFromTop = arm.h - armPivotPx.y - top;
        return (o, new Vector2(pivotX / o.w, (o.h - pivotYFromTop) / o.h));
    }

    // Baris laras = rata-rata baris piksel terisi di kolom paling kanan (ujung laras), dihitung dari atas.
    static float MuzzleRow(Img g)
    {
        for (int x = g.w - 1; x >= 0; x--)
        {
            float sum = 0; int n = 0;
            for (int y = 0; y < g.h; y++) if (g.Get(x, y).a > 0) { sum += y; n++; }
            if (n > 0) return sum / n;
        }
        return g.h * 0.5f;
    }

    static Img Icon(Img src, int width)
    {
        int h = Mathf.Max(1, Mathf.RoundToInt(src.h * width / (float)src.w));
        var scaled = width == src.w ? src : Downscale(src, new RectInt(0, 0, src.w, src.h), width, h);
        var o = new Img(32, 32);
        int ox = (32 - scaled.w) / 2, oy = (32 - scaled.h) / 2;
        for (int y = 0; y < scaled.h; y++) for (int x = 0; x < scaled.w; x++) { var c = scaled.Get(x, y); if (c.a > 0) o.Set(ox + x, oy + y, c); }
        return o;
    }

    public static string Run()
    {
        var log = new StringBuilder();
        Directory.CreateDirectory(WpnOut); Directory.CreateDirectory(VfxOut);

        // Rifle: frame mendatar (pertama) dari sheet tiga senapan → 40 px.
        var sheet = Load(Art + "Weapons/Lembaran Sprite Tiga Senapan Piksel.png");
        RemoveFlatBackground(sheet, 24);
        ClearSoft(sheet, 160);
        var rf = Frames(sheet, 3)[0];
        var rifle = Downscale(sheet, rf, 40, Mathf.RoundToInt(rf.height * 40f / rf.width));
        Save(WpnOut + "Rifle_World.png", rifle, new Vector2(0.5f, 0f), log);
        Save(IconOut + "Icon_Rifle.png", Icon(rifle, 30), new Vector2(0.5f, 0.5f), log);

        var shotgun = DrawShotgun();
        Save(WpnOut + "Shotgun_World.png", shotgun, new Vector2(0.5f, 0f), log);
        Save(IconOut + "Icon_Shotgun.png", Icon(shotgun, 30), new Vector2(0.5f, 0.5f), log);

        var grenade = DrawGrenade();
        Save(WpnOut + "Grenade.png", grenade, new Vector2(0.5f, 0.5f), log);
        Save(IconOut + "Icon_Grenade.png", grenade, new Vector2(0.5f, 0.5f), log);

        // Lengan Rex: pivot bahu dari sprite lengan pistol.
        var armSprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArmPath);
        var arm = Load(ArmPath);
        var (rifleArm, rifleArmPivot) = ArmWith(arm, armSprite.pivot, rifle, 0, MuzzleRow(rifle));
        Save(Art + "Characters/Rex/Pixel/Rex_Arm_Rifle.png", rifleArm, rifleArmPivot, log);
        var (shotArm, shotArmPivot) = ArmWith(arm, armSprite.pivot, shotgun, 2, MuzzleRow(shotgun));
        Save(Art + "Characters/Rex/Pixel/Rex_Arm_Shotgun.png", shotArm, shotArmPivot, log);

        // Ledakan granat: 3 frame, frame terbesar ±4 tile (radius ledakan 2 tile).
        var ex = Load(Art + "VFX/Urutan Ledakan Pixel Transparan.png");
        RemoveFlatBackground(ex, 40);
        ClearSoft(ex, 140);
        var ef = Frames(ex, 3);
        int maxW = 0; foreach (var f in ef) maxW = Mathf.Max(maxW, Mathf.Max(f.width, f.height));
        float es = 128f / maxW;
        for (int i = 0; i < ef.Count; i++)
        {
            var f = ef[i];
            var e = Downscale(ex, f, Mathf.Max(1, Mathf.RoundToInt(f.width * es)), Mathf.Max(1, Mathf.RoundToInt(f.height * es)));
            Save(VfxOut + $"Explosion_{i}.png", e, new Vector2(0.5f, 0.5f), log);
        }
        log.AppendLine($"Ledakan: {ef.Count} frame, skala {es:0.000}");
        return log.ToString();
    }

    /// <summary>Lembar pratinjau ×6 di luar proyek.</summary>
    public static string Preview(string outPath)
    {
        string[] files =
        {
            Art + "Characters/Rex/Pixel/Rex_Arm_Pistol.png", Art + "Characters/Rex/Pixel/Rex_Arm_Rifle.png", Art + "Characters/Rex/Pixel/Rex_Arm_Shotgun.png",
            WpnOut + "Rifle_World.png", WpnOut + "Shotgun_World.png", WpnOut + "Grenade.png", IconOut + "Icon_Rifle.png", IconOut + "Icon_Shotgun.png",
            VfxOut + "Explosion_0.png", VfxOut + "Explosion_1.png", VfxOut + "Explosion_2.png",
        };
        const int k = 6, cell = 140;
        int cols = 4, rows = (files.Length + cols - 1) / cols;
        var sheet = new Img(cols * cell * k / 2, rows * cell * k / 2);
        for (int i = 0; i < sheet.px.Length; i++) sheet.px[i] = C(22, 24, 40);
        for (int f = 0; f < files.Length; f++)
        {
            var img = Load(files[f]);
            int scale = img.w > 60 ? 2 : k;
            int ox = (f % cols) * cell * k / 2 + 6, oy = (f / cols) * cell * k / 2 + 6;
            for (int y = 0; y < img.h; y++) for (int x = 0; x < img.w; x++)
                {
                    var c = img.Get(x, y); if (c.a == 0) continue;
                    for (int dy = 0; dy < scale; dy++) for (int dx = 0; dx < scale; dx++) sheet.Set(ox + x * scale + dx, oy + y * scale + dy, c);
                }
        }
        var tex = new Texture2D(sheet.w, sheet.h, TextureFormat.RGBA32, false);
        var raw = new Color32[sheet.w * sheet.h];
        for (int y = 0; y < sheet.h; y++) for (int x = 0; x < sheet.w; x++) raw[(sheet.h - 1 - y) * sheet.w + x] = sheet.px[y * sheet.w + x];
        tex.SetPixels32(raw); File.WriteAllBytes(outPath, tex.EncodeToPNG()); Object.DestroyImmediate(tex);
        return outPath;
    }
}
