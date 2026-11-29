using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

// Revisi 29 Nov 2026 (4): item dan senjata yang tergeletak di tanah terlalu besar (memakai ikon HUD 32 px, padahal Rex
// ±62 px). Sprite tanah khusus yang proporsional dengan karakter:
// • amunisi: kotak kecil 11 × 8 px dengan peluru di atasnya (kuningan pistol, kuningan panjang rifle, selongsong merah shotgun)
// • medkit: kotak 12 × 9 px dengan palang merah
// • pistol: sprite pistol yang dipegang (16 × 10 px)
// • rifle dan shotgun: gambar tanah diperkecil ±70% (rata-rata area lalu dikunci ke palet aslinya)
// Granat tetap (8 × 9 px). Pivot bawah-tengah: item duduk di tanah.
public static class BuildPickupSprites
{
    const string Out = "Assets/_Project/Art/Objects/Pickups/";
    const string Wpn = "Assets/_Project/Art/Weapons/Prototype32/";

    static Color32 C(int r, int g, int b) => new Color32((byte)r, (byte)g, (byte)b, 255);
    static readonly Color32 Clear = new Color32(0, 0, 0, 0);

    class Img
    {
        public int w, h; public Color32[] px; // y = 0 bawah
        public Img(int w, int h) { this.w = w; this.h = h; px = Enumerable.Repeat(Clear, w * h).ToArray(); }
        public void Set(int x, int y, Color32 c) { if (x >= 0 && y >= 0 && x < w && y < h) px[y * w + x] = c; }
        public Color32 Get(int x, int y) => x >= 0 && y >= 0 && x < w && y < h ? px[y * w + x] : Clear;
        public static Img Load(string p)
        {
            var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); t.LoadImage(File.ReadAllBytes(p));
            var i = new Img(t.width, t.height) { px = t.GetPixels32() }; Object.DestroyImmediate(t); return i;
        }
        public void Save(string p)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false); t.SetPixels32(px); t.Apply();
            File.WriteAllBytes(p, t.EncodeToPNG()); Object.DestroyImmediate(t);
        }
    }

    static readonly Color32 Line = C(26, 24, 22), Box = C(86, 92, 52), BoxDark = C(60, 64, 36), BoxLit = C(116, 122, 72);

    static Img AmmoBox(Color32 label, Color32 tip, Color32 tipDark, int tipH)
    {
        int w = 11, bh = 7, h = bh + tipH + 1;
        var o = new Img(w, h);
        for (int x = 0; x < w; x++)
            for (int y = 0; y < bh; y++)
            {
                bool edge = x == 0 || x == w - 1 || y == 0 || y == bh - 1;
                o.Set(x, y, edge ? Line : y == bh - 2 ? BoxLit : y == 1 ? BoxDark : y == 3 ? label : Box);
            }
        // Peluru menyembul dari kotak terbuka.
        for (int k = 0; k < 3; k++)
        {
            int x = 2 + k * 3;
            for (int y = bh; y < bh + tipH; y++) { o.Set(x, y, y == bh + tipH - 1 ? tip : tipDark); o.Set(x + 1, y, y == bh + tipH - 1 ? tipDark : tip); }
            o.Set(x, bh + tipH, Line); o.Set(x + 1, bh + tipH, Line);
            o.Set(x - 1, bh + tipH - 1, Line);
        }
        o.Set(w - 2, bh + tipH - 1, Line);
        return o;
    }

    static Img Medkit()
    {
        int w = 12, bh = 8; var o = new Img(w, bh + 2);
        var body = C(226, 214, 190); var shade = C(186, 170, 146); var red = C(196, 52, 44);
        for (int x = 0; x < w; x++)
            for (int y = 0; y < bh; y++)
            {
                bool edge = x == 0 || x == w - 1 || y == 0 || y == bh - 1;
                o.Set(x, y, edge ? Line : y == 1 ? shade : body);
            }
        for (int i = -1; i <= 1; i++) { o.Set(6 + i, 4, red); o.Set(6, 4 + i, red); o.Set(5 + i, 4, red); }
        o.Set(5, 3, red); o.Set(5, 5, red); o.Set(4, 4, red); o.Set(7, 4, red);
        for (int x = 4; x <= 7; x++) o.Set(x, bh + 1, Line); // pegangan
        o.Set(4, bh, Line); o.Set(7, bh, Line);
        return o;
    }

    // Perkecil: rata-rata area (alpha berbobot) lalu kunci ke palet sumber; garis luar gelap dipertahankan.
    static Img Shrink(Img src, float scale)
    {
        int w = Mathf.Max(1, Mathf.RoundToInt(src.w * scale)), h = Mathf.Max(1, Mathf.RoundToInt(src.h * scale));
        var palette = src.px.Where(p => p.a > 0).GroupBy(p => (p.r, p.g, p.b)).Select(g => g.First()).ToList();
        var o = new Img(w, h);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float x0 = x / scale, x1 = (x + 1) / scale, y0 = y / scale, y1 = (y + 1) / scale;
                float r = 0, g = 0, b = 0, a = 0, area = 0; int dark = 0, cnt = 0;
                for (int sy = Mathf.FloorToInt(y0); sy < Mathf.CeilToInt(y1); sy++)
                    for (int sx = Mathf.FloorToInt(x0); sx < Mathf.CeilToInt(x1); sx++)
                    {
                        float ov = (Mathf.Min(sx + 1, x1) - Mathf.Max(sx, x0)) * (Mathf.Min(sy + 1, y1) - Mathf.Max(sy, y0));
                        if (ov <= 0) continue;
                        var c = src.Get(sx, sy); area += ov; a += c.a / 255f * ov;
                        if (c.a > 0) { r += c.r * ov; g += c.g * ov; b += c.b * ov; cnt++; if (c.r + c.g + c.b < 120) dark++; }
                    }
                if (a / area < 0.45f) continue;
                var avg = new Color(r / (a * 255f), g / (a * 255f), b / (a * 255f));
                var best = palette.OrderBy(p => Mathf.Pow(p.r / 255f - avg.r, 2) + Mathf.Pow(p.g / 255f - avg.g, 2) + Mathf.Pow(p.b / 255f - avg.b, 2)).First();
                if (dark * 2 > cnt) best = palette.OrderBy(p => p.r + p.g + p.b).First(); // garis gelap tetap gelap
                o.Set(x, y, best);
            }
        return o;
    }

    static Sprite Import(string path)
    {
        AssetDatabase.ImportAsset(path);
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = 32; ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed; ti.mipmapEnabled = false;
        var s = new TextureImporterSettings(); ti.ReadTextureSettings(s);
        s.spriteMeshType = SpriteMeshType.FullRect; s.spriteAlignment = (int)SpriteAlignment.BottomCenter; s.spritePivot = new Vector2(0.5f, 0f);
        ti.SetTextureSettings(s); ti.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    public static string Run(float weaponScale)
    {
        var log = new StringBuilder();
        Directory.CreateDirectory(Out);
        var made = new Dictionary<string, Img>
        {
            ["Pickup_Ammo_Pistol"] = AmmoBox(C(214, 170, 80), C(232, 196, 104), C(170, 124, 52), 2),
            ["Pickup_Ammo_Rifle"] = AmmoBox(C(150, 176, 90), C(222, 186, 96), C(160, 116, 48), 3),
            ["Pickup_Ammo_Shotgun"] = AmmoBox(C(190, 52, 42), C(204, 58, 46), C(140, 36, 30), 3),
            ["Pickup_Medkit"] = Medkit(),
            ["Pickup_Rifle"] = Shrink(Img.Load(Wpn + "Rifle_World.png"), weaponScale),
            ["Pickup_Shotgun"] = Shrink(Img.Load(Wpn + "Shotgun_World.png"), weaponScale),
        };
        var sprites = new Dictionary<string, Sprite>();
        foreach (var kv in made) { string p = Out + kv.Key + ".png"; kv.Value.Save(p); sprites[kv.Key] = Import(p); log.Append($"{kv.Key} {kv.Value.w}×{kv.Value.h}; "); }
        log.AppendLine();

        // Pistol tergeletak = pistol yang dipegang; pivot bawah.
        var pistolPath = Out + "Pickup_Pistol.png";
        File.Copy(Wpn + "Pistol_Held.png", pistolPath, true);
        sprites["Pickup_Pistol"] = Import(pistolPath);

        void SetItem(string asset, string key)
        {
            var d = AssetDatabase.LoadAssetAtPath<LastResistance.Inventory.ItemData>($"Assets/_Project/Data/Items/{asset}.asset");
            d.worldSprite = sprites[key]; EditorUtility.SetDirty(d);
        }
        SetItem("Item_Ammo_Pistol", "Pickup_Ammo_Pistol");
        SetItem("Item_Ammo_Rifle", "Pickup_Ammo_Rifle");
        SetItem("Item_Ammo_Shotgun", "Pickup_Ammo_Shotgun");
        SetItem("Item_Medkit", "Pickup_Medkit");
        foreach (var guid in AssetDatabase.FindAssets("t:RangedWeaponData"))
        {
            var d = AssetDatabase.LoadAssetAtPath<LastResistance.Weapons.RangedWeaponData>(AssetDatabase.GUIDToAssetPath(guid));
            d.worldSprite = d.ammoType == LastResistance.Weapons.AmmoType.Pistol ? sprites["Pickup_Pistol"]
                          : d.ammoType == LastResistance.Weapons.AmmoType.Shotgun ? sprites["Pickup_Shotgun"] : sprites["Pickup_Rifle"];
            EditorUtility.SetDirty(d);
        }
        AssetDatabase.SaveAssets();
        log.AppendLine("worldSprite diganti: 3 amunisi, medkit, 9 senjata (granat tetap)");
        return log.ToString();
    }
}
