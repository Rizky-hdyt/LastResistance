using System.Linq;
using System.Text;
using LastResistance.Combat;
using LastResistance.Health;
using LastResistance.Lives;
using LastResistance.Meta;
using LastResistance.UI;
using LastResistance.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// M7 – HUD dasar (GDD 6.5): bar HP, ikon nyawa, senjata aktif, amunisi "isi / cadangan", timer area. Mengganti TempStatus.
public static class BuildM7
{
    const string Root = "Assets/_Project";
    const string ScenePath = Root + "/Scenes/Level1_RuinedCity.unity";
    const string UiP = Root + "/Art/UI/Prototype/";
    static readonly Color PanelColor = new Color(0.05f, 0.04f, 0.06f, 0.55f); // gelap semi-transparan (GDD 7.5)

    static void SetRefs(Object target, params (string prop, Object value)[] refs)
    {
        var so = new SerializedObject(target);
        foreach (var (prop, value) in refs) so.FindProperty(prop).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static RectTransform Rect(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = anchor; rt.pivot = pivot; rt.anchoredPosition = pos; rt.sizeDelta = size;
        return rt;
    }

    static Image Img(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, Sprite sprite, Color color)
    {
        var img = Rect(name, parent, anchor, pivot, pos, size).gameObject.AddComponent<Image>();
        img.sprite = sprite; img.color = color; img.raycastTarget = false;
        return img;
    }

    static Text Txt(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, string text, int fontSize, TextAnchor align)
    {
        var t = Rect(name, parent, anchor, pivot, pos, size).gameObject.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.text = text; t.fontSize = fontSize; t.alignment = align; t.color = Color.white; t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
        t.gameObject.AddComponent<Shadow>().effectColor = new Color(0f, 0f, 0f, 0.85f);
        return t;
    }

    public static string Run()
    {
        var log = new StringBuilder();
        Sprite S(string n) => AssetDatabase.LoadAssetAtPath<Sprite>(UiP + n + ".png");
        var square = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/_Placeholder/Square32.png");

        // Ikon senjata di data
        var machete = AssetDatabase.LoadAssetAtPath<MeleeData>(Root + "/Data/Melee_Machete.asset");
        machete.icon = S("Icon_Machete"); EditorUtility.SetDirty(machete);
        var pistol = AssetDatabase.LoadAssetAtPath<RangedWeaponData>(Root + "/Data/Weapon_Pistol_Common.asset");
        pistol.icon = S("Icon_Pistol"); EditorUtility.SetDirty(pistol);

        // Bar reload di atas karakter
        var pr = PrefabUtility.LoadPrefabContents(Root + "/Prefabs/Player_Rex.prefab");
        var oldBar = pr.transform.Find("ReloadBar");
        if (oldBar != null) Object.DestroyImmediate(oldBar.gameObject);
        var bar = new GameObject("ReloadBar") { layer = pr.layer };
        bar.transform.SetParent(pr.transform, false);
        bar.transform.localPosition = new Vector3(0f, 1.35f, 0f);
        var bgGo = new GameObject("BG") { layer = pr.layer }; // latar dipisah agar skalanya tidak memengaruhi Fill
        bgGo.transform.SetParent(bar.transform, false);
        bgGo.transform.localScale = new Vector3(1.06f, 0.18f, 1f);
        var bg = bgGo.AddComponent<SpriteRenderer>();
        bg.sprite = square; bg.color = new Color(0.08f, 0.07f, 0.09f, 0.85f); bg.sortingOrder = 20;
        var fill = new GameObject("Fill") { layer = pr.layer };
        fill.transform.SetParent(bar.transform, false);
        var fsr = fill.AddComponent<SpriteRenderer>();
        fsr.sprite = square; fsr.color = new Color(1f, 0.82f, 0.3f); fsr.sortingOrder = 21;
        fill.transform.localScale = new Vector3(1f, 0.1f, 1f);
        var rb = bar.AddComponent<ReloadBar>();
        SetRefs(rb, ("gun", pr.GetComponent<PlayerGun>()), ("background", bg), ("fill", fill.transform));
        PrefabUtility.SaveAsPrefabAsset(pr, Root + "/Prefabs/Player_Rex.prefab");
        PrefabUtility.UnloadPrefabContents(pr);
        log.AppendLine("Player_Rex: ReloadBar di atas kepala");

        // Scene
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var player = scene.GetRootGameObjects().First(g => g.name == "Player_Rex");
        foreach (var g in scene.GetRootGameObjects().Where(g => g.name == "AreaTimer")) Object.DestroyImmediate(g);
        var timer = new GameObject("AreaTimer").AddComponent<AreaTimer>();

        var ui = scene.GetRootGameObjects().First(g => g.name == "UI").transform;
        var temp = ui.Find("TempStatus");
        if (temp != null) Object.DestroyImmediate(temp.gameObject);
        var oldHud = ui.Find("HUD");
        if (oldHud != null) Object.DestroyImmediate(oldHud.gameObject);

        var hudRt = Rect("HUD", ui, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
        hudRt.anchorMin = Vector2.zero; hudRt.anchorMax = Vector2.one; hudRt.sizeDelta = Vector2.zero;
        hudRt.SetAsFirstSibling(); // Game Over tampil di atas HUD

        // Kiri atas: bar HP + angka, ikon nyawa
        var tl = Img("KiriAtas", hudRt, new Vector2(0, 1), new Vector2(0, 1), new Vector2(8, -8), new Vector2(124, 46), null, PanelColor).transform;
        Img("HP_Frame", tl, new Vector2(0, 1), new Vector2(0, 1), new Vector2(5, -5), new Vector2(83, 20), S("Bar_Frame"), Color.white);
        var hpFill = Img("HP_Fill", tl, new Vector2(0, 1), new Vector2(0, 1), new Vector2(9, -9), new Vector2(75, 12), square, new Color(0.36f, 0.72f, 0.24f));
        hpFill.type = Image.Type.Filled; hpFill.fillMethod = Image.FillMethod.Horizontal; hpFill.fillOrigin = (int)Image.OriginHorizontal.Left;
        var hpText = Txt("HP_Text", tl, new Vector2(0, 1), new Vector2(0, 1), new Vector2(92, -5), new Vector2(30, 20), "150", 13, TextAnchor.MiddleLeft);
        var lifeIcons = new Image[3];
        for (int i = 0; i < 3; i++)
            lifeIcons[i] = Img($"Nyawa_{i + 1}", tl, new Vector2(0, 1), new Vector2(0, 1), new Vector2(6 + i * 19, -27), new Vector2(16, 15), S("Icon_Life"), Color.white);

        // Kanan atas: timer area
        var tr = Img("KananAtas", hudRt, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-8, -8), new Vector2(86, 24), null, PanelColor).transform;
        var timerText = Txt("Timer", tr, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(86, 24), "00:00.00", 15, TextAnchor.MiddleCenter);

        // Kiri bawah: ikon senjata aktif + amunisi
        var bl = Img("KiriBawah", hudRt, new Vector2(0, 0), new Vector2(0, 0), new Vector2(8, 8), new Vector2(112, 42), null, PanelColor).transform;
        var weaponIcon = Img("IkonSenjata", bl, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(6, 0), new Vector2(32, 32), S("Icon_Machete"), Color.white);
        weaponIcon.preserveAspect = true;
        var ammoText = Txt("Amunisi", bl, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(46, 0), new Vector2(62, 30), "", 15, TextAnchor.MiddleLeft);

        var hud = hudRt.gameObject.AddComponent<HUD>();
        var so = new SerializedObject(hud);
        so.FindProperty("health").objectReferenceValue = player.GetComponent<PlayerHealth>();
        so.FindProperty("lives").objectReferenceValue = Object.FindAnyObjectByType<LivesManager>();
        so.FindProperty("weapons").objectReferenceValue = player.GetComponent<PlayerWeapons>();
        so.FindProperty("timer").objectReferenceValue = timer;
        so.FindProperty("hpFill").objectReferenceValue = hpFill;
        so.FindProperty("hpText").objectReferenceValue = hpText;
        var arr = so.FindProperty("lifeIcons");
        arr.arraySize = 3;
        for (int i = 0; i < 3; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = lifeIcons[i];
        so.FindProperty("weaponIcon").objectReferenceValue = weaponIcon;
        so.FindProperty("ammoText").objectReferenceValue = ammoText;
        so.FindProperty("timerText").objectReferenceValue = timerText;
        so.ApplyModifiedPropertiesWithoutUndo();

        // UI mengikuti area dan skala Pixel Perfect Camera (HUD tidak jatuh ke bilah hitam).
        var ppcCanvas = ui.GetComponent<PixelPerfectCanvas>();
        if (ppcCanvas == null) ppcCanvas = ui.gameObject.AddComponent<PixelPerfectCanvas>();
        var pso = new SerializedObject(ppcCanvas);
        var fit = pso.FindProperty("fitToGameArea");
        fit.arraySize = 1;
        fit.GetArrayElementAtIndex(0).objectReferenceValue = hudRt;
        pso.ApplyModifiedPropertiesWithoutUndo();
        var scaler = ui.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        log.AppendLine("HUD: kiri atas (bar HP, angka, 3 ikon nyawa), kanan atas (timer area), kiri bawah (ikon senjata, amunisi). TempStatus dihapus dari scene.");
        return log.ToString();
    }
}
