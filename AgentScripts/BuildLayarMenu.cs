using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Core;
using LastResistance.Meta;
using LastResistance.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

// Layar Pilih Map, Ranking, Pause, dan Area Selesai gaya desain "Pilih map@1x", "Ranking@1x", "Pause@1x", "Area selesai@1x"
// (Assets, 14 Desember 2026), palet dan pembantu UI sama dengan BuildMenuKit (1 unit kanvas = 1 piksel layar 640 × 360).
// Gambar kecil kartu map dipotong dari layer map (Kota/Lab dilukis 2x lalu dikecilkan tepat 2x, Pabrik 1x dipotong langsung);
// The CORE Facility belum punya map, sementara memakai ruang lab SUBJECT-07. Pause dan Area Selesai diganti di Level 1–3 dan
// Final. Jalankan sesudah BuildObjekHidup (BuildUjiMap memulihkan scene level dari cadangan). Bisa dijalankan ulang.
// DIGANTIKAN 23 Desember 2026: tampilan layar ini sekarang ditata AgentScripts/RapikanUI.cs. Skrip ini menimpa tampilan baru;
// bila terpaksa dijalankan, jalankan RapikanUI "semua" sesudahnya.
public static class BuildLayarMenu
{
    const string Root = "Assets/_Project";
    const string Kit = Root + "/Art/UI/Skin/HudKit/";
    const string Kota = Root + "/Art/Environment/Maps/Kota/";
    const string Maps = Root + "/Art/Environment/Maps/";

    static Color32 C(int r, int g, int b, int a = 255) => new Color32((byte)r, (byte)g, (byte)b, (byte)a);
    static Color32 Hex(string h, int a = 255) { ColorUtility.TryParseHtmlString("#" + h, out var c); var c32 = (Color32)c; c32.a = (byte)a; return c32; }
    static readonly Color32 Garis = Hex("0D0916"), Sorot = Hex("3B2E57"), Teks = Hex("F4E9D8"), Panel = Hex("161024");
    static readonly Color32 Oranye = Hex("F5B041"), OranyeGelap = Hex("C98A2E"), Redup = Hex("8E8299"), Lembut = Hex("B8A9D9"), Hijau = Hex("5BD17A");
    static readonly Color32 Tinta = Hex("161024"), Baris = Hex("221A38"), Ungu = Hex("2E2347"), UnguTepi = Hex("4A3B6B");

    static Font font;
    static StringBuilder log;

    // Hanya memotong ulang gambar kecil kartu map (setelah gambar map berubah); scene menu tidak disentuh.
    // Kartu Ruined City, Factory, dan Contaminated: jalankan RapikanUI "gambar".
    public static string GambarKecil() { log = new StringBuilder(); Thumbnails(); return log.ToString(); }

    public static string Run()
    {
        log = new StringBuilder();
        font = AssetDatabase.LoadAssetAtPath<Font>(Root + "/Art/UI/Fonts/LR_Pixel.fontsettings");
        Art();
        Thumbnails();
        Catalog();
        BuildLevelSelect();
        BuildRanking();
        foreach (var s in new[] { "Level1_RuinedCity", "Level2_Factory", "Level3_ContaminatedZone", "Final_CoreFacility" }) BuildLevelPanels(s);
        // Final_CoreFacility disembunyikan dulu (14 Desember 2026), panelnya tetap disamakan agar siap dipakai lagi.
        return log.ToString();
    }

    // ================= Gambar =================

