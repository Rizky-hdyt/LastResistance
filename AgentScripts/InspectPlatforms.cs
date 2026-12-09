using System.Linq;
using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

// Daftar benda (musuh, item, peti, NPC, pintu) di dekat platform/langkan bermasalah, dan tile di atasnya (langit-langit).
public static class InspectPlatforms
{
    public static string Run(string scene, string boxes)
    {
        EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{scene}.unity", OpenSceneMode.Single);
        var ground = Object.FindObjectsByType<Tilemap>(FindObjectsInactive.Exclude).First(t => t.name == "Ground");
        var sb = new StringBuilder();
        foreach (var box in boxes.Split(';'))
        {
            var v = box.Split(',').Select(float.Parse).ToArray(); // x0,x1,y0,y1
            sb.Append($"[{box}] ");
            foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Exclude))
            {
                var p = t.position;
                if (p.x < v[0] || p.x > v[1] || p.y < v[2] || p.y > v[3]) continue;
                if (t.parent == null || t.name == "Tile" || t.GetComponent<SpriteRenderer>() != null && t.GetComponents<Component>().Length <= 2 && t.childCount == 0) continue;
                if (t.parent.GetComponent<Rigidbody2D>() != null || t.parent.name.StartsWith("Platform")) continue;
                sb.Append($"{t.name}@({p.x:0.#},{p.y:0.##}) ");
            }
            // langit-langit: tile terendah di atas y0 pada kolom x0..x1
            int ceil = 99;
            for (int x = (int)v[0]; x < (int)v[1]; x++) for (int y = (int)v[2]; y < 40; y++) if (ground.HasTile(new Vector3Int(x, y, 0))) { ceil = Mathf.Min(ceil, y); break; }
            sb.Append($"| atap terendah y{ceil}\n");
        }
        return sb.ToString();
    }
}
