using System.Linq;
using System.Text;
using LastResistance.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
// Pastikan SettingsPanel di Main Menu dan Level 1 adalah instance prefab tanpa override posisi baris.
public static class CheckSettingsInstances
{
    public static string Run()
    {
        var sb = new StringBuilder();
        foreach (var path in new[] { "Assets/_Project/Scenes/MainMenu.unity", "Assets/_Project/Scenes/Level1_RuinedCity.unity" })
        {
            EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            var m = Object.FindAnyObjectByType<SettingsMenu>(FindObjectsInactive.Include);
            var root = PrefabUtility.GetOutermostPrefabInstanceRoot(m.gameObject);
            var mods = root != null ? PrefabUtility.GetPropertyModifications(root).Where(p => p.propertyPath.Contains("AnchoredPosition") || p.propertyPath.Contains("rebindRows")).Select(p => p.target.name + ":" + p.propertyPath).ToArray() : new string[0];
            var rows = new SerializedObject(m).FindProperty("rebindRows").arraySize;
            sb.AppendLine($"{System.IO.Path.GetFileNameWithoutExtension(path)}: instance={(root != null)}, baris={rows}, override posisi/baris: {(mods.Length == 0 ? "tidak ada" : string.Join(", ", mods))}");
        }
        return sb.ToString();
    }
}
