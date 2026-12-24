using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Player;
using LastResistance.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// HUD gaya "HUD kit Kota Apokaliptik" (gambar referensi di Assets, 12 Desember 2026), hanya indikator yang sudah ada di
// proyek: potret + nama, HP beruas (1 ruas = 10 HP) + KRITIS, nyawa, timer + tombol jeda, senjata + amunisi beruas +
// tombol isi ulang, slot medkit dan granat, petunjuk, bar boss. Palet kit: panel #161024 (86%), garis #0D0916,
// sorot #3B2E57, teks #F4E9D8, merah #FF5A5A, oranye #F5B041. Digambar 1:1 piksel (kanvas 640 × 360).
// Diterapkan ke semua scene level dan scene uji map. Bisa dijalankan ulang.
// DIGANTIKAN 23 Desember 2026: tampilan layar ini sekarang ditata AgentScripts/RapikanUI.cs. Skrip ini menimpa tampilan baru;
// bila terpaksa dijalankan, jalankan RapikanUI "semua" sesudahnya.
public static class BuildHudKit
{
    const string Root = "Assets/_Project";
    const string Out = Root + "/Art/UI/Skin/HudKit/";
    static readonly string[] Scenes =
    {
        "Level1_RuinedCity", "Level2_Factory", "Level3_ContaminatedZone", "Final_CoreFacility",
        "Uji/Uji_Kota", "Uji/Uji_Pabrik", "Uji/Uji_Lab",
    };

    static Color32 C(int r, int g, int b, int a = 255) => new Color32((byte)r, (byte)g, (byte)b, (byte)a);
    static Color32 Hex(string h, int a = 255) { ColorUtility.TryParseHtmlString("#" + h, out var c); var c32 = (Color32)c; c32.a = (byte)a; return c32; }
    static readonly Color32 Panel = Hex("161024", 242), Garis = Hex("0D0916"), Sorot = Hex("3B2E57"), Teks = Hex("F4E9D8");
    static readonly Color32 Merah = Hex("FF5A5A"), Oranye = Hex("F5B041"), Clear = C(0, 0, 0, 0);

