using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class InspectLevelEnd
{
    public static string Run(float minX, float maxX, int depth)
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Level1_RuinedCity.unity", OpenSceneMode.Single);
        var sb = new StringBuilder();
        foreach (var root in scene.GetRootGameObjects())
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
            {
                int d = 0; for (var p = t; p.parent != null; p = p.parent) d++;
                if (d > depth) continue;
                var comps = t.GetComponents<Component>().Where(c => c != null && !(c is Transform)).Select(c => c.GetType().Name).ToArray();
                bool interesting = comps.Any(c => !c.Contains("SpriteRenderer") && !c.Contains("Collider") && !c.Contains("Light") && !c.Contains("Tilemap") && !c.Contains("Rigidbody"));
                if (t.position.x < minX || t.position.x > maxX) { if (d == 0) sb.AppendLine($"[root] {t.name} {t.position.x:0.#}"); continue; }
                if (!interesting && d > 0) continue;
                sb.AppendLine($"{new string(' ', d * 2)}{t.name} ({t.position.x:0.##},{t.position.y:0.##}) {(t.gameObject.activeSelf ? "" : "[off] ")}{string.Join(",", comps)}");
            }
        return sb.ToString();
    }
}
