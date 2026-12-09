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

// Tahap 7c-1 revisi GDD 9 Desember 2026: isi baru Contaminated Zone tanpa scene (GDD 5.1, 5.3, 4.1, Tabel Data 3, 6, 8).
// Wild Zombie, Soldier granat (Soldier_3) + granat musuh, gas beracun (kabut dan semburan), katup, keycard, Amunisi CORE,
// data area Contaminated Zone.
public static class BuildTahap7c1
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
        s.spriteAlignment = (int)SpriteAlignment.Custom; s.spritePivot = pivot; s.spriteMeshType = SpriteMeshType.FullRect;
        ti.SetTextureSettings(s); ti.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static Color32 C(int r, int g, int b, int a = 255) => new Color32((byte)r, (byte)g, (byte)b, (byte)a);
    static readonly Color32 Clear = new Color32(0, 0, 0, 0), Dark = new Color32(24, 22, 28, 255);
    static int H(int x, int y) { unchecked { int h = x * 73856093 ^ y * 19349663; return h & 0x7fffffff; } }

    // Kabut gas 96×64 (3×2 tile): gumpalan hijau toksik tembus pandang.
    static Color32 CloudPx(int x, int y)
    {
        float v = 0f;
        foreach (var (cx, cy, r) in new[] { (18f, 18f, 16f), (46f, 26f, 20f), (76f, 18f, 16f), (32f, 40f, 14f), (62f, 44f, 14f) })
        { float dx = x - cx, dy = y - cy; v = Mathf.Max(v, 1f - Mathf.Sqrt(dx * dx + dy * dy) / r); }
        if (v <= 0f) return Clear;
        int a = Mathf.Clamp((int)(v * 220) + (H(x / 3, y / 3) % 30), 0, 200);
        return C(120, 230, 90, a);
    }
    // Semburan 32×96 (1×3 tile) dari pipa di bawah.
    static Color32 JetPx(int x, int y)
    {
        float w = 4f + y * 0.12f; float d = Mathf.Abs(x - 15.5f);
        if (d > w) return Clear;
        int a = (int)(200 * (1f - d / w) * (1f - y / 110f)) + H(x, y / 2) % 25;
        return C(150, 240, 100, Mathf.Clamp(a, 0, 220));
    }
    static Color32 WarnPx(int x, int y) => (y < 20 && Mathf.Abs(x - 15.5f) < 3 && H(x, y) % 4 == 0) ? C(200, 255, 180, 160) : Clear;
    // Pipa ventilasi 32×16 di lantai.
    static Color32 VentPx(int x, int y)
    {
        bool body = x >= 6 && x <= 25 && y <= 12;
        bool lip = x >= 3 && x <= 28 && y >= 10 && y <= 13;
        if (lip) return y == 13 ? C(120, 128, 110) : C(80, 88, 74);
        if (body) return (x == 6 || x == 25) ? Dark : C(62, 70, 58);
        return Clear;
    }
    // Katup roda 24×24: tertutup (merah) atau terbuka (hijau) di tiang.
    static Color32 ValvePx(int x, int y, bool closed)
    {
        float dx = x - 11.5f, dy = y - 15.5f, r = Mathf.Sqrt(dx * dx + dy * dy);
        bool rim = r <= 7.5f && r >= 5.5f;
        bool spoke = r < 5.5f && (Mathf.Abs(dx) < 1f || Mathf.Abs(dy) < 1f || (closed && Mathf.Abs(Mathf.Abs(dx) - Mathf.Abs(dy)) < 1f));
        bool post = x >= 10 && x <= 13 && y <= 9;
        if (rim || spoke) return closed ? C(90, 200, 90) : C(200, 60, 50);
        if (post) return C(90, 92, 100);
        return Clear;
    }
    static Color32 KeycardIcon(int x, int y)
    {
        bool card = x >= 6 && x <= 25 && y >= 9 && y <= 23;
        bool edge = card && (x == 6 || x == 25 || y == 9 || y == 23);
        bool stripe = card && y >= 18 && y <= 20;
        bool chip = x >= 9 && x <= 13 && y >= 11 && y <= 15;
        if (edge) return Dark;
        if (chip) return C(220, 190, 80);
        if (stripe) return C(40, 40, 46);
        return card ? C(110, 200, 170) : Clear;
    }
    static Color32 CoreIcon(int x, int y)
    {
        bool Shell(int a, int b, int x0) => a >= x0 && a <= x0 + 5 && b >= 5 && b <= 22;
        bool any = Shell(x, y, 8) || Shell(x, y, 17);
        bool edge = !any && (Shell(x + 1, y, 8) || Shell(x - 1, y, 8) || Shell(x, y + 1, 8) || Shell(x, y - 1, 8) || Shell(x + 1, y, 17) || Shell(x - 1, y, 17) || Shell(x, y + 1, 17) || Shell(x, y - 1, 17));
        if (y >= 25 && y <= 27 && x >= 4 && x <= 27) return C(120, 255, 240); // sinar tembus
        if (edge) return Dark;
        if (!any) return Clear;
        if (y <= 8) return C(206, 166, 70);
        return (x == 8 || x == 17) ? C(180, 255, 245) : C(40, 190, 200);
    }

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
                case Object[] arr: p.arraySize = arr.Length; for (int k = 0; k < arr.Length; k++) p.GetArrayElementAtIndex(k).objectReferenceValue = arr[k]; break;
            }
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // Tinggi badan (piksel tidak transparan) pada frame sprite, tile.
    static float BodyHeight(Sprite s)
    {
        var tex = new Texture2D(2, 2); tex.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(s)));
        int x0 = (int)s.rect.x, w = (int)s.rect.width, h = (int)s.rect.height, top = 0;
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) if (tex.GetPixel(x0 + x, y).a > 0.5f) { top = y; break; }
        Object.DestroyImmediate(tex);
        return (top + 1 - s.pivot.y) / 32f;
    }

    public static string Run()
    {
        var log = new StringBuilder();

        // ---------- Data ----------
        var zm = AssetDatabase.LoadAssetAtPath<ZombieData>(Root + "/Data/Enemy_ZombieMan.asset");
        var wz = Asset<ZombieData>(Root + "/Data/Enemy_WildZombie.asset");
        EditorUtility.CopySerialized(zm, wz); wz.name = "Enemy_WildZombie";
        wz.hpMultiplier = 2f; wz.moveSpeed = 2.5f; wz.lungeDistance = 4f; wz.telegraphTime = 0.5f; wz.attackCooldown = 1.5f; // Tabel Data 6
        wz.canRage = true; wz.rageHpFraction = 0.2f; wz.rageMoveSpeed = 3.75f; wz.rageTelegraphTime = 0.3f; wz.rageAttackCooldown = 0.8f;
        wz.lungeDuration = 0.35f; // usulan: terjangan 4 tile
        EditorUtility.SetDirty(wz);

        var sd = AssetDatabase.LoadAssetAtPath<SoldierData>(Root + "/Data/Enemy_Soldier_RuinedCity.asset");
        var sg = Asset<SoldierData>(Root + "/Data/Enemy_Soldier_Granat.asset");
        EditorUtility.CopySerialized(sd, sg); sg.name = "Enemy_Soldier_Granat";
        sg.throwsGrenades = true; sg.telegraphTime = 0.6f; sg.fireInterval = 3f; sg.sightRange = 8f; sg.patrolDistance = 0f; // Tabel Data 6
        sg.grenadeDamageMultiplier = 1.5f; sg.grenadeRadius = 2f; sg.grenadeMaxRange = 8f; sg.grenadeFlightTime = new Vector2(0.4f, 0.9f); sg.grenadeGravity = 30f;
        sg.reinforcementCount = 7; sg.maxAimAngle = 0f;
        EditorUtility.SetDirty(sg);

        var area = Asset<AreaData>(Root + "/Data/Area_ContaminatedZone.asset");
        area.areaName = "Contaminated Zone"; area.areaNumber = 3; area.touchDamage = 17; area.enemyBaseHP = 50; // GDD C.4 (n = 3)
        area.nextScene = "Final_CoreFacility"; area.nextAreaName = "The CORE Facility";
        EditorUtility.SetDirty(area);

        var hz = AssetDatabase.LoadAssetAtPath<HazardData>(Root + "/Data/HazardData.asset");
        hz.gasTickDamage = 4; hz.gasTickInterval = 0.5f; hz.gasOnTime = 2f; hz.gasOffTime = 3f; hz.gasWarnTime = 0.5f; // Tabel Data 8
        EditorUtility.SetDirty(hz);

        var iconK = Png(Root + "/Art/UI/Prototype/Icon_KeyKeycard.png", 32, 32, KeycardIcon, new Vector2(0.5f, 0.5f));
        var keycard = Asset<ItemData>(Root + "/Data/Items/Item_Key_Keycard.asset");
        keycard.itemName = "Keycard"; keycard.kind = ItemKind.Key; keycard.icon = iconK; keycard.maxStack = 1; EditorUtility.SetDirty(keycard);

        var iconC = Png(Root + "/Art/UI/Prototype/Icon_AmmoCore.png", 32, 32, CoreIcon, new Vector2(0.5f, 0.5f));
        var itemC = Asset<ItemData>(Root + "/Data/Items/Item_Ammo_Core.asset");
        itemC.itemName = "Amunisi CORE"; itemC.kind = ItemKind.Ammo; itemC.ammoType = AmmoType.Core; itemC.icon = iconC; itemC.maxStack = 60; EditorUtility.SetDirty(itemC);
        var spC = Asset<SpecialAmmoData>(Root + "/Data/SpecialAmmo_Core.asset");
        spC.ammoType = AmmoType.Core; spC.displayName = "Amunisi CORE"; spC.item = itemC; spC.tint = new Color(0.35f, 1f, 0.95f);
        spC.knockback = 0f; spC.knockbackAutomatic = 0f; spC.chainTargets = 0; spC.shockTime = 0f; spC.pierce = true; // Tabel Data 3
        EditorUtility.SetDirty(spC);
        AssetDatabase.SaveAssets();
        var catalog = AssetDatabase.LoadAssetAtPath<ItemCatalog>(Root + "/Data/Items/ItemCatalog.asset");
        itemC = AssetDatabase.LoadAssetAtPath<ItemData>(Root + "/Data/Items/Item_Ammo_Core.asset");
        if (!catalog.items.Contains(itemC)) { catalog.items = catalog.items.Append(itemC).ToArray(); EditorUtility.SetDirty(catalog); }
        AssetDatabase.SaveAssets();
        log.AppendLine("Data: Wild Zombie, Soldier granat, Area_ContaminatedZone, gas (HazardData), Keycard, Amunisi CORE");

        // ---------- Wild Zombie ----------
        string wzDir = Root + "/Art/Enemies/Zombies/Wild Zombie";
        var wzCtrl = Controller(Root + "/Animations/Zombie", "WildZombie", wzDir, "WildZombie", new[]
        {
            ("Idle", "Idle", R(9), 6f, true),
            ("Walk", "Walk", R(10), 10f, true),                              // merangkak 2,5 tile/detik
            ("Telegraph", "Attack_1", new[] { 0, 1 }, 2f / wz.telegraphTime, false),
            ("Lunge", "Jump", new[] { 1, 2, 3, 4 }, 4f / wz.lungeDuration, false), // terjangan 4 tile
            ("Death", "Dead", R(5), 10f, false),
        });
        string wzPrefab = Root + "/Prefabs/Enemies/Wild_Zombie.prefab";
        AssetDatabase.DeleteAsset(wzPrefab);
        AssetDatabase.CopyAsset(Root + "/Prefabs/Enemies/Zombie_Man.prefab", wzPrefab);
        var root = PrefabUtility.LoadPrefabContents(wzPrefab);
        root.name = "Wild_Zombie";
        var vis = root.transform.Find("Visual");
        var idle0 = Frm(wzDir + "/Idle.png", "WildZombie_Idle_0");
        vis.GetComponent<SpriteRenderer>().sprite = idle0;
        vis.GetComponent<Animator>().runtimeAnimatorController = wzCtrl;
        // Area kena badan minimal 1,8 tile agar tembakan horizontal Kai (Shot_2, laras 1,58) dan Rex (laras 1,30) tetap mengenai
        // zombie yang merangkak (usulan 9 Desember 2026). Area serang sentuh tetap 1,4 tile.
        float hgt = Mathf.Clamp(Mathf.Max(BodyHeight(idle0), 1.8f), 1f, 2f);
        var boxes = root.GetComponents<BoxCollider2D>();
        var body = boxes.First(b => !b.isTrigger); body.size = new Vector2(0.9f, hgt - 0.05f); body.offset = new Vector2(0f, hgt / 2f);
        var trig = boxes.First(b => b.isTrigger); trig.size = new Vector2(0.8f, 1.4f - 0.15f); trig.offset = new Vector2(0f, 1.4f / 2f - 0.05f);
        Set(root.GetComponent<Zombie>(), ("data", AssetDatabase.LoadAssetAtPath<ZombieData>(Root + "/Data/Enemy_WildZombie.asset")));
        PrefabUtility.SaveAsPrefabAsset(root, wzPrefab);
        PrefabUtility.UnloadPrefabContents(root);
        log.AppendLine($"Prefab Wild_Zombie: tinggi badan {hgt:0.##} tile");

        // ---------- Granat musuh ----------
        var grenadeSprite = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/Weapons/Grenade.prefab").GetComponentInChildren<SpriteRenderer>().sprite;
        var dot = Png(Proto + "Grenade_Marker.png", 16, 4, (x, y) => (Mathf.Abs(x - 7.5f) < 7.5f - Mathf.Abs(y - 1.5f) * 2f) ? C(255, 255, 255) : Clear, new Vector2(0.5f, 0f));
        var gGo = new GameObject("EnemyGrenade");
        var gsr = gGo.AddComponent<SpriteRenderer>(); gsr.sprite = grenadeSprite; gsr.sortingOrder = 12;
        var mk = new GameObject("TandaJatuh"); mk.transform.SetParent(gGo.transform, false);
        var msr = mk.AddComponent<SpriteRenderer>(); msr.sprite = dot; msr.sortingOrder = 3; msr.color = new Color(1f, 0.2f, 0.15f);
        var eg = gGo.AddComponent<EnemyGrenade>();
        Set(eg, ("marker", msr), ("explosionPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/Weapons/Explosion_Grenade.prefab")));
        PrefabUtility.SaveAsPrefabAsset(gGo, Root + "/Prefabs/Enemies/EnemyGrenade.prefab");
        Object.DestroyImmediate(gGo);

        // ---------- Soldier granat (Soldier_3) ----------
        string s3Dir = Root + "/Art/Enemies/Soldiers/Soldier_3";
        var sgCtrl = Controller(Root + "/Animations/Soldier/Craftpix", "Soldier3", s3Dir, "Soldier_3", new[]
        {
            ("Idle", "Idle", R(7), 6f, true),
            ("Walk", "Walk", R(8), 8f, true),
            ("Alert", "Idle", new[] { 0 }, 1f, true),
            ("Aim", "Grenade", new[] { 0, 1, 2, 3 }, 4f / sg.telegraphTime, false),   // menarik pin (tanda 0,6 s)
            ("Shoot", "Grenade", new[] { 4, 5, 6, 7 }, 4f / sg.shootPoseTime, false), // mengayunkan lengan
            ("Hurt", "Hurt", R(4), 20f, false),
            ("Radio", "Recharge", new[] { 2, 3, 4, 3 }, 4f, true),
            ("Death", "Dead", R(5), 10f, false),
        });
        string sgPrefab = Root + "/Prefabs/Enemies/Soldier_Granat.prefab";
        AssetDatabase.DeleteAsset(sgPrefab);
        AssetDatabase.CopyAsset(Root + "/Prefabs/Enemies/Soldier.prefab", sgPrefab);
        root = PrefabUtility.LoadPrefabContents(sgPrefab);
        root.name = "Soldier_Granat";
        vis = root.transform.Find("Visual");
        vis.GetComponent<SpriteRenderer>().sprite = Frm(s3Dir + "/Idle.png", "Soldier_3_Idle_0");
        vis.GetComponent<Animator>().runtimeAnimatorController = sgCtrl;
        root.GetComponentsInChildren<Transform>(true).First(t => t.name == "Muzzle").localPosition = new Vector3(0.3f, 1.6f, 0f); // tangan saat melempar
        var sgData = AssetDatabase.LoadAssetAtPath<SoldierData>(Root + "/Data/Enemy_Soldier_Granat.asset");
        Set(root.GetComponent<Soldier>(), ("data", sgData), ("grenadePrefab", AssetDatabase.LoadAssetAtPath<EnemyGrenade>(Root + "/Prefabs/Enemies/EnemyGrenade.prefab")));
        var drop = root.GetComponent<SoldierDrop>(); if (drop != null) Set(drop, ("data", sgData));
        PrefabUtility.SaveAsPrefabAsset(root, sgPrefab);
        PrefabUtility.UnloadPrefabContents(root);
        log.AppendLine("Prefab: EnemyGrenade, Soldier_Granat");

        // ---------- Gas ----------
        var cloud = Png(Proto + "Gas_Cloud.png", 96, 64, CloudPx, new Vector2(0f, 0f));
        var jet = Png(Proto + "Gas_Jet.png", 32, 96, JetPx, new Vector2(0.5f, 0f));
        var warn = Png(Proto + "Gas_Warn.png", 32, 24, WarnPx, new Vector2(0.5f, 0f));
        var vent = Png(Proto + "Gas_Vent.png", 32, 16, VentPx, new Vector2(0.5f, 0f));
        var unlit = AssetDatabase.FindAssets("Sprite-Unlit-Default t:Material").Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<Material>).FirstOrDefault();
        hz = AssetDatabase.LoadAssetAtPath<HazardData>(Root + "/Data/HazardData.asset");

        var cGo = new GameObject("Gas_Cloud");
        var csr = new GameObject("Kabut").AddComponent<SpriteRenderer>(); csr.transform.SetParent(cGo.transform, false); csr.sprite = cloud; csr.sortingOrder = 11;
        if (unlit != null) csr.sharedMaterial = unlit;
        var ccol = cGo.AddComponent<BoxCollider2D>(); ccol.isTrigger = true; ccol.size = new Vector2(2.8f, 1.8f); ccol.offset = new Vector2(1.5f, 0.9f);
        var gc = cGo.AddComponent<GasHazard>();
        Set(gc, ("data", hz), ("clouds", new Object[] { csr }), ("warnings", new Object[0]));
        PrefabUtility.SaveAsPrefabAsset(cGo, Root + "/Prefabs/Level/Gas_Cloud.prefab");
        Object.DestroyImmediate(cGo);

        var vGo = new GameObject("Gas_Vent");
        var vsr = new GameObject("Pipa").AddComponent<SpriteRenderer>(); vsr.transform.SetParent(vGo.transform, false); vsr.sprite = vent; vsr.sortingOrder = 4;
        var jsr = new GameObject("Semburan").AddComponent<SpriteRenderer>(); jsr.transform.SetParent(vGo.transform, false); jsr.transform.localPosition = new Vector3(0f, 0.35f, 0f); jsr.sprite = jet; jsr.sortingOrder = 11;
        var wsr = new GameObject("Desis").AddComponent<SpriteRenderer>(); wsr.transform.SetParent(vGo.transform, false); wsr.transform.localPosition = new Vector3(0f, 0.35f, 0f); wsr.sprite = warn; wsr.sortingOrder = 11;
        if (unlit != null) { jsr.sharedMaterial = unlit; wsr.sharedMaterial = unlit; }
        var vcol = vGo.AddComponent<BoxCollider2D>(); vcol.isTrigger = true; vcol.size = new Vector2(1f, 3f); vcol.offset = new Vector2(0f, 1.8f);
        var gv = vGo.AddComponent<GasHazard>();
        Set(gv, ("data", hz), ("intermittent", true), ("clouds", new Object[] { jsr }), ("warnings", new Object[] { wsr }));
        PrefabUtility.SaveAsPrefabAsset(vGo, Root + "/Prefabs/Level/Gas_Vent.prefab");
        Object.DestroyImmediate(vGo);

        Png(Proto + "Valve_Open.png", 24, 24, (x, y) => ValvePx(x, y, false), new Vector2(0.5f, 0f));
        Png(Proto + "Valve_Closed.png", 24, 24, (x, y) => ValvePx(x, y, true), new Vector2(0.5f, 0f));
        log.AppendLine("Prefab: Gas_Cloud, Gas_Vent; sprite katup");

        // Amunisi CORE masuk daftar amunisi khusus pemain.
        string playerPath = Root + "/Prefabs/Player_Rex.prefab";
        root = PrefabUtility.LoadPrefabContents(playerPath);
        Set(root.GetComponent<PlayerWeapons>(), ("specials", new Object[] {
            AssetDatabase.LoadAssetAtPath<SpecialAmmoData>(Root + "/Data/SpecialAmmo_Kejut.asset"),
            AssetDatabase.LoadAssetAtPath<SpecialAmmoData>(Root + "/Data/SpecialAmmo_Listrik.asset"),
            AssetDatabase.LoadAssetAtPath<SpecialAmmoData>(Root + "/Data/SpecialAmmo_Core.asset") }));
        PrefabUtility.SaveAsPrefabAsset(root, playerPath);
        PrefabUtility.UnloadPrefabContents(root);
        log.AppendLine("Player_Rex.specials: Kejut, Listrik, CORE");
        return log.ToString();
    }
}
