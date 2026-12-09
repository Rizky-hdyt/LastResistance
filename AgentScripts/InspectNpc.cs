using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using LastResistance.Level;
public static class InspectNpc
{
    public static string Run()
    {
        var sb = new StringBuilder();
        foreach (var s in new[] { "Level1_RuinedCity", "Level2_Factory", "Level3_ContaminatedZone" })
        {
            EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{s}.unity", OpenSceneMode.Single);
            var npc = Object.FindAnyObjectByType<NpcSurvivor>();
            var so = new SerializedObject(npc);
            var guards = so.FindProperty("guards");
            sb.Append($"{s}: NPC {npc.name} pos {npc.transform.position} cols [{string.Join(",", npc.GetComponents<Collider2D>().Select(c => c.GetType().Name + (c.isTrigger ? "T" : "") + c.bounds.size))}] reward {so.FindProperty("reward").objectReferenceValue?.name} layer {LayerMask.LayerToName(npc.gameObject.layer)} guards: ");
            for (int i = 0; i < guards.arraySize; i++) { var g = guards.GetArrayElementAtIndex(i).objectReferenceValue as Component; sb.Append($"{g?.name}@{g?.transform.position} "); }
            var hit = Physics2D.Raycast((Vector2)npc.transform.position + Vector2.up * 0.5f, Vector2.down, 10f, 1 << 6);
            sb.Append($"| pijakan {(hit.collider ? hit.collider.name + " y" + hit.point.y.ToString("0.##") : "-")}\n");
        }
        var ctrl = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>(AssetDatabase.GetAssetPath(Object.FindAnyObjectByType<NpcSurvivor>().GetComponentInChildren<Animator>().runtimeAnimatorController));
        sb.Append($"controller {AssetDatabase.GetAssetPath(ctrl)} states: {string.Join(",", ctrl.layers[0].stateMachine.states.Select(x => x.state.name + "=" + x.state.motion?.name))}");
        return sb.ToString();
    }
}
