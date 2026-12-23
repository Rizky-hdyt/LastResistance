using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

// Merapikan gambar map: bintik putih, dither (titik selang-seling), dan noda 1-3 piksel dibersihkan, tata letak dan gaya pixel art tetap.
// Versi 1 (14 Desember 2026) hanya menghaluskan dither berkontras rendah. Versi 2 (23 Desember 2026, permintaan tim) juga membersihkan
// bintik berkontras tinggi: berkas cahaya, kaca, kabut, lantai, dan dinding.
//
// Semua langkah bekerja di piksel asli (map revisi digambar 2x: 1 piksel asli = blok 2 x 2):
// 1. Piksel cahaya setengah transparan yang terang (api, lampu, berkas cahaya) diratakan dengan blur kecil, alpha dikali Pudar.
// 2. Dither: piksel yang lebih terang atau lebih gelap daripada keempat tetangganya dan berulang rapat. Warna dasar dan warna cahayanya
//    dipisah, lalu digabung lagi menjadi pita cahaya rata bertingkat (Tingkat), jadi gambar di bawah cahaya tetap tajam.
// 3. Bintik tunggal dan noda 1-3 piksel di permukaan rata diganti warna sekitarnya.
// Yang tidak diubah: bintang di langit, huruf dan lambang, LED dan jendela menyala, deretan paku, kisi, rantai, dan garis.
//
// Cara pakai:  Run("pratinjau", "Lab/layer")  menulis hasil ke Logs/map tanpa mengubah Assets (saringan = regex nama file, boleh kosong)
//              Run("pasang")                  menimpa gambar di Assets
// Gambar asli disimpan sekali di _TinjauMap/cahaya_asli; menjalankan ulang selalu mulai dari salinan asli itu, kecuali file di Assets
// sudah diganti paket baru (hash berbeda dari hasil terakhir), maka file baru itu dianggap asli.
public static class HaluskanCahaya
{
    const string Maps = "Assets/_Project/Art/Environment/Maps/";
    const string Asli = "_TinjauMap/cahaya_asli/";
    const string Catatan = Asli + "hasil.txt";
    const string Pratinjau = "Logs/map/";
    const float Pudar = 0.6f;
    const float BedaMin = 6f;      // beda warna terkecil yang dianggap bintik
    const float Jarang = 0.18f;    // di bawah kepadatan ini bintik dihapus, di atasnya dijadikan pita cahaya
    const float Tingkat = 4f;      // jumlah tingkat pita cahaya
    const float RataNoda = 22f;    // permukaan dianggap rata bila 85% tepi noda berbeda paling banyak sekian
    const float KontrasHuruf = 90f;
    const float KontrasKisi = 35f; // deretan titik yang lebih samar dari ini adalah dither, bukan kisi
    const int Putaran = 3;
    const int Bingkai = 4;

    // Papan nama yang hurufnya sendiri berdither atau samar: piksel yang lolos ujinya tidak diubah.
    // Koordinat piksel file (kiri atas), dicocokkan ke awal path di dalam Maps.
    struct Papan
    {
        public string file; public int x, y, w, h; public System.Func<Color32, bool> uji;
        public Papan(string file, int x, int y, int w, int h, System.Func<Color32, bool> uji) { this.file = file; this.x = x; this.y = y; this.w = w; this.h = h; this.uji = uji; }
    }

    static readonly Papan[] PapanNama =
    {
        new Papan("Kota/3_level_main", 632, 20, 160, 66, c => c.r >= 170 && c.b >= 120 || c.r < 36 && c.b >= 40), // KOTA MASA DEPAN
        new Papan("Kota/3_level_main", 644, 64, 42, 20, c => c.r >= 150 && c.g < 110),    // AWAS di papan reklame
        new Papan("Kota/3_level_main", 3598, 290, 54, 42, c => c.g >= 80),                // 70% DISKON
        new Papan("Lab/layer", 1380, 402, 26, 14, c => c.r < 40),                         // BIO
        new Papan("Lab/Rahasia/layer0", 404, 115, 118, 18, c => true),                    // AKSES TERBATAS
        new Papan("Lab/Boss/layer0", 20, 296, 80, 18, c => true),                         // BIOHAZARD
        new Papan("Lab/Boss/layer0", 852, 296, 70, 18, c => true),                        // LEVEL-4
        new Papan("Pabrik/layer_2", 120, 172, 10, 14, c => c.r < 80),                     // tanda seru di tangki
        new Papan("Pabrik/layer_2", 195, 212, 10, 14, c => c.r < 80),
        new Papan("Pabrik/layer_2", 1305, 158, 10, 16, c => c.r < 80),
        new Papan("Pabrik/Arena/arena_", 912, 318, 36, 20, c => true),                          // EXIT
    };

