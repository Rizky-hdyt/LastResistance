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
// Disalin dari MainMenu (kamera, langit, kota jauh), lalu isi menu dilepas dan diganti logo, adegan Rex dan zombie, dan bar
// loading (revisi 23 Desember 2026). Gambarnya dibuat lebih dulu oleh: node AgentScripts/pembuka/gambar.js
// Scene MainMenu tidak diubah. Bisa dijalankan ulang.
public static class BuildLayarPembuka
{
    const string Root = "Assets/_Project";
    const string Gambar = Root + "/Art/UI/Pembuka/";
    const string Ronde2 = "/Ronde2/";
    const string ScenePath = Root + "/Scenes/SplashScreen.unity";
    const string DataPath = Root + "/Data/SplashData.asset";

    static Color32 Hex(string h, int a = 255) { ColorUtility.TryParseHtmlString("#" + h, out var c); var c32 = (Color32)c; c32.a = (byte)a; return c32; }
    static readonly Color32 Garis = Hex("0D0916"), Teks = Hex("F4E9D8"), Oranye = Hex("F5B041"), Lembut = Hex("B8A9D9");
    static readonly Vector2 Mid = new Vector2(0.5f, 0.5f);
    const float Jalan = -120f; // permukaan jalan di layar 640 x 360, dari tengah
    static Font font;

    static Sprite S(string n) => AssetDatabase.LoadAssetAtPath<Sprite>(Gambar + n + ".png");

    // Bingkai sheet urut nomor di akhir nama sprite; hanya nomor yang diminta bila ada.
    static Sprite[] Sheet(string path, params int[] pick)
    {
        int No(Sprite s) => int.Parse(s.name.Substring(s.name.LastIndexOf('_') + 1));
        var all = AssetDatabase.LoadAllAssetsAtPath(Root + path + ".png").OfType<Sprite>().OrderBy(No).ToArray();
        if (all.Length == 0) throw new System.Exception("Sheet kosong: " + path);
        return pick.Length == 0 ? all : pick.Select(i => all[i]).ToArray();
    }

    static void Impor()
    {
        foreach (var f in System.IO.Directory.GetFiles(Gambar, "*.png"))
        {
            AssetDatabase.ImportAsset(f, ImportAssetOptions.ForceUpdate);
            var ti = (TextureImporter)AssetImporter.GetAtPath(f);
            var st = new TextureImporterSettings(); ti.ReadTextureSettings(st);
            st.textureType = TextureImporterType.Sprite; st.spriteMode = (int)SpriteImportMode.Single; st.spritePixelsPerUnit = 32;
            st.spriteMeshType = SpriteMeshType.FullRect; st.filterMode = FilterMode.Point; st.mipmapEnabled = false; st.alphaIsTransparency = true;
            ti.SetTextureSettings(st); ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.SaveAndReimport();
        }
    }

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

    // Gambar UI seukuran sprite-nya (1 piksel gambar = 1 piksel game).
    static Image I(string name, Transform parent, Vector2 pos, Sprite sprite, float alpha = 1f)
    {
        if (sprite == null) throw new System.Exception("Sprite tidak ada untuk " + name);
        var img = R(name, parent, pos, sprite.rect.size).gameObject.AddComponent<Image>();
        img.sprite = sprite; img.color = new Color(1f, 1f, 1f, alpha); img.raycastTarget = false;
        return img;
    }

    static Image Tokoh(string name, Transform parent, float x, Sprite sprite)
    {
        var img = I(name, parent, new Vector2(x, Jalan), sprite);
        img.rectTransform.pivot = new Vector2(0.5f, 0f);
        return img;
    }

