using System.Collections.Generic;
using System.Linq;
using System.Text;
using LastResistance.Bosses;
using LastResistance.Enemies;
using LastResistance.Level;
using LastResistance.Meta;
using LastResistance.Player;
using LastResistance.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Revisi 13 Desember 2026 malam (permintaan tim):
// 1. Rex memakai rifle (sesuai senjata di sprite ronde 2), bukan shotgun. Angka rifle dari Tabel Data 3, amunisi khusus 60 peluru
//    (2 magazine rifle, Tabel Data 4).
// 2. Musuh hanya 2 jenis dulu, sprite baru: Zombie (Zombie_Man) dan Soldier. Zombie Woman, Wild Zombie, Soldier cepat, dan Soldier
//    granat di Level 1–3 dan Final diganti Zombie_Man/Soldier di posisi yang sama. Prefab dan animasi varian serta sprite craftpix
//    dihapus. Data angka varian (Enemy_ZombieWoman dan lain-lain) disimpan agar mudah dipakai lagi.
// 3. NPC penyintas dihapus dari Level 1–3 (sprite craftpix Raider_3). NPC baru dibuat tim nanti; script NPC tetap.
// 4. Mekanisme pintu dari map lama dihapus dari Level 1–3 (beda art): tuas + barikade awal Level 1, gerbang berkunci mall,
//    panel fuse + gerbang arena Level 2, pintu keycard + katup + gerbang Level 3. Pintu keluar Level 2 dibuka saat Sang Jagal kalah,
//    pintu keluar Level 3 langsung terbuka (boss Level 3 belum ada).
// Jalankan sesudah BuildRuangRahasia. Bisa dijalankan ulang (yang sudah diganti atau dihapus dilewati).
public static class BuildDuaMusuhRifle
{
    const string Root = "Assets/_Project";
    static readonly StringBuilder log = new StringBuilder();

    static readonly Dictionary<string, (string basePrefab, string prefix)> Variants = new Dictionary<string, (string, string)>
    {
        { "Zombie_Woman", ("Zombie_Man", "ZombieMan_W") },
        { "Wild_Zombie", ("Zombie_Man", "ZombieMan_L") },
        { "Soldier_Cepat", ("Soldier", "Soldier_C") },
        { "Soldier_Granat", ("Soldier", "Soldier_G") },
    };
    static readonly string[] OldNamePrefixes = { "ZombieWoman_", "WildZombie_", "SoldierCepat_", "SoldierGranat_" };

    public static string Run()
    {
        log.Clear();
        Rifle();
        foreach (var scene in new[] { "Level1_RuinedCity", "Level2_Factory", "Level3_ContaminatedZone", "Final_CoreFacility" })
            Scene(scene);
        Catalog();
        DeleteCraftpix();
        AssetDatabase.SaveAssets();
        return log.ToString();
    }

    // ---------- 1. Rifle ----------

    static void Rifle()
    {
        var rex = AssetDatabase.LoadAssetAtPath<CharacterData>(Root + "/Data/Character_Rex.asset");
        var shotgun = AssetDatabase.LoadAssetAtPath<RangedWeaponData>(Root + "/Data/Weapon_Shotgun_Common.asset");
        var rifles = new[] { "Common", "Uncommon", "Rare" }
            .Select(r => AssetDatabase.LoadAssetAtPath<RangedWeaponData>($"{Root}/Data/Weapon_Rifle_{r}.asset")).ToArray();
        foreach (var w in rifles)
        {
            // Ujung laras 5 pose dari frame kilatan sprite Rex (dihitung BuildSpriteRonde2), sama untuk senjata apa pun yang dipegang.
            w.aimMuzzles = (Vector2[])shotgun.aimMuzzles.Clone();
            EditorUtility.SetDirty(w);
        }
        rex.weaponLevels = rifles;
        rex.specialAmmoRounds = 60;
        EditorUtility.SetDirty(rex);
        log.AppendLine($"Rex: senjata {string.Join("/", rifles.Select(r => r.name))}, damage {rifles[0].damagePerProjectile}, jeda {rifles[0].fireInterval}, " +
                       $"magazine {rifles[0].magazineSize}, otomatis {rifles[0].automatic}; amunisi khusus {rex.specialAmmoRounds}");
    }

    // ---------- 2–4. Scene ----------

