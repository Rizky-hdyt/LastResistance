using System.Linq;
using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class FindComps
{
    // Cari objek di scene yang namanya atau nama komponennya mengandung salah satu kata.
    public static string Run(string words)
    {
        var w = words.Split(',');
        var scene = EditorSceneManager.GetActiveScene();
        var sb = new StringBuilder();
        foreach (var t in scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)))
        {
            var comps = t.GetComponents<Component>().Where(c => c != null).Select(c => c.GetType().Name).ToArray();
            if (!w.Any(x => t.name.Contains(x) || comps.Any(c => c.Contains(x)))) continue;
            string path = t.name; for (var p = t.parent; p != null; p = p.parent) path = p.name + "/" + path;
            var sr = t.GetComponent<SpriteRenderer>();
            sb.AppendLine($"{path} ({t.position.x:0.##},{t.position.y:0.##}) {string.Join(",", comps.Where(c => c != "Transform"))} {(sr != null ? $"[{sr.sprite?.name} b={sr.bounds.size}]" : "")}");
        }
        return sb.ToString();
    }
}
