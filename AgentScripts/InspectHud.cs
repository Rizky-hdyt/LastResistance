using System.Linq;
using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
// Cetak hierarki UI (posisi, ukuran, teks, sprite) sebuah scene. Tidak mengubah scene.
public static class InspectHud
{
    public static string Run(string scenePath, string rootName, int depth)
    {
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        var root = scene.GetRootGameObjects().First(g => g.name == rootName).transform;
        var sb = new StringBuilder();
        var cs = root.GetComponent<CanvasScaler>();
        if (cs != null) sb.Append($"CanvasScaler {cs.uiScaleMode} ref {cs.referenceResolution} ppu {cs.referencePixelsPerUnit} scale {cs.scaleFactor}\n");
        Dump(root, 0, depth, sb);
        return sb.ToString();
    }
    static void Dump(Transform t, int d, int max, StringBuilder sb)
    {
        var rt = t as RectTransform;
        var comps = t.GetComponents<Component>().Where(c => c != null && !(c is Transform) && !(c is CanvasRenderer)).Select(c => c.GetType().Name);
        string extra = "";
        var tx = t.GetComponent<Text>(); if (tx) extra += $" txt='{tx.text}' fs{tx.fontSize}";
        var im = t.GetComponent<Image>(); if (im && im.sprite) extra += $" spr={im.sprite.name}";
        sb.Append(new string(' ', d * 2)).Append(t.name).Append(t.gameObject.activeSelf ? "" : " (off)");
        if (rt) sb.Append($" a{rt.anchorMin} p{rt.anchoredPosition} s{rt.sizeDelta}");
        sb.Append(" [").Append(string.Join(",", comps)).Append("]").Append(extra).Append('\n');
        if (d + 1 >= max) return;
        foreach (Transform c in t) Dump(c, d + 1, max, sb);
    }
}
