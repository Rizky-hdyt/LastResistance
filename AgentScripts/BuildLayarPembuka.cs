using System.Linq;
using System.Text;
using LastResistance.Core;
using LastResistance.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Layar pembuka dan loading (GDD 6.14, 22 Desember 2026): scene SplashScreen di urutan pertama Build Settings.
// Disalin dari MainMenu agar kamera, langit, dan kota jauh sama persis, lalu isi menu dilepas dan diberi kabut, judul, dan
// bar loading gaya HUD kit (palet BuildMenuKit). Scene MainMenu tidak diubah. Bisa dijalankan ulang.
public static class BuildLayarPembuka
{
    const string Root = "Assets/_Project";
    const string Kit = Root + "/Art/UI/Skin/HudKit/";
    const string ScenePath = Root + "/Scenes/SplashScreen.unity";
    const string DataPath = Root + "/Data/SplashData.asset";

    static Color32 Hex(string h, int a = 255) { ColorUtility.TryParseHtmlString("#" + h, out var c); var c32 = (Color32)c; c32.a = (byte)a; return c32; }
    static readonly Color32 Garis = Hex("0D0916"), Teks = Hex("F4E9D8"), Oranye = Hex("F5B041"), Lembut = Hex("B8A9D9"), Kosong = Hex("2A2140");
    static readonly Vector2 Mid = new Vector2(0.5f, 0.5f);
    static Font font;

    static Sprite S(string n) => AssetDatabase.LoadAssetAtPath<Sprite>(Kit + n + ".png");

    static RectTransform R(string name, Transform parent, Vector2 pos, Vector2 size)
    {
        var rt = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
        rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = Mid; rt.anchoredPosition = pos; rt.sizeDelta = size;
        return rt;
    }

    static RectTransform Stretch(string name, Transform parent)
    {
        var rt = R(name, parent, Vector2.zero, Vector2.zero);
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        return rt;
    }

    static Image I(string name, Transform parent, Vector2 pos, Vector2 size, string sprite, Color32 color)
    {
        var img = R(name, parent, pos, size).gameObject.AddComponent<Image>();
        img.sprite = S(sprite); img.color = color; img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = 100f / 32f; img.raycastTarget = false;
        return img;
    }

    static Text T(string name, Transform parent, Vector2 pos, float width, string text, TextAnchor align, Color32 color, int scale, float shadowPx)
    {
        var rt = R(name, parent, pos, new Vector2(width / scale, 11));
        rt.localScale = Vector3.one * scale;
        var t = rt.gameObject.AddComponent<Text>();
        t.font = font; t.fontSize = font.fontSize; t.text = text; t.alignment = align; t.color = color;
        t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow; t.raycastTarget = false;
        t.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(shadowPx / scale, -shadowPx / scale);
        return t;
    }

