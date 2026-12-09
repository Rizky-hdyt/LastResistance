using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Core;
using LastResistance.Level;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

// Secret Mission lebih panjang dan lebih sulit (permintaan tim 9 Desember 2026, GDD A.7 dan 9.6: ruang tertutup, vertikal,
// bercabang, rintangan lebih rapat, tambahan 2–3 menit). Rancangan usulan, dicatat di LDD 1.3, 2.3, 3.3.
// Isi grup SM_* dibangun ulang di tempat: SecretMission, checkpoint masuk, pintu keluar, peti rahasia, dan latar gelap
// dipakai lagi (pintu masuk di level utama tetap merujuk ke SecretMission yang sama). Lompatan memakai batas aman GDD 9.1:
// naik paling banyak 2 tile, celah paling lebar 3 tile. Periksa hasilnya dengan ProbeReach.
public static class BuildSecretMissions
{
    const string Root = "Assets/_Project";
    const int Bottom = -6;

    static Tilemap ground;
    static TileBase top, fill, wall;
    static Sprite pL, pM, pR; static float platY; static Color platColor; static int platOrder;
    static GameObject lampTemplate;
    static Transform grp;
    static MovingPlatformData moverData;
    static readonly StringBuilder log = new StringBuilder();
    static int nZ, nS, nT, nH;

    // ---------- Tile ----------
    static void Floor(int x0, int x1, int topY, int fromY = Bottom)
    { for (int x = x0; x <= x1; x++) for (int y = fromY; y < topY; y++) ground.SetTile(new Vector3Int(x, y, 0), y == topY - 1 ? top : fill); }
    static void Mass(int x0, int x1, int y0, int y1)
    { for (int x = x0; x <= x1; x++) for (int y = y0; y <= y1; y++) ground.SetTile(new Vector3Int(x, y, 0), wall); }

