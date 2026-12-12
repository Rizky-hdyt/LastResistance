using System.Linq;
using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;

// Cetak anak langsung beberapa grup di bawah Level (nama, posisi dunia, komponen) dan isi Global Light. Tidak mengubah scene.
public static class InspectGroups
{
    public static string Run(string scenePath, string groupsCsv)
    {
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        var sb = new StringBuilder();
        var all = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToList();
        var light = all.FirstOrDefault(t => t.name == "Global Light 2D");
        if (light != null)
        {
            var l = light.GetComponent<UnityEngine.Rendering.Universal.Light2D>();
            sb.Append($"GlobalLight color={l.color} intensity={l.intensity}\n");
        }
        foreach (var g in groupsCsv.Split(','))
        {
            var t = all.FirstOrDefault(x => x.name == g && x.parent != null && x.parent.name == "Level");
            if (t == null) { sb.Append($"! {g} tidak ada\n"); continue; }
            sb.Append($"== {g}\n");
            foreach (Transform c in t)
            {
                var comps = c.GetComponents<Component>().Where(x => x != null && !(x is Transform)).Select(x => x.GetType().Name);
                var sr = c.GetComponent<SpriteRenderer>();
                sb.Append($"  {c.name} @({c.position.x:0.##},{c.position.y:0.##}) [{string.Join(",", comps)}]{(sr != null && sr.sprite != null ? " spr=" + sr.sprite.name : "")} ch={c.childCount}\n");
            }
        }
        return sb.ToString();
    }
}
