using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Core;
using LastResistance.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// M2 – Gerak Rex: layer, sprite placeholder, prefab Player_Rex, scene uji metrik lompat (GDD 9.1).
public static class BuildM2
{
    const string Root = "Assets/_Project";
    const string SquarePath = Root + "/Art/_Placeholder/Square32.png";
    const string NoFrictionPath = Root + "/Settings/NoFriction.physicsMaterial2D";
    const string PlayerPrefabPath = Root + "/Prefabs/Player_Rex.prefab";
    const string TestScenePath = Root + "/Scenes/Tests/Test_Movement.unity";

    public const int GroundLayer = 6;
    public const int PlayerLayer = 7;

    static readonly Color RexColor = new Color(0.42f, 0.48f, 0.25f);    // hijau zaitun (palet Rex, Art & Audio Guide 2)
    static readonly Color MarkerColor = new Color(0.93f, 0.78f, 0.62f);
    static readonly Color GroundColor = new Color(0.45f, 0.45f, 0.48f);

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        int slash = path.LastIndexOf('/');
        EnsureFolder(path.Substring(0, slash));
        AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1));
    }

    public static string Run()
    {
        var log = new StringBuilder();
        SetupLayers(log);
        var square = CreateSquareSprite(log);
        var noFriction = CreateNoFriction(log);
        var prefab = CreatePlayerPrefab(square, noFriction, log);
        BuildTestScene(prefab, square, log);
        AssetDatabase.SaveAssets();
        return log.ToString();
    }

    static void SetupLayers(StringBuilder log)
    {
        var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var layers = tagManager.FindProperty("layers");
        void Set(int index, string name)
        {
            var p = layers.GetArrayElementAtIndex(index);
            if (string.IsNullOrEmpty(p.stringValue) || p.stringValue == name) p.stringValue = name;
            else log.AppendLine($"PERINGATAN: layer {index} sudah dipakai '{p.stringValue}'");
        }
        Set(GroundLayer, "Ground");
        Set(PlayerLayer, "Player");
        tagManager.ApplyModifiedPropertiesWithoutUndo();
        log.AppendLine($"Layer: {GroundLayer}={LayerMask.LayerToName(GroundLayer)}, {PlayerLayer}={LayerMask.LayerToName(PlayerLayer)}");
    }

    static Sprite CreateSquareSprite(StringBuilder log)
    {
        EnsureFolder(Root + "/Art/_Placeholder");
        if (!File.Exists(SquarePath))
        {
            var tex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
            tex.SetPixels(Enumerable.Repeat(Color.white, 32 * 32).ToArray());
            File.WriteAllBytes(SquarePath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(SquarePath);
        }
        var ti = (TextureImporter)AssetImporter.GetAtPath(SquarePath);
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = 32;
        ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.mipmapEnabled = false;
        ti.SaveAndReimport();
        log.AppendLine("Sprite placeholder: " + SquarePath + " (32 px = 1 tile)");
        return AssetDatabase.LoadAssetAtPath<Sprite>(SquarePath);
    }

    static PhysicsMaterial2D CreateNoFriction(StringBuilder log)
    {
        var mat = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(NoFrictionPath);
        if (mat == null)
        {
            mat = new PhysicsMaterial2D("NoFriction") { friction = 0f, bounciness = 0f };
            AssetDatabase.CreateAsset(mat, NoFrictionPath);
        }
        log.AppendLine("Physics material: " + NoFrictionPath + " (agar pemain tidak menempel di dinding)");
        return mat;
    }

    static GameObject CreatePlayerPrefab(Sprite square, PhysicsMaterial2D noFriction, StringBuilder log)
    {
        var data = AssetDatabase.LoadAssetAtPath<PlayerData>(Root + "/Data/PlayerData.asset");
        data.minJumpHeight = 1f; // Tabel Data 1 (disetujui 26 Nov 2026)
        EditorUtility.SetDirty(data);

        var root = new GameObject("Player_Rex") { layer = PlayerLayer };

        // Placeholder 1 × 2 tile = 32 × 64 px (GDD 7.2). Root di tengah badan.
        var visual = new GameObject("Visual") { layer = PlayerLayer };
        visual.transform.SetParent(root.transform, false);
        visual.transform.localScale = new Vector3(1f, 2f, 1f);
        var sr = visual.AddComponent<SpriteRenderer>();
        sr.sprite = square;
        sr.color = RexColor;
        sr.sortingOrder = 10;

        var marker = new GameObject("FacingMarker") { layer = PlayerLayer };
        marker.transform.SetParent(visual.transform, false);
        marker.transform.localPosition = new Vector3(0.3f, 0.3f, 0f);
        marker.transform.localScale = new Vector3(0.3f, 0.1f, 1f);
        var msr = marker.AddComponent<SpriteRenderer>();
        msr.sprite = square;
        msr.color = MarkerColor;
        msr.sortingOrder = 11;

        var body = root.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Dynamic;
        body.freezeRotation = true;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.sharedMaterial = noFriction;

        var col = root.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.9f, 1.9f);
        col.edgeRadius = 0.05f; // total 1 × 2 tile, sudut membulat agar tidak tersangkut di sambungan tile

        var move = root.AddComponent<PlayerMovement>();
        var so = new SerializedObject(move);
        so.FindProperty("data").objectReferenceValue = data;
        so.FindProperty("groundMask").intValue = 1 << GroundLayer;
        so.ApplyModifiedPropertiesWithoutUndo();

        var facing = root.AddComponent<PlayerFacing>();
        var fso = new SerializedObject(facing);
        fso.FindProperty("visual").objectReferenceValue = visual.transform;
        fso.ApplyModifiedPropertiesWithoutUndo();

        var prefab = PrefabUtility.SaveAsPrefabAsset(root, PlayerPrefabPath);
        Object.DestroyImmediate(root);
        log.AppendLine("Prefab: " + PlayerPrefabPath);
        return prefab;
    }

    static GameObject Block(string name, Sprite square, float xMin, float xMax, float yMin, float yMax, Transform parent)
    {
        var go = new GameObject(name) { layer = GroundLayer };
        go.transform.SetParent(parent, false);
        go.transform.position = new Vector3((xMin + xMax) / 2f, (yMin + yMax) / 2f, 0f);
        go.transform.localScale = new Vector3(xMax - xMin, yMax - yMin, 1f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = square;
        sr.color = GroundColor;
        go.AddComponent<BoxCollider2D>();
        return go;
    }

    static void Label(string text, float x, float y, Transform parent)
    {
        return; // revisi 29 Nov 2026: tanpa label penjelas di dalam gim
        var go = new GameObject("Label " + text);
        go.transform.SetParent(parent, false);
        go.transform.position = new Vector3(x, y, 0f);
        var tm = go.AddComponent<TextMesh>();
        tm.text = text;
        tm.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        tm.fontSize = 32;
        tm.characterSize = 0.08f;
        tm.anchor = TextAnchor.LowerCenter;
        tm.color = Color.white;
        go.GetComponent<MeshRenderer>().sharedMaterial = tm.font.material;
    }

    static void BuildTestScene(GameObject prefab, Sprite square, StringBuilder log)
    {
        EnsureFolder(Root + "/Scenes/Tests");
        AssetDatabase.DeleteAsset(TestScenePath);
        AssetDatabase.CopyAsset("Assets/Settings/Scenes/URP2DSceneTemplate.unity", TestScenePath);
        var scene = EditorSceneManager.OpenScene(TestScenePath, OpenSceneMode.Single);

        var camGo = scene.GetRootGameObjects().First(g => g.GetComponent<Camera>() != null);
        camGo.GetComponent<Camera>().orthographic = true;
        var ppc = camGo.AddComponent<PixelPerfectCamera>();
        ppc.assetsPPU = 32; ppc.refResolutionX = 640; ppc.refResolutionY = 360;
        ppc.cropFrame = PixelPerfectCamera.CropFrame.Windowbox;

        var course = new GameObject("MetricCourse").transform;
        // Lantai (atas di y = 0) dengan lubang uji celah. Lubang sedalam 2 tile agar pemain bisa keluar lagi.
        Block("Lantai A", square, -8f, 26f, -2f, 0f, course);
        Block("Dasar celah 3", square, 26f, 29f, -4f, -2f, course);
        Block("Lantai B", square, 29f, 33f, -2f, 0f, course);
        Block("Dasar celah 4", square, 33f, 37f, -4f, -2f, course);
        Block("Lantai C", square, 37f, 41f, -2f, 0f, course);
        Block("Dasar celah 4,5", square, 41f, 45.5f, -4f, -2f, course);
        Block("Lantai D", square, 45.5f, 64f, -2f, 0f, course);
        Block("Dinding kiri", square, -9f, -8f, -2f, 12f, course);
        Block("Dinding kanan", square, 64f, 65f, -2f, 12f, course);

        // Uji tinggi lompat (GDD 9.1): 2 tile batas aman, 3 tile maksimal, 3,5 tile harus gagal.
        Block("Tangga 2", square, 5f, 8f, 0f, 2f, course);
        Block("Tangga 3", square, 12f, 15f, 0f, 3f, course);
        Block("Tangga 3,5", square, 19f, 22f, 0f, 3.5f, course);
        // Langit-langit minimal 5 tile di atas lantai (GDD 9.1, diubah dari 4 tile pada 26 Nov 2026).
        Block("Langit-langit 5", square, 52f, 60f, 5f, 6f, course);

        Label("Tinggi 2 (aman)", 6.5f, 2.5f, course);
        Label("Tinggi 3 (maks)", 13.5f, 3.5f, course);
        Label("Tinggi 3,5 (harus gagal)", 20.5f, 4f, course);
        Label("Celah 3 (aman)", 27.5f, 1f, course);
        Label("Celah 4 (maks)", 35f, 1f, course);
        Label("Celah 4,5 (harus gagal)", 43.25f, 1f, course);
        Label("Langit-langit 5 tile", 56f, 6.5f, course);

        var player = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
        player.transform.position = new Vector3(0f, 1f, 0f); // kaki di y = 0

        var follow = camGo.AddComponent<CameraFollow>();
        follow.Target = player.transform;
        camGo.transform.position = new Vector3(0f, 1f, -10f);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.AppendLine("Scene uji: " + TestScenePath + " (tidak masuk Build Settings)");
    }
}
