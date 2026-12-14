using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

// Revisi 14 Desember 2026 (permintaan tim): piksel putih berbintik dan gradasi titik-titik (dither) di sekitar benda bercahaya
// (lampu, api, berkas cahaya, LED) dipudarkan.
// Yang diubah hanya piksel cahaya: setengah transparan dan terang (kanal tertinggi >= 100). Piksel gambar yang padat, serta
// bayangan dan kabut gelap yang setengah transparan, tidak disentuh. Piksel cahaya diratakan dengan blur kotak 5 x 5 dua kali
// (dither dan bintik putih tunggal hilang menjadi gradasi halus), lalu alpha-nya dikali Pudar.
// Tambahan (permintaan tim, 14 Desember 2026): dither/bintik gradasi di bangunan dan objek lain (piksel padat) juga dihaluskan.
// Map revisi digambar 2x (1 piksel asli = blok 2 x 2), jadi dither dicari di ukuran asli. Piksel dither = piksel padat yang
// berbeda dari keempat tetangganya, minimal tiga di antaranya tipis (jarak RGB 6..50, atau ..72 bila salah satu warna cerah jenuh): papan catur dan bintik tunggal. Piksel itu
// diganti rata-rata 5 x 5 tetangga yang warnanya mirip (jarak <= BedaDither), dua putaran, asal ada minimal 3 bintik dalam 5 x 5. Garis 1 piksel, tepi, outline, dan
// detail berkontras tinggi (LED, bintang, huruf papan nama) tidak berubah.
// Gambar yang diproses: layer map revisi 5 (Art/Environment/Maps, bukan sprite sheet pintu/palka) dan semua frame objek hidup
// (api, cairan, lendir, listrik, cahaya_*). Gambar asli disimpan sekali di _TinjauMap/cahaya_asli; menjalankan ulang selalu mulai dari salinan asli itu,
// kecuali file di Assets sudah diganti paket baru (hash berbeda dari hasil terakhir), maka file baru itu dianggap asli.
public static class HaluskanCahaya
{
    const string Maps = "Assets/_Project/Art/Environment/Maps/";
    const string Asli = "_TinjauMap/cahaya_asli/";
    const string Catatan = Asli + "hasil.txt";
    const float Pudar = 0.6f;
    const int Radius = 2;
    const float BedaDither = 50f;      // dither gradasi = dua warna berdekatan; huruf kecil dan outline lebih kontras
    const float BedaDitherCerah = 72f; // bila salah satu warna cerah dan jenuh (cairan tabung, cahaya), beda boleh lebih besar

    public static string Run()
    {
        var log = new StringBuilder();
        var hasil = File.Exists(Catatan)
            ? File.ReadAllLines(Catatan).Select(l => l.Split('\t')).Where(p => p.Length == 2).ToDictionary(p => p[0], p => p[1])
            : new Dictionary<string, string>();
        int total = 0;
        foreach (var f in Directory.GetFiles(Maps, "*.png", SearchOption.AllDirectories).Select(f => f.Replace('\\', '/')).OrderBy(f => f))
        {
            string file = Path.GetFileName(f);
            bool objekHidup = f.Contains("/ObjekHidup/");
            if (!objekHidup && System.Text.RegularExpressions.Regex.IsMatch(file, @"_\d+frame")) continue; // sprite sheet pintu/palka/dll

            string rel = f.Substring(Maps.Length);
            string backup = Asli + rel;
            byte[] now = File.ReadAllBytes(f);
            string nowHash = Hash(now);
            byte[] src;
            if (File.Exists(backup) && hasil.TryGetValue(rel, out var h) && h == nowHash) src = File.ReadAllBytes(backup);
            else src = now; // belum pernah diproses, atau sudah diganti file paket baru

            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            tex.LoadImage(src);
            var px = tex.GetPixels32();
            int glow = px.Count(IsGlow);
            int nDither = 0;
            var smooth = Dedither(px, tex.width, tex.height, out nDither);
            if (glow < 40 && nDither < (objekHidup ? 1 : 100))
            {
                // Tidak perlu diproses (lagi): hasil putaran lama dikembalikan ke gambar asli.
                if (src != now) { File.WriteAllBytes(f, src); hasil.Remove(rel); AssetDatabase.ImportAsset(f); log.AppendLine($"{rel}: dikembalikan ke asli"); }
                Object.DestroyImmediate(tex);
                continue;
            }

            if (src == now) { Directory.CreateDirectory(Path.GetDirectoryName(backup)); File.WriteAllBytes(backup, now); }
            var outPx = glow >= 40 ? Process(smooth, tex.width, tex.height) : smooth;
            tex.SetPixels32(outPx);
            var bytes = tex.EncodeToPNG();
            File.WriteAllBytes(f, bytes);
            hasil[rel] = Hash(bytes);
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(f);
            log.AppendLine($"{rel}: {glow} piksel cahaya transparan, {nDither} piksel dither padat dihaluskan");
            total++;
        }
        Directory.CreateDirectory(Asli);
        File.WriteAllLines(Catatan, hasil.Select(p => p.Key + "\t" + p.Value));
        log.AppendLine($"{total} gambar diproses (pudar {Pudar}, blur {2 * Radius + 1}x{2 * Radius + 1} dua kali)");
        return log.ToString();
    }