    public static string Run(string mode = "pasang", string saring = "")
    {
        bool coba = mode == "pratinjau";
        if (!coba && EditorApplication.isPlayingOrWillChangePlaymode) return "Batal: Play mode sedang aktif.";
        var log = new StringBuilder();
        var hasil = File.Exists(Catatan)
            ? File.ReadAllLines(Catatan).Select(l => l.Split('\t')).Where(p => p.Length == 2).ToDictionary(p => p[0], p => p[1])
            : new Dictionary<string, string>();
        int total = 0;
        foreach (var f in Directory.GetFiles(Maps, "*.png", SearchOption.AllDirectories).Select(f => f.Replace('\\', '/')).OrderBy(f => f))
        {
            string file = Path.GetFileName(f);
            if (f.Contains("/Core/")) continue; // map Core belum dipakai (Final_CoreFacility disembunyikan)
            if (saring != "" && !System.Text.RegularExpressions.Regex.IsMatch(f, saring)) continue;
            bool objekHidup = f.Contains("/ObjekHidup/");
            if (!objekHidup && System.Text.RegularExpressions.Regex.IsMatch(file, @"_\d+frame")) continue; // sprite sheet pintu/palka/dll

            string rel = f.Substring(Maps.Length);
            string backup = Asli + rel;
            byte[] now = File.ReadAllBytes(f);
            byte[] src = File.Exists(backup) && hasil.TryGetValue(rel, out var h) && h == Hash(now) ? File.ReadAllBytes(backup) : now;

            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            tex.LoadImage(src);
            var px = tex.GetPixels32();
            int glow = px.Count(IsGlow);
            var outPx = Olah(px, tex.width, tex.height, glow >= 40, rel, out int rapi);
            bool perlu = glow >= 40 || rapi >= (objekHidup ? 1 : 100);
            if (perlu) tex.SetPixels32(outPx);
            byte[] bytes = perlu ? tex.EncodeToPNG() : src;
            Object.DestroyImmediate(tex);

            if (coba)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(Pratinjau + rel));
                File.WriteAllBytes(Pratinjau + rel, bytes);
            }
            else if (perlu)
            {
                if (src == now) { Directory.CreateDirectory(Path.GetDirectoryName(backup)); File.WriteAllBytes(backup, now); }
                hasil[rel] = Hash(bytes);
                File.WriteAllBytes(f, bytes);
                Catat(hasil); // langsung dicatat, supaya hasil yang terputus di tengah tidak dikira gambar asli baru
                AssetDatabase.ImportAsset(f);
            }
            else if (src != now) // hasil putaran lama dikembalikan ke gambar asli
            {
                File.WriteAllBytes(f, src); hasil.Remove(rel); Catat(hasil); AssetDatabase.ImportAsset(f);
            }
            if (!perlu) continue;
            if (!objekHidup) log.AppendLine($"{rel}: {glow} piksel cahaya, {rapi} piksel asli dirapikan");
            total++;
        }
        if (coba) return log + $"{total} pratinjau di {Pratinjau}";
        return log + $"{total} gambar dirapikan";
    }

    static void Catat(Dictionary<string, string> hasil)
    {
        Directory.CreateDirectory(Asli);
        File.WriteAllLines(Catatan, hasil.Select(p => p.Key + "\t" + p.Value));
    }

    // Objek yang hanya berupa titik lepas, sehingga terbaca sebagai bintik: piksel yang lolos ujinya dihapus.
    static readonly Papan[] TitikLepas =
    {
        new Papan("Kota/3_level_main", 1822, 172, 78, 144, c => c.r == 47 && c.g == 106 && c.b == 64), // jala hijau di perancah
    };

    // ---------- Alur satu gambar ----------

    static Color32[] Olah(Color32[] px, int w, int h, bool cahaya, string rel, out int count)
    {
        bool langit = rel.Contains("langit");
        int bs = BlockSize(px, w, h), nw = w / bs, nh = h / bs;
        var kecil = new Color32[nw * nh];
        for (int y = 0; y < nh; y++) for (int x = 0; x < nw; x++) kecil[y * nw + x] = px[y * bs * w + x * bs];
        var asal = kecil.Select(Pre).ToArray();
        var awal = cahaya ? RatakanCahaya(kecil, nw, nh, bs == 2 ? 1 : 2).Select(Pre).ToArray() : asal;

        foreach (var p in TitikLepas)
        {
            if (!rel.StartsWith(p.file)) continue;
            if (ReferenceEquals(awal, asal)) awal = (V[])asal.Clone();
            for (int y = (h - p.y - p.h) / bs; y < (h - p.y) / bs; y++) for (int x = p.x / bs; x < (p.x + p.w) / bs; x++)
            {
                int i = y * nw + x;
                if (!p.uji(kecil[i])) continue;
                V atas = asal[i + nw], bawah = asal[i - nw]; // tiang tegak dilanjutkan, selain itu kembali kosong
                awal[i] = atas.a <= bawah.a ? atas : bawah;
            }
        }

        // Bingkai 4 piksel supaya tepi gambar ikut dirapikan: kiri-kanan menyambung (layer yang diulang), atas-bawah mengulang baris tepi.
        int pw = nw + 2 * Bingkai, ph = nh + 2 * Bingkai;
        var n = new V[pw * ph];
        for (int y = 0; y < ph; y++) for (int x = 0; x < pw; x++)
            n[y * pw + x] = awal[Mathf.Clamp(y - Bingkai, 0, nh - 1) * nw + ((x - Bingkai) % nw + nw) % nw];

        var huruf = Huruf(n, pw, ph);
        foreach (var p in PapanNama)
        {
            if (!rel.StartsWith(p.file)) continue;
            for (int y = Mathf.Max(0, (h - p.y - p.h) / bs); y < Mathf.Min(nh, (h - p.y) / bs); y++) for (int x = p.x / bs; x < Mathf.Min(nw, (p.x + p.w) / bs); x++)
                huruf[(y + Bingkai) * pw + x + Bingkai] = kecil[y * nw + x].a > 0 && p.uji(kecil[y * nw + x]);
        }
        var peta = new Peta { langit = langit, awal = n, iso = Terpencil(n, pw, ph, huruf), huruf = huruf, daerah = new bool[pw * ph] };
        for (int k = 0; k < Putaran; k++)
        {
            n = HapusDither(n, pw, ph, peta);
            if (!langit) n = HapusNoda(n, pw, ph, peta);
        }

        count = 0;
        var outPx = (Color32[])px.Clone();
        for (int y = 0; y < nh; y++) for (int x = 0; x < nw; x++)
        {
            int i = y * nw + x; var v = n[(y + Bingkai) * pw + x + Bingkai];
            if (Dist(v, asal[i]) < 1f) continue;
            count++;
            var c = Warna(v);
            for (int by = 0; by < bs; by++) for (int bx = 0; bx < bs; bx++) outPx[(y * bs + by) * w + x * bs + bx] = c;
        }
        return outPx;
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

    static bool Eq(Color32 a, Color32 b) => a.r == b.r && a.g == b.g && a.b == b.b && a.a == b.a;

    // Warna premultiplied, jadi dither ke transparan bisa diperlakukan sama dengan dither padat.
    struct V
    {
        public float r, g, b, a;
        public V(float r, float g, float b, float a) { this.r = r; this.g = g; this.b = b; this.a = a; }
        public static V operator +(V p, V q) => new V(p.r + q.r, p.g + q.g, p.b + q.b, p.a + q.a);
        public static V operator -(V p, V q) => new V(p.r - q.r, p.g - q.g, p.b - q.b, p.a - q.a);
        public static V operator *(V p, float k) => new V(p.r * k, p.g * k, p.b * k, p.a * k);
        public float Terang => 0.35f * r + 0.45f * g + 0.2f * b + 0.5f * a;
    }

    static float Dist(V p, V q) { var d = p - q; return Mathf.Sqrt(d.r * d.r + d.g * d.g + d.b * d.b + d.a * d.a); }
    static V Pre(Color32 p) { float al = p.a / 255f; return new V(p.r * al, p.g * al, p.b * al, p.a); }
    static byte B(float v) => (byte)Mathf.Clamp(Mathf.RoundToInt(v), 0, 255);

    static Color32 Warna(V v)
    {
        if (v.a < 1f) return new Color32(0, 0, 0, 0);
        float k = 255f / v.a;
        return new Color32(B(v.r * k), B(v.g * k), B(v.b * k), B(v.a));
    }

    static V Batas(V v)
    {
        float a = Mathf.Clamp(v.a, 0f, 255f);
        return new V(Mathf.Clamp(v.r, 0f, a), Mathf.Clamp(v.g, 0f, a), Mathf.Clamp(v.b, 0f, a), a);
    }

    // ---------- 1. Piksel cahaya setengah transparan ----------

    static bool IsGlow(Color32 p) => p.a > 0 && p.a < 255 && Mathf.Max(p.r, Mathf.Max(p.g, p.b)) >= 100;

    static Color32[] RatakanCahaya(Color32[] px, int w, int h, int radius)
    {
        int n = w * h;
        var ch = new float[4][];
        for (int k = 0; k < 4; k++) ch[k] = new float[n];
        for (int i = 0; i < n; i++)
        {
            if (!IsGlow(px[i])) continue;
            float al = px[i].a / 255f;
            ch[0][i] = px[i].r * al; ch[1][i] = px[i].g * al; ch[2][i] = px[i].b * al; ch[3][i] = al;
        }
        Parallel.For(0, 4, k => { for (int p = 0; p < 2; p++) { Blur(ch[k], w, h, radius, 1, w); Blur(ch[k], h, w, radius, w, 1); } });

        var outPx = new Color32[n];
        for (int i = 0; i < n; i++)
        {
            var p = px[i];
            if (p.a == 255 || (p.a > 0 && !IsGlow(p))) { outPx[i] = p; continue; } // gambar padat dan bayangan/kabut gelap tetap
            float a = ch[3][i], al = a * Pudar;
            outPx[i] = al < 1.5f / 255f ? new Color32(0, 0, 0, 0) : new Color32(B(ch[0][i] / a), B(ch[1][i] / a), B(ch[2][i] / a), B(al * 255f));
        }
        return outPx;
    }

    // Blur kotak satu arah: len piksel per baris, step jarak antarpiksel, stride jarak antarbaris.
    static void Blur(float[] c, int len, int rows, int radius, int step, int stride)
    {
        var row = new float[len];
        for (int r = 0; r < rows; r++)
        {
            int o = r * stride;
            for (int x = 0; x < len; x++)
            {
                float s = 0f;
                for (int k = -radius; k <= radius; k++) { int xx = x + k; if (xx >= 0 && xx < len) s += c[o + xx * step]; }
                row[x] = s / (2 * radius + 1);
            }
            for (int x = 0; x < len; x++) c[o + x * step] = row[x];
        }
    }

    // ---------- 2. Dither dan bintik tunggal ----------

    static readonly int[] Lx = { -1, 1, -1, 1, -2, 2, 0, 0, -2, 2, -2, 2 };
    static readonly int[] Ly = { -1, -1, 1, 1, 0, 0, -2, 2, -2, -2, 2, 2 };
    static readonly float[] Bobot = { 0.125f, 0.25f, 0.25f, 0.25f, 0.125f }; // lebar 4: pas dengan pola dither 2 x 2 dan 4 x 4

    // Hal yang diingat dari gambar awal selama semua putaran.
    class Peta
    {
        public bool langit;
        public V[] awal;
        public sbyte[] iso;     // piksel terpencil di gambar awal
        public bool[] huruf;    // goresan huruf dan lambang: tidak pernah diubah
        public bool[] daerah;   // pernah berpola dither: sisa titiknya boleh dihapus walau tampak seperti kisi
    }

    // +1 = lebih terang, -1 = lebih gelap daripada keempat tetangganya
    static sbyte[] Terpencil(V[] n, int w, int h, bool[] huruf)
    {
        var iso = new sbyte[w * h];
        Parallel.For(1, h - 1, y =>
        {
            for (int x = 1; x < w - 1; x++)
            {
                int i = y * w + x, up = 0, dn = 0, ada = 0; float l = n[i].Terang;
                if (huruf[i]) continue;
                for (int k = 0; k < 4; k++)
                {
                    int j = i + (k == 0 ? -1 : k == 1 ? 1 : k == 2 ? -w : w);
                    if (huruf[j]) continue;
                    ada++;
                    if (Dist(n[i], n[j]) <= BedaMin) break;
                    if (l > n[j].Terang) up++; else dn++;
                }
                iso[i] = (sbyte)(ada < 2 ? 0 : up == ada ? 1 : dn == ada ? -1 : 0);
            }
        });
        return iso;
    }

    // Goresan = garis tipis sewarna (minimal 4 piksel, ada yang bersisian) yang sangat kontras terhadap sekitarnya, beserta piksel
    // sewarna yang menempel miring dan lubang di dalam huruf.
    static bool[] Huruf(V[] n, int w, int h)
    {
        var inti = new bool[w * h]; var hasil = new bool[w * h];
        Parallel.For(1, h - 1, y =>
        {
            var isi = new List<int>(4);
            for (int x = 1; x < w - 1; x++)
            {
                int i = y * w + x, sama = 0, beda = 0, lubang = 0;
                for (int k = 0; k < 4; k++)
                {
                    int j = i + (k == 0 ? -1 : k == 1 ? 1 : k == 2 ? -w : w);
                    float d = Dist(n[i], n[j]);
                    if (d < 12f) sama++;
                    else if (d > KontrasHuruf) { beda++; if (Lubang(n, w, h, j)) lubang++; }
                }
                if ((sama < 1 || beda < 2) && beda < 4) continue;
                if (sama >= 1 && lubang >= 2) continue; // diapit titik-titik: dither rapat, bukan huruf
                if (Gugus(n, w, h, x, y, 12f, isi) < 4) continue;
                if (sama == 0) // garis miring murni seperti ">"; pada dither, piksel sewarna di sekitarnya lebih rapat
                {
                    int rapat = 0;
                    for (int k = 0; k < 12; k++)
                    {
                        int xx = x + Lx[k], yy = y + Ly[k];
                        if (xx >= 0 && yy >= 0 && xx < w && yy < h && Dist(n[i], n[yy * w + xx]) < 60f) rapat++;
                    }
                    if (rapat > 3) continue;
                }
                inti[i] = true;
            }
        });
        Parallel.For(1, h - 1, y =>
        {
            for (int x = 1; x < w - 1; x++)
            {
                int i = y * w + x, apit = 0; bool tempel = false;
                if (inti[i]) { hasil[i] = true; continue; }
                for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++)
                {
                    int j = i + dy * w + dx;
                    if (!inti[j]) continue;
                    if (Dist(n[i], n[j]) < 50f) tempel = true;
                    else if ((dx == 0 || dy == 0) && Dist(n[i], n[j]) > KontrasHuruf) apit++;
                }
                hasil[i] = tempel || apit >= 3;
            }
        });
        return hasil;
    }

    // Satu piksel yang sangat kontras terhadap keempat tetangganya.
    static bool Lubang(V[] n, int w, int h, int j)
    {
        int x = j % w, y = j / w;
        if (x < 1 || y < 1 || x >= w - 1 || y >= h - 1) return false;
        return Dist(n[j], n[j - 1]) > KontrasHuruf && Dist(n[j], n[j + 1]) > KontrasHuruf && Dist(n[j], n[j - w]) > KontrasHuruf && Dist(n[j], n[j + w]) > KontrasHuruf;
    }

    static V[] HapusDither(V[] n, int w, int h, Peta peta)
    {
        var iso = Terpencil(n, w, h, peta.huruf);

        var pakai = new sbyte[w * h];
        Parallel.For(1, h - 1, y =>
        {
            for (int x = 1; x < w - 1; x++)
                if (iso[y * w + x] != 0 && Bintik(n, iso, w, h, x, y, peta)) pakai[y * w + x] = iso[y * w + x];
        });
        for (int y = 2; y < h - 2; y++) for (int x = 2; x < w - 2; x++)
            if (pakai[y * w + x] != 0 && Dukungan(n, pakai, w, h, x, y, 1e9f) >= 3)
                for (int dy = -2; dy <= 2; dy++) for (int dx = -2; dx <= 2; dx++) peta.daerah[(y + dy) * w + x + dx] = true;

        var hasil = (V[])n.Clone();
        Parallel.For(1, h - 1, y =>
        {
            for (int x = 1; x < w - 1; x++)
            {
                int i = y * w + x, s = pakai[i];
                if (peta.huruf[i]) continue;
                if (s == 0 && pakai[i - 1] == 0 && pakai[i + 1] == 0 && pakai[i - w] == 0 && pakai[i + w] == 0) continue;
                float nH = 0f, nL = 0f; var D = new V();
                for (int dy = -2; dy <= 2; dy++) for (int dx = -2; dx <= 2; dx++)
                {
                    int xx = x + dx, yy = y + dy, t = At(pakai, w, h, xx, yy);
                    if (t == 0) continue;
                    float b = Bobot[dx + 2] * Bobot[dy + 2]; int j = yy * w + xx;
                    if (t > 0) nH += b; else nL += b;
                    D += (n[j] - Tengah(n, j, w, peta.huruf)) * (t * b);
                }
                bool jarang = nH < Jarang && nL < Jarang;
                float q = Mathf.Round((nH >= nL ? nH : 1f - nL) * Tingkat) / Tingkat; // bagian yang terkena cahaya
                if (s != 0)
                {
                    if (jarang || (s > 0 ? q <= 0f : q >= 1f)) { hasil[i] = Terdekat(n, i, w, peta.huruf); continue; }
                    var lain = Tengah(n, i, w, peta.huruf);
                    hasil[i] = s > 0 ? lain + (n[i] - lain) * q : n[i] + (lain - n[i]) * q;
                }
                else if (!jarang)
                {
                    D = D * (1f / (nH + nL));
                    hasil[i] = Batas(nH >= nL ? n[i] + D * q : n[i] - D * (1f - q));
                }
            }
        });
        return hasil;
    }

    static int Dukungan(V[] n, sbyte[] iso, int w, int h, int x, int y, float beda)
    {
        int i = y * w + x, c = 0;
        for (int k = 0; k < 12; k++)
            if (At(iso, w, h, x + Lx[k], y + Ly[k]) == iso[i] && Dist(n[i], n[(y + Ly[k]) * w + x + Lx[k]]) < beda) c++;
        return c;
    }

    // Piksel padat di antara piksel kosong (atau sebaliknya) yang bersambung miring: anyaman pagar kawat, bukan cahaya.
    static bool Jaring(V[] n, int w, int i)
    {
        bool padat = n[i].a >= 254f;
        if (!padat && n[i].a > 1f) return false;
        int lawan = 0, miring = 0;
        for (int k = 0; k < 4; k++)
        {
            float a = n[i + (k == 0 ? -1 : k == 1 ? 1 : k == 2 ? -w : w)].a;
            if (padat ? a <= 1f : a >= 254f) lawan++;
            float d = n[i + (k == 0 ? -w - 1 : k == 1 ? -w + 1 : k == 2 ? w - 1 : w + 1)].a;
            if (padat ? d >= 254f : d <= 1f) miring++;
        }
        return lawan >= 2 && miring >= 1;
    }

    // Garis miring setebal 1 piksel: tetangga sejenisnya hanya berjajar di satu diagonal.
    static bool GarisMiring(V[] n, sbyte[] iso, int w, int h, int x, int y)
    {
        int i = y * w + x, semua = Dukungan(n, iso, w, h, x, y, 1e9f);
        for (int arah = -1; arah <= 1; arah += 2)
        {
            int dekat = 0, jauh = 0;
            for (int k = -2; k <= 2; k++)
            {
                if (k == 0 || At(iso, w, h, x + k, y + k * arah) != iso[i]) continue;
                if (Dist(n[i], n[(y + k * arah) * w + x + k]) >= 60f) continue;
                if (k == 1 || k == -1) dekat++; else jauh++;
            }
            if (dekat >= 1 && dekat + jauh >= 2 && semua - dekat - jauh <= 1) return true;
        }
        return false;
    }

    static bool Bintik(V[] n, sbyte[] iso, int w, int h, int x, int y, Peta peta)
    {
        int i = y * w + x, s = iso[i];
        if (peta.huruf[i]) return false;
        if (Jaring(n, w, i) || GarisMiring(n, iso, w, h, x, y)) return false;                 // pagar kawat, pegangan tangga, kilau kaca
        float kontras = Dist(n[i], Tengah(n, i, w, peta.huruf));
        if (kontras > KontrasHuruf && Dukungan(n, iso, w, h, x, y, 60f) < 5 && Goresan(n, iso, w, h, x, y)) return false; // huruf kecil
        if (Dukungan(n, iso, w, h, x, y, 1e9f) >= 3) return true;                             // pola dither
        if (peta.langit) return kontras < KontrasKisi;                                        // bintang tetap, titik samar gradasi langit dihapus
        if (Lampu(n[i]) && Sekitar(peta.iso, peta.awal, w, h, x, y, s) < 3) return false;     // LED, jendela menyala
        if (peta.daerah[i]) return true;                                                      // sisa pola dither
        bool melayang = true;                                                                 // debu: satu piksel sendirian di udara
        for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) if ((dx != 0 || dy != 0) && n[i + dy * w + dx].a > 0f) melayang = false;
        if (melayang) return true;
        if (n[i].a < 255 || n[i - 1].a < 255 || n[i + 1].a < 255 || n[i - w].a < 255 || n[i + w].a < 255) return false; // tepi siluet
        bool datar = At(iso, w, h, x - 2, y) == s && At(iso, w, h, x + 2, y) == s;
        bool tegak = At(iso, w, h, x, y - 2) == s && At(iso, w, h, x, y + 2) == s;
        if ((datar || tegak) && kontras >= KontrasKisi) return false;                         // kisi, rantai
        if (Gugus(n, w, h, x, y, 30f, new List<int>(4)) >= 3) return false;                   // garis miring
        return !Berulang(n, w, h, x, y, 5, 20f);                                              // deretan paku
    }

    static int At(sbyte[] a, int w, int h, int x, int y) => x < 1 || y < 1 || x >= w - 1 || y >= h - 1 ? 0 : a[y * w + x];

    // Warna tengah keempat tetangga. Bila ada garis datar/tegak lewat di bawah bintik, dipakai pasangan yang paling dekat ke warna bintik;
    // selain itu rata-rata dua yang di tengah.
    static V Tengah(V[] n, int i, int w, bool[] huruf)
    {
        if (huruf[i - 1] || huruf[i + 1] || huruf[i - w] || huruf[i + w]) // huruf di sebelahnya tidak ikut dihitung
        {
            var sisa = new List<V>(3);
            foreach (int j in new[] { i - 1, i + 1, i - w, i + w }) if (!huruf[j]) sisa.Add(n[j]);
            if (sisa.Count == 0) return n[i];
            sisa.Sort((p, q) => p.Terang.CompareTo(q.Terang));
            return sisa.Count == 2 ? (sisa[0] + sisa[1]) * 0.5f : sisa[sisa.Count / 2];
        }
        V l = n[i - 1], r = n[i + 1], u = n[i + w], d = n[i - w];
        if (Dist(l, r) < 12f && Dist(u, d) < 12f && Dist(l, u) > 20f) return Dist(n[i], l) < Dist(n[i], u) ? l : u;
        var t = new[] { l, r, u, d };
        System.Array.Sort(t, (p, q) => p.Terang.CompareTo(q.Terang));
        return (t[1] + t[2]) * 0.5f;
    }

    // Tetangga yang paling dekat ke warna tengah, supaya bintik diganti warna yang memang ada di gambar.
    static V Terdekat(V[] n, int i, int w, bool[] huruf)
    {
        var m = Tengah(n, i, w, huruf); var best = n[i]; float bd = float.MaxValue;
        for (int k = 0; k < 4; k++)
        {
            int j = i + (k == 0 ? -1 : k == 1 ? 1 : k == 2 ? -w : w); float d = Dist(n[j], m);
            if (!huruf[j] && d < bd) { bd = d; best = n[j]; }
        }
        return best;
    }

    static bool Lampu(V c)
    {
        float mx = Mathf.Max(c.r, Mathf.Max(c.g, c.b)), mn = Mathf.Min(c.r, Mathf.Min(c.g, c.b));
        return mx >= 100f && mx - mn >= 0.5f * mx;
    }

    // Ada goresan sewarna di dekatnya: piksel ini bagian dari huruf atau lambang.
    static bool Goresan(V[] n, sbyte[] iso, int w, int h, int x, int y)
    {
        int c = 0; var p = n[y * w + x];
        for (int yy = Mathf.Max(0, y - 2); yy <= Mathf.Min(h - 1, y + 2); yy++)
            for (int xx = Mathf.Max(0, x - 2); xx <= Mathf.Min(w - 1, x + 2); xx++)
                if (iso[yy * w + xx] == 0 && Dist(p, n[yy * w + xx]) < 20f) c++;
        return c >= 3;
    }

    static int Sekitar(sbyte[] iso, V[] n, int w, int h, int x, int y, int s)
    {
        int c = 0;
        for (int dy = -3; dy <= 3; dy++) for (int dx = -3; dx <= 3; dx++)
            if ((dx != 0 || dy != 0) && At(iso, w, h, x + dx, y + dy) == s && Dist(n[y * w + x], n[(y + dy) * w + x + dx]) < 60f) c++;
        // Titik berjarak tetap 4 piksel = dither paling jarang
        int i = y * w + x, empat = 0;
        if (At(iso, w, h, x - 4, y) == s && Dist(n[i], n[i - 4]) < 60f) empat++;
        if (At(iso, w, h, x + 4, y) == s && Dist(n[i], n[i + 4]) < 60f) empat++;
        if (At(iso, w, h, x, y - 4) == s && Dist(n[i], n[i - 4 * w]) < 60f) empat++;
        if (At(iso, w, h, x, y + 4) == s && Dist(n[i], n[i + 4 * w]) < 60f) empat++;
        return empat >= 2 ? c + 3 : c;
    }

    // Berulang dengan jarak tetap minimal empat kali (paku, celah ventilasi); jarak 4 adalah pola dither.
    static bool Berulang(V[] n, int w, int h, int x, int y, int mulai, float beda)
    {
        int i = y * w + x;
        for (int arah = 0; arah < 2; arah++)
        {
            int pos = arah == 0 ? x : y, len = arah == 0 ? w : h, o = arah == 0 ? 1 : w;
            for (int k = mulai; k <= 16; k++)
            {
                if (k == 4) continue;
                int kiri = 0, kanan = 0;
                while (kiri < 3 && pos - (kiri + 1) * k >= 0 && Dist(n[i], n[i - (kiri + 1) * k * o]) < beda) kiri++;
                while (kanan < 3 && pos + (kanan + 1) * k < len && Dist(n[i], n[i + (kanan + 1) * k * o]) < beda) kanan++;
                if (kiri + kanan < 3) continue;
                if (pos - 4 >= 0 && pos + 4 < len && mulai > 4 && Dist(n[i], n[i - 4 * o]) < beda && Dist(n[i], n[i + 4 * o]) < beda) continue;
                return true;
            }
        }
        return false;
    }

    // Banyaknya piksel sewarna yang bersambung (8 arah), berhenti di 4.
    static int Gugus(V[] n, int w, int h, int x, int y, float beda, List<int> isi)
    {
        isi.Clear(); isi.Add(y * w + x);
        for (int k = 0; k < isi.Count && isi.Count < 4; k++)
        {
            int cx = isi[k] % w, cy = isi[k] / w;
            for (int yy = Mathf.Max(0, cy - 1); yy <= Mathf.Min(h - 1, cy + 1); yy++)
                for (int xx = Mathf.Max(0, cx - 1); xx <= Mathf.Min(w - 1, cx + 1); xx++)
                {
                    int j = yy * w + xx;
                    if (isi.Count < 4 && Dist(n[isi[0]], n[j]) < beda && !isi.Contains(j)) isi.Add(j);
                }
        }
        return isi.Count;
    }

    // ---------- 3. Noda 1-3 piksel di permukaan rata (lantai, dinding, kaca) ----------

    static V[] HapusNoda(V[] n, int w, int h, Peta peta)
    {
        var hasil = (V[])n.Clone();
        Parallel.For(3, h - 3, y =>
        {
            var isi = new List<int>(4); var tepi = new List<V>(24);
            for (int x = 3; x < w - 3; x++)
            {
                int i = y * w + x;
                if (n[i].a < 255 || peta.huruf[i] || Lampu(n[i]) || Gugus(n, w, h, x, y, 8f, isi) > 3) continue;
                tepi.Clear(); bool padat = true;
                foreach (int j in isi) if (j / w < 1 || j / w >= h - 1 || j % w < 1 || j % w >= w - 1) padat = false;
                if (!padat) continue;
                foreach (int j in isi)
                    for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++)
                    {
                        int q = j + dy * w + dx;
                        if (isi.Contains(q)) continue;
                        if (n[q].a < 255) padat = false;
                        tepi.Add(n[q]);
                    }
                if (!padat) continue;
                tepi.Sort((p, q) => p.Terang.CompareTo(q.Terang));
                var m = tepi[tepi.Count / 2]; int rata = 0;
                foreach (var t in tepi) if (Dist(t, m) <= RataNoda) rata++;
                if (rata >= tepi.Count * 0.85f && Dist(n[i], m) >= 4f && !DekatGoresan(n, w, h, x, y) && !Berulang(n, w, h, x, y, 2, 8f)) hasil[i] = m;
            }
        });
        return hasil;
    }

    // Noda sewarna dengan goresan di dekatnya: tanda hubung, titik, atau potongan huruf.
    static bool DekatGoresan(V[] n, int w, int h, int x, int y)
    {
        int i = y * w + x, c = 0; var isi = new List<int>(4);
        for (int yy = Mathf.Max(0, y - 3); yy <= Mathf.Min(h - 1, y + 3); yy++)
            for (int xx = Mathf.Max(0, x - 4); xx <= Mathf.Min(w - 1, x + 4); xx++)
                if (Dist(n[i], n[yy * w + xx]) < 10f && Gugus(n, w, h, xx, yy, 8f, isi) >= 4 && ++c >= 3) return true;
        return false;
    }

    static string Hash(byte[] data)
    {
        using (var md5 = System.Security.Cryptography.MD5.Create())
            return System.BitConverter.ToString(md5.ComputeHash(data)).Replace("-", "");
    }
}
