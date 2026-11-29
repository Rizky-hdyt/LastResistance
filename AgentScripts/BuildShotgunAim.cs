// TIDAK DIPAKAI LAGI (Revisi 20): sprite bidik shotgun resmi ada di "Assets/rex_bidik_5_arah shotgun" dan disalin oleh
// ProcessRexAim5. Skrip ini hanya cadangan untuk membuat pose senjata panjang dari pose rifle bila sprite resmi tidak ada.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

// Sprite bidik 5 arah untuk shotgun, dibuat dari pose rifle (Aim5/Rex_AimUpper_Rifle_*): postur dua tangan sama.
// 1. Piksel rifle = piksel yang berbeda dari pose pistol (badan dan kepala sama persis), bukan kulit tangan, dan berada di
//    pita sepanjang sumbu laras (dari titik moncong info_bidik_rifle.json ke belakang). Piksel itu dihapus.
// 2. Shotgun_World (34 × 9 px) diputar sesuai arah pose (nearest), popornya di tempat popor rifle, lalu digambar hanya di
//    piksel kosong/terhapus, sehingga tangan tetap di depan senjata (memegang pompa dan pegangan).
// 3. Lubang kecil yang tersisa di dalam badan ditambal warna tetangga. Titik moncong baru disimpan untuk data senjata.
public static class BuildShotgunAim
{
    const string Dir = "Assets/_Project/Art/Characters/Rex/Pixel/Aim5/";
    const string Gun = "Assets/_Project/Art/Weapons/Prototype32/Shotgun_World.png";
    static readonly float[] Angles = { 90f, 45f, 0f, -45f, -90f };
    // Titik moncong rifle (px, dari kiri atas) per pose, dari Assets/rex_bidik_5_arah/info_bidik_rifle.json.
    static readonly Vector2[] RifleMuzzle = { new Vector2(65, 5), new Vector2(74, 12), new Vector2(83, 35), new Vector2(77, 62), new Vector2(62, 79) };
    const int GunBarrelRow = 2, GunMuzzleX = 33;
    const float RifleLength = 40f; // panjang rifle di pose (sama dengan Rifle_World), dari moncong ke ujung popor