    // ---------- Objek ----------
    static GameObject Girder(int x0, int x1, float topY, string name = null)
    {
        var go = new GameObject(name ?? $"Platform_{x0}_{x1}_y{topY}") { layer = 6 };
        go.transform.SetParent(grp, false); go.transform.position = new Vector3(x0, topY, 0f);
        int n = x1 - x0;
        for (int i = 0; i < n; i++)
        {
            var t = new GameObject("Tile") { layer = 6 }; t.transform.SetParent(go.transform, false);
            t.transform.localPosition = new Vector3(i + 0.5f, platY, 0f);
            var sr = t.AddComponent<SpriteRenderer>(); sr.sprite = i == 0 ? pL : i == n - 1 ? pR : pM; sr.sortingOrder = platOrder; sr.color = platColor;
        }
        var col = go.AddComponent<BoxCollider2D>(); col.size = new Vector2(n, 0.25f); col.offset = new Vector2(n * 0.5f, -0.125f); col.usedByEffector = true;
        var eff = go.AddComponent<PlatformEffector2D>(); eff.useOneWay = true; eff.surfaceArc = 160f;
        return go;
    }
    static void Lift(int x0, int x1, float topY, float rise, string name)
    {
        var mp = Girder(x0, x1, topY, name);
        var rb = mp.AddComponent<Rigidbody2D>(); rb.bodyType = RigidbodyType2D.Kinematic;
        var mov = mp.AddComponent<MovingPlatform>();
        var so = new SerializedObject(mov); so.FindProperty("data").objectReferenceValue = moverData; so.FindProperty("travel").vector2Value = new Vector2(0f, rise); so.ApplyModifiedPropertiesWithoutUndo();
    }
    static void Pit(float x0, float width, string name)
    {
        var pit = new GameObject(name); pit.transform.SetParent(grp, false);
        pit.transform.position = new Vector3(x0 + width / 2f, Bottom - 1f, 0f);
        var pc = pit.AddComponent<BoxCollider2D>(); pc.isTrigger = true; pc.size = new Vector2(width, 2f);
        pit.AddComponent<PitZone>();
    }
    static GameObject Place(string prefab, float x, float y, string name)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/" + prefab), grp);
        go.transform.position = new Vector3(x, y, 0f); go.name = name;
        return go;
    }
    static void Enemy(string prefab, float x, float y, string name) { Place("Enemies/" + prefab + ".prefab", x, y + 0.02f, name); if (prefab.Contains("Zombie")) nZ++; else nS++; }
    static void Hazard(string prefab, float x, float y, bool intermittent, float phase, string name)
    {
        var go = Place("Level/" + prefab + ".prefab", x, y, name);
        var h = (Component)go.GetComponent<ElectricHazard>() ?? go.GetComponent<GasHazard>();
        var so = new SerializedObject(h); so.FindProperty("intermittent").boolValue = intermittent; so.FindProperty("phaseOffset").floatValue = phase; so.ApplyModifiedPropertiesWithoutUndo();
        nH++;
    }
    static void Turret(float x, float y, int facing, string name)
    {
        var t = Place("Level/Turret.prefab", x, y, name).GetComponent<LastResistance.Level.Turret>();
        var so = new SerializedObject(t); so.FindProperty("facing").intValue = facing; so.ApplyModifiedPropertiesWithoutUndo();
        if (facing > 0) { var s = t.transform.localScale; s.x = -1f; t.transform.localScale = s; }
        nT++;
    }
    static void Chest(float x, float y, string name)
    {
        var c = Place("Level/ItemChest.prefab", x, y, name).GetComponent<ItemChest>();
        var so = new SerializedObject(c); so.FindProperty("chestId").stringValue = name; so.ApplyModifiedPropertiesWithoutUndo();
    }
    static void Lamp(float x, float y) { var l = Object.Instantiate(lampTemplate, grp); l.name = "Lampu"; l.transform.position = new Vector3(x, y, 0f); l.SetActive(true); }

    // ---------- Kerangka satu Secret Mission ----------
    static void Build(string scene, string group, Vector2Int topCell, Vector2Int wallCell, int x0, int x1, int roof,
                      System.Action layout, Vector2 chestPos, Vector2 exitDoorPos)
    {
        var s = EditorSceneManager.OpenScene($"{Root}/Scenes/{scene}.unity", OpenSceneMode.Single);
        moverData = AssetDatabase.LoadAssetAtPath<MovingPlatformData>(Root + "/Data/MovingPlatform_Default.asset");
        ground = Object.FindObjectsByType<Tilemap>(FindObjectsInactive.Exclude).First(t => t.name == "Ground");
        grp = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).First(t => t.name == group);
        top = ground.GetTile(new Vector3Int(topCell.x, topCell.y, 0));
        fill = ground.GetTile(new Vector3Int(topCell.x, topCell.y - 2, 0));
        wall = ground.GetTile(new Vector3Int(wallCell.x, wallCell.y, 0));
        if (top == null || fill == null || wall == null) { log.AppendLine($"{scene}: tile contoh tidak ditemukan, dibatalkan"); return; }

        var plat = grp.Cast<Transform>().FirstOrDefault(t => t.GetComponent<PlatformEffector2D>() != null && t.childCount >= 2);
        var psr = plat.GetComponentsInChildren<SpriteRenderer>();
        pL = psr.First().sprite; pR = psr.Last().sprite; pM = psr[Mathf.Min(1, psr.Length - 1)].sprite;
        platY = psr.First().transform.localPosition.y; platColor = psr.First().color; platOrder = psr.First().sortingOrder;

        var sm = grp.GetComponentInChildren<SecretMission>(true);
        var smso = new SerializedObject(sm);
        var keep = new HashSet<Transform> { sm.transform, ((Component)smso.FindProperty("entryCheckpoint").objectReferenceValue).transform };
        var chest = grp.GetComponentsInChildren<ItemChest>(true).First(c => new SerializedObject(c).FindProperty("mode").enumValueIndex == (int)ItemChest.Mode.Secret);
        keep.Add(chest.transform);
        var doors = grp.GetComponentsInChildren<SecretMissionDoor>(true).ToList();
        foreach (var d in doors) keep.Add(d.transform);
        var exitDoor = doors.OrderByDescending(d => d.transform.position.x).First();
        var bg = grp.Cast<Transform>().First(t => t.name == "LatarGelap"); keep.Add(bg);
        lampTemplate = Object.Instantiate(grp.Cast<Transform>().First(t => t.name == "Lampu").gameObject); lampTemplate.SetActive(false);
        foreach (Transform t in grp.Cast<Transform>().ToList()) if (!keep.Contains(t)) Object.DestroyImmediate(t.gameObject);

        // Bersihkan tile area lama dan baru.
        var oldMax = smso.FindProperty("cameraMax").vector2Value;
        int clearX1 = Mathf.Max(x1, (int)oldMax.x) + 1, clearY1 = Mathf.Max(roof, (int)oldMax.y) + 2;
        for (int x = x0; x <= clearX1; x++) for (int y = Bottom - 1; y <= clearY1; y++) ground.SetTile(new Vector3Int(x, y, 0), null);

        Mass(x0, x0 + 1, Bottom, roof); Mass(x1 - 1, x1, Bottom, roof); Mass(x0, x1, roof, roof + 1);
        nZ = nS = nT = nH = 0;
        layout();

        chest.transform.position = new Vector3(chestPos.x, chestPos.y, 0f);
        exitDoor.transform.position = new Vector3(exitDoorPos.x, exitDoorPos.y, 0f);
        bg.position = new Vector3((x0 + x1 + 1) / 2f, (Bottom + roof + 2) / 2f, 0f);
        bg.localScale = new Vector3(x1 - x0 + 1, roof - Bottom + 2, 1f);
        smso.FindProperty("cameraMin").vector2Value = new Vector2(x0, -3f);
        smso.FindProperty("cameraMax").vector2Value = new Vector2(x1 + 1, roof + 1);
        smso.ApplyModifiedPropertiesWithoutUndo();
        Object.DestroyImmediate(lampTemplate);

        ground.CompressBounds();
        var tcol = ground.GetComponent<TilemapCollider2D>(); tcol.enabled = false; tcol.enabled = true;
        ground.GetComponent<CompositeCollider2D>().GenerateGeometry();
        EditorSceneManager.MarkSceneDirty(s);
        EditorSceneManager.SaveScene(s);
        log.AppendLine($"{scene} {group}: x {x0}–{x1} ({x1 - x0 + 1} tile), atap y {roof}, {nZ} zombie, {nS} Soldier, {nT} turret, {nH} listrik/gas, peti {chestPos}, pintu keluar {exitDoorPos}");
    }

    public static string Run()
    {
        log.Clear();

        // ===== Shelter B-12 (Ruined City): bunker bercabang, lubang dan duri jatuh, dijaga Zombie Man (GDD A.7). =====
        Build("Level1_RuinedCity", "SM_ShelterB12", new Vector2Int(409, -1), new Vector2Int(398, 0), 398, 547, 18, () =>
        {
            Floor(400, 406, 6);                                                     // langkan pintu masuk (checkpoint)
            Floor(407, 411, 0); Floor(414, 418, 0); Floor(422, 427, 0); Floor(430, 443, 0); // lorong bawah, lubang 412–413, 419–421, 428–429
            Floor(407, 443, 10, 8);                                                 // langit-langit lorong = lantai buntu atas (peti biasa)
            Pit(412, 2, "PitZone_SM_1"); Pit(419, 3, "PitZone_SM_2"); Pit(428, 2, "PitZone_SM_3");
            Place("Level/Spike.prefab", 416f, 0f, "Spike_SM_1"); Place("Level/Spike.prefab", 425f, 0f, "Spike_SM_2");
            Place("Level/FallingDebris.prefab", 434f, 0f, "DuriJatuh_SM_1");
            Enemy("Zombie_Man", 436f, 0f, "ZombieMan_SM_1"); Enemy("Zombie_Man", 440f, 0f, "ZombieMan_SM_2");
            // Cerobong naik 444–451: 0 → 2 → 4 → 6 → 8 → 10.
            Girder(444, 447, 2f); Girder(448, 451, 4f); Girder(444, 447, 6f); Girder(448, 451, 8f); Girder(444, 447, 10f);
            Chest(415f, 10f, "PetiBiasa_SM_Atas"); Enemy("Zombie_Man", 428f, 10f, "ZombieMan_SM_Atas");
            // Dua jalur 452–500: atas (lantai y 10, 2 lubang tembus ke bawah) dan bawah (lantai y 0, 2 lubang maut).
            Floor(452, 465, 10, 8); Floor(468, 483, 10, 8); Floor(486, 500, 10, 8);
            Floor(452, 457, 0); Floor(461, 477, 0); Floor(481, 525, 0);
            Pit(458, 3, "PitZone_SM_4"); Pit(478, 3, "PitZone_SM_5");
            Place("Level/Spike.prefab", 460f, 10f, "Spike_SM_Atas_1"); Place("Level/Spike.prefab", 476f, 10f, "Spike_SM_Atas_2");
            Place("Level/Spike.prefab", 470f, 0f, "Spike_SM_Bawah_1"); Place("Level/Spike.prefab", 490f, 0f, "Spike_SM_Bawah_2");
            Place("Level/FallingDebris.prefab", 471f, 10f, "DuriJatuh_SM_Atas_1"); Place("Level/FallingDebris.prefab", 492f, 10f, "DuriJatuh_SM_Atas_2");
            Place("Level/FallingDebris.prefab", 474f, 0f, "DuriJatuh_SM_Bawah");
            Enemy("Zombie_Man", 473f, 10f, "ZombieMan_SM_Atas_1"); Enemy("Zombie_Man", 494f, 10f, "ZombieMan_SM_Atas_2");
            Enemy("Zombie_Man", 464f, 0f, "ZombieMan_SM_Bawah_1"); Enemy("Zombie_Man", 487f, 0f, "ZombieMan_SM_Bawah_2"); Enemy("Zombie_Man", 496f, 0f, "ZombieMan_SM_Bawah_3");
            // Ruang pertemuan 501–525: pertarungan, lalu panjat ke ruang peti (y 12).

            Enemy("Zombie_Man", 508f, 0f, "ZombieMan_SM_Ruang_1"); Enemy("Zombie_Man", 514f, 0f, "ZombieMan_SM_Ruang_2"); Enemy("Zombie_Man", 520f, 0f, "ZombieMan_SM_Ruang_3");
            Girder(522, 525, 2f); Girder(518, 521, 4f); Girder(522, 525, 6f); Girder(518, 521, 8f); Girder(522, 525, 10f);
            Floor(526, 545, 12);                                                    // ruang peti tanpa musuh (GDD 9.4)
            foreach (var (x, y) in new[] { (403f, 9f), (420f, 6f), (447f, 14f), (470f, 15f), (470f, 6f), (512f, 9f), (535f, 16f) }) Lamp(x, y);
        }, new Vector2(539f, 12f), new Vector2(543.6f, 12f));

        // ===== Hidden Armory (Abandoned Factory): tiga tingkat, lift, listrik, turret, dijaga Soldier (GDD A.7). =====
        Build("Level2_Factory", "SM_HiddenArmory", new Vector2Int(303, -1), new Vector2Int(298, 0), 298, 399, 24, () =>
        {
            // Tingkat 0 (lantai y 0, langit-langit y 8): listrik berselang, lubang, turret di ujung.
            Floor(300, 325, 0); Floor(329, 341, 0); Pit(326, 3, "PitZone_SM_1");
            Mass(300, 335, 8, 23);
            Hazard("Electric_Puddle", 306f, 0f, true, 0f, "Kabel_SM_1"); Hazard("Electric_Puddle", 311f, 0f, true, 1f, "Kabel_SM_2");
            Hazard("Electric_Puddle", 319f, 0f, false, 0f, "Genangan_SM_1");
            Enemy("Soldier", 316f, 0f, "Soldier_SM_1"); Enemy("Soldier_Cepat", 333f, 0f, "SoldierCepat_SM_1");
            Turret(342f, 1.38f, -1, "Turret_SM_1");
            Lift(338, 341, 0f, 10f, "Lift_SM_1");   // celah 1 tile ke lantai tingkat 1 (x 342)
            // Tingkat 1 (lantai y 10, langit-langit y 17): lantai berlistrik, girder y 12 dalam garis tembak turret.
            Floor(342, 369, 10); Mass(342, 369, 17, 23);
            foreach (var x in new[] { 347f, 349f, 351f, 353f, 355f }) Hazard("Electric_Puddle", x, 10f, false, 0f, $"Genangan_SM_T1_{x}");
            Girder(346, 349, 12f); Girder(351, 354, 12f); Girder(356, 359, 12f);
            Enemy("Soldier", 362f, 10f, "Soldier_SM_2"); Enemy("Soldier_Cepat", 366f, 10f, "SoldierCepat_SM_2");
            Turret(374f, 13.3f, -1, "Turret_SM_2");
            Floor(370, 373, 8); Lift(370, 373, 10f, 8f, "Lift_SM_2");
            // Tingkat 2 (lantai y 18): ruang peti tanpa musuh.
            Floor(374, 396, 18);
            foreach (var (x, y) in new[] { (304f, 6f), (322f, 6f), (338f, 13f), (352f, 16f), (365f, 15f), (384f, 22f), (392f, 22f) }) Lamp(x, y);
        }, new Vector2(390f, 18f), new Vector2(394.6f, 18f));

        // ===== CORE Laboratory (Contaminated Zone): lorong gelap bergas, naik lalu turun, dijaga Wild Zombie (GDD A.7). =====
        Build("Level3_ContaminatedZone", "SM_CoreLaboratory", new Vector2Int(313, -1), new Vector2Int(308, 0), 308, 459, 16, () =>
        {
            // Lorong bawah rendah (langit-langit y 6): kabut + catwalk, deretan semburan berselang, lubang.
            Floor(310, 363, 0); Floor(367, 375, 0); Pit(364, 3, "PitZone_SM_1");
            Mass(310, 367, 6, 15);
            Hazard("Gas_Cloud", 316f, 0f, false, 0f, "Kabut_SM_1"); Hazard("Gas_Cloud", 319f, 0f, false, 0f, "Kabut_SM_2"); Girder(315, 323, 2f);
            Enemy("Wild_Zombie", 330f, 0f, "WildZombie_SM_1");
            Hazard("Gas_Vent", 336f, 0f, true, 0f, "Semburan_SM_1"); Hazard("Gas_Vent", 339f, 0f, true, 0.7f, "Semburan_SM_2"); Hazard("Gas_Vent", 342f, 0f, true, 1.4f, "Semburan_SM_3");
            Enemy("Wild_Zombie", 350f, 0f, "WildZombie_SM_2");
            Hazard("Gas_Cloud", 355f, 0f, false, 0f, "Kabut_SM_3"); Hazard("Gas_Cloud", 358f, 0f, false, 0f, "Kabut_SM_4"); Girder(354, 362, 2f);
            // Panjat ke lantai atas (y 8): 0 → 2 → 4 → 6 → 8.
            Girder(372, 375, 2f); Girder(368, 371, 4f); Girder(372, 375, 6f);
            Floor(376, 409, 8); Floor(413, 420, 8); Pit(410, 3, "PitZone_SM_2"); Mass(376, 420, 14, 15);
            Place("Level/Spike.prefab", 381f, 8f, "Spike_SM_1"); Place("Level/Spike.prefab", 416f, 8f, "Spike_SM_2");
            Enemy("Wild_Zombie", 388f, 8f, "WildZombie_SM_3");
            Hazard("Gas_Cloud", 393f, 8f, false, 0f, "Kabut_SM_5"); Hazard("Gas_Cloud", 396f, 8f, false, 0f, "Kabut_SM_6"); Girder(392, 400, 10f);
            Enemy("Wild_Zombie", 404f, 8f, "WildZombie_SM_4");
            // Turun ke ruang akhir (y 0): semburan, Wild Zombie, lalu ruang peti tanpa musuh.
            Floor(421, 457, 0);
            Enemy("Wild_Zombie", 428f, 0f, "WildZombie_SM_5");
            Hazard("Gas_Vent", 436f, 0f, true, 0f, "Semburan_SM_4"); Hazard("Gas_Vent", 439f, 0f, true, 0.8f, "Semburan_SM_5");
            foreach (var (x, y) in new[] { (314f, 5f), (332f, 5f), (350f, 5f), (372f, 12f), (390f, 13f), (406f, 13f), (430f, 12f), (450f, 12f) }) Lamp(x, y);
        }, new Vector2(452f, 0f), new Vector2(455.6f, 0f));

        return log.ToString();
    }
}
