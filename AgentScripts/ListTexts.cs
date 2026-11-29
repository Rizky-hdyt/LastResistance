using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Daftar semua teks (UI Text dan TextMesh) di scene build, untuk mencari tulisan yang perlu dihapus.
public static class ListTexts
{
    static string PathOf(Transform t) { var s = t.name; while (t.parent != null) { t = t.parent; s = t.name + "/" + s; } return s; }

    public static string Run()
    {
        var sb = new StringBuilder();
        foreach (var sc in EditorBuildSettings.scenes)
        {
            if (!sc.enabled) continue;
            var scene = EditorSceneManager.OpenScene(sc.path, OpenSceneMode.Single);
            sb.AppendLine("== " + sc.path);
            foreach (var t in Object.FindObjectsByType<Text>(FindObjectsInactive.Include))
                sb.AppendLine($"[UI{(t.gameObject.activeInHierarchy ? "" : ",off")}] {PathOf(t.transform)} :: {t.text.Replace("\n", " | ")}");
            foreach (var t in Object.FindObjectsByType<TextMesh>(FindObjectsInactive.Include))
                if (t.text != "[E]") sb.AppendLine($"[TM{(t.gameObject.activeInHierarchy ? "" : ",off")}] {PathOf(t.transform)} :: {t.text.Replace("\n", " | ")}");
        }
        return sb.ToString();
    }
}
