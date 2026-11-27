using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

// Ganti tampilan Ruined City dengan aset baru (Assets/bg_ruined_city, Assets/env_ruined_city):
// latar parallax 4 lapis, tile tanah (permukaan, tepi lubang, isi), tembok batas dan fasad, platform satu arah.
// Mobil, tiang checkpoint, dan lampu jalan tetap memakai sprite lama (permintaan tim). File asli disalin, tidak diubah.
public static class BuildRuinedCityReskin
{
    const string Root = "Assets/_Project";
    const string Out = Root + "/Art/Environment/RuinedCity/Pixel/";
    const string ScenePath = Root + "/Scenes/Level1_RuinedCity.unity";
    const string OldP32 = Root + "/Art/Environment/RuinedCity/Prototype32/";

    static readonly string[] BgFiles = { "bg_rc_0_sky", "bg_rc_1_far", "bg_rc_2_mid", "bg_rc_3_near" };
    static readonly string[] TileFiles =
    {
        "tile_rc_ground_top", "tile_rc_ground_top_left", "tile_rc_ground_top_right", "tile_rc_ground_fill",
        "tile_rc_ground_fill_cracked", "tile_rc_ground_side_left_usulan", "tile_rc_ground_side_right_usulan",
        "tile_rc_wall", "tile_rc_wall_damaged", "tile_rc_platform_left", "tile_rc_platform_mid", "tile_rc_platform_right",
    };

