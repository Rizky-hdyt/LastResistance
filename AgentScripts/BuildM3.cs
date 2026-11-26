using System.Linq;
using System.Text;
using LastResistance.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

// M3 – Graybox Ruined City dengan Tilemap 32x32: S0, S1, CP1, S2 (Level Design Document 1.1–1.2).
// Ukuran segmen di bawah adalah USULAN tata letak; batasnya mengikuti GDD 9.1 (batas aman jalur wajib).
public static class BuildM3
{
    const string Root = "Assets/_Project";
    const string ScenePath = Root + "/Scenes/Level1_RuinedCity.unity";
    const string EnvP32 = Root + "/Art/Environment/RuinedCity/Prototype32/";
    const string ObjP32 = Root + "/Art/Objects/Prototype32/";
    const string TileDir = EnvP32 + "Tiles/";
    const string LevelPrefabs = Root + "/Prefabs/Level/";
    const int GroundLayer = 6;

    // ---- Tata letak (tile; lantai atas di y = 0; 1 tile = 1 unit) ----
    const int LevelMinX = -1;           // dinding kiri (awal area)
    const int LevelMaxX = 91;           // dinding kanan (akhir prototipe)
    const int FloorBottomY = -6;        // dasar tanah yang digambar
    const int WallTopY = 12;
    static readonly Vector2 Spawn = new Vector2(3f, 1f);   // tengah badan; kaki di y = 0

    // S0 Start: datar dan aman, platform rendah dari mobil (LDD 1.2)
    const int S0Start = 0, S0End = 30;
    static readonly float[] CarX = { 10f, 19f };
    // S1 Rintangan pertama: satu lubang kecil, lalu deretan duri pendek (LDD 1.2)
    const int S1Start = 30, S1End = 48;
    const int HoleX = 34, HoleWidth = 2;                   // < batas aman celah 3 tile (GDD 9.1)
    // 2 duri: dengan lompatan penuh, kaki di atas ujung duri (0,5 tile) hanya ±3,65 tile horizontal,
    // sedangkan 3 duri + lebar badan butuh 4 tile → tidak bisa dilewati tanpa kena. 2 duri butuh 3 tile.
    const int SpikeX = 40, SpikeCount = 2;
    // CP1
    const float Cp1X = 48f;
    // S2 Mutant: jalan dengan reruntuhan rendah (LDD 1.2)
    const int S2Start = 49, S2End = 90;
    static readonly float[] RubbleX = { 58f, 69f, 79f };

    static readonly Color SkyColor = new Color(0.29f, 0.21f, 0.33f);   // senja keunguan (GDD 7.3)

