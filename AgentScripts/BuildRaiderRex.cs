using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Combat;
using LastResistance.Player;
using LastResistance.Weapons;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Tahap 1 revisi GDD 9 Desember 2026: Rex memakai sprite craftpix Raider_1 (badan penuh, shotgun tetap, tembak horizontal).
// 1. Impor dan potong sheet Raider_1/2/3 (frame 128×128, PPU 32, Point, tanpa kompresi). Pivot = telapak kaki, sama
//    untuk semua sheet satu karakter (diukur dari Idle frame 0).
// 2. Klip dan Animator Controller Rex (state sama dengan PlayerAnimator, ditambah Shot dan Reload).
// 3. Prefab Player_Rex: sprite, controller, PlayerAnimator.fullBodyGun, PlayerWeapons.character.
// 4. Data: Character_Rex.weaponLevels = shotgun Common/Uncommon/Rare, ujung laras shotgun dari sprite Shot, melee popor.
// 5. Scene Ruined City: peti senjata (pistol, rifle, shotgun) dihapus, lalu prefab WeaponChest dan WeaponPickup dihapus.
public static class BuildRaiderRex
{
    const string Root = "Assets/_Project";
    const string ArtDir = Root + "/Art/Characters/Raider/";
    const string AnimDir = Root + "/Animations/Rex/Raider/";
    const string PrefabPath = Root + "/Prefabs/Player_Rex.prefab";
    const int Frame = 128;

    // ---------- 1. Impor ----------

    static (int x, int y) FootPivot(string idlePath)
    {
        var tex = new Texture2D(2, 2);
        tex.LoadImage(File.ReadAllBytes(idlePath));
        int bottom = -1;
        for (int y = 0; y < Frame && bottom < 0; y++)
            for (int x = 0; x < Frame; x++) if (tex.GetPixel(x, y).a > 0.5f) { bottom = y; break; }
        // Tengah kaki: rata-rata x piksel 6 baris terbawah (laras senjata ada di atas, tidak ikut).
        int sum = 0, n = 0;
        for (int y = bottom; y < bottom + 6; y++)
            for (int x = 0; x < Frame; x++) if (tex.GetPixel(x, y).a > 0.5f) { sum += x; n++; }
        Object.DestroyImmediate(tex);
        return (Mathf.RoundToInt(sum / (float)n), bottom);
    }

    // Tengah kepala (6 baris teratas piksel tidak transparan) pada frame 0. Kepala lebih stabil daripada kaki, karena kaki
    // terbuka saat lari atau terjatuh.
    static float HeadX(string path)
    {
        var tex = new Texture2D(2, 2);
        tex.LoadImage(File.ReadAllBytes(path));
        int top = -1;
        for (int y = Frame - 1; y >= 0 && top < 0; y--)
            for (int x = 0; x < Frame; x++) if (tex.GetPixel(x, y).a > 0.5f) { top = y; break; }
        int sum = 0, n = 0;
        for (int y = top; y > top - 6; y--)
            for (int x = 0; x < Frame; x++) if (tex.GetPixel(x, y).a > 0.5f) { sum += x; n++; }
        Object.DestroyImmediate(tex);
        return sum / (float)n;
    }

    // Pivot sheet: kepala sheet ini + selisih kaki–kepala pada Idle, jadi pose Idle tetap berdiri di tengah kaki.
    static (int x, int y) SheetPivot(string path, string idlePath)
    {
        var idle = FootPivot(idlePath);
        float headToFoot = idle.x - HeadX(idlePath);
        return (Mathf.RoundToInt(HeadX(path) + headToFoot), FootPivot(path).y);
    }

    static void ImportSheet(string path, string prefix, (int x, int y) pivot)
    {
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        var tex = new Texture2D(2, 2);
        tex.LoadImage(File.ReadAllBytes(path));
        int frames = tex.width / Frame;
        Object.DestroyImmediate(tex);

        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Multiple;
        ti.spritePixelsPerUnit = 32;
        ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        var pv = new Vector2(pivot.x / (float)Frame, pivot.y / (float)Frame);
        var metas = new SpriteMetaData[frames];
        for (int i = 0; i < frames; i++)
            metas[i] = new SpriteMetaData { name = $"{prefix}_{i}", rect = new Rect(i * Frame, 0, Frame, Frame), alignment = (int)SpriteAlignment.Custom, pivot = pv };
#pragma warning disable 618
        ti.spritesheet = metas;
#pragma warning restore 618
        ti.SaveAndReimport();
    }

    static Sprite Frm(string raider, string sheet, int i) =>
        AssetDatabase.LoadAllAssetsAtPath($"{ArtDir}{raider}/{sheet}.png").OfType<Sprite>().First(s => s.name == $"{raider}_{sheet}_{i}");

