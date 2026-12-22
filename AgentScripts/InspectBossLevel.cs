using System.Linq;
using System.Text;
using LastResistance.Bosses;
using LastResistance.Level;
using LastResistance.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Hanya membaca: isi boss, pemicu, pintu keluar, dan bar HP boss di scene Level 1-3 (17 Desember 2026).
// unity command script run --file AgentScripts/InspectBossLevel.cs --entry InspectBossLevel.Run
public static class InspectBossLevel
{
    public static string Run()
    {
        var log = new StringBuilder();
        foreach (var n in new[] { "Level1_RuinedCity", "Level2_Factory", "Level3_ContaminatedZone" })
        {
            var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/" + n + ".unity", OpenSceneMode.Single);
            log.AppendLine("== " + n);
            foreach (var b in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include).Where(m => m is IArenaBoss))
            {
                log.AppendLine($"  boss {Path(b.transform)} {b.GetType().Name} pos {b.transform.position}");
                foreach (var c in b.GetComponentsInChildren<BoxCollider2D>(true))
                    log.AppendLine($"    box {c.name} size {c.size} off {c.offset} trig {c.isTrigger}");
                var so = new SerializedObject(b);
                var anims = so.FindProperty("animations");
                for (int i = 0; i < anims.arraySize; i++)
                {
                    var e = anims.GetArrayElementAtIndex(i);
                    log.Append($"    anim {e.FindPropertyRelative("name").stringValue} x{e.FindPropertyRelative("frames").arraySize}");
                }
                log.AppendLine();
                var data = so.FindProperty("data").objectReferenceValue;
                log.AppendLine($"    data {AssetDatabase.GetAssetPath(data)} mouth {so.FindProperty("mouthOffset").vector2Value}");
                var ss = so.FindProperty("spriteScale"); if (ss != null) log.AppendLine($"    spriteScale {ss.floatValue}");
            }
            foreach (var a in Object.FindObjectsByType<BossArena>(FindObjectsInactive.Include))
            {
                var so = new SerializedObject(a);
                log.AppendLine($"  arena {Path(a.transform)} boss {so.FindProperty("boss").objectReferenceValue} exit {so.FindProperty("areaExit").objectReferenceValue}");
            }
            foreach (var x in Object.FindObjectsByType<AreaExit>(FindObjectsInactive.Include))
                log.AppendLine($"  exit {Path(x.transform)} pos {x.transform.position} unlocked {new SerializedObject(x).FindProperty("unlocked").boolValue}");
            foreach (var bar in Object.FindObjectsByType<BossHealthBar>(FindObjectsInactive.Include))
                log.AppendLine($"  bar {Path(bar.transform)} boss {new SerializedObject(bar).FindProperty("boss").objectReferenceValue}");
            var room = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).Where(t => t.name.EndsWith("_RuangBoss") || t.name.EndsWith("_ArenaBoss"));
            foreach (var r in room)
            {
                log.AppendLine($"  ruang {Path(r)} pos {r.position}");
                foreach (Transform ch in r) log.AppendLine($"    - {ch.name} {ch.position}");
            }
        }
        return log.ToString();
    }

    static string Path(Transform t) => t.parent == null ? t.name : Path(t.parent) + "/" + t.name;
}
