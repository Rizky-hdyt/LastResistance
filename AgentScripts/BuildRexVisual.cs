using System.Linq;
using System.Text;
using LastResistance.Player;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Sprite dan animasi Rex dari pixel art baru (Art/Characters/Rex/Pixel, hasil ExtractRexGif.ps1 + ProcessRexPixel.cs),
// plus lengan pistol yang diputar di bahu (Art & Audio Guide 2.1).
public static class BuildRexVisual
{
    const string Root = "Assets/_Project";
    const string SpriteDir = Root + "/Art/Characters/Rex/Pixel/";
    const string AnimDir = Root + "/Animations/Rex/";
    const string PrefabPath = Root + "/Prefabs/Player_Rex.prefab";

    // Kecepatan frame sesuai Art & Audio Guide 2.1 (idle 6, lari 12, lompat 10, jatuh 8).
    // Lompat dan jatuh diambil dari GIF "lompat di tempat": frame 3–4 naik, 5–6 turun.
    // Melee: 4 frame terakhir ayunan (3–6) dalam jeda melee 0,4 detik = 10 frame per detik (Art & Audio Guide 2.1).
    // Frame 1–2 (angkat parang) dilewati agar tebasan terlihat segera setelah klik, karena damage terjadi saat klik.
    static readonly (string clip, string source, int[] frames, float fps, bool loop)[] Clips =
    {
        ("Idle", "Idle", Enumerable.Range(0, 9).ToArray(), 6f, true),
        ("Run", "Run", Enumerable.Range(0, 8).ToArray(), 12f, true),
        ("Jump", "Jump", new[] { 3, 4 }, 10f, false),
        ("Fall", "Jump", new[] { 5, 6 }, 8f, false),
        ("Melee", "Melee", new[] { 3, 4, 5, 6 }, 10f, false),
        // Versi memegang senjata tembak: badan tanpa lengan depan (ProcessRexGunBody), lengan bidik terpisah.
        ("GunIdle", "GunIdle", Enumerable.Range(0, 9).ToArray(), 6f, true),
        ("GunRun", "GunRun", Enumerable.Range(0, 8).ToArray(), 12f, true),
        ("GunJump", "GunJump", new[] { 3, 4 }, 10f, false),
        ("GunFall", "GunJump", new[] { 5, 6 }, 8f, false),
        // Aksi (kecepatan usulan): terkena serangan 2 frame puncak hentakan (0,2 s, Art & Audio Guide 2.1: 2 frame);
        // mati 7 frame × 0,2 s = PlayerData.deathDuration; bangun dari berlutut 3 frame × 0,2 s = respawnRiseDuration;
        // medkit: jongkok sekali = PlayerData.medkitKneelDuration, lalu berdiri; granat 7 frame.
        ("Hit", "Hit", new[] { 2, 3 }, 10f, false),
        ("Death", "Death", Enumerable.Range(0, 7).ToArray(), 5f, false),
        ("Rise", "Rise", new[] { 3, 4, 5 }, 5f, false),
        ("Medkit", "Medkit", new[] { 1, 2, 3, 4, 5, 6 }, 10f, false), // jongkok membuka dan memakai medkit sekali (0,6 s)
        ("Grenade", "Grenade", Enumerable.Range(0, 7).ToArray(), 10f, false),
    };

