using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Tahap 1 revisi GDD 9 Desember 2026: senjata tetap per karakter, jadi peti senjata awal (pistol), peti rifle + granat,
// dan peti shotgun dihapus dari Ruined City, lalu prefab WeaponChest dan WeaponPickup (scriptnya sudah dihapus) ikut dihapus.
public static class CleanWeaponChests
{
    const string Scene = "Assets/_Project/Scenes/Level1_RuinedCity.unity";

    public static string Run()
    {
        var log = new StringBuilder();
        var scene = EditorSceneManager.OpenScene(Scene, OpenSceneMode.Single);
        var doomed = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true))
            .Where(t => t.name.StartsWith("WeaponChest")).Select(t => t.gameObject).ToList();
        foreach (var go in doomed) { log.AppendLine("Hapus " + go.name + " di " + go.transform.position); Object.DestroyImmediate(go); }

        int missing = 0;
        foreach (var t in scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)))
            missing += GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) > 0 ? 1 : 0;
        log.AppendLine("Objek dengan script hilang tersisa: " + missing);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        foreach (var p in new[] { "Assets/_Project/Prefabs/Level/WeaponChest.prefab", "Assets/_Project/Prefabs/Weapons/WeaponPickup.prefab" })
            log.AppendLine((AssetDatabase.DeleteAsset(p) ? "Prefab dihapus: " : "Prefab tidak ada: ") + p);
        return log.ToString();
    }
}
