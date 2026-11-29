using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Core;
using LastResistance.Level;
using LastResistance.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

// Peti biasa (GDD 4.3, Tabel Data 4 dan 5, LDD 1.2):
// - sprite peti militer hijau (tertutup/terbuka) dari sheet "Pixel Art Military Loot Chests.png", lebar 32 px
// - senjata Uncommon dan Rare (pistol, rifle, shotgun) dari angka Common × pengali rarity Tabel Data 3
// - Data/ChestLoot.asset, prefab Level/ItemChest, 4 peti di Ruined City (S2, S3 atap, S4, S5 jalur atas)
public static class BuildItemChest
{
    const string Root = "Assets/_Project";
    const string ScenePath = Root + "/Scenes/Level1_RuinedCity.unity";
    const string Sheet = Root + "/Art/Objects/Pixel Art Military Loot Chests.png";
    const string ObjOut = Root + "/Art/Objects/Prototype32/";

    static T L<T>(string p) where T : Object => AssetDatabase.LoadAssetAtPath<T>(p);

    // ---------- Sprite ----------
    class Img { public int w, h; public Color32[] px; public Color32 Get(int x, int y) => px[y * w + x]; }

    static Img Load(string path)
    {
        var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false); tex.LoadImage(File.ReadAllBytes(path));
        var raw = tex.GetPixels32();
        var img = new Img { w = tex.width, h = tex.height, px = new Color32[raw.Length] };
        for (int y = 0; y < img.h; y++) for (int x = 0; x < img.w; x++) img.px[y * img.w + x] = raw[(img.h - 1 - y) * img.w + x];
        Object.DestroyImmediate(tex);
        for (int i = 0; i < img.px.Length; i++) if (img.px[i].a < 128) img.px[i] = new Color32(0, 0, 0, 0);
        return img;
    }

    static RectInt Bounds(Img img, RectInt win)
    {
        int minX = int.MaxValue, minY = int.MaxValue, maxX = -1, maxY = -1;
        for (int y = win.yMin; y < win.yMax; y++) for (int x = win.xMin; x < win.xMax; x++)
            if (img.Get(x, y).a > 0) { minX = Mathf.Min(minX, x); minY = Mathf.Min(minY, y); maxX = Mathf.Max(maxX, x); maxY = Mathf.Max(maxY, y); }
        return new RectInt(minX, minY, maxX - minX + 1, maxY - minY + 1);
    }

    // Perkecil dengan rata-rata berbobot alfa per kotak (sama seperti ProcessM5Sprites).
    static void SaveDown(Img img, RectInt src, int tw, int th, string path)
    {
        var o = new Color32[tw * th];
        for (int ty = 0; ty < th; ty++) for (int tx = 0; tx < tw; tx++)
        {
            int x0 = src.xMin + tx * src.width / tw, x1 = Mathf.Max(x0 + 1, src.xMin + (tx + 1) * src.width / tw);
            int y0 = src.yMin + ty * src.height / th, y1 = Mathf.Max(y0 + 1, src.yMin + (ty + 1) * src.height / th);
            double r = 0, g = 0, b = 0, a = 0; int n = 0;
            for (int y = y0; y < y1; y++) for (int x = x0; x < x1; x++) { var c = img.Get(x, y); double w = c.a / 255.0; r += c.r * w; g += c.g * w; b += c.b * w; a += w; n++; }
            o[ty * tw + tx] = a / n < 0.5 ? new Color32(0, 0, 0, 0) : new Color32((byte)(r / a), (byte)(g / a), (byte)(b / a), 255);
        }
        var raw = new Color32[tw * th];
        for (int y = 0; y < th; y++) for (int x = 0; x < tw; x++) raw[(th - 1 - y) * tw + x] = o[y * tw + x];
        var tex = new Texture2D(tw, th, TextureFormat.RGBA32, false); tex.SetPixels32(raw);
        File.WriteAllBytes(path, tex.EncodeToPNG()); Object.DestroyImmediate(tex);
    }

    static void ImportSprite(string path, Vector2 pivot)
    {
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = 32; ti.filterMode = FilterMode.Point; ti.mipmapEnabled = false;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        var s = new TextureImporterSettings(); ti.ReadTextureSettings(s);
        s.spriteMeshType = SpriteMeshType.FullRect; s.spriteAlignment = (int)SpriteAlignment.Custom; s.spritePivot = pivot;
        ti.SetTextureSettings(s); ti.SaveAndReimport();
    }

    static string Sprites()
    {
        var img = Load(Sheet);
        var closed = Bounds(img, new RectInt(0, 0, img.w / 2, img.h));
        var open = Bounds(img, new RectInt(img.w / 2, 0, img.w - img.w / 2, img.h));
        const int W = 32;
        float s = (float)W / closed.width;
        int ch = Mathf.RoundToInt(closed.height * s), ow = Mathf.RoundToInt(open.width * s), oh = Mathf.RoundToInt(open.height * s);
        SaveDown(img, closed, W, ch, ObjOut + "ItemChest_Closed.png");
        SaveDown(img, open, ow, oh, ObjOut + "ItemChest_Open.png");
        AssetDatabase.Refresh();
        ImportSprite(ObjOut + "ItemChest_Closed.png", new Vector2(0.5f, 0f));
        ImportSprite(ObjOut + "ItemChest_Open.png", new Vector2(0.5f, 0f));
        return $"Sprite peti biasa: tertutup {W}×{ch}, terbuka {ow}×{oh}";
    }

    // ---------- Senjata Uncommon/Rare (Tabel Data 3) ----------
    static RangedWeaponData Variant(RangedWeaponData common, WeaponRarity rarity)
    {
        string label = rarity == WeaponRarity.Uncommon ? "Uncommon" : "Rare";
        string path = $"{Root}/Data/{common.name.Replace("_Common", "")}_{label}.asset";
        var d = L<RangedWeaponData>(path);
        if (d == null) { d = Object.Instantiate(common); d.name = Path.GetFileNameWithoutExtension(path); AssetDatabase.CreateAsset(d, path); }
        else EditorUtility.CopySerialized(common, d);
        float dmg = rarity == WeaponRarity.Uncommon ? 1.15f : 1.3f;
        float mag = rarity == WeaponRarity.Uncommon ? 1.25f : 1.5f;
        float interval = rarity == WeaponRarity.Uncommon ? 1f : 0.85f;
        float range = rarity == WeaponRarity.Uncommon ? 1f : 1.1f;
        d.name = Path.GetFileNameWithoutExtension(path);
        d.rarity = rarity;
        d.weaponName = $"{common.weaponName} {label}";
        d.damagePerProjectile = GameRound.ToInt(common.damagePerProjectile * dmg);     // dibulatkan ke terdekat
        d.magazineSize = Mathf.CeilToInt(common.magazineSize * mag - 0.0001f);         // magazine dibulatkan ke atas
        d.fireInterval = common.fireInterval * interval;
        d.range = common.range * range;
        EditorUtility.SetDirty(d);
        return d;
    }

    public static string Run()
    {
        var log = new StringBuilder();
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        log.AppendLine(Sprites());

        var commons = new[] { "Weapon_Pistol_Common", "Weapon_Rifle_Common", "Weapon_Shotgun_Common" }.Select(n => L<RangedWeaponData>($"{Root}/Data/{n}.asset")).ToArray();
        var unc = commons.Select(c => Variant(c, WeaponRarity.Uncommon)).ToArray();
        var rare = commons.Select(c => Variant(c, WeaponRarity.Rare)).ToArray();
        foreach (var w in unc.Concat(rare))
            log.AppendLine($"{w.name}: damage {w.damagePerProjectile}×{w.projectilesPerShot}, magazine {w.magazineSize}, jeda {w.fireInterval:0.###}, jangkauan {w.range:0.##}");

        string lootPath = Root + "/Data/ChestLoot.asset";
        var loot = L<ChestLootData>(lootPath);
        if (loot == null) { loot = ScriptableObject.CreateInstance<ChestLootData>(); AssetDatabase.CreateAsset(loot, lootPath); }
        loot.uncommonWeapons = unc; loot.rareWeapons = rare;
        EditorUtility.SetDirty(loot);
        AssetDatabase.SaveAssets();

        // Prefab peti biasa (salin penanda [E] dari peti senjata).
        var wc = L<GameObject>(Root + "/Prefabs/Level/WeaponChest.prefab");
        var go = new GameObject("ItemChest");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = L<Sprite>(ObjOut + "ItemChest_Closed.png"); sr.sortingOrder = 2; sr.sharedMaterial = wc.GetComponent<SpriteRenderer>().sharedMaterial;
        var box = go.AddComponent<BoxCollider2D>(); box.isTrigger = true; box.size = new Vector2(1f, 0.5f); box.offset = new Vector2(0f, 0.25f);
        var prompt = Object.Instantiate(wc.transform.Find("Prompt_E").gameObject, go.transform); prompt.name = "Prompt_E";
        prompt.transform.localPosition = new Vector3(0f, 0.95f, 0f);
        var chest = go.AddComponent<ItemChest>();
        var so = new SerializedObject(chest);
        so.FindProperty("prompt").objectReferenceValue = prompt;
        so.FindProperty("area").objectReferenceValue = box;
        so.FindProperty("data").objectReferenceValue = loot;
        so.FindProperty("sprite").objectReferenceValue = sr;
        so.FindProperty("closedSprite").objectReferenceValue = L<Sprite>(ObjOut + "ItemChest_Closed.png");
        so.FindProperty("openSprite").objectReferenceValue = L<Sprite>(ObjOut + "ItemChest_Open.png");
        so.ApplyModifiedPropertiesWithoutUndo();
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, Root + "/Prefabs/Level/ItemChest.prefab");
        Object.DestroyImmediate(go);
        log.AppendLine("Prefab: Level/ItemChest ([E])");

        // Letak (LDD 1.2): S2 jalur utama, S3 atap gedung (tersembunyi), S4 dekat petunjuk, S5 ujung jalur atas (tersembunyi).
        var level = GameObject.Find("Level").transform;
        var spots = new (string seg, string id, float x, float yHint)[]
        {
            ("S2_Mutant", "PetiBiasa_S2", 60.5f, 2f),
            ("S3_GedungBertingkat", "PetiBiasa_S3", 122f, 9f),
            ("S4_PetunjukSecret", "PetiBiasa_S4", 147.5f, 2f),
            ("S5_UjianGabungan", "PetiBiasa_S5", 225.5f, 6.5f),
        };
        foreach (var (seg, id, x, yHint) in spots)
        {
            var parent = level.Find(seg);
            var old = parent.Find(id); if (old != null) Object.DestroyImmediate(old.gameObject);
            var hit = Physics2D.Raycast(new Vector2(x, yHint), Vector2.down, 12f, 1 << 6);
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            inst.name = id;
            inst.transform.position = new Vector3(x, hit.collider != null ? hit.point.y : 0f, 0f);
            var iso = new SerializedObject(inst.GetComponent<ItemChest>());
            iso.FindProperty("chestId").stringValue = id;
            iso.ApplyModifiedPropertiesWithoutUndo();
            log.AppendLine($"{id}: ({x}, {inst.transform.position.y:0.##}) di {seg}");
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        return log.ToString();
    }
}
