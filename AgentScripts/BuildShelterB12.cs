// PERHATIAN (9 Desember 2026): sebagian ketinggian platform di builder ini melanggar batas lompat GDD 9.1. Setelah menjalankan
// builder ini, jalankan juga AgentScripts/FixJumpHeights.cs, lalu periksa dengan AgentScripts/ProbeReach.cs.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Core;
using LastResistance.Enemies;
using LastResistance.Interaction;
using LastResistance.Level;
using LastResistance.Lives;
using LastResistance.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

// Tahap 4b: Secret Mission Shelter B-12 (GDD A.7, 9.4, LDD 1.3). Usulan: dibangun di scene Ruined City yang sama, di
// x 398–451 (di kanan tembok level x 309, tidak terlihat dari area utama). Lantai di y 0, langit-langit y 11.
//   Langkan masuk x 400–406 (permukaan y 6): pintu keluar + checkpoint pintu masuk.
//   Lantai x 407–441. Jalur atas: platform satu arah y 3 (x 410–426), 2 duri + 2 duri jatuh. Jalur bawah: lubang 2 tile
//   di x 413–414 dan 419–420. Ruang tengah x 427–438: 3 Zombie Man. Platform y 3 (x 439–441), ruang peti x 442–449
//   (permukaan y 6): peti Amunisi Kejut + pintu keluar, tanpa musuh (GDD 9.4).
// Pintu gorong-gorong di S4 (x 151) membawa pemain masuk. Warna tile lebih gelap dari area utama (GDD A.7).
public static class BuildShelterB12
{
    const string Root = "Assets/_Project";
    const string Scene = Root + "/Scenes/Level1_RuinedCity.unity";
    const int X0 = 398, X1 = 451, Bottom = -6, Ceil = 11;
    static readonly Color Tint = new Color(0.55f, 0.5f, 0.62f); // lebih gelap dan keunguan (usulan, GDD 7.3 Secret Mission)

    static Tilemap ground;
    static Dictionary<string, TileBase> tiles;

    static void Cell(int x, int y, string tile)
    {
        var p = new Vector3Int(x, y, 0);
        ground.SetTile(p, tiles[tile]);
        ground.SetTileFlags(p, TileFlags.None);
        ground.SetColor(p, Tint);
    }

    // Blok padat dari y Bottom sampai permukaan topY (sel topY-1 = baris permukaan).
    static void Solid(int x0, int x1, int topY)
    {
        for (int x = x0; x <= x1; x++)
            for (int y = Bottom; y < topY; y++)
            {
                string t = y < topY - 1 ? ((x * 7 + y * 3) % 5 == 0 ? "RC_FillCracked" : "RC_Fill")
                         : x == x0 ? "RC_TopLeft" : x == x1 ? "RC_TopRight" : "RC_Top";
                Cell(x, y, t);
            }
    }

    static void Wall(int x0, int x1, int y0, int y1)
    {
        for (int x = x0; x <= x1; x++) for (int y = y0; y <= y1; y++) Cell(x, y, (x + y) % 4 == 0 ? "RC_WallDamaged" : "RC_Wall");
    }

    static Sprite CulvertSprite()
    {
        string path = Root + "/Art/Environment/RuinedCity/Prototype32/Culvert_Door.png";
        var tex = new Texture2D(64, 64, TextureFormat.RGBA32, false);
        var clear = new Color32(0, 0, 0, 0); var frame = new Color32(92, 92, 98, 255); var frameHi = new Color32(128, 128, 134, 255);
        var dark = new Color32(12, 12, 18, 255); var bar = new Color32(70, 66, 64, 255); var rust = new Color32(120, 64, 36, 255);
        for (int y = 0; y < 64; y++)
            for (int x = 0; x < 64; x++)
            {
                float cx = x - 31.5f, cy = y - 38f;
                bool archOuter = y < 38 ? (x >= 6 && x <= 57) : cx * cx + cy * cy <= 26f * 26f;
                bool archInner = y < 38 ? (x >= 11 && x <= 52 && y >= 0) : cx * cx + cy * cy <= 21f * 21f;
                Color32 c = clear;
                if (archOuter && !archInner) c = (y > 40 || x < 8) ? frameHi : frame;
                else if (archInner)
                {
                    c = dark;
                    if ((x - 11) % 8 < 2 && y < 52) c = (y % 11 == 3) ? rust : bar;           // jeruji tegak
                    if (y == 30 || y == 31) c = bar;                                        // palang datar
                }
                tex.SetPixel(x, y, c);
            }
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path);
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = 32; ti.filterMode = FilterMode.Point; ti.textureCompression = TextureImporterCompression.Uncompressed; ti.mipmapEnabled = false;
        var s = new TextureImporterSettings(); ti.ReadTextureSettings(s);
        s.spriteAlignment = (int)SpriteAlignment.Custom; s.spritePivot = new Vector2(0.5f, 0f);
        ti.SetTextureSettings(s); ti.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static GameObject promptTemplate;

