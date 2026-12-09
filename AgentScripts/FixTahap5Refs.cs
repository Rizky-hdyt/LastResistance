using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using LastResistance.Player;
using LastResistance.UI;
// Catatan: EditorSceneManager.OpenScene (Single) membuang aset yang tidak dipakai scene, jadi aset dimuat SESUDAH scene dibuka.
public static class FixTahap5Refs
{
    static CharacterData Load(string n) => AssetDatabase.LoadAssetAtPath<CharacterData>($"Assets/_Project/Data/Character_{n}.asset");

    public static string Run()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/CharacterSelect.unity", OpenSceneMode.Single);
        var p = new SerializedObject(Object.FindAnyObjectByType<CharacterSelectMenu>());
        var arr = p.FindProperty("characters"); arr.arraySize = 2;
        arr.GetArrayElementAtIndex(0).objectReferenceValue = Load("Rex"); arr.GetArrayElementAtIndex(1).objectReferenceValue = Load("Kai");
        p.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);

        var root = PrefabUtility.LoadPrefabContents("Assets/_Project/Prefabs/Player_Rex.prefab");
        var ap = new SerializedObject(root.GetComponent<PlayerCharacterApplier>());
        ap.FindProperty("defaultCharacter").objectReferenceValue = Load("Rex"); ap.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.SaveAsPrefabAsset(root, "Assets/_Project/Prefabs/Player_Rex.prefab"); PrefabUtility.UnloadPrefabContents(root);

        scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/CharacterSelect.unity", OpenSceneMode.Single);
        var chk = new SerializedObject(Object.FindAnyObjectByType<CharacterSelectMenu>()).FindProperty("characters");
        var pf = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Player_Rex.prefab").GetComponent<PlayerCharacterApplier>();
        var kai = Load("Kai");
        return $"scene: {chk.GetArrayElementAtIndex(0).objectReferenceValue}, {chk.GetArrayElementAtIndex(1).objectReferenceValue} | prefab default {new SerializedObject(pf).FindProperty("defaultCharacter").objectReferenceValue} | kai melee {kai.melee} senjata {kai.weaponLevels[0]}";
    }
}
