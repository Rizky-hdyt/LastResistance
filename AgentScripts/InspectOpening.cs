using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class InspectOpening
{
    public static string Run()
    {
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/Cutscene_Opening.unity", OpenSceneMode.Single);
        var cp = Object.FindAnyObjectByType<LastResistance.Core.CutscenePlayer>();
        var so = new SerializedObject(cp);
        var panels = so.FindProperty("panels");
        var sb = new StringBuilder();
        for (int i = 0; i < panels.arraySize; i++)
        {
            var p = panels.GetArrayElementAtIndex(i);
            var root = p.FindPropertyRelative("root").objectReferenceValue as GameObject;
            var lines = p.FindPropertyRelative("lines");
            sb.Append($"#{i} root {root?.name} pos {root?.transform.position} sprites [{string.Join(",", root.GetComponentsInChildren<SpriteRenderer>(true).Select(s => s.sprite?.name).Distinct().Take(8))}] lines {lines.arraySize}: {(lines.arraySize > 0 ? lines.GetArrayElementAtIndex(0).stringValue : "")} | pan {p.FindPropertyRelative("pan").floatValue} zoom {p.FindPropertyRelative("zoomEnd").floatValue} voice {p.FindPropertyRelative("voice").arraySize}\n");
        }
        sb.Append($"next {so.FindProperty("nextScene").stringValue}, title {so.FindProperty("title").objectReferenceValue}");
        return sb.ToString();
    }
}
