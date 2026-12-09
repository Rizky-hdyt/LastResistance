using System.Linq;
using System.Text;
using LastResistance.Enemies;
using LastResistance.Level;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

// NPC penyintas ikut bertarung dan menjatuhkan key item jika gugur (GDD 5.4 revisi 9 Desember 2026), dan Zombie Man
// lebih lambat (Tabel Data 6, usulan 2 tile/detik). Aset dimuat sesudah scene dibuka (OpenScene membuang aset).
public static class BuildNpcFight
{
    const string Root = "Assets/_Project";
    const string Anim = Root + "/Animations/NPC/";
    const string R3 = Root + "/Art/Characters/Raider/Raider_3/";

    static AnimationClip Clip(string name, string sheet, int[] frames, float fps, bool loop)
    {
        var sprites = AssetDatabase.LoadAllAssetsAtPath(R3 + sheet + ".png").OfType<Sprite>().OrderBy(s => s.name).ToArray();
        string path = Anim + name + ".anim";
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null) { clip = new AnimationClip(); AssetDatabase.CreateAsset(clip, path); }
        clip.frameRate = fps;
        var b = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        var keys = frames.Select((f, i) => new ObjectReferenceKeyframe { time = i / fps, value = sprites[f] }).ToList();
        keys.Add(new ObjectReferenceKeyframe { time = frames.Length / fps, value = sprites[frames.Last()] });
        AnimationUtility.SetObjectReferenceCurve(clip, b, keys.ToArray());
        var st = AnimationUtility.GetAnimationClipSettings(clip); st.loopTime = loop; AnimationUtility.SetAnimationClipSettings(clip, st);
        EditorUtility.SetDirty(clip);
        return clip;
    }

    public static string Run()
    {
        var log = new StringBuilder();

        // 1. Data NPC (Tabel Data 9, usulan).
        string dataPath = Root + "/Data/Npc_Survivor.asset";
        var data = AssetDatabase.LoadAssetAtPath<NpcSurvivorData>(dataPath);
        if (data == null) { data = ScriptableObject.CreateInstance<NpcSurvivorData>(); AssetDatabase.CreateAsset(data, dataPath); }
        EditorUtility.SetDirty(data);

        // 2. Animasi terkena dan gugur.
        var hurt = Clip("NPC_Survivor_Hurt", "Hurt", new[] { 0, 1 }, 8f, false);
        var dead = Clip("NPC_Survivor_Dead", "Dead", new[] { 0, 1, 2, 3 }, 8f, false);
        var ctrl = AssetDatabase.LoadAssetAtPath<AnimatorController>(Anim + "NPC_Survivor.controller");
        var sm = ctrl.layers[0].stateMachine;
        foreach (var (n, c) in new[] { ("Hurt", hurt), ("Dead", dead) })
        {
            var st = sm.states.Select(s => s.state).FirstOrDefault(s => s.name == n) ?? sm.AddState(n);
            st.motion = c;
        }
        EditorUtility.SetDirty(ctrl);

        // 3. Zombie Man lebih lambat; animasi jalan ikut diperlambat agar kaki tidak meluncur.
        var zm = AssetDatabase.LoadAssetAtPath<ZombieData>(Root + "/Data/Enemy_ZombieMan.asset");
        float oldSpeed = zm.moveSpeed;
        zm.moveSpeed = 2f;
        EditorUtility.SetDirty(zm);
        var zc = AssetDatabase.LoadAssetAtPath<AnimatorController>(Root + "/Animations/Zombie/ZombieMan.controller");
        var walk = zc.layers[0].stateMachine.states.Select(s => s.state).First(s => s.name == "Walk");
        walk.speed = zm.moveSpeed / 3f; // klip jalan disetel untuk 3 tile/detik
        EditorUtility.SetDirty(zc);
        log.AppendLine($"Zombie Man {oldSpeed} → {zm.moveSpeed} tile/detik, animasi jalan ×{walk.speed:0.##}");
        AssetDatabase.SaveAssets();

        // 4. NPC di tiap level: data + ikon barang jatuh.
        foreach (var s in new[] { "Level1_RuinedCity", "Level2_Factory", "Level3_ContaminatedZone" })
        {
            var scene = EditorSceneManager.OpenScene($"{Root}/Scenes/{s}.unity", OpenSceneMode.Single);
            var d = AssetDatabase.LoadAssetAtPath<NpcSurvivorData>(dataPath);
            var npc = Object.FindAnyObjectByType<NpcSurvivor>();
            var old = npc.transform.Find("BarangJatuh"); if (old != null) Object.DestroyImmediate(old.gameObject);
            var icon = new GameObject("BarangJatuh").AddComponent<SpriteRenderer>();
            icon.transform.SetParent(npc.transform, false);
            icon.transform.localPosition = new Vector3(0f, 0.35f, 0f);
            icon.sortingOrder = 6; icon.enabled = false;
            var so = new SerializedObject(npc);
            so.FindProperty("data").objectReferenceValue = d;
            so.FindProperty("dropIcon").objectReferenceValue = icon;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            log.AppendLine($"{s}: NPC data {(new SerializedObject(npc).FindProperty("data").objectReferenceValue != null)}, ikon barang jatuh");
        }
        return log.ToString();
    }
}
