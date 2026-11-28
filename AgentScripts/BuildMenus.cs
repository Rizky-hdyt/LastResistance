using System.Collections.Generic;
using System.Linq;
using System.Text;
using LastResistance.Core;
using LastResistance.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

// Main Menu (GDD 6.2), Settings (6.8), Pause (6.7) + font pixel untuk HUD dan Game Over (GDD 7.5).
public static class BuildMenus
{
    const string Root = "Assets/_Project";
    const string UiP = Root + "/Art/UI/Prototype/";
    const string EnvP = Root + "/Art/Environment/RuinedCity/Prototype32/";
    const string LevelScene = Root + "/Scenes/Level1_RuinedCity.unity";
    const string MenuScene = Root + "/Scenes/MainMenu.unity";
    const string SettingsPrefabPath = Root + "/Prefabs/UI/SettingsPanel.prefab";

    static readonly Color TextColor = new Color(0.93f, 0.87f, 0.76f);
    static readonly Color HeaderColor = new Color(0.95f, 0.55f, 0.2f);
    static readonly Color DisabledText = new Color(0.5f, 0.48f, 0.5f);

    static Font font;
    // Skin UI baru (BuildUiSkin) lebih dulu; logo dan kabut tetap dari Prototype.
    static Sprite S(string n) => AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/UI/Skin/" + n + ".png") ?? AssetDatabase.LoadAssetAtPath<Sprite>(UiP + n + ".png");
    const string BgP = Root + "/Art/Environment/RuinedCity/Pixel/BG/";

    // ---------- Pembantu UI ----------
    static RectTransform R(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = anchor; rt.pivot = pivot; rt.anchoredPosition = pos; rt.sizeDelta = size;
        return rt;
    }

    static RectTransform Stretch(string name, Transform parent)
    {
        var rt = R(name, parent, Vector2.zero, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.sizeDelta = Vector2.zero;
        return rt;
    }

    static Text T(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, string text, int scale, TextAnchor align, Color color, float width = 300f)
    {
        var rt = R(name, parent, anchor, pivot, pos, new Vector2(width / scale, 11));
        rt.localScale = Vector3.one * scale;
        var t = rt.gameObject.AddComponent<Text>();
        t.font = font; t.fontSize = font.fontSize; t.text = text; t.color = color; t.alignment = align;
        t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        return t;
    }

    static Image Img(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, Sprite sprite, Color color, bool sliced)
    {
        var img = R(name, parent, anchor, pivot, pos, size).gameObject.AddComponent<Image>();
        img.sprite = sprite; img.color = color; img.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
        // 1 px sprite = 1 px game: tepi 9-slice dibagi (PPU sprite 32 / PPU acuan kanvas 100), jadi dikali balik.
        img.pixelsPerUnitMultiplier = 100f / 32f;
        img.raycastTarget = false;
        return img;
    }

    // Panel logam berpita hazard: Tiled agar pita di tepi atas diulang, bukan melar.
    static Image Panel(string name, Transform parent, Vector2 pos, Vector2 size)
    {
        var img = Img(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, size, S("UI_Panel"), Color.white, false);
        img.type = Image.Type.Tiled;
        return img;
    }

    static Button Btn(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, string label)
    {
        var img = Img(name, parent, anchor, new Vector2(0.5f, 0.5f), pos, size, S("UI_Button"), Color.white, true);
        img.raycastTarget = true;
        var b = img.gameObject.AddComponent<Button>();
        b.transition = Selectable.Transition.SpriteSwap;
        b.spriteState = new SpriteState { highlightedSprite = S("UI_Button_Hover"), selectedSprite = S("UI_Button_Hover"), pressedSprite = S("UI_Button_Pressed"), disabledSprite = S("UI_Button_Disabled") };
        b.targetGraphic = img;
        var t = T("Label", img.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -1), label, 1, TextAnchor.MiddleCenter, TextColor, size.x);
        img.gameObject.AddComponent<UIButtonSound>();
        return b;
    }

