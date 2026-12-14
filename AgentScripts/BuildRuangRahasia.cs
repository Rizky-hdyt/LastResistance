using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Enemies;
using LastResistance.Interaction;
using LastResistance.Inventory;
using LastResistance.Level;
using LastResistance.Lives;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

// Ruang rahasia (map_revisi_rex64_ruang_rahasia.zip, 13 Desember 2026) menggantikan ruang Secret Mission lama yang dibuat dari
// tile. Jalankan SETELAH BuildUjiMap "levels" (yang mengembalikan scene dari cadangan lalu memasang map revisi), argumen
// all | level1 | level2 | level3.
// Per level:
// - Map utama: tangga panjat dari JSON map (fitur tangga disetujui 12 Desember 2026), pintu Secret Mission lama dipindah ke
//   pintu rahasia baru (palka atap Radio Kota / pintu pompa di kolong catwalk I / loker 07), terkunci sampai key item
//   ditemukan (usulan). Titik kembali dipindah ke titik kembali paket. Key item diletakkan sebagai pickup.
// - Ruang Secret Mission lama (tile, platform, duri, lampu) dibuang. Yang dipakai lagi: komponen SecretMission, checkpoint
//   masuk (tanpa dinding satu arah), satu pintu keluar, peti amunisi khusus, dan 2 musuh. Ruang baru 960 × 540 px di
//   x 200 tile: gambar, kolisi, tangga, bahaya berselang (angka dari HazardData), objek misi, peti terkunci sampai misi selesai.
// Semua letak musuh, peti, dan kunci Kota berstatus usulan.
public static class BuildRuangRahasia
{
    const string Root = "Assets/_Project";
    const string Maps = Root + "/Art/Environment/Maps/";
    const string Items = Root + "/Data/Items/";
    const int GroundLayer = 6, IgnoreRaycastLayer = 2;
    const float Ppu = 32f;
    static readonly Vector2 RoomOrigin = new Vector2(200f, 0f);

    static StringBuilder log;
    static HazardData hazardData;
    static GameObject promptTemplate;

    public static string Run(string which)
    {
        log = new StringBuilder();
        AssetDatabase.Refresh();
        ImportArt();
        if (which == "all" || which == "level1") BuildKota();
        if (which == "all" || which == "level2") BuildPabrik();
        if (which == "all" || which == "level3") BuildLab();
        AssetDatabase.SaveAssets();
        return log.ToString();
    }

    // ================= Impor =================

    // Lembar sprite bernama "<nama>_<n>frame_<w>x<h>.png": frame berjajar mendatar, pivot kiri atas (diletakkan di x, y paket).
    // Ikon HUD dan gambar satu layar: satu sprite, pivot kiri atas.
    static void ImportArt()
    {
        foreach (var dir in new[] { "Kota/Rahasia", "Pabrik/Rahasia", "Lab/Rahasia" })
            foreach (var f in Directory.GetFiles(Maps + dir, "*.png").Select(p => p.Replace('\\', '/')))
            {
                var ti = (TextureImporter)AssetImporter.GetAtPath(f);
                ti.textureType = TextureImporterType.Sprite;
                ti.spritePixelsPerUnit = Ppu;
                ti.filterMode = FilterMode.Point;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.mipmapEnabled = false;
                ti.alphaIsTransparency = true;
                ti.maxTextureSize = 4096;
                ti.wrapMode = TextureWrapMode.Clamp;
                var m = System.Text.RegularExpressions.Regex.Match(Path.GetFileName(f), @"_(\d+)frame_(\d+)x(\d+)\.png$");
                bool item = Path.GetFileName(f).StartsWith("item_");
                var pivot = item ? new Vector2(0.5f, 0f) : new Vector2(0f, 1f);
                if (m.Success)
                {
                    int n = int.Parse(m.Groups[1].Value), w = int.Parse(m.Groups[2].Value), h = int.Parse(m.Groups[3].Value);
                    string prefix = Path.GetFileNameWithoutExtension(f);
                    ti.spriteImportMode = SpriteImportMode.Multiple;
#pragma warning disable 618
                    ti.spritesheet = Enumerable.Range(0, n).Select(i => new SpriteMetaData
                    { name = $"{prefix}_{i}", rect = new Rect(i * w, 0, w, h), alignment = (int)SpriteAlignment.Custom, pivot = pivot }).ToArray();
#pragma warning restore 618
                }
                else
                {
                    ti.spriteImportMode = SpriteImportMode.Single;
                    var st = new TextureImporterSettings(); ti.ReadTextureSettings(st);
                    st.spriteAlignment = (int)SpriteAlignment.Custom; st.spritePivot = pivot; st.spriteMeshType = SpriteMeshType.FullRect;
                    ti.SetTextureSettings(st);
                }
                ti.SaveAndReimport();
            }
    }

    static Sprite Single(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(path);

    static Sprite[] Sheet(string path) => AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>()
        .OrderBy(s => int.Parse(s.name.Substring(s.name.LastIndexOf('_') + 1))).ToArray();

    static Sprite[] Pick(Sprite[] all, params int[] idx) => idx.Select(i => all[i]).ToArray();

    // Key item (GDD A.4: tidak memakai slot storage). Dibuat atau diperbarui, GUID tetap.
    static ItemData KeyItem(string asset, string name, string icon, string world)
    {
        string path = Items + asset + ".asset";
        var d = AssetDatabase.LoadAssetAtPath<ItemData>(path);
        if (d == null) { d = ScriptableObject.CreateInstance<ItemData>(); AssetDatabase.CreateAsset(d, path); }
        d.itemName = name;
        d.kind = ItemKind.Key;
        d.maxStack = 1;
        var single = Single(icon);
        d.icon = single != null ? single : Sheet(icon).FirstOrDefault();
        d.worldSprite = Sheet(world).FirstOrDefault();
        EditorUtility.SetDirty(d);
        return d;
    }

    // ================= Bagian map (koordinat piksel gambar → dunia) =================

    class Section
    {
        public float heightPx;
        public Vector2 origin; // pojok kiri bawah gambar di dunia
        public Transform root, kolisi;
        public Vector2 W(float x, float y) => new Vector2(origin.x + x / Ppu, origin.y + (heightPx - y) / Ppu);
    }

    static Section NewSection(Transform parent, string name, float heightPx, Vector2 origin)
    {
        var s = new Section { heightPx = heightPx, origin = origin };
        s.root = new GameObject(name).transform; s.root.SetParent(parent, false);
        s.kolisi = new GameObject("Kolisi").transform; s.kolisi.SetParent(s.root, false);
        return s;
    }

    static Transform Child(Transform parent, string name)
    {
        var old = parent.Find(name);
        if (old != null) Object.DestroyImmediate(old.gameObject);
        var t = new GameObject(name).transform; t.SetParent(parent, false);
        return t;
    }

    /// <summary>Gambar dengan pivot kiri atas di (x, y) piksel.</summary>
    static SpriteRenderer Img(Section s, Transform parent, string name, Sprite sprite, float x, float y, int order)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = s.W(x, y);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite; sr.sortingOrder = order;
        return sr;
    }

