using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

// Latar parallax Ruined City: hapus pola kotak-kotak "transparan palsu", lalu pecah jadi 3 lapisan.
// Resolusi asli dipertahankan (PPU 32 → 1 piksel gambar = 1 piksel layar dasar 640×360). File asli tidak diubah.
public static class ProcessBackground
{
    const string Src = "Assets/_Project/Art/Environment/RuinedCity/Pixel Art Post-Apocalyptic Sunset Layers.png";
    const string Out = "Assets/_Project/Art/Environment/RuinedCity/Prototype32/";

    static bool IsChecker(Color32 c)
    {
        int max = Mathf.Max(c.r, Mathf.Max(c.g, c.b)), min = Mathf.Min(c.r, Mathf.Min(c.g, c.b));
        return min > 175 && max - min < 30; // abu-abu terang / putih, tidak berwarna
    }

    public static string Run()
    {
        var log = new StringBuilder();
        var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        tex.LoadImage(File.ReadAllBytes(Src));
        int w = tex.width, h = tex.height;
        var px = tex.GetPixels32(); // baris 0 = bawah
        Object.DestroyImmediate(tex);

        // Flood fill dari semua tepi gambar melalui piksel kotak-kotak.
        var seen = new bool[w * h];
        var q = new Queue<int>();
        void Try(int x, int y)
        {
            if (x < 0 || y < 0 || x >= w || y >= h) return;
            int i = y * w + x;
            if (seen[i]) return;
            seen[i] = true;
            if (!IsChecker(px[i])) return;
            px[i] = new Color32(0, 0, 0, 0);
            q.Enqueue(i);
        }
        for (int x = 0; x < w; x++) { Try(x, 0); Try(x, h - 1); }
        for (int y = 0; y < h; y++) { Try(0, y); Try(w - 1, y); }
        int removed = 0;
        while (q.Count > 0)
        {
            int i = q.Dequeue(); removed++;
            int x = i % w, y = i / w;
            Try(x + 1, y); Try(x - 1, y); Try(x, y + 1); Try(x, y - 1);
        }
        log.AppendLine($"Piksel latar palsu dihapus (dari tepi): {removed} dari {w * h}");

        // Tahap 2: area kotak-kotak yang tertutup (di antara kabel, lubang jendela) tidak tersambung ke tepi.
        // Hapus setiap kelompok piksel kotak-kotak yang cukup besar; sorotan kecil di dalam gambar tetap aman.
        const int MinRegion = 150;
        var visited = new bool[w * h];
        int enclosedRegions = 0, enclosedPixels = 0;
        var comp = new List<int>();
        for (int start0 = 0; start0 < w * h; start0++)
        {
            if (visited[start0] || px[start0].a == 0 || !IsChecker(px[start0])) continue;
            comp.Clear();
            var cq = new Queue<int>();
            visited[start0] = true; cq.Enqueue(start0);
            while (cq.Count > 0)
            {
                int i = cq.Dequeue(); comp.Add(i);
                int x = i % w, y = i / w;
                foreach (var (nx, ny) in new[] { (x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1) })
                {
                    if (nx < 0 || ny < 0 || nx >= w || ny >= h) continue;
                    int j = ny * w + nx;
                    if (visited[j] || px[j].a == 0 || !IsChecker(px[j])) continue;
                    visited[j] = true; cq.Enqueue(j);
                }
            }
            if (comp.Count < MinRegion) continue;
            foreach (int i in comp) px[i] = new Color32(0, 0, 0, 0);
            enclosedRegions++; enclosedPixels += comp.Count;
        }
        log.AppendLine($"Area tertutup dihapus: {enclosedRegions} kelompok, {enclosedPixels} piksel");

        // Baris yang hampir kosong memisahkan lapisan.
        var rowFilled = new bool[h];
        for (int y = 0; y < h; y++)
        {
            int n = 0;
            for (int x = 0; x < w; x++) if (px[y * w + x].a > 0) n++;
            rowFilled[y] = n > w * 0.02f;
        }
        var bands = new List<(int y0, int y1)>();
        int start = -1;
        for (int y = 0; y <= h; y++)
        {
            bool f = y < h && rowFilled[y];
            if (f && start < 0) start = y;
            else if (!f && start >= 0) { if (y - start > 40) bands.Add((start, y)); start = -1; }
        }
        bands.Reverse(); // urutan dari atas gambar: langit (jauh) → tengah → depan
        log.AppendLine("Lapisan terdeteksi: " + bands.Count);

        for (int b = 0; b < bands.Count; b++)
        {
            var (y0, y1) = bands[b];
            int bh = y1 - y0;
            var outTex = new Texture2D(w, bh, TextureFormat.RGBA32, false);
            var o = new Color32[w * bh];
            for (int y = 0; y < bh; y++) for (int x = 0; x < w; x++) o[y * w + x] = px[(y0 + y) * w + x];
            outTex.SetPixels32(o);
            string path = $"{Out}BG_Layer_{b + 1}.png";
            File.WriteAllBytes(path, outTex.EncodeToPNG());
            Object.DestroyImmediate(outTex);
            log.AppendLine($"BG_Layer_{b + 1}: {w}x{bh} px = {w / 32f:0.##} x {bh / 32f:0.##} tile");
        }

        AssetDatabase.Refresh();
        for (int b = 0; b < bands.Count; b++)
        {
            string path = $"{Out}BG_Layer_{b + 1}.png";
            var ti = (TextureImporter)AssetImporter.GetAtPath(path);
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
            s.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            ti.SetTextureSettings(s);
            ti.SaveAndReimport();
        }
        return log.ToString();
    }
}