    static void Set(Object target, params (string name, object value)[] fields)
    {
        var so = new SerializedObject(target);
        foreach (var (name, value) in fields)
        {
            var p = so.FindProperty(name) ?? throw new System.Exception(target.GetType().Name + "." + name + " tidak ada");
            if (value is System.Array arr)
            {
                p.arraySize = arr.Length;
                for (int i = 0; i < arr.Length; i++) { var e = p.GetArrayElementAtIndex(i); if (arr.GetValue(i) is Vector2 v) e.vector2Value = v; else e.objectReferenceValue = (Object)arr.GetValue(i); }
            }
            else if (value is Vector2 v2) p.vector2Value = v2;
            else p.objectReferenceValue = (Object)value;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // Satu kata logo dengan topeng kilau (sprite muka huruf).
    static RectTransform Kata(string name, Transform parent, Vector2 pos, string sprite, out RectTransform kilau)
    {
        var img = I(name, parent, pos, S(sprite));
        var muka = I("Topeng", img.transform, Vector2.zero, S(sprite + "_Muka"));
        muka.gameObject.AddComponent<Mask>().showMaskGraphic = false;
        kilau = I("Kilau", muka.transform, new Vector2(-400, 0), S("Logo_Kilau"), 0.5f).rectTransform;
        return img.rectTransform;
    }

    static Text T(string name, Transform parent, Vector2 pos, float width, string text, TextAnchor align, Color32 color, int scale, float shadowPx)
    {
        var rt = R(name, parent, pos, new Vector2(width / scale, 12)); // tinggi genap: tepat di piksel
        rt.localScale = Vector3.one * scale;
        var t = rt.gameObject.AddComponent<Text>();
        t.font = font; t.fontSize = font.fontSize; t.text = text; t.alignment = align; t.color = color;
        t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow; t.raycastTarget = false;
        t.gameObject.AddComponent<PixelText>(); // huruf tepat di kisi piksel, harus di atas Shadow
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
        Impor();

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null) AssetDatabase.CopyAsset(Root + "/Scenes/MainMenu.unity", ScenePath);
        else System.IO.File.Copy(Root + "/Scenes/MainMenu.unity", ScenePath, true); // isi diganti, GUID scene tetap
        AssetDatabase.ImportAsset(ScenePath, ImportAssetOptions.ForceUpdate);
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        font = AssetDatabase.LoadAssetAtPath<Font>(Root + "/Art/UI/Fonts/LR_Pixel.fontsettings");
        var data = AssetDatabase.LoadAssetAtPath<SplashData>(DataPath);
        if (data == null) { data = ScriptableObject.CreateInstance<SplashData>(); AssetDatabase.CreateAsset(data, DataPath); log.AppendLine("Data baru " + DataPath); }
        // Angka lama diganti usulan 23 Desember 2026 hanya jika belum pernah diubah.
        if (data.minBarTime == 1.5f) data.minBarTime = 3f;
        if (data.autoContinueTime == 3f) data.autoContinueTime = 4f;
        if (data.promptBlinkTime == 1f) data.promptBlinkTime = 1.2f;
        EditorUtility.SetDirty(data);

        var roots = scene.GetRootGameObjects();
        GameObject Find(string n) => roots.First(g => g != null && g.name == n);
        Object.DestroyImmediate(Find("GameAudio"));   // musik mulai di Main Menu; SFX tidak ikut dimuat di sini
        Object.DestroyImmediate(Find("EventSystem"));
        var kota = Find("Latar_Kota").transform;
        Object.DestroyImmediate(kota.Find("4_depan_3840x540").gameObject);
        Object.DestroyImmediate(kota.Find("3_level_main_3840x540").gameObject);
        // Bidikan: matahari di kanan tengah, jembatan membingkainya, atap kota di bawah logo.
        scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).First(t => t.name == "BG_Langit").localPosition = new Vector3(-20f, 9.0625f, 20f);
        kota.Find("1_kota_jauh_1920x540_tileable").position = new Vector3(-20.3125f, 8.28125f, 0f);
        kota.Find("2_kota_tengah_1920x540_tileable").position = new Vector3(-48.4375f, 10.3125f, 0f);
        Fog(kota, "Kabut", -5.2f, 0.2f, new Color(0.86f, 0.62f, 0.66f, 0.35f), -85);

        // UI: kanvas ini ikut ke Main Menu selama transisi, jadi digambar di atas kanvas menu.
        var ui = Find("UI");
        Object.DestroyImmediate(ui.GetComponent<MainMenu>());
        ui.name = "UI_Pembuka";
        ui.GetComponent<Canvas>().sortingOrder = 100;
        var area = ui.transform.Find("Area");
        for (int i = area.childCount - 1; i >= 0; i--) Object.DestroyImmediate(area.GetChild(i).gameObject);

        var isi = Stretch("Isi", area);
        isi.gameObject.AddComponent<RectMask2D>(); // tokoh yang masih di luar layar tidak tampil di bilah hitam

        // Adegan: jalan, api, zombie, peluru, Rex
        var depan = I("Latar_Depan", isi, new Vector2(0, -95), S("Latar_Depan"));
        const string Hidup = "/Art/Environment/Maps/Kota/ObjekHidup/Level/";
        Sprite Satu(string p) => AssetDatabase.LoadAssetAtPath<Sprite>(Root + p + ".png");
        I("Cahaya_Api", isi, new Vector2(169, -82), Satu(Hidup + "cahaya_api_tong_00"));
        var api = Enumerable.Range(0, 8).Select(i => Satu(Hidup + "api_tong_0" + i)).ToArray();
        var apiImg = I("Api", isi, new Vector2(169, -69), api[0]);
        const string Z = "/Art/Enemies/Zombies" + Ronde2, X = "/Art/Characters/Rex" + Ronde2;
        var jalan = Sheet(Z + "zombie_jalan_96x96_8frame"); var lari = Sheet(X + "rex_lari_96x96_8frame");
        var jalur = new[] { new Vector2(-440, -72), new Vector2(-500, -130), new Vector2(-545, -186), new Vector2(-605, -240) };
        var zombie = jalur.Select((p, i) => Tokoh("Zombie_" + (i + 1), isi, p.x, jalan[0])).ToArray();
        var peluru = R("Peluru", isi, new Vector2(0, Jalan), new Vector2(18, 1)).gameObject.AddComponent<Image>();
        peluru.color = Hex("FFE9A0"); peluru.raycastTarget = false; peluru.enabled = false;
        var rex = Tokoh("Rex", isi, -360, lari[0]);
        var bara = Stretch("Bara_Api", isi).gameObject.AddComponent<UiEmbers>(); bara.raycastTarget = false;

        // Logo
        var logo = R("Logo", isi, Vector2.zero, new Vector2(344, 120));
        var sinar = I("Sinar", isi, new Vector2(0, 80), S("Logo_Sinar"), 0.5f).gameObject.AddComponent<CanvasGroup>();
        sinar.transform.SetSiblingIndex(0); // di belakang jalan dan tokoh
        var last = Kata("Kata_Last", logo, new Vector2(0, 120), "Logo_Last", out var kilau1);
        var resistance = Kata("Kata_Resistance", logo, new Vector2(0, 65), "Logo_Resistance", out var kilau2);
        var splashLogo = logo.gameObject.AddComponent<SplashLogo>();
        Set(splashLogo, ("data", data), ("words", new Object[] { last, resistance }), ("glints", new Object[] { kilau1, kilau2 }), ("glow", sinar));

        // Bar: batang mulus, isi dipotong jendela RectMask2D
        var bingkai = I("Bar", isi, new Vector2(0, -145), S("Bar_Bingkai"));
        var isiSprite = S("Bar_Isi"); float lebar = isiSprite.rect.width, tinggi = isiSprite.rect.height;
        RectTransform Kiri(RectTransform rt, float x) { rt.anchorMin = rt.anchorMax = new Vector2(0f, 0.5f); rt.pivot = new Vector2(0f, 0.5f); rt.anchoredPosition = new Vector2(x, 0f); return rt; }
        var jendela = Kiri(R("Jendela", bingkai.transform, Vector2.zero, new Vector2(lebar, tinggi)), 4);
        jendela.gameObject.AddComponent<RectMask2D>();
        Kiri(I("Isi", jendela, Vector2.zero, isiSprite).rectTransform, 0);
        var kilauBar = Kiri(I("Kilau", jendela, Vector2.zero, S("Bar_Kilau")).rectTransform, -36);
        var ujung = Kiri(I("Ujung", bingkai.transform, Vector2.zero, S("Bar_Ujung")).rectTransform, 4); ujung.pivot = Mid;
        var bar = bingkai.gameObject.AddComponent<SplashBar>();
        Set(bar, ("data", data), ("window", jendela), ("tip", ujung.gameObject.AddComponent<CanvasGroup>()), ("glint", kilauBar));

        var memuat = Stretch("Tulisan_Memuat", isi);
        T("Label", memuat, new Vector2(-168, -163), 100, "MEMUAT", TextAnchor.MiddleLeft, Lembut, 1, 1f);
        var persen = T("Persen", memuat, new Vector2(198, -163), 40, "0%", TextAnchor.MiddleRight, Oranye, 1, 1f);
        var prompt = T("Petunjuk", isi, new Vector2(0, -163), 300, "TEKAN TOMBOL APA SAJA", TextAnchor.MiddleCenter, Teks, 1, 1f).gameObject.AddComponent<CanvasGroup>();

        var pistol = ui.AddComponent<AudioSource>(); pistol.playOnAwake = false; pistol.spatialBlend = 0f;
        var stage = isi.gameObject.AddComponent<SplashStage>();
        Set(stage, ("data", data), ("rex", rex), ("rexRun", lari), ("rexIdle", Sheet(X + "rex_diam_96x96_4frame")), ("rexShot", Sheet(X + "rex_tembak_96x96_4frame")),
            ("gun", pistol), ("gunClips", Enumerable.Range(1, 3).Select(i => (Object)AssetDatabase.LoadAssetAtPath<AudioClip>(Root + $"/Audio/SFX/sfx_rifle_fire_0{i}.wav")).ToArray()), ("tracer", peluru),
            ("zombies", zombie), ("zombiePaths", jalur), ("zombieWalk", jalan), ("zombieDie", Sheet(Z + "zombie_kena_mati_96x96_8frame")), ("fire", apiImg), ("fireFrames", api));

        var cover = Stretch("Gelap", area).gameObject.AddComponent<Image>();
        cover.color = Garis; cover.raycastTarget = true;

        var angin = ui.AddComponent<AudioSource>();
        angin.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Audio/SFX/Cutscene/amb_opening_wind_loop.wav");
        angin.loop = true; angin.playOnAwake = true; angin.volume = 0f; angin.spatialBlend = 0f;
        Set(ui.AddComponent<SplashScreen>(), ("data", data), ("content", isi.gameObject), ("cover", cover), ("logo", splashLogo), ("stage", stage), ("bar", bar),
            ("loadingText", memuat.gameObject), ("percentText", persen), ("prompt", prompt), ("ambience", angin));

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