    static void Fog(Transform parent, string name, float y, float speed, Color color, int order)
    {
        var sp = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/UI/Prototype/Menu_Fog.png");
        float w = sp.rect.width / sp.pixelsPerUnit;
        var go = new GameObject(name); go.transform.SetParent(parent, false); go.transform.position = new Vector3(0f, y, 0f);
        for (int i = -1; i <= 1; i++)
        {
            var c = new GameObject("Salinan"); c.transform.SetParent(go.transform, false); c.transform.localPosition = new Vector3(i * w, 0f, 0f);
            var sr = c.AddComponent<SpriteRenderer>(); sr.sprite = sp; sr.color = color; sr.sortingOrder = order;
        }
        var so = new SerializedObject(go.AddComponent<AutoScroll>());
        so.FindProperty("speed").floatValue = speed; so.FindProperty("wrapWidth").floatValue = w;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    public static string Run()
    {
        if (EditorApplication.isPlaying) return "Hentikan Play mode dulu";
        for (int i = 0; i < EditorSceneManager.sceneCount; i++)
            if (EditorSceneManager.GetSceneAt(i).isDirty) return "Ada scene yang belum disimpan: " + EditorSceneManager.GetSceneAt(i).path;
        string before = EditorSceneManager.GetActiveScene().path;
        var log = new StringBuilder();

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null) AssetDatabase.CopyAsset(Root + "/Scenes/MainMenu.unity", ScenePath);
        else System.IO.File.Copy(Root + "/Scenes/MainMenu.unity", ScenePath, true); // isi diganti, GUID scene tetap
        AssetDatabase.ImportAsset(ScenePath, ImportAssetOptions.ForceUpdate);
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        font = AssetDatabase.LoadAssetAtPath<Font>(Root + "/Art/UI/Fonts/LR_Pixel.fontsettings");
        var data = AssetDatabase.LoadAssetAtPath<SplashData>(DataPath);
        if (data == null) { data = ScriptableObject.CreateInstance<SplashData>(); AssetDatabase.CreateAsset(data, DataPath); log.AppendLine("Data baru " + DataPath); }

        var roots = scene.GetRootGameObjects();
        GameObject Find(string n) => roots.First(g => g != null && g.name == n);
        Object.DestroyImmediate(Find("GameAudio"));   // musik mulai di Main Menu; SFX tidak ikut dimuat di sini
        Object.DestroyImmediate(Find("EventSystem"));
        var kota = Find("Latar_Kota").transform;
        Object.DestroyImmediate(kota.Find("4_depan_3840x540").gameObject);
        Object.DestroyImmediate(kota.Find("3_level_main_3840x540").gameObject);
        Fog(kota, "Kabut_Belakang", -1.6f, 0.15f, new Color(0.72f, 0.58f, 0.78f, 0.45f), -70);
        Fog(kota, "Kabut_Depan", -3.4f, -0.3f, new Color(0.58f, 0.48f, 0.68f, 0.6f), -60);

        // UI: kanvas ini ikut ke Main Menu selama transisi, jadi digambar di atas kanvas menu.
        var ui = Find("UI");
        Object.DestroyImmediate(ui.GetComponent<MainMenu>());
        ui.name = "UI_Pembuka";
        ui.GetComponent<Canvas>().sortingOrder = 100;
        var area = ui.transform.Find("Area");
        for (int i = area.childCount - 1; i >= 0; i--) Object.DestroyImmediate(area.GetChild(i).gameObject);

        var isi = Stretch("Isi", area);
        var redup = Stretch("Redup", isi).gameObject.AddComponent<Image>();
        redup.color = Hex("0D0916", 105); redup.raycastTarget = false;
        // Geser 4 dan 5 px: jarak kosong 1 px di akhir huruf terakhir ikut diperbesar, jadi teks tampak kurang ke kanan.
        T("Judul_Last", isi, new Vector2(4, 82), 300, "LAST", TextAnchor.MiddleCenter, Oranye, 8, 3f);
        T("Judul_Resistance", isi, new Vector2(5, 24), 400, "RESISTANCE", TextAnchor.MiddleCenter, Teks, 5, 3f);
        I("GarisJudul", isi, new Vector2(0, -8), new Vector2(290, 2), "Kit_Putih", Oranye);

        var panel = I("PanelMuat", isi, new Vector2(0, -92), new Vector2(278, 38), "Kit_Panel", Color.white).transform;
        T("Label", panel, new Vector2(-80, 8), 90, "MEMUAT", TextAnchor.MiddleLeft, Lembut, 1, 1f);
        var persen = T("Persen", panel, new Vector2(105, 8), 40, "0%", TextAnchor.MiddleRight, Oranye, 1, 1f);
        var barRt = R("Bar", panel, new Vector2(-125, -3), new Vector2(250, 8));
        barRt.pivot = new Vector2(0, 1);
        var bar = barRt.gameObject.AddComponent<SegmentBar>();
        var bso = new SerializedObject(bar);
        bso.FindProperty("segment").objectReferenceValue = S("Kit_Putih");
        bso.FindProperty("fullColor").colorValue = (Color)Oranye;
        bso.FindProperty("emptyColor").colorValue = (Color)Kosong;
        bso.FindProperty("maxWidth").intValue = 250; bso.FindProperty("maxPitch").intValue = 9;
        bso.FindProperty("gap").intValue = 2; bso.FindProperty("height").intValue = 8;
        bso.ApplyModifiedPropertiesWithoutUndo();
        var prompt = T("Petunjuk", isi, new Vector2(0, -126), 300, "TEKAN TOMBOL APA SAJA", TextAnchor.MiddleCenter, Teks, 1, 1f);

        var cover = Stretch("Gelap", area).gameObject.AddComponent<Image>();
        cover.color = Garis; cover.raycastTarget = true;

        var so = new SerializedObject(ui.AddComponent<SplashScreen>());
        void Ref(string p, Object v) => so.FindProperty(p).objectReferenceValue = v;
        Ref("data", data); Ref("content", isi.gameObject); Ref("cover", cover); Ref("bar", bar);
        Ref("percentText", persen); Ref("prompt", prompt.gameObject);
        var angin = ui.AddComponent<AudioSource>();
        angin.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Audio/SFX/Cutscene/amb_opening_wind_loop.wav");
        angin.loop = true; angin.playOnAwake = true; angin.volume = 0f; angin.spatialBlend = 0f;
        Ref("ambience", angin);
        so.FindProperty("barSegments").intValue = 28; // 28 ruas x 9 px - 2 = 250 px
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        var list = EditorBuildSettings.scenes.Where(s => s.path != ScenePath).ToList();
        list.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
        EditorBuildSettings.scenes = list.ToArray();
        AssetDatabase.SaveAssets(); // termasuk Build Settings
        log.AppendLine("Build: " + string.Join(", ", list.Select(s => System.IO.Path.GetFileNameWithoutExtension(s.path) + (s.enabled ? "" : " (nonaktif)"))));

        if (!string.IsNullOrEmpty(before) && before != ScenePath) EditorSceneManager.OpenScene(before, OpenSceneMode.Single);
        return log.ToString();
    }
}
