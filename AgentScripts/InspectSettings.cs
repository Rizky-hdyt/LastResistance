using System.Text;
using UnityEditor;
using UnityEngine;
// Cetak posisi dan ukuran semua anak panel Settings (prefab) untuk menata ulang baris ubah tombol.
public static class InspectSettings
{
    public static string Run()
    {
        var root = PrefabUtility.LoadPrefabContents("Assets/_Project/Prefabs/UI/SettingsPanel.prefab");
        var sb = new StringBuilder();
        void Walk(Transform t, int depth)
        {
            var rt = t as RectTransform;
            if (depth <= 3 && rt != null) sb.AppendLine($"{new string(' ', depth * 2)}{t.name} pos={rt.anchoredPosition} size={rt.sizeDelta} aMin={rt.anchorMin} aMax={rt.anchorMax} piv={rt.pivot}");
            if (depth < 3) foreach (Transform c in t) Walk(c, depth + 1);
        }
        Walk(root.transform, 0);
        PrefabUtility.UnloadPrefabContents(root);
        return sb.ToString();
    }
}
