using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Core;
using LastResistance.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Cutscene ending (GDD Story Synopsis, 5 panel, usulan) dan layar Ending (GDD 6.11). Cutscene disalin dari
// Cutscene_Opening dan memakai ulang gambarnya: inti CORE (panel 1), jalan kota (panel 4), kamp (panel 2, tanpa mutan).
// Panel "The Commander berlutut" memakai gambar inti CORE sampai sprite boss final dipilih. Layar Ending disalin dari latar
// Main Menu. Aset dimuat sesudah scene dibuka (OpenScene membuang aset yang tidak dipakai).
// DIGANTIKAN 23 Desember 2026: tampilan layar ini sekarang ditata AgentScripts/RapikanUI.cs. Skrip ini menimpa tampilan baru;
// bila terpaksa dijalankan, jalankan RapikanUI "semua" sesudahnya.
public static class BuildEnding
{
    const string Root = "Assets/_Project";
    const string Scenes = Root + "/Scenes/";

    static void SetPanel(SerializedProperty p, GameObject root, string[] lines, bool flash, float pan, float zoom)
    {
        p.FindPropertyRelative("root").objectReferenceValue = root;
        var l = p.FindPropertyRelative("lines"); l.arraySize = lines.Length;
        for (int i = 0; i < lines.Length; i++) l.GetArrayElementAtIndex(i).stringValue = lines[i];
        p.FindPropertyRelative("voice").arraySize = 0;
        p.FindPropertyRelative("flash").boolValue = flash;
        p.FindPropertyRelative("pan").floatValue = pan;
        p.FindPropertyRelative("zoomEnd").floatValue = zoom;
        p.FindPropertyRelative("stingers").arraySize = 0;
        p.FindPropertyRelative("stingerTimes").arraySize = 0;
    }

    static GameObject Clone(GameObject src, float x, string name, Color tint)
    {
        var c = Object.Instantiate(src, src.transform.parent);
        c.name = name;
        c.transform.position = new Vector3(x, src.transform.position.y, src.transform.position.z);
        foreach (var sr in c.GetComponentsInChildren<SpriteRenderer>(true)) sr.color = sr.color * tint;
        return c;
    }

    static void BuildCutscene(StringBuilder log)
    {
        string path = Scenes + "Cutscene_Ending.unity";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CopyAsset(Scenes + "Cutscene_Opening.unity", path);
        var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        var cp = Object.FindAnyObjectByType<CutscenePlayer>();
        var all = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToList();
        GameObject P(string n) => all.First(t => t.name == n).gameObject;
        var p1 = P("Panel_1"); var p2 = P("Panel_2"); var p3 = P("Panel_3"); var p4 = P("Panel_4");

        // Panel ending (teks dari GDD Story Synopsis, cutscene ending usulan).
        var e1 = Clone(p1, 240f, "PanelEnd_1_Commander", new Color(1f, 0.75f, 0.7f));
        var e3 = Clone(p4, 300f, "PanelEnd_3_Runtuh", new Color(0.75f, 0.5f, 0.45f));
        var e4 = p4; e4.name = "PanelEnd_4_Fajar";
        foreach (var sr in e4.GetComponentsInChildren<SpriteRenderer>(true)) sr.color = sr.color * new Color(1f, 0.85f, 0.7f);
        var e5 = p2; e5.name = "PanelEnd_5_Kamp";
        foreach (var t in e5.GetComponentsInChildren<Transform>(true).Where(t => t.name.Contains("Mutant")).ToList()) t.gameObject.SetActive(false);
        p1.name = "PanelEnd_2_CoreHancur";
        Object.DestroyImmediate(p3);

        var so = new SerializedObject(cp);
        var panels = so.FindProperty("panels");
        panels.arraySize = 5;
        SetPanel(panels.GetArrayElementAtIndex(0), e1, new[] { "The Commander jatuh berlutut.", "Zirahnya memercikkan api." }, false, 2f, 5.2f);
        SetPanel(panels.GetArrayElementAtIndex(1), p1, new[] { "Inti CORE SYSTEM dihancurkan.", "Cahaya birunya padam." }, true, 1.6f, 4.9f);
        SetPanel(panels.GetArrayElementAtIndex(2), e3, new[] { "Fasilitas runtuh.", "Penyintas berlari keluar sebelum semuanya ambruk." }, false, 4.5f, 5.3f);
        SetPanel(panels.GetArrayElementAtIndex(3), e4, new[] { "Fajar di atas reruntuhan kota.", "\"Kamp, ini aku. CORE sudah hancur.\"" }, false, 3f, 5.3f);
        SetPanel(panels.GetArrayElementAtIndex(4), e5, new[] { "Tanpa pemimpinnya, Dominion tercerai-berai.", "Para penyintas mulai membangun kembali kamp mereka." }, false, 2.6f, 5.35f);
        so.FindProperty("nextScene").stringValue = "Ending";
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.AppendLine("Cutscene_Ending: 5 panel (inti CORE ×2, runtuh, fajar, kamp), lanjut ke Ending");
    }

