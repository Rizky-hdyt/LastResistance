using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
// Sprite yang tampil di Level1-3 tapi bukan dari map revisi (Art/Environment/Maps), karakter, musuh, boss, item, atau UI.
public static class CekSpriteLama
{
    public static string Run()
    {
        var sb = new StringBuilder();
        string[] ok = { "Art/Environment/Maps/", "Art/Characters/", "Art/Enemies/", "Art/Bosses/", "Art/UI/" };
        foreach (var s in new[] { "Level1_RuinedCity", "Level2_Factory", "Level3_ContaminatedZone" })
        {
            var sc = EditorSceneManager.OpenScene("Assets/_Project/Scenes/" + s + ".unity", OpenSceneMode.Single);
            sb.AppendLine("== " + s);
            var groups = sc.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<SpriteRenderer>(true))
                .Where(r => r.sprite != null)
                .Select(r => (r, p: AssetDatabase.GetAssetPath(r.sprite).Replace("Assets/_Project/", "")))
                .Where(x => !ok.Any(o => x.p.StartsWith(o)))
                .GroupBy(x => x.p);
            foreach (var g in groups)
                sb.AppendLine($"  {g.Key} ×{g.Count()} : " + string.Join(" | ", g.Take(4).Select(x => Path(x.r.transform) + (x.r.enabled && x.r.gameObject.activeInHierarchy ? "" : "(off)"))));
        }
        return sb.ToString();
    }
    static string Path(Transform t) => t.parent ? Path(t.parent) + "/" + t.name : t.name;
}