    static Slider Sld(string name, Transform parent, Vector2 pos, float width)
    {
        var rt = R(name, parent, new Vector2(0, 1), new Vector2(0, 0.5f), pos, new Vector2(width, 8));
        var bg = Img("Track", rt, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, S("UI_SliderTrack"), Color.white, true);
        var bgr = bg.rectTransform; bgr.anchorMin = Vector2.zero; bgr.anchorMax = Vector2.one; bgr.sizeDelta = Vector2.zero;
        var fillArea = Stretch("FillArea", rt);
        var fill = Img("Fill", fillArea, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, S("UI_SliderFill"), Color.white, true);
        var fr = fill.rectTransform; fr.anchorMin = Vector2.zero; fr.anchorMax = new Vector2(1, 1); fr.sizeDelta = Vector2.zero;
        var handleArea = Stretch("HandleArea", rt);
        handleArea.offsetMin = new Vector2(4, 0); handleArea.offsetMax = new Vector2(-4, 0);
        var knob = Img("Knob", handleArea, new Vector2(0, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(8, 14), S("UI_SliderKnob"), Color.white, false);
        knob.raycastTarget = true;
        var s = rt.gameObject.AddComponent<Slider>();
        s.fillRect = fr; s.handleRect = knob.rectTransform; s.targetGraphic = knob;
        s.minValue = 0; s.maxValue = 1; s.direction = Slider.Direction.LeftToRight;
        rt.gameObject.AddComponent<UIButtonSound>();
        return s;
    }

    static Toggle Tgl(string name, Transform parent, Vector2 pos)
    {
        // Ukuran asli sprite (16 × 16), tanpa 9-slice.
        var bg = Img(name, parent, new Vector2(0, 1), new Vector2(0, 0.5f), pos, new Vector2(16, 16), S("UI_Toggle_Off"), Color.white, false);
        bg.raycastTarget = true;
        var on = Img("On", bg.transform, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, S("UI_Toggle_On"), Color.white, false);
        var or = on.rectTransform; or.anchorMin = Vector2.zero; or.anchorMax = Vector2.one; or.sizeDelta = Vector2.zero;
        var t = bg.gameObject.AddComponent<Toggle>();
        t.targetGraphic = bg; t.graphic = on;
        bg.gameObject.AddComponent<UIButtonSound>();
        return t;
    }

    static void SetRefs(Object target, params (string prop, Object value)[] refs)
    {
        var so = new SerializedObject(target);
        foreach (var (prop, value) in refs) so.FindProperty(prop).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ---------- Settings (prefab bersama) ----------
    static readonly (string label, string action, int index)[] Bindings =
    {
        ("Gerak kiri", "Gameplay/Move", 1), ("Gerak kanan", "Gameplay/Move", 2), ("Lompat", "Gameplay/Jump", 0),
        ("Tembak", "Gameplay/Fire", 0), ("Tembak cadangan", "Gameplay/Fire", 1), ("Melee", "Gameplay/Melee", 0),
        ("Melee cadangan", "Gameplay/Melee", 1), ("Reload", "Gameplay/Reload", 0), ("Interaksi", "Gameplay/Interact", 0),
        ("Pilih melee", "Gameplay/SelectMelee", 0), ("Pilih senjata 1", "Gameplay/SelectRanged1", 0), ("Pakai medkit", "Gameplay/UseMedkit", 0),
        ("Pilih senjata 2", "Gameplay/SelectRanged2", 0), ("Lempar granat", "Gameplay/ThrowGrenade", 0),
    };

    static GameObject BuildSettingsPrefab(StringBuilder log)
    {
        var root = new GameObject("SettingsPanel", typeof(RectTransform));
        var rrt = (RectTransform)root.transform; rrt.anchorMin = Vector2.zero; rrt.anchorMax = Vector2.one; rrt.sizeDelta = Vector2.zero;
        var content = Stretch("Content", root.transform);
        var dim = content.gameObject.AddComponent<Image>(); dim.color = new Color(0.02f, 0.01f, 0.03f, 0.7f);

        var panel = Panel("Panel", content, Vector2.zero, new Vector2(424, 344)).transform;
        var top = new Vector2(0, 1);
        T("Judul", panel, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -16), "SETTINGS", 2, TextAnchor.UpperCenter, TextColor, 400);

        T("H_Audio", panel, top, new Vector2(0, 1), new Vector2(20, -42), "AUDIO", 1, TextAnchor.UpperLeft, HeaderColor);
        T("L_Musik", panel, top, new Vector2(0, 0.5f), new Vector2(28, -60), "Musik", 1, TextAnchor.MiddleLeft, TextColor);
        var music = Sld("MusikSlider", panel, new Vector2(130, -60), 180);
        var musicVal = T("V_Musik", panel, top, new Vector2(0, 0.5f), new Vector2(320, -60), "60%", 1, TextAnchor.MiddleLeft, TextColor, 60);
        T("L_Efek", panel, top, new Vector2(0, 0.5f), new Vector2(28, -78), "Efek suara", 1, TextAnchor.MiddleLeft, TextColor);
        var sfx = Sld("EfekSlider", panel, new Vector2(130, -78), 180);
        var sfxVal = T("V_Efek", panel, top, new Vector2(0, 0.5f), new Vector2(320, -78), "100%", 1, TextAnchor.MiddleLeft, TextColor, 60);

        T("H_Tampilan", panel, top, new Vector2(0, 1), new Vector2(20, -96), "TAMPILAN", 1, TextAnchor.UpperLeft, HeaderColor);
        T("L_Layar", panel, top, new Vector2(0, 0.5f), new Vector2(28, -114), "Layar penuh", 1, TextAnchor.MiddleLeft, TextColor);
        var full = Tgl("LayarPenuh", panel, new Vector2(130, -114));
        T("L_LayarInfo", panel, top, new Vector2(0, 0.5f), new Vector2(154, -114), "(mati = jendela 1280 x 720)", 1, TextAnchor.MiddleLeft, DisabledText, 240);

        T("H_Kontrol", panel, top, new Vector2(0, 1), new Vector2(20, -132), "KONTROL  (klik lalu tekan tombol baru, Esc batal)", 1, TextAnchor.UpperLeft, HeaderColor, 380);
        var rows = new List<RebindRow>();
        for (int i = 0; i < Bindings.Length; i++)
        {
            var (label, action, index) = Bindings[i];
            int col = i < 7 ? 0 : 1, row = i < 7 ? i : i - 7;   // 2 kolom × 7 baris (sama dengan AddWeaponRebindRows)
            float x = col == 0 ? 28 : 220, y = -152 - row * 21;
            T("L_" + label, panel, top, new Vector2(0, 0.5f), new Vector2(x, y), label, 1, TextAnchor.MiddleLeft, TextColor, 100);
            var b = Btn("B_" + label, panel, top, new Vector2(x + 132, y), new Vector2(78, 20), "-");
            var rr = b.gameObject.AddComponent<RebindRow>();
            var so = new SerializedObject(rr);
            so.FindProperty("actionPath").stringValue = action;
            so.FindProperty("bindingIndex").intValue = index;
            so.FindProperty("bindingText").objectReferenceValue = b.GetComponentInChildren<Text>();
            so.FindProperty("button").objectReferenceValue = b;
            so.ApplyModifiedPropertiesWithoutUndo();
            rows.Add(rr);
        }

        var reset = Btn("Default", panel, new Vector2(0.5f, 0), new Vector2(-60, 22), new Vector2(100, 24), "Default");
        var back = Btn("Kembali", panel, new Vector2(0.5f, 0), new Vector2(60, 22), new Vector2(100, 24), "Kembali");

        var menu = root.AddComponent<SettingsMenu>();
        var mso = new SerializedObject(menu);
        mso.FindProperty("root").objectReferenceValue = content.gameObject;
        mso.FindProperty("musicSlider").objectReferenceValue = music;
        mso.FindProperty("musicValue").objectReferenceValue = musicVal;
        mso.FindProperty("sfxSlider").objectReferenceValue = sfx;
        mso.FindProperty("sfxValue").objectReferenceValue = sfxVal;
        mso.FindProperty("fullscreenToggle").objectReferenceValue = full;
        mso.FindProperty("resetButton").objectReferenceValue = reset;
        mso.FindProperty("backButton").objectReferenceValue = back;
        var arr = mso.FindProperty("rebindRows"); arr.arraySize = rows.Count;
        for (int i = 0; i < rows.Count; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = rows[i];
        mso.ApplyModifiedPropertiesWithoutUndo();

        if (!AssetDatabase.IsValidFolder(Root + "/Prefabs/UI")) AssetDatabase.CreateFolder(Root + "/Prefabs", "UI");
        var prefab = PrefabUtility.SaveAsPrefabAsset(root, SettingsPrefabPath);
        Object.DestroyImmediate(root);
        log.AppendLine($"Prefab SettingsPanel: 2 slider, 1 toggle, {rows.Count} baris ubah tombol, Default, Kembali");
        return prefab;
    }

    static (GameObject canvas, Transform ui) MakeCanvas(string name)
    {
        var ui = new GameObject(name, typeof(RectTransform));
        var c = ui.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 10;
        var scaler = ui.AddComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
        ui.AddComponent<GraphicRaycaster>();
        return (ui, ui.transform);
    }

    // ---------- Main Menu ----------
    static void BuildMainMenu(GameObject settingsPrefab, StringBuilder log)
    {
        AssetDatabase.DeleteAsset(MenuScene);
        AssetDatabase.CopyAsset("Assets/Settings/Scenes/URP2DSceneTemplate.unity", MenuScene);
        var scene = EditorSceneManager.OpenScene(MenuScene, OpenSceneMode.Single);
        var camGo = scene.GetRootGameObjects().First(g => g.GetComponent<Camera>() != null);
        var cam = camGo.GetComponent<Camera>();
        cam.orthographic = true;
        camGo.transform.position = new Vector3(0f, 3.5f, -10f);
        var ppc = camGo.AddComponent<PixelPerfectCamera>();
        ppc.assetsPPU = 32; ppc.refResolutionX = 640; ppc.refResolutionY = 360; ppc.cropFrame = PixelPerfectCamera.CropFrame.Windowbox;

        // Latar sama dengan Ruined City (seragam): langit menempel kamera, 3 lapisan kota bergeser pelan, kabut tipis (GDD 6.2).
        // Gambar 640 × 360 pas satu layar; jalan di gambar (baris 300) terlihat sebagai tanah gelap di bawah.
        camGo.transform.position = new Vector3(0f, 0f, -10f);
        var sky = new GameObject("BG_Sky"); sky.transform.SetParent(camGo.transform, false);
        sky.transform.localPosition = new Vector3(0, 0, 20);
        var ssr = sky.AddComponent<SpriteRenderer>(); ssr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(BgP + "bg_rc_0_sky.png"); ssr.sortingOrder = -40;
        var bg = new GameObject("Background");
        (string file, float speed, int order)[] layers = { ("bg_rc_1_far", -0.15f, -30), ("bg_rc_2_mid", -0.35f, -20), ("bg_rc_3_near", -0.6f, -10) };
        foreach (var (file, speed, order) in layers)
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(BgP + file + ".png");
            float w = sp.bounds.size.x;
            var go = new GameObject(file); go.transform.SetParent(bg.transform, false);
            go.transform.position = Vector3.zero;
            for (int i = -1; i <= 1; i++)
            {
                var c = new GameObject("Copy"); c.transform.SetParent(go.transform, false);
                c.transform.localPosition = new Vector3(i * w, 0, 0);
                var sr = c.AddComponent<SpriteRenderer>(); sr.sprite = sp; sr.sortingOrder = order;
            }
            var a = go.AddComponent<AutoScroll>();
            var aso = new SerializedObject(a); aso.FindProperty("speed").floatValue = speed; aso.FindProperty("wrapWidth").floatValue = w; aso.ApplyModifiedPropertiesWithoutUndo();
        }

        // UI
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        var (canvasGo, ui) = MakeCanvas("UI");
        var area = Stretch("Area", ui);
        var ppcCanvas = canvasGo.AddComponent<PixelPerfectCanvas>();
        var pso = new SerializedObject(ppcCanvas); var fit = pso.FindProperty("fitToGameArea"); fit.arraySize = 1; fit.GetArrayElementAtIndex(0).objectReferenceValue = area; pso.ApplyModifiedPropertiesWithoutUndo();

        Img("Logo", area, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -56), new Vector2(300, 32), S("UI_Logo"), Color.white, false);
        var buttons = R("Tombol", area, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -30), new Vector2(140, 130));
        var start = Btn("StartGame", buttons, new Vector2(0.5f, 1), new Vector2(0, -12), new Vector2(124, 24), "Start Game");
        var ranking = Btn("Ranking", buttons, new Vector2(0.5f, 1), new Vector2(0, -42), new Vector2(124, 24), "Ranking");
        ranking.GetComponentInChildren<Text>().color = DisabledText;
        var settingsBtn = Btn("Settings", buttons, new Vector2(0.5f, 1), new Vector2(0, -72), new Vector2(124, 24), "Settings");
        var exit = Btn("Exit", buttons, new Vector2(0.5f, 1), new Vector2(0, -102), new Vector2(124, 24), "Exit");
        T("Catatan", area, new Vector2(0, 0), new Vector2(0, 0), new Vector2(8, 6), "Kelompok 6  -  Prototipe", 1, TextAnchor.LowerLeft, DisabledText);
        var info = T("Info", ranking.transform, new Vector2(1, 0.5f), new Vector2(0, 0.5f), new Vector2(8, -1), "(belum tersedia)", 1, TextAnchor.MiddleLeft, new Color(0.85f, 0.8f, 0.75f), 110);
        info.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(1, -1);

