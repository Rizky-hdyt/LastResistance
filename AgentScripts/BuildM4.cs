using System.Linq;
using System.Text;
using LastResistance.Core;
using LastResistance.Health;
using LastResistance.Level;
using LastResistance.Lives;
using LastResistance.Player;
using LastResistance.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// M4 – HP, nyawa, respawn, Game Over (GDD A.4, A.8) + latar parallax (permintaan 26 Nov 2026).
public static class BuildM4
{
    const string Root = "Assets/_Project";
    const string ScenePath = Root + "/Scenes/Level1_RuinedCity.unity";
    const string P32 = Root + "/Art/Environment/RuinedCity/Prototype32/";
    const string ObjP32 = Root + "/Art/Objects/Prototype32/";

    // Latar parallax (USULAN): faktor gerak dan peredupan per lapisan (GDD 7.1: latar lebih redup).
    static readonly (int layer, float factor, float tint, int order)[] Parallax =
    {
        (1, 0.9f, 1.0f, -30),   // langit dan kota jauh
        (2, 0.7f, 0.85f, -20),  // gedung runtuh
        (3, 0.5f, 0.75f, -10),  // tiang listrik dan pagar (paling dekat)
    };
    const float BgWidth = 52.25f;   // 1672 px / 32
    const float BgBottomY = -0.5f;  // sedikit di bawah permukaan tanah

    static T Get<T>(GameObject go) where T : Component
    {
        var c = go.GetComponent<T>();
        return c != null ? c : go.AddComponent<T>();
    }

