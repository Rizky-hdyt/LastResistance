using System.Linq;
using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;
// Daftar seksi map (Map/*, ruang rahasia) dan batas gambar terbesarnya, untuk memasang objek hidup. Hanya membaca.
public static class InspectSeksiMap
{
    public static string Run()
    {
        var sb = new StringBuilder();
        foreach (var scene in new[] { "Level1_RuinedCity", "Level2_Factory", "Level3_ContaminatedZone" })
        {
            EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{scene}.unity");
            sb.AppendLine("== " + scene);
            var roots = GameObject.Find("Map").transform.Cast<Transform>().ToList();
            var sm = Object.FindAnyObjectByType<LastResistance.Level.SecretMission>(FindObjectsInactive.Include);
            var room = sm.transform.Find("RuangRahasia");
            if (room != null) roots.Add(room);
            foreach (Transform t in roots)
            {
                var srs = t.GetComponentsInChildren<SpriteRenderer>(true).Where(r => r.sprite != null).OrderByDescending(r => r.bounds.size.x * r.bounds.size.y).Take(3);
                sb.AppendLine($"  {Path(t)}: " + string.Join(" | ", srs.Select(r => $"{Path(r.transform).Replace(Path(t) + "/", "")} {r.sprite.name} {r.bounds.min:0.##}..{r.bounds.max:0.##} order {r.sortingOrder}")));
            }
        }
        return sb.ToString();
    }
    static string Path(Transform t) => t.parent == null ? t.name : Path(t.parent) + "/" + t.name;
}