    static SpriteSequence Seq(SpriteRenderer sr, Sprite[] frames, float fps)
    {
        var q = sr.gameObject.AddComponent<SpriteSequence>();
        var so = new SerializedObject(q);
        so.FindProperty("target").objectReferenceValue = sr;
        SetArray(so, "frames", frames);
        so.FindProperty("fps").floatValue = fps;
        so.FindProperty("loop").boolValue = true;
        so.ApplyModifiedPropertiesWithoutUndo();
        return q;
    }

    static GameObject Box(Section s, Transform parent, string name, float x, float y, float w, float h, int layer, bool trigger)
    {
        var go = new GameObject(name) { layer = layer };
        go.transform.SetParent(parent, false);
        go.transform.position = s.W(x + w * 0.5f, y + h * 0.5f);
        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(w / Ppu, h / Ppu);
        col.isTrigger = trigger;
        return go;
    }

    static void Solid(Section s, string name, float x, float y, float w, float h) => Box(s, s.kolisi, "Padat_" + name, x, y, w, Mathf.Max(h, 1f), GroundLayer, false);

    static void OneWay(Section s, string name, float x, float y, float w)
    {
        var go = new GameObject("SatuArah_" + name) { layer = GroundLayer };
        go.transform.SetParent(s.kolisi, false);
        go.transform.position = s.W(x, y);
        var col = go.AddComponent<BoxCollider2D>();
        float wu = w / Ppu;
        col.size = new Vector2(wu, 0.25f); col.offset = new Vector2(wu * 0.5f, -0.125f); col.usedByEffector = true;
        var eff = go.AddComponent<PlatformEffector2D>(); eff.useOneWay = true; eff.surfaceArc = 160f;
    }

    static void Pit(Section s, string name, float x, float y, float w, float h)
    {
        var go = Box(s, s.kolisi, "Lubang_" + name, x, y, w, h, 0, true);
        go.AddComponent<PitZone>();
    }

    static void Stairs(Section s, string name, float xBottom, float yBottom, float xTop, float yTop)
    {
        // 14 Desember 2026: lereng satu arah yang bisa dijalani (StairSlope), mulai 1 tile di atas lantai agar lantai di bawahnya tetap
        // bisa dilewati; W di kaki tangga langsung naik ke lereng. Sebelumnya anak tangga 1 tile yang harus dilompati (dan tangga yang
        // naik ke kiri salah pasang: semua anak tangga bertumpuk di ujung atas).
        Vector2 foot = s.W(xBottom, yBottom), top = s.W(xTop, yTop);
        var go = new GameObject("TanggaMiring_" + name) { layer = GroundLayer };
        go.transform.SetParent(s.kolisi, false);
        go.transform.position = Vector3.zero;
        var start = Vector2.Lerp(foot, top, Mathf.Clamp01(1f / Mathf.Max(top.y - foot.y, 1f)));
        int dir = top.x >= foot.x ? 1 : -1;
        var edge = go.AddComponent<EdgeCollider2D>();
        edge.points = new[] { start, top, top + new Vector2(dir * 0.4f, 0f) };
        edge.usedByEffector = true;
        var eff = go.AddComponent<PlatformEffector2D>(); eff.useOneWay = true; eff.surfaceArc = 160f;
        var so = new SerializedObject(go.AddComponent<LastResistance.Level.StairSlope>());
        so.FindProperty("foot").vector2Value = foot; so.FindProperty("start").vector2Value = start; so.FindProperty("top").vector2Value = top;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void LadderAt(Section s, Transform parent, string name, float x, float yTop, float w, float yBottom)
    {
        var go = Box(s, parent, "Tangga_" + name, x, yTop, w, yBottom - yTop, IgnoreRaycastLayer, true);
        go.AddComponent<Ladder>();
    }

    /// <summary>Permukaan pijakan pertama di bawah titik (x, y) dari daftar (x, y, w) permukaan; y sendiri jika tidak ada.</summary>
    static float SurfaceBelow(IEnumerable<(float x, float y, float w)> surfaces, float x, float y)
    {
        var hit = surfaces.Where(t => t.x <= x && t.x + t.w >= x && t.y >= y - 4f).Select(t => t.y).DefaultIfEmpty(y).Min();
        return hit;
    }

    // ================= Interaksi =================

    static void SetArray(SerializedObject so, string prop, Object[] values)
    {
        var a = so.FindProperty(prop);
        a.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++) a.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
    }

