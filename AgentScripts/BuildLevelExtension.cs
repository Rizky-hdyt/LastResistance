using System.Linq;
using System.Text;
using LastResistance.Enemies;
using LastResistance.Level;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

// Perpanjangan Ruined City (Level Design Document 1.1–1.2): S3, CP2, S4, CP3, S5, CP4, S6 (arena boss tanpa boss),
// tanah bawah digelapkan bergradasi, dan reruntuhan jatuh. Level S0–S2 yang sudah ada tidak dibangun ulang.
// Ukuran dan posisi di bawah adalah USULAN tata letak; batasnya mengikuti GDD 9.1 (batas aman) dan 9.5 (arena ≥ 40 tile).
public static class BuildLevelExtension
{
    const string Root = "Assets/_Project";
    const string ScenePath = Root + "/Scenes/Level1_RuinedCity.unity";
    const string P32 = Root + "/Art/Environment/RuinedCity/Prototype32/";
    const string ObjP32 = Root + "/Art/Objects/Prototype32/";
    const int GroundLayer = 6;

    const int OldEndWall = 91;    // dinding akhir prototipe lama (dibuka)
    const int NewEndWall = 236;   // dinding akhir baru (setelah arena boss)
    const int FloorBottomY = -6, WallTopY = 12;
    static readonly int[] HoleCells = { 158, 159, 165, 166, 167 }; // S5: lubang 2 tile, lalu lubang 3 tile

    // Gradasi tanah bawah: baris permukaan (y = -1) normal, lalu makin gelap (USULAN warna).
    static Color RowTint(int y) => y >= -1 ? Color.white : y == -2 ? new Color(0.55f, 0.52f, 0.55f) : y == -3 ? new Color(0.3f, 0.28f, 0.32f) : new Color(0.16f, 0.15f, 0.18f);

    static GameObject Prefab(string path) => AssetDatabase.LoadAssetAtPath<GameObject>(path);
    static Sprite Spr(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(path);

    static Transform Seg(Transform level, string name)
    {
        var old = level.Find(name);
        if (old != null) Object.DestroyImmediate(old.gameObject);
        var t = new GameObject(name).transform;
        t.SetParent(level, false);
        return t;
    }

    static GameObject Place(GameObject prefab, Transform parent, float x, float y, string name)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        go.transform.position = new Vector3(x, y, 0f);
        go.name = name;
        return go;
    }

    static void Label(Transform parent, string text, float x, float y, Color color)
    {
        return; // revisi 29 Nov 2026: tanpa label penjelas di dalam gim
        var go = new GameObject("Label " + text) { tag = "EditorOnly" };
        go.transform.SetParent(parent, false);
        go.transform.position = new Vector3(x, y, 0f);
        var tm = go.AddComponent<TextMesh>();
        tm.text = text; tm.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        tm.fontSize = 32; tm.characterSize = 0.07f; tm.anchor = TextAnchor.LowerCenter; tm.color = color;
        go.GetComponent<MeshRenderer>().sharedMaterial = tm.font.material;
    }

    // Platform girder satu arah (bisa ditembus dari bawah), permukaan atas di topY, dari x0 sampai x1 (eksklusif).
    static void Girder(Transform parent, int x0, int x1, float topY)
    {
        var go = new GameObject($"Girder_{x0}_{x1}_y{topY}") { layer = GroundLayer };
        go.transform.SetParent(parent, false);
        go.transform.position = new Vector3(x0, topY, 0f);
        for (int x = x0; x < x1; x++)
        {
            var t = new GameObject("Tile") { layer = GroundLayer };
            t.transform.SetParent(go.transform, false);
            t.transform.localPosition = new Vector3(x - x0 + 0.5f, 0f, 0f);
            var sr = t.AddComponent<SpriteRenderer>();
            sr.sprite = Spr(P32 + (x == x0 ? "Girder_L" : x == x1 - 1 ? "Girder_R" : "Girder_M") + ".png");
            sr.sortingOrder = 1;
        }
        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(x1 - x0, 0.25f);
        col.offset = new Vector2((x1 - x0) * 0.5f, -0.125f);
        col.usedByEffector = true;
        var eff = go.AddComponent<PlatformEffector2D>();
        eff.useOneWay = true;
        eff.surfaceArc = 160f;
    }