    static void BuildEndingScreen(StringBuilder log)
    {
        string path = Scenes + "Ending.unity";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CopyAsset(Scenes + "MainMenu.unity", path);
        var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        var mm = Object.FindAnyObjectByType<MainMenu>();
        var area = mm.transform.Find("Area");
        var font = area.GetComponentsInChildren<Text>(true).First().font;
        foreach (var n in new[] { "Tombol", "Logo" }) { var t = area.Find(n); if (t != null) Object.DestroyImmediate(t.gameObject); }
        foreach (Transform t in area.Cast<Transform>().ToList()) if (t.GetComponent<SettingsMenu>() != null) Object.DestroyImmediate(t.gameObject);
        var canvas = mm.gameObject; Object.DestroyImmediate(mm);
        Sprite Skin(string n) => AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/UI/Skin/" + n + ".png");
        var textColor = new Color(0.93f, 0.87f, 0.76f); var header = new Color(0.95f, 0.55f, 0.2f);

        RectTransform Rect(string name, Transform parent, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform)); go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform; rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f); rt.anchoredPosition = pos; rt.sizeDelta = size; return rt;
        }
        Text Txt(string name, Transform parent, Vector2 pos, float width, string text, TextAnchor align, Color color, int scale = 1)
        {
            var t = Rect(name, parent, pos, new Vector2(width / scale, 11)).gameObject.AddComponent<Text>();
            t.rectTransform.localScale = Vector3.one * scale;
            t.font = font; t.fontSize = font.fontSize; t.text = text; t.color = color; t.alignment = align;
            t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow; t.raycastTarget = false;
            return t;
        }
        Image Pic(string name, Transform parent, Vector2 pos, Vector2 size, Sprite s, Image.Type type)
        {
            var img = Rect(name, parent, pos, size).gameObject.AddComponent<Image>();
            img.sprite = s; img.type = type; img.pixelsPerUnitMultiplier = 100f / 32f; img.raycastTarget = false; return img;
        }
        Button Btn(string name, Transform parent, Vector2 pos, Vector2 size, string label)
        {
            var img = Pic(name, parent, pos, size, Skin("UI_Button"), Image.Type.Sliced); img.raycastTarget = true;
            var b = img.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.SpriteSwap;
            b.spriteState = new SpriteState { highlightedSprite = Skin("UI_Button_Hover"), selectedSprite = Skin("UI_Button_Hover"), pressedSprite = Skin("UI_Button_Pressed"), disabledSprite = Skin("UI_Button_Disabled") };
            b.targetGraphic = img;
            Txt("Label", img.transform, new Vector2(0, -1), size.x, label, TextAnchor.MiddleCenter, textColor);
            img.gameObject.AddComponent<UIButtonSound>();
            return b;
        }

        Txt("Judul", area, new Vector2(0, 140), 320, "CORE SYSTEM HANCUR", TextAnchor.MiddleCenter, header, 2);
        var backing = Rect("LatarHasil", area, new Vector2(0, 10), new Vector2(352, 162)).gameObject.AddComponent<Image>();
        backing.color = new Color(0.07f, 0.06f, 0.07f, 0.92f); backing.raycastTarget = false;
        var panel = Pic("Hasil", area, new Vector2(0, 10), new Vector2(360, 170), Skin("UI_Panel"), Image.Type.Tiled);
        Txt("L_Total", panel.transform, new Vector2(-80, 52), 160, "Waktu total", TextAnchor.MiddleLeft, header);
        var total = Txt("V_Total", panel.transform, new Vector2(80, 52), 160, "", TextAnchor.MiddleRight, textColor);
        var names = new Text[4]; var times = new Text[4];
        for (int i = 0; i < 4; i++)
        {
            float y = 22 - i * 18;
            names[i] = Txt($"Area_{i + 1}", panel.transform, new Vector2(-80, y), 160, "", TextAnchor.MiddleLeft, textColor);
            times[i] = Txt($"Waktu_{i + 1}", panel.transform, new Vector2(80, y), 160, "", TextAnchor.MiddleRight, textColor);
        }
        var ranking = Btn("LihatRanking", area, new Vector2(-70, -110), new Vector2(120, 24), "Lihat Ranking");
        var menu = Btn("MainMenu", area, new Vector2(70, -110), new Vector2(120, 24), "Main Menu");
        var em = canvas.AddComponent<EndingMenu>();
        var so = new SerializedObject(em);
        so.FindProperty("totalText").objectReferenceValue = total;
        var an = so.FindProperty("areaNames"); an.arraySize = 4; var at = so.FindProperty("areaTimes"); at.arraySize = 4;
        for (int i = 0; i < 4; i++) { an.GetArrayElementAtIndex(i).objectReferenceValue = names[i]; at.GetArrayElementAtIndex(i).objectReferenceValue = times[i]; }
        so.FindProperty("rankingButton").objectReferenceValue = ranking; so.FindProperty("menuButton").objectReferenceValue = menu;
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.AppendLine("Ending: waktu total + 4 area, Lihat Ranking, Main Menu");
    }

    public static string Run()
    {
        var log = new StringBuilder();
        BuildCutscene(log);
        BuildEndingScreen(log);
        var list = EditorBuildSettings.scenes.Where(s => !s.path.EndsWith("Cutscene_Ending.unity") && !s.path.EndsWith("/Ending.unity")).ToList();
        int iF = list.FindIndex(s => s.path.EndsWith("Final_CoreFacility.unity"));
        list.Insert(iF + 1, new EditorBuildSettingsScene(Scenes + "Ending.unity", true));
        list.Insert(iF + 1, new EditorBuildSettingsScene(Scenes + "Cutscene_Ending.unity", true));
        EditorBuildSettings.scenes = list.ToArray();
        log.AppendLine("Build: " + string.Join(", ", EditorBuildSettings.scenes.Select(s => Path.GetFileNameWithoutExtension(s.path))));
        return log.ToString();
    }
}
