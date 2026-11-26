using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Merapikan latar parallax agar tidak terlihat "hasil generate" (GDD 7.1: latar lebih redup dan kurang detail):
// buang bintik putih, perkecil ×0,5 (piksel serasi dengan sprite), kurangi warna (palet), kabut untuk lapisan jauh,
// dan langit gradasi bertingkat di belakang semua lapisan. Sumber: hasil ProcessBackground (dibuat ulang dulu).
public static class StylizeBackground
{
    const string Dir = "Assets/_Project/Art/Environment/RuinedCity/Prototype32/";
    const string ScenePath = "Assets/_Project/Scenes/Level1_RuinedCity.unity";

    // lapisan → (jumlah warna palet, kekuatan kabut ke warna langit, buang bintik terang)
    static readonly (int layer, int colors, float haze, bool despeckle)[] Layers =
    {
        (1, 24, 0.15f, false),
        (2, 20, 0.22f, true),
        (3, 20, 0.0f, true),
    };

    class Img { public int w, h; public Color[] px; } // baris 0 = bawah (format Unity)

    static Img Load(string path)
    {
        var t = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        t.LoadImage(File.ReadAllBytes(path));
        var img = new Img { w = t.width, h = t.height, px = t.GetPixels() };
        Object.DestroyImmediate(t);
        return img;
    }

    static void Save(string path, Img img)
    {
        var t = new Texture2D(img.w, img.h, TextureFormat.RGBA32, false);
        t.SetPixels(img.px);
        File.WriteAllBytes(path, t.EncodeToPNG());
        Object.DestroyImmediate(t);
    }

    static bool IsSpeck(Color c)
    {
        Color.RGBToHSV(c, out _, out float s, out float v);
        return c.a > 0.5f && v > 0.6f && s < 0.25f; // terang dan tidak berwarna (sisa kotak-kotak / jendela putih)
    }

    static int Despeckle(Img img)
    {
        int n = 0;
        var src = (Color[])img.px.Clone();
        for (int y = 0; y < img.h; y++)
            for (int x = 0; x < img.w; x++)
            {
                var c = src[y * img.w + x];
                if (!IsSpeck(c)) continue;
                Color sum = Color.clear; int cnt = 0;
                for (int dy = -3; dy <= 3; dy++)
                    for (int dx = -3; dx <= 3; dx++)
                    {
                        int xx = x + dx, yy = y + dy;
                        if (xx < 0 || yy < 0 || xx >= img.w || yy >= img.h) continue;
                        var o = src[yy * img.w + xx];
                        if (o.a < 0.5f || IsSpeck(o)) continue;
                        sum += o; cnt++;
                    }
                img.px[y * img.w + x] = cnt > 0 ? new Color(sum.r / cnt, sum.g / cnt, sum.b / cnt, 1f) : Color.clear;
                n++;
            }
        return n;
    }

    static Img Half(Img img)
    {
        var o = new Img { w = img.w / 2, h = img.h / 2 };
        o.px = new Color[o.w * o.h];
        for (int y = 0; y < o.h; y++)
            for (int x = 0; x < o.w; x++)
            {
                Color sum = Color.clear; float a = 0;
                for (int dy = 0; dy < 2; dy++) for (int dx = 0; dx < 2; dx++)
                    {
                        var c = img.px[(y * 2 + dy) * img.w + x * 2 + dx];
                        sum += c * c.a; a += c.a;
                    }
                o.px[y * o.w + x] = a < 2f ? Color.clear : new Color(sum.r / a, sum.g / a, sum.b / a, 1f); // alpha tegas
            }
        return o;
    }

    static void Quantize(Img img, int k)
    {
        var idx = Enumerable.Range(0, img.px.Length).Where(i => img.px[i].a > 0.5f).ToArray();
        var rnd = new System.Random(7);
        var centers = Enumerable.Range(0, k).Select(_ => img.px[idx[rnd.Next(idx.Length)]]).ToArray();
        var assign = new int[idx.Length];
        for (int iter = 0; iter < 10; iter++)
        {
            for (int j = 0; j < idx.Length; j++)
            {
                var c = img.px[idx[j]]; float best = float.MaxValue; int bi = 0;
                for (int ci = 0; ci < k; ci++)
                {
                    float dr = c.r - centers[ci].r, dg = c.g - centers[ci].g, db = c.b - centers[ci].b;
                    float d = dr * dr + dg * dg + db * db;
                    if (d < best) { best = d; bi = ci; }
                }
                assign[j] = bi;
            }
            var sums = new Vector3[k]; var counts = new int[k];
            for (int j = 0; j < idx.Length; j++) { var c = img.px[idx[j]]; sums[assign[j]] += new Vector3(c.r, c.g, c.b); counts[assign[j]]++; }
            for (int ci = 0; ci < k; ci++) if (counts[ci] > 0) { var m = sums[ci] / counts[ci]; centers[ci] = new Color(m.x, m.y, m.z, 1f); }
        }
        for (int j = 0; j < idx.Length; j++) img.px[idx[j]] = centers[assign[j]];
    }