    static SecretMissionDoor Door(Transform parent, string name, float x, float y, Sprite sprite, SecretMission mission, bool entrance)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = new Vector3(x, y, 0f);
        var sr = go.AddComponent<SpriteRenderer>(); sr.sprite = sprite; sr.sortingOrder = -1;
        var box = go.AddComponent<BoxCollider2D>(); box.isTrigger = true; box.size = new Vector2(1.6f, 2f); box.offset = new Vector2(0f, 1f);
        var prompt = Object.Instantiate(promptTemplate, go.transform);
        prompt.name = "Prompt_E"; prompt.transform.localPosition = new Vector3(0f, 2.4f, 0f); prompt.SetActive(false);
        var d = go.AddComponent<SecretMissionDoor>();
        var so = new SerializedObject(d);
        so.FindProperty("prompt").objectReferenceValue = prompt;
        so.FindProperty("area").objectReferenceValue = box;
        so.FindProperty("mission").objectReferenceValue = mission;
        so.FindProperty("entrance").boolValue = entrance;
        so.ApplyModifiedPropertiesWithoutUndo();
        return d;
    }

    static GameObject Place(string prefab, Transform parent, float x, float y, string name)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/" + prefab), parent);
        go.transform.position = new Vector3(x, y, 0f);
        go.name = name;
        return go;
    }

    static Transform girderTemplate;

    // Platform satu arah seperti Girder di BuildRuinedCityLayout: tile visual dari platform yang sudah ada.
    static void Girder(Transform parent, int x0, int x1, float topY)
    {
        var go = new GameObject($"Platform_{x0}_{x1}_y{topY}") { layer = 6 };
        go.transform.SetParent(parent, false);
        go.transform.position = new Vector3(x0, topY, 0f);
        var tileSrs = girderTemplate.GetComponentsInChildren<SpriteRenderer>();
        var pL = tileSrs.First().sprite; var pR = tileSrs.Last().sprite; var pM = tileSrs.Length > 2 ? tileSrs[1].sprite : pL;
        float sy = tileSrs.First().transform.localPosition.y;
        for (int i = 0; i < x1 - x0; i++)
        {
            var t = new GameObject("Tile") { layer = 6 };
            t.transform.SetParent(go.transform, false);
            t.transform.localPosition = new Vector3(i + 0.5f, sy, 0f);
            var sr = t.AddComponent<SpriteRenderer>();
            sr.sprite = i == 0 ? pL : i == x1 - x0 - 1 ? pR : pM; sr.sortingOrder = 1; sr.color = Tint;
        }
        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(x1 - x0, 0.25f); col.offset = new Vector2((x1 - x0) * 0.5f, -0.125f); col.usedByEffector = true;
        var eff = go.AddComponent<PlatformEffector2D>(); eff.useOneWay = true; eff.surfaceArc = 160f;
    }

    static void Pit(Transform parent, string name, float x0, float width)
    {
        var pit = new GameObject(name);
        pit.transform.SetParent(parent, false);
        pit.transform.position = new Vector3(x0 + width / 2f, Bottom - 1f, 0f);
        var pc = pit.AddComponent<BoxCollider2D>(); pc.isTrigger = true; pc.size = new Vector2(width, 2f);
        pit.AddComponent<PitZone>();
    }

    static void Lamp(Transform parent, float x, float y, float radius, float intensity)
    {
        var go = new GameObject("Lampu");
        go.transform.SetParent(parent, false);
        go.transform.position = new Vector3(x, y, 0f);
        var l = go.AddComponent<Light2D>();
        l.lightType = Light2D.LightType.Point; l.pointLightOuterRadius = radius; l.pointLightInnerRadius = 0.5f;
        l.falloffIntensity = 0.6f; l.color = new Color(1f, 0.78f, 0.5f); l.intensity = intensity;
    }

    public static string Run()
    {
        var log = new StringBuilder();
        var scene = EditorSceneManager.OpenScene(Scene, OpenSceneMode.Single);
        var all = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToList();
        ground = all.First(t => t.name == "Ground" && t.GetComponent<Tilemap>() != null).GetComponent<Tilemap>();
        tiles = new Dictionary<string, TileBase>();
        foreach (var p in ground.cellBounds.allPositionsWithin)
        {
            var t = ground.GetTile(p);
            if (t != null && !tiles.ContainsKey(t.name)) tiles[t.name] = t;
        }
        promptTemplate = all.First(t => t.name == "Prompt_E").gameObject;
        girderTemplate = all.First(t => t.name.StartsWith("Platform_") && t.GetComponent<PlatformEffector2D>() != null && t.childCount >= 3);
        var level = all.First(t => t.name == "Level");

        // Bersihkan versi lama (builder bisa dijalankan ulang).
        var oldGroup = level.Find("SM_ShelterB12"); if (oldGroup != null) Object.DestroyImmediate(oldGroup.gameObject);
        foreach (var n in new[] { "PintuGorong_S4", "TitikKembali_Shelter" })
        { var o = all.FirstOrDefault(t => t != null && t.name == n); if (o != null) Object.DestroyImmediate(o.gameObject); }
        for (int x = X0; x <= X1 + 1; x++) for (int y = Bottom; y <= Ceil + 1; y++) ground.SetTile(new Vector3Int(x, y, 0), null);

        var g = new GameObject("SM_ShelterB12").transform;
        g.SetParent(level, false);

        // ---------- Tile ----------
        Wall(X0, X0 + 1, Bottom, Ceil);          // tembok kiri
        Wall(X1 - 1, X1, Bottom, Ceil);          // tembok kanan
        Wall(X0, X1, Ceil, Ceil);                // langit-langit
        Solid(X0 + 2, 406, 6);                    // langkan pintu masuk
        foreach (var (a, b) in new[] { (407, 412), (415, 418), (421, 441) }) Solid(a, b, 0); // lantai, lubang 413–414 dan 419–420
        Solid(442, X1 - 2, 6);                    // ruang peti
        ground.CompressBounds();
        // Collider gabungan Tilemap tidak ikut diperbarui saat tile diisi lewat skrip: nyalakan ulang lalu bangun geometrinya.
        var tcol = ground.GetComponent<TilemapCollider2D>(); tcol.enabled = false; tcol.enabled = true;
        ground.GetComponent<CompositeCollider2D>().GenerateGeometry();
        Pit(g, "PitZone_SM_1", 413, 2);
        Pit(g, "PitZone_SM_2", 419, 2);
        Girder(g, 410, 427, 3f);                  // jalur atas
        Girder(g, 438, 442, 3f);                  // tangga ke ruang peti

        // Latar gelap ruang bawah tanah di belakang tile (usulan).
        var bg = new GameObject("LatarGelap").AddComponent<SpriteRenderer>();
        bg.transform.SetParent(g, false);
        bg.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/_Placeholder/Square32.png");
        bg.transform.position = new Vector3((X0 + X1 + 1) / 2f, (Bottom + Ceil + 1) / 2f, 0f);
        bg.transform.localScale = new Vector3(X1 - X0 + 1, Ceil - Bottom + 1, 1f);
        bg.color = new Color(0.09f, 0.08f, 0.11f); bg.sortingOrder = -3;

        // ---------- Rintangan, musuh, peti ----------
        Place("Level/Spike.prefab", g, 414.5f, 3f, "Spike_SM_1");
        Place("Level/Spike.prefab", g, 421.5f, 3f, "Spike_SM_2");
        var fd1 = Place("Level/FallingDebris.prefab", g, 417f, 3f, "DuriJatuh_SM_1");
        Place("Level/FallingDebris.prefab", g, 424f, 3f, "DuriJatuh_SM_2");
        var chunk = fd1.GetComponent<FallingDebris>() != null ? new SerializedObject(fd1.GetComponent<FallingDebris>()).FindProperty("chunk").objectReferenceValue as Transform : null;
        log.AppendLine($"Duri jatuh: potongan di ketinggian {(chunk != null ? chunk.position.y.ToString("0.##") : "?")} (langit-langit y {Ceil})");
        foreach (var (x, i) in new[] { (430f, 1), (433f, 2), (436f, 3) }) Place("Enemies/Zombie_Man.prefab", g, x, 0.02f, $"ZombieMan_SM_{i}");

        var chest = Place("Level/ItemChest.prefab", g, 446.5f, 6f, "PetiSecret_ShelterB12");
        var cso = new SerializedObject(chest.GetComponent<ItemChest>());
        cso.FindProperty("mode").enumValueIndex = (int)ItemChest.Mode.Secret;
        cso.FindProperty("specialAmmo").objectReferenceValue = AssetDatabase.LoadAssetAtPath<SpecialAmmoData>(Root + "/Data/SpecialAmmo_Kejut.asset");
        cso.FindProperty("chestId").stringValue = "Peti_ShelterB12";
        cso.ApplyModifiedPropertiesWithoutUndo();

        Lamp(g, 403f, 9f, 6f, 0.9f);
        Lamp(g, 418f, 7f, 7f, 0.6f);
        Lamp(g, 433f, 6f, 7f, 0.8f);
        Lamp(g, 446f, 9f, 6f, 1f);

        // ---------- Checkpoint, pintu, pengatur ----------
        var cpIn = Place("Level/Checkpoint.prefab", g, 403f, 6f, "Checkpoint_ShelterMasuk");
        var back = Place("Level/Checkpoint.prefab", level.Cast<Transform>().First(t => t.name.StartsWith("S4")), 152.5f, 0f, "TitikKembali_Shelter");
        back.GetComponent<Collider2D>().enabled = false;   // hanya posisi respawn, bukan checkpoint yang bisa dilewati
        foreach (var sr in back.GetComponentsInChildren<SpriteRenderer>()) sr.enabled = false;
        foreach (var c in back.GetComponentsInChildren<Collider2D>()) c.enabled = false;

        var smGo = new GameObject("SecretMission_ShelterB12");
        smGo.transform.SetParent(g, false);
        var sm = smGo.AddComponent<SecretMission>();
        var smso = new SerializedObject(sm);
        smso.FindProperty("entryCheckpoint").objectReferenceValue = cpIn.GetComponent<Checkpoint>();
        smso.FindProperty("returnPoint").objectReferenceValue = back.GetComponent<Checkpoint>();
        smso.FindProperty("cameraFollow").objectReferenceValue = Object.FindAnyObjectByType<CameraFollow>();
        smso.FindProperty("cameraMin").vector2Value = new Vector2(X0, -3f);
        smso.FindProperty("cameraMax").vector2Value = new Vector2(X1 + 1, Ceil + 1);
        smso.ApplyModifiedPropertiesWithoutUndo();

        var culvert = CulvertSprite();
        Door(level.Cast<Transform>().First(t => t.name.StartsWith("S4")), "PintuGorong_S4", 151f, 0f, culvert, sm, true);
        Door(g, "PintuKeluar_SM_Masuk", 400.9f, 6f, culvert, sm, false);
        Door(g, "PintuKeluar_SM_Peti", 448.6f, 6f, culvert, sm, false);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.AppendLine($"Shelter B-12: x {X0}–{X1}, tile {tiles.Count} jenis, 3 Zombie Man, peti Amunisi Kejut, 3 pintu, checkpoint masuk");
        return log.ToString();
    }
}
