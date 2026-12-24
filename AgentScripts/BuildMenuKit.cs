using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Core;
using LastResistance.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

// Main Menu dan Settings gaya desain "Main menu@1x" dan "Pengaturan@1x" (Assets, 12 Desember 2026), palet HUD kit.
// Hanya yang ada di GDD: Main Menu Start Game / Ranking / Settings / Exit (6.2); Settings tab Audio (musik, efek suara),
// Tampilan (layar penuh/jendela), Kontrol (ubah tombol), Atur Ulang = kembali ke default (6.8). Dari desain tidak dibuat:
// Lanjutkan, Volume Utama, Suara Sekitar, Subtitle, tab Gameplay, tombol Terapkan (perubahan langsung berlaku).
// Latar Main Menu: awal map Kota revisi (tenda, gedung bata TOKO, menara air), seperti latar desain.
// Prefab SettingsPanel diubah di tempat (root dan komponen SettingsMenu tetap), jadi Main Menu dan menu Pause di semua
// scene level ikut berubah. Bisa dijalankan ulang.
// DIGANTIKAN 23 Desember 2026: tampilan layar ini sekarang ditata AgentScripts/RapikanUI.cs. Skrip ini menimpa tampilan baru;
// bila terpaksa dijalankan, jalankan RapikanUI "semua" sesudahnya.
public static class BuildMenuKit
{
    const string Root = "Assets/_Project";
    const string Kit = Root + "/Art/UI/Skin/HudKit/";
    const string Kota = Root + "/Art/Environment/Maps/Kota/";
    const string SettingsPrefab = Root + "/Prefabs/UI/SettingsPanel.prefab";
    const string MenuScene = Root + "/Scenes/MainMenu.unity";

    static Color32 C(int r, int g, int b, int a = 255) => new Color32((byte)r, (byte)g, (byte)b, (byte)a);
    static Color32 Hex(string h, int a = 255) { ColorUtility.TryParseHtmlString("#" + h, out var c); var c32 = (Color32)c; c32.a = (byte)a; return c32; }
    static readonly Color32 PanelC = Hex("161024", 219), Garis = Hex("0D0916"), Sorot = Hex("3B2E57"), Teks = Hex("F4E9D8");
    static readonly Color32 Oranye = Hex("F5B041"), Redup = Hex("8E8299"), Lembut = Hex("B8A9D9"), Pita = Hex("221A38", 230), Kosong = Hex("2A2140");

    static Font font;
    static StringBuilder log;

    public static string Run()
    {
        log = new StringBuilder();
        Art();
        font = AssetDatabase.LoadAssetAtPath<Font>(Root + "/Art/UI/Fonts/LR_Pixel.fontsettings");
        BuildSettings();
        BuildMainMenu();
        return log.ToString();
    }

    // ================= Gambar =================