    static Color Average(Img img, int y0, int y1, System.Func<Color, bool> pick)
    {
        Color sum = Color.clear; int n = 0;
        for (int y = Mathf.Max(0, y0); y < Mathf.Min(img.h, y1); y++)
            for (int x = 0; x < img.w; x++) { var c = img.px[y * img.w + x]; if (c.a > 0.5f && pick(c)) { sum += c; n++; } }
        return n == 0 ? Color.magenta : new Color(sum.r / n, sum.g / n, sum.b / n, 1f);
    }

    static void ImportSprite(string path, int ppu, SpriteAlignment align)
    {
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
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
        s.spriteAlignment = (int)align;
        ti.SetTextureSettings(s);
        ti.SaveAndReimport();
    }

    public static string Run()
    {
        var log = new StringBuilder();
        // Jalankan AgentScripts/ProcessBackground.cs lebih dulu: stilisasi dimulai dari hasil bersihnya,
        // bukan dari hasil stilisasi sebelumnya.

        // Warna langit dari lapisan 1 (sebelum diproses): atas = langit gelap, bawah = cahaya senja di cakrawala.
        var l1 = Load(Dir + "BG_Layer_1.png");
        Color skyTop = Average(l1, l1.h - 6, l1.h, c => true);
        Color horizon = Average(l1, l1.h / 5, l1.h / 2, c => { Color.RGBToHSV(c, out float hh, out float ss, out float vv); return ss > 0.5f && vv > 0.6f && (hh < 0.12f || hh > 0.95f); });
        Color haze = Color.Lerp(skyTop, horizon, 0.35f);
        log.AppendLine($"Langit: atas #{ColorUtility.ToHtmlStringRGB(skyTop)}, cakrawala #{ColorUtility.ToHtmlStringRGB(horizon)}");

        foreach (var (layer, colors, hazeAmount, despeckle) in Layers)
        {
            string path = $"{Dir}BG_Layer_{layer}.png";
            var img = Load(path);
            int specks = despeckle ? Despeckle(img) : 0;
            img = Half(img);
            Quantize(img, colors);
            if (hazeAmount > 0f)
                for (int i = 0; i < img.px.Length; i++)
                    if (img.px[i].a > 0.5f) img.px[i] = Color.Lerp(img.px[i], haze, hazeAmount);
            Save(path, img);
            ImportSprite(path, 16, SpriteAlignment.BottomCenter); // 2× lebih sedikit piksel, ukuran dunia tetap
            log.AppendLine($"BG_Layer_{layer}: bintik dibuang {specks}, {img.w}x{img.h} px @PPU16, {colors} warna, kabut {hazeAmount:0.00}");
        }

        // Langit gradasi bertingkat (pixel art): 1 × 180 px, PPU 16 = 11,25 tile (setinggi layar).
        int H = 180, bands = 9;
        var sky = new Img { w = 1, h = H, px = new Color[H] };
        for (int y = 0; y < H; y++)
        {
            float t = y / (float)(H - 1);                       // 0 bawah (cakrawala), 1 atas
            float stepped = Mathf.Floor(t * bands) / (bands - 1); // bertingkat
            var c = stepped < 0.35f ? Color.Lerp(horizon, haze, stepped / 0.35f) : Color.Lerp(haze, skyTop, (stepped - 0.35f) / 0.65f);
            sky.px[y] = new Color(c.r, c.g, c.b, 1f);
        }
        string skyPath = Dir + "BG_Sky.png";
        Save(skyPath, sky);
        AssetDatabase.ImportAsset(skyPath);
        ImportSprite(skyPath, 16, SpriteAlignment.Center);

        // Scene: langit menempel pada kamera, di belakang semua lapisan.
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var cam = Object.FindAnyObjectByType<Camera>();
        var old = cam.transform.Find("BG_Sky");
        if (old != null) Object.DestroyImmediate(old.gameObject);
        var skyGo = new GameObject("BG_Sky");
        skyGo.transform.SetParent(cam.transform, false);
        skyGo.transform.localPosition = new Vector3(0f, 0f, 20f);
        skyGo.transform.localScale = new Vector3(22f * 16f, 1f, 1f); // 1 px lebar → 22 tile
        var sr = skyGo.AddComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(skyPath);
        sr.sortingOrder = -40;
        cam.backgroundColor = skyTop;
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.AppendLine("BG_Sky di belakang semua lapisan (menempel pada kamera)");
        return log.ToString();
    }
}
