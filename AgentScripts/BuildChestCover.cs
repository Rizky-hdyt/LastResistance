using System.IO;
using System.Text;
using LastResistance.Level;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Revisi 29 Nov 2026 (2): peti biasa tidak langsung terlihat. Tiap peti ditaruh di belakang penutup yang menutupi
// sebagian besarnya, menyisakan ujung peti sebagai petunjuk: semak di jalan (S2, S4), potongan dinding gedung rusak di
// atap gedung (S3), dan tumpukan puing di kaki gedung (S5). Penutup digambar di depan peti tetapi di belakang
// karakter (sorting order 3: peti 2, Rex 10), tanpa collider. Letak = usulan tata letak.
public static class BuildChestCover
{
    const string ScenePath = "Assets/_Project/Scenes/Level1_RuinedCity.unity";
    const string BuildingDir = "Assets/_Project/Art/Environment/RuinedCity/Pixel/Building/";
    const string BushPath = "Assets/_Project/Art/Environment/RuinedCity/Pixel/Camp/Bush.png";
    const int CoverOrder = 3;

    static Sprite ImportProp(string src, string dst)
    {
        if (!File.Exists(dst)) { File.Copy(src, dst); AssetDatabase.ImportAsset(dst); }
        var ti = (TextureImporter)AssetImporter.GetAtPath(dst);
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = 32;
        ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.mipmapEnabled = false;
        var s = new TextureImporterSettings(); ti.ReadTextureSettings(s);
        s.spriteAlignment = (int)SpriteAlignment.BottomCenter;
        s.spritePivot = new Vector2(0.5f, 0f);
        ti.SetTextureSettings(s);
        ti.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(dst);
    }

    public static string Run()
    {
        var log = new StringBuilder();
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var wall = ImportProp("Assets/env_ruined_city/props/prop_rc_wall_chunk.png", BuildingDir + "Wall_Chunk.png");
        var rubble = ImportProp("Assets/env_ruined_city/props/prop_rc_rubble_pile.png", BuildingDir + "Rubble_Pile.png");
        var bush = AssetDatabase.LoadAssetAtPath<Sprite>(BushPath);

        // (peti, x peti, y lantai, sprite penutup, x penutup, y penutup, nama penutup)
        var spots = new (string chest, float x, float y, Sprite cover, float cx, float cy, string coverName)[]
        {
            ("PetiBiasa_S2", 59.1f, 0f, bush, 59.0f, -0.1f, "Semak_PetiS2"),          // di samping reruntuhan, di balik semak
            ("PetiBiasa_S3", 117.9f, 7.5f, wall, 117.0f, 7.5f, "DindingRusak_PetiS3"), // ujung kiri atap, di balik dinding rusak
            ("PetiBiasa_S4", 144.3f, 0f, bush, 144.2f, -0.1f, "Semak_PetiS4"),        // dekat lampu petunjuk, di balik semak
            ("PetiBiasa_S5", 226.45f, 5f, rubble, 225.9f, 5f, "Puing_PetiS5"),         // ujung jalur atas, di kaki gedung
        };
        foreach (var sp in spots)
        {
            var chest = GameObject.Find(sp.chest);
            if (chest == null) { log.AppendLine("TIDAK ADA " + sp.chest); continue; }
            chest.transform.position = new Vector3(sp.x, sp.y, chest.transform.position.z);
            var chestSr = chest.GetComponent<SpriteRenderer>();

            var parent = chest.transform.parent;
            var old = parent.Find(sp.coverName);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var go = new GameObject(sp.coverName) { layer = chest.layer };
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(sp.cx, sp.cy, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sp.cover;
            sr.sharedMaterial = chestSr.sharedMaterial;
            sr.sortingLayerID = chestSr.sortingLayerID;
            sr.sortingOrder = CoverOrder;
            log.AppendLine($"{sp.chest} → ({sp.x}, {sp.y}), penutup {sp.coverName} ({sp.cover.name}) di x {sp.cx}");
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        return log.ToString();
    }
}
