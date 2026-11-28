using System.Text;
using LastResistance.Enemies;
using UnityEditor;
using UnityEngine;

// Mutant lebih tebal (GDD 5.1 pengali HP ×1,5, usulan revisi 28 November 2026) dan lebih besar
// (GDD 7.2: 72 px → 90 px, skala 1,25). Collider ikut diperbesar agar pas dengan gambar.
public static class BuildMutantUpgrade
{
    const string Root = "Assets/_Project";
    const float Scale = 1.25f;
    static readonly Vector2 BodySize = new Vector2(0.9f, 2.15f), BodyOffset = new Vector2(0f, 1.1f);
    static readonly Vector2 HitSize = new Vector2(0.8f, 2f), HitOffset = new Vector2(0f, 1.05f);

    public static string Run()
    {
        var log = new StringBuilder();
        var data = AssetDatabase.LoadAssetAtPath<MutantData>(Root + "/Data/Enemy_Mutant.asset");
        data.hpMultiplier = 1.5f;
        EditorUtility.SetDirty(data);
        log.AppendLine($"Enemy_Mutant: hpMultiplier {data.hpMultiplier}");

        string path = Root + "/Prefabs/Enemies/Mutant.prefab";
        var p = PrefabUtility.LoadPrefabContents(path);
        p.transform.Find("Visual").localScale = new Vector3(Scale, Scale, 1f);
        // Ukuran asli selalu dipakai sebagai dasar, jadi builder ini aman dijalankan ulang.
        var cols = p.GetComponents<BoxCollider2D>();
        foreach (var c in cols)
        {
            bool body = !c.isTrigger;
            c.size = (body ? BodySize : HitSize) * Scale;
            c.offset = (body ? BodyOffset : HitOffset) * Scale;
            log.AppendLine($"{(body ? "Badan" : "Sentuhan")}: size {c.size}, offset {c.offset}");
        }
        PrefabUtility.SaveAsPrefabAsset(p, path);
        PrefabUtility.UnloadPrefabContents(p);
        AssetDatabase.SaveAssets();
        return log.ToString();
    }
}