        var settings = (GameObject)PrefabUtility.InstantiatePrefab(settingsPrefab, area);
        var mm = canvasGo.AddComponent<MainMenu>();
        SetRefs(mm, ("buttons", buttons.gameObject), ("startButton", start), ("rankingButton", ranking), ("settingsButton", settingsBtn), ("exitButton", exit), ("settings", settings.GetComponent<SettingsMenu>()));

        // Musik Main Menu (GDD 8.2)
        var ga = new GameObject("GameAudio").AddComponent<GameAudio>();
        SetRefs(ga, ("library", AssetDatabase.LoadAssetAtPath<SoundLibrary>(Root + "/Data/SoundLibrary.asset")),
                    ("music", AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Audio/BGM/bgm_main_menu_loop.ogg")));

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        // Build Settings: MainMenu pertama (GDD 3.1), lalu Ruined City.
        const string OpeningScene = Root + "/Scenes/Cutscene_Opening.unity";
        var list = EditorBuildSettings.scenes.Where(s => s.path != MenuScene && s.path != LevelScene && s.path != OpeningScene).ToList();
        list.Insert(0, new EditorBuildSettingsScene(LevelScene, true));
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(OpeningScene) != null) list.Insert(0, new EditorBuildSettingsScene(OpeningScene, true)); // GDD Game Flow: opening sebelum Ruined City
        list.Insert(0, new EditorBuildSettingsScene(MenuScene, true));
        EditorBuildSettings.scenes = list.ToArray();
        log.AppendLine("Scene MainMenu: latar bergeser + kabut, logo, Start Game / Ranking (nonaktif) / Settings / Exit, BGM Main Menu. Build: " + string.Join(", ", EditorBuildSettings.scenes.Select(s => System.IO.Path.GetFileNameWithoutExtension(s.path) + (s.enabled ? "" : " (nonaktif)"))));
    }