    static void EnsureFolder(string path)
    {
        path = path.TrimEnd('/');
        if (AssetDatabase.IsValidFolder(path)) return;
        int slash = path.LastIndexOf('/');
        EnsureFolder(path.Substring(0, slash));
        AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1));
    }

    static Tile MakeTile(string name, string spritePath)
    {
        string path = TileDir + name + ".asset";
        var tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
        if (tile == null) { tile = ScriptableObject.CreateInstance<Tile>(); AssetDatabase.CreateAsset(tile, path); }
        tile.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        tile.colliderType = Tile.ColliderType.Grid;
        EditorUtility.SetDirty(tile);
        return tile;
    }

    static GameObject SpritePrefab(string name, string spritePath, int layer, int order, bool solid, bool trigger, Vector2? triggerSize = null, Vector2? triggerOffset = null)
    {
        var go = new GameObject(name) { layer = layer };
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        sr.sortingOrder = order;
        var b = sr.sprite.bounds;
        if (solid)
        {
            var col = go.AddComponent<BoxCollider2D>();
            col.size = b.size; col.offset = b.center;
        }
        if (trigger)
        {
            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = triggerSize ?? (Vector2)b.size;
            col.offset = triggerOffset ?? (Vector2)b.center;
        }
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, LevelPrefabs + name + ".prefab");
        Object.DestroyImmediate(go);
        return prefab;
    }

    static void Place(GameObject prefab, Transform parent, float x, float y, string name = null)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        go.transform.position = new Vector3(x, y, 0f);
        if (name != null) go.name = name;
    }

    static void Label(string text, float x, float y, Transform parent)
    {
        var go = new GameObject("Label " + text) { tag = "EditorOnly" };   // tidak ikut build
        go.transform.SetParent(parent, false);
        go.transform.position = new Vector3(x, y, 0f);
        var tm = go.AddComponent<TextMesh>();
        tm.text = text;
        tm.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        tm.fontSize = 32; tm.characterSize = 0.08f;
        tm.anchor = TextAnchor.LowerCenter; tm.color = new Color(1f, 1f, 1f, 0.8f);
        go.GetComponent<MeshRenderer>().sharedMaterial = tm.font.material;
    }

    public static string Run()
    {
        var log = new StringBuilder();
        EnsureFolder(TileDir);
        EnsureFolder(LevelPrefabs);

        var tops = Enumerable.Range(1, 4).Select(i => MakeTile($"Ground_Top_{i}", EnvP32 + $"Ground_Top_{i}.png")).ToArray();
        var fill = MakeTile("Ground_Fill", EnvP32 + "Ground_Fill.png");
        log.AppendLine("Tile: Ground_Top_1..4, Ground_Fill");

        // Prefab objek level. Script perilaku (damage duri, checkpoint) ditambahkan di M4.
        var car = SpritePrefab("Car_Platform", EnvP32 + "Car_Overturned.png", GroundLayer, 1, solid: true, trigger: false);
        var rubble = SpritePrefab("Rubble_Low", EnvP32 + "Rubble.png", GroundLayer, 1, solid: true, trigger: false);
        var spike = SpritePrefab("Spike", ObjP32 + "Spike.png", 0, 2, solid: false, trigger: true);
        var checkpoint = SpritePrefab("Checkpoint", ObjP32 + "Checkpoint_Off.png", 0, 1, solid: false, trigger: true,
            triggerSize: new Vector2(1f, 8f), triggerOffset: new Vector2(0f, 4f)); // pita vertikal: terpicu walau dilewati sambil melompat
        log.AppendLine("Prefab: Car_Platform, Rubble_Low, Spike, Checkpoint");

        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        foreach (var old in scene.GetRootGameObjects().Where(g => g.name == "Level" || g.name == "Player_Rex" || g.name == "PlayerSpawn"))
            Object.DestroyImmediate(old);

        // Grid + Tilemap tanah dengan collider gabungan (tanpa sambungan antar-tile).
        var level = new GameObject("Level");
        var grid = level.AddComponent<Grid>();
        grid.cellSize = Vector3.one;
        var groundGo = new GameObject("Ground") { layer = GroundLayer };
        groundGo.transform.SetParent(level.transform, false);
        var tm = groundGo.AddComponent<Tilemap>();
        groundGo.AddComponent<TilemapRenderer>().sortingOrder = 0;
        var rb = groundGo.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;
        var composite = groundGo.AddComponent<CompositeCollider2D>();
        composite.geometryType = CompositeCollider2D.GeometryType.Polygons;
        var tmc = groundGo.AddComponent<TilemapCollider2D>();
        // compositeOperation di-set SETELAH tile terpasang; jika lebih dulu, geometri gabungan tidak terbentuk.

        bool IsHole(int x) => x >= HoleX && x < HoleX + HoleWidth;
        int placed = 0;
        for (int x = LevelMinX; x <= LevelMaxX; x++)
        {
            bool wall = x == LevelMinX || x == LevelMaxX;
            if (IsHole(x)) continue;
            int top = wall ? WallTopY : -1;
            for (int y = FloorBottomY; y <= top; y++)
            {
                var t = (y == -1 && !wall) ? tops[Mathf.Abs(x * 7 + 3) % 4] : fill;
                tm.SetTile(new Vector3Int(x, y, 0), t);
                placed++;
            }
        }
        tmc.ProcessTilemapChanges();
        tmc.compositeOperation = Collider2D.CompositeOperation.Merge;
        tmc.ProcessTilemapChanges();
        composite.GenerateGeometry();
        log.AppendLine($"Tilemap: {placed} tile, lubang x {HoleX}..{HoleX + HoleWidth - 1}, collider gabungan {composite.pathCount} path");
        if (composite.pathCount == 0) log.AppendLine("PERINGATAN: collider tanah kosong!");

        // Segmen
        Transform Seg(string n) { var t = new GameObject(n).transform; t.SetParent(level.transform, false); return t; }
        var s0 = Seg("S0_Start");
        foreach (var cx in CarX) Place(car, s0, cx, 0f);
        var s1 = Seg("S1_RintanganPertama");
        for (int i = 0; i < SpikeCount; i++) Place(spike, s1, SpikeX + i + 0.5f, 0f, $"Spike_{i + 1}");
        // Zona lubang: trigger di bawah lubang. Perilakunya (kehilangan 1 nyawa) ditambahkan di M4.
        var pit = new GameObject("PitZone_S1");
        pit.transform.SetParent(s1, false);
        pit.transform.position = new Vector3(HoleX + HoleWidth / 2f, FloorBottomY - 1f, 0f);
        var pitCol = pit.AddComponent<BoxCollider2D>();
        pitCol.isTrigger = true; pitCol.size = new Vector2(HoleWidth, 2f);
        var cp = Seg("CP1");
        Place(checkpoint, cp, Cp1X, 0f, "Checkpoint_CP1");
        var s2 = Seg("S2_Mutant");
        foreach (var rx in RubbleX) Place(rubble, s2, rx, 0f);

        var labels = Seg("_Labels");
        labels.gameObject.tag = "EditorOnly";
        Label("S0 Start", (S0Start + S0End) / 2f, 5f, labels);
        Label("S1 Rintangan pertama", (S1Start + S1End) / 2f, 5f, labels);
        Label("CP1", Cp1X, 3f, labels);
        Label("S2 Mutant", (S2Start + S2End) / 2f, 5f, labels);

        // Pemain dan kamera
        var spawn = new GameObject("PlayerSpawn");
        spawn.transform.position = Spawn;
        var player = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/Player_Rex.prefab"), scene);
        player.transform.position = Spawn;

        var camGo = scene.GetRootGameObjects().First(g => g.GetComponent<Camera>() != null);
        var cam = camGo.GetComponent<Camera>();
        cam.backgroundColor = SkyColor;
        cam.clearFlags = CameraClearFlags.SolidColor;
        var follow = camGo.GetComponent<CameraFollow>() ?? camGo.AddComponent<CameraFollow>();
        follow.Target = player.transform;
        follow.SetBounds(new Vector2(LevelMinX, FloorBottomY), new Vector2(LevelMaxX + 1, 30f));
        camGo.transform.position = new Vector3(Spawn.x, Spawn.y, -10f);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        log.AppendLine($"Scene: {ScenePath} | spawn {Spawn} | S0 {S0Start}-{S0End}, S1 {S1Start}-{S1End}, CP1 {Cp1X}, S2 {S2Start}-{S2End}");
        return log.ToString();
    }
}
