using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using LastResistance.Level;
public static class InspectSM
{
    static string Path(Transform t) => t.parent == null ? t.name : Path(t.parent) + "/" + t.name;
    public static string Run()
    {
        var sb = new StringBuilder();
        foreach (var s in new[] { "Level1_RuinedCity", "Level2_Factory", "Level3_ContaminatedZone" })
        {
            EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{s}.unity", OpenSceneMode.Single);
            var sm = Object.FindAnyObjectByType<SecretMission>();
            var so = new SerializedObject(sm);
            sb.Append($"{s}: SM {Path(sm.transform)} name '{so.FindProperty("missionName").stringValue}' cam {so.FindProperty("cameraMin").vector2Value}-{so.FindProperty("cameraMax").vector2Value} entryCP {Path(((Component)so.FindProperty("entryCheckpoint").objectReferenceValue).transform)} @{((Component)so.FindProperty("entryCheckpoint").objectReferenceValue).transform.position} return {Path(((Component)so.FindProperty("returnPoint").objectReferenceValue).transform)}\n");
            foreach (var d in Object.FindObjectsByType<SecretMissionDoor>(FindObjectsInactive.Include)) sb.Append($"   door {Path(d.transform)} @{d.transform.position} entrance {new SerializedObject(d).FindProperty("entrance").boolValue}\n");
            var grp = sm.transform.parent;
            sb.Append($"   group {grp.name} children: {string.Join(", ", grp.Cast<Transform>().Select(c => c.name).Take(60))}\n");
            var chest = Object.FindObjectsByType<ItemChest>(FindObjectsInactive.Include).Where(c => new SerializedObject(c).FindProperty("mode").enumValueIndex == (int)ItemChest.Mode.Secret).Select(c => Path(c.transform) + "@" + c.transform.position);
            sb.Append($"   secret chest: {string.Join(";", chest)}\n");
        }
        return sb.ToString();
    }
}