    // ---------- 2. Animasi ----------

    // (state, sheet, frame, fps, loop). Kecepatan mengikuti Art & Audio Guide 2.1 (idle 6, lari 12, lompat 10, jatuh 8,
    // melee 10). Lompat Raider: frame 0–3 ancang-ancang (dilewati), 4–6 naik, 7–8 turun, 9–10 mendarat jongkok (dipakai
    // untuk jongkok medkit). Mati 4 frame lalu ditahan; bangun = mati dibalik (0,6 s = PlayerData.respawnRiseDuration).
    static (string state, string sheet, int[] f, float fps, bool loop)[] RexClips(float shotgunInterval) => new[]
    {
        ("Idle", "Idle", Enumerable.Range(0, 6).ToArray(), 6f, true),
        ("Run", "Run", Enumerable.Range(0, 8).ToArray(), 12f, true),
        ("Jump", "Jump", new[] { 4, 5, 6 }, 10f, false),
        ("Fall", "Jump", new[] { 7, 8 }, 8f, false),
        ("Melee", "Attack_1", new[] { 1, 2, 3, 4 }, 10f, false),          // pukulan popor dalam jeda melee 0,4 s
        ("Hit", "Hurt", new[] { 0, 1 }, 10f, false),
        ("Death", "Dead", Enumerable.Range(0, 4).ToArray(), 5f, false),
        ("Rise", "Dead", new[] { 2, 1, 0 }, 5f, false),
        ("Medkit", "Jump", new[] { 9, 10, 10, 10, 10, 9 }, 10f, false),  // jongkok 0,6 s (PlayerData.medkitKneelDuration)
        ("Grenade", "Attack_2", new[] { 0, 1, 2 }, 10f, false),            // ayunan lengan (tidak ada animasi lempar granat)
        ("Shot", "Shot", Enumerable.Range(0, 12).ToArray(), 12f / shotgunInterval, false), // 12 frame dalam jeda tembak
        ("Reload", "Recharge", Enumerable.Range(0, 12).ToArray(), 8f, true),
    };

    static readonly string[] GunAlias = { "Idle", "Run", "Jump", "Fall" }; // Gun* = klip yang sama (badan penuh)

