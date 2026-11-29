using System.Linq;
using System.Text;
using LastResistance.Bosses;
using LastResistance.Enemies;
using LastResistance.Inventory;
using LastResistance.Level;
using LastResistance.UI;
using LastResistance.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

// Revisi 29 Nov 2026 (3), permintaan tim:
// • Boss lebih tebal (HP), jeda antar serangan lebih singkat, tanda serangan sedikit lebih cepat, damage ke Rex lebih sakit.
// • Duri/reruntuhan jatuh lebih cepat dan area pemicunya lebih jauh ke depan, sehingga pemain yang terus berlari bisa kena.
// • Lubang platform bergerak S5 lebih panjang (x 192–201) dengan 2 platform: 3 lompatan (tanah → A → B → tanah).
// • Inventory: lapisan gelap selayar saat dibuka, panel diturunkan.
// • Drop item Soldier (GDD 4.3) dipasang di prefab Soldier.
public static class BuildRevisi18
{
    const string Root = "Assets/_Project";
    const string ScenePath = Root + "/Scenes/Level1_RuinedCity.unity";

    static T L<T>(string p) where T : Object => AssetDatabase.LoadAssetAtPath<T>(p);

    public static string DebrisOnly()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        string r = Debris();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        return r;
    }

    public static string All()
    {
        var log = new StringBuilder();
        log.AppendLine(Boss());
        log.AppendLine(SoldierDrops());
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        log.AppendLine(Debris());
        log.AppendLine(LongerPit());
        log.AppendLine(InventoryDim());
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        return log.ToString();
    }

    static string Boss()
    {
        var b = L<BruteData>(Root + "/Data/Boss_MutatedBrute.asset");
        b.maxHP = 480;            // 320 → 480 (×1,5)
        b.chargeDamage = 26;      // 20 → 26 (×1,3)
        b.slamDamage = 23;        // 18 → 23
        b.waveDamage = 15;        // 12 → 15
        b.grabDamage = 32;        // 25 → 32
        b.walkSpeed = 2f;         // 1,5 → 2: lebih cepat mendekat di sela serangan
        EditorUtility.SetDirty(b);
        var c = L<BossData>(Root + "/Data/Boss_Common.asset");
        c.attackCooldown = new[] { 1.2f, 0.9f, 0.6f };   // 2 / 1,5 / 1
        c.telegraphTime = new[] { 0.65f, 0.6f, 0.45f };  // 0,8 / 0,8 / 0,6
        EditorUtility.SetDirty(c);
        AssetDatabase.SaveAssets();
        return $"Boss: HP {b.maxHP}, Charge {b.chargeDamage}, Slam {b.slamDamage}, gelombang {b.waveDamage}, Grab {b.grabDamage}, jalan {b.walkSpeed}; jeda {string.Join("/", c.attackCooldown)}, tanda {string.Join("/", c.telegraphTime)}";
    }

    static string SoldierDrops()
    {
        var d = L<SoldierData>(Root + "/Data/Enemy_Soldier_RuinedCity.asset");
        d.dropWeaponChance = 0.04f;
        d.dropItemChance = 0.3f;
        d.dropWeapon = L<RangedWeaponData>(Root + "/Data/Weapon_Rifle_Common.asset");
        d.dropLoot = L<ChestLootData>(Root + "/Data/ChestLoot.asset");
        EditorUtility.SetDirty(d);
        AssetDatabase.SaveAssets();

        const string path = Root + "/Prefabs/Enemies/Soldier.prefab";
        var root = PrefabUtility.LoadPrefabContents(path);
        var drop = root.GetComponent<SoldierDrop>();
        if (drop == null) drop = root.AddComponent<SoldierDrop>();
        var so = new SerializedObject(drop);
        so.FindProperty("soldier").objectReferenceValue = root.GetComponent<Soldier>();
        so.FindProperty("data").objectReferenceValue = d;
        so.FindProperty("itemPickupPrefab").objectReferenceValue = L<GameObject>(Root + "/Prefabs/Items/ItemPickup.prefab").GetComponent<ItemPickup>();
        so.FindProperty("weaponPickupPrefab").objectReferenceValue = L<GameObject>(Root + "/Prefabs/Weapons/WeaponPickup.prefab").GetComponent<WeaponPickup>();
        so.FindProperty("catalog").objectReferenceValue = L<ItemCatalog>(AssetDatabase.GUIDToAssetPath(AssetDatabase.FindAssets("t:ItemCatalog")[0]));
        so.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
        return "Soldier: drop rifle 4%, item 30% (amunisi/medkit/granat dari ChestLoot)";
    }

    static string Debris()
    {
        int n = 0;
        foreach (var fd in Object.FindObjectsByType<FallingDebris>(FindObjectsInactive.Include))
        {
            var so = new SerializedObject(fd);
            so.FindProperty("warningTimeRange").vector2Value = new Vector2(0.2f, 1.2f); // acak tiap jatuh (awal tetap 0,8)
            so.FindProperty("fallSpeedRange").vector2Value = new Vector2(16f, 22f);    // acak tiap jatuh (awal tetap 12)
            so.ApplyModifiedPropertiesWithoutUndo();
            // Area pemicu dimulai 2,5 tile sebelum reruntuhan (sebelumnya 1 tile): pemain yang berlari terus tiba
            // di bawahnya tepat saat reruntuhan jatuh, jadi harus berhenti atau menunggu saat kerikil berjatuhan.
            var box = fd.GetComponent<BoxCollider2D>();
            box.size = new Vector2(3.5f, box.size.y);
            box.offset = new Vector2(-0.75f, box.offset.y);
            n++;
        }
        return $"Reruntuhan jatuh: {n} objek, tanda acak 0,2–1,2 s, jatuh acak 16–22 tile/s, pemicu x−2,5…x+1";
    }

    static string LongerPit()
    {
        var level = GameObject.Find("Level").transform;
        var tm = level.Find("Ground").GetComponent<Tilemap>();
        // Tepi kiri tanah sesudah lubang pindah dari kolom 200 ke 202; kolom 200–201 jadi lubang.
        for (int y = -10; y <= 12; y++)
        {
            var src = new Vector3Int(200, y, 0);
            var t = tm.GetTile(src);
            var dst = new Vector3Int(202, y, 0);
            if (t != null) { tm.SetTile(dst, t); tm.SetTileFlags(dst, TileFlags.None); tm.SetColor(dst, tm.GetColor(src)); }
            tm.SetTile(src, null);
            tm.SetTile(new Vector3Int(201, y, 0), null);
        }
        var groundGo = tm.gameObject;
        var tmc = groundGo.GetComponent<TilemapCollider2D>();
        var comp = groundGo.GetComponent<CompositeCollider2D>();
        tmc.compositeOperation = Collider2D.CompositeOperation.None;
        tmc.ProcessTilemapChanges();
        tmc.compositeOperation = Collider2D.CompositeOperation.Merge;
        tmc.ProcessTilemapChanges();
        comp.GenerateGeometry();

        var s5 = GameObject.Find("S5_UjianGabungan").transform;
        var pit = s5.Find("PitZone_S5_C");
        pit.position = new Vector3(197f, pit.position.y, 0f);
        var pc = pit.GetComponent<BoxCollider2D>(); pc.size = new Vector2(10f, pc.size.y);

        // 2 platform 3 tile bergerak bersamaan 1,5 tile, selalu berjarak 1 tile: tanah (≤192) → A → B → tanah (≥202).
        var a = s5.Find("PlatformBergerak_S5");
        a.position = new Vector3(193f, a.position.y, 0f);
        var old = s5.Find("PlatformBergerak_S5_B"); if (old != null) Object.DestroyImmediate(old.gameObject);
        var b = Object.Instantiate(a.gameObject, s5).transform;
        b.name = "PlatformBergerak_S5_B";
        b.position = new Vector3(197f, a.position.y, 0f);
        foreach (var t in new[] { a, b })
        {
            var so = new SerializedObject(t.GetComponent<MovingPlatform>());
            so.FindProperty("travel").vector2Value = new Vector2(1.5f, 0f);
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        return "Lubang S5: x 192–201 (10 tile), platform A x 193–196 ↔ 194,5–197,5, B x 197–200 ↔ 198,5–201,5";
    }

    static string InventoryDim()
    {
        var panel = Object.FindAnyObjectByType<InventoryPanel>(FindObjectsInactive.Include);
        var so = new SerializedObject(panel);
        var panelGo = (GameObject)so.FindProperty("panel").objectReferenceValue;
        var rt = (RectTransform)panelGo.transform;
        rt.anchoredPosition = new Vector2(0f, 20f); // 60 → 20: diturunkan
        var root = rt.parent;
        var old = root.Find("LayarGelap"); if (old != null) Object.DestroyImmediate(old.gameObject);
        var dim = new GameObject("LayarGelap", typeof(RectTransform), typeof(Image));
        var drt = (RectTransform)dim.transform;
        drt.SetParent(root, false);
        drt.anchorMin = Vector2.zero; drt.anchorMax = Vector2.one; drt.sizeDelta = Vector2.zero; drt.anchoredPosition = Vector2.zero;
        drt.SetAsFirstSibling(); // di belakang panel
        var img = dim.GetComponent<Image>();
        img.color = new Color(0.02f, 0.02f, 0.04f, 0.62f);
        img.raycastTarget = false;
        dim.SetActive(false);
        so.FindProperty("dimmer").objectReferenceValue = dim;
        so.FindProperty("medkit").objectReferenceValue = Object.FindAnyObjectByType<LastResistance.Player.PlayerMedkit>();
        so.ApplyModifiedPropertiesWithoutUndo();
        return "Inventory: panel y 20, LayarGelap 62%, medkit terhubung";
    }
}