    class Img
    {
        public int w, h; public Color32[] px;
        public Img(int w, int h) { this.w = w; this.h = h; px = new Color32[w * h]; }
        public void Set(int x, int y, Color32 c) { if (x >= 0 && y >= 0 && x < w && y < h) px[y * w + x] = c; }
        public void Rect(int x0, int y0, int x1, int y1, Color32 c) { for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) Set(x, y, c); }
        public void Pattern(string[] rows, Color32 c) { for (int y = 0; y < rows.Length; y++) for (int x = 0; x < rows[y].Length; x++) if (rows[y][x] == '#') Set(x, y, c); }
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
        b.Rect(2, 2, w - 3, h - 3, fill);
        return b;
    }

    static void Art()
    {
        Written.Clear();
        var white = new Img(3, 3); white.Rect(0, 0, 2, 2, C(255, 255, 255));
        Save(white, "Kit_Putih", new Vector4(1, 1, 1, 1));
        var arrow = new Img(4, 7); arrow.Pattern(new[] { "#...", "##..", "###.", "####", "###.", "##..", "#..." }, Oranye);
        Save(arrow, "Kit_Panah", Vector4.zero);
        var gear = new Img(11, 11);
        gear.Pattern(new[]
        {
            "....###....",
            ".##.###.##.",
            ".#########.",
            "..###.###..",
            "####...####",
            "###.....###",
            "####...####",
            "..###.###..",
            ".#########.",
            ".##.###.##.",
            "....###....",
        }, Oranye);
        Save(gear, "Kit_Gerigi", Vector4.zero);
        var on = Box(9, 9, Oranye, Oranye); on.Rect(1, 7, 7, 7, Hex("C98A2E"));
        Save(on, "Kit_TabAktif", new Vector4(3, 3, 3, 3));
        Save(Box(9, 9, Sorot, Hex("221A36")), "Kit_TabDiam", new Vector4(3, 3, 3, 3));

        AssetDatabase.Refresh();
        foreach (var (p, border) in Written)
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(p);
            ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 32; ti.filterMode = FilterMode.Point;
            ti.textureCompression = TextureImporterCompression.Uncompressed; ti.mipmapEnabled = false; ti.wrapMode = TextureWrapMode.Clamp;
            var s = new TextureImporterSettings(); ti.ReadTextureSettings(s);
            s.spriteMeshType = SpriteMeshType.FullRect; s.spriteBorder = border;
            ti.SetTextureSettings(s); ti.SaveAndReimport();
        }
    }

    static Sprite S(string n) => AssetDatabase.LoadAssetAtPath<Sprite>(Kit + n + ".png");

    // ================= Pembantu UI (1 unit = 1 piksel kanvas 640 × 360) =================

    static readonly Vector2 TL = new Vector2(0, 1), TR = new Vector2(1, 1), BL = Vector2.zero, BR = new Vector2(1, 0), MID = new Vector2(0.5f, 0.5f);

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
        t.font = font; t.fontSize = font.fontSize; t.text = text; t.alignment = align; t.color = color;
        t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow; t.raycastTarget = false;
        if (shadowPx > 0f) t.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(shadowPx / scale, -shadowPx / scale);
        return t;
    }

    static Text Fill(Text t)
    {
        var rt = t.rectTransform; rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.pivot = MID; rt.sizeDelta = Vector2.zero; rt.anchoredPosition = Vector2.zero;
        return t;
    }

    static Button Btn(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, Sprite sprite, string label, Color32 textColor, out Image bg, out Text text)
    {
        bg = I(name, parent, anchor, pos, size, sprite, null, true);
        bg.raycastTarget = true;
        var b = bg.gameObject.AddComponent<Button>();
        b.targetGraphic = bg;
        var cb = b.colors;
        cb.normalColor = new Color(0.86f, 0.86f, 0.86f); cb.highlightedColor = Color.white; cb.selectedColor = Color.white;
        cb.pressedColor = new Color(0.7f, 0.7f, 0.7f); cb.disabledColor = new Color(0.45f, 0.45f, 0.45f, 0.6f); cb.fadeDuration = 0.05f;
        b.colors = cb;
        text = Fill(T("Label", bg.transform, MID, Vector2.zero, size.x, label, TextAnchor.MiddleCenter, textColor, 1, 0f));
        bg.gameObject.AddComponent<UIButtonSound>();
        return b;
    }

    // Tutup tombol krem dengan huruf gelap (statis), lebar mengikuti teks dengan bantalan rapi.
    static float KeyCap(Transform parent, Vector2 anchor, Vector2 pos, string key)
    {
        float w = key.Length * 6 + 8;
        var cap = I("Tombol_" + key, parent, anchor, pos, new Vector2(w, 11), S("Kit_TutupTombol"), null, true);
        var t = Fill(T("Huruf", cap.transform, MID, Vector2.zero, w, key, TextAnchor.MiddleCenter, Hex("161024"), 1, 0f));
        t.rectTransform.sizeDelta = new Vector2(0, -2); t.rectTransform.anchoredPosition = Vector2.zero;
        return w;
    }

    static void SetRefs(Object target, params (string prop, Object value)[] refs)
    {
        var so = new SerializedObject(target);
        foreach (var (p, v) in refs)
        {
            var prop = so.FindProperty(p);
            if (prop == null) { log.AppendLine($"  ! properti {p} tidak ada di {target.GetType().Name}"); continue; }
            prop.objectReferenceValue = v;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void SetArray<T>(SerializedObject so, string prop, IList<T> items) where T : Object
    {
        var p = so.FindProperty(prop); p.arraySize = items.Count;
        for (int i = 0; i < items.Count; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
    }

    // ================= Settings (prefab) =================

    static void BuildSettings()
    {
        var root = PrefabUtility.LoadPrefabContents(SettingsPrefab);
        var menu = root.GetComponent<SettingsMenu>();

        // Baris ubah tombol yang sudah ada (aksi, indeks binding, label) dibawa ke tampilan baru.
        var rows = root.GetComponentsInChildren<RebindRow>(true).Select(r =>
        {
            var so = new SerializedObject(r);
            string label = r.gameObject.name.StartsWith("B_") ? r.gameObject.name.Substring(2) : r.gameObject.name;
            return (label, action: so.FindProperty("actionPath").stringValue, index: so.FindProperty("bindingIndex").intValue);
        }).ToList();
        if (rows.Count == 0) { log.AppendLine("! SettingsPanel: baris ubah tombol tidak ditemukan, dibatalkan"); PrefabUtility.UnloadPrefabContents(root); return; }

        for (int i = root.transform.childCount - 1; i >= 0; i--) Object.DestroyImmediate(root.transform.GetChild(i).gameObject);

        var content = Stretch("Content", root.transform);
        var dim = content.gameObject.AddComponent<Image>(); dim.color = new Color(0.03f, 0.016f, 0.05f, 0.85f); // menahan klik ke menu di belakang

        var panel = I("Panel", content, MID, Vector2.zero, new Vector2(480, 316), S("Kit_Panel"), null, true).transform;
        I("Gerigi", panel, TL, new Vector2(14, -13), new Vector2(11, 11), S("Kit_Gerigi"));
        T("Judul", panel, TL, new Vector2(31, -10), 200, "SETTINGS", TextAnchor.UpperLeft, Teks, 2, 2f);
        T("Esc_Label", panel, TR, new Vector2(-14, -14), 56, "KEMBALI", TextAnchor.UpperRight, Lembut);
        KeyCap(panel, TR, new Vector2(-62, -13), "ESC");

        // Tab
        string[] tabNames = { "AUDIO", "TAMPILAN", "KONTROL" };
        float[] tabW = { 58, 76, 70 };
        var tabButtons = new List<Button>(); var tabBgs = new List<Image>(); var tabLabels = new List<Text>(); var pages = new List<GameObject>();
        float tx = 14;
        for (int i = 0; i < tabNames.Length; i++)
        {
            var b = Btn("Tab_" + tabNames[i], panel, TL, new Vector2(tx, -34), new Vector2(tabW[i], 19), S(i == 0 ? "Kit_TabAktif" : "Kit_TabDiam"), tabNames[i], i == 0 ? Hex("161024") : Lembut, out var bg, out var txt);
            tabButtons.Add(b); tabBgs.Add(bg); tabLabels.Add(txt);
            tx += tabW[i] + 5;
        }
        I("GarisAtas", panel, TL, new Vector2(14, -56), new Vector2(452, 1), S("Kit_Putih"), Sorot);
        var pagesRoot = R("Halaman", panel, TL, new Vector2(14, -62), new Vector2(452, 206));
        Transform Page(string n) { var p = R(n, pagesRoot, TL, Vector2.zero, new Vector2(452, 206)); pages.Add(p.gameObject); return p; }
        Image Band(Transform p, float x, float y, float w, float h = 22) => I("Pita", p, TL, new Vector2(x, y), new Vector2(w, h), S("Kit_Putih"), Pita, true);

        // Audio: musik dan efek suara (GDD 6.8).
        var audio = Page("Audio");
        VolumeStepper Stepper(string label, float y)
        {
            var row = R("Baris_" + label, audio, TL, new Vector2(0, y), new Vector2(452, 24));
            Band(row, 0, 0, 452, 24);
            var lbl = T("Label", row, new Vector2(0, 0.5f), new Vector2(10, 0), 200, label, TextAnchor.MiddleLeft, Teks);
            lbl.rectTransform.pivot = new Vector2(0, 0.5f);
            var minus = Btn("Kurang", row, TL, new Vector2(276, -3), new Vector2(18, 18), S("Kit_Slot"), "-", Teks, out _, out _);
            var barRt = R("Bar", row, TL, new Vector2(300, -7), new Vector2(88, 10));
            var bar = barRt.gameObject.AddComponent<SegmentBar>();
            var bso = new SerializedObject(bar);
            bso.FindProperty("segment").objectReferenceValue = S("Kit_Putih");
            bso.FindProperty("fullColor").colorValue = (Color)Oranye;
            bso.FindProperty("emptyColor").colorValue = (Color)Kosong;
            bso.FindProperty("maxWidth").intValue = 88; bso.FindProperty("maxPitch").intValue = 9;
            bso.FindProperty("gap").intValue = 2; bso.FindProperty("height").intValue = 10;
            bso.ApplyModifiedPropertiesWithoutUndo();
            var plus = Btn("Tambah", row, TL, new Vector2(394, -3), new Vector2(18, 18), S("Kit_Slot"), "+", Teks, out _, out _);
            var val = T("Nilai", row, new Vector2(1, 0.5f), new Vector2(-10, 0), 28, "0", TextAnchor.MiddleRight, Oranye);
            val.rectTransform.pivot = new Vector2(1, 0.5f);
            var st = row.gameObject.AddComponent<VolumeStepper>();
            SetRefs(st, ("minusButton", minus), ("plusButton", plus), ("bar", bar), ("valueText", val));
            return st;
        }
        var music = Stepper("MUSIK", 0);
        var sfx = Stepper("EFEK SUARA", -30);

        // Tampilan: layar penuh atau jendela (GDD 6.8, Technical Specs).
        var display = Page("Tampilan");
        var drow = R("Baris_Layar", display, TL, Vector2.zero, new Vector2(452, 24));
        Band(drow, 0, 0, 452, 24);
        var dlbl = T("Label", drow, new Vector2(0, 0.5f), new Vector2(10, 0), 200, "MODE LAYAR", TextAnchor.MiddleLeft, Teks);
        dlbl.rectTransform.pivot = new Vector2(0, 0.5f);
        var bOn = Btn("Penuh", drow, TL, new Vector2(304, -3), new Vector2(64, 18), S("Kit_TabAktif"), "PENUH", Hex("161024"), out var onBg, out var onTxt);
        var bOff = Btn("Jendela", drow, TL, new Vector2(372, -3), new Vector2(72, 18), S("Kit_TabDiam"), "JENDELA", Lembut, out var offBg, out var offTxt);
        var sw = drow.gameObject.AddComponent<OptionSwitch>();
        SetRefs(sw, ("onButton", bOn), ("offButton", bOff), ("onBackground", onBg), ("offBackground", offBg), ("onLabel", onTxt), ("offLabel", offTxt),
            ("activeSprite", S("Kit_TabAktif")), ("idleSprite", S("Kit_TabDiam")));
        var dinfo = Band(display, 0, -32, 452, 22).transform;
        var dcat = T("Catatan", dinfo, new Vector2(0, 0.5f), new Vector2(10, 0), 432, "PENUH MENGIKUTI LAYAR PERANGKAT. JENDELA 1280 X 720.", TextAnchor.MiddleLeft, Lembut, 1, 0f);
        dcat.rectTransform.pivot = new Vector2(0, 0.5f);

        // Kontrol: 2 kolom × 9 baris ubah tombol dengan jarak rapi agar tidak menyentuh kaki panel (GDD 6.8).
        var controls = Page("Kontrol");
        var rebinds = new List<RebindRow>();
        int perCol = Mathf.CeilToInt(rows.Count / 2f);
        for (int i = 0; i < rows.Count; i++)
        {
            var (label, action, index) = rows[i];
            int col = i < perCol ? 0 : 1, r = i < perCol ? i : i - perCol;
            var row = R("Baris_" + label, controls, TL, new Vector2(col * 230, -r * 21), new Vector2(222, 19));
            Band(row, 0, 0, 222, 19);
            var klbl = T("Label", row, new Vector2(0, 0.5f), new Vector2(8, 0), 120, label.ToUpperInvariant(), TextAnchor.MiddleLeft, Teks);
            klbl.rectTransform.pivot = new Vector2(0, 0.5f);
            var b = Btn("B_" + label, row, TL, new Vector2(130, -2), new Vector2(88, 15), S("Kit_Slot"), "-", Oranye, out _, out var keyText);
            var rr = b.gameObject.AddComponent<RebindRow>();
            var so = new SerializedObject(rr);
            so.FindProperty("actionPath").stringValue = action;
            so.FindProperty("bindingIndex").intValue = index;
            so.FindProperty("bindingText").objectReferenceValue = keyText;
            so.FindProperty("button").objectReferenceValue = b;
            so.ApplyModifiedPropertiesWithoutUndo();
            rebinds.Add(rr);
        }

        // Kaki panel: garis pemisah, petunjuk per tab, Atur Ulang (ke default), Kembali.
        I("GarisBawah", panel, BL, new Vector2(14, 38), new Vector2(452, 1), S("Kit_Putih"), Sorot);
        var hint = T("Petunjuk", panel, BL, new Vector2(14, 16), 272, "", TextAnchor.MiddleLeft, Lembut, 1, 0f);
        hint.rectTransform.pivot = new Vector2(0, 0.5f);
        hint.rectTransform.anchoredPosition = new Vector2(14, 22);
        var back = Btn("Kembali", panel, BR, new Vector2(-14, 12), new Vector2(74, 20), S("Kit_TabAktif"), "KEMBALI", Hex("161024"), out _, out _);
        var reset = Btn("AturUlang", panel, BR, new Vector2(-94, 12), new Vector2(88, 20), S("Kit_TabDiam"), "ATUR ULANG", Teks, out _, out _);

        var mso = new SerializedObject(menu);
        mso.FindProperty("root").objectReferenceValue = content.gameObject;
        SetArray(mso, "tabButtons", tabButtons);
        SetArray(mso, "tabPages", pages);
        SetArray(mso, "tabBackgrounds", tabBgs);
        SetArray(mso, "tabLabels", tabLabels);
        mso.FindProperty("tabActive").objectReferenceValue = S("Kit_TabAktif");
        mso.FindProperty("tabIdle").objectReferenceValue = S("Kit_TabDiam");
        mso.FindProperty("footerHint").objectReferenceValue = hint;
        var hints = mso.FindProperty("tabHints"); hints.arraySize = 3;
        hints.GetArrayElementAtIndex(0).stringValue = "KLIK - ATAU + UNTUK MENGUBAH.";
        hints.GetArrayElementAtIndex(1).stringValue = "KLIK PILIHAN UNTUK MENGUBAH.";
        hints.GetArrayElementAtIndex(2).stringValue = "KLIK TOMBOL, LALU TEKAN TOMBOL BARU. ESC BATAL.";
        mso.FindProperty("musicStepper").objectReferenceValue = music;
        mso.FindProperty("sfxStepper").objectReferenceValue = sfx;
        mso.FindProperty("fullscreenSwitch").objectReferenceValue = sw;
        SetArray(mso, "rebindRows", rebinds);
        mso.FindProperty("resetButton").objectReferenceValue = reset;
        mso.FindProperty("backButton").objectReferenceValue = back;
        mso.ApplyModifiedPropertiesWithoutUndo();

        // Prefab disimpan dengan Content tidak aktif (SettingsMenu juga menutupnya saat Awake).
        content.gameObject.SetActive(false);
        PrefabUtility.SaveAsPrefabAsset(root, SettingsPrefab);
        PrefabUtility.UnloadPrefabContents(root);
        log.AppendLine($"SettingsPanel: 3 tab (Audio, Tampilan, Kontrol), 2 volume, layar penuh/jendela, {rebinds.Count} baris ubah tombol, Atur Ulang, Kembali");
    }

    // ================= Main Menu (scene) =================

    static void BuildMainMenu()
    {
        var scene = EditorSceneManager.OpenScene(MenuScene, OpenSceneMode.Single);
        var roots = scene.GetRootGameObjects();
        GameObject Find(string n) => roots.FirstOrDefault(g => g != null && g.name == n);
        var camGo = Find("Main Camera");
        foreach (var n in new[] { "Background", "Latar_Kota" }) { var g = Find(n); if (g != null) Object.DestroyImmediate(g); }
        foreach (var n in new[] { "BG_Sky", "BG_Langit" }) { var t = camGo.transform.Find(n); if (t != null) Object.DestroyImmediate(t.gameObject); }
        var light = Find("Global Light 2D").GetComponent<Light2D>();
        light.color = Color.white; light.intensity = 1f; // gambar map sudah berisi cahaya sendiri

        // Latar: awal map Kota (piksel 100–740 × 170–530 dari gambar 3840 × 540) tepat satu layar 640 × 360.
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

        // UI
        var ui = Find("UI");
        var mm = ui.GetComponent<MainMenu>();
        var area = ui.transform.Find("Area");
        foreach (var n in new[] { "Logo", "Tombol", "MenuUtama" }) { var t = area.Find(n); if (t != null) Object.DestroyImmediate(t.gameObject); }
        var main = Stretch("MenuUtama", area);
        main.SetAsFirstSibling(); // Settings tetap di depan

        // Latar gelap halus di sisi kiri agar judul dan tombol selalu terbaca jelas di atas gedung kota.
        I("LatarKiri", main, TL, new Vector2(22, -26), new Vector2(216, 218), S("Kit_Putih"), Hex("0D0916", 155), true);

        // Judul (logo Last Resistance, GDD 6.2) gaya desain: kata pertama oranye besar, kata kedua krem.
        T("Judul_Last", main, TL, new Vector2(34, -34), 200, "LAST", TextAnchor.UpperLeft, Oranye, 5, 2f);
        T("Judul_Resistance", main, TL, new Vector2(36, -78), 240, "RESISTANCE", TextAnchor.UpperLeft, Teks, 3, 2f);
        I("GarisJudul", main, TL, new Vector2(34, -108), new Vector2(190, 2), S("Kit_Putih"), Oranye);

        // Panel pilihan: Start Game, Ranking, Settings, Exit (GDD 6.2).
        var panel = I("PanelMenu", main, TL, new Vector2(33, -118), new Vector2(194, 114), S("Kit_Panel"), null, true).transform;
        string[] labels = { "START GAME", "RANKING", "SETTINGS", "EXIT" };
        var buttons = new Button[labels.Length];
        for (int i = 0; i < labels.Length; i++)
        {
            var item = I("Pilihan_" + labels[i].Replace(" ", ""), panel, TL, new Vector2(7, -7 - i * 25), new Vector2(180, 23), S("Kit_Putih"), C(255, 255, 255, 0), true);
            item.raycastTarget = true;
            var b = item.gameObject.AddComponent<Button>(); b.targetGraphic = item; b.transition = Selectable.Transition.None;
            var hl = I("Sorot", item.transform, TL, Vector2.zero, new Vector2(180, 23), S("Kit_Putih"), Sorot, true);
            var panah = I("Panah", hl.transform, new Vector2(0, 0.5f), new Vector2(8, 0), new Vector2(4, 7), S("Kit_Panah"));
            panah.rectTransform.pivot = new Vector2(0, 0.5f);
            var label = T("Label", item.transform, new Vector2(0, 0.5f), new Vector2(20, 0), 152, labels[i], TextAnchor.MiddleLeft, Teks);
            label.rectTransform.pivot = new Vector2(0, 0.5f);
            var h = item.gameObject.AddComponent<MenuItemHighlight>();
            SetRefs(h, ("highlight", hl.gameObject), ("label", label));
            hl.gameObject.SetActive(false);
            item.gameObject.AddComponent<UIButtonSound>();
            buttons[i] = b;
        }

        // Petunjuk tombol di kiri bawah di dalam pil gelap rapi agar tidak tenggelam di lantai.
        var hintPill = I("PetunjukTombol", main, BL, new Vector2(22, 10), new Vector2(88, 19), S("Kit_Panel"), null, true).transform;
        float x = 6;
        x += KeyCap(hintPill, new Vector2(0, 0.5f), new Vector2(x, 0), "W") + 3;
        x += KeyCap(hintPill, new Vector2(0, 0.5f), new Vector2(x, 0), "S") + 5;
        var gLbl = T("Gerak", hintPill, new Vector2(0, 0.5f), new Vector2(x, 0), 40, "PILIH", TextAnchor.MiddleLeft, Teks);
        gLbl.rectTransform.pivot = new Vector2(0, 0.5f);

        SetRefs(mm, ("buttons", main.gameObject), ("startButton", buttons[0]), ("rankingButton", buttons[1]), ("settingsButton", buttons[2]), ("exitButton", buttons[3]));

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.AppendLine("MainMenu: latar map Kota (langit + 2 lapisan bergeser pelan), judul LAST RESISTANCE, panel Start Game / Ranking / Settings / Exit, petunjuk ENTER/W/S");
    }
}
