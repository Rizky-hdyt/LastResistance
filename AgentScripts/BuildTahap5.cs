using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Combat;
using LastResistance.Health;
using LastResistance.Player;
using LastResistance.UI;
using LastResistance.Weapons;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Tahap 5 revisi GDD 9 Desember 2026: Kai (craftpix Raider_2, rifle) dan layar Pilih Karakter (GDD 6.4).
// 1. Animasi Kai (state sama dengan Rex). Rifle: badan atas lama dilepas, ujung laras dari sprite Shot_1.
// 2. Data: Character_Kai (HP 90, tembak +25%, jangkauan +15%, rifle, 60 peluru amunisi khusus), melee ayunan popor,
//    data kartu Rex dan Kai.
// 3. Prefab pemain: PlayerCharacterApplier memasang karakter pilihan.
// 4. Scene CharacterSelect (salinan latar Main Menu) dan Start Game di Main Menu menuju ke sana.
public static class BuildTahap5
{
    const string Root = "Assets/_Project";
    const string Art = Root + "/Art/Characters/Raider/";
    const string KaiAnim = Root + "/Animations/Kai";

    static Sprite Frm(string raider, string sheet, int i) =>
        AssetDatabase.LoadAllAssetsAtPath($"{Art}{raider}/{sheet}.png").OfType<Sprite>().First(s => s.name == $"{raider}_{sheet}_{i}");

    static int[] R(int n) => Enumerable.Range(0, n).ToArray();