    static void EnsureFolder(string path)
    {
        path = path.TrimEnd('/');
        if (AssetDatabase.IsValidFolder(path)) return;
        int slash = path.LastIndexOf('/');
        EnsureFolder(path.Substring(0, slash));
        AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1));
    }

    static string CopyIn(string src, string dstFolder)
    {
        string dst = dstFolder + Path.GetFileName(src);
        if (AssetDatabase.LoadAssetAtPath<Texture2D>(dst) == null) AssetDatabase.CopyAsset(src, dst);
        var ti = (TextureImporter)AssetImporter.GetAtPath(dst);
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = 32;
        ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.mipmapEnabled = false;
        ti.wrapMode = TextureWrapMode.Clamp;
        var s = new TextureImporterSettings();
        ti.ReadTextureSettings(s);
        s.spriteMeshType = SpriteMeshType.FullRect;
        s.spriteAlignment = (int)SpriteAlignment.Center;
        ti.SetTextureSettings(s);
        ti.SaveAndReimport();
        return dst;
    }

    static Sprite Spr(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(Out + "Tiles/" + name + ".png");

    static Tile MakeTile(string name, string sprite, Tile.ColliderType collider)
    {
        string path = Out + "TileAssets/" + name + ".asset";
        var t = AssetDatabase.LoadAssetAtPath<Tile>(path);
        if (t == null) { t = ScriptableObject.CreateInstance<Tile>(); AssetDatabase.CreateAsset(t, path); }
        t.sprite = Spr(sprite);
        t.colliderType = collider;
        t.flags = TileFlags.None; // warna per sel (gradasi gelap tanah bawah) harus tetap tersimpan
        EditorUtility.SetDirty(t);
        return t;
    }

    // Baris teratas yang berisi piksel, diukur dari tepi atas sprite (px).
    static int TopTransparentRows(Sprite s)
    {
        string p = AssetDatabase.GetAssetPath(s);
        var tex = new Texture2D(2, 2); tex.LoadImage(File.ReadAllBytes(p));
        int rows = 0;
        for (int y = tex.height - 1; y >= 0; y--)
        {
            bool any = false;
            for (int x = 0; x < tex.width && !any; x++) any = tex.GetPixel(x, y).a > 0.5f;
            if (any) break;
            rows++;
        }
        Object.DestroyImmediate(tex);
        return rows;
    }

    const float BgStreetRowBelowCenter = 120f; // baris 300 − tengah 180

    static int Hash(int x, int y) { unchecked { int h = x * 73856093 ^ y * 19349663; return h & 0x7fffffff; } }

    // Tata letak tanah (BuildM3 + BuildLevelExtension).
    const int LevelMinX = -1, LevelMaxX = 236, FloorBottomY = -6, WallTopY = 12;
    static readonly HashSet<int> Holes = new HashSet<int> { 34, 35, 158, 159, 165, 166, 167 };
    static Color RowTint(int y) => y >= -1 ? Color.white : y == -2 ? new Color(0.55f, 0.52f, 0.55f) : y == -3 ? new Color(0.3f, 0.28f, 0.32f) : new Color(0.16f, 0.15f, 0.18f);

    static int CountTiles(Tilemap t) { int n = 0; foreach (var p in t.cellBounds.allPositionsWithin) if (t.HasTile(p)) n++; return n; }

    // Fasad gedung runtuh: tinggi kolom bervariasi, tile dibalik acak, gelap agar terbaca sebagai latar.
    static void Facade(Tilemap decor, Tile a, Tile damaged, int x0, int x1, int minH, int maxH)
    {
        for (int x = x0; x < x1; x++)
        {
            int hash = (x * 73856093) ^ 19349663;
            int h = minH + Mathf.Abs(hash % (maxH - minH + 1));
            if (x == x0 || x == x1 - 1) h = Mathf.Max(2, h - 3);
            float shade = 0.3f + 0.08f * Mathf.Abs((hash >> 3) % 3) / 2f;
            for (int y = 0; y < h; y++)
            {
                var p = new Vector3Int(x, y, 0);
                int th = (x * 31 + y * 17) & 7;
                decor.SetTile(p, Hash(x, y) % 11 == 0 ? damaged : a);
                decor.SetTileFlags(p, TileFlags.None);
                decor.SetTransformMatrix(p, Matrix4x4.Scale(new Vector3((th & 1) == 0 ? 1f : -1f, 1f, 1f)));
                float rowDark = y == h - 1 ? 0.85f : 1f;
                decor.SetColor(p, new Color(shade * rowDark, shade * 0.95f * rowDark, shade * 1.05f * rowDark));
            }
        }
    }

    public static string Run()
    {
        var log = new StringBuilder();
        EnsureFolder(Out + "BG"); EnsureFolder(Out + "Tiles"); EnsureFolder(Out + "TileAssets");
        foreach (var f in BgFiles) CopyIn($"Assets/bg_ruined_city/{f}.png", Out + "BG/");
        foreach (var f in TileFiles) CopyIn($"Assets/env_ruined_city/tiles/{f}.png", Out + "Tiles/");
        log.AppendLine($"Disalin: {BgFiles.Length} lapisan latar, {TileFiles.Length} tile → {Out}");

        // Scene dibuka DULU: OpenScene membongkar aset yang belum dirujuk scene, sehingga Tile yang dimuat sebelumnya
        // menjadi objek mati dan SetTile memasang kosong.
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var top = MakeTile("RC_Top", "tile_rc_ground_top", Tile.ColliderType.Grid);
        var topL = MakeTile("RC_TopLeft", "tile_rc_ground_top_left", Tile.ColliderType.Grid);
        var topR = MakeTile("RC_TopRight", "tile_rc_ground_top_right", Tile.ColliderType.Grid);
        var fill = MakeTile("RC_Fill", "tile_rc_ground_fill", Tile.ColliderType.Grid);
        var fillC = MakeTile("RC_FillCracked", "tile_rc_ground_fill_cracked", Tile.ColliderType.Grid);
        var sideL = MakeTile("RC_SideLeft", "tile_rc_ground_side_left_usulan", Tile.ColliderType.Grid);
        var sideR = MakeTile("RC_SideRight", "tile_rc_ground_side_right_usulan", Tile.ColliderType.Grid);
        var wall = MakeTile("RC_Wall", "tile_rc_wall", Tile.ColliderType.Grid);
        var wallD = MakeTile("RC_WallDamaged", "tile_rc_wall_damaged", Tile.ColliderType.Grid);
        var decoWall = MakeTile("RC_DecorWall", "tile_rc_wall", Tile.ColliderType.None);
        var decoWallD = MakeTile("RC_DecorWallDamaged", "tile_rc_wall_damaged", Tile.ColliderType.None);
        AssetDatabase.SaveAssets();

        var level = GameObject.Find("Level").transform;

        // ---- Tanah dan tembok batas: dibangun dari tata letak (BuildM3 + BuildLevelExtension) ----
        var groundGo = level.Find("Ground").gameObject;
        var tm = groundGo.GetComponent<Tilemap>();
        tm.ClearAllTiles();
        bool Solid(int x, int y)
        {
            if (x < LevelMinX || x > LevelMaxX || y < FloorBottomY) return false;
            if (x == LevelMinX || x == LevelMaxX) return y <= WallTopY;      // tembok batas kiri dan kanan
            if (Holes.Contains(x)) return false;
            return y <= -1;
        }
        int counted = 0, walls = 0, edges = 0;
        for (int x = LevelMinX; x <= LevelMaxX; x++)
            for (int y = FloorBottomY; y <= WallTopY; y++)
            {
                if (!Solid(x, y)) continue;
                TileBase nt;
                if (x == LevelMinX || x == LevelMaxX) { nt = Hash(x, y) % 6 == 0 ? wallD : wall; walls++; }
                else
                {
                    bool up = Solid(x, y + 1), left = Solid(x - 1, y), right = Solid(x + 1, y);
                    if (!up) nt = !left ? topL : !right ? topR : top;
                    else nt = !left ? sideL : !right ? sideR : (Hash(x, y) % 7 == 0 ? fillC : fill);
                    if (!left || !right) edges++;
                }
                var p = new Vector3Int(x, y, 0);
                tm.SetTile(p, nt);
                tm.SetTileFlags(p, TileFlags.None);
                tm.SetColor(p, RowTint(y));
                counted++;
            }
        var tmc = groundGo.GetComponent<TilemapCollider2D>();
        var comp = groundGo.GetComponent<CompositeCollider2D>();
        tmc.compositeOperation = Collider2D.CompositeOperation.None;
        tmc.ProcessTilemapChanges();
        tmc.compositeOperation = Collider2D.CompositeOperation.Merge;
        tmc.ProcessTilemapChanges();
        comp.GenerateGeometry();
        log.AppendLine($"Tanah: {counted} sel ({walls} sel tembok batas, {edges} sel tepi lubang/tembok), tile terpasang {CountTiles(tm)}, collider {comp.pathCount} path");

        // ---- Fasad gedung (dekorasi tanpa collider), sama dengan BuildLevelExtension.Facade ----
        var decor = level.Find("Decor").GetComponent<Tilemap>();
        decor.ClearAllTiles();
        Facade(decor, decoWall, decoWallD, 95, 114, 6, 8);
        Facade(decor, decoWall, decoWallD, 176, 190, 6, 7);
        log.AppendLine($"Fasad: {CountTiles(decor)} sel tile tembok baru");

        // ---- Platform satu arah (girder S3 dan balok reruntuhan jatuh) ----
        var oldL = AssetDatabase.LoadAssetAtPath<Sprite>(OldP32 + "Girder_L.png");
        var oldM = AssetDatabase.LoadAssetAtPath<Sprite>(OldP32 + "Girder_M.png");
        var oldR = AssetDatabase.LoadAssetAtPath<Sprite>(OldP32 + "Girder_R.png");
        var newL = Spr("tile_rc_platform_left"); var newM = Spr("tile_rc_platform_mid"); var newR = Spr("tile_rc_platform_right");
        // Samakan tepi atas gambar: permukaan pijakan tetap di tempat yang sama dengan collider.
        // Tepi atas yang terlihat (dari pivot tengah) = tinggi/2 − baris transparan di atas.
        float oldTop = oldM.bounds.size.y * 0.5f - TopTransparentRows(oldM) / 32f;
        float newTop = newM.bounds.size.y * 0.5f - TopTransparentRows(newM) / 32f;
        float shift = oldTop - newTop;
        int swapped = SwapSprites(Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include), oldL, oldM, oldR, newL, newM, newR, shift);
        var debrisPath = Root + "/Prefabs/Level/FallingDebris.prefab";
        var pr = PrefabUtility.LoadPrefabContents(debrisPath);
        int inPrefab = SwapSprites(pr.GetComponentsInChildren<SpriteRenderer>(true), oldL, oldM, oldR, newL, newM, newR, shift);
        PrefabUtility.SaveAsPrefabAsset(pr, debrisPath);
        PrefabUtility.UnloadPrefabContents(pr);
        log.AppendLine($"Platform: {swapped} sprite di scene + {inPrefab} di prefab FallingDebris (geser y {shift:0.###})");

        // ---- Latar parallax ----
        var bgRoot = GameObject.Find("Background").transform;
        var cam = Camera.main;
        float camY = cam.transform.position.y;
        string[] layerNames = { "BG_Layer_1", "BG_Layer_2", "BG_Layer_3" };
        for (int i = 0; i < 3; i++)
        {
            var layer = bgRoot.Find(layerNames[i]);
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(Out + "BG/" + BgFiles[i + 1] + ".png");
            float w = sp.bounds.size.x;
            for (int k = layer.childCount - 1; k >= 0; k--) Object.DestroyImmediate(layer.GetChild(k).gameObject);
            // Dasar jalan di gambar latar ada di baris 300 dari 360 (120 px di bawah tengah): sejajarkan dengan permukaan tanah y = 0.
            layer.position = new Vector3(cam.transform.position.x, BgStreetRowBelowCenter / 32f, 0f);
            for (int k = -1; k <= 1; k++)
            {
                var c = new GameObject($"Copy_{k + 1}");
                c.transform.SetParent(layer, false);
                c.transform.localPosition = new Vector3(k * w, 0f, 0f);
                var sr = c.AddComponent<SpriteRenderer>();
                sr.sprite = sp; sr.sortingOrder = -30 + i * 10; sr.color = Color.white;
            }
            var so = new SerializedObject(layer.GetComponent<ParallaxLayer>());
            so.FindProperty("width").floatValue = w;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        var sky = cam.transform.Find("BG_Sky");
        var skySr = sky.GetComponent<SpriteRenderer>();
        skySr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Out + "BG/bg_rc_0_sky.png");
        sky.localScale = Vector3.one;
        sky.localPosition = new Vector3(0f, 0f, 10f);
        log.AppendLine("Latar: langit (menempel kamera) + jauh 0,9 / tengah 0,7 / dekat 0,5, lebar 20 tile, menyambung");

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        return log.ToString();
    }

    static int SwapSprites(IEnumerable<SpriteRenderer> srs, Sprite oL, Sprite oM, Sprite oR, Sprite nL, Sprite nM, Sprite nR, float shift)
    {
        int n = 0;
        foreach (var sr in srs)
        {
            Sprite ns = sr.sprite == oL ? nL : sr.sprite == oM ? nM : sr.sprite == oR ? nR : null;
            if (ns == null) continue;
            sr.sprite = ns;
            var p = sr.transform.localPosition; sr.transform.localPosition = new Vector3(p.x, p.y + shift, p.z);
            n++;
        }
        return n;
    }
}
