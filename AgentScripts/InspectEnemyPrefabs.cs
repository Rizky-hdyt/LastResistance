using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
public static class InspectEnemyPrefabs
{
    public static string Run()
    {
        var sb = new StringBuilder();
        foreach (var p in new[] { "Assets/_Project/Prefabs/Enemies/Mutant.prefab", "Assets/_Project/Prefabs/Enemies/Soldier.prefab" })
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(p);
            if (go == null) { sb.AppendLine("tidak ada " + p); continue; }
            sb.AppendLine("== " + p);
            foreach (var t in go.GetComponentsInChildren<Transform>(true))
            {
                sb.Append($"  {t.name} pos {t.localPosition} scale {t.localScale}: ");
                foreach (var c in t.GetComponents<Component>())
                {
                    string extra = c switch
                    {
                        BoxCollider2D b => $"[box {b.size} off {b.offset} trig {b.isTrigger}]",
                        CapsuleCollider2D cc => $"[caps {cc.size} off {cc.offset} trig {cc.isTrigger}]",
                        SpriteRenderer s => $"[sprite {s.sprite?.name} color {s.color} order {s.sortingOrder}]",
                        Animator a => $"[ctrl {a.runtimeAnimatorController?.name}]",
                        _ => ""
                    };
                    sb.Append(c.GetType().Name + extra + " ");
                }
                sb.AppendLine();
            }
        }
        sb.AppendLine(string.Join(", ", AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/_Project/Prefabs/Enemies" }).Select(AssetDatabase.GUIDToAssetPath)));
        return sb.ToString();
    }
}
