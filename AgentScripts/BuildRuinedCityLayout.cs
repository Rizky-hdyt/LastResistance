using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Core;
using LastResistance.Level;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Tata letak Ruined City S2–S6 sesuai Level Design Document 1.2a (usulan): variasi duri, lubang, reruntuhan jatuh,
// trotoar runtuh, jalur atas, dan platform bergerak di S5. S0, S1, dan CP1 tidak diubah.
// Tanah, tembok, fasad, dan latar dibangun oleh BuildRuinedCityReskin (jalankan sesudah builder ini).
public static class BuildRuinedCityLayout
{
    const string Root = "Assets/_Project";
    const string ScenePath = Root + "/Scenes/Level1_RuinedCity.unity";
    const string P32 = Root + "/Art/Environment/RuinedCity/Prototype32/";
    const string NewTiles = Root + "/Art/Environment/RuinedCity/Pixel/Tiles/";
    const int GroundLayer = 6;
    const int RightWall = 275, FloorBottomY = -6;

    static GameObject Prefab(string path) => AssetDatabase.LoadAssetAtPath<GameObject>(path);
    static Sprite Spr(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(path);
    static readonly Color LabelColor = new Color(1f, 0.85f, 0.4f, 0.9f);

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
        var go = new GameObject("Label " + text) { tag = "EditorOnly" };
        go.transform.SetParent(parent, false);
        go.transform.position = new Vector3(x, y, 0f);
        var tm = go.AddComponent<TextMesh>();
        tm.text = text; tm.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        tm.fontSize = 32; tm.characterSize = 0.07f; tm.anchor = TextAnchor.LowerCenter; tm.color = color;
        go.GetComponent<MeshRenderer>().sharedMaterial = tm.font.material;
    }

    static void Pit(Transform parent, string name, float x0, float width)
    {
        var pit = new GameObject(name);
        pit.transform.SetParent(parent, false);
        pit.transform.position = new Vector3(x0 + width / 2f, FloorBottomY - 1f, 0f);
        var pc = pit.AddComponent<BoxCollider2D>(); pc.isTrigger = true; pc.size = new Vector2(width, 2f);
        pit.AddComponent<PitZone>();
    }

