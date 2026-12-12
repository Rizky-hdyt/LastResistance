using System.Linq;
using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;

// Daftar objek gameplay di scene level (posisi dunia + komponen), tanpa hiasan murni. Tidak mengubah scene.
public static class InspectLevelContent
{
    static readonly string[] Plain = { "Transform", "SpriteRenderer", "Light2D", "TilemapRenderer", "Tilemap", "FireFlicker", "MeshRenderer", "TextMesh", "Animator", "SortingGroup", "ParallaxLayer" };

    public static string Run(string scenePath, string rootName)
    {
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        var sb = new StringBuilder();
        foreach (var g in scene.GetRootGameObjects())
        {
            if (!string.IsNullOrEmpty(rootName) && g.name != rootName) continue;
            Walk(g.transform, "", sb);
        }
        return sb.ToString();
    }

    static void Walk(Transform t, string path, StringBuilder sb)
    {
        string p = path.Length == 0 ? t.name : path + "/" + t.name;
        var comps = t.GetComponents<Component>().Where(c => c != null).Select(c => c.GetType().Name).Where(n => !Plain.Contains(n)).ToArray();
        bool gameplay = comps.Length > 0 && !(comps.Length == 1 && comps[0] == "BoxCollider2D" && t.parent != null && t.parent.GetComponent<Rigidbody2D>() != null);
        if (gameplay)
        {
            var pos = t.position;
            string extra = "";
            var bc = t.GetComponent<BoxCollider2D>();
            if (bc != null) extra = $" box={bc.size.x * t.lossyScale.x:0.##}x{bc.size.y * t.lossyScale.y:0.##}";
            sb.Append(p).Append(t.gameObject.activeSelf ? "" : " (off)").Append($" @({pos.x:0.##},{pos.y:0.##})").Append(extra)
              .Append(" [").Append(string.Join(",", comps)).Append("]\n");
            // anak objek gameplay (Visual, Prompt) tidak perlu dirinci
            if (t.GetComponent<MonoBehaviour>() != null) return;
        }
        foreach (Transform c in t) Walk(c, p, sb);
    }
}