    static AnimationClip MakeClip(string raider, string name, string sheet, int[] frames, float fps, bool loop)
    {
        string path = AnimDir + "Rex_" + name + ".anim";
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null) { clip = new AnimationClip(); AssetDatabase.CreateAsset(clip, path); }
        clip.frameRate = fps;
        var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        var keys = new ObjectReferenceKeyframe[frames.Length + 1];
        for (int i = 0; i <= frames.Length; i++)
            keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = Frm(raider, sheet, frames[Mathf.Min(i, frames.Length - 1)]) };
        clip.ClearCurves();
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        EditorUtility.SetDirty(clip);
        return clip;
    }

    // ---------- 4. Ujung laras ----------

    // Piksel paling kanan pada Shot frame 0 (sebelum kilatan) = ujung laras. Hasil dalam tile dari pivot (menghadap kanan).
    static Vector2 Muzzle(string shotPath, (int x, int y) pivot)
    {
        var tex = new Texture2D(2, 2);
        tex.LoadImage(File.ReadAllBytes(shotPath));
        int bx = -1, by = 0;
        for (int x = Frame - 1; x >= 0 && bx < 0; x--)
            for (int y = 0; y < Frame; y++) if (tex.GetPixel(x, y).a > 0.5f) { bx = x; by = y; break; }
        Object.DestroyImmediate(tex);
        return new Vector2((bx + 1 - pivot.x) / 32f, (by + 0.5f - pivot.y) / 32f);
    }

    public static string Run()
    {
        var log = new StringBuilder();
        AssetDatabase.Refresh();

        // 1. Impor semua sheet Raider. Letak karakter di dalam frame berbeda per sheet (sheet Shot menggeser karakter ke kiri
        //    untuk memberi ruang kilatan), jadi pivot kaki diukur per sheet dari frame 0 (pose berdiri).
        foreach (var raider in new[] { "Raider_1", "Raider_2", "Raider_3" })
        {
            var parts = new List<string>();
            foreach (var png in Directory.GetFiles(ArtDir + raider, "*.png"))
            {
                string p = png.Replace('\\', '/');
                var pivot = SheetPivot(p, $"{ArtDir}{raider}/Idle.png");
                ImportSheet(p, $"{raider}_{Path.GetFileNameWithoutExtension(png)}", pivot);
                parts.Add($"{Path.GetFileNameWithoutExtension(png)} ({pivot.x},{pivot.y})");
            }
            log.AppendLine($"{raider} pivot kaki px: " + string.Join(", ", parts));
        }

        // 4. Data senjata dan karakter.
        var shotguns = new[] { "Common", "Uncommon", "Rare" }
            .Select(r => AssetDatabase.LoadAssetAtPath<RangedWeaponData>($"{Root}/Data/Weapon_Shotgun_{r}.asset")).ToArray();
        var muzzle = Muzzle(ArtDir + "Raider_1/Shot.png", SheetPivot(ArtDir + "Raider_1/Shot.png", ArtDir + "Raider_1/Idle.png"));
        foreach (var w in shotguns)
        {
            w.aimSprites = new Sprite[5];
            w.aimMuzzles = new Vector2[5];
            w.aimMuzzles[2] = muzzle;
            EditorUtility.SetDirty(w);
        }
        log.AppendLine($"Ujung laras shotgun Rex: ({muzzle.x:0.###}, {muzzle.y:0.###}) tile dari kaki");

        var rex = AssetDatabase.LoadAssetAtPath<CharacterData>(Root + "/Data/Character_Rex.asset");
        rex.weaponLevels = shotguns;
        rex.startingReserveMagazines = 1;
        EditorUtility.SetDirty(rex);
        var melee = AssetDatabase.LoadAssetAtPath<MeleeData>(Root + "/Data/Melee_Machete.asset");
        melee.weaponName = "Pukulan popor";
        EditorUtility.SetDirty(melee);

        // 2. Animator Controller.
        if (!AssetDatabase.IsValidFolder(Root + "/Animations/Rex/Raider")) AssetDatabase.CreateFolder(Root + "/Animations/Rex", "Raider");
        string ctrlPath = AnimDir + "Rex_Raider.controller";
        AssetDatabase.DeleteAsset(ctrlPath);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
        var sm = ctrl.layers[0].stateMachine;
        ctrl.AddParameter(new AnimatorControllerParameter { name = "RunSpeed", type = AnimatorControllerParameterType.Float, defaultFloat = 1f });
        var clips = RexClips(shotguns[0].fireInterval);
        var made = new Dictionary<string, AnimationClip>();
        foreach (var (state, sheet, f, fps, loop) in clips)
        {
            made[state] = MakeClip("Raider_1", state, sheet, f, fps, loop);
            var st = sm.AddState(state);
            st.motion = made[state];
            if (state == "Idle") sm.defaultState = st;
            if (state == "Run") { st.speedParameterActive = true; st.speedParameter = "RunSpeed"; }
        }
        foreach (var a in GunAlias)
        {
            var st = sm.AddState("Gun" + a);
            st.motion = made[a];
            if (a == "Run") { st.speedParameterActive = true; st.speedParameter = "RunSpeed"; }
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(ctrlPath);
        ctrl = AssetDatabase.LoadAssetAtPath<AnimatorController>(ctrlPath);
        log.AppendLine("Animasi Rex: " + string.Join(", ", clips.Select(c => $"{c.state} {c.f.Length}f@{c.fps:0.#}")));

        // 3. Prefab.
        var root = PrefabUtility.LoadPrefabContents(PrefabPath);
        var visual = root.transform.Find("Visual");
        visual.localPosition = new Vector3(0f, -1f, 0f); // pivot sprite di kaki; root di tengah badan (collider 1×2)
        var sr = visual.GetComponent<SpriteRenderer>();
        sr.sprite = Frm("Raider_1", "Idle", 0);
        visual.GetComponent<Animator>().runtimeAnimatorController = ctrl;

        float Len(string s) { var c = clips.First(x => x.state == s); return c.f.Length / c.fps; }
        var pa = new SerializedObject(root.GetComponent<PlayerAnimator>());
        pa.FindProperty("fullBodyGun").boolValue = true;
        pa.FindProperty("hitDuration").floatValue = Len("Hit");
        pa.FindProperty("grenadeDuration").floatValue = Len("Grenade");
        pa.ApplyModifiedPropertiesWithoutUndo();

        var pw = new SerializedObject(root.GetComponent<PlayerWeapons>());
        pw.FindProperty("character").objectReferenceValue = rex;
        pw.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        PrefabUtility.UnloadPrefabContents(root);
        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(ctrlPath, ImportAssetOptions.ForceUpdate);
        AssetDatabase.ImportAsset(PrefabPath, ImportAssetOptions.ForceUpdate);
        var check = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath).transform.Find("Visual").GetComponent<Animator>().runtimeAnimatorController;
        log.AppendLine("Controller di prefab: " + (check == null ? "KOSONG (gagal)" : check.name));
        return log.ToString();
    }
}
