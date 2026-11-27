using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// HUD baru (GDD 6.5, gaya 7.5): pelat logam gelap tipis seperti skin menu, bar HP berbingkai, hati pixel art
// (penuh/kosong), slot senjata, ikon peluru dan jam. Nama objek tetap (HP_Fill, HP_Text, Nyawa_1..3, IkonSenjata,
// Amunisi, Timer) agar skrip lain dan uji tetap berlaku. Digambar 1:1 piksel.
public static class BuildHudSkin
{
    const string Root = "Assets/_Project";
    const string Out = Root + "/Art/UI/Skin/Hud/";
    const string ScenePath = Root + "/Scenes/Level1_RuinedCity.unity";

    class Img
    {
        public int w, h; public Color32[] px;
        public Img(int w, int h) { this.w = w; this.h = h; px = new Color32[w * h]; }
        public void Set(int x, int y, Color32 c) { if (x >= 0 && y >= 0 && x < w && y < h) px[y * w + x] = c; }
        public void Rect(int x0, int y0, int x1, int y1, Color32 c) { for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) Set(x, y, c); }
    }
    static Color32 C(int r, int g, int b, int a = 255) => new Color32((byte)r, (byte)g, (byte)b, (byte)a);
    static readonly Color32 Outline = C(11, 9, 16), Hi = C(64, 58, 78), Lo = C(22, 19, 29), Fill = C(18, 16, 25, 215);
    static readonly Color32 Orange = C(232, 134, 42), Inset = C(8, 7, 12);

    static readonly List<(string path, Vector4 border)> Written = new List<(string, Vector4)>();
    static void Save(Img img, string name, Vector4 border)
    {
        var tex = new Texture2D(img.w, img.h, TextureFormat.RGBA32, false);
        var raw = new Color32[img.w * img.h];
        for (int y = 0; y < img.h; y++) for (int x = 0; x < img.w; x++) raw[(img.h - 1 - y) * img.w + x] = img.px[y * img.w + x];
        tex.SetPixels32(raw);
        File.WriteAllBytes(Out + name + ".png", tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        Written.Add((Out + name + ".png", border));
    }

    static void Art()
    {
        Directory.CreateDirectory(Out);
        // Pelat HUD 16×16 (9-slice 4): isi gelap tembus pandang, bevel, aksen oranye di sudut kiri atas.
        var plate = new Img(16, 16);
        plate.Rect(1, 1, 14, 14, Fill);
        plate.Rect(1, 0, 14, 0, Outline); plate.Rect(1, 15, 14, 15, Outline); plate.Rect(0, 1, 0, 14, Outline); plate.Rect(15, 1, 15, 14, Outline);
        plate.Rect(2, 1, 13, 1, Hi); plate.Rect(1, 2, 1, 13, Hi); plate.Rect(2, 14, 13, 14, Lo); plate.Rect(14, 2, 14, 13, Lo);
        plate.Rect(1, 1, 3, 1, Orange); plate.Rect(1, 1, 1, 3, Orange);
        Save(plate, "Hud_Plate", new Vector4(4, 4, 4, 4));
        // Bingkai bar 12×10 (9-slice 3): ceruk gelap dengan pantulan bawah.
        var frame = new Img(12, 10);
        frame.Rect(1, 1, 10, 8, Inset);
        frame.Rect(1, 0, 10, 0, Outline); frame.Rect(1, 9, 10, 9, Outline); frame.Rect(0, 1, 0, 8, Outline); frame.Rect(11, 1, 11, 8, Outline);
        frame.Rect(1, 8, 10, 8, Hi);
        Save(frame, "Hud_BarFrame", new Vector4(3, 3, 3, 3));
        // Isi bar 8×6 putih bernuansa (diwarnai lewat Image.color): baris atas terang, bawah gelap.
        var bar = new Img(8, 6);
        bar.Rect(0, 0, 7, 5, C(220, 220, 220)); bar.Rect(0, 1, 7, 1, C(255, 255, 255)); bar.Rect(0, 5, 7, 5, C(150, 150, 150));
        Save(bar, "Hud_BarFill", Vector4.zero);
        // Hati 11×10 penuh dan kosong.
        string[] heart =
        {
            ".##...##...", "#oo#.#oo#..", "#ohoo#ooo#.", "#hoooooooo#", "#ooooooooo#",
            ".#ooooooo#.", "..#ooooo#..", "...#ooo#...", "....#o#....", ".....#.....",
        };
        Img Heart(bool full)
        {
            var hImg = new Img(11, 10);
            for (int y = 0; y < 10; y++) for (int x = 0; x < 11; x++)
                {
                    char ch = heart[y][x];
                    if (ch == '#') hImg.Set(x, y, full ? C(40, 10, 14) : C(70, 64, 82));
                    else if (ch == 'o') hImg.Set(x, y, full ? (y >= 5 ? C(170, 30, 30) : C(214, 52, 44)) : C(28, 25, 35));
                    else if (ch == 'h') hImg.Set(x, y, full ? C(255, 150, 120) : C(44, 40, 54));
                }
            return hImg;
        }
        Save(Heart(true), "Hud_Heart", Vector4.zero);
        Save(Heart(false), "Hud_HeartEmpty", Vector4.zero);
        // Slot senjata 20×20 (9-slice 5): ceruk gelap dengan siku oranye di sudut.
        var slot = new Img(20, 20);
        slot.Rect(1, 1, 18, 18, C(10, 9, 15, 230));
        slot.Rect(1, 0, 18, 0, Outline); slot.Rect(1, 19, 18, 19, Outline); slot.Rect(0, 1, 0, 18, Outline); slot.Rect(19, 1, 19, 18, Outline);
        foreach (var (x, y, dx, dy) in new[] { (1, 1, 1, 1), (18, 1, -1, 1), (1, 18, 1, -1), (18, 18, -1, -1) })
        { slot.Set(x, y, Orange); slot.Set(x + dx, y, Orange); slot.Set(x + 2 * dx, y, Orange); slot.Set(x, y + dy, Orange); slot.Set(x, y + 2 * dy, Orange); }
        Save(slot, "Hud_Slot", new Vector4(5, 5, 5, 5));
        // Ikon peluru 4×8 dan jam 7×7.
        var bullet = new Img(4, 8);
        bullet.Rect(1, 0, 2, 0, C(240, 200, 120)); bullet.Rect(0, 1, 3, 2, C(214, 160, 70)); bullet.Rect(0, 3, 3, 6, C(196, 140, 52)); bullet.Rect(0, 7, 3, 7, C(120, 80, 30));
        bullet.Set(1, 1, C(255, 230, 170));
        Save(bullet, "Hud_Bullet", Vector4.zero);
        var clock = new Img(7, 7);
        string[] cl = { ".#####.", "#ooooo#", "#oo#oo#", "#oo##o#", "#ooooo#", "#ooooo#", ".#####." };
        for (int y = 0; y < 7; y++) for (int x = 0; x < 7; x++)
            { if (cl[y][x] == '#') clock.Set(x, y, C(200, 190, 170)); else if (cl[y][x] == 'o') clock.Set(x, y, C(30, 27, 38)); }
        Save(clock, "Hud_Clock", Vector4.zero);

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

    static Font font;
    static Sprite S(string n) => AssetDatabase.LoadAssetAtPath<Sprite>(Out + n + ".png");

    static RectTransform R(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform)); go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform; rt.anchorMin = rt.anchorMax = anchor; rt.pivot = pivot; rt.anchoredPosition = pos; rt.sizeDelta = size;
        return rt;
    }

    static Image I(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, Sprite sprite, bool sliced = false)
    {
        var img = R(name, parent, anchor, anchor, pos, size).gameObject.AddComponent<Image>();
        img.sprite = sprite; img.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
        img.pixelsPerUnitMultiplier = 100f / 32f; // 1 px sprite = 1 px game (lihat BuildMenus)
        img.raycastTarget = false;
        return img;
    }

    static Text T(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, string text, TextAnchor align)
    {
        var t = R(name, parent, anchor, anchor, pos, size).gameObject.AddComponent<Text>();
        t.font = font; t.fontSize = font.fontSize; t.text = text; t.alignment = align; t.color = new Color(0.93f, 0.89f, 0.8f);
        t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow; t.raycastTarget = false;
        t.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(1, -1);
        return t;
    }

    public static string Run()
    {
        var log = new StringBuilder();
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        Written.Clear();
        Art();
        font = AssetDatabase.LoadAssetAtPath<Font>(Root + "/Art/UI/Fonts/LR_Pixel.fontsettings");

        var hudT = GameObject.Find("UI").transform.Find("HUD");
        for (int i = hudT.childCount - 1; i >= 0; i--) Object.DestroyImmediate(hudT.GetChild(i).gameObject);
        var hud = hudT.GetComponent<HUD>();
        Vector2 TL = new Vector2(0, 1), TR = new Vector2(1, 1), BL = Vector2.zero;

        // Kiri atas: ikon HP, bar HP berbingkai + angka, 3 hati.
        var tl = I("KiriAtas", hudT, TL, new Vector2(6, -6), new Vector2(122, 36), S("Hud_Plate"), true).transform;
        I("IkonHP", tl, TL, new Vector2(6, -6), new Vector2(9, 9), AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/UI/Prototype/Icon_MedkitCross.png"));
        I("HP_Frame", tl, TL, new Vector2(18, -5), new Vector2(76, 11), S("Hud_BarFrame"), true);
        var fill = I("HP_Fill", tl, TL, new Vector2(20, -7), new Vector2(72, 6), S("Hud_BarFill"));
        fill.type = Image.Type.Filled; fill.fillMethod = Image.FillMethod.Horizontal; fill.fillOrigin = 0;
        var hpText = T("HP_Text", tl, TL, new Vector2(98, -6), new Vector2(22, 9), "150", TextAnchor.UpperLeft);
        var hearts = new Image[3];
        for (int i = 0; i < 3; i++) hearts[i] = I($"Nyawa_{i + 1}", tl, TL, new Vector2(6 + i * 14, -21), new Vector2(11, 10), S("Hud_Heart"));

        // Kanan atas: jam + timer area.
        var tr = I("KananAtas", hudT, TR, new Vector2(-6, -6), new Vector2(66, 19), S("Hud_Plate"), true).transform;
        I("IkonJam", tr, TL, new Vector2(6, -6), new Vector2(7, 7), S("Hud_Clock"));
        var timer = T("Timer", tr, TL, new Vector2(16, -5), new Vector2(46, 9), "00:00.00", TextAnchor.UpperLeft);

        // Kiri bawah: slot senjata (ikon 32 px) + peluru + amunisi.
        var bl = I("KiriBawah", hudT, BL, new Vector2(6, 6), new Vector2(98, 44), S("Hud_Plate"), true).transform;
        I("Slot", bl, BL, new Vector2(4, 4), new Vector2(36, 36), S("Hud_Slot"), true);
        var icon = I("IkonSenjata", bl, BL, new Vector2(6, 6), new Vector2(32, 32), null);
        var bulletIcon = I("IkonPeluru", bl, BL, new Vector2(46, 18), new Vector2(4, 8), S("Hud_Bullet"));
        var ammo = T("Amunisi", bl, BL, new Vector2(54, 17), new Vector2(40, 9), "", TextAnchor.LowerLeft);

        var so = new SerializedObject(hud);
        so.FindProperty("hpFill").objectReferenceValue = fill;
        so.FindProperty("hpText").objectReferenceValue = hpText;
        var arr = so.FindProperty("lifeIcons"); arr.arraySize = 3;
        for (int i = 0; i < 3; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = hearts[i];
        so.FindProperty("lifeFull").objectReferenceValue = S("Hud_Heart");
        so.FindProperty("lifeEmpty").objectReferenceValue = S("Hud_HeartEmpty");
        so.FindProperty("weaponIcon").objectReferenceValue = icon;
        so.FindProperty("ammoText").objectReferenceValue = ammo;
        so.FindProperty("ammoIcon").objectReferenceValue = bulletIcon;
        so.FindProperty("timerText").objectReferenceValue = timer;
        so.FindProperty("hpColor").colorValue = new Color(0.45f, 0.78f, 0.3f);
        so.FindProperty("lowHpColor").colorValue = new Color(0.88f, 0.22f, 0.16f);
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.AppendLine("HUD: pelat logam, bar HP berbingkai, 3 hati (penuh/kosong), jam, slot senjata, ikon peluru. Sprite: " + string.Join(", ", Written.Select(w => Path.GetFileNameWithoutExtension(w.path))));
        return log.ToString();
    }
}