    static AnimatorController KaiController()
    {
        if (!AssetDatabase.IsValidFolder(KaiAnim)) AssetDatabase.CreateFolder(Root + "/Animations", "Kai");
        string ctrlPath = KaiAnim + "/Kai_Raider.controller";
        AssetDatabase.DeleteAsset(ctrlPath);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
        ctrl.AddParameter(new AnimatorControllerParameter { name = "RunSpeed", type = AnimatorControllerParameterType.Float, defaultFloat = 1f });
        var sm = ctrl.layers[0].stateMachine;
        // Kecepatan mengikuti Art & Audio Guide 2.1 (idle 6, lari 12, lompat 10, jatuh 8, melee 10).
        var clips = new (string state, string sheet, int[] f, float fps, bool loop)[]
        {
            ("Idle", "Idle", R(8), 6f, true),
            ("Run", "Run", R(8), 12f, true),
            ("Jump", "Jump", new[] { 2, 3 }, 10f, false),
            ("Fall", "Jump", new[] { 4 }, 8f, false),
            ("Melee", "Attack", R(4), 10f, false),                       // ayunan popor dalam jeda melee 0,4 s
            ("Hit", "Hurt", R(3), 15f, false),                           // 0,2 s
            ("Death", "Dead", R(5), 6f, false),
            ("Rise", "Dead", new[] { 2, 1, 0 }, 5f, false),              // 0,6 s = PlayerData.respawnRiseDuration
            ("Medkit", "Jump", new[] { 0, 1, 1, 1, 1, 0 }, 10f, false),  // jongkok 0,6 s
            ("Grenade", "Attack", new[] { 1, 2, 3 }, 10f, false),        // ayunan lengan (tidak ada animasi lempar granat)
            ("Shot", "Shot_2", new[] { 2, 3 }, 16f, true),               // berulang selama rifle ditembak (Shot_2: rifle di bahu)
            ("Reload", "Recharge", R(12), 8f, true),
        };
        foreach (var (state, sheet, f, fps, loop) in clips)
        {
            string cp = $"{KaiAnim}/Kai_{state}.anim";
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(cp);
            if (clip == null) { clip = new AnimationClip(); AssetDatabase.CreateAsset(clip, cp); }
            clip.frameRate = fps;
            var keys = new ObjectReferenceKeyframe[f.Length + 1];
            for (int i = 0; i <= f.Length; i++) keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = Frm("Raider_2", sheet, f[Mathf.Min(i, f.Length - 1)]) };
            clip.ClearCurves();
            AnimationUtility.SetObjectReferenceCurve(clip, EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite"), keys);
            var st = AnimationUtility.GetAnimationClipSettings(clip); st.loopTime = loop; AnimationUtility.SetAnimationClipSettings(clip, st);
            EditorUtility.SetDirty(clip);
            var s = sm.AddState(state); s.motion = clip;
            if (state == "Idle") sm.defaultState = s;
            if (state == "Run") { s.speedParameterActive = true; s.speedParameter = "RunSpeed"; }
        }
        foreach (var a in new[] { "Idle", "Run", "Jump", "Fall" })
        {
            var s = sm.AddState("Gun" + a);
            s.motion = AssetDatabase.LoadAssetAtPath<AnimationClip>($"{KaiAnim}/Kai_{a}.anim");
            if (a == "Run") { s.speedParameterActive = true; s.speedParameter = "RunSpeed"; }
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(ctrlPath, ImportAssetOptions.ForceUpdate);
        return AssetDatabase.LoadAssetAtPath<AnimatorController>(ctrlPath);
    }

    // Ujung laras: piksel paling kanan frame 0 sheet tembak, dalam tile dari pivot sprite (kaki).
    static Vector2 Muzzle(Sprite s)
    {
        var tex = new Texture2D(2, 2); tex.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(s)));
        int x0 = (int)s.rect.x, w = (int)s.rect.width, h = (int)s.rect.height, bx = -1, by = 0;
        for (int x = w - 1; x >= 0 && bx < 0; x--)
            for (int y = 0; y < h; y++) if (tex.GetPixel(x0 + x, y).a > 0.5f) { bx = x; by = y; break; }
        Object.DestroyImmediate(tex);
        return new Vector2((bx + 1 - s.pivot.x) / 32f, (by + 0.5f - s.pivot.y) / 32f);
    }

    static T Asset<T>(string path) where T : ScriptableObject
    {
        var a = AssetDatabase.LoadAssetAtPath<T>(path);
        if (a == null) { a = ScriptableObject.CreateInstance<T>(); AssetDatabase.CreateAsset(a, path); }
        return a;
    }

    static void Refs(Object target, params (string prop, object value)[] values)
    {
        var so = new SerializedObject(target);
        foreach (var (prop, value) in values)
        {
            var p = so.FindProperty(prop) ?? throw new System.Exception($"{target.GetType().Name}.{prop} tidak ada");
            if (value is Object[] arr) { p.arraySize = arr.Length; for (int i = 0; i < arr.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = arr[i]; }
            else if (value is string str) p.stringValue = str;
            else p.objectReferenceValue = (Object)value;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    public static string Run()
    {
        var log = new StringBuilder();

        // ---------- 1–2. Kai, rifle, melee, data kartu ----------
        var kaiCtrl = KaiController();
        var rifles = new[] { "Common", "Uncommon", "Rare" }.Select(r => AssetDatabase.LoadAssetAtPath<RangedWeaponData>($"{Root}/Data/Weapon_Rifle_{r}.asset")).ToArray();
        var muzzle = Muzzle(Frm("Raider_2", "Shot_2", 0));
        foreach (var w in rifles) { w.aimSprites = new Sprite[5]; w.aimMuzzles = new Vector2[5]; w.aimMuzzles[2] = muzzle; EditorUtility.SetDirty(w); }
        log.AppendLine($"Ujung laras rifle Kai: ({muzzle.x:0.###}, {muzzle.y:0.###}) tile dari kaki");

        var rexMelee = AssetDatabase.LoadAssetAtPath<MeleeData>(Root + "/Data/Melee_Machete.asset");
        var kaiMelee = Asset<MeleeData>(Root + "/Data/Melee_AyunanPopor.asset");
        kaiMelee.weaponName = "Ayunan popor"; kaiMelee.icon = rexMelee.icon;
        kaiMelee.damage = rexMelee.damage; kaiMelee.range = rexMelee.range; kaiMelee.cooldown = rexMelee.cooldown; // Tabel Data 2: angka sama
        EditorUtility.SetDirty(kaiMelee);

        var rex = AssetDatabase.LoadAssetAtPath<CharacterData>(Root + "/Data/Character_Rex.asset");
        rex.animator = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(Root + "/Animations/Rex/Raider/Rex_Raider.controller");
        rex.hitAnimDuration = 0.2f; rex.grenadeAnimDuration = 0.3f; rex.melee = rexMelee;
        rex.portrait = Frm("Raider_1", "Idle", 0); rex.role = "Assault";
        rex.skills = "Melee +30%\nDamage diterima -15%";
        EditorUtility.SetDirty(rex);

        var kai = Asset<CharacterData>(Root + "/Data/Character_Kai.asset");
        kai.characterName = "Kai"; kai.maxHP = 90;                                      // GDD B.4
        kai.meleeDamageMultiplier = 1f; kai.damageTakenMultiplier = 1f;
        kai.rangedDamageMultiplier = 1.25f; kai.rangedRangeMultiplier = 1.15f;           // GDD 4.2
        kai.weaponLevels = rifles; kai.startingReserveMagazines = 1; kai.specialAmmoRounds = 60; // GDD 4.1, Tabel Data 4
        kai.animator = kaiCtrl; kai.hitAnimDuration = 0.2f; kai.grenadeAnimDuration = 0.3f; kai.melee = kaiMelee;
        kai.portrait = Frm("Raider_2", "Idle", 0); kai.role = "Specialist";
        kai.skills = "Damage tembak +25%\nJangkauan +15%";
        EditorUtility.SetDirty(kai);
        AssetDatabase.SaveAssets();
        rex = AssetDatabase.LoadAssetAtPath<CharacterData>(Root + "/Data/Character_Rex.asset");
        kai = AssetDatabase.LoadAssetAtPath<CharacterData>(Root + "/Data/Character_Kai.asset");

        // ---------- 3. Prefab pemain ----------
        string prefabPath = Root + "/Prefabs/Player_Rex.prefab";
        var root = PrefabUtility.LoadPrefabContents(prefabPath);
        var ap = root.GetComponent<PlayerCharacterApplier>() ?? root.AddComponent<PlayerCharacterApplier>();
        Refs(ap, ("defaultCharacter", rex), ("animator", root.transform.Find("Visual").GetComponent<Animator>()),
            ("health", root.GetComponent<PlayerHealth>()), ("gun", root.GetComponent<PlayerGun>()), ("weapons", root.GetComponent<PlayerWeapons>()),
            ("melee", root.GetComponent<MeleeAttack>()), ("playerAnimator", root.GetComponent<PlayerAnimator>()));
        PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        PrefabUtility.UnloadPrefabContents(root);
        log.AppendLine("Player_Rex: PlayerCharacterApplier (bawaan Rex)");

        // ---------- 4. Scene Pilih Karakter ----------
        const string MenuScene = Root + "/Scenes/MainMenu.unity";
        const string SelectScene = Root + "/Scenes/CharacterSelect.unity";
        AssetDatabase.DeleteAsset(SelectScene);
        AssetDatabase.CopyAsset(MenuScene, SelectScene);
        var scene = EditorSceneManager.OpenScene(SelectScene, OpenSceneMode.Single);
        // OpenScene (Single) membuang aset yang tidak dipakai scene: muat ulang data karakter sesudahnya.
        rex = AssetDatabase.LoadAssetAtPath<CharacterData>(Root + "/Data/Character_Rex.asset");
        kai = AssetDatabase.LoadAssetAtPath<CharacterData>(Root + "/Data/Character_Kai.asset");
        var mm = Object.FindAnyObjectByType<MainMenu>();
        var canvas = mm.gameObject;
        var area = canvas.transform.Find("Area");
        var font = area.GetComponentsInChildren<Text>(true).First().font;
        foreach (var n in new[] { "Tombol", "Logo" }) { var t = area.Find(n); if (t != null) Object.DestroyImmediate(t.gameObject); }
        foreach (Transform t in area.Cast<Transform>().ToList()) if (t.GetComponent<SettingsMenu>() != null) Object.DestroyImmediate(t.gameObject);
        Object.DestroyImmediate(mm);

        Sprite Skin(string n) => AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/UI/Skin/" + n + ".png");
        RectTransform Rect(string name, Transform parent, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform)); go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform; rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos; rt.sizeDelta = size; return rt;
        }
        Text Txt(string name, Transform parent, Vector2 pos, float width, string text, TextAnchor align, Color color, int lines = 1)
        {
            var t = Rect(name, parent, pos, new Vector2(width, 11 * lines)).gameObject.AddComponent<Text>();
            t.font = font; t.fontSize = font.fontSize; t.text = text; t.color = color; t.alignment = align; t.lineSpacing = 1.1f;
            t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow; t.raycastTarget = false;
            return t;
        }
        Image Pic(string name, Transform parent, Vector2 pos, Vector2 size, Sprite s, Color c, Image.Type type)
        {
            var img = Rect(name, parent, pos, size).gameObject.AddComponent<Image>();
            img.sprite = s; img.color = c; img.type = type; img.pixelsPerUnitMultiplier = 100f / 32f; img.raycastTarget = false;
            return img;
        }
        Button Btn(string name, Transform parent, Vector2 pos, Vector2 size, string label)
        {
            var img = Pic(name, parent, pos, size, Skin("UI_Button"), Color.white, Image.Type.Sliced);
            img.raycastTarget = true;
            var b = img.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.SpriteSwap;
            b.spriteState = new SpriteState { highlightedSprite = Skin("UI_Button_Hover"), selectedSprite = Skin("UI_Button_Hover"), pressedSprite = Skin("UI_Button_Pressed"), disabledSprite = Skin("UI_Button_Disabled") };
            b.targetGraphic = img;
            Txt("Label", img.transform, new Vector2(0, -1), size.x, label, TextAnchor.MiddleCenter, new Color(0.93f, 0.87f, 0.76f));
            img.gameObject.AddComponent<UIButtonSound>();
            return b;
        }

        var textColor = new Color(0.93f, 0.87f, 0.76f); var header = new Color(0.95f, 0.55f, 0.2f);
        var title = Txt("Judul", area, new Vector2(0, 140), 300, "PILIH KARAKTER", TextAnchor.MiddleCenter, header);
        title.rectTransform.localScale = Vector3.one * 2;
        var chars = new[] { rex, kai };
        var cards = new Button[2]; var hl = new Image[2]; var pics = new Image[2]; var names = new Text[2]; var det = new Text[2];
        for (int i = 0; i < 2; i++)
        {
            float x = i == 0 ? -95 : 95;
            var panel = Pic($"Kartu_{chars[i].characterName}", area, new Vector2(x, 0), new Vector2(170, 210), Skin("UI_Panel"), Color.white, Image.Type.Tiled);
            panel.raycastTarget = true;
            var b = panel.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.ColorTint; b.targetGraphic = panel;
            var cb = b.colors; cb.highlightedColor = new Color(1f, 0.95f, 0.85f); cb.selectedColor = new Color(1f, 0.95f, 0.85f); b.colors = cb;
            panel.gameObject.AddComponent<UIButtonSound>();
            cards[i] = b;
            hl[i] = Pic("Sorot", panel.transform, Vector2.zero, new Vector2(178, 218), Skin("UI_Button_Hover"), new Color(1f, 0.6f, 0.2f, 0.9f), Image.Type.Sliced);
            hl[i].transform.SetAsFirstSibling();
            pics[i] = Pic("Sprite", panel.transform, new Vector2(0, 40), new Vector2(128, 128), chars[i].portrait, Color.white, Image.Type.Simple);
            pics[i].preserveAspect = true;
            names[i] = Txt("Nama", panel.transform, new Vector2(0, -20), 160, chars[i].characterName.ToUpperInvariant(), TextAnchor.MiddleCenter, header);
            det[i] = Txt("Rincian", panel.transform, new Vector2(0, -62), 150, "", TextAnchor.UpperCenter, textColor, 6);
        }
        var start = Btn("Mulai", area, new Vector2(60, -140), new Vector2(110, 24), "Mulai");
        var back = Btn("Kembali", area, new Vector2(-60, -140), new Vector2(110, 24), "Kembali");
        var menu = canvas.AddComponent<CharacterSelectMenu>();
        Refs(menu, ("characters", chars.Cast<Object>().ToArray()), ("cards", cards.Cast<Object>().ToArray()), ("highlights", hl.Cast<Object>().ToArray()),
            ("portraits", pics.Cast<Object>().ToArray()), ("names", names.Cast<Object>().ToArray()), ("details", det.Cast<Object>().ToArray()),
            ("startButton", start), ("backButton", back));
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        // Main Menu: Start Game → Pilih Karakter.
        scene = EditorSceneManager.OpenScene(MenuScene, OpenSceneMode.Single);
        Refs(Object.FindAnyObjectByType<MainMenu>(), ("firstAreaScene", "CharacterSelect"));
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        var list = EditorBuildSettings.scenes.Where(s => s.path != SelectScene).ToList();
        int menuIdx = list.FindIndex(s => s.path == MenuScene);
        list.Insert(menuIdx + 1, new EditorBuildSettingsScene(SelectScene, true));
        EditorBuildSettings.scenes = list.ToArray();
        log.AppendLine("Scene CharacterSelect + Build: " + string.Join(", ", EditorBuildSettings.scenes.Select(s => Path.GetFileNameWithoutExtension(s.path))));
        return log.ToString();
    }
}
