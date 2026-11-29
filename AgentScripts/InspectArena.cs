using System.Linq;
using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;
// Cetak isi segmen S6 (arena boss) dan objek level penting: posisi, collider, layer.
public static class InspectArena
{
    public static string Run()
    {
        var sb = new StringBuilder();
        var level = GameObject.Find("Level");
        foreach (Transform seg in level.transform) sb.Append(seg.name + " ");
        sb.AppendLine();
        var s6 = level.transform.Find("S6_ArenaBoss");
        foreach (Transform t in s6)
        {
            var col = t.GetComponent<Collider2D>();
            sb.AppendLine($"{t.name} pos={t.position} layer={LayerMask.LayerToName(t.gameObject.layer)} col={(col ? col.GetType().Name + " " + col.bounds.min + "-" + col.bounds.max + (col.isTrigger ? " trig" : "") : "-")} comps={string.Join(",", t.GetComponents<Component>().Select(c => c.GetType().Name))}");
        }
        var cam = Object.FindAnyObjectByType<LastResistance.Core.CameraFollow>();
        var so = new UnityEditor.SerializedObject(cam);
        sb.AppendLine($"Camera bounds use={so.FindProperty("useBounds").boolValue} min={so.FindProperty("boundsMin").vector2Value} max={so.FindProperty("boundsMax").vector2Value}");
        foreach (var cp in Object.FindObjectsByType<LastResistance.Lives.Checkpoint>(FindObjectsInactive.Include)) sb.Append($"{cp.name}@{cp.transform.position.x} ");
        sb.AppendLine();
        sb.AppendLine("Layers: " + string.Join(", ", Enumerable.Range(0, 32).Where(i => LayerMask.LayerToName(i) != "").Select(i => i + "=" + LayerMask.LayerToName(i))));
        sb.AppendLine("Sorting layers: " + string.Join(", ", SortingLayer.layers.Select(l => l.name)));
        return sb.ToString();
    }
}