    // Fasad gedung runtuh (dekorasi tanpa collider) di Tilemap Decor: tinggi kolom bervariasi (puncak tidak rata),
    // tile dibalik acak agar tidak tampak berulang, dan gelap supaya terbaca sebagai latar, bukan pijakan.
    static void Facade(Tilemap decor, Tile a, Tile b, int x0, int x1, int minH, int maxH)
    {
        for (int x = x0; x < x1; x++)
        {
            int hash = (x * 73856093) ^ 19349663;
            int h = minH + Mathf.Abs(hash % (maxH - minH + 1));
            if (x == x0 || x == x1 - 1) h = Mathf.Max(2, h - 3); // tepi gedung lebih runtuh
            float shade = 0.3f + 0.08f * Mathf.Abs((hash >> 3) % 3) / 2f;
            for (int y = 0; y < h; y++)
            {
                var p = new Vector3Int(x, y, 0);
                int th = (x * 31 + y * 17) & 7;
                decor.SetTile(p, th < 4 ? a : b);
                decor.SetTileFlags(p, TileFlags.None);
                decor.SetTransformMatrix(p, Matrix4x4.Scale(new Vector3((th & 1) == 0 ? 1f : -1f, 1f, 1f)));
                float rowDark = y == h - 1 ? 0.85f : 1f; // baris puncak sedikit lebih gelap
                decor.SetColor(p, new Color(shade * rowDark, shade * 0.95f * rowDark, shade * 1.05f * rowDark));
            }
        }
    }

    static Tile MakeTile(string name, string spritePath, Tile.ColliderType collider)
    {
        string path = P32 + "Tiles/" + name + ".asset";
        var tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
        if (tile == null) { tile = ScriptableObject.CreateInstance<Tile>(); AssetDatabase.CreateAsset(tile, path); }
        tile.sprite = Spr(spritePath);
        tile.colliderType = collider;
        tile.flags = TileFlags.None; // tanpa LockColor/LockTransform agar warna dan balik per sel tersimpan
        EditorUtility.SetDirty(tile);
        return tile;
    }

    static GameObject MakeDebrisPrefab()
    {
        var go = new GameObject("FallingDebris");
        var trig = go.AddComponent<BoxCollider2D>();
        trig.isTrigger = true;
        trig.size = new Vector2(2f, 4.8f); trig.offset = new Vector2(0f, 2.4f); // area pemicu selebar 2 tile (Tabel Data 8)

        var ledge = new GameObject("Ledge");                                   // balok tempat reruntuhan bergantung (dekorasi)
        ledge.transform.SetParent(go.transform, false);
        ledge.transform.localPosition = new Vector3(0f, 6.25f, 0f);
        for (int i = 0; i < 3; i++)
        {
            var t = new GameObject("Tile"); t.transform.SetParent(ledge.transform, false);
            t.transform.localPosition = new Vector3(i - 1f, 0f, 0f);
            var lsr = t.AddComponent<SpriteRenderer>();
            lsr.sprite = Spr(P32 + (i == 0 ? "Girder_L" : i == 2 ? "Girder_R" : "Girder_M") + ".png");
            lsr.sortingOrder = 1;
        }

        var chunk = new GameObject("Chunk");
        chunk.transform.SetParent(go.transform, false);
        chunk.transform.localPosition = new Vector3(0f, 4.9f, 0f);
        var sr = chunk.AddComponent<SpriteRenderer>();
        sr.sprite = Spr(P32 + "Rubble.png");
        sr.sortingOrder = 4;

        var fd = go.AddComponent<FallingDebris>();
        var so = new SerializedObject(fd);
        so.FindProperty("chunk").objectReferenceValue = chunk.transform;
        so.FindProperty("chunkSprite").objectReferenceValue = sr;
        so.FindProperty("pebbleSprite").objectReferenceValue = Spr(Root + "/Art/_Placeholder/Square32.png");
        so.FindProperty("groundMask").intValue = 1 << GroundLayer;
        so.ApplyModifiedPropertiesWithoutUndo();

        var prefab = PrefabUtility.SaveAsPrefabAsset(go, Root + "/Prefabs/Level/FallingDebris.prefab");
        Object.DestroyImmediate(go);
        return prefab;
    }