    class Img
    {
        public int w, h; public Color32[] px;
        public Img(int w, int h) { this.w = w; this.h = h; px = new Color32[w * h]; }
        public void Set(int x, int y, Color32 c) { if (x >= 0 && y >= 0 && x < w && y < h) px[y * w + x] = c; }
        public void Rect(int x0, int y0, int x1, int y1, Color32 c) { for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) Set(x, y, c); }
        public void Pattern(string[] rows, Dictionary<char, Color32> map, int ox = 0, int oy = 0)
        { for (int y = 0; y < rows.Length; y++) for (int x = 0; x < rows[y].Length; x++) if (map.TryGetValue(rows[y][x], out var c)) Set(ox + x, oy + y, c); }
    }

    static readonly List<(string path, Vector4 border, bool soft)> Written = new List<(string, Vector4, bool)>();
    static void Save(Img img, string name, Vector4 border, bool soft = false)
    {
        var tex = new Texture2D(img.w, img.h, TextureFormat.RGBA32, false);
        var raw = new Color32[img.w * img.h];
        for (int y = 0; y < img.h; y++) for (int x = 0; x < img.w; x++) raw[(img.h - 1 - y) * img.w + x] = img.px[y * img.w + x];
        tex.SetPixels32(raw);
        File.WriteAllBytes(Out + name + ".png", tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        Written.Add((Out + name + ".png", border, soft));
    }

    // Kotak berbingkai: garis luar gelap, sorot 1 px, isi; sudut luar dibuang agar sedikit membulat.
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
        Directory.CreateDirectory(Out);
        Written.Clear();
        Save(Box(9, 9, Sorot, Panel), "Kit_Panel", new Vector4(3, 3, 3, 3));
        Save(Box(9, 9, Sorot, C(13, 9, 22, 235)), "Kit_Slot", new Vector4(3, 3, 3, 3));
        var act = Box(9, 9, Oranye, C(13, 9, 22, 235)); act.Rect(2, 2, 6, 2, C(245, 176, 65, 90)); act.Rect(2, 2, 2, 6, C(245, 176, 65, 90));
        Save(act, "Kit_SlotAktif", new Vector4(3, 3, 3, 3));
        // Tutup tombol: krem dengan bayangan bawah, huruf gelap di atasnya.
        var cap = new Img(7, 11);
        cap.Rect(1, 0, 5, 10, Garis); cap.Rect(0, 1, 6, 9, Garis);
        cap.Rect(1, 1, 5, 8, Teks); cap.Rect(1, 9, 5, 9, Hex("B5A894"));
        Save(cap, "Kit_TutupTombol", new Vector4(2, 2, 2, 2));
        // Ruas bar dan isi bar boss: putih berbayang, diwarnai lewat Image.color.
        var seg = new Img(4, 7);
        seg.Rect(0, 0, 3, 6, C(222, 222, 222)); seg.Rect(0, 0, 3, 0, C(255, 255, 255)); seg.Rect(0, 6, 3, 6, C(160, 160, 160));
        Save(seg, "Kit_Ruas", Vector4.zero);
        var frame = new Img(5, 5); frame.Rect(0, 0, 4, 4, Garis);
        Save(frame, "Kit_BingkaiBar", new Vector4(2, 2, 2, 2));
        // Hati nyawa 7×6 (penuh merah, kosong ungu gelap).
        string[] heart = { ".##.##.", "#h#####", "#######", ".#####.", "..###..", "...#..." };
        var hf = new Img(7, 6); hf.Pattern(heart, new Dictionary<char, Color32> { ['#'] = Merah, ['h'] = Hex("FFB0A8") });
        hf.Rect(2, 4, 4, 4, Hex("D8434F")); hf.Set(3, 5, Hex("D8434F"));
        Save(hf, "Kit_Hati", Vector4.zero);
        var he = new Img(7, 6); he.Pattern(heart, new Dictionary<char, Color32> { ['#'] = Sorot, ['h'] = Sorot });
        Save(he, "Kit_HatiKosong", Vector4.zero);
        // Ikon HP: palang merah 7×7.
        string[] plus = { "..###..", "..#h#..", "#######", "#h#####", "#######", "..###..", "..###.." };
        var hp = new Img(7, 7); hp.Pattern(plus, new Dictionary<char, Color32> { ['#'] = Merah, ['h'] = Hex("FFB0A8") });
        Save(hp, "Kit_IkonHP", Vector4.zero);
        // Ikon waktu: stopwatch 9×9 (bingkai krem, jarum oranye).
        string[] watch = { "...###...", "....#....", "..#####..", ".#.....#.", "#...o...#", "#...o...#", "#...oo..#", ".#.....#.", "..#####.." };
        var wt = new Img(9, 9); wt.Pattern(watch, new Dictionary<char, Color32> { ['#'] = Teks, ['o'] = Oranye });
        Save(wt, "Kit_IkonWaktu", Vector4.zero);
        // Ikon medkit slot 11×8 (kotak krem, salib merah, pegangan), tampil 2×.
        string[] med = { "...#####...", "...#...#...", "###########", "#wwwwrwwww#", "#wwwrrrwww#", "#wwwwrwwww#", "#sssssssss#", "###########" };
        var mk = new Img(11, 8); mk.Pattern(med, new Dictionary<char, Color32> { ['#'] = Hex("8E8299"), ['w'] = Teks, ['r'] = Merah, ['s'] = Hex("B5A894") });
        Save(mk, "Kit_IkonMedkit", Vector4.zero);
        // Wajik oranye 5×5 untuk petunjuk.
        string[] dia = { "..#..", ".###.", "#####", ".###.", "..#.." };
        var di = new Img(5, 5); di.Pattern(dia, new Dictionary<char, Color32> { ['#'] = Oranye });
        Save(di, "Kit_Wajik", Vector4.zero);
        // Vignet: putih, transparan di tengah, makin pekat ke tepi (diwarnai merah oleh HUD). Filter halus.
        var vg = new Img(160, 90);
        for (int y = 0; y < 90; y++) for (int x = 0; x < 160; x++)
            {
                float dx = (x + 0.5f - 80f) / 80f, dy = (y + 0.5f - 45f) / 45f;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.55f, 1.25f, d));
                vg.Set(x, y, C(255, 255, 255, (int)(a * 255)));
            }
        Save(vg, "Kit_Vignet", Vector4.zero, true);
        Portraits();

        AssetDatabase.Refresh();
        foreach (var (p, border, soft) in Written)
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(p);
            ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 32; ti.filterMode = soft ? FilterMode.Bilinear : FilterMode.Point;
            ti.textureCompression = TextureImporterCompression.Uncompressed; ti.mipmapEnabled = false; ti.wrapMode = TextureWrapMode.Clamp;
            var s = new TextureImporterSettings(); ti.ReadTextureSettings(s);
            s.spriteMeshType = SpriteMeshType.FullRect; s.spriteBorder = border;
            ti.SetTextureSettings(s); ti.SaveAndReimport();
        }
    }

    // Potret kepala 24×24 dipotong dari gambar karakter (frame pertama sprite portrait CharacterData).
    static readonly Dictionary<string, string> portraitFor = new Dictionary<string, string>();
    static void Portraits()
    {
        portraitFor.Clear();
        foreach (var path in new[] { Root + "/Data/Character_Rex.asset", Root + "/Data/Character_Kai.asset" })
        {
            var ch = AssetDatabase.LoadAssetAtPath<CharacterData>(path);
            if (ch == null || ch.portrait == null) continue;
            var src = new Texture2D(2, 2);
            src.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(ch.portrait.texture)));
            var r = ch.portrait.rect;
            int x0 = (int)r.x, y0 = (int)r.y, w = (int)r.width, h = (int)r.height;
            int top = -1;
            for (int y = y0 + h - 1; y >= y0 && top < 0; y--) for (int x = x0; x < x0 + w; x++) if (src.GetPixel(x, y).a > 0.1f) { top = y; break; }
            float sx = 0; int n = 0;
            for (int y = top; y > top - 12; y--) for (int x = x0; x < x0 + w; x++) if (src.GetPixel(x, y).a > 0.1f) { sx += x; n++; }
            int cx = n > 0 ? Mathf.RoundToInt(sx / n) : x0 + w / 2;
            var crop = new Img(24, 24);
            for (int yy = 0; yy < 24; yy++) for (int xx = 0; xx < 24; xx++)
                {
                    var c = src.GetPixel(cx - 12 + xx, top + 2 - yy);
                    if (c.a > 0.1f) crop.Set(xx, yy, (Color32)c);
                }
            Object.DestroyImmediate(src);
            string name = "Kit_Potret_" + ch.characterName;
            Save(crop, name, Vector4.zero);
            portraitFor[path] = Out + name + ".png";
        }
    }

    // ================= UI =================

    static Font font;
    static Sprite S(string n) => AssetDatabase.LoadAssetAtPath<Sprite>(Out + n + ".png");

    static RectTransform R(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform)); go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform; rt.anchorMin = rt.anchorMax = rt.pivot = anchor; rt.anchoredPosition = pos; rt.sizeDelta = size;
        return rt;
    }

    static Image I(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, Sprite sprite, bool sliced = false)
    {
        var img = R(name, parent, anchor, pos, size).gameObject.AddComponent<Image>();
        img.sprite = sprite; img.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
        img.pixelsPerUnitMultiplier = 100f / 32f;
        img.raycastTarget = false;
        return img;
    }

    static Text T(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, string text, TextAnchor align, Color32? color = null, bool shadow = true)
    {
        var t = R(name, parent, anchor, pos, size).gameObject.AddComponent<Text>();
        t.font = font; t.fontSize = font.fontSize; t.text = text; t.alignment = align; t.color = color ?? Teks;
        t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow; t.raycastTarget = false;
        if (shadow) t.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(1, -1);
        return t;
    }

    static SegmentBar Bar(string name, Transform parent, Vector2 pos, int maxWidth, int maxPitch, int height, Color full)
    {
        var frame = I(name + "_Bingkai", parent, new Vector2(0, 1), pos + new Vector2(-1, 1), new Vector2(maxWidth + 2, height + 2), S("Kit_BingkaiBar"), true);
        var rt = R(name, parent, new Vector2(0, 1), pos, new Vector2(maxWidth, height));
        var bar = rt.gameObject.AddComponent<SegmentBar>();
        var so = new SerializedObject(bar);
        so.FindProperty("segment").objectReferenceValue = S("Kit_Ruas");
        so.FindProperty("fullColor").colorValue = full;
        so.FindProperty("emptyColor").colorValue = Hex("2A2140");
        so.FindProperty("maxWidth").intValue = maxWidth;
        so.FindProperty("maxPitch").intValue = maxPitch;
        so.FindProperty("height").intValue = height;
        so.FindProperty("frame").objectReferenceValue = frame.rectTransform;
        so.ApplyModifiedPropertiesWithoutUndo();
        return bar;
    }

    // Tutup tombol + label. Huruf tombol diisi HudKeyHint dari binding action.
    static RectTransform KeyHint(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, string action, string label)
    {
        var root = R(name, parent, anchor, pos, size);
        var cap = I("Tutup", root, new Vector2(0, 1), new Vector2(0, -(size.y - 11) * 0.5f), new Vector2(11, 11), S("Kit_TutupTombol"), true);
        var key = T("Huruf", cap.transform, new Vector2(0.5f, 0.5f), new Vector2(0, 0), new Vector2(11, 9), "?", TextAnchor.MiddleCenter, Hex("161024"), false);
        var keyRt = key.rectTransform; keyRt.anchorMin = Vector2.zero; keyRt.anchorMax = Vector2.one; keyRt.sizeDelta = new Vector2(0, -2); keyRt.anchoredPosition = new Vector2(0, 0);
        RectTransform lbl = null;
        if (!string.IsNullOrEmpty(label)) lbl = T("Label", root, new Vector2(0, 1), new Vector2(14, -(size.y - 9) * 0.5f), new Vector2(size.x - 14, 9), label, TextAnchor.UpperLeft).rectTransform;
        var hint = root.gameObject.AddComponent<HudKeyHint>();
        var so = new SerializedObject(hint);
        so.FindProperty("action").stringValue = action;
        so.FindProperty("keyCap").objectReferenceValue = cap.rectTransform;
        so.FindProperty("keyText").objectReferenceValue = key;
        so.FindProperty("label").objectReferenceValue = lbl;
        so.ApplyModifiedPropertiesWithoutUndo();
        return root;
    }

    static void Slot(Transform parent, string name, Vector2 pos, Sprite icon, string action, out Image slot, out Image iconImg, out Text count)
    {
        slot = I(name, parent, new Vector2(1, 0), pos, new Vector2(36, 36), S("Kit_Slot"), true);
        // Ikon kecil diperbesar 2× (kelipatan bulat agar piksel tetap tajam), sedikit ke kanan bawah memberi ruang huruf tombol.
        var sz = icon != null ? icon.rect.size * 2f : new Vector2(16, 16);
        iconImg = I("Ikon", slot.transform, new Vector2(0.5f, 0.5f), new Vector2(2, -3), sz, icon);
        // Huruf tombol di pojok kiri atas (seperti nomor slot di kit).
        var key = T("Tombol", slot.transform, new Vector2(0, 1), new Vector2(4, -3), new Vector2(8, 9), "?", TextAnchor.UpperLeft, Hex("B8A9D9"));
        var hint = key.gameObject.AddComponent<HudKeyHint>();
        var so = new SerializedObject(hint);
        so.FindProperty("action").stringValue = action;
        so.FindProperty("keyCap").objectReferenceValue = key.rectTransform;
        so.FindProperty("keyText").objectReferenceValue = key;
        so.ApplyModifiedPropertiesWithoutUndo();
        count = T("Jumlah", slot.transform, new Vector2(1, 0), new Vector2(-3, 3), new Vector2(24, 9), "x0", TextAnchor.LowerRight);
    }

    public static string Run()
    {
        var log = new StringBuilder();
        Art();
        foreach (var kv in portraitFor)
        {
            var ch = AssetDatabase.LoadAssetAtPath<CharacterData>(kv.Key);
            ch.hudPortrait = AssetDatabase.LoadAssetAtPath<Sprite>(kv.Value);
            EditorUtility.SetDirty(ch);
            log.AppendLine($"Potret HUD {ch.characterName}: {kv.Value}");
        }
        AssetDatabase.SaveAssets();
        foreach (var s in Scenes) log.Append(Apply(Root + "/Scenes/" + s + ".unity"));
        return log.ToString();
    }

    static string Apply(string scenePath)
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) == null) return $"- {scenePath}: tidak ada, dilewati\n";
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        font = AssetDatabase.LoadAssetAtPath<Font>(Root + "/Art/UI/Fonts/LR_Pixel.fontsettings");
        var ui = scene.GetRootGameObjects().FirstOrDefault(g => g.name == "UI");
        var hudT = ui != null ? ui.transform.Find("HUD") : null;
        if (hudT == null) return $"- {scene.name}: HUD tidak ditemukan\n";
        var hud = hudT.GetComponent<HUD>();
        var oldSo = new SerializedObject(hud);
        var grenades = oldSo.FindProperty("grenades").objectReferenceValue;
        var medkits = oldSo.FindProperty("medkits").objectReferenceValue;
        var bullet = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/UI/Skin/Hud/Hud_Bullet.png");

        foreach (var n in new[] { "KiriAtas", "KananAtas", "KiriBawah", "KananBawah", "VignetKritis", "TombolJeda" })
        { var t = hudT.Find(n); if (t != null) Object.DestroyImmediate(t.gameObject); }
        Vector2 TL = new Vector2(0, 1), TR = new Vector2(1, 1), BL = Vector2.zero, BR = new Vector2(1, 0);

        // Vignet merah saat HP kritis, paling belakang dan selebar layar.
        var vig = I("VignetKritis", hudT, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, S("Kit_Vignet"));
        vig.rectTransform.anchorMin = Vector2.zero; vig.rectTransform.anchorMax = Vector2.one; vig.rectTransform.sizeDelta = Vector2.zero;
        vig.color = new Color(1f, 0.1f, 0.1f, 0f);
        vig.transform.SetAsFirstSibling();

        // Kiri atas: potret + nama, KRITIS, HP beruas + angka, nyawa.
        var tl = I("KiriAtas", hudT, TL, new Vector2(6, -6), new Vector2(186, 40), S("Kit_Panel"), true).transform;
        I("BingkaiPotret", tl, TL, new Vector2(5, -5), new Vector2(30, 30), S("Kit_Slot"), true);
        var pbg = I("LatarPotret", tl, TL, new Vector2(7, -7), new Vector2(26, 26), null); pbg.color = (Color)Sorot;
        var portrait = I("Potret", tl, TL, new Vector2(8, -8), new Vector2(24, 24), null);
        var name = T("Nama", tl, TL, new Vector2(40, -5), new Vector2(80, 9), "REX", TextAnchor.UpperLeft);
        var crit = T("Kritis", tl, TR, new Vector2(-6, -5), new Vector2(60, 9), "KRITIS!", TextAnchor.UpperRight, Merah);
        I("IkonHP", tl, TL, new Vector2(40, -16), new Vector2(7, 7), S("Kit_IkonHP"));
        var hpBar = Bar("HP_Bar", tl, new Vector2(51, -16), 106, 12, 7, (Color)Merah);
        var hpText = T("HP_Text", tl, TL, new Vector2(161, -15), new Vector2(22, 9), "150", TextAnchor.UpperLeft);
        var hearts = new Image[3];
        for (int i = 0; i < 3; i++) hearts[i] = I($"Nyawa_{i + 1}", tl, TL, new Vector2(40 + i * 10, -29), new Vector2(7, 6), S("Kit_Hati"));

        // Kanan atas: waktu area + tombol jeda di bawahnya.
        var tr = I("KananAtas", hudT, TR, new Vector2(-6, -6), new Vector2(76, 19), S("Kit_Panel"), true).transform;
        I("IkonWaktu", tr, TL, new Vector2(5, -5), new Vector2(9, 9), S("Kit_IkonWaktu"));
        var timer = T("Timer", tr, TL, new Vector2(18, -5), new Vector2(54, 9), "00:00.00", TextAnchor.UpperLeft);
        KeyHint("TombolJeda", hudT, TR, new Vector2(-6, -28), new Vector2(50, 11), "System/Pause", "JEDA");

        // Kiri bawah: slot senjata, nama, amunisi, bar peluru beruas, petunjuk isi ulang.
        var bl = I("KiriBawah", hudT, BL, new Vector2(6, 6), new Vector2(156, 44), S("Kit_Panel"), true).transform;
        I("Slot", bl, BL, new Vector2(4, 4), new Vector2(36, 36), S("Kit_Slot"), true);
        var icon = I("IkonSenjata", bl, BL, new Vector2(6, 6), new Vector2(32, 32), null);
        icon.preserveAspect = true;
        var label = T("LabelSenjata", bl, TL, new Vector2(46, -5), new Vector2(106, 9), "SHOTGUN COMMON", TextAnchor.UpperLeft);
        var bulletIcon = I("IkonPeluru", bl, TL, new Vector2(46, -16), new Vector2(4, 8), bullet);
        var ammo = T("Amunisi", bl, TL, new Vector2(54, -16), new Vector2(60, 9), "6 / 6", TextAnchor.UpperLeft);
        var ammoBar = Bar("Peluru_Bar", bl, new Vector2(47, -30), 104, 6, 7, (Color)Oranye);
        var reload = KeyHint("TombolIsiUlang", bl, TL, new Vector2(46, -28), new Vector2(100, 11), "Gameplay/Reload", "ISI ULANG");
        reload.gameObject.SetActive(false);

        // Kanan bawah: slot medkit dan granat (huruf tombol di pojok, jumlah di kanan bawah).
        var br = R("KananBawah", hudT, BR, new Vector2(-6, 6), new Vector2(76, 36));
        var medIcon = S("Kit_IkonMedkit");
        var greIcon = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/UI/Prototype/Icon_Grenade.png");
        Slot(br, "SlotMedkit", new Vector2(-40, 0), medIcon, "Gameplay/UseMedkit", out var medSlot, out var medImg, out var medText);
        Slot(br, "SlotGranat", new Vector2(0, 0), greIcon, "Gameplay/ThrowGrenade", out _, out var greImg, out var greText);

        var so = new SerializedObject(hud);
        void Ref(string p, Object v) => so.FindProperty(p).objectReferenceValue = v;
        Ref("portrait", portrait); Ref("nameText", name); Ref("criticalText", crit);
        Ref("hpBar", hpBar); Ref("hpText", hpText); Ref("lowHpVignette", vig);
        var arr = so.FindProperty("lifeIcons"); arr.arraySize = 3;
        for (int i = 0; i < 3; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = hearts[i];
        Ref("lifeFull", S("Kit_Hati")); Ref("lifeEmpty", S("Kit_HatiKosong"));
        Ref("weaponIcon", icon); Ref("ammoText", ammo); Ref("weaponLabel", label); Ref("ammoIcon", bulletIcon);
        Ref("ammoBar", ammoBar); Ref("reloadHint", reload.gameObject);
        Ref("timerText", timer);
        Ref("grenades", grenades); Ref("grenadeText", greText); Ref("grenadeIcon", greImg);
        Ref("medkits", medkits); Ref("medkitText", medText); Ref("medkitIcon", medImg);
        Ref("medkitSlot", medSlot); Ref("slotNormal", S("Kit_Slot")); Ref("slotActive", S("Kit_SlotAktif"));
        so.ApplyModifiedPropertiesWithoutUndo();

        // Petunjuk dan bar boss: tetap objek yang sama (rujukan skrip lain), hanya tampilannya.
        var hint = hudT.Find("Petunjuk");
        if (hint != null)
        {
            var img = hint.GetComponent<Image>(); img.sprite = S("Kit_Panel"); img.type = Image.Type.Sliced; img.pixelsPerUnitMultiplier = 100f / 32f;
            var old = hint.Find("Ikon"); if (old != null) Object.DestroyImmediate(old.gameObject);
            I("Ikon", hint, new Vector2(0, 0.5f), new Vector2(7, 0), new Vector2(5, 5), S("Kit_Wajik"));
            var tx = hint.Find("Teks"); if (tx != null) tx.GetComponent<Text>().color = (Color)Teks;
        }
        var boss = hudT.Find("AtasTengah");
        if (boss != null)
        {
            var img = boss.GetComponent<Image>(); img.sprite = S("Kit_Panel"); img.type = Image.Type.Sliced;
            boss.Find("HP_Frame").GetComponent<Image>().sprite = S("Kit_BingkaiBar");
            foreach (var n in new[] { "HP_Fill", "HP_Jejak" }) boss.Find(n).GetComponent<Image>().sprite = S("Kit_Ruas");
            boss.Find("HP_Jejak").GetComponent<Image>().color = new Color(0.957f, 0.914f, 0.847f, 0.75f);
            boss.Find("NamaBoss").GetComponent<Text>().color = (Color)Teks;
            var bso = new SerializedObject(boss.GetComponent<BossHealthBar>());
            bso.FindProperty("normalColor").colorValue = (Color)Merah;
            bso.FindProperty("rageColor").colorValue = (Color)Oranye;
            bso.ApplyModifiedPropertiesWithoutUndo();
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        return $"- {scene.name}: HUD kit dipasang\n";
    }
}