    // Ikon medkit 9×9 px: kotak putih berbingkai gelap dengan palang merah.
    static Sprite MedkitIcon()
    {
        string path = Root + "/Art/UI/Prototype/Icon_MedkitCross.png";
        var tex = new Texture2D(9, 9, TextureFormat.RGBA32, false);
        var dark = new Color32(30, 24, 30, 255); var white = new Color32(232, 226, 214, 255); var red = new Color32(200, 40, 36, 255);
        for (int y = 0; y < 9; y++)
            for (int x = 0; x < 9; x++)
            {
                bool edge = x == 0 || y == 0 || x == 8 || y == 8;
                bool corner = (x == 0 || x == 8) && (y == 0 || y == 8);
                bool cross = (x >= 3 && x <= 5 && y >= 2 && y <= 6) || (y >= 3 && y <= 5 && x >= 2 && x <= 6);
                tex.SetPixel(x, y, corner ? new Color32(0, 0, 0, 0) : edge ? dark : cross ? red : white);
            }
        System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path);
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        ti.textureType = TextureImporterType.Sprite; ti.spritePixelsPerUnit = 32; ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed; ti.mipmapEnabled = false;
        ti.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static AnimationClip MakeClip(string name, string source, int[] frames, float fps, bool loop)
    {
        string path = AnimDir + "Rex_" + name + ".anim";
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null) { clip = new AnimationClip(); AssetDatabase.CreateAsset(clip, path); }
        clip.frameRate = fps;
        var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        var keys = new ObjectReferenceKeyframe[frames.Length + 1];
        for (int i = 0; i <= frames.Length; i++)
        {
            int f = frames[Mathf.Min(i, frames.Length - 1)]; // key terakhir menahan frame terakhir agar durasinya penuh
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{SpriteDir}Rex_{source}_{f}.png");
            if (sprite == null) throw new System.Exception("Sprite tidak ada: " + source + " " + f);
            keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = sprite };
        }
        clip.ClearCurves();
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        EditorUtility.SetDirty(clip);
        return clip;
    }

    public static string Run()
    {
        var log = new StringBuilder();
        if (!AssetDatabase.IsValidFolder(Root + "/Animations/Rex")) AssetDatabase.CreateFolder(Root + "/Animations", "Rex");

        string ctrlPath = AnimDir + "Rex.controller";
        AssetDatabase.DeleteAsset(ctrlPath);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
        var sm = ctrl.layers[0].stateMachine;
        // Pengali kecepatan lari: −1 = langkah mundur (menembak ke belakang sambil bergerak).
        ctrl.AddParameter(new AnimatorControllerParameter { name = "RunSpeed", type = AnimatorControllerParameterType.Float, defaultFloat = 1f });
        foreach (var (name, source, frames, fps, loop) in Clips)
        {
            var state = sm.AddState(name);
            state.motion = MakeClip(name, source, frames, fps, loop);
            if (name == "Idle") sm.defaultState = state;
            if (name == "Run" || name == "GunRun") { state.speedParameterActive = true; state.speedParameter = "RunSpeed"; }
        }
        log.AppendLine("Animasi: " + string.Join(", ", Clips.Select(c => $"{c.clip} {c.frames.Length}f@{c.fps}fps")));
        // Simpan dulu lalu muat ulang dari path: rujukan ke controller yang baru dibuat ulang bisa hilang saat prefab disimpan.
        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(ctrlPath);
        ctrl = AssetDatabase.LoadAssetAtPath<AnimatorController>(ctrlPath);

        var root = PrefabUtility.LoadPrefabContents(PrefabPath);
        var visual = root.transform.Find("Visual");
        var marker = visual.Find("FacingMarker");
        if (marker != null) Object.DestroyImmediate(marker.gameObject);
        visual.localScale = Vector3.one;
        visual.localPosition = new Vector3(0f, -1f, 0f); // pivot sprite di kaki; root di tengah badan (collider 1×2)
        var sr = visual.GetComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteDir + "Rex_Idle_0.png");
        sr.color = Color.white;
        var anim = visual.GetComponent<Animator>();
        if (anim == null) anim = visual.gameObject.AddComponent<Animator>();
        anim.runtimeAnimatorController = ctrl;

        var pa = root.GetComponent<PlayerAnimator>();
        if (pa == null) pa = root.AddComponent<PlayerAnimator>();
        var so = new SerializedObject(pa);
        so.FindProperty("movement").objectReferenceValue = root.GetComponent<PlayerMovement>();
        so.FindProperty("animator").objectReferenceValue = anim;
        so.FindProperty("health").objectReferenceValue = root.GetComponent<LastResistance.Health.PlayerHealth>();
        so.FindProperty("facing").objectReferenceValue = root.GetComponent<PlayerFacing>();
        float ClipLength(string n) { var c = Clips.First(x => x.clip == n); return c.frames.Length / c.fps; }
        so.FindProperty("hitDuration").floatValue = ClipLength("Hit");
        so.FindProperty("grenadeDuration").floatValue = ClipLength("Grenade");
        so.ApplyModifiedPropertiesWithoutUndo();

        // Lengan + pistol: berputar di bahu. Posisi bahu dan ujung laras diukur oleh ProcessRexPixel.
        var m = EditorPrefs.GetString("LR.RexArm", "").Split(';').Select(float.Parse).ToArray();
        var pivot = root.transform.Find("AimPivot");
        pivot.localPosition = new Vector3(0f, -1f + m[1], 0f); // bahu tepat di tengah badan (selisih x < 1 px)
        var gun = pivot.Find("Gun");
        gun.localPosition = Vector3.zero;
        var gunSr = gun.GetComponent<SpriteRenderer>();
        gunSr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteDir + "Rex_Arm_Pistol.png");
        gunSr.sortingOrder = sr.sortingOrder + 1;
        pivot.Find("Muzzle").localPosition = new Vector3(m[2], m[3], 0f);
        log.AppendLine($"Lengan pistol: bahu {pivot.localPosition.y:0.###} dari tengah badan, ujung laras ({m[2]:0.###}, {m[3]:0.###})");

        // Bahu mengikuti sprite badan bersenjata yang sedang tampil (naik-turun saat napas dan lari).
        var map = System.IO.File.ReadAllLines("AgentScripts/_rex_shoulders.txt").Select(l => l.Split(';')).ToArray();
        var anchor = root.GetComponent<ShoulderAnchor>();
        if (anchor == null) anchor = root.AddComponent<ShoulderAnchor>();
        var aso = new SerializedObject(anchor);
        aso.FindProperty("body").objectReferenceValue = sr;
        aso.FindProperty("aimPivot").objectReferenceValue = pivot;
        aso.FindProperty("defaultShoulder").vector2Value = new Vector2(m[0], m[1]);
        var sp = aso.FindProperty("sprites"); var sh = aso.FindProperty("shoulders");
        sp.arraySize = map.Length; sh.arraySize = map.Length;
        for (int i = 0; i < map.Length; i++)
        {
            sp.GetArrayElementAtIndex(i).objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>(map[i][0]);
            sh.GetArrayElementAtIndex(i).vector2Value = new Vector2(float.Parse(map[i][1]), float.Parse(map[i][2]));
        }
        aso.ApplyModifiedPropertiesWithoutUndo();
        log.AppendLine($"ShoulderAnchor: {map.Length} sprite badan bersenjata");

        // Medkit (GDD A.4): komponen + bar progres dengan ikon palang di atas kepala (di atas bar reload).
        var medkit = root.GetComponent<PlayerMedkit>();
        if (medkit == null) medkit = root.AddComponent<PlayerMedkit>();
        var mso = new SerializedObject(medkit);
        mso.FindProperty("data").objectReferenceValue = AssetDatabase.LoadAssetAtPath<PlayerData>(Root + "/Data/PlayerData.asset");
        mso.FindProperty("health").objectReferenceValue = root.GetComponent<LastResistance.Health.PlayerHealth>();
        mso.FindProperty("movement").objectReferenceValue = root.GetComponent<PlayerMovement>();
        mso.FindProperty("playerAnimator").objectReferenceValue = pa;
        mso.ApplyModifiedPropertiesWithoutUndo();
        var oldBar = root.transform.Find("MedkitBar"); if (oldBar != null) Object.DestroyImmediate(oldBar.gameObject);
        var square = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/_Placeholder/Square32.png");
        var bar = new GameObject("MedkitBar") { layer = root.layer };
        bar.transform.SetParent(root.transform, false);
        bar.transform.localPosition = new Vector3(0.08f, 1.55f, 0f);
        var bgGo = new GameObject("BG") { layer = root.layer }; bgGo.transform.SetParent(bar.transform, false);
        bgGo.transform.localScale = new Vector3(1.06f, 0.18f, 1f);
        var bgSr = bgGo.AddComponent<SpriteRenderer>(); bgSr.sprite = square; bgSr.color = new Color(0.08f, 0.07f, 0.09f, 0.85f); bgSr.sortingOrder = 20;
        var fillGo = new GameObject("Fill") { layer = root.layer }; fillGo.transform.SetParent(bar.transform, false);
        fillGo.transform.localScale = new Vector3(1f, 0.1f, 1f);
        var fillSr = fillGo.AddComponent<SpriteRenderer>(); fillSr.sprite = square; fillSr.color = new Color(0.45f, 0.85f, 0.35f); fillSr.sortingOrder = 21;
        var iconGo = new GameObject("Icon") { layer = root.layer }; iconGo.transform.SetParent(bar.transform, false);
        iconGo.transform.localPosition = new Vector3(-0.72f, 0f, 0f);
        var iconSr = iconGo.AddComponent<SpriteRenderer>(); iconSr.sprite = MedkitIcon(); iconSr.sortingOrder = 22;
        var mb = bar.AddComponent<LastResistance.UI.MedkitBar>();
        var bso = new SerializedObject(mb);
        bso.FindProperty("medkit").objectReferenceValue = medkit;
        bso.FindProperty("background").objectReferenceValue = bgSr;
        bso.FindProperty("icon").objectReferenceValue = iconSr;
        bso.FindProperty("fill").objectReferenceValue = fillGo.transform;
        bso.ApplyModifiedPropertiesWithoutUndo();
        log.AppendLine("PlayerMedkit + MedkitBar (ikon palang) di atas kepala");

        PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        PrefabUtility.UnloadPrefabContents(root);
        AssetDatabase.SaveAssets();
        // Controller dibuat ulang di path yang sama: paksa impor ulang agar rujukan di prefab tidak terbaca basi (null).
        AssetDatabase.ImportAsset(ctrlPath, ImportAssetOptions.ForceUpdate);
        AssetDatabase.ImportAsset(PrefabPath, ImportAssetOptions.ForceUpdate);
        var check = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath).transform.Find("Visual").GetComponent<Animator>().runtimeAnimatorController;
        log.AppendLine("Cek controller di prefab: " + (check == null ? "KOSONG (gagal)" : check.name));
        return log.ToString();
    }
}
