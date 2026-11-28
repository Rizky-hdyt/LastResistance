using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

// Sprite Dominion Soldier (GDD 7.2: 64 px = 2 tile). Sheet asli dari "Assets/Soldier Assets" dipindah ke
// Assets/_Project/Art/Enemies/Soldier (file .meta ikut), lalu dipotong per frame, latar kotak-kotak palsu dibuang, dan
// diperkecil. Skala setiap sheet disamakan lewat lebar helm agar badan tidak membesar/mengecil saat berganti pose.
// Titik pivot di kaki, x di tengah helm, supaya badan tidak bergeser saat senapan teracung (frame lebih lebar).
public static class ProcessSoldierSprites
{
    const string SrcDir = "Assets/Soldier Assets/Soldier Assets/";
    const string Art = "Assets/_Project/Art/Enemies/Soldier/";
    const string Out = Art + "Prototype64/";
    const int TargetHeight = 64;

    class Img { public int w, h; public Color32[] px; public Color32 Get(int x, int y) => px[y * w + x]; }

    // (anim, file, jumlah frame, latar kotak-kotak, frame acuan ukuran)
    static readonly (string anim, string file, int frames, bool checker, int refFrame)[] Sheets =
    {
        ("Idle", "Pixel-Art Soldier Idle Animation Sprite Sheet.png", 4, true, 0),
        ("Walk", "Six-Frame Tactical Soldier Walk Cycle.png", 6, true, 0),
        ("Aim", "Pixel Soldier Aiming and Recoiling.png", 2, false, 0),      // 0 membidik, 1 hentakan tembak
        ("Pose", "Pixel Soldier Sprite Sheet.png", 2, false, 1),             // 0 terkena, 1 siaga
        ("Radio", "Pixel Art Commando Radio Animation Set.png", 3, false, 0),
        ("Death", "Futuristic Soldier Fall Animation Sprite Sheet.png", 5, true, 0),
    };

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        int slash = path.LastIndexOf('/');
        EnsureFolder(path.Substring(0, slash));
        AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1));
    }

    static string MoveSources(StringBuilder log)
    {
        EnsureFolder(Art.TrimEnd('/'));
        EnsureFolder("Assets/_Project/Art/_Concept");
        int moved = 0;
        foreach (var s in Sheets)
        {
            string from = SrcDir + s.file, to = Art + s.file;
            if (AssetDatabase.LoadMainAssetAtPath(to) != null) continue;
            string err = AssetDatabase.MoveAsset(from, to);
            if (!string.IsNullOrEmpty(err)) log.AppendLine("GAGAL pindah " + from + ": " + err); else moved++;
        }
        string concept = "ChatGPT Image Nov 26, 2026, 09_59_11 PM.jpg", conceptTo = "Assets/_Project/Art/_Concept/Dominion_Soldier_Concept.jpg";
        if (AssetDatabase.LoadMainAssetAtPath(conceptTo) == null && AssetDatabase.LoadMainAssetAtPath(SrcDir + concept) != null)
        {
            string err = AssetDatabase.MoveAsset(SrcDir + concept, conceptTo);
            if (string.IsNullOrEmpty(err)) moved++; else log.AppendLine("GAGAL pindah konsep: " + err);
        }
        return $"{moved} file dipindah ke {Art} (konsep ke Art/_Concept)";
    }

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

    // Latar kotak-kotak palsu: komponen terang yang menyentuh tepi gambar atau cukup besar.
    static void RemoveChecker(Img img)
    {
        var seen = new bool[img.w * img.h];
        for (int start = 0; start < img.px.Length; start++)
        {
            if (seen[start] || !IsChecker(img.px[start])) continue;
            var comp = new List<int>(); var q = new Queue<int>();
            seen[start] = true; q.Enqueue(start); bool border = false;
            while (q.Count > 0)
            {
                int i = q.Dequeue(); comp.Add(i);
                int x = i % img.w, y = i / img.w;
                if (x == 0 || y == 0 || x == img.w - 1 || y == img.h - 1) border = true;
                foreach (var (nx, ny) in new[] { (x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1) })
                {
                    if (nx < 0 || ny < 0 || nx >= img.w || ny >= img.h) continue;
                    int j = ny * img.w + nx;
                    if (seen[j] || !IsChecker(img.px[j])) continue;
                    seen[j] = true; q.Enqueue(j);
                }
            }
            if (border || comp.Count >= 150) foreach (int i in comp) img.px[i] = new Color32(0, 0, 0, 0);
        }
    }

    static void ClearSoft(Img img, byte thr) { for (int i = 0; i < img.px.Length; i++) if (img.px[i].a < thr) img.px[i] = new Color32(0, 0, 0, 0); }

    // Bayangan/serpihan abu-abu sangat pucat di sela frame (sisa latar) dibuang: komponen kecil yang terpisah.
    static void RemoveSpecks(Img img, int minSize)
    {
        var seen = new bool[img.w * img.h];
        for (int start = 0; start < img.px.Length; start++)
        {
            if (seen[start] || img.px[start].a == 0) continue;
            var comp = new List<int>(); var q = new Queue<int>();
            seen[start] = true; q.Enqueue(start);
            while (q.Count > 0)
            {
                int i = q.Dequeue(); comp.Add(i);
                int x = i % img.w, y = i / img.w;
                for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++)
                    {
                        int nx = x + dx, ny = y + dy;
                        if (nx < 0 || ny < 0 || nx >= img.w || ny >= img.h) continue;
                        int j = ny * img.w + nx;
                        if (seen[j] || img.px[j].a == 0) continue;
                        seen[j] = true; q.Enqueue(j);
                    }
            }
            if (comp.Count < minSize) foreach (int i in comp) img.px[i] = new Color32(0, 0, 0, 0);
        }
    }

    static RectInt Bounds(Img img, RectInt win)
    {
        int minX = int.MaxValue, minY = int.MaxValue, maxX = -1, maxY = -1;
        for (int y = win.yMin; y < win.yMax; y++) for (int x = win.xMin; x < win.xMax; x++)
                if (img.Get(x, y).a > 0) { if (x < minX) minX = x; if (y < minY) minY = y; if (x > maxX) maxX = x; if (y > maxY) maxY = y; }
        return maxX < 0 ? new RectInt(0, 0, 0, 0) : new RectInt(minX, minY, maxX - minX + 1, maxY - minY + 1);
    }

    // Pisah frame lewat kolom kosong; jika jumlahnya tidak cocok, bagi rata per slot.
    static List<RectInt> Frames(Img img, int expected, StringBuilder log, string anim)
    {
        var colHas = new bool[img.w];
        for (int x = 0; x < img.w; x++) { int n = 0; for (int y = 0; y < img.h; y++) if (img.Get(x, y).a > 0) n++; colHas[x] = n > 2; }
        var runs = new List<(int a, int b)>();
        int s = -1;
        for (int x = 0; x <= img.w; x++)
        {
            bool on = x < img.w && colHas[x];
            if (on && s < 0) s = x;
            else if (!on && s >= 0) { runs.Add((s, x)); s = -1; }
        }
        runs.RemoveAll(r => r.b - r.a < img.w / (expected * 8));
        var list = new List<RectInt>();
        if (runs.Count == expected)
            foreach (var r in runs) list.Add(Bounds(img, new RectInt(r.a, 0, r.b - r.a, img.h)));
        else
        {
            log.AppendLine($"  {anim}: {runs.Count} kolom terisi (harap {expected}) → dibagi rata");
            int sw = img.w / expected;
            for (int i = 0; i < expected; i++) list.Add(Bounds(img, new RectInt(i * sw, 0, i == expected - 1 ? img.w - i * sw : sw, img.h)));
        }
        return list;
    }

    // Lebar helm: run terpanjang piksel terisi pada baris-baris teratas frame (antena/tangan terpisah tidak ikut).
    static int HelmetWidth(Img img, RectInt f)
    {
        int best = 0, rows = Mathf.Max(4, f.height / 9);
        for (int y = f.yMin; y < f.yMin + rows; y++)
        {
            int run = 0;
            for (int x = f.xMin; x < f.xMax; x++) { if (img.Get(x, y).a > 0) { run++; best = Mathf.Max(best, run); } else run = 0; }
        }
        return Mathf.Max(1, best);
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

    // Cahaya bulan tipis di tepi siluet (usulan tampilan): zirah Dominion hampir hitam dan latar Ruined City biru gelap,
    // jadi tepi atas diterangi lebih kuat dan tepi samping lebih lemah agar siluet tetap terbaca.
    static void RimLight(Color32[] px, int w, int h)
    {
        var rim = new Color32(128, 138, 172, 255);
        var src = (Color32[])px.Clone();
        bool Empty(int x, int y) => x < 0 || y < 0 || x >= w || y >= h || src[y * w + x].a == 0;
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
            {
                var c = src[y * w + x]; if (c.a == 0) continue;
                float k = Empty(x, y - 1) ? 0.5f : (Empty(x - 1, y) || Empty(x + 1, y)) ? 0.3f : 0f;   // atas = y−1 (urutan atas-ke-bawah)
                if (k == 0f) continue;
                px[y * w + x] = new Color32((byte)Mathf.Lerp(c.r, rim.r, k), (byte)Mathf.Lerp(c.g, rim.g, k), (byte)Mathf.Lerp(c.b, rim.b, k), 255);
            }
    }

    // Tengah helm pada frame kecil (x piksel): rata-rata x piksel terisi di baris-baris teratas.
    static float HeadCenter(Color32[] px, int w, int h)
    {
        int top = -1;
        for (int y = 0; y < h && top < 0; y++) for (int x = 0; x < w; x++) if (px[y * w + x].a > 0) { top = y; break; }
        if (top < 0) return w * 0.5f;
        // Run terpanjang di 6 baris teratas = helm (antena radio atau tangan diabaikan).
        float sum = 0; int n = 0;
        for (int y = top; y < Mathf.Min(h, top + 6); y++)
        {
            int bestA = -1, bestLen = 0, runA = -1;
            for (int x = 0; x <= w; x++)
            {
                bool on = x < w && px[y * w + x].a > 0;
                if (on && runA < 0) runA = x;
                else if (!on && runA >= 0) { if (x - runA > bestLen) { bestLen = x - runA; bestA = runA; } runA = -1; }
            }
            if (bestLen > 0) { sum += bestA + bestLen * 0.5f; n++; }
        }
        return n > 0 ? sum / n : w * 0.5f;
    }

    public static string Move() { var log = new StringBuilder(); log.AppendLine(MoveSources(log)); return log.ToString(); }

    public static string Run()
    {
        var log = new StringBuilder();
        log.AppendLine(MoveSources(log));
        AssetDatabase.Refresh();
        if (!File.Exists(Art + Sheets[0].file)) return log.ToString();
        Directory.CreateDirectory(Out);
        foreach (var f in Directory.GetFiles(Out, "Soldier_*.png")) AssetDatabase.DeleteAsset(f.Replace('\\', '/'));

        // Skala acuan: Idle setinggi 64 px. Sheet lain mengikuti lebar helm Idle.
        float targetHelmet = 0f;
        var results = new List<(string path, Vector2 pivot)>();
        foreach (var (anim, file, n, checker, refFrame) in Sheets)
        {
            var img = Load(Art + file);
            if (checker) RemoveChecker(img);
            ClearSoft(img, 160);
            RemoveSpecks(img, img.w * img.h / 4000);
            var frames = Frames(img, n, log, anim);
            int helmet = HelmetWidth(img, frames[refFrame]);
            float scale;
            if (anim == "Idle")
            {
                int refH = 0; foreach (var fr in frames) refH = Mathf.Max(refH, fr.height);
                scale = TargetHeight / (float)refH;
                targetHelmet = helmet * scale;
            }
            else scale = targetHelmet / helmet;

            for (int i = 0; i < frames.Count; i++)
            {
                var c = frames[i];
                int w = Mathf.Max(1, Mathf.RoundToInt(c.width * scale)), h = Mathf.Max(1, Mathf.RoundToInt(c.height * scale));
                var px = Downscale(img, c, w, h);
                RimLight(px, w, h);
                string name = anim == "Aim" ? (i == 0 ? "Aim_0" : "Shoot_0") : anim == "Pose" ? (i == 0 ? "Hurt_0" : "Alert_0") : $"{anim}_{i}";
                string p = $"{Out}Soldier_{name}.png";
                Save(p, w, h, px);
                // Pivot: kaki (bawah), x = tengah helm. Frame mati memakai tengah gambar (badan rebah).
                float px0 = anim == "Death" && i > 0 ? w * 0.5f : HeadCenter(px, w, h);
                results.Add((p, new Vector2(px0 / w, 0f)));
            }
            log.AppendLine($"{anim}: {frames.Count} frame, helm {helmet} px asli, skala {scale:0.0000}, frame 0 → {Mathf.RoundToInt(frames[0].width * scale)}x{Mathf.RoundToInt(frames[0].height * scale)}");
        }

        AssetDatabase.Refresh();
        foreach (var (p, pivot) in results)
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(p);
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
            s.spritePivot = pivot;
            ti.SetTextureSettings(s);
            ti.SaveAndReimport();
        }
        log.AppendLine($"{results.Count} sprite di {Out}");
        return log.ToString();
    }

    /// <summary>Lembar pratinjau (×4) semua frame untuk diperiksa, disimpan di luar proyek.</summary>
    public static string Preview(string outPath)
    {
        var files = Directory.GetFiles(Out, "Soldier_*.png");
        System.Array.Sort(files);
        const int k = 4, cell = 110;
        int cols = 8, rows = (files.Length + cols - 1) / cols;
        int W = cols * cell * k, H = rows * cell * k;
        var sheet = new Color32[W * H];
        for (int i = 0; i < sheet.Length; i++) sheet[i] = new Color32(22, 24, 40, 255);
        for (int f = 0; f < files.Length; f++)
        {
            var img = Load(files[f]);
            int ox = (f % cols) * cell * k + 8, oy = (f / cols) * cell * k + 8;
            for (int y = 0; y < img.h; y++) for (int x = 0; x < img.w; x++)
                {
                    var c = img.Get(x, y); if (c.a == 0) continue;
                    for (int dy = 0; dy < k; dy++) for (int dx = 0; dx < k; dx++)
                        {
                            int X = ox + x * k + dx, Y = oy + y * k + dy;
                            if (X < W && Y < H) sheet[Y * W + X] = c;
                        }
                }
        }
        Save(outPath, W, H, sheet);
        return $"{files.Length} frame → {outPath}";
    }
}
