using LastResistance.Enemies;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Revisi 29 Nov 2026 (2): Soldier terlalu gelap, detail armor hilang. Warna tubuh dinaikkan (0.92/0.92/1) dan diberi
// cahaya badan kecil yang dingin (disalin dari cahaya sekitar Rex agar lapisan sorting sama), ikut redup saat muncul
// dari kegelapan dan padam saat kalah (Soldier.bodyLight). Nilai cahaya = usulan tampilan.
public static class BuildSoldierLight
{
    const string SoldierPath = "Assets/_Project/Prefabs/Enemies/Soldier.prefab";
    const string RexPath = "Assets/_Project/Prefabs/Player_Rex.prefab";

    public static string Run(float tint, float intensity, float outer)
    {
        var rexLight = AssetDatabase.LoadAssetAtPath<GameObject>(RexPath).transform.Find("CahayaSekitar");
        var root = PrefabUtility.LoadPrefabContents(SoldierPath);
        var old = root.transform.Find("CahayaBadan");
        if (old != null) Object.DestroyImmediate(old.gameObject);
        var go = Object.Instantiate(rexLight.gameObject, root.transform, false);
        go.name = "CahayaBadan";
        go.transform.localPosition = new Vector3(0f, 1.1f, 0f); // dada (sprite tinggi 2 tile, pivot di kaki)
        var l = go.GetComponent<Light2D>();
        l.color = new Color(0.82f, 0.88f, 1f);
        l.intensity = intensity;
        l.pointLightInnerRadius = 0.3f;
        l.pointLightOuterRadius = outer;
        l.falloffIntensity = 0.6f;

        var so = new SerializedObject(root.GetComponent<Soldier>());
        so.FindProperty("bodyTint").colorValue = new Color(tint, tint, Mathf.Min(1f, tint + 0.08f));
        so.FindProperty("bodyLight").objectReferenceValue = l;
        so.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.SaveAsPrefabAsset(root, SoldierPath);
        PrefabUtility.UnloadPrefabContents(root);
        return $"Soldier: bodyTint {tint}, CahayaBadan i{intensity} r{outer}";
    }
}
