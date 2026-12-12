using System.Linq;
using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;

// Cetak hierarki scene sampai kedalaman tertentu beserta komponennya. Tidak mengubah scene.
public static class InspectSceneRoots
{
    public static string Run(string scenePath, int depth)
    {
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        var sb = new StringBuilder();
        foreach (var g in scene.GetRootGameObjects()) Dump(g.transform, 0, depth, sb);
        return sb.ToString();
    }

    static void Dump(Transform t, int d, int max, StringBuilder sb)
    {
        var comps = t.GetComponents<Component>().Where(c => c != null && !(c is Transform)).Select(c => c.GetType().Name);
        sb.Append(new string(' ', d * 2)).Append(t.name).Append(t.gameObject.activeSelf ? "" : " (off)")
          .Append(" [").Append(string.Join(",", comps)).Append("] ch=").Append(t.childCount).Append('\n');
        if (d + 1 >= max) return;
        foreach (Transform c in t) Dump(c, d + 1, max, sb);
    }
}
