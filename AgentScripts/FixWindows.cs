using System.Linq;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class FixWindows
{
    public static string Run()
    {
        var s = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Level1_RuinedCity.unity", OpenSceneMode.Single);
        string r = "";
        foreach (var (n, y) in new[] { ("Jendela_118_7", 1.5f), ("Jendela_215_4", 0.5f) })
        {
            var t = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).First(x => x.name == n);
            t.position += new Vector3(0f, y, 0f); r += $"{n} → y {t.position.y} ";
        }
        EditorSceneManager.MarkSceneDirty(s); EditorSceneManager.SaveScene(s);
        return r;
    }
}