    static void SetRef(Object target, string prop, Object value)
    {
        var so = new SerializedObject(target);
        so.FindProperty(prop).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static GameObject Prompt(Transform parent, Vector2 world)
    {
        var p = Object.Instantiate(promptTemplate, parent);
        p.hideFlags = HideFlags.None;
        p.name = "Prompt_E";
        p.transform.position = world;
        p.SetActive(false);
        return p;
    }

    /// <summary>Area interaksi (trigger) + penanda [E] di atasnya untuk komponen Interactable.</summary>
    static void Interaction(Interactable it, Section s, float ax, float ay, float aw, float ah)
    {
        var col = it.gameObject.GetComponent<BoxCollider2D>();
        if (col == null) col = it.gameObject.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        var center = s.W(ax + aw * 0.5f, ay + ah * 0.5f);
        col.offset = (Vector2)it.transform.InverseTransformPoint(center);
        col.size = new Vector2(aw / Ppu, ah / Ppu);
        var old = it.transform.Find("Prompt_E");
        if (old != null) Object.DestroyImmediate(old.gameObject);
        // Area tinggi (misalnya seluruh tangga palka): penanda setinggi kepala pemain yang berdiri di dasar area, bukan di puncaknya.
        var prompt = Prompt(it.transform, s.W(ax + aw * 0.5f, Mathf.Max(ay, ay + ah - 80f)) + new Vector2(0f, 0.5f));
        var so = new SerializedObject(it);
        so.FindProperty("prompt").objectReferenceValue = prompt;
        so.FindProperty("area").objectReferenceValue = col;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static ItemPickup KeyPickup(Section s, Transform parent, string name, ItemData item, Sprite[] shine, float x, float footY)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/Items/ItemPickup.prefab");
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        go.name = name;
        go.transform.position = s.W(x, footY);
        var pickup = go.GetComponent<ItemPickup>();
        var so = new SerializedObject(pickup);
        so.FindProperty("item").objectReferenceValue = item;
        so.FindProperty("amount").intValue = 1;
        so.ApplyModifiedPropertiesWithoutUndo();
        Seq(go.GetComponent<SpriteRenderer>(), shine, 8f);
        return pickup;
    }

    static SecretObjective Objective(Section s, Transform parent, string name, JToken area, SpriteRenderer visual, float fps,
        Sprite[] waiting, Sprite[] idle, Sprite[] working, Sprite[] done, ItemData item, string missing, SecretObjective pre,
        string preMsg, string doneMsg, GameObject[] showWhenDone)
    {
        var go = new GameObject("Misi_" + name);
        go.transform.SetParent(parent, false);
        go.transform.position = s.W((float)area["x"], (float)area["y"]);
        var o = go.AddComponent<SecretObjective>();
        Interaction(o, s, (float)area["x"], (float)area["y"], (float)area["w"], (float)area["h"]);
        SpriteSequence q = visual != null ? Seq(visual, idle, fps) : null;
        var so = new SerializedObject(o);
        so.FindProperty("requiredItem").objectReferenceValue = item;
        so.FindProperty("missingMessage").stringValue = missing ?? "";
        so.FindProperty("prerequisite").objectReferenceValue = pre;
        so.FindProperty("prerequisiteMessage").stringValue = preMsg ?? "";
        so.FindProperty("doneMessage").stringValue = doneMsg ?? "";
        so.FindProperty("visual").objectReferenceValue = q;
        SetArray(so, "waitingFrames", waiting ?? new Sprite[0]);
        SetArray(so, "idleFrames", idle);
        SetArray(so, "workingFrames", working ?? new Sprite[0]);
        SetArray(so, "doneFrames", done);
        SetArray(so, "showWhenDone", showWhenDone ?? new GameObject[0]);
        so.ApplyModifiedPropertiesWithoutUndo();
        return o;
    }

    /// <summary>Bahaya berselang: ElectricHazard (listrik) atau GasHazard (uap, racun) + animasi sprite paket.</summary>
    static MonoBehaviour TimedHazard(Section s, Transform parent, string name, bool electric, bool intermittent, float phase,
        float x, float y, float w, float h, SpriteRenderer sprite, Sprite[] idle, Sprite[] warn, Sprite[] active, float fps)
    {
        var go = Box(s, parent, "Bahaya_" + name, x, y, w, h, 0, true);
        MonoBehaviour hz = electric ? go.AddComponent<ElectricHazard>() : (MonoBehaviour)go.AddComponent<GasHazard>();
        var so = new SerializedObject(hz);
        so.FindProperty("data").objectReferenceValue = hazardData;
        so.FindProperty("intermittent").boolValue = intermittent;
        so.FindProperty("phaseOffset").floatValue = phase;
        so.ApplyModifiedPropertiesWithoutUndo();
        if (sprite != null)
        {
            var hf = go.AddComponent<HazardFrames>();
            var fo = new SerializedObject(hf);
            fo.FindProperty("hazard").objectReferenceValue = hz;
            fo.FindProperty("target").objectReferenceValue = sprite;
            SetArray(fo, "idleFrames", idle);
            SetArray(fo, "warningFrames", warn ?? new Sprite[0]);
            SetArray(fo, "activeFrames", active);
            fo.FindProperty("fps").floatValue = fps;
            fo.ApplyModifiedPropertiesWithoutUndo();
        }
        return hz;
    }

    // ================= Scene =================

    class Ctx
    {
        public UnityEngine.SceneManagement.Scene scene;
        public Transform level, sm;
        public List<Transform> all;
        public Transform Find(string n) => all.FirstOrDefault(t => t != null && t.name == n);
        public SecretMission mission;
        public ItemChest chest;
        public Checkpoint entry, ret;
        public SecretMissionDoor inDoor, outDoor;
        public List<Transform> guards = new List<Transform>();
        public Section room;
        public Transform roomRoot;
    }

    static Ctx Open(string sceneName, string smName, string enterDoor, string returnPoint)
    {
        var c = new Ctx { scene = EditorSceneManager.OpenScene($"{Root}/Scenes/{sceneName}.unity", OpenSceneMode.Single) };
        c.all = c.scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToList();
        hazardData = AssetDatabase.LoadAssetAtPath<HazardData>(Root + "/Data/HazardData.asset");
        c.level = c.Find("Level");
        c.sm = c.level.Find(smName);
        c.mission = c.sm.GetComponentInChildren<SecretMission>(true);
        var mso = new SerializedObject(c.mission);
        c.entry = (Checkpoint)mso.FindProperty("entryCheckpoint").objectReferenceValue;
        c.ret = (Checkpoint)mso.FindProperty("returnPoint").objectReferenceValue;
        c.chest = c.sm.GetComponentsInChildren<ItemChest>(true).First(ch => ch.ChestMode == ItemChest.Mode.Secret);
        var doors = Object.FindObjectsByType<SecretMissionDoor>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        c.inDoor = doors.First(d => d.name == enterDoor);
        c.outDoor = doors.Where(d => d.transform.IsChildOf(c.sm)).OrderBy(d => d.transform.position.x).First();
        promptTemplate = c.chest.transform.Find("Prompt_E").gameObject;
        promptTemplate = Object.Instantiate(promptTemplate); // salinan sementara: aman walau sumbernya dipindah
        promptTemplate.hideFlags = HideFlags.HideAndDontSave;
        if (c.ret == null) c.ret = c.Find(returnPoint).GetComponent<Checkpoint>();

        // Ruang lama dibuang, kecuali yang dipakai lagi. Musuh: 2 pertama (urut x).
        c.guards = c.sm.GetComponentsInChildren<Transform>(true)
            .Where(t => t.parent == c.sm && (t.GetComponent<Zombie>() != null || t.GetComponent<Soldier>() != null))
            .OrderBy(t => t.position.x).Take(2).ToList();
        var keep = new HashSet<Transform> { c.mission.transform, c.chest.transform, c.entry.transform, c.outDoor.transform };
        foreach (var g in c.guards) keep.Add(g);
        int removed = 0;
        foreach (Transform t in c.sm.Cast<Transform>().ToList())
            if (!keep.Contains(t)) { Object.DestroyImmediate(t.gameObject); removed++; }
        int tiles = ClearTilesFrom(c.level.Find("Ground").GetComponent<Tilemap>(), 290)
                  + ClearTilesFrom(c.level.Find("Decor").GetComponent<Tilemap>(), 290);
        // Checkpoint masuk tanpa dinding satu arah (ruang baru tidak lurus ke kanan).
        var bar = new SerializedObject(c.entry).FindProperty("oneWayBarrier");
        if (bar.objectReferenceValue != null)
        {
            Object.DestroyImmediate(((Component)bar.objectReferenceValue).gameObject);
            SetRef(c.entry, "oneWayBarrier", null);
        }
        c.roomRoot = Child(c.sm, "RuangRahasia");
        c.room = NewSection(c.roomRoot, "Gambar", 540f, RoomOrigin);
        c.all = c.scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToList();
        log.AppendLine($"{sceneName}: ruang lama {removed} objek dan {tiles} tile dibuang, musuh dipakai lagi: {string.Join(", ", c.guards.Select(g => g.name))}");
        return c;
    }

    static int ClearTilesFrom(Tilemap tm, int xMin)
    {
        tm.CompressBounds();
        var b = tm.cellBounds;
        int n = 0;
        for (int x = Mathf.Max(b.xMin, xMin); x < b.xMax; x++)
            for (int y = b.yMin; y < b.yMax; y++)
                for (int z = b.zMin; z < b.zMax; z++)
                {
                    var p = new Vector3Int(x, y, z);
                    if (!tm.HasTile(p)) continue;
                    tm.SetTile(p, null); n++;
                }
        tm.CompressBounds();
        return n;
    }

    /// <summary>Isi bersama ketiga ruang: spawn, pintu keluar, peti, musuh, kamera dan cahaya SecretMission.</summary>
    static void Common(Ctx c, Vector2 spawnPx, JToken exitArea, Vector2 chestPx, Vector2[] guardPx)
    {
        var r = c.room;
        c.entry.transform.position = r.W(spawnPx.x, spawnPx.y);
        // Pintu keluar: area paket, gambar pintu lama disembunyikan (pintu sudah ada di gambar ruang).
        var od = c.outDoor;
        od.transform.position = r.W((float)exitArea["x"], (float)exitArea["y"]);
        var odr = od.GetComponent<SpriteRenderer>(); if (odr != null) odr.enabled = false;
        Interaction(od, r, (float)exitArea["x"], (float)exitArea["y"], (float)exitArea["w"], (float)exitArea["h"]);
        c.chest.transform.position = r.W(chestPx.x, chestPx.y);
        for (int i = 0; i < c.guards.Count && i < guardPx.Length; i++)
        {
            var w = r.W(guardPx[i].x, guardPx[i].y);
            c.guards[i].position = new Vector3(w.x, w.y + 0.02f, c.guards[i].position.z);
        }
        var so = new SerializedObject(c.mission);
        so.FindProperty("cameraMin").vector2Value = RoomOrigin;
        so.FindProperty("cameraMax").vector2Value = RoomOrigin + new Vector2(960f / Ppu, 540f / Ppu);
        // Gambar ruang sudah berisi cahayanya sendiri (lebih gelap dari area utama): cahaya global netral di dalam.
        so.FindProperty("insideLightColor").colorValue = Color.white;
        so.FindProperty("insideLightIntensity").floatValue = 1f;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    /// <summary>Pintu masuk di map utama: gambar pintu paket (kiri atas di sx, sy), area interaksi, kunci, penanda.</summary>
    static void EntranceDoor(Ctx c, Section map, ItemData key, string lockedMsg, string unlockedMsg, string sheet, float sx, float sy,
        int[] locked, int[] opening, int[] open, float fps, JToken area, string indicatorSheet, float ix, float iy, int[] indLocked,
        int[] indOpen, string[] lamps)
    {
        var d = c.inDoor;
        Vector3 oldPos = d.transform.position;
        d.transform.position = map.W(sx, sy);
        // Lampu petunjuk lama (terdekat dari pintu lama) ikut pindah dengan jarak yang sama.
        foreach (var l in lamps)
        {
            var lamp = c.all.Where(t => t != null && t.name == l && !t.IsChildOf(c.sm)).OrderBy(t => Vector2.Distance(t.position, oldPos)).FirstOrDefault();
            if (lamp == null) { log.AppendLine($"  ! lampu {l} tidak ada"); continue; }
            lamp.position += d.transform.position - oldPos;
            log.AppendLine($"  lampu {lamp.parent?.name}/{lamp.name} ikut pindah ke {lamp.position}");
        }
        var frames = Sheet(sheet);
        var sr = d.GetComponent<SpriteRenderer>();
        sr.sprite = frames[locked[0]]; sr.sortingOrder = -19; sr.color = Color.white; sr.enabled = true;
        foreach (var q in d.GetComponents<SpriteSequence>()) Object.DestroyImmediate(q);
        var seq = Seq(sr, Pick(frames, locked), fps);
        Interaction(d, map, (float)area["x"], (float)area["y"], (float)area["w"], (float)area["h"]);
        SpriteSequence ind = null;
        var oldInd = d.transform.Find("Penanda"); if (oldInd != null) Object.DestroyImmediate(oldInd.gameObject);
        Sprite[] iFrames = null;
        if (indicatorSheet != null)
        {
            iFrames = Sheet(indicatorSheet);
            var isr = Img(map, d.transform, "Penanda", iFrames[indLocked[0]], ix, iy, -18);
            ind = Seq(isr, Pick(iFrames, indLocked), 4f);
        }
        var so = new SerializedObject(d);
        so.FindProperty("requiredKey").objectReferenceValue = key;
        so.FindProperty("lockedMessage").stringValue = lockedMsg;
        so.FindProperty("unlockedMessage").stringValue = unlockedMsg;
        so.FindProperty("doorVisual").objectReferenceValue = seq;
        SetArray(so, "lockedFrames", Pick(frames, locked));
        SetArray(so, "openingFrames", Pick(frames, opening));
        SetArray(so, "openFrames", Pick(frames, open));
        so.FindProperty("indicator").objectReferenceValue = ind;
        SetArray(so, "indicatorLockedFrames", iFrames != null ? Pick(iFrames, indLocked) : new Sprite[0]);
        SetArray(so, "indicatorOpenFrames", iFrames != null ? Pick(iFrames, indOpen) : new Sprite[0]);
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void Group(Transform parent, SecretObjective[] objectives, ItemChest chest, MonoBehaviour[] switchOff, SpriteRenderer progress,
        Sprite[] progressFrames, string message)
    {
        var go = new GameObject("MisiRahasia");
        go.transform.SetParent(parent, false);
        var g = go.AddComponent<SecretObjectiveGroup>();
        var so = new SerializedObject(g);
        SetArray(so, "objectives", objectives);
        so.FindProperty("rewardChest").objectReferenceValue = chest;
        SetArray(so, "switchOff", switchOff ?? new MonoBehaviour[0]);
        so.FindProperty("progressDisplay").objectReferenceValue = progress;
        SetArray(so, "progressFrames", progressFrames ?? new Sprite[0]);
        so.FindProperty("completeMessage").stringValue = message;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static Section MapSection(Ctx c, string name, float heightPx)
    {
        var map = c.scene.GetRootGameObjects().First(g => g.name == "Map").transform;
        var holder = Child(map, "Tambahan_RuangRahasia");
        return NewSection(holder, name, heightPx, Vector2.zero);
    }

    static void Save(Ctx c)
    {
        Object.DestroyImmediate(promptTemplate);
        EditorSceneManager.MarkSceneDirty(c.scene);
        EditorSceneManager.SaveScene(c.scene);
        log.AppendLine($"{c.scene.name}: disimpan");
    }

    static float F(JToken t, string k) => (float)t[k];

    // ================= Level 1: Kota, palka atap Radio Kota → Ruang Pemancar =================

    static void BuildKota()
    {
        string d = Maps + "Kota/", k = d + "Rahasia/";
        var c = Open("Level1_RuinedCity", "SM_ShelterB12", "PintuGorong_S4", "TitikKembali_Shelter");
        var j = JObject.Parse(File.ReadAllText(d + "collision.json"));
        var map = MapSection(c, "Kota", 540f);
        var surfaces = j["solids"].Concat(j["one_way_platforms"]).Select(o => (F(o, "x"), F(o, "y"), F(o, "w"))).ToList();

        // Tangga map utama.
        var tangga = Child(map.root, "Tangga");
        foreach (var l in j["ladders"]) LadderAt(map, tangga, (string)l["name"], F(l, "x"), F(l, "y"), F(l, "w"), F(l, "y") + F(l, "h"));

        // Pintu: palka di atap Radio Kota.
        var p = j["pintu_rahasia"][0];
        var kunci = KeyItem("Item_Key_KunciPalka", "Kunci palka", k + "ikon_hud_kunci_16x16.png", k + "item_kunci_6frame_16x16.png");
        EntranceDoor(c, map, kunci, "Palka digembok. Cari kuncinya", "Palka terbuka", k + "palka_rahasia_8frame_60x60.png",
            F(p, "sprite_x"), F(p, "sprite_y"), new[] { 0, 1 }, new[] { 2, 3, 4, 5 }, new[] { 6, 7 }, 8f, p["area_interaksi"],
            null, 0, 0, null, null, new[] { "Lampu_Petunjuk" });
        var back = p["spawn_kembali"];
        c.ret.transform.position = map.W(F(back, "x"), SurfaceBelow(surfaces, F(back, "x"), F(back, "y")));
        // Kunci di platform menara jaga (letak paket). Sejak 13 Desember 2026 checkpoint bukan batas satu arah, jadi pemain bisa
        // kembali dari menara ke palka walau sudah melewati CP4.
        var ik = j["item_kunci"][0];
        float keyX = F(ik, "x") + F(ik, "w") * 0.5f;
        KeyPickup(map, map.root, "Kunci_Palka", kunci, Sheet(k + "item_kunci_6frame_16x16.png"), keyX, SurfaceBelow(surfaces, keyX, F(ik, "y")));

        // Ruang Pemancar Radio Kota.
        var jr = JObject.Parse(File.ReadAllText(k + "ruang_rahasia_collision.json"));
        var r = c.room;
        Img(r, r.root, "Latar", Single(k + "0_latar_960x540.png"), 0, 0, -60);
        Img(r, r.root, "Utama", Single(k + "1_main_960x540.png"), 0, 0, -20);
        var lampOn = Img(r, r.root, "LampuMenyala", Single(k + "1b_lampu_menyala_960x540.png"), 0, 0, -19).gameObject;
        lampOn.SetActive(false);
        Img(r, r.root, "Depan", Single(k + "2_depan_960x540.png"), 0, 0, 30);
        foreach (var o in jr["solids"]) Solid(r, (string)o["name"], F(o, "x"), F(o, "y"), F(o, "w"), F(o, "h"));
        foreach (var o in jr["one_way_platforms"]) OneWay(r, (string)o["name"], F(o, "x"), F(o, "y"), F(o, "w"));
        foreach (var l in jr["ladders"]) LadderAt(r, r.kolisi, (string)l["name"], F(l, "x"), F(l, "y"), F(l, "w"), F(l, "y") + F(l, "h"));

        // Bahaya: genangan bersetrum (selalu aktif) dan kabel putus memercik (berselang).
        var kg = jr["kilat_genangan"];
        var kilat = Sheet(k + "kilat_genangan_3frame_128x20.png");
        var hz0 = jr["hazards"][0];
        TimedHazard(r, r.root, "GenanganBersetrum", true, false, 0f, F(hz0, "x"), F(hz0, "y"), F(hz0, "w"), F(hz0, "h"),
            Img(r, r.root, "KilatGenangan", kilat[0], F(kg, "x"), F(kg, "y"), -18), kilat, null, kilat, 10f);
        var hb = jr["hazards_berkala"][0];
        var pc = Sheet(k + "percikan_kabel_4frame_40x104.png");
        TimedHazard(r, r.root, "KabelMemercik", true, true, F(hb, "mulai"), F(hb, "x"), F(hb, "y"), F(hb, "w"), F(hb, "h"),
            Img(r, r.root, "PercikanKabel", pc[0], F(hb, "sprite_x"), F(hb, "sprite_y"), -18), Pick(pc, 0), Pick(pc, 3), Pick(pc, 1, 2), 10f);

        // Misi: jeriken → genset → siaran SOS.
        var it = jr["item"][0];
        var jeriken = KeyItem("Item_Key_Jeriken", "Jeriken bensin", k + "item_jeriken_6frame_24x28.png", k + "item_jeriken_6frame_24x28.png");
        KeyPickup(r, r.root, "Jeriken_Bensin", jeriken, Sheet(k + "item_jeriken_6frame_24x28.png"), F(it, "x") + F(it, "w") * 0.5f, F(it, "y") + F(it, "h"));
        var oa = jr["lampu_on_air"];
        var onAir = Sheet(k + "lampu_on_air_2frame_64x30.png");
        Img(r, r.root, "LampuOnAir_Mati", onAir[0], F(oa, "x"), F(oa, "y"), -18);
        var onAirOn = Img(r, r.root, "LampuOnAir_Nyala", onAir[1], F(oa, "x"), F(oa, "y"), -17).gameObject;
        var gs = jr["objek_misi"][0];
        var gf = Sheet(k + "genset_3frame_152x112.png");
        var genset = Objective(r, r.root, "Genset", gs["area"], Img(r, r.root, "Genset", gf[0], F(gs, "sprite_x"), F(gs, "sprite_y"), -18), 8f,
            null, Pick(gf, 0), null, Pick(gf, 1, 2), jeriken, "Genset kosong. Butuh jeriken bensin", null, null,
            "Genset menyala. Lampu dan pemancar hidup", new[] { lampOn, onAirOn });
        var ms = jr["objek_misi"][1];
        var lf = Sheet(k + "layar_siaran_3frame_18x14.png");
        var siaran = Objective(r, r.root, "MejaSiaran", ms["area"], Img(r, r.root, "LayarSiaran", lf[0], F(ms, "layar_x"), F(ms, "layar_y"), -17), 4f,
            Pick(lf, 0), Pick(lf, 1), null, Pick(lf, 2), null, null, genset, "Tidak ada listrik. Nyalakan genset dulu",
            "SOS terkirim ke Zona Aman", null);
        onAirOn.SetActive(false);
        Group(r.root, new[] { genset, siaran }, c.chest, null, null, null, "SOS terkirim. Peti amunisi khusus terbuka");

        var sp = jr["spawn"];
        var exitArea = new JObject { ["x"] = 120, ["y"] = 28, ["w"] = 40, ["h"] = 188 }; // seluruh tangga palka, bisa dari lantai
        Common(c, new Vector2(F(sp, "x"), F(sp, "y")), exitArea, new Vector2(72f, 216f),
            new[] { new Vector2(470f, 480f), new Vector2(840f, 480f) });
        Save(c);
    }

    // ================= Level 2: Pabrik, pintu kolong catwalk I → Ruang Pompa B1 =================

    static void BuildPabrik()
    {
        string d = Maps + "Pabrik/", k = d + "Rahasia/";
        var c = Open("Level2_Factory", "SM_HiddenArmory", "PintuServis_F3", "TitikKembali_Armory");
        var j = JObject.Parse(File.ReadAllText(d + "level_pabrik.json"));
        var segs = j["segmen"];
        JToken Seg(string n) => segs.First(s => (string)s["nama"] == n);
        var kor = Seg("Koridor"); var are = Seg("ArenaBoss"); var rr = Seg("RuangRahasia");
        var map = MapSection(c, "Koridor", F(kor, "tinggi"));
        var arena = NewSection(map.root.parent, "Arena", F(are, "tinggi"), new Vector2(F(are, "offset_x") / Ppu, F(are, "offset_y") / Ppu));
        foreach (var (seg, sec) in new[] { (kor, map), (are, arena) })
            foreach (var l in seg["objek"].Where(o => (string)o["type"] == "ladder"))
                LadderAt(sec, sec.root, (string)l["name"], F(l, "x"), F(l, "y"), F(l, "w"), F(l, "y") + F(l, "h"));
        var korObj = kor["objek"];
        var surfaces = korObj.Where(o => (string)o["type"] == "platform").Select(o => (F(o, "x"), F(o, "y"), F(o, "w"))).ToList();

        var door = korObj.First(o => (string)o["type"] == "pintu_rahasia");
        var box = korObj.First(o => (string)o["type"] == "pengunci");
        var sekring = KeyItem("Item_Key_Sekring", "Sekring", k + "ikon_hud_sekring_16x16.png", k + "item_sekring_6frame_16x16.png");
        var area = new JObject { ["x"] = box["area_x"], ["y"] = box["area_y"], ["w"] = box["area_w"], ["h"] = box["area_h"] };
        EntranceDoor(c, map, sekring, "Pintu terkunci listrik. Kotak sekringnya rusak, butuh sekring", "Pintu bergeser terbuka",
            k + "pintu_rahasia_8frame_52x72.png", F(door, "x"), F(door, "y"), new[] { 0 }, new[] { 1, 2, 3, 4, 5 }, new[] { 6, 7 }, 10f, area,
            k + "kotak_sekring_4frame_20x28.png", F(box, "x"), F(box, "y"), new[] { 0, 1 }, new[] { 2, 3 }, new[] { "Lampu" });
        c.ret.transform.position = map.W(F(door, "titik_x"), F(door, "titik_y"));
        var item = korObj.First(o => (string)o["type"] == "item");
        KeyPickup(map, map.root, "Sekring", sekring, Sheet(k + "item_sekring_6frame_16x16.png"), F(item, "x") + 8f,
            SurfaceBelow(surfaces, F(item, "x") + 8f, F(item, "y")));

        // Ruang Pompa B1 (skala 1x).
        var r = c.room;
        Img(r, r.root, "Dinding", Single(k + "rr_0_dinding.png"), 0, 0, -60);
        Img(r, r.root, "Mesin", Single(k + "rr_1_mesin.png"), 0, 0, -50);
        // Proyek memakai color space Linear: lapisan cahaya semi-transparan tampil kira-kira 2× lebih terang dari gambar paket
        // (dibuat di sRGB), jadi alpha-nya diturunkan agar mirip komposit paket.
        Img(r, r.root, "Cahaya", Single(k + "rr_2_cahaya.png"), 0, 0, -45).color = new Color(1f, 1f, 1f, 0.45f);
        Img(r, r.root, "Platform", Single(k + "rr_3_platform.png"), 0, 0, -20);
        Img(r, r.root, "Depan", Single(k + "rr_4_depan.png"), 0, 0, 30);
        var uap = Sheet(k + "uap_6frame_40x100.png");
        var katup = Sheet(k + "katup_5frame_32x32.png");
        var vents = new List<MonoBehaviour>();
        var valves = new List<SecretObjective>();
        JToken exitArea = null; Vector2 spawn = Vector2.zero; SpriteRenderer panel = null;
        foreach (var o in rr["objek"])
        {
            string type = (string)o["type"], name = (string)o["name"];
            switch (type)
            {
                case "platform": if ((bool?)o["one_way"] == true) OneWay(r, name, F(o, "x"), F(o, "y"), F(o, "w")); else Solid(r, name, F(o, "x"), F(o, "y"), F(o, "w"), F(o, "h")); break;
                case "dinding": Solid(r, name, F(o, "x"), F(o, "y"), F(o, "w"), F(o, "h")); break;
                case "hazard": Pit(r, name, F(o, "x"), F(o, "y"), F(o, "w"), F(o, "h")); break;
                case "stairs": Stairs(r, name, F(o, "x1"), F(o, "y1"), F(o, "x2"), F(o, "y2")); break;
                case "ladder": LadderAt(r, r.kolisi, name, F(o, "x"), F(o, "y"), F(o, "w"), F(o, "y") + F(o, "h")); break;
                case "pintu_rahasia":
                    exitArea = new JObject { ["x"] = o["x"], ["y"] = o["y"], ["w"] = o["w"], ["h"] = o["h"] };
                    spawn = new Vector2(F(o, "titik_x"), F(o, "titik_y"));
                    break;
                case "uap":
                    vents.Add(TimedHazard(r, r.root, name, false, true, F(o, "mulai"), F(o, "x"), F(o, "y"), F(o, "w"), F(o, "h"),
                        Img(r, r.root, "Uap_" + name, uap[0], F(o, "sprite_x"), F(o, "sprite_y"), -18), Pick(uap, 0), Pick(uap, 1), Pick(uap, 2, 3, 4), 10f));
                    break;
                case "katup":
                    var a = new JObject { ["x"] = o["area_x"], ["y"] = o["area_y"], ["w"] = o["area_w"], ["h"] = o["area_h"] };
                    valves.Add(Objective(r, r.root, name, a, Img(r, r.root, "Katup_" + name, katup[0], F(o, "x"), F(o, "y"), -18), 10f,
                        null, Pick(katup, 0), Pick(katup, 1, 2, 3, 0, 1, 2, 3), Pick(katup, 4), null, null, null, null,
                        $"Katup {valves.Count + 1} tertutup", null));
                    break;
                case "panel":
                    panel = Img(r, r.root, "PanelKatup", Sheet(k + "panel_katup_4frame_40x36.png")[0], F(o, "x"), F(o, "y"), -18);
                    break;
            }
        }
        Group(r.root, valves.ToArray(), c.chest, vents.ToArray(), panel, Sheet(k + "panel_katup_4frame_40x36.png"),
            "Ketiga katup tertutup. Pompa racun mati, uap berhenti. Peti amunisi khusus terbuka");
        Common(c, spawn, exitArea, new Vector2(180f, 188f), new[] { new Vector2(200f, 498f), new Vector2(880f, 498f) });
        Save(c);
    }

    // ================= Level 3: Lab, loker 07 → Lab Rahasia Proyek-07 =================

    static void BuildLab()
    {
        string d = Maps + "Lab/", k = d + "Rahasia/";
        var c = Open("Level3_ContaminatedZone", "SM_CoreLaboratory", "PintuLab_C3", "TitikKembali_Lab");
        var j = JObject.Parse(File.ReadAllText(d + "collision.json"));
        var map = MapSection(c, "Lab", 540f);
        var surfaces = j["lantai"].Concat(j["platform"]).Select(o => (F(o, "x"), F(o, "y"), F(o, "w"))).ToList();
        var tangga = Child(map.root, "Tangga");
        foreach (var l in j["tangga_panjat"]) LadderAt(map, tangga, (string)l["nama"], F(l, "x"), F(l, "y_atas"), F(l, "w"), F(l, "y_bawah"));

        var p = j["pintu_rahasia"];
        var kartu = KeyItem("Item_Key_KartuID", "Kartu ID Proyek-07", k + "ikon_hud_kartu_id_16x16.png", k + "item_kartu_id_6frame_16x16.png");
        var pk = p["pembaca_kartu"];
        EntranceDoor(c, map, kartu, "Loker terkunci. Pembaca kartu butuh kartu ID", "Loker 07 terbuka",
            k + "loker_rahasia_8frame_64x116.png", F(p, "sprite_x"), F(p, "sprite_y"), new[] { 0, 1 }, new[] { 2, 3, 4, 5 }, new[] { 6, 7 }, 8f,
            p["area_interaksi"], k + "pembaca_kartu_4frame_18x24.png", F(pk, "x"), F(pk, "y"), new[] { 0, 1 }, new[] { 2, 3 }, new[] { "Lampu" });
        var back = p["spawn_kembali"];
        c.ret.transform.position = map.W(F(back, "x"), F(back, "y"));
        var it = j["item_kunci"];
        KeyPickup(map, map.root, "Kartu_ID", kartu, Sheet(k + "item_kartu_id_6frame_16x16.png"), F(it, "x") + 8f,
            SurfaceBelow(surfaces, F(it, "x") + 8f, F(it, "y")));

        // Lab Rahasia Proyek-07.
        var jr = JObject.Parse(File.ReadAllText(k + "ruang_rahasia_collision.json"));
        var r = c.room;
        Img(r, r.root, "Dinding", Single(k + "layer0_dinding.png"), 0, 0, -60);
        Img(r, r.root, "Peralatan", Single(k + "layer1_peralatan_rahasia.png"), 0, 0, -50);
        Img(r, r.root, "Platform", Single(k + "layer2_platform_gameplay.png"), 0, 0, -20);
        Img(r, r.root, "Depan", Single(k + "layer3_foreground.png"), 0, 0, 30);
        foreach (var o in jr["lantai"]) Solid(r, "lantai", F(o, "x"), F(o, "y"), F(o, "w"), 540f - F(o, "y"));
        foreach (var o in jr["dinding"]) Solid(r, (string)o["nama"] ?? "dinding", F(o, "x"), F(o, "y"), F(o, "w"), F(o, "h"));
        foreach (var o in jr["lubang"]) Pit(r, "cairan_beracun", F(o, "x"), F(o, "y_permukaan") - 12f, F(o, "w"), 540f - F(o, "y_permukaan") + 12f);
        var rs = jr["platform"].Select(o => (F(o, "x"), F(o, "y"), F(o, "w"))).Concat(jr["lantai"].Select(o => (F(o, "x"), F(o, "y"), F(o, "w")))).ToList();
        foreach (var o in jr["platform"])
        {
            if ((string)o["tipe"] == "one_way") { OneWay(r, (string)o["nama"], F(o, "x"), F(o, "y"), F(o, "w")); continue; }
            // Benda padat tanpa tinggi: memanjang ke pijakan pertama di bawahnya (seperti LabCollision di BuildUjiMap).
            float below = rs.Where(t => t.Item2 > F(o, "y") + 1f && t.Item1 < F(o, "x") + F(o, "w") && t.Item1 + t.Item3 > F(o, "x")).Select(t => t.Item2).DefaultIfEmpty(480f).Min();
            Solid(r, (string)o["nama"], F(o, "x"), F(o, "y"), F(o, "w"), below - F(o, "y"));
        }
        foreach (var l in jr["tangga_panjat"]) LadderAt(r, r.kolisi, (string)l["nama"], F(l, "x"), F(l, "y_atas"), F(l, "w"), F(l, "y_bawah"));

        // Bahaya berselang: tetesan racun (gas, Tabel Data 8) dan pagar listrik.
        foreach (var o in jr["bahaya_berkala"])
        {
            bool electric = (string)o["tipe"] == "listrik";
            string file = electric ? "pagar_listrik_4frame_40x88.png" : "tetesan_racun_4frame_20x308.png";
            var f = Sheet(k + file);
            TimedHazard(r, r.root, (string)o["nama"], electric, true, F(o, "mulai"), F(o, "x"), F(o, "y"), F(o, "w"), F(o, "h"),
                Img(r, r.root, "Gambar_" + (string)o["nama"], f[0], F(o, "sprite_x"), F(o, "sprite_y"), -18), Pick(f, 0), Pick(f, 1), Pick(f, 2, 3), 10f);
        }

        // Misi: ambil serum + unduh data.
        var sm = jr["objek_misi"][0];
        var sf = Sheet(k + "lemari_serum_2frame_56x72.png");
        var serum = Objective(r, r.root, "LemariSerum", sm["area"], Img(r, r.root, "LemariSerum", sf[0], F(sm, "sprite_x"), F(sm, "sprite_y"), -18), 4f,
            null, Pick(sf, 0), null, Pick(sf, 1), null, null, null, null, "Serum penawar diambil", null);
        var tm = jr["objek_misi"][1];
        var tf = Sheet(k + "terminal_data_3frame_128x104.png");
        var terminal = Objective(r, r.root, "TerminalData", tm["area"], Img(r, r.root, "TerminalData", tf[0], F(tm, "sprite_x"), F(tm, "sprite_y"), -18), 8f,
            null, Pick(tf, 0), Pick(tf, 1, 1, 1, 1, 1, 1, 1, 1), Pick(tf, 2), null, null, null, null, "Data Proyek-07 terunduh", null);
        Group(r.root, new[] { serum, terminal }, c.chest, null, null, null, "Serum dan data didapat. Peti amunisi khusus terbuka");

        var pk2 = jr["pintu_kembali"];
        var sp = jr["spawn_pemain_saran"];
        Common(c, new Vector2(F(sp, "x"), F(sp, "y")), pk2, new Vector2(776f, 480f), new[] { new Vector2(640f, 480f), new Vector2(360f, 480f) });
        Save(c);
    }
}
