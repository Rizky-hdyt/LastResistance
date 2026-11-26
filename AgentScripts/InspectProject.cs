using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class InspectProject
{
    public static string Run()
    {
        var sb = new StringBuilder();
        sb.AppendLine("activeInputHandler: " + new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]).FindProperty("activeInputHandler")?.intValue);
        sb.AppendLine("project-wide actions: " + (UnityEngine.InputSystem.InputSystem.actions != null ? AssetDatabase.GetAssetPath(UnityEngine.InputSystem.InputSystem.actions) : "none"));
        var ppc = System.AppDomain.CurrentDomain.GetAssemblies().SelectMany(a => { try { return a.GetTypes(); } catch { return new System.Type[0]; } })
            .Where(t => t.Name == "PixelPerfectCamera").Select(t => t.FullName);
        sb.AppendLine("PixelPerfectCamera types: " + string.Join(", ", ppc));
        sb.AppendLine("Build scenes: " + string.Join(", ", EditorBuildSettings.scenes.Select(s => s.path)));
        sb.AppendLine("Gravity2D: " + Physics2D.gravity);
        sb.AppendLine("Fixed dt: " + Time.fixedDeltaTime);

        var scene = EditorSceneManager.OpenScene("Assets/Settings/Scenes/URP2DSceneTemplate.unity", OpenSceneMode.Additive);
        foreach (var go in scene.GetRootGameObjects())
            sb.AppendLine("template root: " + go.name + " [" + string.Join(", ", go.GetComponents<Component>().Select(c => c.GetType().Name)) + "]");
        EditorSceneManager.CloseScene(scene, true);
        return sb.ToString();
    }
}