    static void SetRefs(Object target, params (string prop, Object value)[] refs)
    {
        var so = new SerializedObject(target);
        foreach (var (prop, value) in refs) so.FindProperty(prop).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    public static string Run()
    {
        var log = new StringBuilder();

        // ---------- Data ----------
        var playerData = AssetDatabase.LoadAssetAtPath<PlayerData>(Root + "/Data/PlayerData.asset");
        playerData.knockbackDuration = 0.15f;   // usulan
        playerData.hitFlashInterval = 0.1f;     // usulan
        EditorUtility.SetDirty(playerData);
        var rex = AssetDatabase.LoadAssetAtPath<CharacterData>(Root + "/Data/Character_Rex.asset");

        string areaPath = Root + "/Data/Area_RuinedCity.asset";
        var area = AssetDatabase.LoadAssetAtPath<AreaData>(areaPath);
        if (area == null) { area = ScriptableObject.CreateInstance<AreaData>(); AssetDatabase.CreateAsset(area, areaPath); }
        area.areaName = "Ruined City";
        area.areaNumber = 1;
        area.touchDamage = 8 + 3 * 1;   // GDD C.4 → 11
        area.enemyBaseHP = 20 + 10 * 1; // GDD C.4 → 30
        EditorUtility.SetDirty(area);
        log.AppendLine($"Area_RuinedCity: damage sentuhan {area.touchDamage}, HP dasar musuh {area.enemyBaseHP}");

        // ---------- Prefab ----------
        var pr = PrefabUtility.LoadPrefabContents(Root + "/Prefabs/Player_Rex.prefab");
        // Rigidbody yang "tidur" saat diam tidak menerima OnTriggerStay → berdiri di duri tidak memberi damage lagi.
        pr.GetComponent<Rigidbody2D>().sleepMode = RigidbodySleepMode2D.NeverSleep;
        var health = Get<PlayerHealth>(pr);
        SetRefs(health, ("character", rex), ("data", playerData), ("movement", pr.GetComponent<PlayerMovement>()));
        var flash = Get<DamageFlash>(pr);
        SetRefs(flash, ("health", health), ("data", playerData), ("target", pr.transform.Find("Visual").GetComponent<SpriteRenderer>()));
        PrefabUtility.SaveAsPrefabAsset(pr, Root + "/Prefabs/Player_Rex.prefab");
        PrefabUtility.UnloadPrefabContents(pr);

        var sp = PrefabUtility.LoadPrefabContents(Root + "/Prefabs/Level/Spike.prefab");
        Get<Hazard>(sp);
        PrefabUtility.SaveAsPrefabAsset(sp, Root + "/Prefabs/Level/Spike.prefab");
        PrefabUtility.UnloadPrefabContents(sp);

        var cp = PrefabUtility.LoadPrefabContents(Root + "/Prefabs/Level/Checkpoint.prefab");
        var barrierT = cp.transform.Find("OneWayBarrier");
        var barrier = barrierT != null ? barrierT.gameObject : new GameObject("OneWayBarrier");
        barrier.transform.SetParent(cp.transform, false);
        barrier.transform.localPosition = new Vector3(-1.75f, 0f, 0f); // di kiri pita pemicu (lebar 1) + setengah badan
        var bc = Get<BoxCollider2D>(barrier);
        bc.size = new Vector2(0.5f, 14f); bc.offset = new Vector2(0f, 7f);
        var cpc = Get<Checkpoint>(cp);
        SetRefs(cpc, ("beacon", cp.GetComponent<SpriteRenderer>()),
            ("offSprite", AssetDatabase.LoadAssetAtPath<Sprite>(ObjP32 + "Checkpoint_Off.png")),
            ("onSprite", AssetDatabase.LoadAssetAtPath<Sprite>(ObjP32 + "Checkpoint_On.png")),
            ("oneWayBarrier", bc));
        PrefabUtility.SaveAsPrefabAsset(cp, Root + "/Prefabs/Level/Checkpoint.prefab");
        PrefabUtility.UnloadPrefabContents(cp);
        log.AppendLine("Prefab: Player_Rex (+PlayerHealth, DamageFlash), Spike (+Hazard), Checkpoint (+Checkpoint, dinding satu arah)");

        // ---------- Scene ----------
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        foreach (var go in scene.GetRootGameObjects().Where(g => new[] { "AreaContext", "LivesManager", "UI", "EventSystem", "Background", "PitZone_Bawah" }.Contains(g.name)))
            Object.DestroyImmediate(go);

        var player = scene.GetRootGameObjects().First(g => g.name == "Player_Rex");
        var spawn = scene.GetRootGameObjects().First(g => g.name == "PlayerSpawn").transform;

        var ctx = new GameObject("AreaContext").AddComponent<AreaContext>();
        SetRefs(ctx, ("data", area));

        var lives = new GameObject("LivesManager").AddComponent<LivesManager>();
        SetRefs(lives, ("data", playerData), ("playerHealth", player.GetComponent<PlayerHealth>()),
            ("playerMovement", player.GetComponent<PlayerMovement>()), ("areaStart", spawn));

        var pitS1 = GameObject.Find("Level/S1_RintanganPertama/PitZone_S1");
        Get<PitZone>(pitS1);
        var pitAll = new GameObject("PitZone_Bawah");   // pengaman di bawah seluruh level
        pitAll.transform.position = new Vector3(45f, -10f, 0f);
        var pac = pitAll.AddComponent<BoxCollider2D>(); pac.isTrigger = true; pac.size = new Vector2(100f, 2f);
        pitAll.AddComponent<PitZone>();
        log.AppendLine("Scene: AreaContext, LivesManager, PitZone di lubang S1 dan di bawah level");

        BuildUI(player, lives, log);
        BuildBackground(log);

        // Kamera mulai di posisi yang sudah dibatasi (x minimal = tepi kiri + setengah lebar layar).
        var camGo = scene.GetRootGameObjects().First(g => g.GetComponent<Camera>() != null);
        camGo.transform.position = new Vector3(9f, 1f, -10f);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        return log.ToString();
    }

    static Text MakeText(Transform parent, string name, string text, int size, TextAnchor anchor, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var t = go.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.text = text; t.fontSize = size; t.alignment = anchor; t.color = color;
        t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
        go.AddComponent<Shadow>().effectColor = new Color(0f, 0f, 0f, 0.8f);
        return t;
    }

    static void Rect(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = anchorMin; rt.anchorMax = anchorMax; rt.pivot = (anchorMin + anchorMax) / 2f;
        rt.anchoredPosition = pos; rt.sizeDelta = size;
    }

    static void BuildUI(GameObject player, LivesManager lives, StringBuilder log)
    {
        var es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

        var ui = new GameObject("UI", typeof(RectTransform));
        var canvas = ui.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        var scaler = ui.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(640f, 360f); // resolusi dasar (GDD Technical Specs)
        scaler.matchWidthOrHeight = 0.5f;
        ui.AddComponent<GraphicRaycaster>();

        // Status sementara (diganti HUD di M7)
        var status = MakeText(ui.transform, "TempStatus", "HP", 14, TextAnchor.UpperLeft, Color.white);
        Rect(status.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(110f, -14f), new Vector2(200f, 20f));
        var ts = status.gameObject.AddComponent<TempStatusText>();
        SetRefs(ts, ("label", status), ("health", player.GetComponent<PlayerHealth>()), ("lives", lives));

        // Game Over
        var root = new GameObject("GameOver", typeof(RectTransform));
        root.transform.SetParent(ui.transform, false);
        Rect((RectTransform)root.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        var panel = new GameObject("Panel", typeof(RectTransform));
        panel.transform.SetParent(root.transform, false);
        Rect((RectTransform)panel.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        panel.AddComponent<Image>().color = new Color(0.05f, 0.03f, 0.06f, 0.85f);

        var title = MakeText(panel.transform, "Title", "GAME OVER", 40, TextAnchor.MiddleCenter, new Color(0.85f, 0.2f, 0.15f));
        Rect(title.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 50f), new Vector2(400f, 50f));
        var areaName = MakeText(panel.transform, "AreaName", "Ruined City", 16, TextAnchor.MiddleCenter, Color.white);
        Rect(areaName.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 12f), new Vector2(400f, 24f));

        var btnGo = new GameObject("RetryButton", typeof(RectTransform));
        btnGo.transform.SetParent(panel.transform, false);
        Rect((RectTransform)btnGo.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -40f), new Vector2(140f, 30f));
        var img = btnGo.AddComponent<Image>();
        img.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        img.type = Image.Type.Sliced;
        img.color = new Color(0.35f, 0.3f, 0.25f);
        var btn = btnGo.AddComponent<Button>();
        var btnText = MakeText(btnGo.transform, "Label", "Ulangi Area", 14, TextAnchor.MiddleCenter, Color.white);
        Rect(btnText.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

        var gop = root.AddComponent<GameOverPanel>();
        SetRefs(gop, ("panel", panel), ("areaNameText", areaName), ("retryButton", btn));
        log.AppendLine("UI: Canvas 640x360, TempStatus (sementara), GameOver (tombol Ulangi Area), EventSystem (Input System)");
    }

    // Rata-rata warna piksel tidak transparan pada beberapa baris teratas/terbawah sebuah PNG.
    static Color SampleRows(string path, bool top, int rows)
    {
        var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        tex.LoadImage(System.IO.File.ReadAllBytes(path));
        var px = tex.GetPixels32(); int w = tex.width, h = tex.height;
        Object.DestroyImmediate(tex);
        double r = 0, g = 0, b = 0; int n = 0;
        for (int i = 0; i < rows; i++)
        {
            int y = top ? h - 1 - i : i; // baris 0 = bawah
            for (int x = 0; x < w; x++) { var c = px[y * w + x]; if (c.a < 200) continue; r += c.r; g += c.g; b += c.b; n++; }
        }
        return n == 0 ? Color.black : new Color((float)(r / n / 255), (float)(g / n / 255), (float)(b / n / 255));
    }

    static void BuildBackground(StringBuilder log)
    {
        var bg = new GameObject("Background");

        // Langit di atas gambar = warna baris teratas lapisan langit; isian di bawah garis tanah = warna dasar lapisan terdekat.
        var sky = SampleRows($"{P32}BG_Layer_1.png", true, 4);
        var ground = SampleRows($"{P32}BG_Layer_3.png", false, 4) * 0.75f;
        ground.a = 1f;
        var camGo = Object.FindAnyObjectByType<Camera>().gameObject;
        camGo.GetComponent<Camera>().backgroundColor = sky;

        var fill = new GameObject("BG_FillBawah");
        fill.transform.SetParent(bg.transform, false);
        fill.transform.position = new Vector3(45f, -15.2f, 0f);       // atas isian di y = -0,2 (tepat di bawah permukaan tanah)
        fill.transform.localScale = new Vector3(200f, 30f, 1f);
        var fsr = fill.AddComponent<SpriteRenderer>();
        fsr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/_Placeholder/Square32.png");
        fsr.color = ground;
        fsr.sortingOrder = -5;                                        // di depan lapisan latar, di belakang tanah (0)
        log.AppendLine($"Latar: langit kamera {ColorUtility.ToHtmlStringRGB(sky)}, isian bawah {ColorUtility.ToHtmlStringRGB(ground)}");
        foreach (var (layer, factor, tint, order) in Parallax)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{P32}BG_Layer_{layer}.png");
            var go = new GameObject($"BG_Layer_{layer}");
            go.transform.SetParent(bg.transform, false);
            go.transform.position = new Vector3(9f, BgBottomY, 0f);
            for (int i = -1; i <= 1; i++)
            {
                var copy = new GameObject($"Copy_{i + 1}");
                copy.transform.SetParent(go.transform, false);
                copy.transform.localPosition = new Vector3(i * BgWidth, 0f, 0f);
                var sr = copy.AddComponent<SpriteRenderer>();
                sr.sprite = sprite; sr.sortingOrder = order; sr.color = new Color(tint, tint, tint, 1f);
            }
            var pl = go.AddComponent<ParallaxLayer>();
            var so = new SerializedObject(pl);
            so.FindProperty("factorX").floatValue = factor;
            so.FindProperty("factorY").floatValue = 0f; // tidak ikut naik-turun dengan kamera → tidak ada celah saat melompat
            so.FindProperty("width").floatValue = BgWidth;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        log.AppendLine("Latar: 3 lapisan parallax (faktor 0,9 / 0,7 / 0,5)");
    }
}
