using System.Linq;
using System.Text;
using LastResistance.Bosses;
using LastResistance.Enemies;
using LastResistance.Level;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Revisi 14 Desember 2026 (permintaan tim): "mekanisme pintu dari map sebelumnya dihapus, full pakai map revisi 5".
// Dijalankan sesudah BuildTigaMap/BuildLayarMenu (urutan lengkap di memori boss-map5-ui). Bisa dijalankan ulang.
// - Pintu bantuan Soldier (ReinforcementDoor: bagian dalam gedung menyala + cahaya merah, gambar kit Ruined City lama) di Level
//   1–3 dan pintu pabrik lama F4 dihapus. Kelompok Soldier tanpa pintu: bantuan masuk dari luar tepi kanan layar (usulan,
//   SoldierSquad.EdgeSpawnPoint).
// - Level 1: rolling door lama di pintu KELUAR ruang boss mall dihapus (gambar map sudah punya pintu kaca KELUAR; pintu keluar
//   area tetap terkunci sampai Satpam Mutan kalah), lampu jalan lama dan semak lama di S4 dihapus.
// - Level 3: anak tangga lama (tile Ruined City) di depan tabung kaca pecah C2 dihapus. Tabung kaca (126 px, lebih tinggi dari
//   lompatan) jadi platform satu arah setinggi tutupnya: pemain lewat di depan tabung, masih bisa berdiri di atasnya (usulan).
// - Pintu keluar ruang rahasia (tidak terlihat) tidak lagi merujuk gambar gorong-gorong lama.
public static class BuildHapusPintuLama
{
    const string Root = "Assets/_Project";
    static StringBuilder log;

    public static string Run()
    {
        log = new StringBuilder();
        foreach (var s in new[] { "Level1_RuinedCity", "Level2_Factory", "Level3_ContaminatedZone" }) Scene(s);
        return log.ToString();
    }

    static void Scene(string name)
    {
        var scene = EditorSceneManager.OpenScene($"{Root}/Scenes/{name}.unity", OpenSceneMode.Single);
        var all = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToArray();
        log.AppendLine("== " + name);

        // Kelompok Soldier: tanpa pintu, pijakan bantuan dicari di layer Ground.
        foreach (var sq in all.Select(t => t.GetComponent<SoldierSquad>()).Where(x => x != null))
        {
            var so = new SerializedObject(sq);
            so.FindProperty("doors").arraySize = 0;
            so.FindProperty("groundMask").intValue = LayerMask.GetMask("Ground");
            so.ApplyModifiedPropertiesWithoutUndo();
            log.AppendLine($"  {sq.name}: tanpa pintu, bantuan masuk dari tepi layar");
        }
        foreach (var d in all.Where(t => t != null && (t.GetComponent<ReinforcementDoor>() != null || t.name.StartsWith("PintuPabrik_"))).ToArray())
            Delete(d);

        foreach (var arena in all.Select(t => t != null ? t.GetComponent<BossArena>() : null).Where(x => x != null))
        {
            var so = new SerializedObject(arena);
            var gate = so.FindProperty("exitGate").objectReferenceValue as ArenaGate;
            if (gate == null) continue;
            var sr = gate.GetComponentInChildren<SpriteRenderer>(true);
            string art = sr != null && sr.sprite != null ? AssetDatabase.GetAssetPath(sr.sprite) : "";
            if (!art.Contains("/Objects/Gates/")) continue; // gerbang arena Pabrik memakai gambar map revisi: tetap
            so.FindProperty("exitGate").objectReferenceValue = null;
            so.ApplyModifiedPropertiesWithoutUndo();
            Delete(gate.transform);
        }

        foreach (var n in new[] { "Lampu_Padam", "Lampu_Petunjuk", "Semak_PetiS4", "AnakTangga_C2_Langkan" })
            foreach (var t in all.Where(t => t != null && t.name == n).ToArray()) Delete(t);

        var tube = all.FirstOrDefault(t => t != null && t.name == "Padat_tabung_kaca_pecah");
        if (tube != null)
        {
            var box = tube.GetComponent<BoxCollider2D>();
            float top = box.bounds.max.y, left = box.bounds.min.x, w = box.bounds.size.x;
            tube.name = "SatuArah_tabung_kaca_pecah";
            tube.position = new Vector3(left, top, tube.position.z);
            box.size = new Vector2(w, 0.25f); box.offset = new Vector2(w * 0.5f, -0.125f); box.usedByEffector = true;
            var eff = tube.GetComponent<PlatformEffector2D>();
            if (eff == null) eff = tube.gameObject.AddComponent<PlatformEffector2D>();
            eff.useOneWay = true; eff.surfaceArc = 160f;
            log.AppendLine($"  tabung kaca pecah: platform satu arah di y {top:0.##}, x {left:0.##}..{left + w:0.##}");
        }

        foreach (var door in all.Select(t => t != null ? t.GetComponent<SecretMissionDoor>() : null).Where(x => x != null))
        {
            var sr = door.GetComponent<SpriteRenderer>();
            if (sr == null || sr.sprite == null || !AssetDatabase.GetAssetPath(sr.sprite).Contains("Culvert_Door")) continue;
            sr.sprite = null;
            log.AppendLine($"  {door.name}: gambar gorong-gorong lama dilepas (pintu tetap tidak terlihat)");
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static void Delete(Transform t)
    {
        if (t == null) return;
        log.AppendLine($"  hapus {Path(t)}");
        Object.DestroyImmediate(t.gameObject);
    }

    static string Path(Transform t) => t.parent ? Path(t.parent) + "/" + t.name : t.name;
}
