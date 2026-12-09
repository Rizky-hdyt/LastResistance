using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using LastResistance.Inventory;
using LastResistance.Level;
public static class FixKeyRefs
{
    public static string Run()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Level1_RuinedCity.unity", OpenSceneMode.Single);
        var key = AssetDatabase.LoadAssetAtPath<ItemData>("Assets/_Project/Data/Items/Item_Key_GerbangKota.asset");
        string path = AssetDatabase.GetAssetPath(key);
        bool persistent = EditorUtility.IsPersistent(key);
        var npc = Object.FindAnyObjectByType<NpcSurvivor>();
        var gate = Object.FindAnyObjectByType<KeyGate>();
        var so1 = new SerializedObject(npc); so1.FindProperty("reward").objectReferenceValue = key; so1.ApplyModifiedPropertiesWithoutUndo();
        var so2 = new SerializedObject(gate); so2.FindProperty("key").objectReferenceValue = key; so2.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Level1_RuinedCity.unity", OpenSceneMode.Single);
        var r1 = new SerializedObject(Object.FindAnyObjectByType<NpcSurvivor>()).FindProperty("reward").objectReferenceValue;
        var r2 = new SerializedObject(Object.FindAnyObjectByType<KeyGate>()).FindProperty("key").objectReferenceValue;
        return $"asset {path} persistent {persistent}; setelah muat ulang: npc {r1}, gate {r2}";
    }
}
