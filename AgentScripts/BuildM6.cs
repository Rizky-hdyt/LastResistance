using System.Linq;
using System.Text;
using LastResistance.Enemies;
using LastResistance.Player;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

// M6 – Musuh: 3 Mutant di S2 (satu per satu, lalu dua bersamaan; Level Design Document 1.2).
public static class BuildM6
{
    const string Root = "Assets/_Project";
    const string ScenePath = Root + "/Scenes/Level1_RuinedCity.unity";
    const string Sprites = Root + "/Art/Enemies/Mutant/Prototype72/";
    const string AnimDir = Root + "/Animations/Mutant/";
    const int GroundLayer = 6, EnemyLayer = 8;
    // Posisi kaki Mutant (tile). Puing S2 di x 58, 69, 79.
    static readonly float[] MutantX = { 64f, 84f, 86f };

    // Kecepatan frame (USULAN; Art & Audio Guide 3 hanya menyebut daftar animasi).
    static readonly (string state, string prefix, int[] frames, float fps, bool loop)[] Clips =
    {
        ("Idle", "Idle", new[] { 0, 1, 2, 3 }, 6f, true),
        ("Walk", "Walk", new[] { 0, 1, 2, 3, 4, 5 }, 10f, true),
        ("Telegraph", "Attack", new[] { 0 }, 1f, true),
        ("Lunge", "Attack", new[] { 1, 2 }, 8f, false),   // 2 frame = 0,25 s (lama terjangan)
        ("Death", "Death", new[] { 0, 1, 2, 3, 4 }, 10f, false),
    };

    static void SetRefs(Object target, params (string prop, Object value)[] refs)
    {
        var so = new SerializedObject(target);
        foreach (var (prop, value) in refs) so.FindProperty(prop).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    public static string Run()
    {
        var log = new StringBuilder();

        // Data
        string dataPath = Root + "/Data/Enemy_Mutant.asset";
        var data = AssetDatabase.LoadAssetAtPath<MutantData>(dataPath);
        if (data == null) { data = ScriptableObject.CreateInstance<MutantData>(); AssetDatabase.CreateAsset(data, dataPath); }
        data.hpMultiplier = 1f; data.moveSpeed = 3f; data.sightRange = 8f; data.lungeDistance = 2f; data.clawRange = 1.5f;
        data.telegraphTime = 0.4f; data.attackCooldown = 1.2f;
        data.rageHpFraction = 0.2f; data.rageMoveSpeed = 4.5f; data.rageTelegraphTime = 0.3f; data.rageAttackCooldown = 0.8f;
        data.lungeDuration = 0.25f; data.hitFlashTime = 0.1f;
        data.maxClimbHeight = 2f; data.climbClearance = 0.25f; // GDD 5.1 (revisi) + usulan
        EditorUtility.SetDirty(data);
        log.AppendLine("Enemy_Mutant: Tabel Data 6 + usulan (terjangan 0,25 s, kilasan 0,1 s)");

        // Animasi
        if (!AssetDatabase.IsValidFolder(Root + "/Animations/Mutant")) AssetDatabase.CreateFolder(Root + "/Animations", "Mutant");
        string ctrlPath = AnimDir + "Mutant.controller";
        AssetDatabase.DeleteAsset(ctrlPath);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
        var sm = ctrl.layers[0].stateMachine;
        foreach (var (state, prefix, frames, fps, loop) in Clips)
        {
            string clipPath = AnimDir + "Mutant_" + state + ".anim";
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
            if (clip == null) { clip = new AnimationClip(); AssetDatabase.CreateAsset(clip, clipPath); }
            clip.frameRate = fps;
            var keys = new ObjectReferenceKeyframe[frames.Length + 1];
            for (int i = 0; i <= frames.Length; i++)
                keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = AssetDatabase.LoadAssetAtPath<Sprite>($"{Sprites}Mutant_{prefix}_{frames[Mathf.Min(i, frames.Length - 1)]}.png") };
            AnimationUtility.SetObjectReferenceCurve(clip, EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite"), keys);
            var st = AnimationUtility.GetAnimationClipSettings(clip); st.loopTime = loop; AnimationUtility.SetAnimationClipSettings(clip, st);
            EditorUtility.SetDirty(clip);
            var s = sm.AddState(state); s.motion = clip;
            if (state == "Idle") sm.defaultState = s;
        }
        log.AppendLine("Animasi Mutant: " + string.Join(", ", Clips.Select(c => $"{c.state} {c.frames.Length}f@{c.fps}")));

        // Prefab
        var playerData = AssetDatabase.LoadAssetAtPath<PlayerData>(Root + "/Data/PlayerData.asset");
        var go = new GameObject("Mutant") { layer = EnemyLayer };
        var body = go.AddComponent<Rigidbody2D>();
        body.freezeRotation = true;
        body.gravityScale = playerData.JumpGravity / Mathf.Abs(Physics2D.gravity.y); // gravitasi sama dengan pemain
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.sleepMode = RigidbodySleepMode2D.NeverSleep;
        body.sharedMaterial = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(Root + "/Settings/NoFriction.physicsMaterial2D");
        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.9f, 2.15f); col.offset = new Vector2(0f, 1.1f); // tinggi 2,25 tile (GDD 7.2), kaki di pivot
        var trig = go.AddComponent<BoxCollider2D>();
        trig.isTrigger = true; trig.size = new Vector2(0.8f, 2f); trig.offset = new Vector2(0f, 1.05f);

        var visual = new GameObject("Visual") { layer = EnemyLayer };
        visual.transform.SetParent(go.transform, false);
        var sr = visual.AddComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Sprites + "Mutant_Idle_0.png");
        sr.sortingOrder = 9;
        var anim = visual.AddComponent<Animator>();
        anim.runtimeAnimatorController = ctrl;

        var m = go.AddComponent<Mutant>();
        SetRefs(m, ("data", data), ("bodyCollider", col), ("contactTrigger", trig), ("visual", visual.transform), ("sprite", sr), ("animator", anim));
        var so = new SerializedObject(m); so.FindProperty("sightBlockers").intValue = 1 << GroundLayer; so.ApplyModifiedPropertiesWithoutUndo();

        if (!AssetDatabase.IsValidFolder(Root + "/Prefabs/Enemies")) AssetDatabase.CreateFolder(Root + "/Prefabs", "Enemies");
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, Root + "/Prefabs/Enemies/Mutant.prefab");
        Object.DestroyImmediate(go);
        log.AppendLine("Prefab: Enemies/Mutant (layer Enemy, collider 0,9 × 2,15, trigger sentuhan)");

        // Scene
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var s2 = GameObject.Find("Level/S2_Mutant").transform;
        foreach (var old in s2.GetComponentsInChildren<Mutant>(true).Select(x => x.gameObject).ToArray()) Object.DestroyImmediate(old);
        for (int i = 0; i < MutantX.Length; i++)
        {
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, s2);
            inst.name = $"Mutant_{i + 1}";
            inst.transform.position = new Vector3(MutantX[i], 0.02f, 0f);
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        log.AppendLine("Scene S2: Mutant_1 x=64 (sendirian), Mutant_2 x=84 dan Mutant_3 x=86 (bersamaan)");
        return log.ToString();
    }
}