    static void Scene(string name)
    {
        var scene = EditorSceneManager.OpenScene($"{Root}/Scenes/{name}.unity", OpenSceneMode.Single);
        bool level = name.StartsWith("Level");
        log.AppendLine("== " + name);

        if (level)
        {
            var doomed = new HashSet<GameObject>();
            foreach (var npc in All<NpcSurvivor>()) doomed.Add(npc.gameObject);
            foreach (var lever in All<Lever>()) { doomed.Add(lever.gameObject); AddRef(doomed, lever, "gate"); }
            foreach (var g in All<LeverGroupGate>()) { doomed.Add(g.gameObject); AddRef(doomed, g, "gate"); }
            foreach (var g in All<KeyGate>())
            {
                doomed.Add(g.gameObject); AddRef(doomed, g, "gate");
                var parts = new SerializedObject(g).FindProperty("poweredParts");
                if (parts != null)
                    for (int i = 0; i < parts.arraySize; i++)
                        if (parts.GetArrayElementAtIndex(i).objectReferenceValue is Component c) doomed.Add(c.gameObject);
                        else if (parts.GetArrayElementAtIndex(i).objectReferenceValue is GameObject go) doomed.Add(go);
            }
            // Gerbang arena boss dan gerbang Secret Mission tidak pernah dirujuk tuas/kunci, jadi tetap.
            foreach (var go in doomed.Where(g => g != null).ToList())
            {
                log.AppendLine($"  hapus {Path(go.transform)}");
                Object.DestroyImmediate(go);
            }
            ClearMissing();

            if (name == "Level2_Factory")
            {
                var arena = Object.FindAnyObjectByType<BossArena>(FindObjectsInactive.Include);
                var exit = Object.FindObjectsByType<AreaExit>(FindObjectsInactive.Include).FirstOrDefault(e => e.name == "PintuKeluar_Area2");
                SetRef(arena, "areaExit", exit);
                log.AppendLine($"  {arena.name}: pintu keluar area dibuka saat boss kalah → {exit?.name}");
            }
            if (name == "Level3_ContaminatedZone")
            {
                foreach (var e in Object.FindObjectsByType<AreaExit>(FindObjectsInactive.Include))
                {
                    var so = new SerializedObject(e); so.FindProperty("unlocked").boolValue = true; so.ApplyModifiedPropertiesWithoutUndo();
                    log.AppendLine($"  {e.name}: langsung terbuka");
                }
            }

            // Tilemap Ground map lama sudah kosong, tetapi bentuk CompositeCollider2D-nya tersimpan basi (tidak dibuat ulang saat tile
            // dihapus): lantai tak terlihat di y 0 menahan pemain yang jatuh ke lubang map baru. Bentuknya dibuat ulang dari tilemap.
            var ground = GameObject.Find("Level/Ground");
            var tm = ground != null ? ground.GetComponent<UnityEngine.Tilemaps.Tilemap>() : null;
            var cc = ground != null ? ground.GetComponent<CompositeCollider2D>() : null;
            if (tm != null && cc != null)
            {
                tm.CompressBounds();
                int before = cc.pathCount;
                // GenerateGeometry saja tidak membuang bentuk basi; mengganti compositeOperation memaksa sumbernya dibaca ulang.
                var tc = ground.GetComponent<UnityEngine.Tilemaps.TilemapCollider2D>();
                if (tc != null) { tc.compositeOperation = Collider2D.CompositeOperation.None; tc.compositeOperation = Collider2D.CompositeOperation.Merge; }
                cc.GenerateGeometry();
                log.AppendLine($"  Ground: {tm.GetUsedTilesCount()} tile, bentuk collider lama {before} → {cc.pathCount}");
            }
        }

        SwapEnemies(scene);

        foreach (var sq in All<SoldierSquad>())
        {
            var so = new SerializedObject(sq);
            var pf = so.FindProperty("reinforcementPrefab");
            var basePrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{Root}/Prefabs/Enemies/Soldier.prefab");
            if (pf.objectReferenceValue != null && pf.objectReferenceValue.name != "Soldier")
                pf.objectReferenceValue = pf.objectReferenceValue is Component ? basePrefab.GetComponent<Soldier>() : (Object)basePrefab;
            var data = so.FindProperty("data");
            if (data.objectReferenceValue != null && data.objectReferenceValue.name != "Enemy_Soldier_RuinedCity")
                data.objectReferenceValue = AssetDatabase.LoadAssetAtPath<SoldierData>($"{Root}/Data/Enemy_Soldier_RuinedCity.asset");
            so.ApplyModifiedPropertiesWithoutUndo();
            log.AppendLine($"  {sq.name}: bantuan {pf.objectReferenceValue?.name}, data {data.objectReferenceValue?.name}");
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static void SwapEnemies(UnityEngine.SceneManagement.Scene scene)
    {
        var map = new Dictionary<Object, Object>();
        var olds = new List<GameObject>();
        foreach (var go in Resources.FindObjectsOfTypeAll<GameObject>())
        {
            if (go.scene != scene || !PrefabUtility.IsOutermostPrefabInstanceRoot(go)) continue;
            var src = PrefabUtility.GetCorrespondingObjectFromSource(go);
            string key = src != null ? src.name : null;
            if (key == null || !Variants.ContainsKey(key)) continue;
            var (baseName, prefix) = Variants[key];
            var basePrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{Root}/Prefabs/Enemies/{baseName}.prefab");
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(basePrefab, scene);
            inst.transform.SetParent(go.transform.parent, false);
            inst.transform.SetSiblingIndex(go.transform.GetSiblingIndex());
            inst.transform.SetPositionAndRotation(go.transform.position, go.transform.rotation);
            string suffix = go.name;
            foreach (var p in OldNamePrefixes) if (suffix.StartsWith(p)) { suffix = suffix.Substring(p.Length); break; }
            inst.name = prefix + suffix;
            inst.SetActive(go.activeSelf);

            var oldSoldier = go.GetComponent<Soldier>();
            if (oldSoldier != null)
            {
                int facing = new SerializedObject(oldSoldier).FindProperty("startFacing").intValue;
                var so = new SerializedObject(inst.GetComponent<Soldier>());
                so.FindProperty("startFacing").intValue = facing;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            // Peta rujukan: GameObject, Transform, dan komponen dengan jalur anak dan tipe yang sama.
            foreach (var t in go.GetComponentsInChildren<Transform>(true))
            {
                string rel = RelPath(go.transform, t);
                var nt = rel == "" ? inst.transform : inst.transform.Find(rel);
                if (nt == null) continue;
                map[t.gameObject] = nt.gameObject;
                foreach (var c in t.GetComponents<Component>())
                {
                    if (c == null) continue;
                    var nc = nt.GetComponent(c.GetType());
                    if (nc != null) map[c] = nc;
                }
            }
            olds.Add(go);
            log.AppendLine($"  {go.name} ({key}) → {inst.name} ({baseName}) di {(Vector2)go.transform.position}");
        }
        if (olds.Count == 0) return;

        // Alihkan semua rujukan di scene (kelompok Soldier, penjaga Secret Mission, dan lain-lain) ke musuh pengganti.
        int redirected = 0;
        var oldSet = new HashSet<GameObject>(olds.SelectMany(o => o.GetComponentsInChildren<Transform>(true)).Select(t => t.gameObject));
        foreach (var go in Resources.FindObjectsOfTypeAll<GameObject>())
        {
            if (go.scene != scene || oldSet.Contains(go)) continue;
            foreach (var c in go.GetComponents<Component>())
            {
                if (c == null || c is Transform) continue; // daftar anak Transform diatur Unity sendiri
                var so = new SerializedObject(c);
                var it = so.GetIterator();
                bool changed = false;
                while (it.Next(true))
                {
                    if (it.propertyType != SerializedPropertyType.ObjectReference || it.objectReferenceValue == null) continue;
                    if (!map.TryGetValue(it.objectReferenceValue, out var nv)) continue;
                    it.objectReferenceValue = nv; changed = true; redirected++;
                    log.AppendLine($"    rujukan {c.GetType().Name} {Path(c.transform)}.{it.propertyPath} dialihkan");
                }
                if (changed) so.ApplyModifiedPropertiesWithoutUndo();
            }
        }
        foreach (var o in olds) Object.DestroyImmediate(o);
        log.AppendLine($"  {olds.Count} musuh diganti, {redirected} rujukan dialihkan");
    }

    /// <summary>Elemen array yang menunjuk objek terhapus dikosongkan dari array (misalnya poweredParts, kelompok).</summary>
    static void ClearMissing()
    {
        foreach (var mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include))
        {
            if (mb == null) continue;
            var so = new SerializedObject(mb);
            var it = so.GetIterator();
            while (it.Next(true))
                if (it.propertyType == SerializedPropertyType.ObjectReference && it.objectReferenceValue == null && it.objectReferenceEntityIdValue != UnityEngine.EntityId.None)
                    log.AppendLine($"    ! rujukan putus {mb.GetType().Name} {Path(mb.transform)}.{it.propertyPath}");
        }
    }

    // ---------- Kartu menu map ----------

    static void Catalog()
    {
        var cat = AssetDatabase.LoadAssetAtPath<ArenaCatalog>(Root + "/Data/ArenaCatalog.asset");
        var feats = new[]
        {
            "Musuh:\nZombie, Soldier\nRintangan:\nduri, lubang\nSecret: Ruang Pemancar\n(Amunisi Kejut)",
            "Musuh:\nZombie, Soldier\nRintangan:\nkolam limbah\nSecret: Ruang Pompa B1\n(Amunisi Listrik)",
            "Musuh:\nZombie, Soldier\nRintangan:\nduri, lumpur beracun\nSecret: Lab Proyek-07\n(Amunisi CORE)",
        };
        for (int i = 0; i < feats.Length && i < cat.arenas.Length; i++) cat.arenas[i].features = feats[i];
        EditorUtility.SetDirty(cat);
        log.AppendLine("Kartu menu map Level 1–3 diperbarui (musuh 2 jenis, puzzle lama dihapus)");
    }

    // ---------- Hapus aset craftpix dan varian ----------

    static void DeleteCraftpix()
    {
        var targets = new List<string>
        {
            "Prefabs/Enemies/Zombie_Woman.prefab", "Prefabs/Enemies/Wild_Zombie.prefab",
            "Prefabs/Enemies/Soldier_Cepat.prefab", "Prefabs/Enemies/Soldier_Granat.prefab",
            "Animations/Zombie/ZombieWoman.controller", "Animations/Zombie/WildZombie.controller", "Animations/Zombie/ZombieMan.controller",
            "Animations/Soldier/Craftpix", "Animations/NPC",
            "Art/Enemies/Zombies/Zombie Man", "Art/Enemies/Zombies/Zombie Woman", "Art/Enemies/Zombies/Wild Zombie",
            "Art/Enemies/Soldiers/Soldier_1", "Art/Enemies/Soldiers/Soldier_2", "Art/Enemies/Soldiers/Soldier_3",
            "Art/Characters/Raider",
        };
        foreach (var a in new[] { "ZombieWoman", "WildZombie", "ZombieMan" })
            foreach (var s in new[] { "Death", "Idle", "Lunge", "Telegraph", "Walk" }) targets.Add($"Animations/Zombie/{a}_{s}.anim");
        var paths = targets.Select(t => $"{Root}/{t}").Where(p => AssetDatabase.IsValidFolder(p) || AssetDatabase.LoadMainAssetAtPath(p) != null).ToList();
        if (paths.Count == 0) { log.AppendLine("Aset craftpix sudah terhapus"); return; }

        bool InSet(string p) => paths.Any(x => p == x || p.StartsWith(x + "/"));
        var users = new List<string>();
        foreach (var p in AssetDatabase.GetAllAssetPaths())
        {
            if (!p.StartsWith("Assets/") || InSet(p) || p.EndsWith(".cs") || p.EndsWith(".png") || AssetDatabase.IsValidFolder(p)) continue;
            foreach (var d in AssetDatabase.GetDependencies(p, false))
                if (d != p && InSet(d)) users.Add($"{p} → {d}");
        }
        if (users.Count > 0)
        {
            log.AppendLine("! Penghapusan dibatalkan, masih dipakai:\n  " + string.Join("\n  ", users.Distinct().Take(30)));
            return;
        }
        var failed = new List<string>();
        AssetDatabase.DeleteAssets(paths.ToArray(), failed);
        log.AppendLine($"Dihapus {paths.Count - failed.Count} aset/folder: {string.Join(", ", paths.Select(p => p.Replace(Root + "/", "")))}");
        if (failed.Count > 0) log.AppendLine("! Gagal: " + string.Join(", ", failed));
    }

    // ---------- Bantuan ----------

    static IEnumerable<T> All<T>() where T : Object => Object.FindObjectsByType<T>(FindObjectsInactive.Include);

    static void AddRef(HashSet<GameObject> set, Object o, string prop)
    {
        var p = new SerializedObject(o).FindProperty(prop);
        if (p?.objectReferenceValue is Component c) set.Add(c.gameObject);
        else if (p?.objectReferenceValue is GameObject g) set.Add(g);
    }

    static void SetRef(Object target, string prop, Object value)
    {
        var so = new SerializedObject(target);
        so.FindProperty(prop).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static string RelPath(Transform root, Transform t) => t == root ? "" : (t.parent == root ? t.name : RelPath(root, t.parent) + "/" + t.name);
    static string Path(Transform t) => t.parent == null ? t.name : Path(t.parent) + "/" + t.name;
}
