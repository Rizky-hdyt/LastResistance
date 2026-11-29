using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
// Struktur prefab WeaponChest dan permukaan pijakan (raycast ke bawah) di calon letak peti biasa.
public static class InspectChestSpots
{
    public static string Run()
    {
        var sb = new StringBuilder();
        var wc = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Level/WeaponChest.prefab");
        foreach (var t in wc.GetComponentsInChildren<Transform>(true))
            sb.AppendLine($"WC {t.name} lp={t.localPosition} comps={string.Join(",", t.GetComponents<Component>().Select(c => c.GetType().Name))}" +
                (t.GetComponent<SpriteRenderer>() ? $" mat={t.GetComponent<SpriteRenderer>().sharedMaterial.name} order={t.GetComponent<SpriteRenderer>().sortingOrder}" : "") +
                (t.GetComponent<BoxCollider2D>() ? $" box={t.GetComponent<BoxCollider2D>().size}/{t.GetComponent<BoxCollider2D>().offset}" : ""));
        foreach (var (x, y) in new[] { (60.5f, 3f), (121f, 9f), (123f, 9f), (126f, 9f), (147.5f, 3f), (225.5f, 6.5f), (224f, 6.5f) })
        {
            var hits = Physics2D.RaycastAll(new Vector2(x, y), Vector2.down, 12f, 1 << 6);
            sb.AppendLine($"({x},{y}) → " + string.Join(" | ", hits.Select(h => $"{h.collider.name} y={h.point.y:0.00} eff={(h.collider.GetComponent<PlatformEffector2D>() != null || h.collider.usedByEffector)}")));
        }
        return sb.ToString();
    }
}