    // Baris transparan di atas sprite (px), untuk menyamakan tepi atas gambar dengan permukaan collider.
    static int TopTransparentRows(Sprite s)
    {
        var tex = new Texture2D(2, 2); tex.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(s)));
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

    static Sprite pL, pM, pR;
    static float spriteY; // posisi y sprite tile relatif permukaan atas platform

    static void PlatformTiles(Transform parent, int width)
    {
        for (int i = 0; i < width; i++)
        {
            var t = new GameObject("Tile") { layer = GroundLayer };
            t.transform.SetParent(parent, false);
            t.transform.localPosition = new Vector3(i + 0.5f, spriteY, 0f);
            var sr = t.AddComponent<SpriteRenderer>();
            sr.sprite = i == 0 ? pL : i == width - 1 ? pR : pM;
            sr.sortingOrder = 1;
        }
    }

    // Platform satu arah (bisa ditembus dari bawah), permukaan atas di topY, dari x0 sampai x1 (eksklusif).
    static GameObject Girder(Transform parent, int x0, int x1, float topY)
    {
        var go = new GameObject($"Platform_{x0}_{x1}_y{topY}") { layer = GroundLayer };
        go.transform.SetParent(parent, false);
        go.transform.position = new Vector3(x0, topY, 0f);
        PlatformTiles(go.transform, x1 - x0);
        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(x1 - x0, 0.25f);
        col.offset = new Vector2((x1 - x0) * 0.5f, -0.125f);
        col.usedByEffector = true;
        var eff = go.AddComponent<PlatformEffector2D>();
        eff.useOneWay = true;
        eff.surfaceArc = 160f;
        return go;
    }

    public static string Run()
    {
        var log = new StringBuilder();
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single); // dibuka dulu (lihat BuildRuinedCityReskin)

        // Data platform bergerak (Tabel Data 8).
        string dataPath = Root + "/Data/MovingPlatform_Default.asset";
        var mpData = AssetDatabase.LoadAssetAtPath<MovingPlatformData>(dataPath);
        if (mpData == null) { mpData = ScriptableObject.CreateInstance<MovingPlatformData>(); AssetDatabase.CreateAsset(mpData, dataPath); }
        mpData.speed = 2f; mpData.endPause = 1f;
        EditorUtility.SetDirty(mpData);

        pL = Spr(NewTiles + "tile_rc_platform_left.png"); pM = Spr(NewTiles + "tile_rc_platform_mid.png"); pR = Spr(NewTiles + "tile_rc_platform_right.png");
        spriteY = -(pM.bounds.size.y * 0.5f - TopTransparentRows(pM) / 32f); // tepi atas gambar = permukaan collider

        // Duri jatuh (GDD 5.3): potongan batu diganti lempeng duri yang ujungnya menghadap ke bawah, tergantung tepat
        // di bawah balok. Balok: sprite platform (baris 0–9 terisi) dengan tengah sprite di Ledge.y + spriteY.
        string debrisPath = Root + "/Prefabs/Level/FallingDebris.prefab";
        var dp = PrefabUtility.LoadPrefabContents(debrisPath);
        var ledge = dp.transform.Find("Ledge");
        foreach (Transform t in ledge) t.localPosition = new Vector3(t.localPosition.x, spriteY, 0f);
        foreach (var sr in ledge.GetComponentsInChildren<SpriteRenderer>()) sr.sprite = sr.sprite == null ? pM : sr.sprite;
        float ledgeBottom = ledge.localPosition.y + spriteY + 0.5f - 10f / 32f;
        var spikeSprite = Spr(Root + "/Art/Objects/Pixel/Spike_Hanging.png");
        var chunk = dp.transform.Find("Chunk");
        chunk.localPosition = new Vector3(0f, ledgeBottom - spikeSprite.bounds.size.y, 0f); // pivot sprite di ujung duri
        var csr = chunk.GetComponent<SpriteRenderer>(); csr.sprite = spikeSprite; csr.sortingOrder = 4;
        var fdso = new SerializedObject(dp.GetComponent<FallingDebris>());
        fdso.FindProperty("hitSize").vector2Value = new Vector2(1.8f, spikeSprite.bounds.size.y); // kotak kena setinggi lempeng duri
        fdso.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.SaveAsPrefabAsset(dp, debrisPath);
        PrefabUtility.UnloadPrefabContents(dp);
        log.AppendLine($"Duri jatuh: lempeng duri {spikeSprite.bounds.size.y:0.00} tile di bawah balok (ujung di y {ledgeBottom - spikeSprite.bounds.size.y:0.00})");

        var level = GameObject.Find("Level").transform;
        var checkpoint = Prefab(Root + "/Prefabs/Level/Checkpoint.prefab");
        var car = Prefab(Root + "/Prefabs/Level/Car_Platform.prefab");
        var rubble = Prefab(Root + "/Prefabs/Level/Rubble_Low.prefab");
        var spike = Prefab(Root + "/Prefabs/Level/Spike.prefab");
        var debris = Prefab(Root + "/Prefabs/Level/FallingDebris.prefab");
        var mutant = Prefab(Root + "/Prefabs/Enemies/Mutant.prefab");

        // ---- S2: Mutant ----
        var s2 = Seg(level, "S2_Mutant");
        Place(rubble, s2, 57f, 0f, "Rubble_Low_1");
        Place(mutant, s2, 64f, 0.02f, "Mutant_1");
        Place(rubble, s2, 69f, 0f, "Rubble_Low_2");
        Pit(s2, "PitZone_S2_Pancingan", 74f, 2f);         // Mutant yang mengejar jatuh dan kalah (GDD 5.3)
        Place(rubble, s2, 89f, 0f, "Rubble_Low_3");
        Place(mutant, s2, 92f, 0.02f, "Mutant_2");
        Place(mutant, s2, 94f, 0.02f, "Mutant_3");

        var labels = level.Find("_Labels");
        foreach (Transform l in labels) if (l.name == "Label S2 Mutant") l.position = new Vector3(75f, 5f, 0f);
        Label(s2, "Lubang pancingan", 75f, 1.2f, LabelColor);
        Label(s2, "Trotoar runtuh", 83.5f, 2.2f, LabelColor);

        // ---- S3: gedung bertingkat ----
        var s3 = Seg(level, "S3_GedungBertingkat");
        // Lantai gedung setiap 2,5 tile: Rex (±2 tile) tidak mentok saat lewat di bawah, dan masih terjangkau lompatan 3 tile.
        Girder(s3, 107, 111, 2.5f); // mulai setelah pintu masuk (x 105–106)
        Girder(s3, 111, 116, 5f);
        Girder(s3, 116, 123, 7.5f);
        Place(spike, s3, 112.5f, 0f, "Spike_S3_1");
        Place(spike, s3, 113.5f, 0f, "Spike_S3_2");
        Place(debris, s3, 128f, 0f, "Reruntuhan_S3");
        Label(s3, "Soldier (nanti)", 113.5f, 5.3f, LabelColor);
        Label(s3, "Soldier (nanti)", 120f, 7.8f, LabelColor);
        Label(s3, "Peti biasa di atap (nanti)", 121f, 8.8f, LabelColor);
        Label(s3, "Peti rifle (nanti)", 133f, 1.2f, LabelColor);
        Label(s3, "S3 Gedung bertingkat", 118f, 12f, Color.white);

        var cp2 = Seg(level, "CP2"); Place(checkpoint, cp2, 137f, 0f, "Checkpoint_CP2");

        // ---- S4: petunjuk Secret Mission (jeda tanpa rintangan) ----
        var s4 = Seg(level, "S4_PetunjukSecret");
        foreach (var (x, sprite, name) in new[] { (140f, "Streetlamp_Off", "Lampu_Padam"), (146f, "Streetlamp_Lit", "Lampu_Petunjuk") })
        {
            var lamp = new GameObject(name);
            lamp.transform.SetParent(s4, false);
            lamp.transform.position = new Vector3(x, 0f, 0f);
            var lsr = lamp.AddComponent<SpriteRenderer>(); lsr.sprite = Spr(P32 + sprite + ".png"); lsr.sortingOrder = -1;
        }
        Place(mutant, s4, 156f, 0.02f, "Mutant_4");
        Label(s4, "Pintu Secret Mission (nanti)", 151f, 1.2f, LabelColor);
        Label(s4, "Soldier (nanti)", 159f, 2.4f, LabelColor);
        Label(s4, "S4 Petunjuk Secret Mission", 150f, 9f, Color.white);

        var cp3 = Seg(level, "CP3"); Place(checkpoint, cp3, 162f, 0f, "Checkpoint_CP3");

        // ---- S5: ujian gabungan ----
        var s5 = Seg(level, "S5_UjianGabungan");
        Pit(s5, "PitZone_S5_A", 168f, 2f);
        Place(car, s5, 172f, 0f, "Mobil_Pijakan");
        Pit(s5, "PitZone_S5_B", 175f, 3f);
        Place(spike, s5, 182.5f, 0f, "Spike_S5_1");
        Place(spike, s5, 183.5f, 0f, "Spike_S5_2");
        Place(debris, s5, 187f, 0f, "Reruntuhan_1");
        // Lubang 8 tile: hanya bisa diseberangi dengan platform bergerak 3 tile (x 192–195 ↔ 196–199), rata dengan tanah.
        Pit(s5, "PitZone_S5_C", 192f, 8f);
        var mp = Girder(s5, 192, 195, 0f);
        mp.name = "PlatformBergerak_S5";
        var rb = mp.AddComponent<Rigidbody2D>(); rb.bodyType = RigidbodyType2D.Kinematic;
        var mov = mp.AddComponent<MovingPlatform>();
        var mso = new SerializedObject(mov);
        mso.FindProperty("data").objectReferenceValue = mpData;
        mso.FindProperty("travel").vector2Value = new Vector2(4f, 0f);
        mso.ApplyModifiedPropertiesWithoutUndo();
        // 3 reruntuhan beruntun berirama (selamat jika terus berlari).
        Place(debris, s5, 205f, 0f, "Reruntuhan_2");
        Place(debris, s5, 208f, 0f, "Reruntuhan_3");
        Place(debris, s5, 211f, 0f, "Reruntuhan_4");
        // Jalur atas berduri ke peti tersembunyi.
        Girder(s5, 214, 219, 2.5f);
        Girder(s5, 219, 227, 5f);
        Place(spike, s5, 222.5f, 5f, "Spike_S5_Atas");
        Label(s5, "Peti biasa tersembunyi (nanti)", 225.5f, 6.3f, LabelColor);
        Label(s5, "2 Soldier (nanti)", 226f, 1.2f, LabelColor);
        Label(s5, "Pintu masuk Soldier bantuan (nanti)", 230f, 2.4f, LabelColor);
        Label(s5, "Platform bergerak", 195.5f, 1.4f, LabelColor);
        Label(s5, "S5 Ujian gabungan", 197f, 9f, Color.white);

        var cp4 = Seg(level, "CP4"); Place(checkpoint, cp4, 232f, 0f, "Checkpoint_CP4");

        // ---- S6: arena boss 40 tile (GDD 9.5) ----
        var s6 = Seg(level, "S6_ArenaBoss");
        Place(car, s6, 244f, 0f, "Penghalang_1");
        Place(car, s6, 264f, 0f, "Penghalang_2");
        Label(s6, "S6 Arena boss – The Mutated Brute (nanti)", 254f, 9f, Color.white);

        // ---- Batas kamera, pengaman jatuh, latar bawah ----
        var follow = Camera.main.GetComponent<CameraFollow>();
        var fso = new SerializedObject(follow);
        fso.FindProperty("boundsMax").vector2Value = new Vector2(RightWall + 1f, fso.FindProperty("boundsMax").vector2Value.y);
        fso.ApplyModifiedPropertiesWithoutUndo();
        var bawah = scene.GetRootGameObjects().First(g => g.name == "PitZone_Bawah");
        bawah.transform.position = new Vector3((RightWall - 5) / 2f, -10f, 0f);
        bawah.GetComponent<BoxCollider2D>().size = new Vector2(RightWall + 10f, 2f);
        var fillBg = GameObject.Find("Background/BG_FillBawah");
        if (fillBg != null) { fillBg.transform.position = new Vector3(RightWall / 2f, fillBg.transform.position.y, 0f); fillBg.transform.localScale = new Vector3(RightWall + 60f, fillBg.transform.localScale.y, 1f); }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        log.AppendLine("S2: lubang pancingan 74–75, trotoar 80–86, 3 puing, 3 Mutant (64, 92, 94)");
        log.AppendLine("S3: platform y2/4/6, 2 duri lantai bawah, reruntuhan di pintu keluar (128). CP2 137");
        log.AppendLine("S4: lampu, Mutant_4 (156). CP3 162");
        log.AppendLine("S5: lubang 2 + mobil + lubang 3, 2 duri, reruntuhan, lubang 8 + platform bergerak, 3 reruntuhan beruntun, jalur atas berduri. CP4 232");
        log.AppendLine($"S6: arena 234–274. Tembok kanan {RightWall}, kamera x maks {RightWall + 1}");
        return log.ToString();
    }
}
