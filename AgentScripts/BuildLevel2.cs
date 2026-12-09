// PERHATIAN (9 Desember 2026): sebagian ketinggian platform di builder ini melanggar batas lompat GDD 9.1. Setelah menjalankan
// builder ini, jalankan juga AgentScripts/FixJumpHeights.cs, lalu periksa dengan AgentScripts/ProbeReach.cs.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Core;
using LastResistance.Enemies;
using LastResistance.Interaction;
using LastResistance.Inventory;
using LastResistance.Level;
using LastResistance.Lives;
using LastResistance.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

// Tahap 7b revisi GDD 9 Desember 2026: scene Level2_Factory (Abandoned Factory) sesuai LDD 2.1–2.3 (usulan).
// Scene disalin dari Level1_RuinedCity (pemain, HUD, pause, kamera, manajer), lalu isi level diganti. Tile dan latar
// pabrik dibuat sebagai piksel placeholder (GDD 7.3: cokelat karat, baja abu kebiruan, oranye, merah) sampai aset final ada.
// Objek yang dipakai ulang dari Ruined City: NPC, gerbang berkunci, gerbang keluar, pintu keluar area, peti persediaan,
// tuas. Catatan: OpenScene (Single) membuang aset yang tidak dipakai scene, jadi aset dimuat sesudah scene dibuka.
public static class BuildLevel2
{
    const string Root = "Assets/_Project";
    const string Src = Root + "/Scenes/Level1_RuinedCity.unity";
    const string Dst = Root + "/Scenes/Level2_Factory.unity";
    const string Art = Root + "/Art/Environment/Factory/";
    const int Bottom = -6, Roof = 12, LeftWall = -1, RightWall = 279;
    const int SmX0 = 298, SmX1 = 341, SmRoof = 16;

    static Tilemap ground;
    static Tile top, fill, wall;
    static Sprite pL, pM, pR; static float platY;
    static GameObject promptTemplate;
    static StringBuilder log;

