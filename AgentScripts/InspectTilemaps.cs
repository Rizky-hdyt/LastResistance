using System.Linq;
using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;
public static class InspectTilemaps
{
    public static string Run()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Level1_RuinedCity.unity", OpenSceneMode.Single);
        var sb = new StringBuilder();
        foreach (var tm in Object.FindObjectsByType<Tilemap>(FindObjectsInactive.Include))
        {
            string path = tm.name; for (var p = tm.transform.parent; p != null; p = p.parent) path = p.name + "/" + path;
            var list = new System.Collections.Generic.List<TileBase>(); foreach (var p in tm.cellBounds.allPositionsWithin) list.Add(tm.GetTile(p)); var tiles = list.Where(t => t != null).GroupBy(t => t.name).Select(g => $"{g.Key}×{g.Count()}");
            var r = tm.GetComponent<TilemapRenderer>();
            sb.AppendLine($"{path} layer {tm.gameObject.layer} bounds {tm.cellBounds} order {r?.sortingOrder} collider {tm.GetComponent<TilemapCollider2D>() != null} comp {tm.GetComponent<CompositeCollider2D>() != null} color {tm.color} :: {string.Join(", ", tiles.Take(12))}");
        }
        var cam = Object.FindAnyObjectByType<LastResistance.Core.CameraFollow>();
        sb.AppendLine($"kamera batas {cam.UseBounds} {cam.BoundsMin} {cam.BoundsMax}");
        var pit = GameObject.Find("PitZone_Bawah"); var bc = pit.GetComponent<BoxCollider2D>();
        sb.AppendLine($"PitZone_Bawah {pit.transform.position} size {bc.size} off {bc.offset}");
        return sb.ToString();
    }
}