    // ---------- Level: Pause + font pixel ----------
    static void BuildLevelUI(GameObject settingsPrefab, StringBuilder log)
    {
        var scene = EditorSceneManager.OpenScene(LevelScene, OpenSceneMode.Single);
        var ui = scene.GetRootGameObjects().First(g => g.name == "UI").transform;
        foreach (var n in new[] { "Pause", "SettingsPanel", "AreaResult" }) { var o = ui.Find(n); if (o != null) Object.DestroyImmediate(o.gameObject); }

        // Font pixel di HUD
        foreach (var t in ui.Find("HUD").GetComponentsInChildren<Text>(true))
        {
            t.font = font; t.fontSize = font.fontSize; t.rectTransform.localScale = Vector3.one;
            var sh = t.GetComponent<Shadow>(); if (sh != null) sh.effectDistance = new Vector2(1, -1);
        }

        // Game Over dengan font pixel dan tombol bergaya
        var go = ui.Find("GameOver/Panel");
        var title = go.Find("Title").GetComponent<Text>();
        title.font = font; title.fontSize = font.fontSize; title.rectTransform.sizeDelta = new Vector2(120, 11); title.rectTransform.localScale = Vector3.one * 4;
        var area = go.Find("AreaName").GetComponent<Text>();
        area.font = font; area.fontSize = font.fontSize; area.rectTransform.sizeDelta = new Vector2(200, 11); area.rectTransform.localScale = Vector3.one * 2; area.color = TextColor;
        var retry = go.Find("RetryButton");
        var rImg = retry.GetComponent<Image>(); rImg.sprite = S("UI_Button"); rImg.type = Image.Type.Sliced; rImg.color = Color.white;
        var rb = retry.GetComponent<Button>(); rb.transition = Selectable.Transition.SpriteSwap;
        rb.spriteState = new SpriteState { highlightedSprite = S("UI_Button_Hover"), selectedSprite = S("UI_Button_Hover"), pressedSprite = S("UI_Button_Pressed"), disabledSprite = S("UI_Button_Disabled") };
        ((RectTransform)retry).sizeDelta = new Vector2(124, 24);
        ((RectTransform)retry).anchoredPosition = new Vector2(-70, -40);
        var rl = retry.GetComponentInChildren<Text>(); rl.font = font; rl.fontSize = font.fontSize; rl.color = TextColor;
        // Tombol Main Menu di Game Over (GDD 6.10)
        var oldMain = go.Find("MainMenuButton"); if (oldMain != null) Object.DestroyImmediate(oldMain.gameObject);
        var goMain = Btn("MainMenuButton", go, new Vector2(0.5f, 0.5f), new Vector2(70, -40), new Vector2(124, 24), "Main Menu");
        Object.DestroyImmediate(goMain.GetComponent<UIButtonSound>()); // GameOverPanel sudah memutar suara klik
        SetRefs(ui.Find("GameOver").GetComponent<GameOverPanel>(), ("mainMenuButton", goMain));

        // Pause (GDD 6.7)
        var pause = Stretch("Pause", ui);
        var dim = Stretch("Panel", pause); var dimImg = dim.gameObject.AddComponent<Image>(); dimImg.color = new Color(0.02f, 0.01f, 0.03f, 0.6f);
        var box = Panel("Kotak", dim, Vector2.zero, new Vector2(200, 152)).transform;
        T("Judul", box, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -18), "PAUSE", 2, TextAnchor.UpperCenter, TextColor, 180);
        var buttons = R("Tombol", box, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -14), new Vector2(140, 90));
        var resume = Btn("Lanjutkan", buttons, new Vector2(0.5f, 1), new Vector2(0, -12), new Vector2(124, 24), "Lanjutkan");
        var setBtn = Btn("Settings", buttons, new Vector2(0.5f, 1), new Vector2(0, -42), new Vector2(124, 24), "Settings");
        var mainBtn = Btn("MainMenu", buttons, new Vector2(0.5f, 1), new Vector2(0, -72), new Vector2(124, 24), "Main Menu");
        var confirm = Stretch("Konfirmasi", dim);
        var cdim = confirm.gameObject.AddComponent<Image>(); cdim.color = new Color(0, 0, 0, 0.5f);
        var cbox = Panel("Kotak", confirm, Vector2.zero, new Vector2(280, 96)).transform;
        T("Pesan", cbox, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -26), "Progres permainan akan hilang. Lanjut?", 1, TextAnchor.UpperCenter, TextColor, 260);
        var yes = Btn("Ya", cbox, new Vector2(0.5f, 0), new Vector2(-56, 22), new Vector2(90, 22), "Ya");
        var no = Btn("Batal", cbox, new Vector2(0.5f, 0), new Vector2(56, 22), new Vector2(90, 22), "Batal");

        var settings = (GameObject)PrefabUtility.InstantiatePrefab(settingsPrefab, ui);
        var pm = pause.gameObject.AddComponent<PauseMenu>();
        SetRefs(pm, ("panel", dim.gameObject), ("buttons", buttons.gameObject), ("resumeButton", resume), ("settingsButton", setBtn),
            ("mainMenuButton", mainBtn), ("confirm", confirm.gameObject), ("confirmYes", yes), ("confirmNo", no), ("settings", settings.GetComponent<SettingsMenu>()));
        // Urutan gambar: HUD < Game Over < Pause < Settings

        // Area Result (GDD 6.9): muncul saat pemain melewati pintu keluar arena.
        var ar = Stretch("AreaResult", ui);
        var arGroup = ar.gameObject.AddComponent<CanvasGroup>();
        var arContent = Stretch("Panel", ar);
        arContent.gameObject.AddComponent<Image>().color = new Color(0.02f, 0.01f, 0.03f, 0.75f);
        var arBox = Panel("Kotak", arContent, Vector2.zero, new Vector2(300, 196)).transform;
        var arTop = new Vector2(0, 1);
        var arTitle = T("Judul", arBox, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -18), "AREA 1 SELESAI", 2, TextAnchor.UpperCenter, TextColor, 280);
        Text Row(string label, float y)
        {
            T("L_" + label, arBox, arTop, new Vector2(0, 0.5f), new Vector2(26, y), label, 1, TextAnchor.MiddleLeft, HeaderColor, 120);
            return T("V_" + label, arBox, arTop, new Vector2(0, 0.5f), new Vector2(150, y), "-", 1, TextAnchor.MiddleLeft, TextColor, 130);
        }
        var vSplit = Row("Waktu area", -56);
        var vTotal = Row("Total sementara", -74);
        var vSecret = Row("Secret Mission", -92);
        var vGo = Row("Game Over", -110);
        var vNote = T("Catatan", arBox, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -130), "", 1, TextAnchor.UpperCenter, DisabledText, 280);
        var arNext = Btn("Lanjut", arBox, new Vector2(0.5f, 0), new Vector2(0, 24), new Vector2(124, 24), "Lanjut");
        var arp = ar.gameObject.AddComponent<AreaResultPanel>();
        SetRefs(arp, ("root", arContent.gameObject), ("group", arGroup), ("areaTitle", arTitle), ("splitText", vSplit), ("totalText", vTotal),
            ("secretText", vSecret), ("gameOverText", vGo), ("noteText", vNote), ("continueButton", arNext));
        var exitDoor = Object.FindAnyObjectByType<LastResistance.Level.AreaExit>();
        if (exitDoor != null) SetRefs(exitDoor, ("timer", Object.FindAnyObjectByType<LastResistance.Meta.AreaTimer>()), ("resultPanel", arp));
        log.AppendLine("Level: Area Result (waktu area, total sementara, Secret Mission, Game Over, Lanjut)" + (exitDoor != null ? " tersambung ke pintu keluar" : " — PINTU KELUAR TIDAK DITEMUKAN"));
        pause.SetAsLastSibling(); settings.transform.SetAsLastSibling();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.AppendLine("Level: Pause (Lanjutkan / Settings / Main Menu + konfirmasi), Settings, font pixel di HUD dan Game Over");
    }

    public static string Run()
    {
        var log = new StringBuilder();
        font = AssetDatabase.LoadAssetAtPath<Font>(Root + "/Art/UI/Fonts/LR_Pixel.fontsettings");
        var settingsPrefab = BuildSettingsPrefab(log);
        BuildLevelUI(settingsPrefab, log);
        BuildMainMenu(settingsPrefab, log);
        AssetDatabase.SaveAssets();
        return log.ToString();
    }
}
