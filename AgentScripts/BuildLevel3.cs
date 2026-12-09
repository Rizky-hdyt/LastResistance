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

// Tahap 7c-2 revisi GDD 9 Desember 2026: scene Level3_ContaminatedZone sesuai LDD 3.1–3.3 (usulan). Disalin dari
// Level2_Factory (pemain, HUD, manajer, NPC, gerbang berkunci, gerbang keluar, peti persediaan, tuas), lalu isi diganti.
// Tile dan latar hutan mutasi dibuat sebagai piksel placeholder (GDD 7.3: hijau toksik, ungu mutasi).
// Catatan: OpenScene (Single) membuang aset yang tidak dipakai scene, jadi aset dimuat sesudah scene dibuka.
public static class BuildLevel3
{
    const string Root = "Assets/_Project";
    const string Src = Root + "/Scenes/Level2_Factory.unity";
    const string Dst = Root + "/Scenes/Level3_ContaminatedZone.unity";
    const string Art = Root + "/Art/Environment/Contaminated/";
    const int Bottom = -6, LeftWall = -1, RightWall = 290;
    const int SmX0 = 308, SmX1 = 360, SmRoof = 8;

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

    // Tanah berlumut toksik: tepi atas hijau terang, badan tanah ungu kecokelatan.
    static Color32 TopPx(int x, int y)
    {
        int moss = 28 - (H(x, 3) % 4);
        if (y >= moss) return y == 31 || H(x, y) % 5 == 0 ? C(150, 235, 90) : C(80, 170, 70);
        if (y == moss - 1) return C(34, 30, 40);
        return H(x / 2, y / 2) % 23 == 0 ? C(110, 200, 90) : (y > 18 ? C(84, 60, 92) : C(68, 48, 76));
    }
    static Color32 FillPx(int x, int y)
    {
        int h = H(x / 2, y / 2) % 31;
        return h == 0 ? C(90, 180, 80) : h < 3 ? C(58, 40, 66) : C(46, 32, 54);
    }
    // Dinding lab: panel putih kusam bernoda hijau.
    static Color32 WallPx(int x, int y)
    {
        if (x % 16 == 0 || y % 16 == 0) return C(70, 72, 70);
        if (H(x / 3, y / 3) % 17 == 0) return C(110, 170, 90);
        return y % 16 > 11 ? C(150, 152, 144) : C(126, 128, 120);
    }

    static Color32 BgFar(int x, int y)
    {
        int col = x / 32; int h = 140 + H(col, 3) % 100;
        float trunk = Mathf.Abs((x % 32) - 16 - Mathf.Sin(y * 0.05f + col) * 4f);
        bool tree = y < h && trunk < 3f;
        float cx = (x % 32) - 16, cy = y - h;
        bool crown = cx * cx * 0.6f + cy * cy < 300 && y > h - 20;
        bool spore = H(x / 2, y / 2) % 997 == 0;
        if (spore) return C(140, 255, 120, 255);
        if (tree || crown) return C(42, 28, 54, 255);
        return C(0, 0, 0, 0);
    }
    static Color32 BgMid(int x, int y)
    {
        // Kubah dan tangki laboratorium.
        int cell = x / 160; int cx = cell * 160 + 80; float dx = x - cx;
        bool dome = y < 150 && (dx * dx) / (60f * 60f) + ((y - 90) * (y - 90)) / (60f * 60f) < 1f && y > 90 || (y <= 90 && Mathf.Abs(dx) < 60);
        bool tank = (x % 160 > 140 && x % 160 < 152) && y < 200;
        bool window = dome && (x % 14 == 7) && (y % 16 == 8) && H(x / 14, y / 16) % 3 == 0;
        if (window) return C(120, 240, 110, 255);
        if (dome || tank) return C(34, 42, 46, 255);
        return C(0, 0, 0, 0);
    }
    static Color32 BgNear(int x, int y)
    {
        float vine = Mathf.Abs((x % 120) - 60 - Mathf.Sin(y * 0.08f) * 10f);
        bool stem = y < 170 && vine < 5f;
        bool pod = y > 120 && y < 140 && vine < 10f && (x / 120) % 2 == 0;
        if (pod) return C(150, 70, 160, 255);
        if (stem) return C(30, 22, 36, 255);
        return C(0, 0, 0, 0);
    }
    static Color32 Sky(int x, int y) { float t = y / 360f; return C((int)Mathf.Lerp(26, 20, t), (int)Mathf.Lerp(34, 14, t), (int)Mathf.Lerp(26, 30, t), 255); }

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

