using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Core;
using LastResistance.Interaction;
using LastResistance.Level;
using LastResistance.Meta;
using LastResistance.UI;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// Merapikan tulisan dan tata letak semua layar (permintaan tim, 23 Desember 2026), gaya HUD kit "Kota Apokaliptik".
// Satu sumber untuk ukuran, warna, huruf, tutup tombol, tombol, dan kepala layar, jadi semua layar seragam:
//   kanvas 640 x 360 (1 satuan = 1 piksel), tepi kiri-kanan 32, kepala layar di atas, petunjuk tombol di bawah.
//   LR_Judul = judul layar, LR_Pixel (tebal) = label, tombol, angka, LR_Tipis = keterangan.
// Argumen: "semua" atau daftar bagian dipisah koma:
//   gambar, menu, setelan, pilih, peringkat, akhir, level, penanda, pembuka
// Menggantikan bagian tampilan BuildMenuKit, BuildLayarMenu, BuildHudKit, BuildInventory (panel), dan BuildEnding (layar
// Ending). Jangan jalankan skrip lama itu lagi untuk tampilan: hasilnya akan menimpa layar ini. Bisa dijalankan ulang.
// Urutan: BuatHuruf.cs lebih dulu, lalu skrip ini.
public static class RapikanUI
{
    const string Root = "Assets/_Project", Kit = Root + "/Art/UI/Skin/HudKit/", Maps = Root + "/Art/Environment/Maps/";
    const string Pembuka = Root + "/Art/UI/Pembuka/", SettingsPrefab = Root + "/Prefabs/UI/SettingsPanel.prefab";
    static readonly string[] Levels = { "Level1_RuinedCity", "Level2_Factory", "Level3_ContaminatedZone", "Final_CoreFacility" };

    static Color32 C(int r, int g, int b, int a = 255) => new Color32((byte)r, (byte)g, (byte)b, (byte)a);
    static Color32 Hex(string h, int a = 255) { ColorUtility.TryParseHtmlString("#" + h, out var c); var c32 = (Color32)c; c32.a = (byte)a; return c32; }
    static readonly Color32 Panel = Hex("161024"), Garis = Hex("0D0916"), Sorot = Hex("3B2E57"), Teks = Hex("F4E9D8"), Tinta = Hex("161024");
    static readonly Color32 Merah = Hex("FF5A5A"), Oranye = Hex("F5B041"), OranyeGelap = Hex("C98A2E"), Hijau = Hex("6FD08C");
    static readonly Color32 Redup = Hex("8E8299"), Lembut = Hex("B8A9D9"), Pita = Hex("221A38"), Kosong = Hex("2A2140"), Putih = C(255, 255, 255);

    static StringBuilder log;
    static Font tebal, tipis, judul;

    public static string Run(string bagian)
    {
        log = new StringBuilder();
        if (EditorApplication.isPlaying) return "Hentikan Play mode dulu";
        for (int i = 0; i < SceneManager.sceneCount; i++) if (SceneManager.GetSceneAt(i).isDirty) return "Scene " + SceneManager.GetSceneAt(i).name + " belum disimpan, dibatalkan";
        var minta = bagian == "semua" ? new[] { "gambar", "menu", "setelan", "pilih", "peringkat", "akhir", "level", "penanda", "pembuka" } : bagian.Split(',');
        tebal = Huruf("LR_Pixel"); tipis = Huruf("LR_Tipis"); judul = Huruf("LR_Judul");
        foreach (var b in minta)
            switch (b.Trim())
            {
                case "gambar": Gambar(); break;
                case "menu": MenuUtama(); break;
                case "setelan": Setelan(); break;
                case "pilih": PilihMap(); break;
                case "peringkat": Peringkat(); break;
                case "akhir": Akhir(); break;
                case "level": foreach (var s in Levels) Level(s); break;
                case "penanda": Penanda(); break;
                case "pembuka": PembukaDanCutscene(); break;
                default: Level(b.Trim()); break; // nama satu scene level
            }
        AssetDatabase.SaveAssets();
        return log.ToString();
    }

    static Font Huruf(string n)
    {
        var f = AssetDatabase.LoadAssetAtPath<Font>(Root + "/Art/UI/Fonts/" + n + ".fontsettings");
        if (f == null) throw new System.Exception(n + " belum ada, jalankan BuatHuruf.cs dulu");
        return f;
    }

    // ================= Gambar kit =================