    // ---------- Gambar piksel ----------
    static Sprite Png(string path, int w, int h, System.Func<int, int, Color32> px, Vector2 pivot)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) tex.SetPixel(x, y, px(x, y));
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path);
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = 32; ti.filterMode = FilterMode.Point; ti.textureCompression = TextureImporterCompression.Uncompressed; ti.mipmapEnabled = false;
        var s = new TextureImporterSettings(); ti.ReadTextureSettings(s);
        s.spriteAlignment = (int)SpriteAlignment.Custom; s.spritePivot = pivot; s.spriteMeshType = SpriteMeshType.FullRect;
        ti.SetTextureSettings(s); ti.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static int H(int x, int y) { unchecked { int h = x * 73856093 ^ y * 19349663; return h & 0x7fffffff; } }
    static Color32 C(int r, int g, int b, int a = 255) => new Color32((byte)r, (byte)g, (byte)b, (byte)a);

    // Pelat baja lantai: tepi atas terang, paku keling, karat.
    static Color32 TopPx(int x, int y)
    {
        if (y >= 29) return y == 31 ? C(150, 156, 168) : C(118, 124, 138);
        if (y == 28) return C(36, 36, 44);
        if ((x == 4 || x == 27) && y == 24) return C(160, 164, 172);
        if (H(x, y) % 37 == 0) return C(122, 72, 42);
        return (y > 20) ? C(78, 84, 98) : C(62, 66, 78);
    }
    // Isi: logam gelap berkarat.
    static Color32 FillPx(int x, int y)
    {
        if (x == 0 || y == 0) return C(30, 28, 34);
        int h = H(x / 2, y / 2) % 29;
        return h == 0 ? C(96, 56, 36) : h < 3 ? C(54, 48, 52) : C(44, 40, 46);
    }
    // Dinding: panel baja dengan sambungan tiap 16 px.
    static Color32 WallPx(int x, int y)
    {
        if (x % 16 == 0 || y % 16 == 0) return C(34, 36, 44);
        if ((x % 16 == 2 || x % 16 == 13) && (y % 16 == 2 || y % 16 == 13)) return C(120, 126, 138);
        if (H(x, y) % 41 == 0) return C(104, 62, 40);
        return y % 16 > 11 ? C(66, 72, 86) : C(56, 60, 72);
    }

    // Latar 640×360 (sama dengan ukuran latar Ruined City). Lapis jauh: siluet pabrik, cerobong, tangki.
    static Color32 BgFar(int x, int y)
    {
        int col = x / 40; int h = 120 + H(col, 7) % 110;
        bool building = y < h;
        bool chimney = (col % 3 == 1) && x % 40 >= 16 && x % 40 <= 23 && y < h + 70;
        bool window = building && (x % 12 == 5) && (y % 14 == 6) && H(x / 12, y / 14) % 5 == 0;
        if (window) return C(210, 120, 50, 255);
        if (building || chimney) return C(26, 28, 38, 255);
        return C(0, 0, 0, 0);
    }
    // Lapis tengah: rangka baja dan pipa horizontal.
    static Color32 BgMid(int x, int y)
    {
        bool beam = (x % 120 >= 0 && x % 120 <= 5) && y < 300;
        bool truss = y < 300 && x % 120 < 60 && Mathf.Abs((x % 60) - (y % 60)) <= 1 && x % 120 > 5;
        bool pipe = (y >= 200 && y <= 207) || (y >= 90 && y <= 95 && x % 200 < 150);
        bool lamp = (y >= 196 && y <= 199) && x % 80 == 40;
        if (lamp) return C(255, 150, 60, 255);
        if (pipe) return y == 207 || y == 95 ? C(70, 72, 84, 255) : C(44, 46, 58, 255);
        if (beam || truss) return C(38, 40, 52, 255);
        return C(0, 0, 0, 0);
    }
    // Lapis dekat: pipa besar dan tiang di bawah.
    static Color32 BgNear(int x, int y)
    {
        bool bigPipe = y >= 40 && y <= 58 && x % 320 < 260;
        bool post = x % 160 >= 70 && x % 160 <= 84 && y < 140;
        bool valve = post && y >= 120 && y <= 126;
        if (valve) return C(150, 60, 40, 255);
        if (bigPipe) return y >= 54 ? C(80, 76, 84, 255) : (y <= 43 ? C(36, 32, 38, 255) : C(56, 52, 60, 255));
        if (post) return x % 160 == 70 ? C(70, 72, 84, 255) : C(48, 50, 62, 255);
        return C(0, 0, 0, 0);
    }
    static Color32 Sky(int x, int y) { float t = y / 360f; return C((int)Mathf.Lerp(14, 34, t), (int)Mathf.Lerp(12, 24, t), (int)Mathf.Lerp(20, 32, t), 255); }

    // Generator 64×64, panel 24×32, kabel 32×4, pintu bantuan pabrik 64×96 (2×3 tile).
    static Color32 GenPx(int x, int y)
    {
        if (x < 2 || x > 61 || y > 55) return C(0, 0, 0, 0);
        bool edge = x == 2 || x == 61 || y == 55 || y == 0;
        float dx = x - 20, dy = y - 34; bool dial = dx * dx + dy * dy <= 64;
        bool needle = dial && Mathf.Abs(dx + dy * 0.6f) < 1.2f && dy > 0;
        bool vent = x >= 36 && x <= 56 && y >= 12 && y <= 44 && y % 4 == 0;
        if (edge) return C(28, 28, 34);
        if (needle) return C(220, 60, 40);
        if (dial) return C(200, 196, 180);
        if (vent) return C(30, 30, 36);
        return y > 48 ? C(160, 120, 50) : C(120, 92, 44);
    }
    static Color32 PanelPx(int x, int y)
    {
        bool edge = x == 0 || x == 23 || y == 0 || y == 31;
        bool slot = x >= 8 && x <= 15 && y >= 10 && y <= 22;
        if (edge) return C(28, 28, 34);
        if (slot) return (x == 8 || x == 15 || y == 10 || y == 22) ? C(20, 20, 24) : C(60, 58, 64);
        return y > 25 ? C(200, 180, 60) : C(110, 116, 126);
    }
    static Color32 CablePx(int x, int y) => y >= 1 && y <= 2 ? C(230, 230, 230) : C(0, 0, 0, 0);
    static Color32 DoorPx(int x, int y)
    {
        if (x < 4 || x > 59 || y > 88) return C(0, 0, 0, 0);
        bool frame = x < 9 || x > 54 || y > 83;
        if (frame) return (x == 4 || x == 59 || y == 88) ? C(28, 28, 34) : C(130, 100, 50);
        bool slat = y % 8 == 0;
        return slat ? C(34, 34, 40) : C(70, 72, 82);
    }

    // ---------- Tile dan geometri ----------
    static Tile MakeTile(string name, Sprite s)
    {
        string path = Art + "Tiles/" + name + ".asset";
        var t = AssetDatabase.LoadAssetAtPath<Tile>(path);
        if (t == null) { t = ScriptableObject.CreateInstance<Tile>(); AssetDatabase.CreateAsset(t, path); }
        t.sprite = s; t.colliderType = Tile.ColliderType.Grid; EditorUtility.SetDirty(t);
        return t;
    }

    static void Solid(int x0, int x1, int topY, int fromY = Bottom)
    {
        for (int x = x0; x <= x1; x++) for (int y = fromY; y < topY; y++) ground.SetTile(new Vector3Int(x, y, 0), y == topY - 1 ? top : fill);
    }
    static void Wall(int x0, int x1, int y0, int y1)
    {
        for (int x = x0; x <= x1; x++) for (int y = y0; y <= y1; y++) ground.SetTile(new Vector3Int(x, y, 0), wall);
    }

    static GameObject Girder(Transform parent, int x0, int x1, float topY, string name = null)
    {
        var go = new GameObject(name ?? $"Platform_{x0}_{x1}_y{topY}") { layer = 6 };
        go.transform.SetParent(parent, false);
        go.transform.position = new Vector3(x0, topY, 0f);
        for (int i = 0; i < x1 - x0; i++)
        {
            var t = new GameObject("Tile") { layer = 6 }; t.transform.SetParent(go.transform, false);
            t.transform.localPosition = new Vector3(i + 0.5f, platY, 0f);
            var sr = t.AddComponent<SpriteRenderer>(); sr.sprite = i == 0 ? pL : i == x1 - x0 - 1 ? pR : pM; sr.sortingOrder = 1;
            sr.color = new Color(0.8f, 0.85f, 0.95f);
        }
        var col = go.AddComponent<BoxCollider2D>(); col.size = new Vector2(x1 - x0, 0.25f); col.offset = new Vector2((x1 - x0) * 0.5f, -0.125f); col.usedByEffector = true;
        var eff = go.AddComponent<PlatformEffector2D>(); eff.useOneWay = true; eff.surfaceArc = 160f;
        return go;
    }

    static void Mover(Transform parent, int x0, int x1, float topY, Vector2 travel, MovingPlatformData data, string name)
    {
        var mp = Girder(parent, x0, x1, topY, name);
        var rb = mp.AddComponent<Rigidbody2D>(); rb.bodyType = RigidbodyType2D.Kinematic;
        var mov = mp.AddComponent<MovingPlatform>();
        var so = new SerializedObject(mov); so.FindProperty("data").objectReferenceValue = data; so.FindProperty("travel").vector2Value = travel; so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void Pit(Transform parent, string name, float x0, float width)
    {
        var pit = new GameObject(name); pit.transform.SetParent(parent, false);
        pit.transform.position = new Vector3(x0 + width / 2f, Bottom - 1f, 0f);
        var pc = pit.AddComponent<BoxCollider2D>(); pc.isTrigger = true; pc.size = new Vector2(width, 2f);
        pit.AddComponent<PitZone>();
    }

    static GameObject Place(string prefab, Transform parent, float x, float y, string name)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/" + prefab), parent);
        go.transform.position = new Vector3(x, y, 0f); go.name = name;
        return go;
    }

    static ItemChest Chest(Transform parent, float x, float y, string name)
    {
        var c = Place("Level/ItemChest.prefab", parent, x, y, name).GetComponent<ItemChest>();
        var so = new SerializedObject(c); so.FindProperty("chestId").stringValue = name; so.ApplyModifiedPropertiesWithoutUndo();
        return c;
    }

    static ElectricHazard Puddle(Transform parent, float x, float y, bool intermittent, float phase, string name)
    {
        var e = Place("Level/Electric_Puddle.prefab", parent, x, y, name).GetComponent<ElectricHazard>();
        var so = new SerializedObject(e); so.FindProperty("intermittent").boolValue = intermittent; so.FindProperty("phaseOffset").floatValue = phase; so.ApplyModifiedPropertiesWithoutUndo();
        return e;
    }

    static Turret TurretAt(Transform parent, float x, float y, int facing, string name)
    {
        var t = Place("Level/Turret.prefab", parent, x, y, name).GetComponent<Turret>();
        var so = new SerializedObject(t); so.FindProperty("facing").intValue = facing; so.ApplyModifiedPropertiesWithoutUndo();
        if (facing > 0) { var s = t.transform.localScale; s.x = -1f; t.transform.localScale = s; }
        return t;
    }

    static Transform Seg(Transform level, string name) { var t = new GameObject(name).transform; t.SetParent(level, false); return t; }

    static SpriteRenderer Deco(Transform parent, string name, Sprite s, Vector2 pos, int order, Color color)
    {
        var go = new GameObject(name); go.transform.SetParent(parent, false); go.transform.position = pos;
        var sr = go.AddComponent<SpriteRenderer>(); sr.sprite = s; sr.sortingOrder = order; sr.color = color;
        return sr;
    }

    static void Lamp(Transform parent, float x, float y, Color c, float radius, float intensity)
    {
        var go = new GameObject("Lampu"); go.transform.SetParent(parent, false); go.transform.position = new Vector3(x, y, 0f);
        var l = go.AddComponent<Light2D>(); l.lightType = Light2D.LightType.Point; l.pointLightOuterRadius = radius; l.pointLightInnerRadius = 0.5f;
        l.falloffIntensity = 0.6f; l.color = c; l.intensity = intensity;
    }

    static SecretMissionDoor Door(Transform parent, string name, float x, float y, Sprite sprite, SecretMission mission, bool entrance)
    {
        var go = new GameObject(name); go.transform.SetParent(parent, false); go.transform.position = new Vector3(x, y, 0f);
        var sr = go.AddComponent<SpriteRenderer>(); sr.sprite = sprite; sr.sortingOrder = -1;
        var box = go.AddComponent<BoxCollider2D>(); box.isTrigger = true; box.size = new Vector2(1.6f, 2f); box.offset = new Vector2(0f, 1f);
        var prompt = Object.Instantiate(promptTemplate, go.transform); prompt.name = "Prompt_E"; prompt.transform.localPosition = new Vector3(0f, 2.4f, 0f); prompt.SetActive(false);
        var d = go.AddComponent<SecretMissionDoor>();
        var so = new SerializedObject(d);
        so.FindProperty("prompt").objectReferenceValue = prompt; so.FindProperty("area").objectReferenceValue = box;
        so.FindProperty("mission").objectReferenceValue = mission; so.FindProperty("entrance").boolValue = entrance;
        so.ApplyModifiedPropertiesWithoutUndo();
        return d;
    }

    // Pintu bantuan Soldier (sama dengan BuildRuinedCityLayout.ReinforcementDoorAt), gambar pintu pabrik sendiri.
    static ReinforcementDoor ReinforcementDoorAt(Transform parent, int d, Sprite doorSprite)
    {
        const string B = Root + "/Art/Environment/RuinedCity/Pixel/Building/";
        Deco(parent, $"PintuPabrik_{d}", doorSprite, new Vector2(d, 0f), -1, Color.white);
        var go = new GameObject($"PintuBantuan_{d}"); go.transform.SetParent(parent, false); go.transform.position = new Vector3(d, 0f, 0f);
        var inside = new GameObject("DalamMenyala").AddComponent<SpriteRenderer>(); inside.transform.SetParent(go.transform, false);
        inside.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(B + "Door_Inside_Lit.png"); inside.sortingOrder = 0; inside.enabled = false;
        var spill = new GameObject("CahayaTanah").AddComponent<SpriteRenderer>(); spill.transform.SetParent(go.transform, false);
        spill.transform.localPosition = new Vector3(1f, 0f, 0f);
        spill.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(B + "Door_LightSpill_Red.png"); spill.sortingOrder = 2; spill.enabled = false;
        var unlit = AssetDatabase.FindAssets("Sprite-Unlit-Default t:Material").Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<Material>).FirstOrDefault();
        if (unlit != null) { inside.sharedMaterial = unlit; spill.sharedMaterial = unlit; }
        var lightGo = new GameObject("CahayaDalam"); lightGo.transform.SetParent(go.transform, false); lightGo.transform.localPosition = new Vector3(1f, 1f, 0f);
        var light = lightGo.AddComponent<Light2D>(); light.lightType = Light2D.LightType.Point;
        light.pointLightOuterRadius = 4.5f; light.pointLightInnerRadius = 0.6f; light.falloffIntensity = 0.6f; light.color = new Color(1f, 0.42f, 0.25f); light.intensity = 0f; light.enabled = false;
        var exitPoint = new GameObject("TitikKeluar"); exitPoint.transform.SetParent(go.transform, false); exitPoint.transform.localPosition = new Vector3(1f, 0.02f, 0f);
        var door = go.AddComponent<ReinforcementDoor>();
        var so = new SerializedObject(door);
        so.FindProperty("openOverlay").objectReferenceValue = inside; so.FindProperty("lightSpill").objectReferenceValue = spill;
        so.FindProperty("doorLight").objectReferenceValue = light; so.FindProperty("spawnPoint").objectReferenceValue = exitPoint.transform;
        so.ApplyModifiedPropertiesWithoutUndo();
        return door;
    }

    static void SetRef(Object target, string prop, Object value) { var so = new SerializedObject(target); so.FindProperty(prop).objectReferenceValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
    static void SetArr(Object target, string prop, Object[] values)
    {
        var so = new SerializedObject(target); var p = so.FindProperty(prop); p.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    public static string Run()
    {
        log = new StringBuilder();
        // Gambar dibuat dulu (impor aset), scene dibuka sesudahnya.
        var topS = Png(Art + "Tiles/fx_top.png", 32, 32, TopPx, new Vector2(0.5f, 0.5f));
        var fillS = Png(Art + "Tiles/fx_fill.png", 32, 32, FillPx, new Vector2(0.5f, 0.5f));
        var wallS = Png(Art + "Tiles/fx_wall.png", 32, 32, WallPx, new Vector2(0.5f, 0.5f));
        MakeTile("FX_Top", topS); MakeTile("FX_Fill", fillS); MakeTile("FX_Wall", wallS);
        foreach (var (n, f) in new (string, System.Func<int, int, Color32>)[] { ("bg_fx_1_far", BgFar), ("bg_fx_2_mid", BgMid), ("bg_fx_3_near", BgNear), ("bg_fx_0_sky", Sky) })
            Png(Art + "BG/" + n + ".png", 640, 360, f, new Vector2(0.5f, 0.5f));
        Png(Art + "Props/generator.png", 64, 64, GenPx, new Vector2(0.5f, 0f));
        Png(Art + "Props/panel_fuse.png", 24, 32, PanelPx, new Vector2(0.5f, 0f));
        Png(Art + "Props/cable.png", 32, 4, CablePx, new Vector2(0f, 0.5f));
        Png(Art + "Props/door_factory.png", 64, 96, DoorPx, new Vector2(0f, 0f));
        AssetDatabase.SaveAssets();

        AssetDatabase.DeleteAsset(Dst);
        AssetDatabase.CopyAsset(Src, Dst);
        var scene = EditorSceneManager.OpenScene(Dst, OpenSceneMode.Single);

        // Muat aset sesudah scene dibuka.
        top = AssetDatabase.LoadAssetAtPath<Tile>(Art + "Tiles/FX_Top.asset");
        fill = AssetDatabase.LoadAssetAtPath<Tile>(Art + "Tiles/FX_Fill.asset");
        wall = AssetDatabase.LoadAssetAtPath<Tile>(Art + "Tiles/FX_Wall.asset");
        Sprite S(string p) => AssetDatabase.LoadAssetAtPath<Sprite>(Art + p);
        var mpData = AssetDatabase.LoadAssetAtPath<MovingPlatformData>(Root + "/Data/MovingPlatform_Default.asset");
        var area = AssetDatabase.LoadAssetAtPath<AreaData>(Root + "/Data/Area_AbandonedFactory.asset");
        var fuse = AssetDatabase.LoadAssetAtPath<ItemData>(Root + "/Data/Items/Item_Key_Fuse.asset");
        var spListrik = AssetDatabase.LoadAssetAtPath<SpecialAmmoData>(Root + "/Data/SpecialAmmo_Listrik.asset");
        var soldierFast = AssetDatabase.LoadAssetAtPath<SoldierData>(Root + "/Data/Enemy_Soldier_Cepat.asset");
        var soldierPrefabFast = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/Enemies/Soldier_Cepat.prefab").GetComponent<Soldier>();

        var all = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToList();
        Transform Find(string n) => all.First(t => t != null && t.name == n);
        var level = Find("Level");
        ground = Find("Ground").GetComponent<Tilemap>();
        promptTemplate = Find("Prompt_E").gameObject;
        var plat = all.First(t => t != null && t.name.StartsWith("Platform_") && t.GetComponent<PlatformEffector2D>() != null && t.childCount >= 3);
        var srs = plat.GetComponentsInChildren<SpriteRenderer>(); pL = srs.First().sprite; pR = srs.Last().sprite; pM = srs[1].sprite; platY = srs.First().transform.localPosition.y;

        // Objek yang dipakai ulang: lepas dari grup lama sebelum grup lama dihapus.
        var keep = new Dictionary<string, Transform>();
        foreach (var n in new[] { "NPC_Penyintas", "GerbangKunci", "Gerbang_Keluar", "PintuKeluar_Area1", "PetiPersediaan", "Tuas_S1" })
        { var t = Find(n); t.SetParent(level, true); keep[n] = t; }
        foreach (Transform t in level.Cast<Transform>().ToList())
            if (t.name != "Ground" && t.name != "Decor" && !keep.ContainsKey(t.name)) Object.DestroyImmediate(t.gameObject);
        ground.ClearAllTiles();
        Find("Decor").GetComponent<Tilemap>().ClearAllTiles();

        // ---------- Tile level ----------
        Wall(LeftWall - 1, LeftWall, Bottom, Roof);
        Wall(RightWall, RightWall + 1, Bottom, Roof);
        Wall(LeftWall - 1, RightWall + 1, Roof, Roof);                       // atap pabrik
        var holes = new HashSet<int>(Enumerable.Range(34, 6).Concat(Enumerable.Range(158, 10)));
        for (int x = LeftWall + 1; x < RightWall; x++) if (!holes.Contains(x)) Solid(x, x, 0);
        Solid(44, 46, 2);   // mesin pijakan F1
        Solid(125, 125, 2); Solid(133, 133, 2); // penghalang setinggi 2 tile di koridor turret (F3)
        Solid(140, 140, 1); // dudukan turret
        Solid(226, 228, 2); // mesin press tempat NPC (F5)

        // ---------- Segmen ----------
        var f1 = Seg(level, "F1_Conveyor"); var f2 = Seg(level, "F2_LorongListrik"); var f3 = Seg(level, "F3_KoridorTurret");
        var f4 = Seg(level, "F4_UjianGabungan"); var f5 = Seg(level, "F5_PenyelamatanNPC"); var f6 = Seg(level, "F6_PanelFuse");
        var cp = Seg(level, "Checkpoint");
        foreach (var (x, n) in new[] { (60f, "CP1"), (110f, "CP2"), (150f, "CP3"), (210f, "CP4"), (246f, "CP5") }) Place("Level/Checkpoint.prefab", cp, x, 0f, "Checkpoint_" + n);

        // F1: 2 platform bergerak di atas lubang 6 tile, Zombie Woman pertama.
        Pit(f1, "PitZone_F1", 34f, 6f);
        Mover(f1, 34, 37, 0f, new Vector2(2f, 0f), mpData, "PlatformBergerak_F1");
        Chest(f1, 42f, 0f, "PetiBiasa_F1");
        Place("Enemies/Zombie_Woman.prefab", f1, 52f, 0.02f, "ZombieWoman_1");
        Place("Enemies/Zombie_Man.prefab", f1, 57f, 0.02f, "ZombieMan_1");

        // F2: genangan aktif terus dimatikan tuas, kabel berselang, 2 Soldier cepat di catwalk.
        var tuas = keep["Tuas_S1"]; tuas.SetParent(f2, true); tuas.name = "Tuas_F2"; tuas.position = new Vector3(64f, 0f, 0f);
        var p1 = Puddle(f2, 66f, 0f, false, 0f, "Genangan_F2_1"); var p2 = Puddle(f2, 68f, 0f, false, 0f, "Genangan_F2_2");
        SetRef(tuas.GetComponent<Lever>(), "gate", null);
        SetArr(tuas.GetComponent<Lever>(), "hazards", new Object[] { p1, p2 });
        Chest(f2, 72f, 0f, "PetiBiasa_F2_Bawah");
        Puddle(f2, 80f, 0f, true, 0f, "Kabel_F2_1"); Puddle(f2, 92f, 0f, true, 1f, "Kabel_F2_2");
        Girder(f2, 74, 87, 3f); Girder(f2, 88, 101, 5.5f);
        Place("Enemies/Soldier_Cepat.prefab", f2, 80f, 3.02f, "SoldierCepat_F2_1");
        Place("Enemies/Soldier_Cepat.prefab", f2, 95f, 5.52f, "SoldierCepat_F2_2");
        Chest(f2, 99.5f, 5.5f, "PetiBiasa_F2_Atas");

        // F3: turret di dudukan, penghalang 2 tile, Zombie Woman, Soldier dasar, pintu Hidden Armory.
        TurretAt(f3, 141f, 1.38f, -1, "Turret_F3");
        Place("Enemies/Zombie_Woman.prefab", f3, 118f, 0.02f, "ZombieWoman_2");
        Place("Enemies/Zombie_Woman.prefab", f3, 121f, 0.02f, "ZombieWoman_3");
        Place("Enemies/Soldier.prefab", f3, 129f, 0.02f, "Soldier_F3");
        Chest(f3, 133.5f, 2f, "PetiBiasa_F3");
        Lamp(f3, 145f, 3f, new Color(1f, 0.2f, 0.15f), 3.5f, 0.9f); // petunjuk Secret Mission: lampu merah

        // F4: lubang 10 tile dengan 2 platform bergerak, kabel berselang, kelompok Soldier + pintu bantuan.
        Pit(f4, "PitZone_F4", 158f, 10f);
        Mover(f4, 158, 161, 0f, new Vector2(1.5f, 0f), mpData, "PlatformBergerak_F4_A");
        Mover(f4, 162, 165, 0f, new Vector2(1.5f, 0f), mpData, "PlatformBergerak_F4_B");
        Puddle(f4, 172f, 0f, true, 0f, "Kabel_F4_1"); Puddle(f4, 178f, 0f, true, 1f, "Kabel_F4_2");
        Girder(f4, 185, 191, 3f);
        Chest(f4, 189.5f, 3f, "PetiBiasa_F4");
        var sA = Place("Enemies/Soldier_Cepat.prefab", f4, 195f, 0.02f, "SoldierCepat_F4").GetComponent<Soldier>();
        var sB = Place("Enemies/Soldier.prefab", f4, 198.5f, 0.02f, "Soldier_F4").GetComponent<Soldier>();
        var door = ReinforcementDoorAt(f4, 202, S("Props/door_factory.png"));
        var squad = new GameObject("KelompokSoldier_F4"); squad.transform.SetParent(f4, false);
        var sq = squad.AddComponent<SoldierSquad>();
        SetRef(sq, "data", soldierFast); SetArr(sq, "members", new Object[] { sA, sB }); SetArr(sq, "doors", new Object[] { door });
        SetRef(sq, "reinforcementPrefab", soldierPrefabFast);

        // F5: NPC di atas mesin press, dijaga 2 Zombie Woman + 1 Zombie Man. NPC memberi fuse.
        var guards = new[] { Place("Enemies/Zombie_Woman.prefab", f5, 220f, 0.02f, "ZombieWoman_4"), Place("Enemies/Zombie_Woman.prefab", f5, 233f, 0.02f, "ZombieWoman_5"),
            Place("Enemies/Zombie_Man.prefab", f5, 237f, 0.02f, "ZombieMan_2") }.Select(g => (Object)g.GetComponent<Zombie>()).ToArray();
        var npc = keep["NPC_Penyintas"]; npc.SetParent(f5, true); npc.position = new Vector3(227f, 2f, 0f);
        var ns = npc.GetComponent<NpcSurvivor>();
        SetArr(ns, "guards", guards); SetRef(ns, "reward", fuse);
        var nso = new SerializedObject(ns); nso.FindProperty("thanksText").stringValue = "Terima kasih! Ini fuse untuk panel"; nso.ApplyModifiedPropertiesWithoutUndo();
        npc.GetComponentInChildren<SpriteRenderer>().color = new Color(1f, 0.88f, 0.68f); // baju beda per level (GDD 5.4)
        var nbox = npc.GetComponent<BoxCollider2D>(); nbox.size = new Vector2(3.6f, 3f); nbox.offset = new Vector2(0f, -0.5f);

        // F6: generator → kabel → panel fuse (KeyGate) → gerbang keluar, peti persediaan.
        var gen = Deco(f6, "Generator", S("Props/generator.png"), new Vector2(252f, 0f), -1, Color.white);
        var cables = new List<Object> { gen };
        for (int x = 253; x < 266; x++) cables.Add(Deco(f6, "Kabel", S("Props/cable.png"), new Vector2(x, 0.15f), 3, Color.white));
        var panel = Deco(f6, "PanelFuse", S("Props/panel_fuse.png"), new Vector2(266f, 0.6f), -1, Color.white);
        cables.Add(panel);
        var chest = keep["PetiPersediaan"]; chest.SetParent(f6, true); chest.position = new Vector3(262f, 0f, 0f);
        var gate = keep["Gerbang_Keluar"]; gate.SetParent(f6, true); gate.position = new Vector3(274.6f, gate.position.y, 0f);
        var exit = keep["PintuKeluar_Area1"]; exit.SetParent(f6, true); exit.position = new Vector3(276.4f, exit.position.y, 0f); exit.name = "PintuKeluar_Area2";
        var kg = keep["GerbangKunci"]; kg.SetParent(f6, true); kg.position = new Vector3(266f, 0f, 0f); kg.name = "PanelFuse_Kunci";
        var kgc = kg.GetComponent<KeyGate>();
        SetRef(kgc, "key", fuse); SetArr(kgc, "poweredParts", cables.ToArray());
        var kso = new SerializedObject(kgc); kso.FindProperty("lockedMessage").stringValue = "Panel mati. Butuh fuse"; kso.ApplyModifiedPropertiesWithoutUndo();
        Deco(f6, "PintuKeluar_Bingkai", S("Props/door_factory.png"), new Vector2(273.5f, 0f), -2, new Color(0.7f, 0.7f, 0.75f));
        foreach (var x in new[] { 10f, 50f, 90f, 130f, 175f, 220f, 262f }) Lamp(level, x, 9f, new Color(1f, 0.72f, 0.4f), 8f, 0.55f);

        // ---------- Hidden Armory (Secret Mission, LDD 2.3), x 298–341 ----------
        var sm = Seg(level, "SM_HiddenArmory");
        Wall(SmX0, SmX0 + 1, Bottom, SmRoof); Wall(SmX1 - 1, SmX1, Bottom, SmRoof); Wall(SmX0, SmX1, SmRoof, SmRoof);
        Solid(SmX0 + 2, SmX1 - 2, 0);
        Solid(333, SmX1 - 2, 13, 10); // ruang peti (permukaan y 13), dinding bawahnya untuk dudukan turret
        Girder(sm, 305, 310, 3f); Girder(sm, 311, 319, 6f);
        Puddle(sm, 314f, 6f, true, 0.5f, "Kabel_SM");
        Mover(sm, 320, 323, 6f, new Vector2(0f, 4f), mpData, "PlatformNaik_SM");
        Girder(sm, 323, 333, 10f);
        Place("Enemies/Soldier_Cepat.prefab", sm, 325.5f, 10.02f, "SoldierCepat_SM_1");
        Place("Enemies/Soldier_Cepat.prefab", sm, 312.5f, 6.02f, "SoldierCepat_SM_2");
        TurretAt(sm, 333f, 11.3f, -1, "Turret_SM");
        var smChest = Place("Level/ItemChest.prefab", sm, 336.5f, 13f, "PetiSecret_HiddenArmory");
        var cso = new SerializedObject(smChest.GetComponent<ItemChest>());
        cso.FindProperty("mode").enumValueIndex = (int)ItemChest.Mode.Secret; cso.FindProperty("specialAmmo").objectReferenceValue = spListrik;
        cso.FindProperty("chestId").stringValue = "Peti_HiddenArmory"; cso.ApplyModifiedPropertiesWithoutUndo();
        var bg = Deco(sm, "LatarGelap", AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/_Placeholder/Square32.png"), new Vector2((SmX0 + SmX1 + 1) / 2f, (Bottom + SmRoof + 1) / 2f), -3, new Color(0.08f, 0.08f, 0.11f));
        bg.transform.localScale = new Vector3(SmX1 - SmX0 + 1, SmRoof - Bottom + 1, 1f);
        foreach (var (x, y) in new[] { (303f, 4f), (316f, 9f), (328f, 13f), (337f, 15f) }) Lamp(sm, x, y, new Color(1f, 0.6f, 0.4f), 6f, 0.8f);
        var cpIn = Place("Level/Checkpoint.prefab", sm, 302.5f, 0f, "Checkpoint_ArmoryMasuk");
        var back = Place("Level/Checkpoint.prefab", f3, 146.5f, 0f, "TitikKembali_Armory");
        foreach (var sr in back.GetComponentsInChildren<SpriteRenderer>()) sr.enabled = false;
        foreach (var c in back.GetComponentsInChildren<Collider2D>()) c.enabled = false;
        var smCtrl = new GameObject("SecretMission_HiddenArmory").AddComponent<SecretMission>(); smCtrl.transform.SetParent(sm, false);
        var smso = new SerializedObject(smCtrl);
        smso.FindProperty("missionName").stringValue = "Hidden Armory";
        smso.FindProperty("entryCheckpoint").objectReferenceValue = cpIn.GetComponent<Checkpoint>();
        smso.FindProperty("returnPoint").objectReferenceValue = back.GetComponent<Checkpoint>();
        smso.FindProperty("cameraFollow").objectReferenceValue = Object.FindAnyObjectByType<CameraFollow>();
        smso.FindProperty("cameraMin").vector2Value = new Vector2(SmX0, -3f);
        smso.FindProperty("cameraMax").vector2Value = new Vector2(SmX1 + 1, SmRoof + 1);
        smso.ApplyModifiedPropertiesWithoutUndo();
        var culvert = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/Environment/RuinedCity/Prototype32/Culvert_Door.png");
        var service = S("Props/door_factory.png");
        Door(f3, "PintuServis_F3", 145f, 0f, culvert, smCtrl, true);
        Door(sm, "PintuKeluar_Armory_Masuk", 300.9f, 0f, culvert, smCtrl, false);
        Door(sm, "PintuKeluar_Armory_Peti", 338.6f, 13f, culvert, smCtrl, false);

        // Collider Tilemap dibangun ulang (tile diisi lewat skrip).
        ground.CompressBounds();
        var tcol = ground.GetComponent<TilemapCollider2D>(); tcol.enabled = false; tcol.enabled = true;
        ground.GetComponent<CompositeCollider2D>().GenerateGeometry();

        // ---------- Latar, kamera, data area ----------
        var bgRoot = Find("Background");
        foreach (var (layer, file) in new[] { ("BG_Layer_1", "bg_fx_1_far"), ("BG_Layer_2", "bg_fx_2_mid"), ("BG_Layer_3", "bg_fx_3_near") })
            foreach (var sr in bgRoot.Find(layer).GetComponentsInChildren<SpriteRenderer>(true)) sr.sprite = S("BG/" + file + ".png");
        var fillBg = bgRoot.Find("BG_FillBawah"); if (fillBg != null) fillBg.GetComponent<SpriteRenderer>().color = new Color(0.1f, 0.09f, 0.11f);
        var cam = Object.FindAnyObjectByType<CameraFollow>();
        var sky = cam.transform.Find("BG_Sky"); if (sky != null) sky.GetComponent<SpriteRenderer>().sprite = S("BG/bg_fx_0_sky.png");
        cam.SetBounds(new Vector2(LeftWall, -3f), new Vector2(RightWall + 1, Roof + 1));
        EditorUtility.SetDirty(cam);
        SetRef(Object.FindAnyObjectByType<AreaContext>(), "data", area);
        var pitAll = Find("PitZone_Bawah"); pitAll.position = new Vector3((LeftWall + RightWall) / 2f, -10f, 0f);
        pitAll.GetComponent<BoxCollider2D>().size = new Vector2(RightWall - LeftWall + 10, 2f);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        // Build Settings: Level2_Factory sesudah Level1.
        var list = EditorBuildSettings.scenes.Where(s => s.path != Dst).ToList();
        int i1 = list.FindIndex(s => s.path == Src);
        list.Insert(i1 + 1, new EditorBuildSettingsScene(Dst, true));
        EditorBuildSettings.scenes = list.ToArray();
        log.AppendLine("Level2_Factory dibangun: F0–F6, 12 musuh, 5 peti biasa, NPC → fuse → panel, Hidden Armory");
        log.AppendLine("Build: " + string.Join(", ", EditorBuildSettings.scenes.Select(s => Path.GetFileNameWithoutExtension(s.path))));
        return log.ToString();
    }
}
