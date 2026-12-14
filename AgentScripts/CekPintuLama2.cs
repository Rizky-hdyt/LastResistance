using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class CekPintuLama2
{
    public static string Run()
    {
        var sb = new StringBuilder();
        foreach (var s in new[] { "Level1_RuinedCity", "Level2_Factory", "Level3_ContaminatedZone" })
        {
            var sc = EditorSceneManager.OpenScene("Assets/_Project/Scenes/" + s + ".unity", OpenSceneMode.Single);
            sb.AppendLine("== " + s);
            var all = sc.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToArray();
            foreach (var t in all.Where(t => t.GetComponent<LastResistance.Level.ReinforcementDoor>() || t.GetComponent<LastResistance.Level.SecretMissionDoor>() || t.name.StartsWith("PintuPabrik") || t.GetComponent<LastResistance.Level.ArenaGate>()))
            {
                sb.AppendLine($"  {Path(t)} pos=({t.position.x:0.##},{t.position.y:0.##})");
                foreach (var r in t.GetComponentsInChildren<Renderer>(true))
                {
                    var sr = r as SpriteRenderer;
                    string sp = sr && sr.sprite ? AssetDatabase.GetAssetPath(sr.sprite).Replace("Assets/_Project/", "") + ":" + sr.sprite.name : "-";
                    sb.AppendLine($"     R {r.name} en={r.enabled} act={r.gameObject.activeInHierarchy} sprite={sp} order={r.sortingOrder}");
                }
                foreach (var l in t.GetComponentsInChildren<UnityEngine.Rendering.Universal.Light2D>(true)) sb.AppendLine($"     L {l.name}");
                var md = t.GetComponent<LastResistance.Level.SecretMissionDoor>();
                if (md) { var so = new SerializedObject(md); sb.AppendLine($"     entrance={so.FindProperty("entrance").boolValue} key={(so.FindProperty("requiredKey").objectReferenceValue?.name ?? "-")}"); }
            }
            foreach (var sq in all.Select(t => t.GetComponent<LastResistance.Enemies.SoldierSquad>()).Where(x => x))
            {
                var so = new SerializedObject(sq);
                var d = so.FindProperty("doors");
                sb.AppendLine($"  Squad {Path(sq.transform)} members={so.FindProperty("members").arraySize} doors={d.arraySize}");
            }
        }
        return sb.ToString();
    }
    static string Path(Transform t) => t.parent ? Path(t.parent) + "/" + t.name : t.name;
}