    class Img
    {
        public int w, h; public Color32[] px;
        public Img(int w, int h) { this.w = w; this.h = h; px = new Color32[w * h]; }
        public void Set(int x, int y, Color32 c) { if (x >= 0 && y >= 0 && x < w && y < h) px[y * w + x] = c; }
        public Color32 Get(int x, int y) => x >= 0 && y >= 0 && x < w && y < h ? px[y * w + x] : default;
        public void Rect(int x0, int y0, int x1, int y1, Color32 c) { for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) Set(x, y, c); }
        public void Pattern(string[] rows, Dictionary<char, Color32> map) { for (int y = 0; y < rows.Length; y++) for (int x = 0; x < rows[y].Length; x++) if (map.TryGetValue(rows[y][x], out var c)) Set(x, y, c); }
    }

    static readonly List<(string path, Vector4 border, bool soft)> tulis = new List<(string, Vector4, bool)>();

    static void Save(Img img, string name, Vector4 border, bool soft = false)
    {
        var raw = new Color32[img.w * img.h];
        for (int y = 0; y < img.h; y++) for (int x = 0; x < img.w; x++) raw[(img.h - 1 - y) * img.w + x] = img.px[y * img.w + x];
        var t = new Texture2D(img.w, img.h, TextureFormat.RGBA32, false); t.SetPixels32(raw);
        string path = (name.StartsWith("Assets/") ? name : Kit + name) + ".png";
        File.WriteAllBytes(path, t.EncodeToPNG()); Object.DestroyImmediate(t);
        tulis.Add((path, border, soft));
    }

    // Kotak berbingkai: garis luar gelap, sorot 1 px, isi; sudut luar dibuang.
    static Img Kotak(Color32 tepi, Color32 isi)
    {
        var b = new Img(9, 9);
        b.Rect(1, 0, 7, 8, Garis); b.Rect(0, 1, 8, 7, Garis); b.Rect(1, 1, 7, 7, tepi); b.Rect(2, 2, 6, 6, isi);
        return b;
    }

    // Gambar simetris: separuh kiri (termasuk kolom tengah) dicerminkan. '#' oranye, 'o' gelap, 'h' terang.
    static Img Cermin(params string[] kiri)
    {
        var warna = new Dictionary<char, Color32> { ['#'] = Oranye, ['o'] = OranyeGelap, ['h'] = Hex("FFD98A"), ['p'] = Panel };
        return Ikon(warna, kiri.Select(r => r + new string(r.Substring(0, r.Length - 1).Reverse().Select(c => c == 'h' ? 'o' : c).ToArray())).ToArray());
    }

    static Img Ikon(Dictionary<char, Color32> warna, params string[] rows) { var i = new Img(rows[0].Length, rows.Length); i.Pattern(rows, warna); return i; }

    static void Gambar()
    {
        tulis.Clear();
        var b3 = new Vector4(3, 3, 3, 3);
        // Tutup tombol 13 px: muka krem 9 px (huruf 7 px + 1 px atas bawah), sisi bawah lembayung 2 px seperti HUD kit.
        var cap = new Img(9, 13);
        cap.Rect(1, 0, 7, 12, Garis); cap.Rect(0, 1, 8, 11, Garis); cap.Rect(1, 1, 7, 9, Teks); cap.Rect(1, 10, 7, 11, Hex("A698BE"));
        Save(cap, "Kit_TutupTombol", new Vector4(3, 4, 3, 2));
        Save(Kotak(Sorot, Panel), "Kit_PanelPadat", b3);
        // Gradasi gelap di belakang tulisan (putih, diwarnai lewat Image).
        var gx = new Img(256, 1); for (int x = 0; x < 256; x++) gx.Set(x, 0, C(255, 255, 255, (int)(255 * Mathf.SmoothStep(1f, 0f, x / 255f))));
        Save(gx, "Kit_GradasiKiri", Vector4.zero, true);
        var gy = new Img(1, 128); for (int y = 0; y < 128; y++) gy.Set(0, y, C(255, 255, 255, (int)(255 * Mathf.SmoothStep(0f, 1f, y / 127f))));
        Save(gy, "Kit_GradasiBawah", Vector4.zero, true);
        // Garis belang bahaya mendatar, diulang (Tiled).
        var bl = new Img(8, 4); for (int y = 0; y < 4; y++) for (int x = 0; x < 8; x++) bl.Set(x, y, (x + y) % 8 < 4 ? Oranye : Garis);
        Save(bl, "Kit_BelangDatar", Vector4.zero);

        // Pintu ruang rahasia: kusen oranye, daun pintu gelap dengan panel dan gagang (yang lama hanya garis ungu tipis).
        Save(Ikon(new Dictionary<char, Color32> { ['#'] = Oranye, ['o'] = OranyeGelap, ['p'] = Hex("5A3A1E"), ['h'] = Hex("FFD98A") },
            ".#####.", "#ppppp#", "#pooop#", "#pooop#", "#ppppp#", "#ppphp#", "#pooop#", "#pooop#", "#ppppp#"), "Kit_IkonPintu", Vector4.zero);

        // Ikon judul setinggi huruf judul (15 px).
        var gear = new Img(15, 15);
        for (int y = 0; y < 15; y++) for (int x = 0; x < 15; x++)
            {
                float dx = x - 7f, dy = y - 7f, r = Mathf.Sqrt(dx * dx + dy * dy); bool gigi = false;
                for (int k = 0; k < 4; k++) { float a = k * Mathf.PI / 4f; if (Mathf.Abs(dx * Mathf.Sin(a) - dy * Mathf.Cos(a)) < 1.3f && r < 7.6f) gigi = true; }
                if ((r <= 5.3f || gigi) && r > 2.3f) gear.Set(x, y, y > 9 ? OranyeGelap : Oranye);
            }
        Save(gear, "Kit_JudulGerigi", Vector4.zero);
        Save(Cermin("...######", "####h####", "#..#h####", "#..#h####", "#..#h####", "##.#h####", ".###h####", "....#h###", ".....####", "......###", ".......##", ".......#o", "......###", "....#####", "....ooooo"), "Kit_JudulPiala", Vector4.zero);
        var peta = new Img(17, 15);
        for (int k = 0; k < 3; k++) for (int i = 0; i < 5; i++)
            {
                int x = k * 6 + i, geser = k % 2 == 0 ? (4 - i) / 2 : i / 2;
                for (int y = geser; y < 13 + geser; y++) peta.Set(x, y, k % 2 == 0 ? Oranye : OranyeGelap);
            }
        foreach (var (x, y) in new[] { (2, 9), (3, 8), (6, 8), (8, 7), (9, 6) }) peta.Set(x, y, Panel); // jejak jalan
        foreach (var (x, y) in new[] { (12, 3), (14, 3), (13, 4), (12, 5), (14, 5) }) peta.Set(x, y, Panel); // tanda silang tujuan
        Save(peta, "Kit_JudulPeta", Vector4.zero);
        Save(Cermin(".....###", "....#..#".Replace("#..#", "#..."), "...#####", "..#h####", ".##h####", ".##h####", ".#######", ".ooooooo", ".##h####", ".##pppp#", ".##p###o", ".##pppp#", ".##h####", ".#######", "..oooooo"), "Kit_JudulTas", Vector4.zero);

        // Logo utuh satu gambar (LAST + RESISTANCE) untuk Main Menu dan kartu judul cutscene.
        var utuh = new Img(344, 105);
        foreach (var (file, turun) in new[] { ("Logo_Last", 0), ("Logo_Resistance", 55) })
        {
            var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); t.LoadImage(File.ReadAllBytes(Pembuka + file + ".png"));
            for (int y = 0; y < t.height; y++) for (int x = 0; x < t.width; x++)
                {
                    Color a = t.GetPixel(x, t.height - 1 - y), b = utuh.Get(x, y + turun); if (a.a <= 0f) continue;
                    float k = a.a + b.a * (1f - a.a); var c = (a * a.a + b * (b.a * (1f - a.a))) / k; c.a = k; utuh.Set(x, y + turun, c);
                }
            Object.DestroyImmediate(t);
        }
        Save(utuh, Pembuka + "Logo_Utuh", Vector4.zero);

        // Gambar kartu map 176 x 80, dipotong 1:1 dari map (bus kota, forklift pabrik, tabung limbah lab).
        Potong("Thumb_RuinedCity", 1908, 400, Lapis("Kota/", "0_langit_960x540_diam", "1_kota_jauh_1920x540_tileable", "2_kota_tengah_1920x540_tileable", "3_level_main_3840x540"));
        Potong("Thumb_Factory", 1384, 246, Lapis("Pabrik/", "layer_0_langit", "layer_1_dinding", "layer_2_mesin", "layer_3_cahaya", "layer_4_platform", "layer_5_depan"));
        Potong("Thumb_Contaminated", 298, 292, Lapis("Lab/", "layer0_dinding_belakang", "layer1_peralatan_lab", "layer2_platform_gameplay", "layer3_foreground"));

        AssetDatabase.Refresh();
        foreach (var (p, border, soft) in tulis)
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(p);
            ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single; ti.spritePixelsPerUnit = 32;
            ti.filterMode = soft ? FilterMode.Bilinear : FilterMode.Point; ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.mipmapEnabled = false; ti.wrapMode = p.Contains("BelangDatar") ? TextureWrapMode.Repeat : TextureWrapMode.Clamp; ti.npotScale = TextureImporterNPOTScale.None; ti.alphaIsTransparency = true;
            var s = new TextureImporterSettings(); ti.ReadTextureSettings(s); s.spriteMeshType = SpriteMeshType.FullRect; s.spriteBorder = border; ti.SetTextureSettings(s); ti.SaveAndReimport();
        }
        log.AppendLine($"Gambar kit: {tulis.Count} berkas");
    }

    static string[] Lapis(string folder, params string[] n) => n.Select(x => Maps + folder + x + ".png").ToArray();

    static void Potong(string nama, int x0, int y0, string[] lapis)
    {
        var o = new Img(176, 80);
        foreach (var f in lapis)
        {
            var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); t.LoadImage(File.ReadAllBytes(f));
            for (int y = 0; y < 80; y++) for (int x = 0; x < 176; x++)
                {
                    Color s = t.GetPixel((x0 + x) % t.width, t.height - 1 - (y0 + y) % t.height), d = o.Get(x, y);
                    var c = Color.Lerp(d, s, s.a); c.a = 1f; o.Set(x, y, c);
                }
            Object.DestroyImmediate(t);
        }
        Save(o, nama, Vector4.zero);
    }

    static Sprite S(string n) { var s = AssetDatabase.LoadAssetAtPath<Sprite>(Kit + n + ".png"); if (s == null) throw new System.Exception("Gambar tidak ada: " + n); return s; }
    static Sprite Sp(string path) { var s = AssetDatabase.LoadAssetAtPath<Sprite>(path); if (s == null) throw new System.Exception("Gambar tidak ada: " + path); return s; }

    // ================= Alat bantu UI =================

    static readonly Vector2 TL = new Vector2(0, 1), TR = new Vector2(1, 1), BL = Vector2.zero, BR = new Vector2(1, 0), MID = new Vector2(0.5f, 0.5f);
    static readonly Vector2 TC = new Vector2(0.5f, 1f), BC = new Vector2(0.5f, 0f), ML = new Vector2(0, 0.5f), MR = new Vector2(1, 0.5f);

    static RectTransform R(string name, Transform parent, Vector2 anchor, float x, float y, float w, float h)
    {
        var go = new GameObject(name, typeof(RectTransform)); go.layer = parent.gameObject.layer; go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform; rt.anchorMin = rt.anchorMax = rt.pivot = anchor; rt.anchoredPosition = new Vector2(x, y); rt.sizeDelta = new Vector2(w, h);
        return rt;
    }

    static RectTransform Penuh(string name, Transform parent)
    {
        var rt = R(name, parent, MID, 0, 0, 0, 0); rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
        return rt;
    }

    static Image I(string name, Transform parent, Vector2 anchor, float x, float y, float w, float h, Sprite sprite, Color32? warna = null, bool potong9 = false) =>
        Isi(R(name, parent, anchor, x, y, w, h), sprite, warna, potong9);

    static Image Isi(RectTransform rt, Sprite sprite, Color32? warna, bool potong9)
    {
        var img = rt.gameObject.AddComponent<Image>(); img.sprite = sprite; img.type = potong9 ? Image.Type.Sliced : Image.Type.Simple;
        img.pixelsPerUnitMultiplier = 100f / 32f; img.raycastTarget = false; if (warna.HasValue) img.color = warna.Value;
        return img;
    }

    // Ikon seukuran gambarnya sendiri (kali bilangan bulat).
    static Image Ik(string name, Transform parent, Vector2 anchor, float x, float y, string sprite, Color32? warna = null, int kali = 1)
    { var s = S(sprite); return I(name, parent, anchor, x, y, s.rect.width * kali, s.rect.height * kali, s, warna); }

    static Text T(string name, Transform parent, Vector2 anchor, float x, float y, float w, float h, string text, TextAnchor align, Color32 warna, Font f = null, int bayang = 1, int jarak = 0) =>
        Tulis(R(name, parent, anchor, x, y, w, h), text, align, warna, f, bayang, jarak);

    // Tulisan yang memenuhi kotak induknya (label tombol).
    static Text TPenuh(string name, Transform parent, string text, TextAnchor align, Color32 warna, Font f = null, int bayang = 1, int jarak = 0) =>
        Tulis(Penuh(name, parent), text, align, warna, f, bayang, jarak);

    static Text Tulis(RectTransform rt, string text, TextAnchor align, Color32 warna, Font f, int bayang, int jarak)
    {
        f = f == null ? tebal : f;
        var t = rt.gameObject.AddComponent<Text>();
        t.font = f; t.fontSize = f.fontSize; t.text = text; t.alignment = align; t.color = warna; t.raycastTarget = false; t.supportRichText = true;
        t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
        var so = new SerializedObject(rt.gameObject.AddComponent<PixelText>());
        so.FindProperty("descent").intValue = f == judul ? 1 : 2; so.FindProperty("letterSpacing").intValue = jarak; so.ApplyModifiedPropertiesWithoutUndo();
        if (bayang > 0) { var s = rt.gameObject.AddComponent<Shadow>(); s.effectDistance = new Vector2(bayang, -bayang); s.effectColor = Hex("0D0916", 220); }
        return t;
    }

    static int Lebar(string s, Font f = null, int jarak = 0) => PixelText.Width(f == null ? tebal : f, s, jarak);

    static void Set(Object target, params (string prop, object value)[] refs)
    {
        var so = new SerializedObject(target);
        foreach (var (prop, value) in refs)
        {
            var p = so.FindProperty(prop); if (p == null) throw new System.Exception($"{target.GetType().Name}.{prop} tidak ada");
            switch (value)
            {
                case null: p.objectReferenceValue = null; break;
                case Object o: p.objectReferenceValue = o; break;
                case Object[] a: p.arraySize = a.Length; for (int i = 0; i < a.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = a[i]; break;
                case string[] a: p.arraySize = a.Length; for (int i = 0; i < a.Length; i++) p.GetArrayElementAtIndex(i).stringValue = a[i]; break;
                case string s: p.stringValue = s; break;
                case int n: if (p.propertyType == SerializedPropertyType.Float) p.floatValue = n; else p.intValue = n; break; // juga untuk enum
                case float v: p.floatValue = v; break;
                case bool v: p.boolValue = v; break;
                case Color32 c: p.colorValue = c; break;
                case Color c: p.colorValue = c; break;
                case Vector2 v: p.vector2Value = v; break;
                default: throw new System.Exception($"{prop}: jenis {value.GetType().Name} belum didukung");
            }
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // Tutup tombol; huruf 2 piksel di bawah tepi atas.
    static RectTransform Tutup(Transform parent, Vector2 anchor, float x, float y, string key, out Text huruf)
    {
        var cap = I("Tombol_" + key, parent, anchor, x, y, KeyNames.CapWidth(tebal, key), 13, S("Kit_TutupTombol"), null, true);
        huruf = TPenuh("Huruf", cap.transform, key, TextAnchor.UpperCenter, Tinta, null, 0);
        huruf.rectTransform.offsetMax = new Vector2(0, -2);
        return cap.rectTransform;
    }

    // Baris petunjuk: [W] [S] PILIH   [ESC] KEMBALI. Tombol "Gameplay/..." mengikuti pengaturan kontrol.
    static PixelRow Petunjuk(string name, Transform parent, Vector2 anchor, float x, float y, float w, PixelRow.Side sisi, params (string tombol, string label)[] isi)
    {
        var rt = R(name, parent, anchor, x, y, w, 13); bool awal = true;
        foreach (var (tombol, label) in isi)
        {
            if (!awal) R("Jarak", rt, TL, 0, 0, 12, 13); awal = false;
            foreach (var k in tombol.Split(' '))
            {
                bool aksi = k.Contains("/"); var cap = Tutup(rt, TL, 0, 0, aksi ? KeyNames.First(k) : k, out var huruf);
                if (aksi) { cap.name = "Tombol_" + k.Substring(k.IndexOf('/') + 1); Set(cap.gameObject.AddComponent<HudKeyHint>(), ("action", k), ("keyCap", cap), ("keyText", huruf)); }
            }
            R("Jarak", rt, TL, 0, 0, 1, 13);
            T("Label", rt, TL, 0, -2, 10, 7, label, TextAnchor.UpperLeft, Teks);
        }
        var row = rt.gameObject.AddComponent<PixelRow>(); Set(row, ("side", (int)sisi), ("gap", 2)); row.Layout();
        return row;
    }

    static void TanpaNavigasi(Button b) { var n = b.navigation; n.mode = Navigation.Mode.None; b.navigation = n; }

    // Tombol tulisan di kepala/kaki layar: [ESC] KEMBALI. Tulisannya menyala saat disorot mouse. (x, y) = tepi tulisan.
    static Button Tautan(string name, Transform parent, Vector2 anchor, float x, float y, string key, string label)
    {
        int cw = KeyNames.CapWidth(tebal, key), w = cw + 5 + Lebar(label); bool kanan = anchor.x > 0.5f; float bawah = anchor.y < 0.5f ? -1 : 1;
        var hit = I(name, parent, anchor, x + (kanan ? 5 : -5), y + 4 * bawah, w + 10, 21, null, C(0, 0, 0, 0)); hit.raycastTarget = true;
        Tutup(hit.transform, TL, 5, -4, key, out _);
        var t = T("Label", hit.transform, TL, 5 + cw + 5, -6, w, 7, label, TextAnchor.UpperLeft, Putih);
        var b = hit.gameObject.AddComponent<Button>(); b.targetGraphic = t;
        var cb = b.colors; cb.normalColor = cb.selectedColor = (Color)Lembut; cb.highlightedColor = (Color)Oranye; cb.pressedColor = (Color)OranyeGelap; cb.fadeDuration = 0.05f; b.colors = cb;
        TanpaNavigasi(b); hit.gameObject.AddComponent<UIButtonSound>();
        return b;
    }

    // Tombol panel; saat terpilih berbingkai oranye dengan belang bahaya di kedua ujung (desain Pause).
    static Button Tombol(string name, Transform parent, Vector2 anchor, float x, float y, float w, float h, string label, bool belang = true)
    {
        var bg = I(name, parent, anchor, x, y, w, h, S("Kit_TombolUngu"), null, true); bg.raycastTarget = true;
        var b = bg.gameObject.AddComponent<Button>(); b.targetGraphic = bg; b.transition = Selectable.Transition.None;
        var hl = Isi(Penuh("Sorot", bg.transform), S("Kit_TombolSorot"), null, true);
        if (belang) { I("BelangKiri", hl.transform, ML, 3, 0, 4, h - 6, S("Kit_Belang")); I("BelangKanan", hl.transform, MR, -3, 0, 4, h - 6, S("Kit_Belang")); }
        var t = TPenuh("Label", bg.transform, label, TextAnchor.MiddleCenter, Teks, null, 1, 1);
        Set(bg.gameObject.AddComponent<MenuItemHighlight>(), ("highlight", hl.gameObject), ("label", t));
        hl.gameObject.SetActive(false); bg.gameObject.AddComponent<UIButtonSound>();
        return b;
    }

    // Tombol utama oranye (MULAI, LANJUT): lebih terang saat terpilih.
    static Button TombolUtama(string name, Transform parent, Vector2 anchor, float x, float y, float w, float h, string label)
    {
        var bg = I(name, parent, anchor, x, y, w, h, S("Kit_TombolOranye"), null, true); bg.raycastTarget = true;
        var b = bg.gameObject.AddComponent<Button>(); b.targetGraphic = bg;
        var cb = b.colors; cb.normalColor = new Color(0.88f, 0.88f, 0.88f); cb.highlightedColor = cb.selectedColor = Color.white; cb.pressedColor = new Color(0.72f, 0.72f, 0.72f);
        cb.disabledColor = new Color(0.36f, 0.34f, 0.42f, 1f); cb.fadeDuration = 0.05f; b.colors = cb;
        var t = TPenuh("Label", bg.transform, label, TextAnchor.MiddleCenter, Tinta, null, 0, 2);
        t.rectTransform.offsetMin = new Vector2(0, 2); // sisi bawah tombol lebih gelap 2 piksel
        bg.gameObject.AddComponent<UIButtonSound>();
        return b;
    }

    // Kepala layar penuh: ikon + judul di kiri, ESC KEMBALI di kanan.
    static Button Kepala(Transform area, string ikon, string teks, Vector2 pojok, out Text sub)
    {
        var ik = Ik("IkonJudul", area, TL, pojok.x, -pojok.y, ikon); float x = pojok.x + ik.rectTransform.sizeDelta.x + 9;
        T("Judul", area, TL, x, -pojok.y, 300, 15, teks, TextAnchor.UpperLeft, Oranye, judul, 2);
        sub = null;
        return Tautan("Kembali", area, TR, -pojok.x, -pojok.y - 1, "ESC", "KEMBALI");
    }

    static Image Gelap(string name, Transform parent, int alpha) { var g = Isi(Penuh(name, parent), S("Kit_Putih"), Hex("0D0916", alpha), false); return g; }

    // Kotak tanya di tengah layar: latar redup, panel padat, judul, isi, dua tombol.
    static GameObject Tanya(Transform parent, string judulTeks, string isiTeks, string ya, string tidak, out Text isi, out Button bYa, out Button bTidak)
    {
        var dim = Gelap("Konfirmasi", parent, 205); dim.raycastTarget = true;
        int w = Mathf.Max(320, Lebar(judulTeks, judul) + 48); w += w % 2;
        var box = I("Kotak", dim.transform, MID, 0, 0, w, 124, S("Kit_PanelPadat"), null, true).transform;
        T("Judul", box, TC, 0, -18, w - 24, 15, judulTeks, TextAnchor.UpperCenter, Oranye, judul, 2);
        isi = T("Isi", box, TC, 0, -46, w - 24, 20, isiTeks, TextAnchor.UpperCenter, Teks, tipis);
        bYa = Tombol("Ya", box, BC, -68, 16, 124, 24, ya); bTidak = Tombol("Batal", box, BC, 68, 16, 124, 24, tidak);
        // Keyboard hanya berpindah di antara dua tombol ini, tidak ke menu di belakang kotak tanya.
        bYa.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnLeft = bTidak, selectOnRight = bTidak };
        bTidak.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnLeft = bYa, selectOnRight = bYa };
        dim.gameObject.SetActive(false);
        return dim.gameObject;
    }

    static void Garisan(Transform p, float x, float y, float w) => I("Garis", p, TL, x, y, w, 1, S("Kit_Putih"), Sorot);
    static void Kosongkan(Transform t) { for (int i = t.childCount - 1; i >= 0; i--) Object.DestroyImmediate(t.GetChild(i).gameObject); }

    static Scene Buka(string scene) => EditorSceneManager.OpenScene($"{Root}/Scenes/{scene}.unity", OpenSceneMode.Single);
    static void Simpan(Scene s, string ket) { EditorSceneManager.MarkSceneDirty(s); EditorSceneManager.SaveScene(s); log.AppendLine(s.name + ": " + ket); }
    static GameObject Akar(Scene s, string n) => s.GetRootGameObjects().FirstOrDefault(g => g.name == n);

    // ================= Latar kota (Main Menu, Pilih Map, Ranking) =================

    // Potongan map Kota mulai piksel (x0, y0) tepat satu layar 640 x 360, dengan langit dan dua lapisan jauh yang bergeser pelan.
    static void LatarKota(Scene scene, int x0, int y0, float terang, bool api)
    {
        var cam = Akar(scene, "Main Camera").transform;
        foreach (var n in new[] { "Background", "Latar_Kota" }) { var g = Akar(scene, n); if (g != null) Object.DestroyImmediate(g); }
        foreach (var n in new[] { "BG_Sky", "BG_Langit" }) { var t = cam.Find(n); if (t != null) Object.DestroyImmediate(t.gameObject); }
        var light = Akar(scene, "Global Light 2D").GetComponent<Light2D>(); light.color = Color.white; light.intensity = terang;
        var bg = new GameObject("Latar_Kota").transform;
        var asal = new Vector3(cam.position.x - (320 + x0) / 32f, cam.position.y + (180 + y0) / 32f, 0f); // titik kiri atas gambar map
        SpriteRenderer Spr(string nama, Transform p, Vector3 lokal, string file, int urut) { var g = new GameObject(nama); g.transform.SetParent(p, false); g.transform.localPosition = lokal; var sr = g.AddComponent<SpriteRenderer>(); sr.sprite = Sp(Maps + "Kota/" + file + ".png"); sr.sortingOrder = urut; return sr; }
        Spr("BG_Langit", cam, new Vector3(-15f, 540f / 64f, 20f), "0_langit_960x540_diam", -100);
        foreach (var (file, laju, urut) in new[] { ("1_kota_jauh_1920x540_tileable", -0.12f, -90), ("2_kota_tengah_1920x540_tileable", -0.3f, -80) })
        {
            var g = new GameObject(file).transform; g.SetParent(bg, false); g.position = asal;
            for (int i = -1; i <= 1; i++) Spr("Salinan", g, new Vector3(i * 60f, 0, 0), file, urut);
            Set(g.gameObject.AddComponent<AutoScroll>(), ("speed", laju), ("wrapWidth", 60f));
        }
        Spr("3_level_main_3840x540", bg, asal, "3_level_main_3840x540", -20);
        Spr("4_depan_3840x540", bg, asal, "4_depan_3840x540", 30);
        if (!api) return;
        // Api dari objek hidup map Kota (posisi piksel gambar, objek_hidup.json map revisi 5).
        const string Hidup = "Kota/ObjekHidup/Level/"; int jumlah = 0;
        foreach (var (n, x, y, h, fps, cx, cy, ch, kedip) in new[] { ("api_unggun_kamp", 188, 426, 48, 10f, 165, 425, 74, 0.3f), ("api_jendela_toko", 420, 336, 54, 9f, 387, 317, 98, 0.25f), ("api_jendela_gedung2_a", 668, 272, 42, 9f, 645, 259, 74, 0.25f), ("api_jendela_gedung2_b", 764, 272, 42, 9f, 741, 259, 74, 0.25f) })
        {
            if (x > x0 + 660) continue;
            Vector3 Letak(int px, int py, int t) => new Vector3(asal.x + px / 32f, asal.y - (py + t) / 32f, 0f);
            var frames = Enumerable.Range(0, 8).Select(i => Sp($"{Maps}{Hidup}{n}_{i:00}.png")).ToArray();
            var g = new GameObject(n); g.transform.SetParent(bg, false); g.transform.position = Letak(x, y, h);
            var sr = g.AddComponent<SpriteRenderer>(); sr.sprite = frames[0]; sr.sortingOrder = -18;
            Set(g.AddComponent<SpriteSequence>(), ("target", sr), ("frames", frames.Cast<Object>().ToArray()), ("fps", fps), ("loop", true));
            var l = new GameObject("Cahaya"); l.transform.SetParent(g.transform, false); l.transform.position = Letak(cx, cy, ch);
            var ls = l.AddComponent<SpriteRenderer>(); ls.sprite = Sp($"{Maps}{Hidup}cahaya_{n}_00.png"); ls.sortingOrder = -19; ls.color = new Color(1f, 1f, 1f, 0.7f);
            Set(l.AddComponent<GlowFlicker>(), ("amount", kedip)); jumlah++;
        }
        log.AppendLine($"  latar kota dari piksel {x0},{y0}, {jumlah} api");
    }

    // ================= Main Menu =================

    static void MenuUtama()
    {
        var scene = Buka("MainMenu");
        LatarKota(scene, 60, 152, 1f, true); // papan "TOLONG" utuh di kanan logo
        var mm = Akar(scene, "UI").GetComponent<MainMenu>(); var area = mm.transform.Find("Area");
        foreach (var n in new[] { "Logo", "Tombol", "MenuUtama", "Latar" }) { var t = area.Find(n); if (t != null) Object.DestroyImmediate(t.gameObject); }

        // Latar tulisan: gradasi gelap dari kiri dan bawah (bukan kotak), bara api melayang seperti layar pembuka.
        var latar = Penuh("Latar", area); latar.SetAsFirstSibling();
        var kiri = I("GradasiKiri", latar, BL, 0, 0, 460, 0, S("Kit_GradasiKiri"), Hex("0D0916", 215)); kiri.rectTransform.anchorMax = new Vector2(0, 1); kiri.rectTransform.sizeDelta = new Vector2(460, 0);
        var bawah = I("GradasiBawah", latar, BL, 0, 0, 0, 72, S("Kit_GradasiBawah"), Hex("0D0916", 220)); bawah.rectTransform.anchorMax = new Vector2(1, 0); bawah.rectTransform.sizeDelta = new Vector2(0, 72);
        var bara = Penuh("Bara", latar).gameObject.AddComponent<UiEmbers>(); bara.raycastTarget = false; Set(bara, ("count", 24));

        var main = Penuh("MenuUtama", area); main.SetSiblingIndex(1);
        I("Logo", main, TL, 28, -18, 344, 105, Sp(Pembuka + "Logo_Utuh.png"));

        var panel = I("PanelMenu", main, TL, 32, -136, 208, 112, S("Kit_Panel"), null, true).transform;
        string[] label = { "MULAI", "RANKING", "PENGATURAN", "KELUAR" }; var tombol = new Button[4];
        for (int i = 0; i < 4; i++)
        {
            var item = I("Pilihan_" + label[i], panel, TL, 6, -6 - i * 25, 196, 25, null, C(0, 0, 0, 0)); item.raycastTarget = true;
            var b = item.gameObject.AddComponent<Button>(); b.targetGraphic = item; b.transition = Selectable.Transition.None;
            var hl = Isi(Penuh("Sorot", item.transform), S("Kit_Putih"), Sorot, true);
            I("Tepi", hl.transform, TL, 0, 0, 2, 25, S("Kit_Putih"), Oranye); I("Panah", hl.transform, TL, 11, -9, 4, 7, S("Kit_Panah"));
            var t = T("Label", item.transform, TL, 24, -9, 160, 7, label[i], TextAnchor.UpperLeft, Teks, null, 1, 1);
            Set(item.gameObject.AddComponent<MenuItemHighlight>(), ("highlight", hl.gameObject), ("label", t));
            hl.gameObject.SetActive(false); item.gameObject.AddComponent<UIButtonSound>(); tombol[i] = b;
        }
        Petunjuk("PetunjukTombol", main, BL, 32, 14, 300, PixelRow.Side.Left, ("W S", "PILIH"));
        Set(mm, ("buttons", main.gameObject), ("startButton", tombol[0]), ("rankingButton", tombol[1]), ("settingsButton", tombol[2]), ("exitButton", tombol[3]));
        Simpan(scene, "logo bergambar, panel 4 pilihan, api dan bara, gradasi latar");
    }

    // ================= Pengaturan (prefab, dipakai Main Menu dan Pause) =================

    static void Setelan()
    {
        var root = PrefabUtility.LoadPrefabContents(SettingsPrefab); var menu = root.GetComponent<SettingsMenu>();
        Kosongkan(root.transform);
        var content = Gelap("Content", root.transform, 225); content.raycastTarget = true; // menahan klik ke menu di belakang
        var panel = I("Panel", content.transform, MID, 0, 0, 480, 296, S("Kit_PanelPadat"), null, true).transform;
        var kembali = Kepala(panel, "Kit_JudulGerigi", "PENGATURAN", new Vector2(20, 18), out _);

        string[] nama = { "AUDIO", "TAMPILAN", "KONTROL" }; var tab = new Button[3]; var tabBg = new Image[3]; var tabTxt = new Text[3]; var hal = new GameObject[3];
        for (int i = 0; i < 3; i++)
        {
            tab[i] = Tab("Tab_" + nama[i], panel, 20 + i * 98, -44, 92, nama[i], out tabBg[i], out tabTxt[i]);
            hal[i] = R("Halaman_" + nama[i], panel, TL, 20, -74, 440, 176).gameObject;
        }

        VolumeStepper Volume(string n, string ket, float y)
        {
            var row = Baris(hal[0].transform, n, ket, y);
            Button Kecil(string nm, float x, string tanda) { var b = Tombol(nm, row, TL, x, -9, 22, 22, tanda, false); return b; }
            var kurang = Kecil("Kurang", 246, "-"); var tambah = Kecil("Tambah", 378, "+");
            var bar = R("Bar", row, TL, 275, -14, 98, 12).gameObject.AddComponent<SegmentBar>();
            Set(bar, ("segment", S("Kit_Putih")), ("fullColor", Oranye), ("emptyColor", Kosong), ("maxWidth", 96), ("maxPitch", 10), ("gap", 2), ("height", 12));
            var nilai = T("Nilai", row, TR, -10, -16, 30, 7, "0", TextAnchor.UpperRight, Oranye);
            var st = row.gameObject.AddComponent<VolumeStepper>(); Set(st, ("minusButton", kurang), ("plusButton", tambah), ("bar", bar), ("valueText", nilai));
            return st;
        }
        var musik = Volume("MUSIK", "MUSIK MENU, LEVEL, DAN BOSS", 0);
        var efek = Volume("EFEK SUARA", "TEMBAKAN, MUSUH, DAN TOMBOL MENU", -44);

        var layar = Baris(hal[1].transform, "LAYAR", "JENDELA BERUKURAN 1280 X 720", 0);
        var penuh = Tab("Penuh", layar, 246, -9, 90, "PENUH", out var bgA, out var tA); var jendela = Tab("Jendela", layar, 340, -9, 90, "JENDELA", out var bgB, out var tB);
        var sw = layar.gameObject.AddComponent<OptionSwitch>();
        Set(sw, ("onButton", penuh), ("offButton", jendela), ("onBackground", bgA), ("offBackground", bgB), ("onLabel", tA), ("offLabel", tB), ("activeSprite", S("Kit_TabAktif")), ("idleSprite", S("Kit_TabDiam")));

        // Kontrol: dua kolom menurut kegunaan (GDD 6.1). Indeks = binding di Input Actions.
        var rows = new List<RebindRow>();
        void Kolom(float x, string judulKolom, params (string label, string aksi, int indeks)[] isi)
        {
            T("Kolom_" + judulKolom, hal[2].transform, TL, x, -1, 200, 7, judulKolom, TextAnchor.UpperLeft, Oranye);
            for (int i = 0; i < isi.Length; i++)
            {
                var row = I("Baris_" + isi[i].label, hal[2].transform, TL, x, -14 - i * 18, 216, 17, S("Kit_Putih"), i % 2 == 0 ? Pita : Hex("1B142C"), true).transform;
                T("Label", row, TL, 8, -5, 120, 7, isi[i].label, TextAnchor.UpperLeft, Teks, tipis);
                var b = Tombol("Ubah_" + isi[i].label, row, TR, 0, 0, 92, 17, "-", false); var key = b.transform.Find("Label").GetComponent<Text>();
                Set(key.GetComponent<PixelText>(), ("letterSpacing", 0));
                var r = b.gameObject.AddComponent<RebindRow>(); Set(r, ("actionPath", "Gameplay/" + isi[i].aksi), ("bindingIndex", isi[i].indeks), ("bindingText", key), ("button", b)); rows.Add(r);
            }
        }
        Kolom(0, "GERAK DAN ITEM", ("GERAK KIRI", "Move", 1), ("GERAK KANAN", "Move", 2), ("LOMPAT", "Jump", 0), ("PANJAT NAIK", "Climb", 2), ("PANJAT TURUN", "Climb", 1), ("INTERAKSI", "Interact", 0), ("PAKAI MEDKIT", "UseMedkit", 0), ("INVENTORY", "Inventory", 0), ("BUANG ITEM", "DropItem", 0));
        Kolom(224, "SENJATA", ("TEMBAK", "Fire", 0), ("TEMBAK CADANGAN", "Fire", 1), ("MELEE", "Melee", 0), ("MELEE CADANGAN", "Melee", 1), ("ISI ULANG", "Reload", 0), ("LEMPAR GRANAT", "ThrowGrenade", 0), ("PILIH MELEE", "SelectMelee", 0), ("PILIH SENJATA 1", "SelectRanged1", 0), ("PILIH SENJATA 2", "SelectRanged2", 0));

        Garisan(panel, 20, -258, 440);
        var hint = T("Petunjuk", panel, TL, 20, -273, 300, 7, "", TextAnchor.UpperLeft, Lembut, tipis);
        var ulang = Tombol("AturUlang", panel, TR, -20, -266, 116, 21, "ATUR ULANG", false);
        Set(menu, ("root", content.gameObject), ("tabButtons", tab), ("tabPages", hal), ("tabBackgrounds", tabBg), ("tabLabels", tabTxt), ("tabActive", S("Kit_TabAktif")), ("tabIdle", S("Kit_TabDiam")),
            ("footerHint", hint), ("tabHints", new[] { "KLIK - ATAU + UNTUK MENGUBAH VOLUME.", "PENUH MENGIKUTI UKURAN LAYAR.", "KLIK TOMBOL, LALU TEKAN TOMBOL BARU. ESC BATAL." }),
            ("musicStepper", musik), ("sfxStepper", efek), ("fullscreenSwitch", sw), ("rebindRows", rows.ToArray()), ("resetButton", ulang), ("backButton", kembali));
        content.gameObject.SetActive(false);
        PrefabUtility.SaveAsPrefabAsset(root, SettingsPrefab); PrefabUtility.UnloadPrefabContents(root);
        log.AppendLine($"SettingsPanel: 3 tab, 2 volume, layar, {rows.Count} tombol dalam 2 kolom");
    }

    static Button Tab(string name, Transform parent, float x, float y, float w, string label, out Image bg, out Text t)
    {
        bg = I(name, parent, TL, x, y, w, 22, S("Kit_TabDiam"), null, true); bg.raycastTarget = true;
        var b = bg.gameObject.AddComponent<Button>(); b.targetGraphic = bg; b.transition = Selectable.Transition.None;
        t = TPenuh("Label", bg.transform, label, TextAnchor.MiddleCenter, Lembut, null, 0); t.rectTransform.offsetMin = new Vector2(0, 1);
        bg.gameObject.AddComponent<UIButtonSound>();
        return b;
    }

    static Transform Baris(Transform hal, string n, string ket, float y)
    {
        var row = I("Baris_" + n, hal, TL, 0, y, 440, 40, S("Kit_Putih"), Pita, true).transform;
        T("Label", row, TL, 12, -11, 200, 7, n, TextAnchor.UpperLeft, Teks); T("Keterangan", row, TL, 12, -23, 220, 7, ket, TextAnchor.UpperLeft, Redup, tipis);
        return row;
    }

    // ================= Pilih Map =================

    static Transform LayarMenu(string nama, out Scene scene, out GameObject ui)
    {
        scene = Buka(nama); LatarKota(scene, 60, 152, 0.6f, false);
        ui = Akar(scene, "UI"); var area = ui.transform.Find("Area"); Kosongkan(area);
        Gelap("LatarGelap", area, 165);
        return area;
    }

    static void PilihMap()
    {
        var area = LayarMenu("LevelSelect", out var scene, out var ui); var menu = ui.GetComponent<ArenaSelectMenu>();
        var cat = AssetDatabase.LoadAssetAtPath<ArenaCatalog>(Root + "/Data/ArenaCatalog.asset"); int n = cat.arenas.Length;
        var kembali = Kepala(area, "Kit_JudulPeta", "PILIH MAP", new Vector2(32, 20), out _);
        var header = T("JumlahTerbuka", area, TL, 58, -41, 300, 7, $"1 DARI {n} MAP TERBUKA", TextAnchor.UpperLeft, Lembut, tipis);

        const float W = 184, H = 132; float gap = n > 1 ? (576 - n * W) / (n - 1) : 0;
        var so = new SerializedObject(menu); var cp = so.FindProperty("cards"); cp.arraySize = n;
        for (int i = 0; i < n; i++)
        {
            var card = I($"Kartu_{i + 1}", area, TL, 32 + i * (W + gap), -68, W, H, S("Kit_PanelPadat"), null, true); card.raycastTarget = true;
            var b = card.gameObject.AddComponent<Button>(); b.targetGraphic = card; b.transition = Selectable.Transition.None;
            var gbr = I("Gambar", card.transform, TL, 4, -4, 176, 80, cat.arenas[i].thumbnail);
            var kunci = I("Gembok", gbr.transform, MID, 0, 0, 26, 28, S("Kit_GembokBesar")).gameObject;
            var nomor = T("Nomor", card.transform, TL, 10, -91, 100, 7, $"MAP {i + 1:00}", TextAnchor.UpperLeft, Redup, tipis);
            var nm = T("Nama", card.transform, TL, 10, -103, 164, 7, cat.arenas[i].shortName, TextAnchor.UpperLeft, Teks, null, 1, 1);
            var ikon = Ik("IkonStatus", card.transform, TL, 10, -117, "Kit_IkonCentang");
            int lw = Lebar("BARU") + 8; var lencana = I("LencanaBaru", card.transform, TL, 10, -115, lw, 11, S("Kit_Putih"), Hijau, true);
            TPenuh("Teks", lencana.transform, "BARU", TextAnchor.MiddleCenter, Tinta, null, 0);
            var status = T("Status", card.transform, TL, 10, -117, 164, 7, "BELUM DIMAINKAN", TextAnchor.UpperLeft, Teks, tipis);
            var hl = Isi(Penuh("Sorot", card.transform), S("Kit_KartuPilih"), null, true); Ik("Segitiga", hl.transform, TC, 0.5f, 9, "Kit_Segitiga");
            Set(card.gameObject.AddComponent<MenuItemHighlight>(), ("highlight", hl.gameObject), ("label", nm), ("normalColor", Teks), ("selectedColor", Teks), ("selectedOffset", new Vector2(0, 4)));
            hl.gameObject.SetActive(false); card.gameObject.AddComponent<UIButtonSound>();
            var e = cp.GetArrayElementAtIndex(i);
            void P(string k, Object v) => e.FindPropertyRelative(k).objectReferenceValue = v;
            P("button", b); P("thumbnail", gbr); P("lockOverlay", kunci); P("number", nomor); P("title", nm); P("status", status); P("statusIcon", ikon); P("newBadge", lencana.gameObject);
        }
        so.ApplyModifiedPropertiesWithoutUndo();

        var rinci = I("Rincian", area, TL, 32, -216, 576, 88, S("Kit_PanelPadat"), null, true).transform;
        var sub = T("Subjudul", rinci, TL, 16, -14, 300, 7, "MAP 01 - PUSAT KOTA", TextAnchor.UpperLeft, Lembut, tipis);
        var nama = T("NamaMap", rinci, TL, 16, -28, 380, 15, "RUINED CITY", TextAnchor.UpperLeft, Teks, judul, 2);
        var baris = R("BarisRincian", rinci, TL, 16, -61, 420, 13);
        T("L_Kesulitan", baris, TL, 0, -3, 10, 7, "KESULITAN", TextAnchor.UpperLeft, Redup, tipis); R("Jarak", baris, TL, 0, 0, 1, 13);
        var tengkorak = new Image[4]; for (int k = 0; k < 4; k++) tengkorak[k] = Ik($"Tengkorak_{k + 1}", baris, TL, 0, -3, "Kit_IkonTengkorak");
        R("Jarak", baris, TL, 0, 0, 10, 13);
        T("L_Rekor", baris, TL, 0, -3, 10, 7, "REKOR", TextAnchor.UpperLeft, Redup, tipis); R("Jarak", baris, TL, 0, 0, 1, 13); Ik("IkonJam", baris, TL, 0, -2, "Kit_IkonWaktu"); R("Jarak", baris, TL, 0, 0, 0, 13);
        var rekor = T("Rekor", baris, TL, 0, -3, 10, 7, "--:--.--", TextAnchor.UpperLeft, Oranye); R("Jarak", baris, TL, 0, 0, 10, 13);
        T("L_Rahasia", baris, TL, 0, -3, 10, 7, "RUANG RAHASIA", TextAnchor.UpperLeft, Redup, tipis); R("Jarak", baris, TL, 0, 0, 1, 13); Ik("IkonPintu", baris, TL, 0, -2, "Kit_IkonPintu"); R("Jarak", baris, TL, 0, 0, 0, 13);
        var rahasia = T("Rahasia", baris, TL, 0, -3, 10, 7, "BELUM DITEMUKAN", TextAnchor.UpperLeft, Teks, tipis);
        var br = baris.gameObject.AddComponent<PixelRow>(); Set(br, ("gap", 3)); br.Layout();
        var mulai = TombolUtama("Mulai", rinci, MR, -16, 0, 116, 32, "MULAI");

        Petunjuk("PetunjukTombol", area, BL, 32, 16, 300, PixelRow.Side.Left, ("A D", "PILIH MAP"));
        var baru = Tautan("PermainanBaru", area, BR, -32, 16, "N", "PERMAINAN BARU");
        var tanya = Tanya(area, "PERMAINAN BARU?", "PROGRES AKAN DIHAPUS.", "YA, HAPUS", "BATAL", out var isi, out var ya, out var batal);
        Set(menu, ("catalog", cat), ("header", header), ("detailSubtitle", sub), ("detailName", nama), ("difficultyIcons", tengkorak), ("difficultyOn", S("Kit_IkonTengkorak")), ("difficultyOff", S("Kit_IkonTengkorakRedup")),
            ("recordText", rekor), ("secretText", rahasia), ("startButton", mulai), ("checkIcon", S("Kit_IkonCentang")), ("lockIcon", S("Kit_IkonGembok")), ("backButton", kembali), ("newGameButton", baru),
            ("confirmPanel", tanya), ("confirmText", isi), ("confirmYes", ya), ("confirmNo", batal));
        Simpan(scene, $"{n} kartu selebar layar, panel rincian, kotak tanya permainan baru");
    }

    // ================= Ranking =================

    static void Peringkat()
    {
        var area = LayarMenu("Ranking", out var scene, out var ui); var menu = ui.GetComponent<RankingMenu>();
        var kembali = Kepala(area, "Kit_JudulPiala", "RANKING", new Vector2(32, 20), out _);
        var cat = AssetDatabase.LoadAssetAtPath<ArenaCatalog>(Root + "/Data/ArenaCatalog.asset");
        string[] label = cat.arenas.Select(a => a.shortName).Append("TOTAL").ToArray(), id = cat.arenas.Select(a => a.name).Append(SaveSystem.TotalId).ToArray();
        var tab = new Button[label.Length]; var txt = new Text[label.Length]; var kunci = new GameObject[label.Length]; float x = 32;
        for (int i = 0; i < label.Length; i++)
        {
            bool bisaKunci = i > 0 && i < cat.arenas.Length; int w = Lebar(label[i]) + 28 + (bisaKunci ? 12 : 0); w += w % 2;
            tab[i] = Tab("Tab_" + label[i], area, x, -48, w, label[i], out _, out txt[i]);
            if (bisaKunci) kunci[i] = Ik("Gembok", tab[i].transform, ML, Mathf.Floor((w - Lebar(label[i])) / 2f) - 6, 0.5f, "Kit_IkonGembok", Redup).gameObject;
            x += w + 4;
        }

        var tabel = I("Daftar", area, TL, 32, -74, 576, 240, S("Kit_PanelPadat"), null, true).transform;
        string[] kolom = { "#", "PEMAIN", "KARAKTER", "WAKTU" }; float[] kx = { 34, 112, 312, 0 };
        for (int k = 0; k < 3; k++) T("H_" + kolom[k], tabel, TL, kx[k], -11, 100, 7, kolom[k], TextAnchor.UpperLeft, Oranye);
        T("H_WAKTU", tabel, TR, -20, -11, 100, 7, "WAKTU", TextAnchor.UpperRight, Oranye);
        var no = new Text[10]; var nama = new Text[10]; var kar = new Text[10]; var waktu = new Text[10]; var medali = new Image[3]; GameObject sorot = null;
        for (int r = 0; r < 10; r++)
        {
            float y = -25 - r * 21;
            if (r % 2 == 0) I("Pita_" + (r + 1), tabel, TL, 6, y, 564, 21, S("Kit_Putih"), Pita, true);
            if (r == 0) sorot = I("SorotPertama", tabel, TL, 6, y, 564, 21, S("Kit_Putih"), Hex("4A3423"), true).gameObject;
            if (r < 3) medali[r] = Ik("Medali_" + (r + 1), tabel, TL, 16, y - 6, $"Kit_Medali{r + 1}");
            no[r] = T("Peringkat_" + (r + 1), tabel, TL, kx[0], y - 7, 40, 7, $"{r + 1}.", TextAnchor.UpperLeft, Teks);
            nama[r] = T("Pemain_" + (r + 1), tabel, TL, kx[1], y - 7, 180, 7, "---", TextAnchor.UpperLeft, Teks);
            kar[r] = T("Karakter_" + (r + 1), tabel, TL, kx[2], y - 7, 120, 7, "---", TextAnchor.UpperLeft, Teks);
            waktu[r] = T("Waktu_" + (r + 1), tabel, TR, -20, y - 7, 100, 7, "--:--.--", TextAnchor.UpperRight, Teks);
        }
        var kosong = T("Kosong", tabel, MID, 0, 0, 300, 8, "", TextAnchor.MiddleCenter, Redup);
        Petunjuk("PetunjukTombol", area, BL, 32, 16, 300, PixelRow.Side.Left, ("A D", "PINDAH TAB"));
        Set(menu, ("tabIds", id), ("tabs", tab), ("rankTexts", no), ("nameTexts", nama), ("characterTexts", kar), ("timeTexts", waktu), ("emptyText", kosong), ("backButton", kembali),
            ("tabLabels", txt), ("tabLocks", kunci), ("tabActive", S("Kit_TabAktif")), ("tabIdle", S("Kit_TabDiam")), ("medals", medali), ("firstRowHighlight", sorot));
        Simpan(scene, $"{label.Length} tab, tabel 10 baris selebar layar");
    }

    // ================= Ending =================

    static void Akhir()
    {
        var scene = Buka("Ending"); var ui = Akar(scene, "UI"); var em = ui.GetComponent<EndingMenu>(); var area = ui.transform.Find("Area"); Kosongkan(area);
        int n = AssetDatabase.LoadAssetAtPath<ArenaCatalog>(Root + "/Data/ArenaCatalog.asset").arenas.Length;
        Gelap("LatarGelap", area, 95);
        var bawah = I("GradasiBawah", area, BL, 0, 60, 0, 110, S("Kit_GradasiBawah"), Hex("12101A", 255)); bawah.rectTransform.anchorMax = new Vector2(1, 0); // kaki gedung menyatu dengan tanah
        var tanah = I("Tanah", area, BL, 0, 0, 0, 60, S("Kit_Putih"), Hex("12101A")); tanah.rectTransform.anchorMax = new Vector2(1, 0);
        float h = 150 + n * 22; h += h % 2;
        var box = I("Kotak", area, MID, 0, 0, 380, h, S("Kit_Panel"), null, true).transform;
        T("Judul", box, TC, 0, -20, 340, 15, "CORE SYSTEM HANCUR", TextAnchor.UpperCenter, Oranye, judul, 2);
        var total = I("BarisTotal", box, TL, 20, -50, 340, 34, S("Kit_Putih"), Hex("4A3423"), true).transform;
        Ik("IkonPiala", total, TL, 14, -9, "Kit_JudulPiala"); T("L_Total", total, ML, 42, 0, 120, 8, "WAKTU TOTAL", TextAnchor.MiddleLeft, Teks);
        var vTotal = T("V_Total", total, TR, -14, -10, 160, 15, "00:00.00", TextAnchor.UpperRight, Oranye, judul, 2);
        var nm = new Text[n]; var wk = new Text[n];
        for (int i = 0; i < n; i++)
        {
            float y = -88 - i * 22; if (i % 2 == 0) I("Pita_" + (i + 1), box, TL, 20, y, 340, 22, S("Kit_Putih"), Pita, true);
            Ik("IkonJam_" + (i + 1), box, TL, 34, y - 7, "Kit_IkonWaktu");
            nm[i] = T($"Area_{i + 1}", box, TL, 62, y - 7, 180, 7, "---", TextAnchor.UpperLeft, Teks); wk[i] = T($"Waktu_{i + 1}", box, TR, -34, y - 7, 100, 7, "--:--.--", TextAnchor.UpperRight, Teks);
        }
        var ket = T("Keterangan", box, BC, 0, 47, 340, 7, "WAKTU TOTAL HANYA DIHITUNG BILA MULAI DARI RUINED CITY.", TextAnchor.UpperCenter, Redup, tipis);
        var rank = Tombol("LihatRanking", box, BC, -78, 16, 144, 24, "LIHAT RANKING"); var main = Tombol("MainMenu", box, BC, 78, 16, 144, 24, "MAIN MENU");
        Set(em, ("totalText", vTotal), ("areaNames", nm), ("areaTimes", wk), ("partialNote", ket.gameObject), ("rankingButton", rank), ("menuButton", main));
        Simpan(scene, $"panel kit, waktu total besar, {n} map");
    }

    // ================= Scene level: HUD, inventory, pause, area selesai, game over, tutorial =================

    static void Level(string nama)
    {
        var scene = Buka(nama); var ui = Akar(scene, "UI").transform;
        Hud(ui.Find("HUD").GetComponent<HUD>());
        PanelInventory(ui.Find("Inventory").GetComponent<InventoryPanel>());
        Jeda(ui.Find("Pause").GetComponent<PauseMenu>());
        Hasil(ui.Find("AreaResult").GetComponent<AreaResultPanel>());
        Tamat(ui.Find("GameOver").GetComponent<GameOverPanel>());
        Simpan(scene, "HUD, inventory, pause, area selesai, game over");
    }

    static SegmentBar Bar(string name, Transform p, float x, float y, int maxW, int pitch, Color32 warna)
    {
        var bingkai = I(name + "_Bingkai", p, TL, x - 1, y + 1, maxW + 2, 9, S("Kit_BingkaiBar"), null, true);
        var bar = R(name, p, TL, x, y, maxW, 7).gameObject.AddComponent<SegmentBar>();
        Set(bar, ("segment", S("Kit_Ruas")), ("fullColor", warna), ("emptyColor", Kosong), ("maxWidth", maxW), ("maxPitch", pitch), ("height", 7), ("frame", bingkai.rectTransform));
        return bar;
    }

    // Huruf tombol kecil di pojok slot (mengikuti pengaturan kontrol).
    static void PojokTombol(Transform slot, string aksi)
    {
        var t = T("Tombol", slot, TL, 4, -4, 30, 7, KeyNames.First(aksi), TextAnchor.UpperLeft, Lembut);
        Set(t.gameObject.AddComponent<HudKeyHint>(), ("action", aksi), ("keyText", t), ("maxKeyWidth", 30));
    }

    static void Hud(HUD hud)
    {
        var t = hud.transform; var lama = new SerializedObject(hud);
        Object granat = lama.FindProperty("grenades").objectReferenceValue, medkit = lama.FindProperty("medkits").objectReferenceValue;
        foreach (var n in new[] { "KiriAtas", "KananAtas", "KiriBawah", "KananBawah", "TombolJeda" }) { var c = t.Find(n); if (c != null) Object.DestroyImmediate(c.gameObject); }
        var vignet = t.Find("VignetKritis").GetComponent<Image>();

        // Kiri atas: potret, nama, HP, nyawa.
        var ka = I("KiriAtas", t, TL, 8, -8, 176, 42, S("Kit_Panel"), null, true).transform;
        I("BingkaiPotret", ka, TL, 6, -6, 30, 30, S("Kit_Slot"), null, true); I("LatarPotret", ka, TL, 8, -8, 26, 26, S("Kit_Putih"), Sorot);
        var potret = I("Potret", ka, TL, 9, -9, 24, 24, null);
        var nama = T("Nama", ka, TL, 43, -7, 80, 7, "REX", TextAnchor.UpperLeft, Teks); var kritis = T("Kritis", ka, TR, -8, -7, 60, 7, "KRITIS!", TextAnchor.UpperRight, Merah);
        Ik("IkonHP", ka, TL, 43, -18, "Kit_IkonHP"); var hp = Bar("HP_Bar", ka, 54, -18, 90, 12, Merah);
        var hpT = T("HP_Text", ka, TR, -8, -18, 24, 7, "150", TextAnchor.UpperRight, Teks);
        var hati = new Image[3]; for (int i = 0; i < 3; i++) hati[i] = Ik($"Nyawa_{i + 1}", ka, TL, 43 + i * 10, -30, "Kit_Hati");

        // Kanan atas: waktu area, tombol jeda.
        int tw = Lebar("00:00.00"); var wa = I("KananAtas", t, TR, -8, -8, 7 + 9 + 6 + tw + 8, 21, S("Kit_Panel"), null, true).transform;
        Ik("IkonWaktu", wa, TL, 7, -6, "Kit_IkonWaktu"); var timer = T("Timer", wa, TL, 22, -7, tw, 7, "00:00.00", TextAnchor.UpperLeft, Teks);
        Petunjuk("TombolJeda", t, TR, -8, -34, 90, PixelRow.Side.Right, ("System/Pause", "JEDA"));

        // Kiri bawah: senjata dan amunisi.
        var kb = I("KiriBawah", t, BL, 8, 8, 164, 46, S("Kit_Panel"), null, true).transform;
        I("Slot", kb, TL, 5, -5, 36, 36, S("Kit_Slot"), null, true); var senjata = I("IkonSenjata", kb, TL, 7, -7, 32, 32, null); senjata.preserveAspect = true;
        var label = T("LabelSenjata", kb, TL, 49, -8, 108, 7, "RIFLE COMMON", TextAnchor.UpperLeft, Teks);
        var peluru = I("IkonPeluru", kb, TL, 49, -19, 4, 8, Sp(Root + "/Art/UI/Skin/Hud/Hud_Bullet.png")); var amunisi = T("Amunisi", kb, TL, 58, -20, 90, 7, "30 / 30", TextAnchor.UpperLeft, Teks);
        var bar = Bar("Peluru_Bar", kb, 50, -32, 104, 6, Oranye);
        var isi = Petunjuk("TombolIsiUlang", kb, TL, 49, -29, 108, PixelRow.Side.Left, ("Gameplay/Reload", "ISI ULANG")); isi.gameObject.SetActive(false);
        Set(isi.GetComponentInChildren<HudKeyHint>(true), ("maxKeyWidth", 46)); // tutup tombol dan tulisannya muat di dalam panel senjata

        // Kanan bawah: medkit dan granat.
        var kn = R("KananBawah", t, BR, -8, 8, 76, 36);
        Image Slot(string n, float x, Sprite ikon, string aksi, out Image gambar, out Text jumlah)
        {
            var s = I(n, kn, BR, x, 0, 36, 36, S("Kit_Slot"), null, true); gambar = I("Ikon", s.transform, TL, Mathf.Floor((36 - ikon.rect.width * 2) / 2f), -11, ikon.rect.width * 2, ikon.rect.height * 2, ikon);
            PojokTombol(s.transform, aksi); jumlah = T("Jumlah", s.transform, BR, -4, 3, 24, 7, "x0", TextAnchor.LowerRight, Teks); return s;
        }
        var slotM = Slot("SlotMedkit", -40, S("Kit_IkonMedkit"), "Gameplay/UseMedkit", out var ikM, out var jmM); Slot("SlotGranat", 0, Sp(Root + "/Art/UI/Prototype/Icon_Grenade.png"), "Gameplay/ThrowGrenade", out var ikG, out var jmG);
        ikG.rectTransform.anchoredPosition += new Vector2(2, 2);

        Set(hud, ("portrait", potret), ("nameText", nama), ("criticalText", kritis), ("hpBar", hp), ("hpText", hpT), ("lowHpVignette", vignet), ("lifeIcons", hati), ("lifeFull", S("Kit_Hati")), ("lifeEmpty", S("Kit_HatiKosong")),
            ("weaponIcon", senjata), ("ammoText", amunisi), ("weaponLabel", label), ("ammoIcon", peluru), ("ammoBar", bar), ("reloadHint", isi.gameObject), ("timerText", timer), ("grenades", granat), ("grenadeText", jmG), ("grenadeIcon", ikG),
            ("medkits", medkit), ("medkitText", jmM), ("medkitIcon", ikM), ("medkitSlot", slotM), ("slotNormal", S("Kit_Slot")), ("slotActive", S("Kit_SlotAktif")));

        // Bar boss dan banner petunjuk: objeknya tetap (dirujuk skrip lain), isinya ditata ulang.
        var boss = (RectTransform)t.Find("AtasTengah"); boss.anchoredPosition = new Vector2(0, -8); boss.sizeDelta = new Vector2(240, 34); boss.GetComponent<Image>().sprite = S("Kit_Panel");
        Kosongkan(boss);
        var nb = T("NamaBoss", boss, TC, 0, -7, 220, 7, "BOSS", TextAnchor.UpperCenter, Teks, null, 1, 1);
        I("HP_Frame", boss, TC, 0, -18, 224, 11, S("Kit_BingkaiBar"), null, true);
        Image Batang(string n, Color32 w) { var b = I(n, boss, TC, 0, -20, 220, 7, S("Kit_Ruas"), w); b.type = Image.Type.Filled; b.fillMethod = Image.FillMethod.Horizontal; b.fillOrigin = 0; b.fillAmount = 1f; return b; }
        var jejak = Batang("HP_Jejak", Hex("F4E9D8", 190)); var isiHp = Batang("HP_Fill", Merah);
        Set(boss.GetComponent<BossHealthBar>(), ("fill", isiHp), ("trail", jejak), ("nameText", nb), ("normalColor", Merah), ("rageColor", Oranye));

        var banner = (RectTransform)t.Find("Petunjuk"); banner.anchoredPosition = new Vector2(0, -54); banner.sizeDelta = new Vector2(250, 21); banner.GetComponent<Image>().sprite = S("Kit_Panel"); Kosongkan(banner);
        Ik("Ikon", banner, ML, 8, 0, "Kit_Wajik"); var bt = TPenuh("Teks", banner, "", TextAnchor.MiddleLeft, Teks); bt.rectTransform.offsetMin = new Vector2(20, 0); bt.lineSpacing = 1f;
        Set(banner.GetComponent<HintBanner>(), ("label", bt));

        var tut = t.Find("Tutorial"); if (tut != null) Tutorial(tut.GetComponent<TutorialHint>());
    }

    static void Tutorial(TutorialHint tut)
    {
        var box = (RectTransform)tut.transform; box.sizeDelta = new Vector2(304, 46); box.anchoredPosition = new Vector2(44, 8); // tengah ruang kosong antara panel senjata dan slot item
        box.GetComponent<Image>().sprite = S("Kit_Panel"); Kosongkan(box);
        var jd = T("Judul", box, TL, 10, -8, 200, 7, "1/5 BERGERAK", TextAnchor.UpperLeft, Oranye);
        var cap = Tutup(box, TR, -8, -6, "SPASI", out var huruf); cap.name = "Tombol_Lewati";
        var lewati = T("Lewati", box, TR, -8 - cap.sizeDelta.x - 5, -8, 60, 7, "LEWATI", TextAnchor.UpperRight, Lembut);
        var baris = R("Baris", box, BC, 0, 7, 288, 13); var catatan = T("Catatan", box, BC, 0, 11, 288, 7, "", TextAnchor.UpperCenter, Teks);
        Set(tut, ("title", jd), ("row", baris), ("note", catatan), ("skipCap", cap), ("skipKey", huruf), ("skipLabel", lewati.rectTransform), ("keyCapSprite", S("Kit_TutupTombol")), ("font", tebal), ("capHeight", 13), ("capPadding", 3), ("labelGap", 5), ("itemGap", 12));
        // Label halaman pendek agar muat satu baris di antara panel HUD kiri dan kanan.
        var so = new SerializedObject(tut); var pages = so.FindProperty("pages");
        for (int i = 0; i < pages.arraySize; i++)
        {
            var items = pages.GetArrayElementAtIndex(i).FindPropertyRelative("items");
            for (int k = 0; k < items.arraySize; k++) { var l = items.GetArrayElementAtIndex(k).FindPropertyRelative("label"); if (l.stringValue == "Panjat tangga") l.stringValue = "Panjat"; if (l.stringValue == "Isi peluru") l.stringValue = "Isi ulang"; }
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void PanelInventory(InventoryPanel inv)
    {
        var so = new SerializedObject(inv); var panel = ((GameObject)so.FindProperty("panel").objectReferenceValue).transform; Kosongkan(panel);
        var rt = (RectTransform)panel; rt.anchoredPosition = new Vector2(0, 18); rt.sizeDelta = new Vector2(376, 212);
        var bg = panel.GetComponent<Image>(); bg.sprite = S("Kit_PanelPadat"); bg.type = Image.Type.Sliced; bg.color = Color.white; bg.pixelsPerUnitMultiplier = 100f / 32f;
        var gelap = (GameObject)so.FindProperty("dimmer").objectReferenceValue; if (gelap != null) gelap.GetComponent<Image>().color = (Color)Hex("0D0916", 150);
        Ik("IkonJudul", panel, TL, 16, -14, "Kit_JudulTas"); T("Judul", panel, TL, 40, -14, 200, 15, "INVENTORY", TextAnchor.UpperLeft, Oranye, judul, 2);
        Petunjuk("Tutup", panel, TR, -16, -15, 120, PixelRow.Side.Right, ("Gameplay/Inventory", "TUTUP"));
        Garisan(panel, 16, -38, 344);

        InventorySlotView Slot(string n, float x, float y, int uk, string aksi)
        {
            var s = I(n, panel, TL, x, y, uk, uk, S("Kit_Slot"), null, true); s.raycastTarget = true;
            var pilih = Isi(Penuh("Pilih", s.transform), S("Kit_SlotAktif"), null, true); pilih.enabled = false;
            var ikon = I("Ikon", s.transform, MID, 0, 0, 16, 16, null); ikon.enabled = false;
            if (aksi != null) PojokTombol(s.transform, aksi);
            var jumlah = T("Jumlah", s.transform, BR, -4, 4, 28, 7, "", TextAnchor.LowerRight, Teks);
            var v = s.gameObject.AddComponent<InventorySlotView>(); Set(v, ("icon", ikon), ("count", jumlah), ("selection", pilih));
            return v;
        }
        void Kepalaan(string n, float x) => T("H_" + n, panel, TL, x, -48, 120, 7, n, TextAnchor.UpperLeft, Lembut);
        Kepalaan("SENJATA", 16); Kepalaan("STORAGE", 160); Kepalaan("KEY ITEM", 304);
        var melee = Slot("Melee", 16, -62, 36, "Gameplay/SelectMelee"); var r1 = Slot("Ranged1", 58, -62, 36, "Gameplay/SelectRanged1"); var r2 = Slot("Ranged2", 100, -62, 36, "Gameplay/SelectRanged2");
        var simpan = new InventorySlotView[6]; for (int i = 0; i < 6; i++) simpan[i] = Slot($"Storage{i + 1}", 160 + i % 3 * 42, -62 - i / 3 * 42, 36, null);
        var kunci = new InventorySlotView[4]; for (int i = 0; i < 4; i++) kunci[i] = Slot($"Key{i + 1}", 304 + i % 2 * 30, -62 - i / 2 * 30, 26, null);

        var info = I("KotakInfo", panel, TL, 16, -150, 344, 34, S("Kit_Putih"), Pita, true).transform;
        var jd = T("NamaItem", info, TL, 10, -8, 324, 7, "", TextAnchor.UpperLeft, Oranye); var ket = T("Keterangan", info, TL, 10, -20, 324, 7, "", TextAnchor.UpperLeft, Teks, tipis);
        Petunjuk("PetunjukTombol", panel, BL, 16, 9, 344, PixelRow.Side.Left, ("Gameplay/DropItem", "BUANG"), ("Gameplay/UseMedkit", "PAKAI MEDKIT"));
        Set(inv, ("panelArea", rt), ("meleeSlot", melee), ("rangedSlots", new Object[] { r1, r2 }), ("storageSlots", simpan), ("keySlots", kunci), ("infoTitle", jd), ("infoText", ket));
    }

    static void Jeda(PauseMenu pause)
    {
        var panel = pause.transform.Find("Panel"); Kosongkan(panel); var bg = panel.GetComponent<Image>(); bg.color = (Color)Hex("0D0916", 175);
        var box = I("Kotak", panel, MID, 0, 0, 240, 200, S("Kit_PanelPadat"), null, true).transform;
        T("Judul", box, TC, 0, -20, 200, 15, "PAUSE", TextAnchor.UpperCenter, Teks, judul, 2, 2);
        var sub = R("BarisArea", box, TC, 0, -44, 220, 13); var area = T("NamaArea", sub, TL, 0, -3, 10, 7, "RUINED CITY", TextAnchor.UpperLeft, Lembut, tipis);
        I("Pemisah", sub, TL, 0, -2, 1, 9, S("Kit_Putih"), Sorot); Ik("IkonJam", sub, TL, 0, -2, "Kit_IkonWaktu"); var waktu = T("Waktu", sub, TL, 0, -3, 10, 7, "00:00.00", TextAnchor.UpperLeft, Oranye);
        var row = sub.gameObject.AddComponent<PixelRow>(); Set(row, ("side", (int)PixelRow.Side.Center), ("gap", 7)); row.Layout();
        var tombol = R("Tombol", box, TC, 0, -66, 200, 84);
        var lanjut = Tombol("Lanjutkan", tombol, TC, 0, 0, 200, 24, "LANJUTKAN"); var atur = Tombol("Pengaturan", tombol, TC, 0, -30, 200, 24, "PENGATURAN"); var menu = Tombol("MainMenu", tombol, TC, 0, -60, 200, 24, "MAIN MENU");
        Garisan(box, 20, -164, 200);
        Petunjuk("PetunjukTombol", box, BC, 0, 13, 220, PixelRow.Side.Center, ("W S", "PILIH"), ("ESC", "LANJUTKAN"));
        var tanya = Tanya(panel, "KE MAIN MENU?", "KEMAJUAN DI AREA INI AKAN HILANG.\nARENA YANG TERBUKA TETAP TERSIMPAN. LANJUT?", "YA, KELUAR", "BATAL", out _, out var ya, out var batal);
        Set(pause, ("panel", panel.gameObject), ("buttons", tombol.gameObject), ("resumeButton", lanjut), ("settingsButton", atur), ("mainMenuButton", menu), ("confirm", tanya), ("confirmYes", ya), ("confirmNo", batal), ("areaText", area), ("timeText", waktu));
    }

    static void Hasil(AreaResultPanel hasil)
    {
        var panel = hasil.transform.Find("Panel"); Kosongkan(panel); panel.GetComponent<Image>().color = (Color)Hex("0D0916", 175);
        var box = I("Kotak", panel, MID, 0, 0, 340, 272, S("Kit_PanelPadat"), null, true).transform;
        var jd = T("Judul", box, TC, 0, -18, 310, 15, "AREA 1 SELESAI", TextAnchor.UpperCenter, Teks, judul, 2, 1);
        var sub = T("NamaArea", box, TC, 0, -41, 310, 7, "RUINED CITY", TextAnchor.UpperCenter, Oranye);
        (string ikon, string label)[] baris = { ("Kit_IkonWaktu", "WAKTU AREA"), ("Kit_IkonPiala", "TOTAL SEMENTARA"), ("Kit_IkonPintu", "SECRET MISSION"), ("Kit_IkonTengkorakOranye", "GAME OVER") }; var nilai = new Text[4];
        for (int i = 0; i < 4; i++)
        {
            var b = I("Baris_" + baris[i].label, box, TL, 20, -57 - i * 22, 300, 22, S("Kit_Putih"), i % 2 == 0 ? Pita : Panel, true).transform; var s = S(baris[i].ikon);
            I("Ikon", b, TL, 10 + Mathf.Floor((9 - s.rect.width) / 2f), -Mathf.Floor((22 - s.rect.height) / 2f), s.rect.width, s.rect.height, s);
            T("Label", b, TL, 28, -7, 150, 7, baris[i].label, TextAnchor.UpperLeft, Lembut, tipis); nilai[i] = T("Nilai", b, TR, -10, -7, 130, 7, "", TextAnchor.UpperRight, Teks);
        }
        var next = R("Berikutnya", box, TL, 20, -157, 300, 54);
        var bingkai = I("Bingkai", next, TL, 0, 0, 104, 54, S("Kit_PanelPadat"), null, true); var lubang = R("Lubang", bingkai.transform, TL, 4, -4, 96, 46); lubang.gameObject.AddComponent<RectMask2D>();
        var gbr = I("Gambar", lubang, MID, 0, 10, 176, 80, null); // bagian tengah bawah gambar kartu map
        var nl = T("Label", next, TL, 116, -16, 180, 7, "BERIKUTNYA - AREA 2", TextAnchor.UpperLeft, Redup, tipis); var nn = T("Nama", next, TL, 116, -30, 180, 7, "ABANDONED FACTORY", TextAnchor.UpperLeft, Teks);
        var ket = T("Catatan", box, TC, 0, -180, 310, 7, "", TextAnchor.UpperCenter, Lembut, tipis);
        var lanjut = TombolUtama("Lanjut", box, BC, 0, 18, 140, 30, "LANJUT");
        Set(hasil, ("areaTitle", jd), ("splitText", nilai[0]), ("totalText", nilai[1]), ("secretText", nilai[2]), ("gameOverText", nilai[3]), ("noteText", ket), ("continueButton", lanjut), ("areaSubtitle", sub), ("nextBox", next.gameObject), ("nextThumbnail", gbr), ("nextLabel", nl), ("nextName", nn));
    }

    static void Tamat(GameOverPanel tamat)
    {
        var panel = tamat.transform.Find("Panel"); Kosongkan(panel); panel.GetComponent<Image>().color = (Color)Hex("0D0916", 205);
        var box = I("Kotak", panel, MID, 0, 0, 288, 196, S("Kit_PanelPadat"), null, true).transform;
        // GAME OVER = huruf judul 2x (tetap piksel bulat), di antara dua garis belang bahaya.
        var jd = T("Judul", box, TC, 0, -22, 130, 15, "GAME OVER", TextAnchor.UpperCenter, Merah, judul, 1); jd.rectTransform.localScale = new Vector3(2, 2, 1);
        var area = T("NamaArea", box, TC, 0, -62, 250, 7, "RUINED CITY", TextAnchor.UpperCenter, Lembut);
        foreach (var (n, y) in new[] { ("BelangAtas", -8f), ("BelangBawah", -78f) }) { var g = I(n, box, TC, 0, y, 256, 4, S("Kit_BelangDatar"), C(255, 255, 255, 200)); g.type = Image.Type.Tiled; }
        var ulangi = Tombol("Ulangi", box, TC, 0, -94, 200, 24, "ULANGI AREA"); var main = Tombol("MainMenu", box, TC, 0, -124, 200, 24, "MAIN MENU");
        Garisan(box, 44, -160, 200); Petunjuk("PetunjukTombol", box, BC, 0, 13, 220, PixelRow.Side.Center, ("W S", "PILIH"));
        Set(tamat, ("panel", panel.gameObject), ("areaNameText", area), ("retryButton", ulangi), ("mainMenuButton", main));
    }

    // ================= Layar pembuka dan cutscene akhir =================

    static void PembukaDanCutscene()
    {
        // Layar pembuka tetap milik BuildLayarPembuka.cs; di sini hanya tulisannya dirapikan ke kisi piksel.
        var s = Buka("SplashScreen"); int n = 0;
        foreach (var t in s.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Text>(true))) { RapikanTeks(t); t.rectTransform.sizeDelta = new Vector2(t.rectTransform.sizeDelta.x, 12); n++; } // tinggi genap: tepat di piksel
        // Tembakan Rex memakai variasi suara rifle yang sama dengan di dalam game, sedikit di bawahnya (usulan).
        var adegan = s.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<SplashStage>(true)).First(); var data = (SplashData)new SerializedObject(adegan).FindProperty("data").objectReferenceValue;
        Set(adegan, ("gunClips", Enumerable.Range(1, 3).Select(i => AssetDatabase.LoadAssetAtPath<AudioClip>(Root + $"/Audio/SFX/sfx_rifle_fire_0{i}.wav")).ToArray())); Set(data, ("shotVolume", 0.32f));
        Simpan(s, $"{n} tulisan rata piksel, 3 variasi suara tembakan");

        s = Buka("Cutscene_Ending"); var area = Akar(s, "UI").transform.Find("Area");
        var teks = area.Find("Teks").GetComponent<Text>(); RapikanTeks(teks); teks.rectTransform.pivot = BC; teks.rectTransform.anchoredPosition = Vector2.zero; teks.rectTransform.sizeDelta = new Vector2(560, 34); // setinggi bilah hitam bawah
        var lama = area.Find("Lewati"); int urut = lama.GetSiblingIndex(); Object.DestroyImmediate(lama.gameObject);
        Petunjuk("Lewati", area, TR, -16, -11, 160, PixelRow.Side.Right, ("System/Skip", "LEWATI")).transform.SetSiblingIndex(urut);
        var kartu = area.Find("Judul").GetComponent<Image>(); kartu.sprite = Sp(Pembuka + "Logo_Utuh.png"); kartu.type = Image.Type.Simple; kartu.preserveAspect = false;
        kartu.rectTransform.sizeDelta = kartu.sprite.rect.size; kartu.rectTransform.anchoredPosition = new Vector2(0, 0.5f); // tinggi gambar ganjil: geser setengah supaya tepat di piksel
        Simpan(s, "tulisan rata piksel, tutup tombol LEWATI, kartu judul memakai logo baru");
    }

    // PixelText harus di atas Shadow agar bayangannya ikut rapi.
    static void RapikanTeks(Text t)
    {
        if (t.GetComponent<PixelText>() != null) return;
        var p = t.gameObject.AddComponent<PixelText>(); int naik = t.GetComponents<Shadow>().Length;
        for (int i = 0; i < naik; i++) UnityEditorInternal.ComponentUtility.MoveComponentUp(p);
        Set(p, ("descent", t.font == judul ? 1 : 2));
    }

    // ================= Penanda [E] di dunia game =================

    static void Penanda()
    {
        foreach (var p in new[] { "/Prefabs/Items/ItemPickup.prefab", "/Prefabs/Level/ItemChest.prefab" })
        {
            var root = PrefabUtility.LoadPrefabContents(Root + p); int n = GantiPenanda(root.GetComponentsInChildren<Transform>(true));
            PrefabUtility.SaveAsPrefabAsset(root, Root + p); PrefabUtility.UnloadPrefabContents(root); log.AppendLine($"{Path.GetFileName(p)}: {n} penanda");
        }
        foreach (var s in Levels)
        {
            var scene = Buka(s); int n = GantiPenanda(scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)));
            Simpan(scene, $"{n} penanda tombol interaksi");
        }
    }

    static int GantiPenanda(IEnumerable<Transform> semua)
    {
        var unlit = AssetDatabase.FindAssets("Sprite-Unlit-Default t:Material").Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<Material>).First(m => m != null); int n = 0;
        foreach (var t in semua.Where(x => x != null && x.name == "Prompt_E").ToList())
        {
            if (PrefabUtility.IsPartOfPrefabInstance(t.gameObject)) continue; // ikut prefabnya
            int urut = t.TryGetComponent<MeshRenderer>(out var lama) ? lama.sortingOrder : 50, lapis = lama != null ? lama.sortingLayerID : 0;
            if (t.TryGetComponent<KeyPrompt>(out var kp)) { urut = t.Find("Tutup").GetComponent<SpriteRenderer>().sortingOrder; Object.DestroyImmediate(kp); Kosongkan(t); }
            foreach (var c in new Component[] { t.GetComponent<TextMesh>(), t.GetComponent<MeshRenderer>() }) if (c != null) Object.DestroyImmediate(c);
            t.localScale = new Vector3(1f / t.parent.lossyScale.x, 1f / t.parent.lossyScale.y, 1f); t.localRotation = Quaternion.identity;
            var cap = new GameObject("Tutup").transform; cap.SetParent(t, false); cap.localPosition = new Vector3(0, 6.5f / 32f, 0);
            var sr = cap.gameObject.AddComponent<SpriteRenderer>(); sr.sprite = S("Kit_TutupTombol"); sr.sharedMaterial = unlit; sr.drawMode = SpriteDrawMode.Sliced; sr.size = new Vector2(14 / 32f, 13 / 32f); sr.sortingLayerID = lapis; sr.sortingOrder = urut;
            var hr = new GameObject("Huruf").transform; hr.SetParent(t, false); hr.localPosition = new Vector3(0, 4f / 32f, 0); // garis dasar huruf: 4 px dari bawah tutup
            var mf = hr.gameObject.AddComponent<MeshFilter>(); var mr = hr.gameObject.AddComponent<MeshRenderer>(); mr.sharedMaterial = tebal.material; mr.sortingLayerID = lapis; mr.sortingOrder = urut + 1;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = false;
            Set(t.gameObject.AddComponent<KeyPrompt>(), ("cap", sr), ("letters", mf), ("font", tebal)); n++;
        }
        return n;
    }
}