    class Img
    {
        public int w, h; public Color32[] px;
        public Img(int w, int h) { this.w = w; this.h = h; px = new Color32[w * h]; }
        public void Set(int x, int y, Color32 c) { if (x >= 0 && y >= 0 && x < w && y < h) px[y * w + x] = c; }
        public void Rect(int x0, int y0, int x1, int y1, Color32 c) { for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) Set(x, y, c); }
        public void Pattern(string[] rows, Dictionary<char, Color32> map)
        {
            for (int y = 0; y < rows.Length; y++) for (int x = 0; x < rows[y].Length; x++) if (map.TryGetValue(rows[y][x], out var c)) Set(x, y, c);
        }
    }

    static readonly List<(string path, Vector4 border)> Written = new List<(string, Vector4)>();

    static void Save(Img img, string name, Vector4 border)
    {
        var tex = new Texture2D(img.w, img.h, TextureFormat.RGBA32, false);
        var raw = new Color32[img.w * img.h];
        for (int y = 0; y < img.h; y++) for (int x = 0; x < img.w; x++) raw[(img.h - 1 - y) * img.w + x] = img.px[y * img.w + x];
        tex.SetPixels32(raw);
        File.WriteAllBytes(Kit + name + ".png", tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        Written.Add((Kit + name + ".png", border));
    }

    static Img Box(int w, int h, Color32 rim, Color32 fill)
    {
        var b = new Img(w, h);
        b.Rect(1, 0, w - 2, h - 1, Garis); b.Rect(0, 1, w - 1, h - 2, Garis);
        b.Rect(1, 1, w - 2, h - 2, rim);
        if (fill.a > 0) b.Rect(2, 2, w - 3, h - 3, fill);
        else b.Rect(2, 2, w - 3, h - 3, C(0, 0, 0, 0));
        return b;
    }

    static Img Icon(string[] rows, Dictionary<char, Color32> map) { var i = new Img(rows[0].Length, rows.Length); i.Pattern(rows, map); return i; }
    static Dictionary<char, Color32> One(Color32 c) => new Dictionary<char, Color32> { { '#', c } };

    static void Art()
    {
        Written.Clear();
        Save(Box(9, 9, Sorot, Panel), "Kit_Kartu", new Vector4(3, 3, 3, 3));
        var pilih = new Img(9, 9);
        pilih.Rect(0, 0, 8, 8, Garis); pilih.Rect(1, 1, 7, 7, Oranye); pilih.Rect(3, 3, 5, 5, C(0, 0, 0, 0));
        Save(pilih, "Kit_KartuPilih", new Vector4(3, 3, 3, 3));
        var oranye = Box(9, 9, Oranye, Oranye); oranye.Rect(1, 7, 7, 7, OranyeGelap);
        Save(oranye, "Kit_TombolOranye", new Vector4(3, 3, 3, 3));
        Save(Box(9, 9, UnguTepi, Ungu), "Kit_TombolUngu", new Vector4(3, 3, 3, 3));
        Save(Box(9, 9, Oranye, Hex("3A2D5C")), "Kit_TombolSorot", new Vector4(3, 3, 3, 3));
        var belang = new Img(4, 16);
        for (int y = 0; y < 16; y++) for (int x = 0; x < 4; x++) belang.Set(x, y, ((x + y) / 2) % 2 == 0 ? Oranye : Garis);
        Save(belang, "Kit_Belang", Vector4.zero);
        Save(Icon(new[] { "#######", ".#####.", "..###..", "...#..." }, One(Oranye)), "Kit_Segitiga", Vector4.zero);
        var lockMap = new Dictionary<char, Color32> { { '#', Lembut }, { 'o', Hex("6E6290") } };
        Save(Icon(new[] { "..###..", ".#...#.", ".#...#.", "#######", "###o###", "###o###", "#######" }, lockMap), "Kit_IkonGembok", Vector4.zero);
        Save(Icon(new[]
        {
            "...#######...", "..#########..", ".###.....###.", ".##.......##.", ".##.......##.", ".##.......##.",
            "#############", "#############", "######o######", "#####ooo#####", "######o######", "######o######", "#############", "#############",
        }, lockMap), "Kit_GembokBesar", Vector4.zero);
        Save(Icon(new[] { "......#", ".....##", "#...##.", "##.##..", ".###...", "..#...." }, One(Hijau)), "Kit_IkonCentang", Vector4.zero);
        var skull = new[] { ".#####.", "#######", "#..#..#", "#######", ".##.##.", ".#####.", ".#.#.#." };
        Save(Icon(skull, One(Teks)), "Kit_IkonTengkorak", Vector4.zero);
        Save(Icon(skull, One(Hex("4A3E66"))), "Kit_IkonTengkorakRedup", Vector4.zero);
        Save(Icon(skull, One(Oranye)), "Kit_IkonTengkorakOranye", Vector4.zero);
        Save(Icon(new[] { "#########", "#.#####.#", "#.#####.#", ".#######.", "..#####..", "....#....", "...###...", "..#####.." }, One(Oranye)), "Kit_IkonPiala", Vector4.zero);
        Save(Icon(new[] { "#######", "#.....#", "#.....#", "#.....#", "#.....#", "#.....#", "#.....#", "#.....#", "#.....#" }, One(Redup)), "Kit_IkonPintu", Vector4.zero);
        foreach (var (name, ribbon, medal, shine) in new[] { ("Kit_Medali1", Hex("D9534F"), Hex("F5B041"), Hex("FFE08A")), ("Kit_Medali2", Hex("4F7FD9"), Hex("C9CCD6"), Hex("FFFFFF")), ("Kit_Medali3", Hex("5BAA6A"), Hex("C9783E"), Hex("F0A870")) })
            Save(Icon(new[] { "r.....r", ".r...r.", "..r.r..", "..mmm..", ".mmhmm.", "mmhmmmm", "mmmmmmm", ".mmmmm.", "..mmm.." },
                new Dictionary<char, Color32> { { 'r', ribbon }, { 'm', medal }, { 'h', shine } }), name, Vector4.zero);

        AssetDatabase.Refresh();
        foreach (var (p, border) in Written) ImportUi(p, border);
    }

    static void ImportUi(string p, Vector4 border)
    {
        var ti = (TextureImporter)AssetImporter.GetAtPath(p);
        ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = 32; ti.filterMode = FilterMode.Point; ti.alphaIsTransparency = true;
        ti.textureCompression = TextureImporterCompression.Uncompressed; ti.mipmapEnabled = false; ti.wrapMode = TextureWrapMode.Clamp;
        var s = new TextureImporterSettings(); ti.ReadTextureSettings(s);
        s.spriteMeshType = SpriteMeshType.FullRect; s.spriteBorder = border;
        ti.SetTextureSettings(s); ti.SaveAndReimport();
    }

    static Sprite S(string n) => AssetDatabase.LoadAssetAtPath<Sprite>(Kit + n + ".png");

    // ----- Gambar kecil kartu map -----

    static readonly (string file, string map, int x, int y)[] Thumbs =
    {
        ("Thumb_RuinedCity", "kota", 1060, 170), ("Thumb_Factory", "pabrik", 1480, 200),
        ("Thumb_Contaminated", "lab", 1180, 300), ("Thumb_CoreFacility", "labboss", 360, 230),
    };

    static void Thumbnails()
    {
        // Kartu tiga map yang dimainkan berukuran 176 × 80 dan dipotong RapikanUI "gambar" (23 Desember 2026), jadi tidak ditimpa di sini.
        var lama = Thumbs.Where(t => t.file == "Thumb_CoreFacility").ToArray();
        foreach (var t in lama)
        {
            var tex = Compose(t.map, t.x, t.y);
            File.WriteAllBytes(Kit + t.file + ".png", tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }
        AssetDatabase.Refresh();
        foreach (var t in lama) ImportUi(Kit + t.file + ".png", Vector4.zero);
        log.AppendLine("Gambar kecil map: " + string.Join(", ", lama.Select(t => $"{t.file} ({t.map} {t.x},{t.y})")) + ". Kartu lain: RapikanUI \"gambar\"");
    }

    static Texture2D Load(string p) { var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); t.LoadImage(File.ReadAllBytes(p)); return t; }

    static Texture2D Compose(string map, int x0, int y0)
    {
        string[] layers; int scale;
        switch (map)
        {
            case "kota": layers = new[] { "Kota/0_langit_960x540_diam", "Kota/1_kota_jauh_1920x540_tileable", "Kota/2_kota_tengah_1920x540_tileable", "Kota/3_level_main_3840x540", "Kota/4_depan_3840x540" }; scale = 2; break;
            case "pabrik": layers = new[] { "Pabrik/layer_0_langit", "Pabrik/layer_1_dinding", "Pabrik/layer_2_mesin", "Pabrik/layer_3_cahaya", "Pabrik/layer_4_platform", "Pabrik/layer_5_depan" }; scale = 1; break;
            case "lab": layers = new[] { "Lab/layer0_dinding_belakang", "Lab/layer1_peralatan_lab", "Lab/layer2_platform_gameplay", "Lab/layer3_foreground" }; scale = 2; break;
            default: layers = new[] { "Lab/Boss/layer0_dinding", "Lab/Boss/layer1_peralatan_eksperimen", "Lab/Boss/layer2_platform_gameplay", "Lab/Boss/layer3_foreground" }; scale = 2; break;
        }
        const int W = 128, H = 72;
        var outPx = new Color[W * H];
        foreach (var l in layers)
        {
            var t = Load(Maps + l + ".png");
            for (int j = 0; j < H; j++)
                for (int i = 0; i < W; i++)
                {
                    int sx = (x0 + i * scale) % t.width, sy = t.height - 1 - (y0 + j * scale);
                    if (sy < 0 || sy >= t.height) continue;
                    var c = t.GetPixel(sx, sy);
                    int k = (H - 1 - j) * W + i;
                    var o = outPx[k];
                    outPx[k] = new Color(Mathf.Lerp(o.r, c.r, c.a), Mathf.Lerp(o.g, c.g, c.a), Mathf.Lerp(o.b, c.b, c.a), 1f);
                }
            Object.DestroyImmediate(t);
        }
        var r = new Texture2D(W, H, TextureFormat.RGBA32, false);
        r.SetPixels(outPx);
        return r;
    }

    static void Catalog()
    {
        var cat = AssetDatabase.LoadAssetAtPath<ArenaCatalog>(Root + "/Data/ArenaCatalog.asset");
        var info = new[] { ("RUINED CITY", "Pusat Kota", 1), ("FACTORY", "Kawasan Pabrik", 2), ("CONTAMINATED", "Lab Terbengkalai", 3), ("CORE FACILITY", "Fasilitas CORE", 4) };
        for (int i = 0; i < cat.arenas.Length && i < info.Length; i++)
        {
            cat.arenas[i].shortName = info[i].Item1;
            cat.arenas[i].subtitle = info[i].Item2;
            cat.arenas[i].difficulty = info[i].Item3;
            cat.arenas[i].thumbnail = S(Thumbs[i].file);
        }
        EditorUtility.SetDirty(cat);
        AssetDatabase.SaveAssets();
        log.AppendLine("ArenaCatalog: nama pendek, subjudul, kesulitan 1–4, dan gambar kecil diisi");
    }

    // ================= Pembantu UI =================

    static readonly Vector2 TL = new Vector2(0, 1), TR = new Vector2(1, 1), BL = Vector2.zero, BR = new Vector2(1, 0), MID = new Vector2(0.5f, 0.5f);
    static readonly Vector2 TC = new Vector2(0.5f, 1f), BC = new Vector2(0.5f, 0f);

    static RectTransform R(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform)); go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform; rt.anchorMin = rt.anchorMax = rt.pivot = anchor; rt.anchoredPosition = pos; rt.sizeDelta = size;
        return rt;
    }

    static RectTransform Stretch(string name, Transform parent)
    {
        var rt = R(name, parent, MID, Vector2.zero, Vector2.zero);
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.sizeDelta = Vector2.zero;
        return rt;
    }

    static Image I(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, Sprite sprite, Color32? color = null, bool sliced = false)
    {
        var img = R(name, parent, anchor, pos, size).gameObject.AddComponent<Image>();
        img.sprite = sprite; img.color = color ?? C(255, 255, 255);
        img.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
        img.pixelsPerUnitMultiplier = 100f / 32f;
        img.raycastTarget = false;
        return img;
    }

    static Text T(string name, Transform parent, Vector2 anchor, Vector2 pos, float width, string text, TextAnchor align, Color32 color, int scale = 1, float shadowPx = 1f)
    {
        var rt = R(name, parent, anchor, pos, new Vector2(width / scale, 11));
        rt.localScale = Vector3.one * scale;
        var t = rt.gameObject.AddComponent<Text>();
        t.font = font; t.fontSize = font.fontSize; t.text = text; t.alignment = align; t.color = color; t.supportRichText = true;
        t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow; t.raycastTarget = false;
        if (shadowPx > 0f) t.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(shadowPx / scale, -shadowPx / scale);
        return t;
    }

    static Text Fill(Text t)
    {
        var rt = t.rectTransform; rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.pivot = MID; rt.sizeDelta = Vector2.zero; rt.anchoredPosition = Vector2.zero;
        return t;
    }

    static float KeyCap(Transform parent, Vector2 anchor, Vector2 pos, string key)
    {
        float w = key.Length * 6 + 8;
        var cap = I("Tombol_" + key, parent, anchor, pos, new Vector2(w, 11), S("Kit_TutupTombol"), null, true);
        var t = Fill(T("Huruf", cap.transform, MID, Vector2.zero, w, key, TextAnchor.MiddleCenter, Tinta, 1, 0f));
        t.rectTransform.sizeDelta = new Vector2(0, -2); t.rectTransform.anchoredPosition = Vector2.zero;
        return w;
    }

    /// <summary>Deretan petunjuk tombol: (tombol..., keterangan). Lebar teks LR_Pixel ±6 px per huruf.</summary>
    static RectTransform Hints(string name, Transform parent, Vector2 anchor, Vector2 pos, params (string[] keys, string label)[] items)
    {
        float total = items.Sum(it => it.keys.Sum(k => k.Length * 6 + 8 + 3) + 2 + it.label.Length * 6 + 12) - 12;
        var row = R(name, parent, anchor, pos, new Vector2(total, 11));
        float x = 0;
        foreach (var (keys, label) in items)
        {
            foreach (var k in keys) x += KeyCap(row, BL, new Vector2(x, 0), k) + 3;
            x += 2;
            var t = T("Ket_" + label.Replace(" ", ""), row, new Vector2(0, 0.5f), new Vector2(x, 0), label.Length * 6 + 4, label, TextAnchor.MiddleLeft, Teks);
            t.rectTransform.pivot = new Vector2(0, 0.5f);
            x += label.Length * 6 + 12;
        }
        return row;
    }

    static void SetRefs(Object target, params (string prop, object value)[] refs)
    {
        var so = new SerializedObject(target);
        foreach (var (p, v) in refs)
        {
            var prop = so.FindProperty(p);
            if (prop == null) { log.AppendLine($"  ! properti {p} tidak ada di {target.GetType().Name}"); continue; }
            if (v is Object[] arr)
            {
                prop.arraySize = arr.Length;
                for (int i = 0; i < arr.Length; i++) prop.GetArrayElementAtIndex(i).objectReferenceValue = arr[i];
            }
            else if (v is Color col) prop.colorValue = col;
            else prop.objectReferenceValue = (Object)v;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    /// <summary>Tombol polos dengan sorot (MenuItemHighlight): latar sprite, sorot = bingkai oranye (+ belang di kedua ujung).</summary>
    static Button MenuButton(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, string label, bool stripes, out Text text)
    {
        var bg = I(name, parent, anchor, pos, size, S("Kit_TombolUngu"), null, true);
        bg.raycastTarget = true;
        var b = bg.gameObject.AddComponent<Button>(); b.targetGraphic = bg; b.transition = Selectable.Transition.None;
        var hl = I("Sorot", bg.transform, MID, Vector2.zero, size, S("Kit_TombolSorot"), null, true);
        if (stripes)
        {
            I("BelangKiri", hl.transform, new Vector2(0, 0.5f), new Vector2(3, 0), new Vector2(4, size.y - 6), S("Kit_Belang"));
            I("BelangKanan", hl.transform, new Vector2(1, 0.5f), new Vector2(-3, 0), new Vector2(4, size.y - 6), S("Kit_Belang"));
        }
        text = Fill(T("Label", bg.transform, MID, Vector2.zero, size.x, label, TextAnchor.MiddleCenter, Teks, 1, 1f));
        var h = bg.gameObject.AddComponent<MenuItemHighlight>();
        SetRefs(h, ("highlight", hl.gameObject), ("label", text));
        hl.gameObject.SetActive(false);
        bg.gameObject.AddComponent<UIButtonSound>();
        return b;
    }

    /// <summary>Tombol oranye (MULAI, LANJUT), dengan atau tanpa tutup tombol ENTER.</summary>
    static Button OrangeButton(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, string label, out Text text, bool enterCap = true)
    {
        var bg = I(name, parent, anchor, pos, size, S("Kit_TombolOranye"), null, true);
        bg.raycastTarget = true;
        var b = bg.gameObject.AddComponent<Button>(); b.targetGraphic = bg;
        var cb = b.colors; cb.normalColor = new Color(0.9f, 0.9f, 0.9f); cb.highlightedColor = Color.white; cb.selectedColor = Color.white;
        cb.pressedColor = new Color(0.75f, 0.75f, 0.75f); cb.disabledColor = new Color(0.4f, 0.4f, 0.45f, 0.7f); cb.fadeDuration = 0.05f; b.colors = cb;
        float lw = label.Length * 6, total = enterCap ? lw + 6 + 35 : lw;
        text = T("Label", bg.transform, MID, new Vector2(-total / 2 + lw / 2, 0), lw + 4, label, TextAnchor.MiddleCenter, Tinta, 1, 0f);
        if (enterCap) KeyCap(bg.transform, MID, new Vector2(total / 2 - 17.5f, 0), "ENTER");
        bg.gameObject.AddComponent<UIButtonSound>();
        return b;
    }

    // ================= Latar map Kota (sama dengan Main Menu) =================

    static void KotaBackground(UnityEngine.SceneManagement.Scene scene, float dim)
    {
        var roots = scene.GetRootGameObjects();
        GameObject Find(string n) => roots.FirstOrDefault(g => g != null && g.name == n);
        var camGo = Find("Main Camera");
        foreach (var n in new[] { "Background", "Latar_Kota" }) { var g = Find(n); if (g != null) Object.DestroyImmediate(g); }
        foreach (var n in new[] { "BG_Sky", "BG_Langit" }) { var t = camGo.transform.Find(n); if (t != null) Object.DestroyImmediate(t.gameObject); }
        var light = Find("Global Light 2D").GetComponent<Light2D>();
        light.color = Color.white; light.intensity = dim;
        var bg = new GameObject("Latar_Kota").transform;
        Vector3 topLeft = new Vector3(-420f / 32f, 350f / 32f, 0f);
        var sky = new GameObject("BG_Langit"); sky.transform.SetParent(camGo.transform, false);
        sky.transform.localPosition = new Vector3(-15f, 540f / 64f, 20f);
        var ssr = sky.AddComponent<SpriteRenderer>(); ssr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Kota + "0_langit_960x540_diam.png"); ssr.sortingOrder = -100;
        (string file, float speed, int order)[] far = { ("1_kota_jauh_1920x540_tileable", -0.12f, -90), ("2_kota_tengah_1920x540_tileable", -0.3f, -80) };
        foreach (var (file, speed, order) in far)
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(Kota + file + ".png");
            float w = sp.rect.width / sp.pixelsPerUnit;
            var go = new GameObject(file); go.transform.SetParent(bg, false); go.transform.position = topLeft;
            for (int i = -1; i <= 1; i++)
            {
                var c = new GameObject("Salinan"); c.transform.SetParent(go.transform, false);
                c.transform.localPosition = new Vector3(i * w, 0, 0);
                var sr = c.AddComponent<SpriteRenderer>(); sr.sprite = sp; sr.sortingOrder = order;
            }
            var a = go.AddComponent<AutoScroll>();
            var aso = new SerializedObject(a); aso.FindProperty("speed").floatValue = speed; aso.FindProperty("wrapWidth").floatValue = w; aso.ApplyModifiedPropertiesWithoutUndo();
        }
        foreach (var (file, order) in new[] { ("3_level_main_3840x540", -20), ("4_depan_3840x540", 30) })
        {
            var go = new GameObject(file); go.transform.SetParent(bg, false); go.transform.position = topLeft;
            var sr = go.AddComponent<SpriteRenderer>(); sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Kota + file + ".png"); sr.sortingOrder = order;
        }
    }

    static Transform ClearArea(UnityEngine.SceneManagement.Scene scene, out GameObject ui)
    {
        ui = scene.GetRootGameObjects().First(g => g.name == "UI");
        var area = ui.transform.Find("Area");
        foreach (Transform t in area.Cast<Transform>().ToList()) Object.DestroyImmediate(t.gameObject);
        return area;
    }

    // ================= Pilih Map =================

    static void BuildLevelSelect()
    {
        var scene = EditorSceneManager.OpenScene(Root + "/Scenes/LevelSelect.unity", OpenSceneMode.Single);
        KotaBackground(scene, 0.55f);
        var area = ClearArea(scene, out var ui);
        var menu = ui.GetComponent<ArenaSelectMenu>();
        var cat = AssetDatabase.LoadAssetAtPath<ArenaCatalog>(Root + "/Data/ArenaCatalog.asset");

        T("Judul", area, TL, new Vector2(34, -20), 200, "PILIH MAP", TextAnchor.UpperLeft, Oranye, 2, 2f);
        int total = cat.arenas.Length;
        var header = T("JumlahTerbuka", area, TL, new Vector2(34, -46), 200, $"1 DARI {total} MAP TERBUKA", TextAnchor.UpperLeft, Teks);
        var back = I("Kembali", area, TR, new Vector2(-34, -22), new Vector2(88, 19), S("Kit_Panel"), null, true);
        back.raycastTarget = true;
        var backB = back.gameObject.AddComponent<Button>(); backB.targetGraphic = back; backB.transition = Selectable.Transition.None;
        var nav = backB.navigation; nav.mode = Navigation.Mode.None; backB.navigation = nav;
        KeyCap(back.transform, new Vector2(0, 0.5f), new Vector2(6, 0), "ESC");
        T("Label", back.transform, new Vector2(0, 0.5f), new Vector2(36, 0), 50, "KEMBALI", TextAnchor.MiddleLeft, Teks).rectTransform.pivot = new Vector2(0, 0.5f);

        // Kartu map: 132 x 120, sebanyak isi katalog (sejak 14 Desember 2026 tiga map), di tengah layar.
        var cards = new List<(Button b, Image thumb, GameObject lockO, Text num, Text title, Text status, Image icon, GameObject badge)>();
        int count = cat.arenas.Length;
        float gapX = count >= 4 ? 14f : 24f, startX = (640f - (count * 132f + (count - 1) * gapX)) / 2f;
        for (int i = 0; i < count; i++)
        {
            var card = I($"Kartu_{i + 1}", area, TL, new Vector2(startX + i * (132f + gapX), -76), new Vector2(132, 120), S("Kit_Kartu"), null, true);
            card.raycastTarget = true;
            var b = card.gameObject.AddComponent<Button>(); b.targetGraphic = card; b.transition = Selectable.Transition.None;
            var thumb = I("Gambar", card.transform, TL, new Vector2(2, -2), new Vector2(128, 72), cat.arenas[i].thumbnail);
            var lockO = I("Gembok", thumb.transform, MID, new Vector2(0, 0), new Vector2(26, 28), S("Kit_GembokBesar")).gameObject;
            var num = T("Nomor", card.transform, TL, new Vector2(8, -79), 120, $"MAP {i + 1:00}", TextAnchor.UpperLeft, Redup);
            var title = T("Nama", card.transform, TL, new Vector2(8, -91), 120, cat.arenas[i].shortName, TextAnchor.UpperLeft, Teks);
            var icon = I("IkonStatus", card.transform, TL, new Vector2(8, -106), new Vector2(7, 7), S("Kit_IkonCentang"));
            var badge = I("LencanaBaru", card.transform, TL, new Vector2(7, -104), new Vector2(30, 11), S("Kit_Putih"), Hijau, true);
            Fill(T("Teks", badge.transform, MID, Vector2.zero, 30, "BARU", TextAnchor.MiddleCenter, Tinta, 1, 0f)).rectTransform.anchoredPosition = Vector2.zero;
            var status = T("Status", card.transform, TL, new Vector2(6, -104), 124, "BELUM DIMAINKAN", TextAnchor.UpperLeft, Teks);
            // Sorot: bingkai oranye dan segitiga di atas kartu.
            var hl = I("Sorot", card.transform, MID, Vector2.zero, new Vector2(132, 120), S("Kit_KartuPilih"), null, true);
            I("Segitiga", hl.transform, TC, new Vector2(0, 11), new Vector2(7, 4), S("Kit_Segitiga"));
            var h = card.gameObject.AddComponent<MenuItemHighlight>();
            SetRefs(h, ("highlight", hl.gameObject), ("label", title), ("normalColor", (Color)(Color32)Teks), ("selectedColor", (Color)(Color32)Teks));
            hl.gameObject.SetActive(false);
            card.gameObject.AddComponent<UIButtonSound>();
            cards.Add((b, thumb, lockO, num, title, status, icon, badge.gameObject));
        }

        // Panel rincian map terpilih.
        var detail = I("Rincian", area, TL, new Vector2(34, -212), new Vector2(572, 74), S("Kit_Panel"), null, true).transform;
        var sub = T("Subjudul", detail, TL, new Vector2(12, -9), 300, "MAP 02 - KAWASAN PABRIK", TextAnchor.UpperLeft, Redup);
        var name = T("NamaMap", detail, TL, new Vector2(12, -22), 300, "FACTORY", TextAnchor.UpperLeft, Teks, 2, 2f);
        T("L_Kesulitan", detail, TL, new Vector2(12, -55), 70, "KESULITAN", TextAnchor.UpperLeft, Redup);
        var skulls = new Image[4];
        for (int k = 0; k < 4; k++) skulls[k] = I($"Tengkorak_{k + 1}", detail, TL, new Vector2(72 + k * 10, -56), new Vector2(7, 7), S("Kit_IkonTengkorak"));
        T("L_Rekor", detail, TL, new Vector2(126, -55), 40, "REKOR", TextAnchor.UpperLeft, Redup);
        I("IkonJam", detail, TL, new Vector2(160, -55), new Vector2(9, 9), S("Kit_IkonWaktu"));
        var record = T("Rekor", detail, TL, new Vector2(172, -55), 60, "--:--.--", TextAnchor.UpperLeft, Oranye);
        T("L_Rahasia", detail, TL, new Vector2(238, -55), 90, "RUANG RAHASIA", TextAnchor.UpperLeft, Redup);
        I("IkonPintu", detail, TL, new Vector2(320, -54), new Vector2(7, 9), S("Kit_IkonPintu"));
        var secret = T("Rahasia", detail, TL, new Vector2(331, -55), 100, "BELUM DITEMUKAN", TextAnchor.UpperLeft, Teks);
        // Revisi 14 Desember 2026 (permintaan tim): tanpa tulisan ENTER di tombol dan petunjuk (Enter tetap bisa memulai).
        var start = OrangeButton("Mulai", detail, TR, new Vector2(-12, -23), new Vector2(110, 28), "MULAI", out _, false);

        // Petunjuk bawah dan New Game (N) di dalam pil gelap rapi.
        var hintPill = I("PilPetunjuk", area, BL, new Vector2(34, 10), new Vector2(106, 19), S("Kit_Panel"), null, true).transform;
        Hints("PetunjukTombol", hintPill, new Vector2(0, 0.5f), new Vector2(6, 0), (new[] { "A", "D" }, "PILIH MAP"));
        var ng = I("NewGame", area, BR, new Vector2(-34, 10), new Vector2(82, 19), S("Kit_Panel"), null, true);
        ng.raycastTarget = true;
        var ngB = ng.gameObject.AddComponent<Button>(); ngB.targetGraphic = ng; ngB.transition = Selectable.Transition.None;
        nav = ngB.navigation; nav.mode = Navigation.Mode.None; ngB.navigation = nav;
        KeyCap(ng.transform, new Vector2(0, 0.5f), new Vector2(6, 0), "N");
        T("Label", ng.transform, new Vector2(0, 0.5f), new Vector2(24, 0), 56, "NEW GAME", TextAnchor.MiddleLeft, Teks).rectTransform.pivot = new Vector2(0, 0.5f);

        // Konfirmasi New Game.
        var confirm = I("Konfirmasi", area, MID, Vector2.zero, new Vector2(640, 360), S("Kit_Putih"), C(8, 5, 14, 170), true);
        confirm.raycastTarget = true;
        var box = I("Kotak", confirm.transform, MID, Vector2.zero, new Vector2(300, 96), S("Kit_Panel"), null, true).transform;
        var ctext = T("Teks", box, TC, new Vector2(0, -18), 280, "", TextAnchor.UpperCenter, Teks);
        ctext.rectTransform.sizeDelta = new Vector2(280, 24);
        var yes = MenuButton("Ya", box, BC, new Vector2(-56, 14), new Vector2(92, 20), "YA, HAPUS", false, out _);
        var no = MenuButton("Batal", box, BC, new Vector2(56, 14), new Vector2(92, 20), "BATAL", false, out _);

        SetRefs(menu,
            ("catalog", cat), ("header", header),
            ("detailSubtitle", sub), ("detailName", name), ("difficultyIcons", skulls), ("difficultyOn", S("Kit_IkonTengkorak")),
            ("difficultyOff", S("Kit_IkonTengkorakRedup")), ("recordText", record), ("secretText", secret), ("startButton", start),
            ("checkIcon", S("Kit_IkonCentang")), ("lockIcon", S("Kit_IkonGembok")), ("backButton", backB), ("newGameButton", ngB),
            ("confirmPanel", confirm.gameObject), ("confirmText", ctext), ("confirmYes", yes), ("confirmNo", no));
        var so = new SerializedObject(menu);
        var cp = so.FindProperty("cards"); cp.arraySize = cards.Count;
        for (int i = 0; i < cards.Count; i++)
        {
            var e = cp.GetArrayElementAtIndex(i);
            e.FindPropertyRelative("button").objectReferenceValue = cards[i].b;
            e.FindPropertyRelative("thumbnail").objectReferenceValue = cards[i].thumb;
            e.FindPropertyRelative("lockOverlay").objectReferenceValue = cards[i].lockO;
            e.FindPropertyRelative("number").objectReferenceValue = cards[i].num;
            e.FindPropertyRelative("title").objectReferenceValue = cards[i].title;
            e.FindPropertyRelative("status").objectReferenceValue = cards[i].status;
            e.FindPropertyRelative("statusIcon").objectReferenceValue = cards[i].icon;
            e.FindPropertyRelative("newBadge").objectReferenceValue = cards[i].badge;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
        confirm.gameObject.SetActive(false);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.AppendLine($"LevelSelect: judul PILIH MAP, {count} kartu bergambar, panel rincian (kesulitan, rekor, ruang rahasia), MULAI, ESC KEMBALI, A/D, N New Game");
    }

    // ================= Ranking =================

    static void BuildRanking()
    {
        var scene = EditorSceneManager.OpenScene(Root + "/Scenes/Ranking.unity", OpenSceneMode.Single);
        KotaBackground(scene, 0.55f);
        var area = ClearArea(scene, out var ui);
        var menu = ui.GetComponent<RankingMenu>();

        T("Judul", area, TC, new Vector2(0, -16), 160, "RANKING", TextAnchor.UpperCenter, Oranye, 2, 2f);
        I("PialaKiri", area, TC, new Vector2(-62, -18), new Vector2(18, 16), S("Kit_IkonPiala"));
        I("PialaKanan", area, TC, new Vector2(62, -18), new Vector2(18, 16), S("Kit_IkonPiala"));

        // Tab = map di katalog (sejak 14 Desember 2026 tiga map) + Total.
        var cat = AssetDatabase.LoadAssetAtPath<ArenaCatalog>(Root + "/Data/ArenaCatalog.asset");
        string[] labels = cat.arenas.Select(a => a.shortName).Append("TOTAL").ToArray();
        string[] ids = cat.arenas.Select(a => a.name).Append(SaveSystem.TotalId).ToArray();
        bool[] lockable = labels.Select((l, i) => i > 0 && i < cat.arenas.Length).ToArray();
        float[] widths = labels.Select((l, i) => l.Length * 6f + 18f + (lockable[i] ? 10f : 0f)).ToArray();
        float gap = 4f, totalW = widths.Sum() + gap * (labels.Length - 1), x = -totalW / 2f;
        var tabs = new Button[labels.Length]; var tabLabels = new Text[labels.Length]; var locks = new GameObject[labels.Length];
        for (int i = 0; i < labels.Length; i++)
        {
            var bg = I("Tab_" + i, area, TC, new Vector2(x + widths[i] / 2f, -48), new Vector2(widths[i], 19), S("Kit_TabDiam"), null, true);
            bg.raycastTarget = true;
            var b = bg.gameObject.AddComponent<Button>(); b.targetGraphic = bg; b.transition = Selectable.Transition.None;
            bg.gameObject.AddComponent<UIButtonSound>();
            float textX = lockable[i] ? 5f : 0f;
            tabLabels[i] = T("Label", bg.transform, MID, new Vector2(textX, 0), widths[i], labels[i], TextAnchor.MiddleCenter, Teks, 1, 0f);
            if (lockable[i])
            {
                var lk = I("Gembok", bg.transform, MID, new Vector2(textX - labels[i].Length * 3f - 9f, 0), new Vector2(7, 7), S("Kit_IkonGembok"), Redup);
                locks[i] = lk.gameObject;
            }
            tabs[i] = b;
            x += widths[i] + gap;
        }

        var list = I("Daftar", area, TC, new Vector2(0, -80), new Vector2(458, 208), S("Kit_Panel"), null, true).transform;
        T("H_Peringkat", list, TL, new Vector2(18, -10), 20, "#", TextAnchor.UpperLeft, Oranye);
        T("H_Username", list, TL, new Vector2(84, -10), 100, "USERNAME", TextAnchor.UpperLeft, Oranye);
        T("H_Karakter", list, TL, new Vector2(216, -10), 100, "KARAKTER", TextAnchor.UpperLeft, Oranye);
        T("H_Waktu", list, TL, new Vector2(340, -10), 100, "WAKTU", TextAnchor.UpperRight, Oranye);
        var ranks = new Text[10]; var names = new Text[10]; var chars = new Text[10]; var times = new Text[10]; var medals = new Image[3];
        GameObject firstHl = null;
        for (int r = 0; r < 10; r++)
        {
            float y = -24 - r * 17.4f;
            if (r == 0) firstHl = I("SorotPertama", list, TL, new Vector2(10, y + 1), new Vector2(438, 17), S("Kit_Putih"), Hex("3A2A24", 235), true).gameObject;
            else if (r % 2 == 1) I("Pita_" + (r + 1), list, TL, new Vector2(10, y + 1), new Vector2(438, 17), S("Kit_Putih"), Hex("221A38", 200), true);
            if (r < 3) medals[r] = I("Medali_" + (r + 1), list, TL, new Vector2(16, y - 3), new Vector2(7, 9), S($"Kit_Medali{r + 1}"));
            ranks[r] = T("Peringkat_" + (r + 1), list, TL, new Vector2(28, y - 4), 30, $"{r + 1}.", TextAnchor.UpperLeft, Teks);
            names[r] = T("Username_" + (r + 1), list, TL, new Vector2(84, y - 4), 120, "---", TextAnchor.UpperLeft, Teks);
            chars[r] = T("Karakter_" + (r + 1), list, TL, new Vector2(216, y - 4), 100, "---", TextAnchor.UpperLeft, Teks);
            times[r] = T("Waktu_" + (r + 1), list, TL, new Vector2(340, y - 4), 100, "--:--.--", TextAnchor.UpperRight, Teks);
        }
        var empty = T("Kosong", list, MID, Vector2.zero, 300, "", TextAnchor.MiddleCenter, Redup);

        var back = I("Kembali", area, BC, new Vector2(0, 32), new Vector2(92, 19), S("Kit_Panel"), null, true);
        back.raycastTarget = true;
        var backB = back.gameObject.AddComponent<Button>(); backB.targetGraphic = back;
        var nav = backB.navigation; nav.mode = Navigation.Mode.None; backB.navigation = nav;
        KeyCap(back.transform, new Vector2(0, 0.5f), new Vector2(6, 0), "ESC");
        T("Label", back.transform, new Vector2(0, 0.5f), new Vector2(36, 0), 52, "KEMBALI", TextAnchor.MiddleLeft, Teks).rectTransform.pivot = new Vector2(0, 0.5f);
        back.gameObject.AddComponent<UIButtonSound>();

        SetRefs(menu, ("tabs", tabs), ("rankTexts", ranks), ("nameTexts", names), ("characterTexts", chars), ("timeTexts", times),
            ("emptyText", empty), ("backButton", backB), ("tabLabels", tabLabels), ("tabLocks", locks), ("tabActive", S("Kit_TabAktif")),
            ("tabIdle", S("Kit_TabDiam")), ("medals", medals), ("firstRowHighlight", firstHl));
        var mso = new SerializedObject(menu);
        var tp = mso.FindProperty("tabIds"); tp.arraySize = ids.Length;
        for (int i = 0; i < ids.Length; i++) tp.GetArrayElementAtIndex(i).stringValue = ids[i];
        mso.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.AppendLine($"Ranking: judul dengan piala, {labels.Length} tab (gembok untuk map terkunci), tabel 10 baris bermedali, ESC KEMBALI");
    }

    // ================= Pause dan Area Selesai di scene level =================

    static void BuildLevelPanels(string sceneName)
    {
        var scene = EditorSceneManager.OpenScene($"{Root}/Scenes/{sceneName}.unity", OpenSceneMode.Single);
        var pause = Object.FindAnyObjectByType<PauseMenu>(FindObjectsInactive.Include);
        var result = Object.FindAnyObjectByType<AreaResultPanel>(FindObjectsInactive.Include);
        var gameOver = Object.FindAnyObjectByType<GameOverPanel>(FindObjectsInactive.Include);
        if (pause != null) BuildPause(pause);
        if (result != null) BuildResult(result);
        if (gameOver != null) BuildGameOver(gameOver);
        if (sceneName == "Level1_RuinedCity") BuildTutorial(scene);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.AppendLine($"{sceneName}: Pause {(pause != null ? "diganti" : "tidak ada")}, GameOver {(gameOver != null ? "diganti" : "tidak ada")}, Area Selesai {(result != null ? "diganti" : "tidak ada")}");
    }

    // Revisi 14 Desember 2026 (permintaan tim, GDD 6.5): tutorial kontrol di bawah tengah layar saat Ruined City dimulai, di antara
    // panel HUD kiri-bawah (x 6..162) dan kanan-bawah (x 558..634). Halaman berganti sendiri; Spasi (System/Skip) melewati semua.
    static void BuildTutorial(UnityEngine.SceneManagement.Scene scene)
    {
        var hud = scene.GetRootGameObjects().First(g => g.name == "UI").transform.Find("HUD");
        var old = hud.Find("Tutorial"); if (old != null) Object.DestroyImmediate(old.gameObject);
        var box = I("Tutorial", hud, BC, new Vector2(0, 6), new Vector2(300, 36), S("Kit_Panel"), null, true);
        box.rectTransform.pivot = BC;
        box.rectTransform.anchoredPosition = new Vector2(0, 6);
        var group = box.gameObject.AddComponent<CanvasGroup>(); group.blocksRaycasts = false; group.interactable = false;
        var title = T("Judul", box.transform, TL, new Vector2(8, -4), 200, "TUTORIAL", TextAnchor.UpperLeft, Oranye);
        float capW = "SPASI".Length * 6 + 5;
        var cap = I("Tombol_Lewati", box.transform, TR, new Vector2(-8, -4), new Vector2(capW, 11), S("Kit_TutupTombol"), null, true);
        cap.rectTransform.pivot = TR; cap.rectTransform.anchoredPosition = new Vector2(-8, -4);
        var capText = Fill(T("Huruf", cap.transform, MID, Vector2.zero, capW, "SPASI", TextAnchor.MiddleCenter, Tinta, 1, 0f));
        capText.rectTransform.sizeDelta = new Vector2(0, -2); capText.rectTransform.anchoredPosition = Vector2.zero;
        var skip = T("Lewati", box.transform, TR, new Vector2(-8 - capW - 3, -4), 60, "LEWATI", TextAnchor.UpperRight, Redup);
        skip.rectTransform.pivot = TR; skip.rectTransform.anchoredPosition = new Vector2(-8 - capW - 3, -4);
        var row = R("Baris", box.transform, BC, new Vector2(0, 6), new Vector2(284, 11));
        row.pivot = BC; row.anchoredPosition = new Vector2(0, 6);
        var note = T("Catatan", box.transform, BC, new Vector2(0, 6), 284, "", TextAnchor.LowerCenter, Teks);
        note.rectTransform.pivot = BC; note.rectTransform.anchoredPosition = new Vector2(0, 6);

        var tut = box.gameObject.AddComponent<TutorialHint>();
        SetRefs(tut, ("group", group), ("title", title), ("row", row), ("note", note), ("skipCap", cap.rectTransform), ("skipKey", capText),
            ("skipLabel", skip.rectTransform), ("keyCapSprite", S("Kit_TutupTombol")), ("font", font));
        var pages = new (string title, (string action, string key, string label)[] items, string note)[]
        {
            ("BERGERAK", new[] { ("Gameplay/Move", "", "Bergerak"), ("Gameplay/Jump", "", "Lompat"), ("Gameplay/Climb", "", "Panjat tangga") }, ""),
            ("MENEMBAK", new[] { ("", "MOUSE", "Bidik"), ("Gameplay/Fire", "", "Tembak"), ("Gameplay/Reload", "", "Isi peluru") }, ""),
            ("BERTARUNG", new[] { ("Gameplay/Melee", "", "Pukul"), ("Gameplay/ThrowGrenade", "", "Granat"), ("Gameplay/UseMedkit", "", "Medkit") }, ""),
            ("LAINNYA", new[] { ("Gameplay/Interact", "", "Interaksi"), ("Gameplay/Inventory", "", "Inventory"), ("System/Pause", "", "Jeda") }, ""),
            ("TUJUAN", new (string, string, string)[0], "Kalahkan boss, lalu masuk pintu KELUAR"),
        };
        var so = new SerializedObject(tut);
        var pp = so.FindProperty("pages"); pp.arraySize = pages.Length;
        for (int i = 0; i < pages.Length; i++)
        {
            var e = pp.GetArrayElementAtIndex(i);
            e.FindPropertyRelative("title").stringValue = pages[i].title;
            e.FindPropertyRelative("note").stringValue = pages[i].note;
            var items = e.FindPropertyRelative("items"); items.arraySize = pages[i].items.Length;
            for (int k = 0; k < pages[i].items.Length; k++)
            {
                var it = items.GetArrayElementAtIndex(k);
                it.FindPropertyRelative("action").stringValue = pages[i].items[k].action;
                it.FindPropertyRelative("fixedKey").stringValue = pages[i].items[k].key;
                it.FindPropertyRelative("label").stringValue = pages[i].items[k].label;
            }
        }
        so.ApplyModifiedPropertiesWithoutUndo();
        log.AppendLine($"  tutorial awal: {pages.Length} halaman");
    }

    static void BuildPause(PauseMenu pause)
    {
        var panel = pause.transform.Find("Panel");
        foreach (Transform t in panel.Cast<Transform>().ToList()) Object.DestroyImmediate(t.gameObject);
        var panelImg = panel.GetComponent<Image>(); if (panelImg != null) panelImg.color = C(8, 5, 14, 110);

        // Petunjuk tombol di dalam kotak, subjudul & waktu sejajar simetris terhadap garis tengah.
        var box = I("Kotak", panel, MID, new Vector2(0, -1), new Vector2(228, 178), S("Kit_Panel"), null, true).transform;
        T("Judul", box, TC, new Vector2(0, -14), 180, "PAUSE", TextAnchor.UpperCenter, Teks, 2, 2f);
        var areaText = T("NamaArea", box, TC, new Vector2(-68, -42), 120, "RUINED CITY", TextAnchor.UpperRight, Lembut);
        I("Pemisah", box, TC, new Vector2(0, -42), new Vector2(1, 9), S("Kit_Putih"), Sorot);
        I("IkonJam", box, TC, new Vector2(12, -42), new Vector2(9, 9), S("Kit_IkonWaktu"));
        var timeText = T("Waktu", box, TC, new Vector2(52, -42), 62, "00:00.00", TextAnchor.UpperLeft, Oranye);
        var buttons = R("Tombol", box, TC, new Vector2(0, -60), new Vector2(184, 84));
        var resume = MenuButton("Lanjutkan", buttons, TC, new Vector2(0, 0), new Vector2(184, 21), "LANJUTKAN", true, out _);
        var settings = MenuButton("Pengaturan", buttons, TC, new Vector2(0, -28), new Vector2(184, 21), "PENGATURAN", true, out _);
        var main = MenuButton("MainMenu", buttons, TC, new Vector2(0, -56), new Vector2(184, 21), "MAIN MENU", true, out _);
        Hints("PetunjukTombol", box, BC, new Vector2(0, 10), (new[] { "W", "S" }, "PILIH"), (new[] { "ESC" }, "LANJUTKAN"));

        var confirm = I("Konfirmasi", panel, MID, Vector2.zero, new Vector2(640, 360), S("Kit_Putih"), C(8, 5, 14, 150), true);
        confirm.raycastTarget = true;
        var cbox = I("Kotak", confirm.transform, MID, Vector2.zero, new Vector2(300, 96), S("Kit_Panel"), null, true).transform;
        var msg = T("Pesan", cbox, TC, new Vector2(0, -18), 280, "Kemajuan di area ini akan hilang.\nArena yang terbuka tetap tersimpan. Lanjut?", TextAnchor.UpperCenter, Teks);
        msg.rectTransform.sizeDelta = new Vector2(280, 24);
        var yes = MenuButton("Ya", cbox, BC, new Vector2(-56, 14), new Vector2(92, 20), "YA", false, out _);
        var no = MenuButton("Batal", cbox, BC, new Vector2(56, 14), new Vector2(92, 20), "BATAL", false, out _);
        confirm.gameObject.SetActive(false);

        SetRefs(pause, ("panel", panel.gameObject), ("buttons", buttons.gameObject), ("resumeButton", resume), ("settingsButton", settings),
            ("mainMenuButton", main), ("confirm", confirm.gameObject), ("confirmYes", yes), ("confirmNo", no), ("areaText", areaText), ("timeText", timeText));
    }

    static void BuildResult(AreaResultPanel result)
    {
        var panel = result.transform.Find("Panel");
        foreach (Transform t in panel.Cast<Transform>().ToList()) Object.DestroyImmediate(t.gameObject);
        var panelImg = panel.GetComponent<Image>(); if (panelImg != null) panelImg.color = C(8, 5, 14, 120);

        var box = I("Kotak", panel, MID, new Vector2(0, 2), new Vector2(316, 238), S("Kit_Panel"), null, true).transform;
        var title = T("Judul", box, TC, new Vector2(0, -12), 280, "AREA 1 SELESAI", TextAnchor.UpperCenter, Teks, 2, 2f);
        var sub = T("NamaArea", box, TC, new Vector2(0, -38), 280, "RUINED CITY", TextAnchor.UpperCenter, Oranye);
        var values = new Text[4];
        (string icon, string label, Vector2 size, Color32 valueColor)[] rows =
        {
            ("Kit_IkonWaktu", "WAKTU AREA", new Vector2(9, 9), Teks), ("Kit_IkonPiala", "TOTAL SEMENTARA", new Vector2(9, 8), Teks),
            ("Kit_IkonPintu", "SECRET MISSION", new Vector2(7, 9), Redup), ("Kit_IkonTengkorakOranye", "GAME OVER", new Vector2(7, 7), Hijau),
        };
        for (int i = 0; i < rows.Length; i++)
        {
            float y = -52 - i * 20;
            I("Garis_" + i, box, TL, new Vector2(16, y), new Vector2(284, 1), S("Kit_Putih"), Sorot);
            I("Ikon_" + i, box, TL, new Vector2(20, y - 6), rows[i].size, S(rows[i].icon));
            T("L_" + rows[i].label, box, TL, new Vector2(34, y - 6), 140, rows[i].label, TextAnchor.UpperLeft, Oranye);
            values[i] = T("V_" + rows[i].label, box, TL, new Vector2(180, y - 6), 116, "", TextAnchor.UpperRight, rows[i].valueColor);
        }
        I("Garis_4", box, TL, new Vector2(16, -132), new Vector2(284, 1), S("Kit_Putih"), Sorot);

        var next = R("Berikutnya", box, TL, new Vector2(18, -140), new Vector2(280, 44));
        var frame = I("Bingkai", next, TL, Vector2.zero, new Vector2(70, 42), S("Kit_Kartu"), null, true);
        var thumb = I("Gambar", frame.transform, MID, Vector2.zero, new Vector2(64, 36), null);
        var nextLabel = T("Label", next, TL, new Vector2(80, -12), 200, "BERIKUTNYA - AREA 2", TextAnchor.UpperLeft, Redup);
        var nextName = T("Nama", next, TL, new Vector2(80, -25), 200, "ABANDONED FACTORY", TextAnchor.UpperLeft, Teks);
        var note = T("Catatan", box, TC, new Vector2(0, -150), 290, "", TextAnchor.UpperCenter, Redup);
        note.rectTransform.sizeDelta = new Vector2(290, 22);
        // Revisi 14 Desember 2026 (permintaan tim): tulisan ENTER di tombol Lanjut dihapus; tombol tetap bisa diklik atau Enter.
        var cont = OrangeButton("Lanjut", box, BC, new Vector2(0, 14), new Vector2(126, 24), "LANJUT", out _, false);

        SetRefs(result, ("areaTitle", title), ("splitText", values[0]), ("totalText", values[1]), ("secretText", values[2]),
            ("gameOverText", values[3]), ("noteText", note), ("continueButton", cont), ("areaSubtitle", sub), ("nextBox", next.gameObject),
            ("nextThumbnail", thumb), ("nextLabel", nextLabel), ("nextName", nextName),
            ("catalog", AssetDatabase.LoadAssetAtPath<ArenaCatalog>(Root + "/Data/ArenaCatalog.asset")));
    }

    static void BuildGameOver(GameOverPanel go)
    {
        var soOld = new SerializedObject(go);
        var panelGo = soOld.FindProperty("panel").objectReferenceValue as GameObject;
        if (panelGo == null) return;
        var panel = panelGo.transform;
        foreach (Transform t in panel.Cast<Transform>().ToList()) Object.DestroyImmediate(t.gameObject);
        var panelImg = panel.GetComponent<Image>(); if (panelImg != null) panelImg.color = C(8, 5, 14, 175);

        var box = I("Kotak", panel, MID, Vector2.zero, new Vector2(236, 154), S("Kit_Panel"), null, true).transform;
        T("Judul", box, TC, new Vector2(0, -16), 200, "GAME OVER", TextAnchor.UpperCenter, Hex("FF5A5A"), 2, 2f);
        var areaText = T("NamaArea", box, TC, new Vector2(0, -44), 200, "RUINED CITY", TextAnchor.UpperCenter, Lembut);
        I("Pemisah", box, TC, new Vector2(0, -60), new Vector2(188, 1), S("Kit_Putih"), Sorot);
        var retry = MenuButton("Ulangi", box, TC, new Vector2(0, -74), new Vector2(184, 22), "ULANGI AREA", true, out _);
        var main = MenuButton("MainMenu", box, TC, new Vector2(0, -104), new Vector2(184, 22), "MAIN MENU", true, out _);
        Hints("PetunjukTombol", box, BC, new Vector2(0, 10), (new[] { "W", "S" }, "PILIH"));

        SetRefs(go, ("panel", panelGo), ("areaNameText", areaText), ("retryButton", retry), ("mainMenuButton", main));
    }
}
