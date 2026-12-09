using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Enemies;
using LastResistance.Inventory;
using LastResistance.Level;
using LastResistance.Weapons;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Tahap 7a revisi GDD 9 Desember 2026: isi baru Abandoned Factory tanpa scene (GDD 5.1, 5.3, 4.1, Tabel Data 3, 4, 6, 8).
// Zombie Woman, Soldier cepat (Soldier_2), turret, genangan listrik, Amunisi Listrik, fuse, data area Abandoned Factory.
// Semua aset dimuat ulang dari path setelah disimpan (lihat catatan OpenScene di BuildTahap6).
public static class BuildTahap7a
{
    const string Root = "Assets/_Project";
    const string Proto = Root + "/Art/Objects/Prototype32/";

    static T Asset<T>(string path) where T : ScriptableObject
    {
        var a = AssetDatabase.LoadAssetAtPath<T>(path);
        if (a == null) { a = ScriptableObject.CreateInstance<T>(); AssetDatabase.CreateAsset(a, path); }
        return a;
    }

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
        s.spriteAlignment = (int)SpriteAlignment.Custom; s.spritePivot = pivot;
        ti.SetTextureSettings(s); ti.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static readonly Color32 Clear = new Color32(0, 0, 0, 0), Dark = new Color32(24, 22, 28, 255);

    // ---------- Gambar piksel ----------
    // Turret dinding 32×24, menghadap kiri: alas baja ke dinding kanan, laras ke kiri, lampu di atas (anak objek).
    static Color32 TurretPx(int x, int y)
    {
        var steel = new Color32(96, 104, 118, 255); var steelHi = new Color32(140, 148, 160, 255); var rust = new Color32(128, 72, 40, 255);
        bool mount = x >= 22 && x <= 31 && y >= 2 && y <= 21;
        bool head = x >= 10 && x <= 24 && y >= 6 && y <= 17;
        bool barrel = x >= 0 && x <= 11 && y >= 10 && y <= 13;
        if (barrel) return (x == 0 || y == 10 || y == 13) ? Dark : (y == 12 ? steelHi : steel);
        if (head) return (x == 10 || y == 6 || y == 17) ? Dark : ((x + y) % 7 == 0 ? rust : (y >= 15 ? steelHi : steel));
        if (mount) return (x == 22 || y == 2 || y == 21) ? Dark : ((y % 6 == 0) ? Dark : new Color32(70, 74, 84, 255));
        return Clear;
    }

    static Color32 DotPx(int x, int y, Color32 c) { float dx = x - 2.5f, dy = y - 2.5f; return dx * dx + dy * dy <= 5f ? c : Clear; }

    // Genangan 64×8 (2 tile): air gelap kebiruan.
    static Color32 PuddlePx(int x, int y)
    {
        if (y > 3) return Clear;
        bool edge = y == 3 || x <= 1 || x >= 62;
        return edge ? new Color32(40, 60, 80, 220) : new Color32(30, 48, 70, 230);
    }

    // Busur listrik 64×28: garis zig-zag cyan-putih di atas genangan.
    static Color32 ArcPx(int x, int y)
    {
        int[] path = { 3, 9, 16, 22, 14, 7, 12, 20, 25, 17, 10, 5, 13, 21, 15, 8 };
        int seg = x / 4, t = x % 4;
        float yy = Mathf.Lerp(path[seg % path.Length], path[(seg + 1) % path.Length], t / 4f);
        float d = Mathf.Abs(y - yy);
        if (d < 0.8f) return new Color32(230, 250, 255, 255);
        if (d < 1.8f) return new Color32(90, 200, 255, 200);
        return Clear;
    }

    // Percikan 64×10: titik-titik kuning sebagai tanda sebelum aktif.
    static Color32 SparkPx(int x, int y) => ((x * 13 + y * 7) % 23 == 0 && y < 8) ? new Color32(255, 230, 120, 255) : Clear;

    // Ikon 32×32: dua selongsong biru dengan petir kuning (Amunisi Listrik).
    static Color32 ListrikIcon(int x, int y)
    {
        bool Shell(int a, int b, int x0) => a >= x0 && a <= x0 + 5 && b >= 5 && b <= 22;
        bool any = Shell(x, y, 8) || Shell(x, y, 17);
        bool edge = !any && (Shell(x + 1, y, 8) || Shell(x - 1, y, 8) || Shell(x, y + 1, 8) || Shell(x, y - 1, 8) || Shell(x + 1, y, 17) || Shell(x - 1, y, 17) || Shell(x, y + 1, 17) || Shell(x, y - 1, 17));
        int[] bolt = { 16, 15, 14, 15, 16, 17, 16, 15 };
        if (y >= 23 && y <= 30 && Mathf.Abs(x - bolt[y - 23]) <= 1) return new Color32(255, 232, 90, 255);
        if (edge) return Dark;
        if (!any) return Clear;
        if (y <= 8) return new Color32(206, 166, 70, 255);
        return (x == 8 || x == 17 || x == 9 || x == 18) ? new Color32(140, 210, 255, 255) : new Color32(60, 140, 220, 255);
    }

