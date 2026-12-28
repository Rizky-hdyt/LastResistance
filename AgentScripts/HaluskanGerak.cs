using System.Linq;
using System.Text;
using LastResistance.Player;
using UnityEditor;
using UnityEngine;

// 25 Desember 2026 (permintaan tim: gerakan karakter lebih mulus). Bisa dijalankan ulang.
// 1. Klip berulang (diam, lari, jalan, panjat) mengulang frame terakhirnya dua kali, jadi gerak tersendat di setiap putaran. Kunci
//    gandanya dibuang (Unity sudah menampilkan frame terakhir selama 1/frameRate).
// 2. Prefab Rex: komponen PlayerVisual, yaitu gambar dikunci ke piksel layar dan digeser ke tengah tangga saat memanjat.
public static class HaluskanGerak
{
    public static string Run()
    {
        var log = new StringBuilder(); int n = 0;
        foreach (var g in AssetDatabase.FindAssets("t:AnimationClip", new[] { "Assets/_Project/Animations/Rex/Ronde2", "Assets/_Project/Animations/Soldier/Ronde2", "Assets/_Project/Animations/Zombie/Ronde2" }))
        {
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(AssetDatabase.GUIDToAssetPath(g)); if (!clip.isLooping) continue;
            foreach (var b in AnimationUtility.GetObjectReferenceCurveBindings(clip))
            {
                var k = AnimationUtility.GetObjectReferenceCurve(clip, b); if (k.Length < 3 || k[^1].value != k[^2].value) continue;
                AnimationUtility.SetObjectReferenceCurve(clip, b, k.Take(k.Length - 1).ToArray()); EditorUtility.SetDirty(clip); AssetDatabase.SaveAssetIfDirty(clip); n++;
                log.AppendLine($"  {clip.name}: {k.Length} -> {k.Length - 1} kunci, panjang {clip.length:0.###} s");
            }
        }
        log.Insert(0, $"{n} klip dirapikan\n");

        const string path = "Assets/_Project/Prefabs/Player_Rex.prefab"; var root = PrefabUtility.LoadPrefabContents(path);
        var v = root.GetComponent<PlayerVisual>(); if (v == null) v = root.AddComponent<PlayerVisual>();
        var so = new SerializedObject(v);
        so.FindProperty("movement").objectReferenceValue = root.GetComponent<PlayerMovement>(); so.FindProperty("body").objectReferenceValue = root.transform.Find("Visual");
        var bar = new[] { "ReloadBar", "MedkitBar" }.Select(x => root.transform.Find(x)).Where(x => x != null).ToArray();
        var a = so.FindProperty("attached"); a.arraySize = bar.Length; for (int i = 0; i < bar.Length; i++) a.GetArrayElementAtIndex(i).objectReferenceValue = bar[i];
        so.ApplyModifiedPropertiesWithoutUndo(); PrefabUtility.SaveAsPrefabAsset(root, path); PrefabUtility.UnloadPrefabContents(root);
        log.AppendLine($"Player_Rex: PlayerVisual (menempel: {string.Join(", ", bar.Select(x => x == null ? "?" : "ok"))})");
        return log.ToString();
    }
}
