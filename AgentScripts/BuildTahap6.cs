using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Inventory;
using LastResistance.Meta;
using LastResistance.UI;
using LastResistance.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Tahap 6 revisi GDD 9 Desember 2026: Input Username (GDD 6.3), Pilih Arena (6.13), Ranking (6.12), simpan progres.
// Scene menu baru disalin dari latar Main Menu. Catatan: OpenScene (Single) membuang aset yang tidak dipakai scene,
// jadi aset selalu dimuat SESUDAH scene dibuka.
public static class BuildTahap6
{
    const string Root = "Assets/_Project";
    const string Scenes = Root + "/Scenes/";
    static Font font;
    static readonly Color TextColor = new Color(0.93f, 0.87f, 0.76f), Header = new Color(0.95f, 0.55f, 0.2f), Warn = new Color(1f, 0.45f, 0.35f);

    static Sprite Skin(string n) => AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/UI/Skin/" + n + ".png");

    static RectTransform Rect(string name, Transform parent, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform)); go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform; rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos; rt.sizeDelta = size; return rt;
    }

    static Text Txt(string name, Transform parent, Vector2 pos, float width, string text, TextAnchor align, Color color, int lines = 1, int scale = 1)
    {
        var t = Rect(name, parent, pos, new Vector2(width / scale, 11 * lines)).gameObject.AddComponent<Text>();
        t.rectTransform.localScale = Vector3.one * scale;
        t.font = font; t.fontSize = font.fontSize; t.text = text; t.color = color; t.alignment = align; t.lineSpacing = 1.1f;
        t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow; t.raycastTarget = false;
        return t;
    }

    static Image Pic(string name, Transform parent, Vector2 pos, Vector2 size, Sprite s, Color c, Image.Type type)
    {
        var img = Rect(name, parent, pos, size).gameObject.AddComponent<Image>();
        img.sprite = s; img.color = c; img.type = type; img.pixelsPerUnitMultiplier = 100f / 32f; img.raycastTarget = false;
        return img;
    }

    static Button Btn(string name, Transform parent, Vector2 pos, Vector2 size, string label)
    {
        var img = Pic(name, parent, pos, size, Skin("UI_Button"), Color.white, Image.Type.Sliced);
        img.raycastTarget = true;
        var b = img.gameObject.AddComponent<Button>();
        b.transition = Selectable.Transition.SpriteSwap;
        b.spriteState = new SpriteState { highlightedSprite = Skin("UI_Button_Hover"), selectedSprite = Skin("UI_Button_Hover"), pressedSprite = Skin("UI_Button_Pressed"), disabledSprite = Skin("UI_Button_Disabled") };
        b.targetGraphic = img;
        Txt("Label", img.transform, new Vector2(0, -1), size.x, label, TextAnchor.MiddleCenter, TextColor);
        img.gameObject.AddComponent<UIButtonSound>();
        return b;
    }

    static Button Card(string name, Transform parent, Vector2 pos, Vector2 size)
    {
        var panel = Pic(name, parent, pos, size, Skin("UI_Panel"), Color.white, Image.Type.Tiled);
        panel.raycastTarget = true;
        var b = panel.gameObject.AddComponent<Button>();
        b.transition = Selectable.Transition.ColorTint; b.targetGraphic = panel;
        var cb = b.colors; cb.highlightedColor = new Color(1f, 0.92f, 0.78f); cb.selectedColor = new Color(1f, 0.92f, 0.78f);
        cb.disabledColor = Color.white; b.colors = cb;
        panel.gameObject.AddComponent<UIButtonSound>();
        return b;
    }

    static void Refs(Object target, params (string prop, object value)[] values)
    {
        var so = new SerializedObject(target);
        foreach (var (prop, value) in values)
        {
            var p = so.FindProperty(prop) ?? throw new System.Exception($"{target.GetType().Name}.{prop} tidak ada");
            if (value is Object[] arr) { p.arraySize = arr.Length; for (int i = 0; i < arr.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = arr[i]; }
            else if (value is string s) p.stringValue = s;
            else p.objectReferenceValue = (Object)value;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // Scene menu baru: salinan Main Menu (kamera, latar, EventSystem, musik) tanpa tombol, logo, dan Settings.
    static (UnityEngine.SceneManagement.Scene scene, GameObject canvas, Transform area) NewMenuScene(string name)
    {
        string path = Scenes + name + ".unity";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CopyAsset(Scenes + "MainMenu.unity", path);
        var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        var mm = Object.FindAnyObjectByType<MainMenu>();
        var area = mm.transform.Find("Area");
        font = area.GetComponentsInChildren<Text>(true).First().font;
        foreach (var n in new[] { "Tombol", "Logo" }) { var t = area.Find(n); if (t != null) Object.DestroyImmediate(t.gameObject); }
        foreach (Transform t in area.Cast<Transform>().ToList()) if (t.GetComponent<SettingsMenu>() != null) Object.DestroyImmediate(t.gameObject);
        var canvas = mm.gameObject;
        Object.DestroyImmediate(mm);
        return (scene, canvas, area);
    }

    static void Save(UnityEngine.SceneManagement.Scene scene) { EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); }

    static Text Title(Transform area, string text) => Txt("Judul", area, new Vector2(0, 150), 320, text, TextAnchor.MiddleCenter, Header, 1, 2);

    // ---------- Input Username ----------
    static void BuildUsername()
    {
        var (scene, canvas, area) = NewMenuScene("UsernameInput");
        Title(area, "INPUT USERNAME");
        Txt("Petunjuk", area, new Vector2(0, 40), 300, "Masukkan username untuk Time Record dan progres", TextAnchor.MiddleCenter, TextColor);
        var box = Pic("KolomUsername", area, new Vector2(0, 10), new Vector2(170, 26), Skin("UI_Button"), new Color(0.75f, 0.72f, 0.7f), Image.Type.Sliced);
        box.raycastTarget = true;
        var text = Txt("Teks", box.transform, new Vector2(0, -1), 150, "", TextAnchor.MiddleCenter, Color.white);
        text.supportRichText = false;
        var ph = Txt("Placeholder", box.transform, new Vector2(0, -1), 150, "maks. 10 karakter", TextAnchor.MiddleCenter, new Color(0.6f, 0.58f, 0.6f));
        var field = box.gameObject.AddComponent<InputField>();
        field.textComponent = text; field.placeholder = ph; field.targetGraphic = box;
        field.characterLimit = PlayerSession.MaxUsernameLength; field.lineType = InputField.LineType.SingleLine;
        field.caretColor = Header; field.customCaretColor = true; field.selectionColor = new Color(0.95f, 0.55f, 0.2f, 0.4f);
        var msg = Txt("Pesan", area, new Vector2(0, -16), 300, "", TextAnchor.MiddleCenter, Warn);
        var back = Btn("Kembali", area, new Vector2(-60, -60), new Vector2(110, 24), "Kembali");
        var next = Btn("Lanjut", area, new Vector2(60, -60), new Vector2(110, 24), "Lanjut");
        var menu = canvas.AddComponent<UsernameMenu>();
        Refs(menu, ("field", field), ("nextButton", next), ("backButton", back), ("message", msg));
        Save(scene);
    }

    // ---------- Pilih Arena ----------
    static void BuildLevelSelect()
    {
        var (scene, canvas, area) = NewMenuScene("LevelSelect");
        var catalog = AssetDatabase.LoadAssetAtPath<ArenaCatalog>(Root + "/Data/ArenaCatalog.asset");
        Title(area, "PILIH ARENA");
        var header = Txt("Pemain", area, new Vector2(0, 122), 300, "", TextAnchor.MiddleCenter, TextColor);
        int n = catalog.arenas.Length;
        var cards = new Button[n]; var names = new Text[n]; var feats = new Text[n]; var stats = new Text[n];
        for (int i = 0; i < n; i++)
        {
            float x = (i - (n - 1) / 2f) * 150f;
            cards[i] = Card($"Arena_{i + 1}", area, new Vector2(x, 0), new Vector2(142, 200));
            names[i] = Txt("Nama", cards[i].transform, new Vector2(0, 78), 136, "", TextAnchor.MiddleCenter, Header);
            feats[i] = Txt("Ciri", cards[i].transform, new Vector2(0, 20), 132, "", TextAnchor.UpperLeft, TextColor, 9);
            stats[i] = Txt("Status", cards[i].transform, new Vector2(0, -84), 136, "", TextAnchor.MiddleCenter, Header);
        }
        var back = Btn("Kembali", area, new Vector2(-70, -140), new Vector2(120, 24), "Kembali");
        var newGame = Btn("NewGame", area, new Vector2(70, -140), new Vector2(120, 24), "New Game");
        var confirm = Pic("Konfirmasi", area, Vector2.zero, new Vector2(320, 110), Skin("UI_Panel"), Color.white, Image.Type.Tiled);
        confirm.raycastTarget = true; // menahan klik ke kartu di belakangnya
        var ctext = Txt("Teks", confirm.transform, new Vector2(0, 14), 300, "", TextAnchor.MiddleCenter, TextColor, 2);
        var yes = Btn("Ya", confirm.transform, new Vector2(60, -30), new Vector2(90, 22), "Ya, hapus");
        var no = Btn("Tidak", confirm.transform, new Vector2(-60, -30), new Vector2(90, 22), "Batal");
        var menu = canvas.AddComponent<ArenaSelectMenu>();
        Refs(menu, ("catalog", catalog), ("header", header), ("cards", cards.Cast<Object>().ToArray()), ("names", names.Cast<Object>().ToArray()),
            ("features", feats.Cast<Object>().ToArray()), ("statuses", stats.Cast<Object>().ToArray()), ("newGameButton", newGame), ("backButton", back),
            ("confirmPanel", confirm.gameObject), ("confirmText", ctext), ("confirmYes", yes), ("confirmNo", no));
        Save(scene);
    }

    // ---------- Ranking ----------
    static void BuildRanking()
    {
        var (scene, canvas, area) = NewMenuScene("Ranking");
        Title(area, "RANKING");
        string[] labels = { "Ruined City", "Factory", "Contaminated", "CORE Facility", "Total" };
        var tabs = new Button[labels.Length];
        for (int i = 0; i < labels.Length; i++) tabs[i] = Btn($"Tab_{i}", area, new Vector2((i - 2) * 112f, 112), new Vector2(108, 22), labels[i]);
        var panel = Pic("Daftar", area, new Vector2(0, -10), new Vector2(480, 210), Skin("UI_Panel"), Color.white, Image.Type.Tiled);
        Txt("H_Peringkat", panel.transform, new Vector2(-190, 84), 60, "#", TextAnchor.MiddleLeft, Header);
        Txt("H_Username", panel.transform, new Vector2(-110, 84), 120, "USERNAME", TextAnchor.MiddleLeft, Header);
        Txt("H_Karakter", panel.transform, new Vector2(40, 84), 100, "KARAKTER", TextAnchor.MiddleLeft, Header);
        Txt("H_Waktu", panel.transform, new Vector2(170, 84), 100, "WAKTU", TextAnchor.MiddleRight, Header);
        var ranks = new Text[10]; var names = new Text[10]; var chars = new Text[10]; var times = new Text[10];
        for (int r = 0; r < 10; r++)
        {
            float y = 64 - r * 16;
            ranks[r] = Txt($"Peringkat_{r + 1}", panel.transform, new Vector2(-190, y), 60, "", TextAnchor.MiddleLeft, TextColor);
            names[r] = Txt($"Username_{r + 1}", panel.transform, new Vector2(-110, y), 120, "", TextAnchor.MiddleLeft, TextColor);
            chars[r] = Txt($"Karakter_{r + 1}", panel.transform, new Vector2(40, y), 100, "", TextAnchor.MiddleLeft, TextColor);
            times[r] = Txt($"Waktu_{r + 1}", panel.transform, new Vector2(170, y), 100, "", TextAnchor.MiddleRight, TextColor);
        }
        var empty = Txt("Kosong", panel.transform, new Vector2(0, 0), 300, "", TextAnchor.MiddleCenter, new Color(0.7f, 0.68f, 0.7f));
        var back = Btn("Kembali", area, new Vector2(0, -140), new Vector2(120, 24), "Kembali");
        var menu = canvas.AddComponent<RankingMenu>();
        Refs(menu, ("tabs", tabs.Cast<Object>().ToArray()), ("rankTexts", ranks.Cast<Object>().ToArray()), ("nameTexts", names.Cast<Object>().ToArray()),
            ("characterTexts", chars.Cast<Object>().ToArray()), ("timeTexts", times.Cast<Object>().ToArray()), ("emptyText", empty), ("backButton", back));
        Save(scene);
    }

    public static string Run()
    {
        var log = new StringBuilder();

        // Katalog arena (GDD 9.3, 6.13).
        string catPath = Root + "/Data/ArenaCatalog.asset";
        var cat = AssetDatabase.LoadAssetAtPath<ArenaCatalog>(catPath);
        if (cat == null) { cat = ScriptableObject.CreateInstance<ArenaCatalog>(); AssetDatabase.CreateAsset(cat, catPath); }
        cat.arenas = new[]
        {
            new ArenaCatalog.Arena { name = "Ruined City", scene = "Level1_RuinedCity",
                features = "Musuh baru:\nZombie Man, Soldier\nRintangan:\nduri, lubang, duri jatuh\nPuzzle: selamatkan NPC\nSecret: Shelter B-12\n(Amunisi Kejut)" },
            new ArenaCatalog.Arena { name = "Abandoned Factory", scene = "Level2_Factory",
                features = "Musuh baru:\nZombie Woman,\nSoldier cepat\nRintangan:\nlistrik, turret\nPuzzle: fuse dan panel\nSecret: Hidden Armory" },
            new ArenaCatalog.Arena { name = "Contaminated Zone", scene = "Level3_ContaminatedZone",
                features = "Musuh baru:\nWild Zombie,\nSoldier granat\nRintangan:\ngas beracun\nPuzzle: katup gas\nSecret: CORE Laboratory" },
            new ArenaCatalog.Arena { name = "The CORE Facility", scene = "Final_CoreFacility",
                features = "Semua musuh\ndan rintangan\nPuzzle: gabungan\n\nBoss final:\nThe Commander" },
        };
        EditorUtility.SetDirty(cat);
        AssetDatabase.SaveAssets();

        // Prefab pemain: pasang bekal tersimpan saat arena dipilih.
        string prefabPath = Root + "/Prefabs/Player_Rex.prefab";
        var root = PrefabUtility.LoadPrefabContents(prefabPath);
        var la = root.GetComponent<PlayerLoadoutApplier>() ?? root.AddComponent<PlayerLoadoutApplier>();
        Refs(la, ("weapons", root.GetComponent<PlayerWeapons>()), ("storage", root.GetComponent<PlayerStorage>()));
        PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        PrefabUtility.UnloadPrefabContents(root);
        log.AppendLine("ArenaCatalog (4 arena), Player_Rex: PlayerLoadoutApplier");

        BuildUsername();
        BuildLevelSelect();
        BuildRanking();
        log.AppendLine("Scene: UsernameInput, LevelSelect, Ranking");

        // Main Menu: Start Game → Input Username, tombol Ranking aktif.
        var scene = EditorSceneManager.OpenScene(Scenes + "MainMenu.unity", OpenSceneMode.Single);
        var mm = Object.FindAnyObjectByType<MainMenu>();
        Refs(mm, ("firstAreaScene", "UsernameInput"), ("rankingScene", "Ranking"));
        var rankingBtn = (Button)new SerializedObject(mm).FindProperty("rankingButton").objectReferenceValue;
        var info = rankingBtn.transform.Find("Info"); if (info != null) Object.DestroyImmediate(info.gameObject);
        rankingBtn.GetComponentInChildren<Text>().color = TextColor;
        Save(scene);

        // Build Settings (PRD 4.1 urutan alur).
        string[] order = { "MainMenu", "UsernameInput", "CharacterSelect", "LevelSelect", "Cutscene_Opening", "Level1_RuinedCity", "Ranking" };
        var list = order.Select(n => new EditorBuildSettingsScene(Scenes + n + ".unity", true)).ToList();
        list.AddRange(EditorBuildSettings.scenes.Where(s => !order.Any(n => s.path == Scenes + n + ".unity")));
        EditorBuildSettings.scenes = list.ToArray();
        log.AppendLine("Build: " + string.Join(", ", EditorBuildSettings.scenes.Select(s => Path.GetFileNameWithoutExtension(s.path))));
        return log.ToString();
    }
}
