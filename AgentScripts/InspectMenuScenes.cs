using System.Linq;
using System.Text;
using LastResistance.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Hanya membaca: scene mana yang memuat SettingsMenu (instance prefab atau bukan) dan hierarki Main Menu.
public static class InspectMenuScenes
{
    public static string Run()
    {
        var sb = new StringBuilder();
        foreach (var s in EditorBuildSettings.scenes)
        {
            var scene = EditorSceneManager.OpenScene(s.path, OpenSceneMode.Single);
            var menus = Object.FindObjectsByType<SettingsMenu>(FindObjectsInactive.Include);
            foreach (var m in menus)
            {
                var root = PrefabUtility.GetOutermostPrefabInstanceRoot(m.gameObject);
                int mods = root != null ? PrefabUtility.GetPropertyModifications(root).Count(p => !p.propertyPath.StartsWith("m_RootOrder") && p.target != null && !(p.target is Transform && p.target == PrefabUtility.GetCorrespondingObjectFromSource(root.transform))) : -1;
                var refs = Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include)
                    .Where(mb => mb != null && !(mb is SettingsMenu))
                    .Where(mb => { var so = new SerializedObject(mb); var it = so.GetIterator(); while (it.NextVisible(true)) if (it.propertyType == SerializedPropertyType.ObjectReference && it.objectReferenceValue == m) return true; return false; })
                    .Select(mb => mb.GetType().Name).ToArray();
                sb.AppendLine($"{scene.name}: {m.gameObject.name} prefab={(root != null)} override={mods} dipakai oleh [{string.Join(", ", refs)}] parent={m.transform.parent?.name}");
            }
            if (scene.name == "MainMenu")
            {
                void Walk(Transform t, int d)
                {
                    var comps = string.Join(",", t.GetComponents<Component>().Where(c => c != null && !(c is Transform)).Select(c => c.GetType().Name));
                    var rt = t as RectTransform;
                    sb.AppendLine($"{new string(' ', d * 2)}{t.name} [{comps}]" + (rt != null ? $" pos={rt.anchoredPosition} size={rt.sizeDelta}" : $" pos={t.position}"));
                    if (d < 3) foreach (Transform c in t) Walk(c, d + 1);
                }
                foreach (var g in scene.GetRootGameObjects()) Walk(g.transform, 0);
            }
        }
        return sb.ToString();
    }
}