    static float Dist(Color32 a, Color32 b)
    {
        float dr = a.r - b.r, dg = a.g - b.g, db = a.b - b.b;
        return Mathf.Sqrt(dr * dr + dg * dg + db * db);
    }

    // Ukuran blok: 2 bila hampir semua blok 2 x 2 bergambar seragam (gambar paket diperbesar 2x), selain itu 1.
    static int BlockSize(Color32[] px, int w, int h)
    {
        if (w % 2 != 0 || h % 2 != 0) return 1;
        int same = 0, all = 0;
        for (int y = 0; y < h; y += 2)
            for (int x = 0; x < w; x += 2)
            {
                var p = px[y * w + x];
                if (p.a == 0) continue;
                all++;
                if (Eq(p, px[y * w + x + 1]) && Eq(p, px[(y + 1) * w + x]) && Eq(p, px[(y + 1) * w + x + 1])) same++;
            }
        return all > 0 && same >= all * 0.98f ? 2 : 1;
    }

    static bool Colorful(Color32 c)
    {
        int mx = Mathf.Max(c.r, Mathf.Max(c.g, c.b)), mn = Mathf.Min(c.r, Mathf.Min(c.g, c.b));
        return mx >= 90 && (mx - mn) >= 0.35f * mx;
    }

    static float Limit(Color32 a, Color32 b) => Colorful(a) || Colorful(b) ? BedaDitherCerah : BedaDither;

    static bool Eq(Color32 a, Color32 b) => a.r == b.r && a.g == b.g && a.b == b.b && a.a == b.a;

    static Color32[] Dedither(Color32[] px, int w, int h, out int count)
    {
        int bs = BlockSize(px, w, h), nw = w / bs, nh = h / bs;
        var nat = new Color32[nw * nh];
        for (int y = 0; y < nh; y++) for (int x = 0; x < nw; x++) nat[y * nw + x] = px[y * bs * w + x * bs];
        var changed = new bool[nw * nh];
        count = 0;
        for (int pass = 0; pass < 2; pass++)
        {
            var next = (Color32[])nat.Clone();
            var speck = new bool[nw * nh];
            for (int y = 1; y < nh - 1; y++)
                for (int x = 1; x < nw - 1; x++)
                {
                    int i = y * nw + x;
                    var p = nat[i];
                    if (p.a < 255) continue;
                    // Berbeda dari keempat tetangga (bukan bagian garis/huruf: garis selalu punya tetangga sewarna), dan minimal
                    // tiga perbedaannya tipis (dither, bukan outline).
                    int differ = 0, soft = 0;
                    foreach (int j in new[] { i - 1, i + 1, i - nw, i + nw })
                    {
                        var q = nat[j];
                        if (q.a < 255) continue;
                        float d = Dist(p, q);
                        if (d > 6f) differ++;
                        if (d > 6f && d <= Limit(p, q)) soft++;
                    }
                    speck[i] = differ == 4 && soft >= 3;
                }
            // Dither selalu berulang rapat: minimal 3 bintik dalam 5 x 5. Bintik tunggal (paku, lubang huruf B/8, LED) tetap.
            for (int y = 1; y < nh - 1; y++)
                for (int x = 1; x < nw - 1; x++)
                {
                    int i = y * nw + x;
                    if (!speck[i]) continue;
                    int near = 0;
                    for (int dy = -2; dy <= 2; dy++)
                        for (int dx = -2; dx <= 2; dx++)
                        {
                            int xx = x + dx, yy = y + dy;
                            if (xx >= 0 && yy >= 0 && xx < nw && yy < nh && speck[yy * nw + xx]) near++;
                        }
                    if (near < 3) continue;
                    var p = nat[i];
                    float r = 0, g = 0, b = 0; int n = 0;
                    for (int dy = -2; dy <= 2; dy++)
                        for (int dx = -2; dx <= 2; dx++)
                        {
                            int xx = x + dx, yy = y + dy;
                            if (xx < 0 || yy < 0 || xx >= nw || yy >= nh) continue;
                            var q = nat[yy * nw + xx];
                            if (q.a < 255 || Dist(p, q) > Limit(p, q)) continue;
                            r += q.r; g += q.g; b += q.b; n++;
                        }
                    next[i] = new Color32((byte)Mathf.RoundToInt(r / n), (byte)Mathf.RoundToInt(g / n), (byte)Mathf.RoundToInt(b / n), 255);
                    if (!changed[i]) { changed[i] = true; count++; }
                }
            nat = next;
        }
        var outPx = (Color32[])px.Clone();
        for (int y = 0; y < nh; y++)
            for (int x = 0; x < nw; x++)
            {
                int i = y * nw + x;
                if (!changed[i]) continue;
                for (int by = 0; by < bs; by++) for (int bx = 0; bx < bs; bx++)
                {
                    int k = (y * bs + by) * w + x * bs + bx;
                    if (outPx[k].a == 255) outPx[k] = nat[i];
                }
            }
        return outPx;
    }

