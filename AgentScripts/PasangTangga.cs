using System.Collections.Generic;
using System.Linq;
using System.Text;
using LastResistance.Interaction;
using LastResistance.Level;
using LastResistance.Player;
using LastResistance.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// 25 Desember 2026 (permintaan tim: tangga dan objek map masih banyak error). Bisa dijalankan ulang.
// Argumen: "1", "2", "3", atau "semua".
// - Tangga miring: garis dari lantai bawah ke lantai atas, tanpa collider (dijalankan PlayerMovement, peluru bisa lewat).
// - Level 1: palka ruang rahasia langsung dipakai saat memanjat sampai ujung tangga.
// - Pagar tangga miring (Rel_*.png dari AgentScripts/tangga/gambar.js) tampil di depan Rex selama ia di tangga.
// - Penanda W/S di kaki dan ujung tangga: anak prefab Player_Rex. Angka gerak baru disimpan di PlayerData.asset.
// - Level 3: saluran ventilasi di atas mezzanine menjadi pijakan satu arah, jadi tangganya bisa dinaiki sampai atas.
public static class PasangTangga
{
    static StringBuilder log;

    const string Peta = "Assets/_Project/Art/Environment/Maps/";

    // (nama objek, kaki di lantai bawah, ujung di lantai atas, langsung naik tanpa W, gambar pagar, x kaki di gambar pagar dalam piksel)
    static readonly Dictionary<string, (string nama, Vector2 kaki, Vector2 atas, bool langsung, string rel, float x)[]> Miring = new()
    {
        ["Level2_Factory"] = new[]
        {
            ("TanggaMiring_tangga_besi_S", new Vector2(48.4375f, 1.3125f), new Vector2(50.9375f, 3.8125f), false, "Pabrik/Rel_tangga_besi_S", 8f),
            ("TanggaMiring_rr_tangga_besi_1", new Vector2(211f, 6.5f), new Vector2(206.5f, 11f), true, "Pabrik/Rahasia/Rel_rr_tangga_besi", 160f),
        },
        ["Level3_ContaminatedZone"] = new[] { ("TanggaMiring_tangga_besi", new Vector2(72f, 1.875f), new Vector2(78.5f, 8.375f), false, "Lab/Rel_tangga_besi", 8f) },
    };