    public static string Run()
    {
        var log = new StringBuilder();
        var top = Enumerable.Range(1, 4).Select(i => AssetDatabase.LoadAssetAtPath<Tile>($"{P32}Tiles/Ground_Top_{i}.asset")).ToArray();
        var fill = AssetDatabase.LoadAssetAtPath<Tile>(P32 + "Tiles/Ground_Fill.asset");
        // Tile bawaan memakai LockColor: warna per sel (gradasi gelap) akan di-reset ke putih saat dimuat. Lepas kuncinya.
        foreach (var t in top.Append(fill)) { t.flags = TileFlags.None; EditorUtility.SetDirty(t); }
        AssetDatabase.SaveAssets();
        var wallA = MakeTile("Wall_A", P32 + "Wall_A.png", Tile.ColliderType.None);
        var wallB = MakeTile("Wall_B", P32 + "Wall_B.png", Tile.ColliderType.None);
        var debrisPrefab = MakeDebrisPrefab();

        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var level = GameObject.Find("Level").transform;
        var groundGo = level.Find("Ground").gameObject;
        var tm = groundGo.GetComponent<Tilemap>();

        // ---- Tanah: buka dinding lama, perpanjang sampai dinding baru ----
        for (int x = OldEndWall; x <= NewEndWall + 1; x++)
            for (int y = FloorBottomY; y <= WallTopY; y++) tm.SetTile(new Vector3Int(x, y, 0), null);
        for (int x = OldEndWall; x <= NewEndWall; x++)
        {
            if (HoleCells.Contains(x)) continue;
            bool wall = x == NewEndWall;
            for (int y = FloorBottomY; y <= (wall ? WallTopY : -1); y++)
                tm.SetTile(new Vector3Int(x, y, 0), (y == -1 && !wall) ? top[Mathf.Abs(x * 7 + 3) % 4] : fill);
        }

        // ---- Gradasi gelap tanah bawah di seluruh level ----
        var bounds = tm.cellBounds;
        int tinted = 0;
        foreach (var p in bounds.allPositionsWithin)
        {
            if (!tm.HasTile(p)) continue;
            tm.SetTileFlags(p, TileFlags.None);
            tm.SetColor(p, RowTint(p.y));
            if (p.y <= -2) tinted++;
        }

        var tmc = groundGo.GetComponent<TilemapCollider2D>();
        var comp = groundGo.GetComponent<CompositeCollider2D>();
        tmc.ProcessTilemapChanges();
        comp.GenerateGeometry();
        log.AppendLine($"Tanah: x {OldEndWall}–{NewEndWall}, lubang S5 di {string.Join(",", HoleCells)}, {tinted} tile bawah digelapkan, collider {comp.pathCount} path");

        // ---- Tilemap dekorasi (fasad gedung) ----
        var decorT = level.Find("Decor");
        Tilemap decor;
        if (decorT == null)
        {
            var d = new GameObject("Decor");
            d.transform.SetParent(level, false);
            decor = d.AddComponent<Tilemap>();
            d.AddComponent<TilemapRenderer>().sortingOrder = -2;
        }
        else { decor = decorT.GetComponent<Tilemap>(); decor.ClearAllTiles(); }

        var labelColor = new Color(1f, 0.85f, 0.4f, 0.9f);
        var checkpoint = Prefab(Root + "/Prefabs/Level/Checkpoint.prefab");
        var car = Prefab(Root + "/Prefabs/Level/Car_Platform.prefab");
        var spike = Prefab(Root + "/Prefabs/Level/Spike.prefab");
        var mutant = Prefab(Root + "/Prefabs/Enemies/Mutant.prefab");

        // ---- S3: gedung rusak bertingkat (Soldier di ketinggian berbeda, nanti) ----
        var s3 = Seg(level, "S3_GedungBertingkat");
        Facade(decor, wallA, wallB, 95, 114, 6, 8);
        Girder(s3, 96, 101, 2f);    // tingkat 1: +2 tile dari tanah
        Girder(s3, 101, 106, 4f);   // tingkat 2: +2
        Girder(s3, 106, 113, 6f);   // atap: +2
        Label(s3, "Soldier (nanti)", 103.5f, 4.3f, labelColor);
        Label(s3, "Soldier (nanti)", 110f, 6.3f, labelColor);
        Label(s3, "Peti biasa di atap (nanti)", 112f, 7.3f, labelColor);
        Label(s3, "Peti rifle (nanti)", 122f, 1.2f, labelColor);
        Label(s3, "S3 Gedung bertingkat", 108f, 9f, Color.white);

        var cp2 = Seg(level, "CP2"); Place(checkpoint, cp2, 127f, 0f, "Checkpoint_CP2");

        // ---- S4: petunjuk Secret Mission ----
        var s4 = Seg(level, "S4_PetunjukSecret");
        var lamp = new GameObject("Lampu_Petunjuk");
        lamp.transform.SetParent(s4, false);
        lamp.transform.position = new Vector3(136f, 0f, 0f);
        var lsr = lamp.AddComponent<SpriteRenderer>(); lsr.sprite = Spr(P32 + "Streetlamp_Lit.png"); lsr.sortingOrder = -1;
        var lamp2 = new GameObject("Lampu_Padam");
        lamp2.transform.SetParent(s4, false);
        lamp2.transform.position = new Vector3(130f, 0f, 0f);
        var lsr2 = lamp2.AddComponent<SpriteRenderer>(); lsr2.sprite = Spr(P32 + "Streetlamp_Off.png"); lsr2.sortingOrder = -1;
        Place(mutant, s4, 146f, 0.02f, "Mutant_4");
        Label(s4, "Pintu Secret Mission (nanti)", 141f, 1.2f, labelColor);
        Label(s4, "Soldier (nanti)", 149f, 2.4f, labelColor);
        Label(s4, "S4 Petunjuk Secret Mission", 140f, 9f, Color.white);

        var cp3 = Seg(level, "CP3"); Place(checkpoint, cp3, 152f, 0f, "Checkpoint_CP3");

        // ---- S5: ujian gabungan ----
        var s5 = Seg(level, "S5_UjianGabungan");
        Place(car, s5, 162f, 0f, "Mobil_Pijakan");
        Place(spike, s5, 172.5f, 0f, "Spike_S5_1");
        Place(spike, s5, 173.5f, 0f, "Spike_S5_2");
        Facade(decor, wallA, wallB, 176, 190, 6, 7);
        Place(debrisPrefab, s5, 179f, 0f, "Reruntuhan_1");
        Place(debrisPrefab, s5, 186f, 0f, "Reruntuhan_2");
        foreach (var (x0, w, name) in new[] { (158f, 2f, "PitZone_S5_A"), (165f, 3f, "PitZone_S5_B") })
        {
            var pit = new GameObject(name);
            pit.transform.SetParent(s5, false);
            pit.transform.position = new Vector3(x0 + w / 2f, FloorBottomY - 1f, 0f);
            var pc = pit.AddComponent<BoxCollider2D>(); pc.isTrigger = true; pc.size = new Vector2(w, 2f);
            pit.AddComponent<PitZone>();
        }
        Label(s5, "Pintu masuk Soldier bantuan (nanti)", 190f, 1.2f, labelColor);
        Label(s5, "S5 Ujian gabungan", 172f, 9f, Color.white);

        var cp4 = Seg(level, "CP4"); Place(checkpoint, cp4, 193f, 0f, "Checkpoint_CP4");

        // ---- S6: arena boss (≥ 40 tile, GDD 9.5) dengan 2 mobil penghalang ----
        var s6 = Seg(level, "S6_ArenaBoss");
        Place(car, s6, 205f, 0f, "Penghalang_1");
        Place(car, s6, 225f, 0f, "Penghalang_2");
        Label(s6, "S6 Arena boss – The Mutated Brute (nanti)", 215f, 9f, Color.white);

        // ---- Pengaman jatuh di bawah seluruh level ----
        var bawah = scene.GetRootGameObjects().First(g => g.name == "PitZone_Bawah");
        bawah.transform.position = new Vector3((NewEndWall - 5) / 2f, -10f, 0f);
        bawah.GetComponent<BoxCollider2D>().size = new Vector2(NewEndWall + 10f, 2f);

        // Latar bawah gelap juga diperpanjang.
        var fillBg = GameObject.Find("Background/BG_FillBawah");
        if (fillBg != null) { fillBg.transform.position = new Vector3(NewEndWall / 2f, fillBg.transform.position.y, 0f); fillBg.transform.localScale = new Vector3(NewEndWall + 60f, fillBg.transform.localScale.y, 1f); }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        log.AppendLine("S3 (girder y 2/4/6 + fasad), CP2 x127, S4 (lampu + Mutant_4), CP3 x152, S5 (lubang 2 & 3, mobil, 2 duri, 2 reruntuhan jatuh), CP4 x193, S6 arena x195–235");
        return log.ToString();
    }
}