    static bool IsGlow(Color32 p) => p.a > 0 && p.a < 255 && Mathf.Max(p.r, Mathf.Max(p.g, p.b)) >= 100;

    static Color32[] Process(Color32[] px, int w, int h)
    {
        int n = w * h;
        var r = new float[n]; var g = new float[n]; var b = new float[n]; var a = new float[n];
        for (int i = 0; i < n; i++)
        {
            if (!IsGlow(px[i])) continue;
            float al = px[i].a / 255f;
            r[i] = px[i].r * al; g[i] = px[i].g * al; b[i] = px[i].b * al; a[i] = al; // premultiplied
        }
        for (int pass = 0; pass < 2; pass++)
            foreach (var ch in new[] { r, g, b, a }) { BlurH(ch, w, h); BlurV(ch, w, h); }

        var outPx = new Color32[n];
        for (int i = 0; i < n; i++)
        {
            var p = px[i];
            bool keep = p.a == 255 || (p.a > 0 && !IsGlow(p)); // gambar padat dan bayangan/kabut gelap tetap
            if (keep) { outPx[i] = p; continue; }
            float al = a[i] * Pudar;
            if (al < 1.5f / 255f) { outPx[i] = new Color32(0, 0, 0, 0); continue; }
            outPx[i] = new Color32(
                (byte)Mathf.Clamp(Mathf.RoundToInt(r[i] / a[i]), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt(g[i] / a[i]), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt(b[i] / a[i]), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt(al * 255f), 0, 255));
        }
        return outPx;
    }

    static void BlurH(float[] c, int w, int h)
    {
        var row = new float[w];
        for (int y = 0; y < h; y++)
        {
            int o = y * w;
            for (int x = 0; x < w; x++)
            {
                float s = 0f;
                for (int k = -Radius; k <= Radius; k++) { int xx = x + k; if (xx >= 0 && xx < w) s += c[o + xx]; }
                row[x] = s / (2 * Radius + 1);
            }
            System.Array.Copy(row, 0, c, o, w);
        }
    }

    static void BlurV(float[] c, int w, int h)
    {
        var col = new float[h];
        for (int x = 0; x < w; x++)
        {
            for (int y = 0; y < h; y++)
            {
                float s = 0f;
                for (int k = -Radius; k <= Radius; k++) { int yy = y + k; if (yy >= 0 && yy < h) s += c[yy * w + x]; }
                col[y] = s / (2 * Radius + 1);
            }
            for (int y = 0; y < h; y++) c[y * w + x] = col[y];
        }
    }

    static string Hash(byte[] data)
    {
        using (var md5 = System.Security.Cryptography.MD5.Create())
            return System.BitConverter.ToString(md5.ComputeHash(data)).Replace("-", "");
    }
}