    // Ikon fuse 32×32: tabung kaca dengan tutup logam.
    static Color32 FuseIcon(int x, int y)
    {
        bool cap = (y >= 4 && y <= 8 || y >= 23 && y <= 27) && x >= 11 && x <= 20;
        bool glass = y >= 9 && y <= 22 && x >= 12 && x <= 19;
        bool wire = glass && (x == 15 || x == 16) && y % 3 != 0;
        bool edge = !(cap || glass) && x >= 10 && x <= 21 && y >= 3 && y <= 28;
        if (wire) return new Color32(255, 200, 80, 255);
        if (cap) return (y == 4 || y == 8 || y == 23 || y == 27) ? new Color32(120, 120, 130, 255) : new Color32(180, 182, 190, 255);
        if (glass) return x == 13 ? new Color32(220, 240, 255, 230) : new Color32(150, 190, 210, 200);
        return edge ? Dark : Clear;
    }

    // ---------- Animasi ----------
    static Sprite Frm(string sheetPath, string spriteName) => AssetDatabase.LoadAllAssetsAtPath(sheetPath).OfType<Sprite>().First(s => s.name == spriteName);
    static int[] R(int n) => Enumerable.Range(0, n).ToArray();

    static AnimatorController Controller(string dir, string name, string sheetDir, string prefix, (string state, string sheet, int[] f, float fps, bool loop)[] clips)
    {
        if (!AssetDatabase.IsValidFolder(dir)) AssetDatabase.CreateFolder(Path.GetDirectoryName(dir).Replace('\\', '/'), Path.GetFileName(dir));
        string ctrlPath = $"{dir}/{name}.controller";
        AssetDatabase.DeleteAsset(ctrlPath);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
        var sm = ctrl.layers[0].stateMachine;
        foreach (var (state, sheet, f, fps, loop) in clips)
        {
            string cp = $"{dir}/{name}_{state}.anim";
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(cp);
            if (clip == null) { clip = new AnimationClip(); AssetDatabase.CreateAsset(clip, cp); }
            clip.frameRate = fps;
            var keys = new ObjectReferenceKeyframe[f.Length + 1];
            for (int i = 0; i <= f.Length; i++) keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = Frm($"{sheetDir}/{sheet}.png", $"{prefix}_{sheet}_{f[Mathf.Min(i, f.Length - 1)]}") };
            clip.ClearCurves();
            AnimationUtility.SetObjectReferenceCurve(clip, EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite"), keys);
            var st = AnimationUtility.GetAnimationClipSettings(clip); st.loopTime = loop; AnimationUtility.SetAnimationClipSettings(clip, st);
            EditorUtility.SetDirty(clip);
            var s = sm.AddState(state); s.motion = clip;
            if (state == "Idle") sm.defaultState = s;
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(ctrlPath, ImportAssetOptions.ForceUpdate);
        return AssetDatabase.LoadAssetAtPath<AnimatorController>(ctrlPath);
    }

    static void Set(Object target, params (string prop, object value)[] values)
    {
        var so = new SerializedObject(target);
        foreach (var (prop, value) in values)
        {
            var p = so.FindProperty(prop) ?? throw new System.Exception($"{target.GetType().Name}.{prop} tidak ada");
            switch (value)
            {
                case Object o: p.objectReferenceValue = o; break;
                case bool b: p.boolValue = b; break;
                case int i: p.intValue = i; break;
                case Object[] arr: p.arraySize = arr.Length; for (int k = 0; k < arr.Length; k++) p.GetArrayElementAtIndex(k).objectReferenceValue = arr[k]; break;
            }
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static Vector2 Muzzle(Sprite s)
    {
        var tex = new Texture2D(2, 2); tex.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(s)));
        int x0 = (int)s.rect.x, w = (int)s.rect.width, h = (int)s.rect.height, bx = -1, by = 0;
        for (int x = w - 1; x >= 0 && bx < 0; x--) for (int y = 0; y < h; y++) if (tex.GetPixel(x0 + x, y).a > 0.5f) { bx = x; by = y; break; }
        Object.DestroyImmediate(tex);
        return new Vector2((bx + 1 - s.pivot.x) / 32f, (by + 0.5f - s.pivot.y) / 32f);
    }

    public static string Run()
    {
        var log = new StringBuilder();

        // ---------- Data ----------
        var zm = AssetDatabase.LoadAssetAtPath<ZombieData>(Root + "/Data/Enemy_ZombieMan.asset");
        var zw = Asset<ZombieData>(Root + "/Data/Enemy_ZombieWoman.asset");
        EditorUtility.CopySerialized(zm, zw);
        zw.name = "Enemy_ZombieWoman"; zw.hpMultiplier = 1f; zw.moveSpeed = 4f; zw.canRage = false; // GDD 5.1, Tabel Data 6
        EditorUtility.SetDirty(zw);

        var sd = AssetDatabase.LoadAssetAtPath<SoldierData>(Root + "/Data/Enemy_Soldier_RuinedCity.asset");
        var sf = Asset<SoldierData>(Root + "/Data/Enemy_Soldier_Cepat.asset");
        EditorUtility.CopySerialized(sd, sf);
        sf.name = "Enemy_Soldier_Cepat"; sf.bulletSpeed = 9f; sf.fireInterval = 1.2f; sf.reinforcementCount = 6; sf.maxAimAngle = 0f; // Tabel Data 6, GDD 5.1
        EditorUtility.SetDirty(sf);

        var hz = Asset<HazardData>(Root + "/Data/HazardData.asset"); // nilai bawaan = Tabel Data 8
        EditorUtility.SetDirty(hz);

        var area = Asset<AreaData>(Root + "/Data/Area_AbandonedFactory.asset");
        area.areaName = "Abandoned Factory"; area.areaNumber = 2; area.touchDamage = 14; area.enemyBaseHP = 40; // GDD C.4 (n = 2)
        area.nextScene = "Level3_ContaminatedZone"; area.nextAreaName = "Contaminated Zone";
        EditorUtility.SetDirty(area);

        var iconL = Png(Root + "/Art/UI/Prototype/Icon_AmmoListrik.png", 32, 32, ListrikIcon, new Vector2(0.5f, 0.5f));
        var itemL = Asset<ItemData>(Root + "/Data/Items/Item_Ammo_Listrik.asset");
        itemL.itemName = "Amunisi Listrik"; itemL.kind = ItemKind.Ammo; itemL.ammoType = AmmoType.Listrik; itemL.icon = iconL; itemL.maxStack = 60;
        EditorUtility.SetDirty(itemL);
        var spL = Asset<SpecialAmmoData>(Root + "/Data/SpecialAmmo_Listrik.asset");
        spL.ammoType = AmmoType.Listrik; spL.displayName = "Amunisi Listrik"; spL.item = itemL; spL.tint = new Color(0.5f, 0.85f, 1f);
        spL.knockback = 0f; spL.knockbackAutomatic = 0f;
        spL.chainTargets = 2; spL.chainRange = 3f; spL.chainDamage = 15; spL.chainCooldownAutomatic = 0.6f; spL.shockTime = 3f; // Tabel Data 3
        EditorUtility.SetDirty(spL);

        var iconF = Png(Root + "/Art/UI/Prototype/Icon_KeyFuse.png", 32, 32, FuseIcon, new Vector2(0.5f, 0.5f));
        var fuse = Asset<ItemData>(Root + "/Data/Items/Item_Key_Fuse.asset");
        fuse.itemName = "Fuse"; fuse.kind = ItemKind.Key; fuse.icon = iconF; fuse.maxStack = 1;
        EditorUtility.SetDirty(fuse);
        AssetDatabase.SaveAssets();

        var catalog = AssetDatabase.LoadAssetAtPath<ItemCatalog>(Root + "/Data/Items/ItemCatalog.asset");
        itemL = AssetDatabase.LoadAssetAtPath<ItemData>(Root + "/Data/Items/Item_Ammo_Listrik.asset");
        if (!catalog.items.Contains(itemL)) { catalog.items = catalog.items.Append(itemL).ToArray(); EditorUtility.SetDirty(catalog); }
        AssetDatabase.SaveAssets();
        log.AppendLine("Data: Enemy_ZombieWoman, Enemy_Soldier_Cepat, HazardData, Area_AbandonedFactory, Amunisi Listrik, Fuse");

        // ---------- Zombie Woman ----------
        string zwDir = Root + "/Art/Enemies/Zombies/Zombie Woman";
        var zwCtrl = Controller(Root + "/Animations/Zombie", "ZombieWoman", zwDir, "ZombieWoman", new[]
        {
            ("Idle", "Idle", R(5), 6f, true),
            ("Walk", "Walk", R(7), 13f, true),                                 // 4 tile/detik, sedikit lebih cepat dari Zombie Man
            ("Telegraph", "Attack_1", new[] { 0, 1 }, 2f / zw.telegraphTime, false),
            ("Lunge", "Attack_1", new[] { 2, 3 }, 2f / zw.lungeDuration, false),
            ("Death", "Dead", R(5), 10f, false),
        });
        string zwPrefab = Root + "/Prefabs/Enemies/Zombie_Woman.prefab";
        AssetDatabase.DeleteAsset(zwPrefab);
        AssetDatabase.CopyAsset(Root + "/Prefabs/Enemies/Zombie_Man.prefab", zwPrefab);
        var root = PrefabUtility.LoadPrefabContents(zwPrefab);
        root.name = "Zombie_Woman";
        var vis = root.transform.Find("Visual");
        vis.GetComponent<SpriteRenderer>().sprite = Frm(zwDir + "/Idle.png", "ZombieWoman_Idle_0");
        vis.GetComponent<Animator>().runtimeAnimatorController = zwCtrl;
        Set(root.GetComponent<Zombie>(), ("data", AssetDatabase.LoadAssetAtPath<ZombieData>(Root + "/Data/Enemy_ZombieWoman.asset")));
        PrefabUtility.SaveAsPrefabAsset(root, zwPrefab);
        PrefabUtility.UnloadPrefabContents(root);

        // ---------- Soldier cepat (Soldier_2) ----------
        string s2Dir = Root + "/Art/Enemies/Soldiers/Soldier_2";
        var sfCtrl = Controller(Root + "/Animations/Soldier/Craftpix", "Soldier2", s2Dir, "Soldier_2", new[]
        {
            ("Idle", "Idle", R(9), 6f, true),
            ("Walk", "Walk", R(8), 8f, true),
            ("Alert", "Shot_1", new[] { 0 }, 1f, true),
            ("Aim", "Shot_1", new[] { 0 }, 1f, true),
            ("Shoot", "Shot_1", new[] { 1, 2, 3 }, 3f / sf.shootPoseTime, false),
            ("Hurt", "Hurt", R(3), 15f, false),
            ("Radio", "Recharge", new[] { 2, 3, 4, 3 }, 4f, true),
            ("Death", "Dead", R(4), 10f, false),
        });
        string sfPrefab = Root + "/Prefabs/Enemies/Soldier_Cepat.prefab";
        AssetDatabase.DeleteAsset(sfPrefab);
        AssetDatabase.CopyAsset(Root + "/Prefabs/Enemies/Soldier.prefab", sfPrefab);
        root = PrefabUtility.LoadPrefabContents(sfPrefab);
        root.name = "Soldier_Cepat";
        vis = root.transform.Find("Visual");
        vis.GetComponent<SpriteRenderer>().sprite = Frm(s2Dir + "/Idle.png", "Soldier_2_Idle_0");
        vis.GetComponent<Animator>().runtimeAnimatorController = sfCtrl;
        var m = Muzzle(Frm(s2Dir + "/Shot_1.png", "Soldier_2_Shot_1_0"));
        root.GetComponentsInChildren<Transform>(true).First(t => t.name == "Muzzle").localPosition = new Vector3(m.x, m.y, 0f);
        var sfData = AssetDatabase.LoadAssetAtPath<SoldierData>(Root + "/Data/Enemy_Soldier_Cepat.asset");
        Set(root.GetComponent<Soldier>(), ("data", sfData));
        var drop = root.GetComponent<SoldierDrop>(); if (drop != null) Set(drop, ("data", sfData));
        PrefabUtility.SaveAsPrefabAsset(root, sfPrefab);
        PrefabUtility.UnloadPrefabContents(root);
        log.AppendLine($"Prefab: Zombie_Woman, Soldier_Cepat (ujung laras {m.x:0.##}, {m.y:0.##})");

        // ---------- Turret ----------
        var tSprite = Png(Proto + "Turret_Wall.png", 32, 24, TurretPx, new Vector2(1f, 0.5f));
        var red = Png(Proto + "Turret_Light.png", 6, 6, (x, y) => DotPx(x, y, new Color32(255, 50, 40, 255)), new Vector2(0.5f, 0.5f));
        var tGo = new GameObject("Turret") { layer = 8 };
        var tsr = tGo.AddComponent<SpriteRenderer>(); tsr.sprite = tSprite; tsr.sortingOrder = 6;
        var tcol = tGo.AddComponent<BoxCollider2D>(); tcol.size = new Vector2(1f, 0.75f); tcol.offset = new Vector2(-0.5f, 0f);
        var light = new GameObject("LampuMerah") { layer = 8 }; light.transform.SetParent(tGo.transform, false);
        light.transform.localPosition = new Vector3(-0.45f, 0.45f, 0f);
        var lsr = light.AddComponent<SpriteRenderer>(); lsr.sprite = red; lsr.sortingOrder = 7; lsr.enabled = false;
        var muzzle = new GameObject("Muzzle"); muzzle.transform.SetParent(tGo.transform, false); muzzle.transform.localPosition = new Vector3(-1.05f, -0.1f, 0f);
        var turret = tGo.AddComponent<Turret>();
        Set(turret, ("data", AssetDatabase.LoadAssetAtPath<HazardData>(Root + "/Data/HazardData.asset")), ("body", tsr), ("warnLight", lsr), ("muzzle", muzzle.transform),
            ("bulletPrefab", AssetDatabase.LoadAssetAtPath<EnemyBullet>(Root + "/Prefabs/Enemies/EnemyBullet_Soldier.prefab")));
        var tso = new SerializedObject(turret); tso.FindProperty("sightBlockers").intValue = 1 << 6; tso.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.SaveAsPrefabAsset(tGo, Root + "/Prefabs/Level/Turret.prefab");
        Object.DestroyImmediate(tGo);

        // ---------- Genangan listrik (2 tile) ----------
        var puddle = Png(Proto + "Electric_Puddle.png", 64, 8, PuddlePx, new Vector2(0f, 0f));
        var arc = Png(Proto + "Electric_Arc.png", 64, 28, ArcPx, new Vector2(0f, 0f));
        var spark = Png(Proto + "Electric_Spark.png", 64, 10, SparkPx, new Vector2(0f, 0f));
        var eGo = new GameObject("Electric_Puddle");
        var esr = eGo.AddComponent<SpriteRenderer>(); esr.sprite = puddle; esr.sortingOrder = 2;
        var ecol = eGo.AddComponent<BoxCollider2D>(); ecol.isTrigger = true; ecol.size = new Vector2(2f, 0.6f); ecol.offset = new Vector2(1f, 0.3f);
        var aGo = new GameObject("Busur"); aGo.transform.SetParent(eGo.transform, false);
        var asr = aGo.AddComponent<SpriteRenderer>(); asr.sprite = arc; asr.sortingOrder = 8;
        var spGo = new GameObject("Percikan"); spGo.transform.SetParent(eGo.transform, false);
        var ssr = spGo.AddComponent<SpriteRenderer>(); ssr.sprite = spark; ssr.sortingOrder = 8; ssr.enabled = false;
        var unlit = AssetDatabase.FindAssets("Sprite-Unlit-Default t:Material").Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<Material>).FirstOrDefault();
        if (unlit != null) { asr.sharedMaterial = unlit; ssr.sharedMaterial = unlit; } // listrik memancarkan cahaya (tidak diredupkan malam)
        var eh = eGo.AddComponent<ElectricHazard>();
        Set(eh, ("data", AssetDatabase.LoadAssetAtPath<HazardData>(Root + "/Data/HazardData.asset")), ("arcs", new Object[] { asr }), ("sparks", new Object[] { ssr }));
        PrefabUtility.SaveAsPrefabAsset(eGo, Root + "/Prefabs/Level/Electric_Puddle.prefab");
        Object.DestroyImmediate(eGo);
        log.AppendLine("Prefab: Turret, Electric_Puddle");

        // Amunisi Listrik masuk daftar amunisi khusus pemain (untuk berganti jenis dengan tombol 3).
        string playerPath = Root + "/Prefabs/Player_Rex.prefab";
        root = PrefabUtility.LoadPrefabContents(playerPath);
        Set(root.GetComponent<PlayerWeapons>(), ("specials", new Object[] {
            AssetDatabase.LoadAssetAtPath<SpecialAmmoData>(Root + "/Data/SpecialAmmo_Kejut.asset"),
            AssetDatabase.LoadAssetAtPath<SpecialAmmoData>(Root + "/Data/SpecialAmmo_Listrik.asset") }));
        PrefabUtility.SaveAsPrefabAsset(root, playerPath);
        PrefabUtility.UnloadPrefabContents(root);
        log.AppendLine("Player_Rex.specials: Kejut, Listrik");
        return log.ToString();
    }
}
