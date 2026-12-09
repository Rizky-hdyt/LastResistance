// PERHATIAN (9 Desember 2026): sebagian ketinggian platform di builder ini melanggar batas lompat GDD 9.1. Setelah menjalankan
// builder ini, jalankan juga AgentScripts/FixJumpHeights.cs, lalu periksa dengan AgentScripts/ProbeReach.cs.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Core;
using LastResistance.Enemies;
using LastResistance.Inventory;
using LastResistance.Level;
using LastResistance.Lives;
using LastResistance.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

// Tahap 7d revisi GDD 9 Desember 2026: scene Final_CoreFacility sesuai LDD 4 (usulan). Disalin dari Level3 (pemain,
// HUD, manajer, pintu keycard, katup, gerbang, peti persediaan), lalu isi diganti. Arena boss final disiapkan; boss menyusul.
// Tile dan latar fasilitas CORE dibuat sebagai piksel placeholder (GDD 7.3: logam gelap, biru-cyan CORE).
// Catatan: OpenScene (Single) membuang aset yang tidak dipakai scene, jadi aset dimuat sesudah scene dibuka.
public static class BuildFinal
{
    const string Root = "Assets/_Project";
    const string Src = Root + "/Scenes/Level3_ContaminatedZone.unity";
    const string Dst = Root + "/Scenes/Final_CoreFacility.unity";
    const string Art = Root + "/Art/Environment/CoreFacility/";
    const int Bottom = -6, LeftWall = -1, RightWall = 323, Roof = 12;

    static Tilemap ground;
    static Tile top, fill, wall;
    static Sprite pL, pM, pR; static float platY;
    static GameObject promptTemplate;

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

    static Tile MakeTile(string name, Sprite s)
    {
        string path = Art + "Tiles/" + name + ".asset";
        var t = AssetDatabase.LoadAssetAtPath<Tile>(path);
        if (t == null) { t = ScriptableObject.CreateInstance<Tile>(); AssetDatabase.CreateAsset(t, path); }
        t.sprite = s; t.colliderType = Tile.ColliderType.Grid; EditorUtility.SetDirty(t);
        return t;
    }

    static void Solid(int x0, int x1, int topY, int fromY = Bottom)
    { for (int x = x0; x <= x1; x++) for (int y = fromY; y < topY; y++) ground.SetTile(new Vector3Int(x, y, 0), y == topY - 1 ? top : fill); }
    static void Wall(int x0, int x1, int y0, int y1)
    { for (int x = x0; x <= x1; x++) for (int y = y0; y <= y1; y++) ground.SetTile(new Vector3Int(x, y, 0), wall); }

