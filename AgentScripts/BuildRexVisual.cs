using System.Linq;
using System.Text;
using LastResistance.Player;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Mengganti kotak placeholder Rex dengan sprite 64 px beranimasi (Idle, Run, Jump, Fall).
public static class BuildRexVisual
{
    const string Root = "Assets/_Project";
    const string SpriteDir = Root + "/Art/Characters/Rex/Prototype64/";
    const string AnimDir = Root + "/Animations/Rex/";
    const string PrefabPath = Root + "/Prefabs/Player_Rex.prefab";

    // Kecepatan frame (frame/detik) – usulan; Art & Audio Guide 2.1 hanya menyebut jumlah frame.
    // Desain B: Jump dan Fall masing-masing 1 frame (sheet lompat desain B tidak ada). Melee ikut dibuat di sini
    // agar state Melee tidak hilang saat controller dibuat ulang.
    static readonly (string name, int frames, float fps, bool loop)[] Clips =
    {
        ("Idle", 4, 6f, true),
        ("Run", 6, 12f, true),
        ("Jump", 1, 10f, false),
        ("Fall", 1, 8f, true),
        ("Melee", 4, 10f, false),
    };

    static AnimationClip MakeClip(string name, int frames, float fps, bool loop)
    {
        string path = AnimDir + "Rex_" + name + ".anim";
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null) { clip = new AnimationClip(); AssetDatabase.CreateAsset(clip, path); }
        clip.frameRate = fps;
        var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        var keys = new ObjectReferenceKeyframe[frames + 1];
        for (int i = 0; i <= frames; i++)
        {
            int f = Mathf.Min(i, frames - 1); // key terakhir menahan frame terakhir agar durasinya penuh
            keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = AssetDatabase.LoadAssetAtPath<Sprite>($"{SpriteDir}Rex_{name}_{f}.png") };
        }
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
        foreach (var (name, frames, fps, loop) in Clips)
        {
            var state = sm.AddState(name);
            state.motion = MakeClip(name, frames, fps, loop);
            if (name == "Idle") sm.defaultState = state;
        }
        log.AppendLine("Animasi: " + string.Join(", ", Clips.Select(c => $"{c.name} {c.frames}f@{c.fps}fps")));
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
        so.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        PrefabUtility.UnloadPrefabContents(root);
        AssetDatabase.SaveAssets();
        // Controller dibuat ulang di path yang sama: paksa impor ulang agar rujukan di prefab tidak terbaca basi (null).
        AssetDatabase.ImportAsset(ctrlPath, ImportAssetOptions.ForceUpdate);
        AssetDatabase.ImportAsset(PrefabPath, ImportAssetOptions.ForceUpdate);
        var check = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath).transform.Find("Visual").GetComponent<Animator>().runtimeAnimatorController;
        log.AppendLine("Cek controller di prefab: " + (check == null ? "KOSONG (gagal)" : check.name));
        log.AppendLine("Prefab Player_Rex: sprite Rex + Animator + PlayerAnimator (kotak dan FacingMarker dihapus)");
        return log.ToString();
    }
}
