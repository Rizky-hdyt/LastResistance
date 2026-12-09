using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Inventory;
using LastResistance.Player;
using LastResistance.UI;
using LastResistance.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Tahap 4a revisi GDD 9 Desember 2026: amunisi khusus di slot 2 (GDD 4.1, Tabel Data 3 dan 4).
// - Item_Ammo_Kejut (satu slot storage) + ikon, SpecialAmmo_Kejut (dorong 3 tile, rifle 1 tile, berhenti 0,6 s).
// - Rex: specialAmmoRounds 18. Prefab Player_Rex: daftar amunisi khusus.
// - HUD Ruined City: label nama senjata + tingkat / nama amunisi khusus di atas angka amunisi (GDD 6.5).
public static class BuildTahap4a
{
    const string Root = "Assets/_Project";

    static Sprite SavePng(string path, int w, int h, System.Func<int, int, Color32> px)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) tex.SetPixel(x, y, px(x, y));
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path);
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = 32; ti.filterMode = FilterMode.Point; ti.textureCompression = TextureImporterCompression.Uncompressed; ti.mipmapEnabled = false;
        ti.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    // Ikon 32×32: dua selongsong shotgun oranye dengan alas kuningan dan percikan kejut kuning (usulan).
    static Color32 KejutIcon(int x, int y)
    {
        var clear = new Color32(0, 0, 0, 0); var dark = new Color32(28, 22, 26, 255);
        var shell = new Color32(222, 118, 40, 255); var shellHi = new Color32(250, 170, 80, 255);
        var brass = new Color32(206, 166, 70, 255); var spark = new Color32(255, 232, 90, 255);
        bool Shell(int a, int b, int x0) => a >= x0 && a <= x0 + 5 && b >= 5 && b <= 22;
        bool inS1 = Shell(x, y, 8), inS2 = Shell(x, y, 17);
        bool any = inS1 || inS2;
        bool edge = !any && (Shell(x + 1, y, 8) || Shell(x - 1, y, 8) || Shell(x, y + 1, 8) || Shell(x, y - 1, 8)
                          || Shell(x + 1, y, 17) || Shell(x - 1, y, 17) || Shell(x, y + 1, 17) || Shell(x, y - 1, 17));
        bool sparkPx = (y == 26 && (x == 11 || x == 20)) || (y == 27 && (x == 10 || x == 12 || x == 19 || x == 21)) ||
                       (y == 28 && (x == 11 || x == 20)) || (y == 25 && (x == 15 || x == 16)) || (y == 26 && x == 15) || (y == 27 && x == 16);
        if (sparkPx) return spark;
        if (edge) return dark;
        if (!any) return clear;
        if (y <= 8) return brass;
        int lx = inS1 ? x - 8 : x - 17;
        return lx <= 1 ? shellHi : shell;
    }

    public static string Run()
    {
        var log = new StringBuilder();
        var icon = SavePng(Root + "/Art/UI/Prototype/Icon_AmmoKejut.png", 32, 32, KejutIcon);

        string itemPath = Root + "/Data/Items/Item_Ammo_Kejut.asset";
        var item = AssetDatabase.LoadAssetAtPath<ItemData>(itemPath);
        if (item == null) { item = ScriptableObject.CreateInstance<ItemData>(); AssetDatabase.CreateAsset(item, itemPath); }
        item.itemName = "Amunisi Kejut"; item.kind = ItemKind.Ammo; item.ammoType = AmmoType.Kejut; item.icon = icon; item.maxStack = 60;
        EditorUtility.SetDirty(item);

        string spPath = Root + "/Data/SpecialAmmo_Kejut.asset";
        var sp = AssetDatabase.LoadAssetAtPath<SpecialAmmoData>(spPath);
        if (sp == null) { sp = ScriptableObject.CreateInstance<SpecialAmmoData>(); AssetDatabase.CreateAsset(sp, spPath); }
        sp.ammoType = AmmoType.Kejut; sp.displayName = "Amunisi Kejut"; sp.item = item; sp.tint = new Color(1f, 0.72f, 0.3f);
        sp.knockback = 3f; sp.knockbackAutomatic = 1f; sp.stunTime = 0.6f; sp.pushDuration = 0.15f; // Tabel Data 3
        EditorUtility.SetDirty(sp);

        var catalog = AssetDatabase.LoadAssetAtPath<ItemCatalog>(Root + "/Data/Items/ItemCatalog.asset");
        if (!catalog.items.Contains(item)) { catalog.items = catalog.items.Append(item).ToArray(); EditorUtility.SetDirty(catalog); }

        var rex = AssetDatabase.LoadAssetAtPath<CharacterData>(Root + "/Data/Character_Rex.asset");
        rex.specialAmmoRounds = 18; // Tabel Data 4
        EditorUtility.SetDirty(rex);
        AssetDatabase.SaveAssets();
        // Muat ulang dari disk agar rujukan di prefab dan scene memakai objek aset yang tersimpan.
        item = AssetDatabase.LoadAssetAtPath<ItemData>(itemPath);
        sp = AssetDatabase.LoadAssetAtPath<SpecialAmmoData>(spPath);

        string prefabPath = Root + "/Prefabs/Player_Rex.prefab";
        var root = PrefabUtility.LoadPrefabContents(prefabPath);
        var so = new SerializedObject(root.GetComponent<PlayerWeapons>());
        var arr = so.FindProperty("specials"); arr.arraySize = 1; arr.GetArrayElementAtIndex(0).objectReferenceValue = sp;
        so.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        PrefabUtility.UnloadPrefabContents(root);
        log.AppendLine("Item_Ammo_Kejut + SpecialAmmo_Kejut, katalog, Rex 18 peluru, Player_Rex.specials");

        // HUD: label di atas angka amunisi.
        var scene = EditorSceneManager.OpenScene(Root + "/Scenes/Level1_RuinedCity.unity", OpenSceneMode.Single);
        var hud = Object.FindAnyObjectByType<HUD>(FindObjectsInactive.Include);
        var hso = new SerializedObject(hud);
        var ammoText = (Text)hso.FindProperty("ammoText").objectReferenceValue;
        var old = ammoText.transform.parent.Find("LabelSenjata");
        if (old != null) Object.DestroyImmediate(old.gameObject);
        var label = Object.Instantiate(ammoText.gameObject, ammoText.transform.parent);
        label.name = "LabelSenjata";
        var lrt = (RectTransform)label.transform;
        var art = (RectTransform)ammoText.transform;
        lrt.anchoredPosition = new Vector2(4f, ((RectTransform)ammoText.transform.parent).rect.height + 3f); // di atas kotak senjata
        var lt = label.GetComponent<Text>();
        lt.fontSize = Mathf.Max(8, Mathf.RoundToInt(ammoText.fontSize * 0.6f));
        lt.horizontalOverflow = HorizontalWrapMode.Overflow;
        lt.text = "SHOTGUN COMMON";
        hso.FindProperty("weaponLabel").objectReferenceValue = lt;
        hso.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.AppendLine($"HUD: LabelSenjata di {lrt.anchoredPosition}, ukuran huruf {lt.fontSize} (amunisi {art.anchoredPosition}, {ammoText.fontSize})");
        return log.ToString();
    }
}