    public static string Run()
    {
        var log = new StringBuilder();
        var topS = Png(Art + "Tiles/cz_top.png", 32, 32, TopPx, new Vector2(0.5f, 0.5f));
        var fillS = Png(Art + "Tiles/cz_fill.png", 32, 32, FillPx, new Vector2(0.5f, 0.5f));
        var wallS = Png(Art + "Tiles/cz_wall.png", 32, 32, WallPx, new Vector2(0.5f, 0.5f));
        MakeTile("CZ_Top", topS); MakeTile("CZ_Fill", fillS); MakeTile("CZ_Wall", wallS);
        foreach (var (n, f) in new (string, System.Func<int, int, Color32>)[] { ("bg_cz_1_far", BgFar), ("bg_cz_2_mid", BgMid), ("bg_cz_3_near", BgNear), ("bg_cz_0_sky", Sky) })
            Png(Art + "BG/" + n + ".png", 640, 360, f, new Vector2(0.5f, 0.5f));
        AssetDatabase.SaveAssets();

        AssetDatabase.DeleteAsset(Dst);
        AssetDatabase.CopyAsset(Src, Dst);
        var scene = EditorSceneManager.OpenScene(Dst, OpenSceneMode.Single);

        top = AssetDatabase.LoadAssetAtPath<Tile>(Art + "Tiles/CZ_Top.asset");
        fill = AssetDatabase.LoadAssetAtPath<Tile>(Art + "Tiles/CZ_Fill.asset");
        wall = AssetDatabase.LoadAssetAtPath<Tile>(Art + "Tiles/CZ_Wall.asset");
        Sprite S(string p) => AssetDatabase.LoadAssetAtPath<Sprite>(p);
        var mpData = AssetDatabase.LoadAssetAtPath<MovingPlatformData>(Root + "/Data/MovingPlatform_Default.asset");
        var area = AssetDatabase.LoadAssetAtPath<AreaData>(Root + "/Data/Area_ContaminatedZone.asset");
        var keycard = AssetDatabase.LoadAssetAtPath<ItemData>(Root + "/Data/Items/Item_Key_Keycard.asset");
        var spCore = AssetDatabase.LoadAssetAtPath<SpecialAmmoData>(Root + "/Data/SpecialAmmo_Core.asset");
        var sgData = AssetDatabase.LoadAssetAtPath<SoldierData>(Root + "/Data/Enemy_Soldier_Granat.asset");
        var reinforcement = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/Enemies/Soldier_Cepat.prefab").GetComponent<Soldier>();
        var valveOpen = S(Root + "/Art/Objects/Prototype32/Valve_Open.png");
        var valveClosed = S(Root + "/Art/Objects/Prototype32/Valve_Closed.png");
        var culvert = S(Root + "/Art/Environment/RuinedCity/Prototype32/Culvert_Door.png");
        var labDoor = S(Root + "/Art/Environment/Factory/Props/door_factory.png");

        var all = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToList();
        Transform Find(string n) => all.First(t => t != null && t.name == n);
        var level = Find("Level");
        ground = Find("Ground").GetComponent<Tilemap>();
        promptTemplate = Find("PetiPersediaan").Find("Prompt_E").gameObject; // dari objek yang dipertahankan
        var plat = all.First(t => t != null && t.name.StartsWith("Platform_") && t.GetComponent<PlatformEffector2D>() != null && t.childCount >= 3);
        var srs = plat.GetComponentsInChildren<SpriteRenderer>(); pL = srs.First().sprite; pR = srs.Last().sprite; pM = srs[1].sprite; platY = srs.First().transform.localPosition.y;

        var keep = new Dictionary<string, Transform>();
        foreach (var n in new[] { "NPC_Penyintas", "PanelFuse_Kunci", "Gerbang_Keluar", "PintuKeluar_Area2", "PetiPersediaan", "Tuas_F2" })
        { var t = Find(n); t.SetParent(level, true); keep[n] = t; }
        foreach (Transform t in level.Cast<Transform>().ToList())
            if (t.name != "Ground" && t.name != "Decor" && !keep.ContainsKey(t.name)) Object.DestroyImmediate(t.gameObject);
        ground.ClearAllTiles();
        Find("Decor").GetComponent<Tilemap>().ClearAllTiles();

        // ---------- Tile (luar ruangan, tanpa atap) ----------
        Wall(LeftWall - 1, LeftWall, Bottom, 14);
        Wall(RightWall, RightWall + 1, Bottom, 14);
        var holes = new HashSet<int>(new[] { 40, 41 }.Concat(Enumerable.Range(175, 10)));
        for (int x = LeftWall + 1; x < RightWall; x++) if (!holes.Contains(x)) Solid(x, x, 0);
        Solid(100, 104, 4);   // langkan tinggi Soldier granat (C2)
        Solid(230, 232, 2);   // meja lab tempat NPC (C5)
        Wall(257, 257, 0, 13); // dinding ruang katup di atas pintu keycard (pintu di bawahnya dibuat dari gerbang)
        for (int y = 0; y < 3; y++) ground.SetTile(new Vector3Int(257, y, 0), null);

        var c1 = Seg(level, "C1_HutanMutasi"); var c2 = Seg(level, "C2_RawaGas"); var c3 = Seg(level, "C3_GerbangLab");
        var c4 = Seg(level, "C4_UjianGabungan"); var c5 = Seg(level, "C5_PenyelamatanNPC"); var c6 = Seg(level, "C6_RuangKatup");
        var cp = Seg(level, "Checkpoint");
        foreach (var (x, n) in new[] { (65f, "CP1"), (115f, "CP2"), (160f, "CP3"), (215f, "CP4"), (251f, "CP5") }) Place("Level/Checkpoint.prefab", cp, x, 0f, "Checkpoint_" + n);

        // C1: kabut gas diam, lubang 2 tile, Wild Zombie pertama.
        Hazard<GasHazard>("Level/Gas_Cloud.prefab", c1, 27f, 0f, false, 0f, "Kabut_C1_1");
        Hazard<GasHazard>("Level/Gas_Cloud.prefab", c1, 51f, 0f, false, 0f, "Kabut_C1_2");
        Pit(c1, "PitZone_C1", 40f, 2f);
        Place("Enemies/Wild_Zombie.prefab", c1, 35f, 0.02f, "WildZombie_1");
        Place("Enemies/Zombie_Woman.prefab", c1, 47f, 0.02f, "ZombieWoman_1");
        Place("Enemies/Wild_Zombie.prefab", c1, 58f, 0.02f, "WildZombie_2");
        Chest(c1, 45f, 0f, "PetiBiasa_C1");

        // C2: semburan gas di tanah, catwalk di atasnya, Soldier granat di langkan tinggi.
        foreach (var (x, i) in new[] { (75f, 1), (84f, 2), (92f, 3) }) Hazard<GasHazard>("Level/Gas_Vent.prefab", c2, x, 0f, true, i * 1.3f, $"Semburan_C2_{i}");
        Girder(c2, 70, 96, 3f);
        Chest(c2, 88f, 3f, "PetiBiasa_C2");
        Place("Enemies/Soldier_Granat.prefab", c2, 102f, 4.02f, "SoldierGranat_C2");
        Place("Enemies/Zombie_Man.prefab", c2, 80f, 0.02f, "ZombieMan_1");
        Place("Enemies/Zombie_Woman.prefab", c2, 109f, 0.02f, "ZombieWoman_2");

        // C3: duri, listrik berselang, 2 Soldier cepat, Wild Zombie, pintu CORE Laboratory.
        Place("Level/Spike.prefab", c3, 128.5f, 0f, "Spike_C3_1"); Place("Level/Spike.prefab", c3, 129.5f, 0f, "Spike_C3_2");
        Hazard<ElectricHazard>("Level/Electric_Puddle.prefab", c3, 138f, 0f, true, 0f, "Kabel_C3");
        Place("Enemies/Soldier_Cepat.prefab", c3, 133f, 0.02f, "SoldierCepat_C3_1");
        Place("Enemies/Wild_Zombie.prefab", c3, 142f, 0.02f, "WildZombie_3");
        Place("Enemies/Soldier_Cepat.prefab", c3, 148f, 0.02f, "SoldierCepat_C3_2");
        Chest(c3, 124f, 0f, "PetiBiasa_C3");
        Lamp(c3, 155f, 3f, new Color(0.4f, 1f, 0.35f), 3.5f, 1f); // petunjuk Secret Mission: lampu hijau

        // C4: lubang 10 tile + 2 platform bergerak, kabut gas, kelompok Soldier granat + Soldier cepat dengan bantuan.
        Pit(c4, "PitZone_C4", 175f, 10f);
        Mover(c4, 175, 178, 0f, new Vector2(1.5f, 0f), mpData, "PlatformBergerak_C4_A");
        Mover(c4, 179, 182, 0f, new Vector2(1.5f, 0f), mpData, "PlatformBergerak_C4_B");
        Place("Enemies/Zombie_Woman.prefab", c4, 190f, 0.02f, "ZombieWoman_3");
        Hazard<GasHazard>("Level/Gas_Cloud.prefab", c4, 194f, 0f, false, 0f, "Kabut_C4");
        Girder(c4, 198, 204, 3f);
        Chest(c4, 201.5f, 3f, "PetiBiasa_C4");
        var sA = Place("Enemies/Soldier_Granat.prefab", c4, 206f, 0.02f, "SoldierGranat_C4").GetComponent<Soldier>();
        var sB = Place("Enemies/Soldier_Cepat.prefab", c4, 208.5f, 0.02f, "SoldierCepat_C4").GetComponent<Soldier>();
        var door = ReinforcementDoorAt(c4, 211, labDoor);
        var squad = new GameObject("KelompokSoldier_C4").AddComponent<SoldierSquad>(); squad.transform.SetParent(c4, false);
        SetRef(squad, "data", sgData); SetArr(squad, "members", new Object[] { sA, sB }); SetArr(squad, "doors", new Object[] { door }); SetRef(squad, "reinforcementPrefab", reinforcement);

        // C5: NPC di atas meja lab, dijaga Wild Zombie, Zombie Woman, Zombie Man. NPC memberi keycard.
        var guards = new[] { Place("Enemies/Wild_Zombie.prefab", c5, 223f, 0.02f, "WildZombie_4"), Place("Enemies/Zombie_Woman.prefab", c5, 238f, 0.02f, "ZombieWoman_4"),
            Place("Enemies/Zombie_Man.prefab", c5, 242f, 0.02f, "ZombieMan_2") }.Select(g => (Object)g.GetComponent<Zombie>()).ToArray();
        var npc = keep["NPC_Penyintas"]; npc.SetParent(c5, true); npc.position = new Vector3(231f, 2f, 0f);
        var ns = npc.GetComponent<NpcSurvivor>();
        SetArr(ns, "guards", guards); SetRef(ns, "reward", keycard); SetStr(ns, "thanksText", "Terima kasih! Ini keycard ruang katup");
        npc.GetComponentInChildren<SpriteRenderer>().color = new Color(0.8f, 1f, 0.8f); // baju beda per level (GDD 5.4)
        Chest(c5, 247f, 0f, "PetiBiasa_C5");

        // C6: pintu ruang katup (keycard) → 2 katup mematikan 2 semburan → gerbang keluar terbuka (LeverGroupGate).
        var gateOut = keep["Gerbang_Keluar"]; gateOut.SetParent(c6, true);
        var valveDoor = Object.Instantiate(gateOut.gameObject, c6).transform; valveDoor.name = "PintuRuangKatup";
        valveDoor.position = new Vector3(257.6f, gateOut.position.y, 0f);
        gateOut.position = new Vector3(286.6f, gateOut.position.y, 0f);
        var exit = keep["PintuKeluar_Area2"]; exit.SetParent(c6, true); exit.position = new Vector3(288.4f, exit.position.y, 0f); exit.name = "PintuKeluar_Area3";
        var kg = keep["PanelFuse_Kunci"]; kg.SetParent(c6, true); kg.position = new Vector3(255.8f, 0f, 0f); kg.name = "PintuKeycard";
        var kgc = kg.GetComponent<KeyGate>();
        SetRef(kgc, "key", keycard); SetRef(kgc, "gate", valveDoor.GetComponent<ArenaGate>()); SetRef(kgc, "exit", null);
        SetArr(kgc, "poweredParts", new Object[0]); SetStr(kgc, "lockedMessage", "Pintu terkunci. Butuh keycard");
        var vent1 = Hazard<GasHazard>("Level/Gas_Vent.prefab", c6, 276f, 0f, true, 0f, "Semburan_Keluar_1");
        var vent2 = Hazard<GasHazard>("Level/Gas_Vent.prefab", c6, 280f, 0f, true, 1.5f, "Semburan_Keluar_2");
        var valve1 = keep["Tuas_F2"]; valve1.SetParent(c6, true); valve1.name = "Katup_1"; valve1.position = new Vector3(262f, 0f, 0f);
        var valve2 = Object.Instantiate(valve1.gameObject, c6).transform; valve2.name = "Katup_2"; valve2.position = new Vector3(267f, 0f, 0f);
        foreach (var (v, vent) in new[] { (valve1, vent1), (valve2, vent2) })
        {
            var lv = v.GetComponent<Lever>();
            SetRef(lv, "gate", null); SetArr(lv, "hazards", new Object[] { vent }); SetRef(lv, "offSprite", valveOpen); SetRef(lv, "onSprite", valveClosed);
            v.GetComponent<SpriteRenderer>().sprite = valveOpen;
        }
        var chest = keep["PetiPersediaan"]; chest.SetParent(c6, true); chest.position = new Vector3(283.5f, 0f, 0f);
        var group = new GameObject("KatupGerbangKeluar").AddComponent<LeverGroupGate>(); group.transform.SetParent(c6, false);
        SetArr(group, "levers", new Object[] { valve1.GetComponent<Lever>(), valve2.GetComponent<Lever>() });
        SetRef(group, "gate", gateOut.GetComponent<ArenaGate>()); SetRef(group, "exit", exit.GetComponent<AreaExit>());
        foreach (var x in new[] { 15f, 60f, 110f, 150f, 200f, 245f, 270f }) Lamp(level, x, 6f, new Color(0.55f, 1f, 0.45f), 8f, 0.45f);

        // ---------- CORE Laboratory (Secret Mission, LDD 3.3), x 308–360 ----------
        var sm = Seg(level, "SM_CoreLaboratory");
        Wall(SmX0, SmX0 + 1, Bottom, SmRoof); Wall(SmX1 - 1, SmX1, Bottom, SmRoof); Wall(SmX0, SmX1, SmRoof, SmRoof);
        Solid(SmX0 + 2, SmX1 - 2, 0);
        Hazard<GasHazard>("Level/Gas_Cloud.prefab", sm, 317f, 0f, false, 0f, "Kabut_SM_1");
        Hazard<GasHazard>("Level/Gas_Cloud.prefab", sm, 333f, 0f, false, 0f, "Kabut_SM_2");
        Hazard<GasHazard>("Level/Gas_Vent.prefab", sm, 326f, 0f, true, 0.5f, "Semburan_SM_1");
        Hazard<GasHazard>("Level/Gas_Vent.prefab", sm, 343f, 0f, true, 2f, "Semburan_SM_2");
        Girder(sm, 315, 322, 3f); Girder(sm, 331, 338, 3f);
        Place("Enemies/Wild_Zombie.prefab", sm, 325f, 0.02f, "WildZombie_SM_1");
        Place("Enemies/Wild_Zombie.prefab", sm, 340f, 0.02f, "WildZombie_SM_2");
        var smChest = Place("Level/ItemChest.prefab", sm, 354f, 0f, "PetiSecret_CoreLaboratory");
        var cso = new SerializedObject(smChest.GetComponent<ItemChest>());
        cso.FindProperty("mode").enumValueIndex = (int)ItemChest.Mode.Secret; cso.FindProperty("specialAmmo").objectReferenceValue = spCore;
        cso.FindProperty("chestId").stringValue = "Peti_CoreLaboratory"; cso.ApplyModifiedPropertiesWithoutUndo();
        var bg = Deco(sm, "LatarGelap", S(Root + "/Art/_Placeholder/Square32.png"), new Vector2((SmX0 + SmX1 + 1) / 2f, (Bottom + SmRoof + 1) / 2f), -3, new Color(0.06f, 0.09f, 0.07f));
        bg.transform.localScale = new Vector3(SmX1 - SmX0 + 1, SmRoof - Bottom + 1, 1f);
        foreach (var x in new[] { 312f, 328f, 346f, 355f }) Lamp(sm, x, 5f, new Color(0.45f, 1f, 0.5f), 5f, 0.8f);
        var cpIn = Place("Level/Checkpoint.prefab", sm, 312.5f, 0f, "Checkpoint_LabMasuk");
        var back = Place("Level/Checkpoint.prefab", c3, 156.5f, 0f, "TitikKembali_Lab");
        foreach (var r in back.GetComponentsInChildren<SpriteRenderer>()) r.enabled = false;
        foreach (var c in back.GetComponentsInChildren<Collider2D>()) c.enabled = false;
        var smCtrl = new GameObject("SecretMission_CoreLaboratory").AddComponent<SecretMission>(); smCtrl.transform.SetParent(sm, false);
        var smso = new SerializedObject(smCtrl);
        smso.FindProperty("missionName").stringValue = "CORE Laboratory";
        smso.FindProperty("entryCheckpoint").objectReferenceValue = cpIn.GetComponent<Checkpoint>();
        smso.FindProperty("returnPoint").objectReferenceValue = back.GetComponent<Checkpoint>();
        smso.FindProperty("cameraFollow").objectReferenceValue = Object.FindAnyObjectByType<CameraFollow>();
        smso.FindProperty("cameraMin").vector2Value = new Vector2(SmX0, -3f);
        smso.FindProperty("cameraMax").vector2Value = new Vector2(SmX1 + 1, SmRoof + 1);
        smso.ApplyModifiedPropertiesWithoutUndo();
        Door(c3, "PintuLab_C3", 155f, 0f, culvert, smCtrl, true);
        Door(sm, "PintuKeluar_Lab_Masuk", 310.9f, 0f, culvert, smCtrl, false);
        Door(sm, "PintuKeluar_Lab_Peti", 357.6f, 0f, culvert, smCtrl, false);

        ground.CompressBounds();
        var tcol = ground.GetComponent<TilemapCollider2D>(); tcol.enabled = false; tcol.enabled = true;
        ground.GetComponent<CompositeCollider2D>().GenerateGeometry();

        // ---------- Latar, kamera, data area ----------
        var bgRoot = Find("Background");
        foreach (var (layer, file) in new[] { ("BG_Layer_1", "bg_cz_1_far"), ("BG_Layer_2", "bg_cz_2_mid"), ("BG_Layer_3", "bg_cz_3_near") })
            foreach (var sr in bgRoot.Find(layer).GetComponentsInChildren<SpriteRenderer>(true)) sr.sprite = S(Art + "BG/" + file + ".png");
        var fillBg = bgRoot.Find("BG_FillBawah"); if (fillBg != null) fillBg.GetComponent<SpriteRenderer>().color = new Color(0.12f, 0.09f, 0.14f);
        var cam = Object.FindAnyObjectByType<CameraFollow>();
        var sky = cam.transform.Find("BG_Sky"); if (sky != null) sky.GetComponent<SpriteRenderer>().sprite = S(Art + "BG/bg_cz_0_sky.png");
        cam.SetBounds(new Vector2(LeftWall, -3f), new Vector2(RightWall + 1, 14f));
        EditorUtility.SetDirty(cam);
        SetRef(Object.FindAnyObjectByType<AreaContext>(), "data", area);
        var pitAll = Find("PitZone_Bawah"); pitAll.position = new Vector3((LeftWall + RightWall) / 2f, -10f, 0f);
        pitAll.GetComponent<BoxCollider2D>().size = new Vector2(RightWall - LeftWall + 10, 2f);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        var list = EditorBuildSettings.scenes.Where(s => s.path != Dst).ToList();
        int i2 = list.FindIndex(s => s.path == Src);
        list.Insert(i2 + 1, new EditorBuildSettingsScene(Dst, true));
        EditorBuildSettings.scenes = list.ToArray();
        log.AppendLine("Level3_ContaminatedZone: C0–C6, 15 musuh, 5 peti biasa, NPC → keycard → 2 katup, CORE Laboratory");
        log.AppendLine("Build: " + string.Join(", ", EditorBuildSettings.scenes.Select(s => Path.GetFileNameWithoutExtension(s.path))));
        return log.ToString();
    }
}