    public static string Run(string level)
    {
        log = new StringBuilder();
        Data(); Penanda();
        foreach (var s in new[] { "Level1_RuinedCity", "Level2_Factory", "Level3_ContaminatedZone" })
        {
            if (level != "semua" && s[5].ToString() != level) continue;
            string path = $"Assets/_Project/Scenes/{s}.unity";
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != path) scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            if (Miring.TryGetValue(s, out var daftar)) foreach (var m in daftar) { Lereng(m.nama, m.kaki, m.atas, m.langsung); Pagar(m.nama, m.kaki, m.rel, m.x); }
            if (s == "Level1_RuinedCity") Palka();
            if (s == "Level3_ContaminatedZone") { Ventilasi(); Tengah(20.9375f, 39.0625f, 84.9375f); }
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); log.AppendLine($"{s}: disimpan");
        }
        return log.ToString();
    }

    static void Lereng(string nama, Vector2 kaki, Vector2 atas, bool langsung)
    {
        var s = Object.FindObjectsByType<StairSlope>(FindObjectsInactive.Include).FirstOrDefault(x => x.name == nama);
        if (s == null) { log.AppendLine($"! {nama} tidak ditemukan"); return; }
        foreach (var e in s.GetComponents<PlatformEffector2D>()) Object.DestroyImmediate(e);
        foreach (var c in s.GetComponents<Collider2D>()) Object.DestroyImmediate(c);
        s.gameObject.layer = 0;
        Set(s, ("foot", kaki), ("top", atas), ("autoBoard", langsung));
        // Kaki dan ujung harus tepat di permukaan lantai.
        Physics2D.SyncTransforms();
        foreach (var (p, apa) in new[] { (kaki, "kaki"), (atas, "ujung") })
        {
            float x = p.x + (apa == "ujung" ? 0.1f : langsung ? -0.1f : 0f) * s.Direction;
            var h = Physics2D.RaycastAll(new Vector2(x, p.y + 0.4f), Vector2.down, 1f, 1 << 6).FirstOrDefault(r => !r.collider.isTrigger);
            log.AppendLine($"{(h.collider != null && Mathf.Abs(h.point.y - p.y) < 0.02f ? "  " : "! ")}{nama} {apa} {p}: lantai {(h.collider != null ? $"{h.collider.name} y {h.point.y:0.###}" : "tidak ada")}");
        }
    }

    // Pagar: sprite terpisah, titik pusatnya di kaki tangga. Bahan dan lapisannya sama dengan gambar lantai map itu.
    static void Pagar(string nama, Vector2 kaki, string gambar, float x)
    {
        var s = Object.FindObjectsByType<StairSlope>(FindObjectsInactive.Include).First(o => o.name == nama);
        string path = $"{Peta}{gambar}.png"; AssetDatabase.ImportAsset(path);
        var ti = (TextureImporter)AssetImporter.GetAtPath(path); ti.GetSourceTextureWidthAndHeight(out int w, out _);
        ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single; ti.spritePixelsPerUnit = 32; ti.filterMode = FilterMode.Point; ti.mipmapEnabled = false; ti.textureCompression = TextureImporterCompression.Uncompressed; ti.wrapMode = TextureWrapMode.Clamp;
        var set = new TextureImporterSettings(); ti.ReadTextureSettings(set); set.spriteMeshType = SpriteMeshType.FullRect; set.spriteAlignment = (int)SpriteAlignment.Custom; set.spritePivot = new Vector2(x / w, 0f); set.spriteGenerateFallbackPhysicsShape = false; ti.SetTextureSettings(set); ti.SaveAndReimport();
        var t = s.transform.Find("Pagar"); if (t == null) { t = new GameObject("Pagar").transform; t.SetParent(s.transform, false); }
        t.position = kaki; t.rotation = Quaternion.identity; t.localScale = new Vector3(1f / s.transform.lossyScale.x, 1f / s.transform.lossyScale.y, 1f);
        var sr = t.GetComponent<SpriteRenderer>(); if (sr == null) sr = t.gameObject.AddComponent<SpriteRenderer>();
        var lantai = Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include).First(r => r.sortingOrder == -20 && r.bounds.Contains(new Vector3(kaki.x, kaki.y, r.bounds.center.z)));
        sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path); sr.sharedMaterial = lantai.sharedMaterial; sr.color = lantai.color; sr.sortingLayerID = lantai.sortingLayerID; sr.sortingOrder = -15;
        Set(s, ("frontRail", (object)sr)); log.AppendLine($"  {nama}: pagar {sr.sprite.name} di {t.position}, bahan {sr.sharedMaterial.name} dari {lantai.transform.parent.name}");
    }

    // Titik tengah tangga = tengah gambarnya, jadi kedua tangan Rex tepat di tiang.
    static void Tengah(params float[] pusat)
    {
        Physics2D.SyncTransforms();
        float X(Ladder l) => l.GetComponent<BoxCollider2D>().bounds.center.x;
        foreach (float x in pusat)
        {
            var l = Object.FindObjectsByType<Ladder>(FindObjectsInactive.Exclude).OrderBy(o => Mathf.Abs(X(o) - x)).First(); var c = l.GetComponent<BoxCollider2D>(); float dulu = X(l);
            if (Mathf.Abs(dulu - x) > 0.1f) { log.AppendLine($"! tangga di x {x} tidak ditemukan"); continue; }
            c.offset += new Vector2((x - dulu) / l.transform.lossyScale.x, 0f); EditorUtility.SetDirty(c); Physics2D.SyncTransforms(); log.AppendLine($"  {l.name}: tengah {dulu:0.####} -> {X(l):0.####}");
        }
    }

    // Nilai awal gerak halus disimpan di asetnya supaya bisa disetel dari Inspector.
    static void Data()
    {
        var d = AssetDatabase.LoadAssetAtPath<PlayerData>("Assets/_Project/Data/PlayerData.asset"); EditorUtility.SetDirty(d); AssetDatabase.SaveAssetIfDirty(d);
        log.AppendLine($"PlayerData: percepatan {d.groundAccelTime}/{d.groundDecelTime}/{d.airAccelTime} s, tangga {d.ladderAlignSpeed}/{d.ladderSideReach}, miring {d.stairMountReach}/{d.stairStepUp}/{d.stairLiftSpeed}");
    }

    // Penanda W dan S: tutup tombol yang sama dengan penanda [E].
    static void Penanda()
    {
        const string path = "Assets/_Project/Prefabs/Player_Rex.prefab"; var root = PrefabUtility.LoadPrefabContents(path);
        var contoh = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Items/ItemPickup.prefab").GetComponentInChildren<KeyPrompt>(true);
        var t = root.transform.Find("PenandaTangga"); if (t != null) Object.DestroyImmediate(t.gameObject);
        t = new GameObject("PenandaTangga").transform; t.SetParent(root.transform, false);
        var tombol = new GameObject[2];
        for (int i = 0; i < 2; i++)
        {
            var k = Object.Instantiate(contoh.gameObject, t); k.name = i == 0 ? "Tombol_Naik" : "Tombol_Turun"; k.transform.localPosition = Vector3.zero; k.transform.localScale = Vector3.one; k.SetActive(false);
            var kp = k.GetComponent<KeyPrompt>(); var so = new SerializedObject(kp); so.FindProperty("action").stringValue = "Gameplay/Climb"; so.FindProperty("part").intValue = i; so.ApplyModifiedPropertiesWithoutUndo(); tombol[i] = k;
        }
        Set(t.gameObject.AddComponent<LadderPrompt>(), ("movement", root.GetComponent<PlayerMovement>()), ("interactor", root.GetComponent<PlayerInteractor>()), ("up", tombol[0]), ("down", tombol[1]));
        PrefabUtility.SaveAsPrefabAsset(root, path); PrefabUtility.UnloadPrefabContents(root); log.AppendLine("Player_Rex: PenandaTangga dipasang");
    }

    static void Palka()
    {
        var l = Object.FindObjectsByType<Ladder>(FindObjectsInactive.Include).OrderBy(x => Mathf.Abs(x.transform.position.x + x.GetComponent<BoxCollider2D>().offset.x - 204.375f)).First();
        var pintu = Object.FindObjectsByType<SecretMissionDoor>(FindObjectsInactive.Include).FirstOrDefault(d => d.name == "PintuKeluar_SM_Masuk");
        if (pintu == null) { log.AppendLine("! PintuKeluar_SM_Masuk tidak ditemukan"); return; }
        Set(l, ("topExit", (object)pintu), ("topExitDrop", 2.5f)); log.AppendLine($"  {l.name}: ujung atas = {pintu.name}");
    }

    static void Ventilasi()
    {
        var v = Object.FindObjectsByType<BoxCollider2D>(FindObjectsInactive.Include).FirstOrDefault(c => c.name.EndsWith("_saluran_ventilasi"));
        if (v == null) { log.AppendLine("! saluran ventilasi tidak ditemukan"); return; }
        v.name = "SatuArah_saluran_ventilasi"; v.usedByEffector = true;
        var e = v.GetComponent<PlatformEffector2D>(); if (e == null) e = v.gameObject.AddComponent<PlatformEffector2D>();
        e.useOneWay = true; e.surfaceArc = 160f; log.AppendLine($"  {v.name}: satu arah, atas y {v.bounds.max.y:0.##}");
    }

    static void Set(Object o, params (string nama, object nilai)[] isi)
    {
        var so = new SerializedObject(o);
        foreach (var (nama, nilai) in isi)
        {
            var p = so.FindProperty(nama);
            switch (nilai)
            {
                case Vector2 v: p.vector2Value = v; break;
                case bool b: p.boolValue = b; break;
                case float f: p.floatValue = f; break;
                case int i: p.intValue = i; break;
                default: p.objectReferenceValue = (Object)nilai; break;
            }
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
