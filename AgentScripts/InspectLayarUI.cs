using System.Linq;
using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;
// Susunan UI layar Pilih Map, Ranking, dan panel Pause/Area Result di Level 1 (hanya membaca).
public static class InspectLayarUI
{
    static StringBuilder sb;
    public static string Run()
    {
        sb = new StringBuilder();
        foreach (var scene in new[] { "LevelSelect", "Ranking" })
        {
            EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{scene}.unity");
            sb.AppendLine("== " + scene + ": " + string.Join(", ", UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects().Select(g => g.name)));
            foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include)) Dump(c.transform, 0, 3);
        }
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/Level1_RuinedCity.unity");
        foreach (var t in new[] { typeof(LastResistance.UI.PauseMenu), typeof(LastResistance.UI.AreaResultPanel) })
        {
            var c = (Component)Object.FindAnyObjectByType(t, FindObjectsInactive.Include);
            sb.AppendLine($"== Level1 {t.Name} di {Path(c.transform)}");
            Dump(c.transform, 0, 4);
        }
        return sb.ToString();
    }
    static void Dump(Transform t, int d, int max)
    {
        var rt = t as RectTransform;
        string comps = string.Join(",", t.GetComponents<Component>().Where(c => !(c is RectTransform) && !(c is CanvasRenderer)).Select(c => c.GetType().Name));
        sb.AppendLine($"{new string(' ', d * 2)}{t.name} [{comps}] {(rt != null ? $"pos {rt.anchoredPosition} size {rt.sizeDelta}" : "")} {(t.gameObject.activeSelf ? "" : "(nonaktif)")}");
        if (d < max) foreach (Transform ch in t) Dump(ch, d + 1, max);
    }
    static string Path(Transform t) => t.parent == null ? t.name : Path(t.parent) + "/" + t.name;
}