    static GameObject Girder(Transform parent, int x0, int x1, float topY, string name = null)
    {
        var go = new GameObject(name ?? $"Platform_{x0}_{x1}_y{topY}") { layer = 6 };
        go.transform.SetParent(parent, false); go.transform.position = new Vector3(x0, topY, 0f);
        for (int i = 0; i < x1 - x0; i++)
        {
            var t = new GameObject("Tile") { layer = 6 }; t.transform.SetParent(go.transform, false);
            t.transform.localPosition = new Vector3(i + 0.5f, platY, 0f);
            var sr = t.AddComponent<SpriteRenderer>(); sr.sprite = i == 0 ? pL : i == x1 - x0 - 1 ? pR : pM; sr.sortingOrder = 1;
            sr.color = new Color(0.75f, 0.9f, 0.75f);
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

    static void Chest(Transform parent, float x, float y, string name)
    {
        var c = Place("Level/ItemChest.prefab", parent, x, y, name).GetComponent<ItemChest>();
        var so = new SerializedObject(c); so.FindProperty("chestId").stringValue = name; so.ApplyModifiedPropertiesWithoutUndo();
    }

    static T Hazard<T>(string prefab, Transform parent, float x, float y, bool intermittent, float phase, string name) where T : Component
    {
        var h = Place(prefab, parent, x, y, name).GetComponent<T>();
        var so = new SerializedObject(h); so.FindProperty("intermittent").boolValue = intermittent; so.FindProperty("phaseOffset").floatValue = phase; so.ApplyModifiedPropertiesWithoutUndo();
        return h;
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

    static ReinforcementDoor ReinforcementDoorAt(Transform parent, int d, Sprite doorSprite)
    {
        const string B = Root + "/Art/Environment/RuinedCity/Pixel/Building/";
        Deco(parent, $"PintuLab_{d}", doorSprite, new Vector2(d, 0f), -1, new Color(0.8f, 0.95f, 0.85f));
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

    static void SetRef(Object t, string p, Object v) { var so = new SerializedObject(t); so.FindProperty(p).objectReferenceValue = v; so.ApplyModifiedPropertiesWithoutUndo(); }
    static void SetArr(Object t, string p, Object[] v)
    {
        var so = new SerializedObject(t); var a = so.FindProperty(p); a.arraySize = v.Length;
        for (int i = 0; i < v.Length; i++) a.GetArrayElementAtIndex(i).objectReferenceValue = v[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }
    static void SetStr(Object t, string p, string v) { var so = new SerializedObject(t); so.FindProperty(p).stringValue = v; so.ApplyModifiedPropertiesWithoutUndo(); }


    // ---------- Gambar fasilitas CORE ----------
    static Color32 TopPx(int x, int y)
    {
        if (y >= 30) return C(90, 230, 245);                           // garis energi cyan di tepi atas
        if (y == 29) return C(20, 22, 30);
        if ((x == 5 || x == 26) && y == 25) return C(120, 130, 150);
        return y > 20 ? C(48, 54, 70) : C(38, 42, 56);
    }
    static Color32 FillPx(int x, int y)
    {
        if (x == 0 || y == 0) return C(16, 18, 24);
        return H(x / 2, y / 2) % 53 == 0 ? C(60, 170, 200) : C(26, 28, 38);
    }
    static Color32 WallPx(int x, int y)
    {
        if (x % 16 == 0 || y % 16 == 0) return (H(x, y) % 7 == 0) ? C(70, 200, 230) : C(20, 22, 30);
        return y % 16 > 11 ? C(44, 48, 64) : C(34, 38, 50);
    }
    static Color32 BgFar(int x, int y)
    {
        int col = x / 64; int cx = col * 64 + 32; int h = 160 + H(col, 9) % 120;
        bool reactor = Mathf.Abs(x - cx) < 18 && y < h;
        bool glow = reactor && Mathf.Abs(x - cx) < 3 && y > 40 && y < h - 10;
        if (glow) return C(80, 210, 240, 255);
        if (reactor) return C(22, 28, 40, 255);
        return C(0, 0, 0, 0);
    }
    static Color32 BgMid(int x, int y)
    {
        bool pipe = (y >= 120 && y <= 125) || (y >= 230 && y <= 233 && x % 240 < 180);
        bool riser = x % 100 >= 48 && x % 100 <= 52 && y < 230;
        bool node = riser && (y % 40 < 4);
        if (node) return C(120, 240, 255, 255);
        if (pipe || riser) return y == 125 || y == 233 ? C(70, 180, 210, 255) : C(36, 60, 80, 255);
        return C(0, 0, 0, 0);
    }
    static Color32 BgNear(int x, int y)
    {
        bool column = x % 200 >= 90 && x % 200 <= 112 && y < 300;
        bool band = column && y % 60 < 4;
        if (band) return C(70, 200, 230, 255);
        if (column) return C(20, 22, 30, 255);
        return C(0, 0, 0, 0);
    }
    static Color32 Sky(int x, int y) { float t = y / 360f; return C((int)Mathf.Lerp(10, 14, t), (int)Mathf.Lerp(16, 12, t), (int)Mathf.Lerp(26, 22, t), 255); }

    // Pintu pada dinding: sel di atasnya menjadi dinding sampai atap, bagian bawahnya (3 tile) ditutup gerbang.
    static void DoorWall(int x) { Wall(x, x, 3, Roof - 1); }

    static Transform Dup(Transform src, Transform parent, string name, float x)
    {
        var t = Object.Instantiate(src.gameObject, parent).transform;
        t.name = name; t.position = new Vector3(x, src.position.y, 0f);
        return t;
    }

    public static string Run()
    {
        var log = new StringBuilder();
        var topS = Png(Art + "Tiles/cf_top.png", 32, 32, TopPx, new Vector2(0.5f, 0.5f));
        var fillS = Png(Art + "Tiles/cf_fill.png", 32, 32, FillPx, new Vector2(0.5f, 0.5f));
        var wallS = Png(Art + "Tiles/cf_wall.png", 32, 32, WallPx, new Vector2(0.5f, 0.5f));
        MakeTile("CF_Top", topS); MakeTile("CF_Fill", fillS); MakeTile("CF_Wall", wallS);
        foreach (var (n, f) in new (string, System.Func<int, int, Color32>)[] { ("bg_cf_1_far", BgFar), ("bg_cf_2_mid", BgMid), ("bg_cf_3_near", BgNear), ("bg_cf_0_sky", Sky) })
            Png(Art + "BG/" + n + ".png", 640, 360, f, new Vector2(0.5f, 0.5f));
        var areaAsset = AssetDatabase.LoadAssetAtPath<AreaData>(Root + "/Data/Area_TheCoreFacility.asset");
        if (areaAsset == null) { areaAsset = ScriptableObject.CreateInstance<AreaData>(); AssetDatabase.CreateAsset(areaAsset, Root + "/Data/Area_TheCoreFacility.asset"); }
        areaAsset.areaName = "The CORE Facility"; areaAsset.areaNumber = 4; areaAsset.touchDamage = 20; areaAsset.enemyBaseHP = 60; // GDD C.4 (n = 4)
        areaAsset.nextScene = ""; areaAsset.nextAreaName = "";
        EditorUtility.SetDirty(areaAsset);
        AssetDatabase.SaveAssets();

        AssetDatabase.DeleteAsset(Dst);
        AssetDatabase.CopyAsset(Src, Dst);
        var scene = EditorSceneManager.OpenScene(Dst, OpenSceneMode.Single);

        top = AssetDatabase.LoadAssetAtPath<Tile>(Art + "Tiles/CF_Top.asset");
        fill = AssetDatabase.LoadAssetAtPath<Tile>(Art + "Tiles/CF_Fill.asset");
        wall = AssetDatabase.LoadAssetAtPath<Tile>(Art + "Tiles/CF_Wall.asset");
        Sprite S(string p) => AssetDatabase.LoadAssetAtPath<Sprite>(p);
        var mpData = AssetDatabase.LoadAssetAtPath<MovingPlatformData>(Root + "/Data/MovingPlatform_Default.asset");
        var area = AssetDatabase.LoadAssetAtPath<AreaData>(Root + "/Data/Area_TheCoreFacility.asset");
        var fuse = AssetDatabase.LoadAssetAtPath<ItemData>(Root + "/Data/Items/Item_Key_Fuse.asset");
        var keycard = AssetDatabase.LoadAssetAtPath<ItemData>(Root + "/Data/Items/Item_Key_Keycard.asset");
        var squadData = AssetDatabase.LoadAssetAtPath<SoldierData>(Root + "/Data/Enemy_Soldier_Granat.asset"); // bantuan 7 (GDD 5.1)
        var reinforcement = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/Enemies/Soldier_Cepat.prefab").GetComponent<Soldier>();
        var leverOff = S(Root + "/Art/Objects/Prototype32/Lever_Off.png");
        var leverOn = S(Root + "/Art/Objects/Prototype32/Lever_On.png");
        var door = S(Root + "/Art/Environment/Factory/Props/door_factory.png");

        var all = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToList();
        Transform Find(string n) => all.First(t => t != null && t.name == n);
        var level = Find("Level");
        ground = Find("Ground").GetComponent<Tilemap>();
        var plat = all.First(t => t != null && t.name.StartsWith("Platform_") && t.GetComponent<PlatformEffector2D>() != null && t.childCount >= 3);
        var srs = plat.GetComponentsInChildren<SpriteRenderer>(); pL = srs.First().sprite; pR = srs.Last().sprite; pM = srs[1].sprite; platY = srs.First().transform.localPosition.y;

        var keep = new Dictionary<string, Transform>();
        foreach (var n in new[] { "PintuKeycard", "PintuRuangKatup", "Katup_1", "Katup_2", "KatupGerbangKeluar", "Gerbang_Keluar", "PetiPersediaan" })
        { var t = Find(n); t.SetParent(level, true); keep[n] = t; }
        promptTemplate = keep["PetiPersediaan"].Find("Prompt_E").gameObject;
        foreach (Transform t in level.Cast<Transform>().ToList())
            if (t.name != "Ground" && t.name != "Decor" && !keep.ContainsKey(t.name)) Object.DestroyImmediate(t.gameObject);
        ground.ClearAllTiles();
        Find("Decor").GetComponent<Tilemap>().ClearAllTiles();

        // ---------- Tile (dalam fasilitas, beratap) ----------
        Wall(LeftWall - 1, LeftWall, Bottom, Roof); Wall(RightWall, RightWall + 1, Bottom, Roof); Wall(LeftWall - 1, RightWall + 1, Roof, Roof);
        var holes = new HashSet<int>(Enumerable.Range(40, 6));
        for (int x = LeftWall + 1; x < RightWall; x++) if (!holes.Contains(x)) Solid(x, x, 0);
        Solid(100, 100, 1);        // dudukan turret K2
        Solid(156, 160, 4);        // langkan Soldier granat dan keycard K3
        Solid(270, 271, 2);        // pijakan Soldier granat K5
        Solid(291, 292, 3); Solid(311, 312, 3); // penghalang arena (GDD 9.5)
        foreach (var x in new[] { 196, 204, 216 }) DoorWall(x); // dinding pintu kunci reaktor (K4)

        var k1 = Seg(level, "K1_DuriLubang"); var k2 = Seg(level, "K2_ListrikTurret"); var k3 = Seg(level, "K3_Gas");
        var k4 = Seg(level, "K4_KunciReaktor"); var k5 = Seg(level, "K5_LorongTerakhir"); var ar = Seg(level, "ArenaBossFinal");
        var cp = Seg(level, "Checkpoint");
        foreach (var (x, n) in new[] { (70f, "CP1"), (125f, "CP2"), (180f, "CP3"), (235f, "CP4"), (279f, "CP5") }) Place("Level/Checkpoint.prefab", cp, x, 0f, "Checkpoint_" + n);

        // K1
        Place("Level/Spike.prefab", k1, 30.5f, 0f, "Spike_K1_1"); Place("Level/Spike.prefab", k1, 31.5f, 0f, "Spike_K1_2");
        Pit(k1, "PitZone_K1", 40f, 6f);
        Mover(k1, 40, 43, 0f, new Vector2(2f, 0f), mpData, "PlatformBergerak_K1");
        Chest(k1, 35f, 0f, "PetiBiasa_K1");
        Place("Enemies/Zombie_Man.prefab", k1, 50f, 0.02f, "ZombieMan_1");
        Place("Enemies/Zombie_Woman.prefab", k1, 56f, 0.02f, "ZombieWoman_1");
        Place("Enemies/Zombie_Man.prefab", k1, 62f, 0.02f, "ZombieMan_2");

        // K2: tuas mematikan genangan, turret, catwalk dengan fuse di ujungnya.
        var lever = Dup(keep["Katup_1"], k2, "Tuas_K2", 74f);
        var p1 = Hazard<ElectricHazard>("Level/Electric_Puddle.prefab", k2, 76f, 0f, false, 0f, "Genangan_K2_1");
        var p2 = Hazard<ElectricHazard>("Level/Electric_Puddle.prefab", k2, 78f, 0f, false, 0f, "Genangan_K2_2");
        var lv = lever.GetComponent<Lever>();
        SetRef(lv, "gate", null); SetArr(lv, "hazards", new Object[] { p1, p2 }); SetRef(lv, "offSprite", leverOff); SetRef(lv, "onSprite", leverOn);
        lever.GetComponent<SpriteRenderer>().sprite = leverOff;
        var turret = Place("Level/Turret.prefab", k2, 101f, 1.38f, "Turret_K2");
        Girder(k2, 82, 96, 3f);
        Place("Enemies/Soldier_Cepat.prefab", k2, 88f, 3.02f, "SoldierCepat_K2_1");
        Place("Enemies/Soldier_Cepat.prefab", k2, 110f, 0.02f, "SoldierCepat_K2_2");
        Place("Enemies/Soldier.prefab", k2, 116f, 0.02f, "Soldier_K2");
        var fusePick = Place("Items/ItemPickup.prefab", k2, 94.5f, 3.3f, "Fuse_K2");
        var fso = new SerializedObject(fusePick.GetComponent<LastResistance.Inventory.ItemPickup>()); fso.FindProperty("item").objectReferenceValue = fuse; fso.FindProperty("amount").intValue = 1; fso.ApplyModifiedPropertiesWithoutUndo();
        Chest(k2, 120f, 0f, "PetiBiasa_K2");

        // K3: gas, langkan Soldier granat, keycard di langkan (naik lewat platform y 2,5).
        Hazard<GasHazard>("Level/Gas_Cloud.prefab", k3, 129f, 0f, false, 0f, "Kabut_K3");
        Hazard<GasHazard>("Level/Gas_Vent.prefab", k3, 140f, 0f, true, 0f, "Semburan_K3_1");
        Hazard<GasHazard>("Level/Gas_Vent.prefab", k3, 148f, 0f, true, 1.5f, "Semburan_K3_2");
        Girder(k3, 151, 155, 2.5f);
        Place("Enemies/Wild_Zombie.prefab", k3, 136f, 0.02f, "WildZombie_1");
        Place("Enemies/Soldier_Granat.prefab", k3, 158f, 4.02f, "SoldierGranat_K3");
        Place("Enemies/Wild_Zombie.prefab", k3, 165f, 0.02f, "WildZombie_2");
        Place("Enemies/Zombie_Woman.prefab", k3, 172f, 0.02f, "ZombieWoman_2");
        var keyPick = Place("Items/ItemPickup.prefab", k3, 160.4f, 4.3f, "Keycard_K3");
        var kso = new SerializedObject(keyPick.GetComponent<LastResistance.Inventory.ItemPickup>()); kso.FindProperty("item").objectReferenceValue = keycard; kso.FindProperty("amount").intValue = 1; kso.ApplyModifiedPropertiesWithoutUndo();
        Chest(k3, 176f, 0f, "PetiBiasa_K3");

        // K4: panel fuse (pintu A) → pintu keycard (pintu B) → ruang 2 katup → pintu C.
        Deco(k4, "Generator", S(Root + "/Art/Environment/Factory/Props/generator.png"), new Vector2(188f, 0f), -1, Color.white);
        var panel = Deco(k4, "PanelFuse", S(Root + "/Art/Environment/Factory/Props/panel_fuse.png"), new Vector2(194f, 0.6f), -1, Color.white);
        var gateA = Dup(keep["PintuRuangKatup"], k4, "PintuReaktor_A", 196.6f);
        var fuseLock = Dup(keep["PintuKeycard"], k4, "PanelFuse_Kunci", 194f);
        var fl = fuseLock.GetComponent<KeyGate>();
        SetRef(fl, "key", fuse); SetRef(fl, "gate", gateA.GetComponent<ArenaGate>()); SetRef(fl, "exit", null);
        SetArr(fl, "poweredParts", new Object[] { panel }); SetStr(fl, "lockedMessage", "Panel mati. Butuh fuse");
        var gateB = keep["PintuRuangKatup"]; gateB.SetParent(k4, true); gateB.name = "PintuReaktor_B"; gateB.position = new Vector3(204.6f, gateB.position.y, 0f);
        var keyLock = keep["PintuKeycard"]; keyLock.SetParent(k4, true); keyLock.position = new Vector3(202.8f, 0f, 0f);
        var kl = keyLock.GetComponent<KeyGate>(); SetRef(kl, "key", keycard); SetRef(kl, "gate", gateB.GetComponent<ArenaGate>()); SetRef(kl, "exit", null);
        var gateC = keep["Gerbang_Keluar"]; gateC.SetParent(k4, true); gateC.name = "PintuReaktor_C"; gateC.position = new Vector3(216.6f, gateC.position.y, 0f);
        var v1 = keep["Katup_1"]; v1.SetParent(k4, true); v1.position = new Vector3(207.5f, 0f, 0f);
        var v2 = keep["Katup_2"]; v2.SetParent(k4, true); v2.position = new Vector3(212f, 0f, 0f);
        var ventA = Hazard<GasHazard>("Level/Gas_Vent.prefab", k4, 209.5f, 0f, true, 0f, "Semburan_RuangKatup");
        SetArr(v1.GetComponent<Lever>(), "hazards", new Object[] { ventA }); SetArr(v2.GetComponent<Lever>(), "hazards", new Object[0]);
        var grp = keep["KatupGerbangKeluar"]; grp.SetParent(k4, true);
        var lg = grp.GetComponent<LeverGroupGate>();
        SetRef(lg, "gate", gateC.GetComponent<ArenaGate>()); SetRef(lg, "exit", null); SetStr(lg, "openedMessage", "Katup tertutup. Pintu reaktor terbuka");
        Place("Enemies/Wild_Zombie.prefab", k4, 219f, 0.02f, "WildZombie_3");
        var sA = Place("Enemies/Soldier_Cepat.prefab", k4, 222.5f, 0.02f, "SoldierCepat_K4").GetComponent<Soldier>();
        var sB = Place("Enemies/Soldier.prefab", k4, 225.5f, 0.02f, "Soldier_K4").GetComponent<Soldier>();
        var rdoor = ReinforcementDoorAt(k4, 229, door);
        var squad = new GameObject("KelompokSoldier_K4").AddComponent<SoldierSquad>(); squad.transform.SetParent(k4, false);
        SetRef(squad, "data", squadData); SetArr(squad, "members", new Object[] { sA, sB }); SetArr(squad, "doors", new Object[] { rdoor }); SetRef(squad, "reinforcementPrefab", reinforcement);
        Place("Enemies/Zombie_Woman.prefab", k4, 232f, 0.02f, "ZombieWoman_3");
        Chest(k4, 186f, 0f, "PetiBiasa_K4");

        // K5: duri jatuh, listrik berselang, peti persediaan sebelum arena.
        Place("Level/FallingDebris.prefab", k5, 248f, 0f, "DuriJatuh_K5_1");
        Place("Level/FallingDebris.prefab", k5, 256f, 0f, "DuriJatuh_K5_2");
        Hazard<ElectricHazard>("Level/Electric_Puddle.prefab", k5, 262f, 0f, true, 0.5f, "Kabel_K5");
        Place("Enemies/Wild_Zombie.prefab", k5, 244f, 0.02f, "WildZombie_4");
        Place("Enemies/Zombie_Woman.prefab", k5, 252f, 0.02f, "ZombieWoman_4");
        Place("Enemies/Zombie_Man.prefab", k5, 266f, 0.02f, "ZombieMan_3");
        Place("Enemies/Soldier_Granat.prefab", k5, 270.5f, 2.02f, "SoldierGranat_K5");
        Chest(k5, 240f, 0f, "PetiBiasa_K5");
        var chest = keep["PetiPersediaan"]; chest.SetParent(k5, true); chest.position = new Vector3(276.5f, 0f, 0f);

        // Arena boss final: boss menyusul (sprite belum dipilih, GDD 5.2).
        var hint = new GameObject("PetunjukArena").AddComponent<BoxCollider2D>(); hint.transform.SetParent(ar, false);
        hint.transform.position = new Vector3(285f, 1f, 0f); hint.isTrigger = true; hint.size = new Vector2(1f, 4f);
        var ht = hint.gameObject.AddComponent<HintTrigger>(); SetStr(ht, "text", "Arena boss final. Boss menyusul");
        foreach (var x in new[] { 10f, 55f, 100f, 150f, 200f, 250f, 290f, 310f }) Lamp(level, x, 9f, new Color(0.45f, 0.85f, 1f), 8f, 0.5f);

        ground.CompressBounds();
        var tcol = ground.GetComponent<TilemapCollider2D>(); tcol.enabled = false; tcol.enabled = true;
        ground.GetComponent<CompositeCollider2D>().GenerateGeometry();

        var bgRoot = Find("Background");
        foreach (var (layer, file) in new[] { ("BG_Layer_1", "bg_cf_1_far"), ("BG_Layer_2", "bg_cf_2_mid"), ("BG_Layer_3", "bg_cf_3_near") })
            foreach (var sr in bgRoot.Find(layer).GetComponentsInChildren<SpriteRenderer>(true)) sr.sprite = S(Art + "BG/" + file + ".png");
        var fillBg = bgRoot.Find("BG_FillBawah"); if (fillBg != null) fillBg.GetComponent<SpriteRenderer>().color = new Color(0.06f, 0.07f, 0.1f);
        var cam = Object.FindAnyObjectByType<CameraFollow>();
        var sky = cam.transform.Find("BG_Sky"); if (sky != null) sky.GetComponent<SpriteRenderer>().sprite = S(Art + "BG/bg_cf_0_sky.png");
        cam.SetBounds(new Vector2(LeftWall, -3f), new Vector2(RightWall + 1, Roof + 1));
        EditorUtility.SetDirty(cam);
        SetRef(Object.FindAnyObjectByType<AreaContext>(), "data", area);
        var pitAll = Find("PitZone_Bawah"); pitAll.position = new Vector3((LeftWall + RightWall) / 2f, -10f, 0f);
        pitAll.GetComponent<BoxCollider2D>().size = new Vector2(RightWall - LeftWall + 10, 2f);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        var list = EditorBuildSettings.scenes.Where(s => s.path != Dst).ToList();
        int i3 = list.FindIndex(s => s.path == Src);
        list.Insert(i3 + 1, new EditorBuildSettingsScene(Dst, true));
        EditorBuildSettings.scenes = list.ToArray();
        log.AppendLine("Final_CoreFacility: K0–K5, 18 musuh, 5 peti biasa, fuse + keycard + 2 katup, arena boss final (boss menyusul)");
        log.AppendLine("Build: " + string.Join(", ", EditorBuildSettings.scenes.Select(s => Path.GetFileNameWithoutExtension(s.path))));
        return log.ToString();
    }
}