    class Img
    {
        public int w, h; public Color32[] px; // y = 0 atas
        public static Img Load(string p)
        {
            var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); t.LoadImage(File.ReadAllBytes(p));
            var raw = t.GetPixels32(); var i = new Img { w = t.width, h = t.height, px = new Color32[raw.Length] };
            for (int y = 0; y < i.h; y++) for (int x = 0; x < i.w; x++) i.px[y * i.w + x] = raw[(i.h - 1 - y) * i.w + x];
            Object.DestroyImmediate(t); return i;
        }
        public Color32 Get(int x, int y) => x < 0 || y < 0 || x >= w || y >= h ? new Color32(0, 0, 0, 0) : px[y * w + x];
        public void Save(string p)
        {
            var raw = new Color32[px.Length];
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) raw[(h - 1 - y) * w + x] = px[y * w + x];
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false); t.SetPixels32(raw); t.Apply();
            File.WriteAllBytes(p, t.EncodeToPNG()); Object.DestroyImmediate(t);
        }
    }

    static bool Skin(Color32 c) => c.a > 0 && c.r >= 120 && c.r > c.b + 45 && c.r > c.g + 22;
    static bool Same(Color32 a, Color32 b) => a.a == b.a && (a.a == 0 || (a.r == b.r && a.g == b.g && a.b == b.b));

    public static string Run(float bandHalf, float stockExtra, float magazineReach, float axisReach)
    {
        var log = new StringBuilder();
        var gun = Img.Load(Gun);
        var muzzles = new Vector2[5];
        for (int i = 0; i < 5; i++)
        {
            var rifle = Img.Load($"{Dir}Rex_AimUpper_Rifle_{i}.png");
            var pistol = Img.Load($"{Dir}Rex_AimUpper_Pistol_{i}.png");
            float a = Angles[i] * Mathf.Deg2Rad;
            var d = new Vector2(Mathf.Cos(a), -Mathf.Sin(a));   // arah laras nominal (koordinat gambar, y ke bawah)
            var M = RifleMuzzle[i] + new Vector2(0.5f, 0.5f);
            // Sumbu rifle sebenarnya (gambar sumber tidak selalu tepat 45°/90°): arah utama (PCA) piksel laras di belakang moncong.
            {
                var pts = new List<Vector2>();
                for (int y = 0; y < rifle.h; y++)
                    for (int x = 0; x < rifle.w; x++)
                    {
                        var c = rifle.Get(x, y);
                        if (c.a == 0 || Skin(c)) continue;
                        var p = new Vector2(x + 0.5f, y + 0.5f) - M;
                        float t = Vector2.Dot(p, -d), v = Vector2.Dot(p, new Vector2(-d.y, d.x));
                        if (t > 0f && t < axisReach && Mathf.Abs(v) < 2.5f + t * 0.25f) pts.Add(p);
                    }
                if (pts.Count > 8)
                {
                    var mean = new Vector2(pts.Average(p => p.x), pts.Average(p => p.y));
                    float sxx = pts.Sum(p => (p.x - mean.x) * (p.x - mean.x)), syy = pts.Sum(p => (p.y - mean.y) * (p.y - mean.y)), sxy = pts.Sum(p => (p.x - mean.x) * (p.y - mean.y));
                    float ang = 0.5f * Mathf.Atan2(2f * sxy, sxx - syy);
                    var axis = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                    if (Vector2.Dot(axis, d) < 0f) axis = -axis;
                    if ((i == 0 || i == 4) && Vector2.Angle(axis, d) < 25f) d = axis.normalized; // hanya pose tegak yang miring di sumber
                }
            }
            var n = new Vector2(-d.y, d.x);                      // "bawah" senjata
            log.Append($"[sudut {Mathf.Atan2(-d.y, d.x) * Mathf.Rad2Deg:0.0}°] ");

            // 1. Topeng rifle.
            var o = new Img { w = rifle.w, h = rifle.h, px = (Color32[])rifle.px.Clone() };
            var erased = new bool[o.px.Length];
            float stockT = 0f;
            for (int y = 0; y < o.h; y++)
                for (int x = 0; x < o.w; x++)
                {
                    var c = rifle.Get(x, y);
                    if (c.a == 0 || Same(c, pistol.Get(x, y)) || Skin(c)) continue;
                    var p = new Vector2(x + 0.5f, y + 0.5f) - M;
                    float t = Vector2.Dot(p, -d), v = Vector2.Dot(p, n);
                    if (t < -1.5f || t > RifleLength + 1f || v < -bandHalf || v > bandHalf + (t < magazineReach ? 9f : 3f)) continue; // + magazine/pegangan di bawah laras
                    o.px[y * o.w + x] = new Color32(0, 0, 0, 0);
                    erased[y * o.w + x] = true;
                    stockT = Mathf.Max(stockT, t);
                }

            // 1b. Bintik berwarna kulit yang kecil dan terpisah di area laras = detail rifle, bukan tangan: ikut dihapus.
            {
                var seen = new bool[o.px.Length];
                for (int k0 = 0; k0 < o.px.Length; k0++)
                {
                    if (seen[k0] || !Skin(o.px[k0])) continue;
                    var comp = new List<int>(); var st = new Stack<int>(); st.Push(k0); seen[k0] = true;
                    while (st.Count > 0)
                    {
                        int k = st.Pop(); comp.Add(k); int x = k % o.w, y = k / o.w;
                        for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++)
                            {
                                int nx = x + dx, ny = y + dy; if (nx < 0 || ny < 0 || nx >= o.w || ny >= o.h) continue;
                                int nk = ny * o.w + nx; if (!seen[nk] && Skin(o.px[nk])) { seen[nk] = true; st.Push(nk); }
                            }
                    }
                    if (comp.Count > 5) continue;
                    bool inBand = comp.All(k =>
                    {
                        var p = new Vector2(k % o.w + 0.5f, k / o.w + 0.5f) - M;
                        float t = Vector2.Dot(p, -d), v = Vector2.Dot(p, n);
                        return t > -1.5f && t < RifleLength && v > -bandHalf - 1f && v < bandHalf + 9f;
                    });
                    if (!inBand) continue;
                    foreach (var k in comp) { o.px[k] = new Color32(0, 0, 0, 0); erased[k] = true; }
                }
            }

            // 2. Shotgun diputar: popor di ujung belakang rifle.
            float shift = RifleLength + stockExtra - (GunMuzzleX + 1);   // popor shotgun di ujung popor rifle: moncong mundur sejauh ini
            var Ms = M - d * shift;
            muzzles[i] = Ms;
            for (int y = 0; y < o.h; y++)
                for (int x = 0; x < o.w; x++)
                {
                    int k = y * o.w + x;
                    if (o.px[k].a != 0) continue; // tangan dan badan tetap di depan
                    var p = new Vector2(x + 0.5f, y + 0.5f) - Ms;
                    float u = Vector2.Dot(p, -d), v = Vector2.Dot(p, n);
                    int sx = Mathf.FloorToInt(GunMuzzleX + 0.5f - u), sy = Mathf.FloorToInt(GunBarrelRow + 0.5f + v);
                    var c = gun.Get(sx, sy);
                    if (c.a > 0) { o.px[k] = c; erased[k] = false; }
                }

            // 3. Tambal lubang di dalam badan (piksel terhapus yang dikelilingi piksel isi).
            int patched = 0;
            for (int pass = 0; pass < 3; pass++)
                for (int y = 1; y < o.h - 1; y++)
                    for (int x = 1; x < o.w - 1; x++)
                    {
                        int k = y * o.w + x;
                        if (!erased[k] || o.px[k].a != 0) continue;
                        var nb = new List<Color32>();
                        for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) { if (dx == 0 && dy == 0) continue; var c = o.Get(x + dx, y + dy); if (c.a > 0) nb.Add(c); }
                        if (nb.Count < 5) continue;
                        o.px[k] = nb.GroupBy(c => (c.r, c.g, c.b)).OrderByDescending(g => g.Count()).First().First();
                        erased[k] = false; patched++;
                    }
            o.Save($"{Dir}Rex_AimUpper_Shotgun_{i}.png");
            var off = new Vector2((Ms.x - 48f) / 32f, (83f - Ms.y) / 32f);
            log.AppendLine($"pose {i}: rifle dihapus sampai t {stockT:0.0}, moncong shotgun ({Ms.x - 0.5f:0}, {Ms.y - 0.5f:0}) → offset ({off.x:0.###}, {off.y:0.###}), tambal {patched}");
        }
        File.WriteAllLines("AgentScripts/_shotgun_muzzles.txt", muzzles.Select(m => $"{(m.x - 48f) / 32f};{(83f - m.y) / 32f}"));

        AssetDatabase.Refresh();
        for (int i = 0; i < 5; i++)
        {
            string p = $"{Dir}Rex_AimUpper_Shotgun_{i}.png";
            var src = (TextureImporter)AssetImporter.GetAtPath($"{Dir}Rex_AimUpper_Rifle_{i}.png");
            var ti = (TextureImporter)AssetImporter.GetAtPath(p);
            var s = new TextureImporterSettings(); src.ReadTextureSettings(s); ti.SetTextureSettings(s);
            ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single;
            ti.textureCompression = TextureImporterCompression.Uncompressed; ti.filterMode = FilterMode.Point; ti.mipmapEnabled = false;
            ti.SaveAndReimport();
        }
        return log.ToString();
    }
}
