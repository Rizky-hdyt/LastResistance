using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LastResistance.Bosses;
using LastResistance.Core;
using LastResistance.Level;
using LastResistance.Lives;
using LastResistance.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;
using Object = UnityEngine.Object;

// Uji coba 3 map baru (12 Desember 2026): scene Uji_Kota, Uji_Pabrik, Uji_Lab disalin dari Level1_RuinedCity (pemain, HUD,
// nyawa tetap jalan), isi level lama dibuang, lalu layer gambar map dan kolisi dari file JSON paket map dipasang.
// Revisi Rex 64 px (map_revisi_rex64.zip): Kota dan Lab sudah digambar 2x oleh pembuat map, jadi semua map PPU 32.
// Boss Mutant Zombie di ruang boss kota (Level 1), boss Sang Jagal di arena pabrik (Level 2).
// Tangga panjat belum dibuat (menunggu GDD), tangga miring dibuat sebagai anak tangga satu arah setinggi 1 tile.
// OpenScene (Single) membuang aset yang tidak dipakai scene, jadi semua aset dimuat sesudah scene dibuka.
public static class BuildUjiMap
{
    const string Root = "Assets/_Project";
    const string Maps = Root + "/Art/Environment/Maps/";
    const string BossArt = Root + "/Art/Bosses/MutantZombie/";
    const string JagalArt = Root + "/Art/Bosses/SangJagal/";
    // 14 Desember 2026: boss Level 1 = Satpam Mutan (satpam_mutan_rapi_v2, frame 192 x 128, tinggi 96 px), boss Level 2 =
    // Sang Jagal v2 (jagal_rapi_v2, frame 192 x 128, rantai 288 x 128, tinggi 96 px). Strip disalin AgentScripts/ImporBossBaru.cs.
    const string SatpamArt = Root + "/Art/Bosses/SatpamMutan/";
    const string EfekArt = Root + "/Art/Bosses/Efek/"; // efek boss ronde 3 (14 Desember 2026): debu, cakar Jagal, sulur Satpam
    const float JagalScale = 96f / 70f; // tubuh Sang Jagal v2 dibanding sprite paket pertama (70 px), README paket: ±1,37
    const float Ppu = 32f;
    const string Src = Root + "/Scenes/Level1_RuinedCity.unity";
    const string SceneDir = Root + "/Scenes/Uji/";
    const int GroundLayer = 6, EnemyLayer = 8;
    const float CamHalfW = 10f, CamHalfH = 5.625f;

    static StringBuilder log;

    public static string Run(string which)
    {
        log = new StringBuilder();
        ImportAll();
        if (!AssetDatabase.IsValidFolder(Root + "/Scenes/Uji")) AssetDatabase.CreateFolder(Root + "/Scenes", "Uji");
        if (!AssetDatabase.IsValidFolder(Root + "/Prefabs/Bosses")) AssetDatabase.CreateFolder(Root + "/Prefabs", "Bosses");
        if (which == "all" || which == "kota") BuildKota();
        if (which == "all" || which == "pabrik") BuildPabrik();
        if (which == "all" || which == "lab") BuildLab();
        if (which == "levels" || which == "level1") BuildLevel1();
        if (which == "levels" || which == "level2") BuildLevel2();
        if (which == "levels" || which == "level3") BuildLevel3();
        AddToBuildSettings();
        return log.ToString();
    }

    // ================= Impor =================

    static void ImportAll()
    {
        foreach (var p in Directory("Kota", "Kota/Boss", "Lab", "Lab/Boss", "Pabrik", "Pabrik/Arena")) ImportLayer(p, Ppu);
        ImportJagal();
        // Satpam Mutan: satpam_<animasi>_192x128_<N>frame.png, kaki di baris paling bawah (BACA_DULU: pivot Bottom).
        foreach (var f in System.IO.Directory.GetFiles(SatpamArt, "satpam_*.png").Select(f => f.Replace('\\', '/')))
        {
            var m = System.Text.RegularExpressions.Regex.Match(System.IO.Path.GetFileName(f), @"_(\d+)x(\d+)_(\d+)frame");
            ImportSheet(f, int.Parse(m.Groups[3].Value), int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value), new Vector2(0.5f, 0f));
        }
        // Efek ronde 3: frame 192 x 128. BACA_DULU: pivot Bottom untuk efek GROUND (debu; sulur frame 4-6 rata lantai dan
        // frame 1-3 di tengah tinggi frame), Center untuk efek CENTER (cakar Jagal).
        if (System.IO.Directory.Exists(EfekArt))
            foreach (var f in System.IO.Directory.GetFiles(EfekArt, "*_192x128_*frame.png").Select(f => f.Replace("\\", "/")))
            {
                int n = int.Parse(System.Text.RegularExpressions.Regex.Match(System.IO.Path.GetFileName(f), @"_(\d+)frame").Groups[1].Value);
                bool center = System.IO.Path.GetFileName(f).StartsWith("jagal_efek_cakar");
                ImportSheet(f, n, 192, 128, center ? new Vector2(0.5f, 0.5f) : new Vector2(0.5f, 0f));
            }
        ImportSheet(BossArt + "VFX/projectile_fly.png", 4, 61, 31, new Vector2(0.65f, 0.5f));
        ImportSheet(BossArt + "VFX/projectile_impact.png", 4, 66, 65, new Vector2(0.5f, 0.5f));
        ImportSingle(BossArt + "VFX/slam_shockwave.png", new Vector2(0.5f, 0.1f));
        ImportSingle(BossArt + "VFX/poison_puddle.png", new Vector2(0.5f, 0.2f));
        ImportSingle(BossArt + "VFX/acid_splash.png", new Vector2(0.5f, 0.5f));
        ImportSingle(BossArt + "VFX/spore_burst.png", new Vector2(0.5f, 0.5f));
        ImportSingle(BossArt + "VFX/spore_cloud_a.png", new Vector2(0.5f, 0.15f));
        AssetDatabase.SaveAssets();
    }

    static IEnumerable<string> Directory(params string[] subs) =>
        subs.SelectMany(s => System.IO.Directory.GetFiles(Maps + s, "*.png").Select(f => f.Replace('\\', '/')));

    static TextureImporter Base(string path, float ppu)
    {
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        ti.textureType = TextureImporterType.Sprite;
        ti.spritePixelsPerUnit = ppu;
        ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        ti.maxTextureSize = 8192;
        ti.wrapMode = TextureWrapMode.Clamp;
        return ti;
    }

    static void ImportLayer(string path, float ppu)
    {
        var ti = Base(path, ppu);
        if (path.EndsWith("pintu_spritesheet_8frame_144x144.png"))
        {
            ti.spriteImportMode = SpriteImportMode.Multiple;
#pragma warning disable 618
            ti.spritesheet = Enumerable.Range(0, 8).Select(i => new SpriteMetaData
            { name = $"pintu_{i}", rect = new Rect(i * 144, 0, 144, 144), alignment = (int)SpriteAlignment.TopLeft, pivot = new Vector2(0f, 1f) }).ToArray();
#pragma warning restore 618
        }
        else
        {
            ti.spriteImportMode = SpriteImportMode.Single;
            var st = new TextureImporterSettings(); ti.ReadTextureSettings(st);
            st.spriteAlignment = (int)SpriteAlignment.TopLeft; st.spritePivot = new Vector2(0f, 1f); st.spriteMeshType = SpriteMeshType.FullRect;
            ti.SetTextureSettings(st);
        }
        ti.SaveAndReimport();
    }

    static void ImportSingle(string path, Vector2 pivot)
    {
        var ti = Base(path, 32);
        ti.spriteImportMode = SpriteImportMode.Single;
        var st = new TextureImporterSettings(); ti.ReadTextureSettings(st);
        st.spriteAlignment = (int)SpriteAlignment.Custom; st.spritePivot = pivot;
        ti.SetTextureSettings(st);
        ti.SaveAndReimport();
    }

    static void ImportSheet(string path, int frames, int fw, int fh, Vector2 pivot)
    {
        var ti = Base(path, 32);
        ti.spriteImportMode = SpriteImportMode.Multiple;
        string prefix = System.IO.Path.GetFileNameWithoutExtension(path);
#pragma warning disable 618
        ti.spritesheet = Enumerable.Range(0, frames).Select(i => new SpriteMetaData
        { name = $"{prefix}_{i}", rect = new Rect(i * fw, 0, fw, fh), alignment = (int)SpriteAlignment.Custom, pivot = pivot }).ToArray();
#pragma warning restore 618
        ti.SaveAndReimport();
    }

    // Sang Jagal: satu baris per animasi, frame 160x96, kaki di dasar frame (README paket: pivot tengah-bawah).
    // Nama file "<anim>_<n>frame_<fps>fps.png". Efek berupa gambar satuan "<efek>_<nn>.png".
    static void ImportJagal()
    {
        foreach (var f in System.IO.Directory.GetFiles(JagalArt, "*.png").Select(f => f.Replace('\\', '/')))
        {
            var m = System.Text.RegularExpressions.Regex.Match(System.IO.Path.GetFileName(f), @"_(\d+)frame_");
            int n = int.Parse(m.Groups[1].Value);
            var size = PngSize(f); // v2: 192 x 128 (rantai 288 x 128); paket pertama 160 x 96
            ImportSheet(f, n, size.x / n, size.y, new Vector2(0.5f, 0f));
        }
        foreach (var f in System.IO.Directory.GetFiles(JagalArt + "Efek", "*.png").Select(f => f.Replace('\\', '/')))
        {
            string n = System.IO.Path.GetFileName(f);
            bool bottom = n.StartsWith("gelombang") || n.StartsWith("debu") || n.StartsWith("genangan") || n.StartsWith("cipratan") || n.StartsWith("aura");
            ImportSingle(f, bottom ? new Vector2(0.5f, 0f) : new Vector2(0.5f, 0.5f));
        }
    }

    static Vector2Int PngSize(string path)
    {
        var b = System.IO.File.ReadAllBytes(path); // header PNG: lebar dan tinggi big-endian di byte 16..23
        return new Vector2Int((b[16] << 24) | (b[17] << 16) | (b[18] << 8) | b[19], (b[20] << 24) | (b[21] << 16) | (b[22] << 8) | b[23]);
    }

    static string JagalSheet(string anim) => System.IO.Directory.GetFiles(JagalArt, anim + "_*frame_*fps.png")
        .Select(f => f.Replace('\\', '/')).First(f => System.Text.RegularExpressions.Regex.IsMatch(System.IO.Path.GetFileName(f), "^" + anim + @"_\d+frame_"));

    static Sprite[] JagalFx(string fx) => System.IO.Directory.GetFiles(JagalArt + "Efek", fx + "_*.png")
        .Where(f => System.Text.RegularExpressions.Regex.IsMatch(System.IO.Path.GetFileName(f), "^" + fx + @"_\d+\.png$"))
        .OrderBy(f => f).Select(f => Single(f.Replace('\\', '/'))).ToArray();

    static Sprite Single(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(path);

    static Sprite[] Frames(string path) => AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>()
        .OrderBy(s => int.Parse(s.name.Substring(s.name.LastIndexOf('_') + 1))).ToArray();

    // ================= Data JSON =================

    [Serializable] class R
    {
        public string name, nama, tipe, type;
        public float x, y, w, h, x0, y0, x1, y1, x2, y2, y_permukaan;
        public bool one_way;
        public string Label => !string.IsNullOrEmpty(name) ? name : !string.IsNullOrEmpty(nama) ? nama : "objek";
    }
    [Serializable] class P { public float x, y; }
    [Serializable] class KotaJ { public R[] solids, one_way_platforms, hazards; public P spawn, boss_spawn; public R goal; }
    [Serializable] class LabJ { public R[] lantai, lubang, platform, dinding, tangga_miring; public R pintu_keluar, pintu_masuk; public P spawn_pemain_saran, spawn_boss_saran; }
    [Serializable] class Seg { public string nama; public float offset_x, offset_y, lebar, tinggi; public R[] objek; }
    [Serializable] class PabrikJ { public float spawn_x, spawn_y; public Seg[] segmen; }

    // JsonUtility tidak bisa membaca tipe dari assembly sementara script run, jadi memakai Newtonsoft (sudah ada di proyek).
    static T Json<T>(string path) => Newtonsoft.Json.JsonConvert.DeserializeObject<T>(System.IO.File.ReadAllText(path));

    /// <summary>Satu bagian map: koordinat piksel gambar (0,0 kiri atas, y ke bawah) → koordinat dunia (unit).</summary>
    class Section
    {
        public float ppu, heightPx;
        public Vector2 origin; // pojok kiri bawah gambar di dunia
        public Transform root, kolisi;
        public Vector2 W(float x, float y) => new Vector2(origin.x + x / ppu, origin.y + (heightPx - y) / ppu);
        public float Top => origin.y + heightPx / ppu;
    }

    // ================= Scene =================

    class Ctx
    {
        public UnityEngine.SceneManagement.Scene scene;
        public List<Transform> all;
        public Transform map;
        public CameraFollow cam;
        public Transform level;
        public Dictionary<string, Transform> kept = new Dictionary<string, Transform>();
        public Dictionary<string, Vector3> oldPos = new Dictionary<string, Vector3>();
        public Transform Find(string n) => all.First(t => t != null && t.name == n);
        public void Refresh() => all = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToList();
    }

    static Ctx OpenCopy(string name, string areaAsset)
    {
        string dst = SceneDir + name + ".unity";
        AssetDatabase.DeleteAsset(dst);
        AssetDatabase.CopyAsset(Src, dst);
        var c = new Ctx { scene = EditorSceneManager.OpenScene(dst, OpenSceneMode.Single) };
        c.all = c.scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToList();

        // Isi level lama dibuang: segmen, checkpoint, bangunan, hiasan, Secret Mission, latar.
        var level = c.Find("Level");
        foreach (Transform t in level.Cast<Transform>().ToList())
            if (t.name != "Ground" && t.name != "Decor") Object.DestroyImmediate(t.gameObject);
        level.Find("Ground").GetComponent<Tilemap>().ClearAllTiles();
        level.Find("Decor").GetComponent<Tilemap>().ClearAllTiles();
        foreach (Transform t in c.Find("Background").Cast<Transform>().ToList()) Object.DestroyImmediate(t.gameObject);
        var sky = c.Find("Main Camera").Find("BG_Sky"); if (sky != null) sky.gameObject.SetActive(false);
        c.all = c.scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToList();

        // Gambar map sudah berisi cahaya sendiri: cahaya global netral.
        var light = c.Find("Global Light 2D").GetComponent<Light2D>();
        light.color = Color.white; light.intensity = 1f;

        var area = AssetDatabase.LoadAssetAtPath<AreaData>(Root + "/Data/" + areaAsset + ".asset");
        SetRef(c.Find("AreaContext").GetComponent<AreaContext>(), "data", area);

        c.cam = c.Find("Main Camera").GetComponent<CameraFollow>();
        c.cam.GetComponent<Camera>().backgroundColor = new Color(0.05f, 0.04f, 0.08f);
        c.map = new GameObject("Map_Uji").transform;
        return c;
    }

    static void Finish(Ctx c, Vector2 spawnFeet, Vector2 bMin, Vector2 bMax)
    {
        var spawn = c.Find("PlayerSpawn");
        spawn.position = spawnFeet + new Vector2(0f, 1f);
        c.Find("Player_Rex").position = spawnFeet + new Vector2(0f, 1f);
        var lm = c.Find("LivesManager").GetComponent<LivesManager>();
        SetRef(lm, "areaStart", spawn);

        SetBounds(c.cam, bMin, bMax);
        float cx = Mathf.Clamp(spawnFeet.x, bMin.x + CamHalfW, bMax.x - CamHalfW);
        float cy = Mathf.Clamp(spawnFeet.y + 1f, bMin.y + CamHalfH, bMax.y - CamHalfH);
        c.cam.transform.position = new Vector3(cx, cy, c.cam.transform.position.z);

        var pit = c.Find("PitZone_Bawah");
        pit.position = new Vector3((bMin.x + bMax.x) * 0.5f + 20f, bMin.y - 4f, 0f);
        var pc = pit.GetComponent<BoxCollider2D>(); pc.size = new Vector2(bMax.x - bMin.x + 80f, 2f); pc.offset = Vector2.zero;

        EditorSceneManager.MarkSceneDirty(c.scene);
        EditorSceneManager.SaveScene(c.scene);
        log.Append($"{c.scene.name}: disimpan. Spawn {spawnFeet}, kamera {bMin}..{bMax}\n");
    }

    static Section NewSection(Ctx c, string name, float ppu, float heightPx, Vector2 origin)
    {
        var s = new Section { ppu = ppu, heightPx = heightPx, origin = origin };
        s.root = new GameObject(name).transform; s.root.SetParent(c.map, false);
        s.kolisi = new GameObject("Kolisi").transform; s.kolisi.SetParent(s.root, false);
        return s;
    }

    // ----- Layer gambar -----

    /// <summary>Layer gambar. parallax &lt; 0 = diam di dunia; 0..1 = ParallaxLayer (0 = diam, 1 = menempel kamera).</summary>
    static void Layer(Section s, string sprite, string name, int order, float parallax = -1f, bool tile = false, float factorY = -1f, Vector2? at = null)
    {
        var sp = Single(sprite);
        if (sp == null) { log.Append($"  ! sprite tidak ada: {sprite}\n"); return; }
        float w = sp.rect.width / sp.pixelsPerUnit;
        var go = new GameObject(name);
        go.transform.SetParent(s.root, false);
        Vector2 topLeft = at ?? new Vector2(s.origin.x, s.Top);
        go.transform.position = topLeft;
        int copies = tile ? 3 : 1;
        for (int i = 0; i < copies; i++)
        {
            var child = new GameObject(tile ? $"Salinan_{i}" : "Gambar");
            child.transform.SetParent(go.transform, false);
            child.transform.localPosition = new Vector3(tile ? (i - 1) * w : 0f, 0f, 0f);
            var sr = child.AddComponent<SpriteRenderer>();
            sr.sprite = sp; sr.sortingOrder = order;
        }
        if (parallax >= 0f)
        {
            var pl = go.AddComponent<ParallaxLayer>();
            var so = new SerializedObject(pl);
            so.FindProperty("factorX").floatValue = parallax;
            so.FindProperty("factorY").floatValue = factorY >= 0f ? factorY : parallax;
            so.FindProperty("width").floatValue = w;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    // ----- Kolisi -----

    static GameObject Box(Section s, string name, float x, float y, float w, float h, int layer, bool trigger = false)
    {
        var go = new GameObject(name) { layer = layer };
        go.transform.SetParent(s.kolisi, false);
        var center = s.W(x + w * 0.5f, y + h * 0.5f);
        go.transform.position = center;
        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(w / s.ppu, h / s.ppu);
        col.isTrigger = trigger;
        return go;
    }

    static void Solid(Section s, string name, float x, float y, float w, float h) => Box(s, "Padat_" + name, x, y, w, Mathf.Max(h, 1f), GroundLayer);

    static void OneWay(Section s, string name, float x, float y, float w)
    {
        var go = new GameObject("SatuArah_" + name) { layer = GroundLayer };
        go.transform.SetParent(s.kolisi, false);
        go.transform.position = s.W(x, y);
        var col = go.AddComponent<BoxCollider2D>();
        float wu = w / s.ppu;
        col.size = new Vector2(wu, 0.25f); col.offset = new Vector2(wu * 0.5f, -0.125f); col.usedByEffector = true;
        var eff = go.AddComponent<PlatformEffector2D>(); eff.useOneWay = true; eff.surfaceArc = 160f;
    }

    static void Pit(Section s, string name, float x, float y, float w, float h)
    {
        var go = Box(s, "Lubang_" + name, x, y, w, h, 0, true);
        go.AddComponent<PitZone>();
    }

    /// <summary>Tangga miring sebagai anak tangga satu arah, tiap 1 tile naik (tangga panjat/miring menunggu GDD).</summary>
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

    static Checkpoint MakeCheckpoint(Section s, string name, Vector2 feetWorld)
    {
        var go = new GameObject(name);
        go.transform.SetParent(s.root, false);
        go.transform.position = feetWorld;
        var col = go.AddComponent<BoxCollider2D>(); col.isTrigger = true; col.size = new Vector2(1f, 3f); col.offset = new Vector2(0f, 1.5f);
        return go.AddComponent<Checkpoint>();
    }

    static void Door(Section from, string name, R rect, Checkpoint dest, CameraFollow cam, Vector2 bMin, Vector2 bMax)
    {
        var go = Box(from, "Pintu_" + name, rect.x, rect.y, rect.w, rect.h, 0, true);
        go.transform.SetParent(from.root, true);
        var door = go.AddComponent<MapDoor>();
        var so = new SerializedObject(door);
        so.FindProperty("destination").objectReferenceValue = dest;
        so.FindProperty("cameraFollow").objectReferenceValue = cam;
        so.FindProperty("boundsMin").vector2Value = bMin;
        so.FindProperty("boundsMax").vector2Value = bMax;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void BoundsZone(Section s, string name, Vector2 min, Vector2 max, CameraFollow cam, Vector2 bMin, Vector2 bMax)
    {
        var go = new GameObject("ZonaKamera_" + name);
        go.transform.SetParent(s.root, false);
        go.transform.position = (min + max) * 0.5f;
        var col = go.AddComponent<BoxCollider2D>(); col.isTrigger = true; col.size = max - min;
        var z = go.AddComponent<CameraBoundsZone>();
        var so = new SerializedObject(z);
        so.FindProperty("cameraFollow").objectReferenceValue = cam;
        so.FindProperty("boundsMin").vector2Value = bMin;
        so.FindProperty("boundsMax").vector2Value = bMax;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ================= Kota (Level 1) =================

    static void BuildKota()
    {
        var c = OpenCopy("Uji_Kota", "Area_RuinedCity");
        var k = KotaMap(c, 52f + 16f);
        // Pemicu pertarungan: seluruh ruang kecuali 4 tile pertama dari pintu masuk.
        MakeArenaTrigger(k.r, k.r.W(k.jb.spawn.x + 128f, 540f), k.r.W(960f, 0f), k.boss, null, null);
        Finish(c, k.s.W(k.j.spawn.x, k.j.spawn.y), k.lvMin, k.lvMax);
    }

    class KotaParts { public Section s, r; public KotaJ j, jb; public Vector2 lvMin, lvMax, rMin, rMax; public Checkpoint entry; public MutantZombieBoss boss; }

    /// <summary>Map kota + ruang boss mall (10 unit di kanan level, masuk lewat pintu kaca mall) + boss Mutant Zombie.</summary>
    static KotaParts KotaMap(Ctx c, float entryPx)
    {
        string d = Maps + "Kota/";
        var j = Json<KotaJ>(d + "collision.json");
        var s = NewSection(c, "Kota", Ppu, 540, Vector2.zero);
        Vector2 lvMin = Vector2.zero, lvMax = new Vector2(3840 / Ppu, 540 / Ppu);

        // Faktor parallax paket kota: 0 = ikut kamera … 1 = ikut dunia; ParallaxLayer kebalikannya.
        Layer(s, d + "0_langit_960x540_diam.png", "BG_Langit", -100, 1f, false, 1f, new Vector2(-5f, s.Top));
        Layer(s, d + "1_kota_jauh_1920x540_tileable.png", "BG_KotaJauh", -90, 0.85f, true);
        Layer(s, d + "2_kota_tengah_1920x540_tileable.png", "BG_KotaTengah", -80, 0.6f, true);
        Layer(s, d + "3_level_main_3840x540.png", "Level_Utama", -20);
        Layer(s, d + "4_depan_3840x540.png", "Depan", 30);

        foreach (var o in j.solids) Solid(s, o.Label, o.x, o.y, o.w, o.h);
        foreach (var o in j.one_way_platforms) OneWay(s, o.Label, o.x, o.y, o.w);
        foreach (var o in j.hazards) Pit(s, o.Label, o.x, o.y - 12f, o.w, o.h + 12f);
        log.Append($"Kota: {j.solids.Length} padat, {j.one_way_platforms.Length} satu arah, {j.hazards.Length} lubang\n");

        // Ruang boss mall, 10 unit di kanan level, masuk lewat pintu kaca mall.
        string b = d + "Boss/";
        var jb = Json<KotaJ>(b + "ruang_boss_collision.json");
        var r = NewSection(c, "Kota_RuangBoss", Ppu, 540, new Vector2(lvMax.x + 10f, 0f));
        Vector2 rMin = r.origin, rMax = r.origin + new Vector2(960 / Ppu, 540 / Ppu);
        Layer(r, b + "0_latar_960x540.png", "Latar", -60);
        Layer(r, b + "1_main_960x540.png", "Utama", -20);
        Layer(r, b + "2_depan_960x540.png", "Depan", 30);
        foreach (var o in jb.solids) Solid(r, o.Label, o.x, o.y, o.w, o.h);
        foreach (var o in jb.one_way_platforms) OneWay(r, o.Label, o.x, o.y, o.w);
        var entry = MakeCheckpoint(r, "Checkpoint_MasukRuangBoss", r.W(entryPx, jb.spawn.y));
        Door(s, "KacaMall", j.goal, entry, c.cam, rMin, rMax);
        // Batas kamera ruang boss dipasang lagi selama pemain di dalam (setelah respawn, Secret Mission mengembalikan batas level).
        BoundsZone(r, "RuangBoss", rMin + new Vector2(0.5f, -5f), rMax + new Vector2(-0.5f, 5f), c.cam, rMin, rMax);

        var boss = BuildMutantBoss(r, r.W(jb.boss_spawn.x, jb.boss_spawn.y));
        return new KotaParts { s = s, r = r, j = j, jb = jb, lvMin = lvMin, lvMax = lvMax, rMin = rMin, rMax = rMax, entry = entry, boss = boss };
    }

    static BossArena MakeArenaTrigger(Section r, Vector2 min, Vector2 max, MonoBehaviour boss, ArenaGate entrance, ArenaGate exit)
    {
        var trig = new GameObject("PemicuBoss");
        trig.transform.SetParent(r.root, false);
        trig.transform.position = (min + max) * 0.5f;
        var tc = trig.AddComponent<BoxCollider2D>(); tc.isTrigger = true; tc.size = new Vector2(Mathf.Abs(max.x - min.x), Mathf.Abs(max.y - min.y));
        var arena = trig.AddComponent<BossArena>();
        SetRef(arena, "boss", boss);
        if (entrance != null) SetRef(arena, "entranceGate", entrance);
        if (exit != null) SetRef(arena, "exitGate", exit);
        var bar = Object.FindAnyObjectByType<BossHealthBar>(FindObjectsInactive.Include);
        if (bar != null) SetRef(bar, "boss", boss); else log.Append("  ! BossHealthBar tidak ditemukan\n");
        return arena;
    }

    // ================= Pabrik (Level 2) =================

    static void BuildPabrik()
    {
        var c = OpenCopy("Uji_Pabrik", "Area_AbandonedFactory");
        var p = PabrikMap(c);
        Finish(c, new Vector2(p.j.spawn_x / 32f, p.j.spawn_y / 32f), p.kMin, p.kMax);
    }

    class PabrikParts { public PabrikJ j; public Section s, a; public Vector2 kMin, kMax, aMin, aMax; public ArenaGate entrance, exit; public SangJagalBoss boss; public BossArena arena; }

    /// <summary>Koridor pabrik + arena boss Sang Jagal (pintu masuk menutup saat bertarung, pintu keluar terbuka setelah boss kalah).</summary>
    static PabrikParts PabrikMap(Ctx c)
    {
        string d = Maps + "Pabrik/";
        var j = Json<PabrikJ>(d + "level_pabrik.json");
        var kor = j.segmen.First(g => g.nama == "Koridor");
        var are = j.segmen.First(g => g.nama == "ArenaBoss");
        var s = NewSection(c, "Pabrik_Koridor", 32, kor.tinggi, new Vector2(kor.offset_x / 32f, kor.offset_y / 32f));
        var a = NewSection(c, "Pabrik_ArenaBoss", 32, are.tinggi, new Vector2(are.offset_x / 32f, are.offset_y / 32f));

        Layer(s, d + "layer_0_langit.png", "BG_Langit", -100, 0.95f, true, 1f);
        Layer(s, d + "layer_1_dinding.png", "BG_Dinding", -95, 0.75f, true, 1f);
        Layer(s, d + "layer_2_mesin.png", "BG_Mesin", -90, 0.5f, true, 1f);
        Layer(s, d + "layer_3_cahaya.png", "BG_Cahaya", -85, 0.75f, true, 1f);
        Layer(s, d + "layer_4_platform.png", "Platform", -20);
        Layer(s, d + "layer_5_depan.png", "Depan", 30);
        string ad = d + "Arena/";
        Layer(a, ad + "arena_0_dinding.png", "Dinding", -60);
        Layer(a, ad + "arena_1_mesin.png", "Mesin", -50);
        Layer(a, ad + "arena_2_cahaya.png", "Cahaya", -45);
        Layer(a, ad + "arena_3_platform.png", "Platform", -20);
        Layer(a, ad + "arena_4_depan.png", "Depan", 30);

        foreach (var (seg, sec) in new[] { (kor, s), (are, a) })
        {
            int n = 0;
            foreach (var o in seg.objek)
            {
                switch (o.type)
                {
                    case "platform": if (o.one_way) OneWay(sec, o.Label, o.x, o.y, o.w); else Solid(sec, o.Label, o.x, o.y, o.w, o.h); n++; break;
                    case "dinding": Solid(sec, o.Label, o.x, o.y, o.w, o.h); n++; break;
                    case "hazard": Pit(sec, o.Label, o.x, o.y, o.w, o.h); n++; break;
                    case "stairs": Stairs(sec, o.Label, o.x1, o.y1, o.x2, o.y2); n++; break;
                }
            }
            log.Append($"Pabrik {seg.nama}: {n} objek kolisi (tangga panjat dilewati)\n");
        }
        Solid(s, "batas_kiri", -16f, 0f, 16f, kor.tinggi);

        float korW = kor.lebar / 32f;
        Vector2 kMin = s.origin, kMax = s.origin + new Vector2(korW, kor.tinggi / 32f);
        Vector2 aMin = a.origin, aMax = a.origin + new Vector2(are.lebar / 32f, are.tinggi / 32f);
        BoundsZone(s, "Koridor", kMin + new Vector2(-2f, -5f), new Vector2(kMax.x - 1f, kMax.y + 5f), c.cam, kMin, kMax);
        BoundsZone(a, "Arena", new Vector2(aMin.x + 2f, aMin.y - 5f), aMax + new Vector2(2f, 5f), c.cam, aMin, aMax);

        // Boss Level 2 Sang Jagal. Pintu masuk menutup saat pertarungan mulai, pintu keluar terbuka setelah boss kalah (README paket).
        const float floorPx = 498f; // permukaan lantai_arena
        var entrance = MakeGate(a, "Pintu_Masuk", are.objek.First(o => o.Label == "pintu_masuk"), ad + "pintu_masuk.png", false);
        var exit = MakeGate(a, "Pintu_Keluar", are.objek.First(o => o.Label == "pintu_keluar"), ad + "pintu_keluar.png", true);
        Solid(a, "batas_kanan", are.lebar, 0f, 16f, are.tinggi);
        var boss = BuildSangJagal(a, a.W(700f, floorPx), a.W(64f, 0f).x, a.W(896f, 0f).x, a.W(0f, 44f).y);
        var tr = are.objek.First(o => o.type == "trigger" && o.Label == "arena_boss");
        var arena = MakeArenaTrigger(a, a.W(tr.x, tr.y + tr.h), a.W(tr.x + tr.w, tr.y), boss, entrance, exit);
        return new PabrikParts { j = j, s = s, a = a, kMin = kMin, kMax = kMax, aMin = aMin, aMax = aMax, entrance = entrance, exit = exit, boss = boss, arena = arena };
    }

    /// <summary>Pintu geser arena: gambar dari pojok kiri atas lubang pintu, menggulung ke atas saat terbuka.</summary>
    static ArenaGate MakeGate(Section s, string name, R rect, string spritePath, bool startClosed)
    {
        var go = new GameObject(name) { layer = GroundLayer };
        go.transform.SetParent(s.root, false);
        go.transform.position = s.W(rect.x, rect.y);
        var vis = new GameObject("Gambar");
        vis.transform.SetParent(go.transform, false);
        var sr = vis.AddComponent<SpriteRenderer>(); sr.sprite = Single(spritePath); sr.sortingOrder = -21; // di belakang arena_3 (README)
        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(rect.w / s.ppu, rect.h / s.ppu);
        col.offset = new Vector2(col.size.x * 0.5f, -col.size.y * 0.5f);
        var g = go.AddComponent<ArenaGate>();
        var so = new SerializedObject(g);
        so.FindProperty("visual").objectReferenceValue = vis.transform;
        so.FindProperty("blocker").objectReferenceValue = col;
        so.FindProperty("startClosed").boolValue = startClosed;
        so.ApplyModifiedPropertiesWithoutUndo();
        return g;
    }

    // ================= Lab (Level 3) =================

    static void BuildLab()
    {
        var c = OpenCopy("Uji_Lab", "Area_ContaminatedZone");
        var l = LabMap(c, true);
        Finish(c, l.s.W(l.j.spawn_pemain_saran.x, l.j.spawn_pemain_saran.y), l.lvMin, l.lvMax);
    }

    class LabParts { public LabJ j, jb; public Section s, r; public Vector2 lvMin, lvMax; }

    /// <summary>Map lab. bossRoom: ruang boss SUBJECT-07 dipasang dan pintu LAB membawa ke sana (boss Level 3 belum ada).</summary>
    static LabParts LabMap(Ctx c, bool bossRoom)
    {
        string d = Maps + "Lab/";
        var j = Json<LabJ>(d + "collision.json");
        var s = NewSection(c, "Lab", Ppu, 540, Vector2.zero);
        Vector2 lvMin = Vector2.zero, lvMax = new Vector2(2880 / Ppu, 540 / Ppu);

        // Saran paket: layer0 0,2 | layer1 0,5 | layer2 1 | layer3 1,25 (ParallaxLayer kebalikannya; depan dibuat diam).
        Layer(s, d + "layer0_dinding_belakang.png", "BG_DindingBelakang", -90, 0.8f, true);
        Layer(s, d + "layer1_peralatan_lab.png", "BG_PeralatanLab", -80, 0.5f, true);
        Layer(s, d + "layer2_platform_gameplay.png", "Platform", -20);
        Layer(s, d + "layer3_foreground.png", "Depan", 30);
        LabCollision(s, j);
        Solid(s, "batas_kiri", -32f, 0f, 32f, 540f);
        Solid(s, "batas_kanan", 2880f, 0f, 32f, 540f);
        var parts = new LabParts { j = j, s = s, lvMin = lvMin, lvMax = lvMax };
        if (!bossRoom) return parts;

        string b = d + "Boss/";
        var jb = Json<LabJ>(b + "collision.json");
        var r = NewSection(c, "Lab_RuangBoss", Ppu, 540, new Vector2(lvMax.x + 10f, 0f));
        Vector2 rMin = r.origin, rMax = r.origin + new Vector2(960 / Ppu, 540 / Ppu);
        Layer(r, b + "layer0_dinding.png", "Dinding", -60);
        Layer(r, b + "layer1_peralatan_eksperimen.png", "Peralatan", -50);
        Layer(r, b + "layer2_platform_gameplay.png", "Platform", -20);
        Layer(r, b + "layer3_foreground.png", "Depan", 30);
        LabCollision(r, jb);
        var entry = MakeCheckpoint(r, "Checkpoint_MasukRuangBoss", r.W(jb.spawn_pemain_saran.x + 48f, 480f));
        Door(s, "LAB", j.pintu_keluar, entry, c.cam, rMin, rMax);
        parts.r = r; parts.jb = jb;
        return parts;
    }

    // Benda padat lab tanpa tinggi di JSON yang ternyata papan/balok tipis (dicek dari gambar layer2, 13 Desember 2026):
    // lempeng beton (tiangnya hanya latar), atap pipa besar (kakinya latar, di bawah lengkungan bisa dilewati), saluran ventilasi.
    static readonly Dictionary<string, float> LabThin = new Dictionary<string, float> { { "lempeng_beton", 32f }, { "pipa_besar", 28f }, { "saluran_ventilasi", 32f } };

    static void LabCollision(Section s, LabJ j)
    {
        int n = 0;
        float hPx = s.heightPx;
        if (j.lantai != null) foreach (var o in j.lantai) { Solid(s, "lantai", o.x, o.y, o.w, o.h > 0 ? o.h : hPx - o.y); n++; }
        if (j.dinding != null) foreach (var o in j.dinding) { Solid(s, "dinding", o.x, o.y, o.w, o.h); n++; }
        if (j.lubang != null) foreach (var o in j.lubang) { Pit(s, "lumpur_beracun", o.x, o.y_permukaan - 12f, o.w, hPx - o.y_permukaan + 12f); n++; }
        if (j.platform != null)
        {
            var surfaces = j.platform.Select(p => (p.x, p.y, p.w)).Concat((j.lantai ?? new R[0]).Select(l => (l.x, l.y, l.w))).ToList();
            foreach (var o in j.platform)
            {
                if (o.tipe == "one_way") OneWay(s, o.Label, o.x, o.y, o.w);
                else
                {
                    // Benda padat tanpa tinggi: memanjang ke pijakan pertama di bawahnya.
                    float below = surfaces.Where(t => t.y > o.y + 1f && t.x < o.x + o.w && t.x + t.w > o.x).Select(t => t.y).DefaultIfEmpty(hPx - 60f).Min();
                    Solid(s, o.Label, o.x, o.y, o.w, o.h > 0 ? o.h : LabThin.TryGetValue(o.Label, out var th) ? th : below - o.y);
                }
                n++;
            }
        }
        if (j.tangga_miring != null) foreach (var o in j.tangga_miring) { Stairs(s, o.Label, o.x0, o.y0, o.x1, o.y1); n++; }
        log.Append($"{s.root.name}: {n} objek kolisi (tangga panjat dilewati)\n");
    }

    // ================= Boss Mutant Zombie =================

    static MutantZombieBoss BuildMutantBoss(Section r, Vector2 feet)
    {
        string dataPath = Root + "/Data/Boss_MutantZombie.asset";
        var data = AssetDatabase.LoadAssetAtPath<MutantBossData>(dataPath);
        if (data == null) { data = ScriptableObject.CreateInstance<MutantBossData>(); AssetDatabase.CreateAsset(data, dataPath); }
        data.bossName = "Satpam Mutan"; // sprite boss Kota baru (14 Desember 2026); angka tetap dari Tabel Data 7
        EditorUtility.SetDirty(data);
        var common = AssetDatabase.LoadAssetAtPath<BossData>(Root + "/Data/Boss_Common.asset");
        LayerMask solid = 1 << GroundLayer;

        var shock = MakeShockwave(solid);
        var impact = MakeVfx("Vfx_SporaPecah", Frames(BossArt + "VFX/projectile_impact.png"), 14f, 0.32f, 1f, 0.4f, 25);
        var puddle = MakeVfx("Vfx_GenanganRacun", new[] { Single(BossArt + "VFX/poison_puddle.png") }, 1f, 2.5f, 1.05f, 0.4f, 5);
        var spore = MakeSpore(impact, puddle);
        var splash = MakeVfx("Vfx_PercikanAsam", new[] { Single(BossArt + "VFX/acid_splash.png") }, 1f, 0.45f, 1.2f, 0.7f, 25);
        // Efek ronde 3 (14 Desember 2026): debu hantaman = efek_debu frame 1-4 (gumpalan), cambuk sulur = 6 frame sulur.
        var debu = EfekFrames("efek_debu");
        var dust = debu.Length >= 4 ? MakeVfx("Vfx_DebuHantam", debu.Take(4).ToArray(), 10f, 0.4f, 1f, 0.3f, 25, 0.9f)
                                    : MakeVfx("Vfx_DebuHantam", new[] { Single(BossArt + "VFX/spore_cloud_a.png") }, 1f, 0.6f, 1.3f, 0.7f, 25);
        var sulur = EfekFrames("satpam_efek_sulur");
        var clawFx = sulur.Length > 0 ? MakeVfx("Vfx_CambukSulur", sulur, 16f, sulur.Length / 16f + 0.05f, 1f, 0.25f, 22) : null;

        var go = new GameObject("Boss_SatpamMutan") { layer = EnemyLayer };
        go.transform.SetParent(r.root, false);
        go.transform.position = feet;
        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 3f; rb.mass = 1000f; rb.freezeRotation = true; rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        // Satpam Mutan setinggi 96 px (3 tile), badan bungkuk ±50 px: badan 1,6 × 2,9 tile (sebelumnya Mutant 160 px: 2,6 × 4,6).
        var body = go.AddComponent<BoxCollider2D>(); body.size = new Vector2(1.6f, 2.9f); body.offset = new Vector2(0f, 1.45f);
        // Tanpa gesekan: saat menerjang menekan sisi rintangan, gesekan menahan lompatan langkahnya.
        body.sharedMaterial = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(Root + "/Settings/NoFriction.physicsMaterial2D");
        var touch = new GameObject("Sentuh") { layer = EnemyLayer };
        touch.transform.SetParent(go.transform, false);
        var tc = touch.AddComponent<BoxCollider2D>(); tc.isTrigger = true; tc.size = new Vector2(1.4f, 2.7f); tc.offset = new Vector2(0f, 1.35f);
        var visual = new GameObject("Visual");
        visual.transform.SetParent(go.transform, false);
        var sr = visual.AddComponent<SpriteRenderer>(); sr.sortingOrder = 8;

        var boss = go.AddComponent<MutantZombieBoss>();
        var so = new SerializedObject(boss);
        so.FindProperty("common").objectReferenceValue = common;
        so.FindProperty("data").objectReferenceValue = data;
        so.FindProperty("bodyCollider").objectReferenceValue = body;
        so.FindProperty("contactTrigger").objectReferenceValue = tc;
        so.FindProperty("visual").objectReferenceValue = visual.transform;
        so.FindProperty("sprite").objectReferenceValue = sr;
        so.FindProperty("shockwavePrefab").objectReferenceValue = shock;
        so.FindProperty("sporePrefab").objectReferenceValue = spore;
        so.FindProperty("acidSplashPrefab").objectReferenceValue = splash;
        so.FindProperty("slamVfxPrefab").objectReferenceValue = dust;
        so.FindProperty("clawVfxPrefab").objectReferenceValue = clawFx;
        so.FindProperty("solidMask").intValue = solid;
        // Mulut Satpam Mutan dari frame aum (mulut terbuka): ujung kanan kepala di seperempat atas tubuh.
        so.FindProperty("mouthOffset").vector2Value = SatpamMouth(SatpamSheet("aum"), 2);
        // Animasi Satpam Mutan dipetakan ke serangan Mutant (nama state di kode tetap): cakar = cambuk sulur, terjang = terjang,
        // hantam = hantam tanah, sembur = aum (mulut terbuka, bola spora keluar dari mulut), aum = awal pertarungan dan ganti fase,
        // mati = kena serang/mati frame 3–8. tell = frame ancang-ancang yang ditahan, hit = frame serangan kena.
        var defs = new (string name, string sheet, int[] frames, float fps, bool loop, int tell, int hit)[]
        {
            ("idle", "diam", null, 6f, true, -1, -1),
            ("claw", "cambuk_sulur", null, 10f, false, 1, 3),
            ("lunge", "terjang", null, 10f, false, 1, 3),
            ("slam", "hantam_tanah", null, 10f, false, 2, 3),
            ("spit", "aum", null, 8f, false, 1, 2),
            ("roar", "aum", null, 8f, true, -1, -1),
            ("death", "kena_serang_mati", new[] { 2, 3, 4, 5, 6, 7 }, 8f, false, -1, -1),
        };
        var anims = so.FindProperty("animations");
        anims.arraySize = defs.Length;
        for (int i = 0; i < defs.Length; i++)
        {
            var d = defs[i];
            var all = Frames(SatpamSheet(d.sheet));
            var fr = d.frames != null ? d.frames.Select(k => all[k]).ToArray() : all;
            var e = anims.GetArrayElementAtIndex(i);
            e.FindPropertyRelative("name").stringValue = d.name;
            e.FindPropertyRelative("fps").floatValue = d.fps;
            e.FindPropertyRelative("loop").boolValue = d.loop;
            e.FindPropertyRelative("tellFrame").intValue = d.tell;
            e.FindPropertyRelative("hitFrame").intValue = d.hit;
            var fp = e.FindPropertyRelative("frames"); fp.arraySize = fr.Length;
            for (int k = 0; k < fr.Length; k++) fp.GetArrayElementAtIndex(k).objectReferenceValue = fr[k];
            if (i == 0) sr.sprite = fr[0];
            log.Append($"  boss anim {d.name} ({d.sheet}): {fr.Length} frame\n");
        }
        so.ApplyModifiedPropertiesWithoutUndo();
        sr.flipX = false;
        visual.transform.localScale = new Vector3(-1f, 1f, 1f); // menghadap kiri saat diam
        return boss;
    }

    static Sprite[] EfekFrames(string fx)
    {
        var f = System.IO.Directory.Exists(EfekArt) ? System.IO.Directory.GetFiles(EfekArt, fx + "_192x128_*frame.png").FirstOrDefault() : null;
        return f == null ? new Sprite[0] : Frames(f.Replace("\\", "/"));
    }

    static string SatpamSheet(string anim) => System.IO.Directory.GetFiles(SatpamArt, $"satpam_{anim}_*frame.png")
        .Select(f => f.Replace('\\', '/')).First(f => System.Text.RegularExpressions.Regex.IsMatch(System.IO.Path.GetFileName(f), $"^satpam_{anim}_\\d+x\\d+_"));

    /// <summary>Titik mulut (unit dari kaki, menghadap kanan): piksel terkanan di seperempat atas tubuh pada frame itu.</summary>
    static Vector2 SatpamMouth(string sheet, int frame)
    {
        var sp = Frames(sheet)[frame];
        var tex = new Texture2D(2, 2); tex.LoadImage(System.IO.File.ReadAllBytes(sheet));
        var r = sp.rect; int top = -1, right = -1;
        for (int y = (int)r.yMax - 1; y >= (int)r.y && top < 0; y--)
            for (int x = (int)r.x; x < (int)r.xMax; x++) if (tex.GetPixel(x, y).a > 0.5f) { top = y; break; }
        int bottom = (int)r.y, bandLo = top - (top - bottom) / 4;
        for (int y = bandLo; y <= top; y++) for (int x = (int)r.xMax - 1; x >= (int)r.x; x--) if (tex.GetPixel(x, y).a > 0.5f) { right = Mathf.Max(right, x); break; }
        Object.DestroyImmediate(tex);
        var p = new Vector2(right - 2 - (r.x + r.width * 0.5f), (top - bottom) * 0.8f) / Ppu;
        log.Append($"  mulut Satpam Mutan {p}\n");
        return p;
    }

    static BossShockwave MakeShockwave(LayerMask solid)
    {
        var go = new GameObject("Boss_Gelombang");
        var sprite = new GameObject("Sprite");
        sprite.transform.SetParent(go.transform, false);
        var sr = sprite.AddComponent<SpriteRenderer>(); sr.sprite = Single(BossArt + "VFX/slam_shockwave.png"); sr.sortingOrder = 12;
        var col = go.AddComponent<BoxCollider2D>(); col.isTrigger = true; col.size = new Vector2(2.5f, 1f); col.offset = new Vector2(0f, 0.5f);
        var w = go.AddComponent<BossShockwave>();
        var so = new SerializedObject(w);
        so.FindProperty("sprite").objectReferenceValue = sr;
        so.FindProperty("hitBox").objectReferenceValue = col;
        so.FindProperty("blockers").intValue = solid;
        so.ApplyModifiedPropertiesWithoutUndo();
        return SavePrefab(go, "Boss_Gelombang").GetComponent<BossShockwave>();
    }

    static BossSpore MakeSpore(BossVfx impact, BossVfx puddle)
    {
        var go = new GameObject("Boss_BolaSpora");
        var sr = go.AddComponent<SpriteRenderer>(); var fly = Frames(BossArt + "VFX/projectile_fly.png"); sr.sprite = fly[0]; sr.sortingOrder = 24;
        var s = go.AddComponent<BossSpore>();
        var so = new SerializedObject(s);
        so.FindProperty("sprite").objectReferenceValue = sr;
        var fp = so.FindProperty("flyFrames"); fp.arraySize = fly.Length;
        for (int i = 0; i < fly.Length; i++) fp.GetArrayElementAtIndex(i).objectReferenceValue = fly[i];
        so.FindProperty("impactPrefab").objectReferenceValue = impact;
        so.FindProperty("puddlePrefab").objectReferenceValue = puddle;
        so.ApplyModifiedPropertiesWithoutUndo();
        return SavePrefab(go, "Boss_BolaSpora").GetComponent<BossSpore>();
    }

    static BossVfx MakeVfx(string name, Sprite[] frames, float fps, float life, float grow, float fade, int order, float scale = 1f)
    {
        var go = new GameObject(name);
        var child = new GameObject("Sprite"); child.transform.SetParent(go.transform, false);
        child.transform.localScale = Vector3.one * scale;
        var sr = child.AddComponent<SpriteRenderer>(); sr.sprite = frames[0]; sr.sortingOrder = order;
        var v = go.AddComponent<BossVfx>();
        var so = new SerializedObject(v);
        so.FindProperty("sprite").objectReferenceValue = sr;
        var fp = so.FindProperty("frames"); fp.arraySize = frames.Length;
        for (int i = 0; i < frames.Length; i++) fp.GetArrayElementAtIndex(i).objectReferenceValue = frames[i];
        so.FindProperty("fps").floatValue = fps;
        so.FindProperty("lifetime").floatValue = life;
        so.FindProperty("growTo").floatValue = grow;
        so.FindProperty("fadePortion").floatValue = fade;
        so.ApplyModifiedPropertiesWithoutUndo();
        return SavePrefab(go, name).GetComponent<BossVfx>();
    }

    static GameObject SavePrefab(GameObject go, string name)
    {
        var p = PrefabUtility.SaveAsPrefabAsset(go, Root + "/Prefabs/Bosses/" + name + ".prefab");
        Object.DestroyImmediate(go);
        return p;
    }

    // ================= Boss Sang Jagal (Level 2) =================

    static SangJagalBoss BuildSangJagal(Section a, Vector2 feet, float left, float right, float ceiling)
    {
        string dataPath = Root + "/Data/Boss_SangJagal.asset";
        var data = AssetDatabase.LoadAssetAtPath<SangJagalData>(dataPath);
        if (data == null) { data = ScriptableObject.CreateInstance<SangJagalData>(); AssetDatabase.CreateAsset(data, dataPath); }
        var common = AssetDatabase.LoadAssetAtPath<BossData>(Root + "/Data/Boss_Common.asset");
        LayerMask solid = 1 << GroundLayer;

        // Efek paket (frame satuan): lama tampil = jumlah frame / fps.
        var splash = MakeVfx("Jagal_Cipratan", JagalFx("cipratan"), 14f, 3 / 14f, 1f, 0.3f, 25);
        var slash = MakeVfx("Jagal_Tebasan", JagalFx("tebasan"), 20f, 3 / 20f + 0.05f, 1f, 0.3f, 22, JagalScale);
        // Efek ronde 3 (14 Desember 2026, sudah seukuran boss 99 px): cakar 6 frame = 3 tebasan x 2 frame, satu per tebasan cakar
        // beruntun; debu frame 1-4 = gumpalan (mendarat, hantam, tabrak), frame 5-8 = jejak debu saat menerjang.
        var cakar = EfekFrames("jagal_efek_cakar");
        var combo = new List<BossVfx>();
        for (int i = 0; i + 1 < cakar.Length; i += 2)
            combo.Add(MakeVfx("Jagal_Tebasan" + (i / 2 + 1), new[] { cakar[i], cakar[i + 1] }, 20f, 2 / 20f + 0.08f, 1f, 0.35f, 22));
        var debu = EfekFrames("efek_debu");
        var dust = debu.Length >= 8 ? MakeVfx("Jagal_Debu", debu.Take(4).ToArray(), 12f, 4 / 12f, 1f, 0.35f, 9, 0.7f)
                                    : MakeVfx("Jagal_Debu", JagalFx("debu"), 14f, 4 / 14f, 1f, 0.4f, 9);
        var trail = debu.Length >= 8 ? MakeVfx("Jagal_JejakDebu", debu.Skip(4).Take(4).ToArray(), 12f, 4 / 12f, 1f, 0.4f, 9, 0.6f) : null;
        var puddle = MakeVfx("Jagal_Genangan", JagalFx("genangan"), 6f, 2.5f, 1f, 0.4f, 5);
        var roar = MakeVfx("Jagal_CincinAum", JagalFx("aum"), 12f, 4 / 12f + 0.1f, 1.1f, 0.4f, 23, JagalScale);
        // Penanda tetes asam: dihapus boss setelah waktu penanda, jadi lifetime panjang tanpa memudar.
        var marker = MakeVfx("Jagal_Penanda", JagalFx("penanda"), 8f, 5f, 1f, 0f, 6);
        var spit = MakeFallingSpore("Jagal_BolaRacun", JagalFx("bola_racun"), splash, puddle, false);
        var drop = MakeFallingSpore("Jagal_TetesAsam", JagalFx("tetes"), splash, null, true);

        var wGo = new GameObject("Jagal_Gelombang");
        var wSprite = new GameObject("Sprite"); wSprite.transform.SetParent(wGo.transform, false);
        var wFrames = JagalFx("gelombang");
        var wsr = wSprite.AddComponent<SpriteRenderer>(); wsr.sprite = wFrames[0]; wsr.sortingOrder = 12;
        var wCol = wGo.AddComponent<BoxCollider2D>(); wCol.isTrigger = true; wCol.size = new Vector2(0.9f, 0.75f); wCol.offset = new Vector2(0f, 0.375f);
        var wave = wGo.AddComponent<BossShockwave>();
        var wso = new SerializedObject(wave);
        wso.FindProperty("sprite").objectReferenceValue = wsr;
        wso.FindProperty("hitBox").objectReferenceValue = wCol;
        wso.FindProperty("blockers").intValue = solid;
        var wf = wso.FindProperty("frames"); wf.arraySize = wFrames.Length;
        for (int i = 0; i < wFrames.Length; i++) wf.GetArrayElementAtIndex(i).objectReferenceValue = wFrames[i];
        wso.ApplyModifiedPropertiesWithoutUndo();
        var shock = SavePrefab(wGo, "Jagal_Gelombang").GetComponent<BossShockwave>();

        var go = new GameObject("Boss_SangJagal") { layer = EnemyLayer };
        go.transform.SetParent(a.root, false);
        go.transform.position = feet;
        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 3f; rb.mass = 1000f; rb.freezeRotation = true; rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        // Ukuran badan dari paket: 1,0 × 2,1 unit untuk sprite 70 px, dikali JagalScale untuk sprite v2 96 px.
        var body = go.AddComponent<BoxCollider2D>(); body.size = new Vector2(1.0f, 2.1f) * JagalScale; body.offset = new Vector2(0f, 1.05f * JagalScale);
        body.sharedMaterial = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(Root + "/Settings/NoFriction.physicsMaterial2D");
        var touch = new GameObject("Sentuh") { layer = EnemyLayer };
        touch.transform.SetParent(go.transform, false);
        var tc = touch.AddComponent<BoxCollider2D>(); tc.isTrigger = true; tc.size = new Vector2(0.9f, 1.9f) * JagalScale; tc.offset = new Vector2(0f, 0.95f * JagalScale);
        var visual = new GameObject("Visual");
        visual.transform.SetParent(go.transform, false);
        var sr = visual.AddComponent<SpriteRenderer>(); sr.sortingOrder = 8;
        var auraGo = new GameObject("Aura");
        auraGo.transform.SetParent(visual.transform, false);
        auraGo.transform.localPosition = new Vector3(0.1f, -0.05f, 0f) * JagalScale;
        auraGo.transform.localScale = Vector3.one * JagalScale;
        var auraFrames = JagalFx("aura");
        var asr = auraGo.AddComponent<SpriteRenderer>(); asr.sprite = auraFrames[0]; asr.sortingOrder = 7;

        var boss = go.AddComponent<SangJagalBoss>();
        var so = new SerializedObject(boss);
        so.FindProperty("common").objectReferenceValue = common;
        so.FindProperty("data").objectReferenceValue = data;
        so.FindProperty("bodyCollider").objectReferenceValue = body;
        so.FindProperty("contactTrigger").objectReferenceValue = tc;
        so.FindProperty("visual").objectReferenceValue = visual.transform;
        so.FindProperty("sprite").objectReferenceValue = sr;
        so.FindProperty("aura").objectReferenceValue = asr;
        var af = so.FindProperty("auraFrames"); af.arraySize = auraFrames.Length;
        for (int i = 0; i < auraFrames.Length; i++) af.GetArrayElementAtIndex(i).objectReferenceValue = auraFrames[i];
        so.FindProperty("shockwavePrefab").objectReferenceValue = shock;
        so.FindProperty("spitPrefab").objectReferenceValue = spit;
        so.FindProperty("acidDropPrefab").objectReferenceValue = drop;
        so.FindProperty("slashVfx").objectReferenceValue = slash;
        so.FindProperty("dustVfx").objectReferenceValue = dust;
        so.FindProperty("trailVfx").objectReferenceValue = trail;
        var sc = so.FindProperty("slashCombo"); sc.arraySize = combo.Count;
        for (int i = 0; i < combo.Count; i++) sc.GetArrayElementAtIndex(i).objectReferenceValue = combo[i];
        so.FindProperty("splashVfx").objectReferenceValue = splash;
        so.FindProperty("markerVfx").objectReferenceValue = marker;
        so.FindProperty("roarVfx").objectReferenceValue = roar;
        so.FindProperty("zombiePrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/Enemies/Zombie_Man.prefab");
        so.FindProperty("solidMask").intValue = solid;
        so.FindProperty("arenaLeft").floatValue = left;
        so.FindProperty("arenaRight").floatValue = right;
        so.FindProperty("ceilingY").floatValue = ceiling;
        so.FindProperty("mouthOffset").vector2Value = new Vector2(1.2f, 1.5f) * JagalScale;
        so.FindProperty("spriteScale").floatValue = JagalScale;

        var loops = new HashSet<string> { "diam", "jalan", "terjang_lari", "pusing", "aum" }; // boss_spesimen.json
        var names = new[] { "diam", "jalan", "cakar", "terjang_siap", "terjang_lari", "tabrak", "pusing", "lompat_siap", "lompat_naik",
            "lompat_turun", "hantam", "ludah", "rantai", "aum", "sakit", "mati" };
        var anims = so.FindProperty("animations");
        anims.arraySize = names.Length;
        for (int i = 0; i < names.Length; i++)
        {
            string path = JagalSheet(names[i]);
            var m = System.Text.RegularExpressions.Regex.Match(System.IO.Path.GetFileName(path), @"_(\d+)fps");
            var fr = Frames(path);
            var e = anims.GetArrayElementAtIndex(i);
            e.FindPropertyRelative("name").stringValue = names[i];
            e.FindPropertyRelative("fps").floatValue = float.Parse(m.Groups[1].Value);
            e.FindPropertyRelative("loop").boolValue = loops.Contains(names[i]);
            var fp = e.FindPropertyRelative("frames"); fp.arraySize = fr.Length;
            for (int k = 0; k < fr.Length; k++) fp.GetArrayElementAtIndex(k).objectReferenceValue = fr[k];
            if (i == 0) sr.sprite = fr[0];
        }
        so.ApplyModifiedPropertiesWithoutUndo();
        visual.transform.localScale = new Vector3(-1f, 1f, 1f); // menghadap kiri (ke pintu masuk) saat diam
        log.Append($"Sang Jagal: {names.Length} animasi, arena x {left:0.##}..{right:0.##}, langit-langit {ceiling:0.##}\n");
        return boss;
    }

    /// <summary>Bola racun dan tetes asam memakai BossSpore. Tetes asam tegak: sprite diputar 90° melawan rotasi arah jatuh.</summary>
    static BossSpore MakeFallingSpore(string name, Sprite[] frames, BossVfx impact, BossVfx puddle, bool upright)
    {
        var go = new GameObject(name);
        var child = new GameObject("Sprite"); child.transform.SetParent(go.transform, false);
        if (upright) child.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        var sr = child.AddComponent<SpriteRenderer>(); sr.sprite = frames[0]; sr.sortingOrder = 24;
        var s = go.AddComponent<BossSpore>();
        var so = new SerializedObject(s);
        so.FindProperty("sprite").objectReferenceValue = sr;
        var fp = so.FindProperty("flyFrames"); fp.arraySize = frames.Length;
        for (int i = 0; i < frames.Length; i++) fp.GetArrayElementAtIndex(i).objectReferenceValue = frames[i];
        so.FindProperty("impactPrefab").objectReferenceValue = impact;
        so.FindProperty("puddlePrefab").objectReferenceValue = puddle;
        so.FindProperty("hitRadius").floatValue = 0.3f;
        so.ApplyModifiedPropertiesWithoutUndo();
        return SavePrefab(go, name).GetComponent<BossSpore>();
    }

    // ================= Level asli: map revisi menggantikan map lama (13 Desember 2026) =================
    // Scene Level1/2/3 dibuka (bukan disalin): pemain, HUD, timer, Secret Mission, dan objek gameplay tetap dipakai.
    // Objek gameplay (musuh, peti, checkpoint, tuas, NPC, pintu Secret Mission, gerbang berkunci, pintu keluar) dipindah ke
    // map baru; geometri map lama (tile jalur utama, platform, mobil, puing, lubang, platform bergerak, latar) dibuang.
    // Ruang Secret Mission di kanan scene (x ≥ 300) tidak diubah. Semua penempatan baru berstatus usulan (map lebih pendek
    // dari tata letak LDD). Scene asli disalin ke _Cadangan sekali; menjalankan ulang selalu mulai dari salinan itu.
    // Revisi 13 Desember 2026 (permintaan tim): rintangan map lama selain duri tidak dipindah lagi (duri jatuh, listrik,
    // turret, kabut dan semburan gas, tuas listrik F2). Puzzle (tuas S1 + barikade, panel fuse, katup) tetap.
    // Revisi 13 Desember 2026 malam: NPC, tuas + barikade, gerbang berkunci, panel fuse, dan katup dihapus, musuh varian diganti
    // Zombie_Man/Soldier oleh AgentScripts/BuildDuaMusuhRifle.cs (jalankan sesudah BuildRuangRahasia). Prefab varian musuh sudah
    // dihapus, jadi salinan cadangan berisi Missing Prefab untuk musuh itu: pulihkan prefabnya dari git sebelum menjalankan ulang.
    const string Cadangan = "_Cadangan/2026-12-13_sebelum-map-revisi/";

    static Ctx OpenLevel(string sceneName, string smRoot, int clearBeforeX, string[] keep)
    {
        // Pindah ke scene kosong dulu agar file scene bisa ditimpa salinan aslinya tanpa dialog "diubah di luar Editor".
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        string path = Root + "/Scenes/" + sceneName + ".unity";
        System.IO.Directory.CreateDirectory(Cadangan);
        string bak = Cadangan + sceneName + ".unity";
        if (!System.IO.File.Exists(bak)) System.IO.File.Copy(path, bak);
        else { System.IO.File.Copy(bak, path, true); AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate); }

        var c = new Ctx { scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single) };
        c.Refresh();
        c.level = c.Find("Level");
        var isi = new GameObject("IsiLevel").transform;
        isi.SetParent(c.level, false);
        foreach (var p in keep)
        {
            var t = c.level.Find(p);
            if (t == null) { log.Append($"  ! {p} tidak ada\n"); continue; }
            string grp = p.Contains("/") ? p.Substring(0, p.IndexOf('/')) : "Lain";
            var g = isi.Find(grp);
            if (g == null) { g = new GameObject(grp).transform; g.SetParent(isi, false); }
            c.oldPos[p] = t.position;
            t.SetParent(g, true);
            c.kept[p] = t;
        }
        int removed = 0;
        foreach (Transform t in c.level.Cast<Transform>().ToList())
            if (t.name != "Ground" && t.name != "Decor" && t.name != smRoot && t != isi) { Object.DestroyImmediate(t.gameObject); removed++; }
        int tiles = ClearTilesBefore(c.level.Find("Ground").GetComponent<Tilemap>(), clearBeforeX)
                  + ClearTilesBefore(c.level.Find("Decor").GetComponent<Tilemap>(), clearBeforeX);
        // Bentuk CompositeCollider2D tilemap tidak dibuat ulang sendiri saat tile dihapus (lantai lama tak terlihat tertinggal).
        var groundCol = c.level.Find("Ground").GetComponent<TilemapCollider2D>();
        if (groundCol != null) { groundCol.compositeOperation = Collider2D.CompositeOperation.None; groundCol.compositeOperation = Collider2D.CompositeOperation.Merge; }
        c.level.Find("Ground").GetComponent<CompositeCollider2D>()?.GenerateGeometry();
        foreach (Transform t in c.Find("Background").Cast<Transform>().ToList()) Object.DestroyImmediate(t.gameObject);
        var sky = c.Find("Main Camera").Find("BG_Sky"); if (sky != null) sky.gameObject.SetActive(false);
        c.Refresh();

        // Gambar map sudah berisi cahaya sendiri: cahaya global netral di map, cahaya lama tetap di dalam Secret Mission.
        var light = c.Find("Global Light 2D").GetComponent<Light2D>();
        var sm = Object.FindAnyObjectByType<SecretMission>(FindObjectsInactive.Include);
        if (sm != null)
        {
            var so = new SerializedObject(sm);
            so.FindProperty("globalLight").objectReferenceValue = light;
            so.FindProperty("insideLightColor").colorValue = light.color;
            so.FindProperty("insideLightIntensity").floatValue = light.intensity;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        light.color = Color.white; light.intensity = 1f;

        c.cam = c.Find("Main Camera").GetComponent<CameraFollow>();
        c.cam.GetComponent<Camera>().backgroundColor = new Color(0.05f, 0.04f, 0.08f);
        c.map = new GameObject("Map").transform;
        log.Append($"{sceneName}: {c.kept.Count} objek gameplay dipindah, {removed} grup lama dibuang, {tiles} tile jalur lama dihapus\n");
        return c;
    }

    static int ClearTilesBefore(Tilemap tm, int xMax)
    {
        tm.CompressBounds();
        var b = tm.cellBounds;
        int n = 0;
        for (int x = b.xMin; x < Mathf.Min(b.xMax, xMax); x++)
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

    /// <summary>Pindahkan objek ke titik (px, py) gambar map: py = permukaan pijakan. Selisih tinggi objek dari pijakan lamanya
    /// (<paramref name="oldSurface"/>, tile) dipertahankan, misalnya kaki musuh 0,02 di atas lantai atau gerbang setinggi 3,5.</summary>
    static Transform Put(Ctx c, Section s, string path, float px, float py, float oldSurface = 0f)
    {
        if (!c.kept.TryGetValue(path, out var t)) { log.Append($"  ! {path} tidak dipindah\n"); return null; }
        var o = c.oldPos[path];
        var w = s.W(px, py);
        t.position = new Vector3(w.x, w.y + (o.y - oldSurface), o.z);
        return t;
    }

    /// <summary>Pindahkan objek bersama objek lain (misalnya semak penutup peti, lampu petunjuk pintu), jarak lamanya dipertahankan.</summary>
    static void Follow(Ctx c, string path, string anchor)
    {
        if (!c.kept.TryGetValue(path, out var t) || !c.kept.TryGetValue(anchor, out var a)) { log.Append($"  ! {path} / {anchor} tidak dipindah\n"); return; }
        t.position = a.position + (c.oldPos[path] - c.oldPos[anchor]);
    }

    static T Kept<T>(Ctx c, string path) where T : Component => c.kept.TryGetValue(path, out var t) ? t.GetComponent<T>() : null;

    static void SetString(Object target, string prop, string value)
    {
        var so = new SerializedObject(target);
        so.FindProperty(prop).stringValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void SetBool(Object target, string prop, bool value)
    {
        var so = new SerializedObject(target);
        so.FindProperty(prop).boolValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ----- Level 1: Ruined City di map Kota (3840 x 540, lantai y 480) -----

    static void BuildLevel1()
    {
        const string S1 = "S1_RintanganPertama/", S2 = "S2_Mutant/", S3 = "S3_GedungBertingkat/", S4 = "S4_PetunjukSecret/",
                     S5 = "S5_UjianGabungan/", S5b = "S5b_PenyelamatanNPC/", S6 = "S6_GerbangKeluar/";
        var keep = new[]
        {
            S1 + "Spike_1", S1 + "Spike_2", S1 + "Tuas_S1", S1 + "Barikade_S1", "CP1/Checkpoint_CP1",
            S2 + "PetiBiasa_S2", S2 + "ZombieMan_1", S2 + "ZombieMan_2", S2 + "ZombieMan_3",
            S3 + "Spike_S3_1", S3 + "Spike_S3_2", S3 + "Soldier_S3_Lantai2", S3 + "Soldier_S3_Lantai3", S3 + "PetiBiasa_S3", "CP2/Checkpoint_CP2",
            S4 + "Lampu_Padam", S4 + "Lampu_Petunjuk", S4 + "ZombieMan_4", S4 + "Soldier_S4", S4 + "PetiBiasa_S4", S4 + "Semak_PetiS4", S4 + "TitikKembali_Shelter", S4 + "PintuGorong_S4", "CP3/Checkpoint_CP3",
            S5 + "Spike_S5_1", S5 + "Spike_S5_2", S5 + "Soldier_S5_1", S5 + "Soldier_S5_2", S5 + "PintuBantuan_228", S5 + "KelompokSoldier_S5", S5 + "PetiBiasa_S5", "CP4/Checkpoint_CP4",
            S5b + "ZombieMan_5", S5b + "ZombieMan_6", S5b + "ZombieMan_7", S5b + "ZombieMan_8", S5b + "NPC_Penyintas", "CP5/Checkpoint_CP5",
            S6 + "PetiPersediaan", S6 + "GerbangKunci", S6 + "Gerbang_Keluar", S6 + "PintuKeluar_Area1",
        };
        var c = OpenLevel("Level1_RuinedCity", "SM_ShelterB12", 396, keep);
        var k = KotaMap(c, 150f);
        var s = k.s; const float G = 480f;

        // S0 kamp pengungsian (gambar map) → S1 duri di bawah fire escape, tuas + barikade sesudah tempat sampah.
        Put(c, s, S1 + "Spike_1", 300, G); Put(c, s, S1 + "Spike_2", 332, G);
        Put(c, s, S1 + "Tuas_S1", 604, G); Put(c, s, S1 + "Barikade_S1", 628, G);
        Put(c, s, "CP1/Checkpoint_CP1", 760, G);
        // S2 jalan dengan reruntuhan: 3 Zombie Man, peti biasa.
        Put(c, s, S2 + "PetiBiasa_S2", 800, G);
        Put(c, s, S2 + "ZombieMan_1", 900, G); Put(c, s, S2 + "ZombieMan_2", 1010, G); Put(c, s, S2 + "ZombieMan_3", 1060, G);
        // S3 gedung bertingkat = parkiran bertingkat: duri di P1, Soldier di P2 dan P3, peti di atap, duri jatuh di jalan keluar.
        Put(c, s, S3 + "Spike_S3_1", 1488, G); Put(c, s, S3 + "Spike_S3_2", 1520, G);
        Put(c, s, S3 + "Soldier_S3_Lantai2", 1690, 396, 4f); Put(c, s, S3 + "Soldier_S3_Lantai3", 1560, 312, 6f);
        Put(c, s, S3 + "PetiBiasa_S3", 1460, 224, 6f);
        Put(c, s, "CP2/Checkpoint_CP2", 1830, G);
        // S4 petunjuk Secret Mission: lampu padam, peti di semak, Soldier berjaga di atap bus, lampu menyala di samping gorong-gorong.
        Put(c, s, S4 + "Lampu_Padam", 1866, G);
        Put(c, s, S4 + "PetiBiasa_S4", 1890, G); Follow(c, S4 + "Semak_PetiS4", S4 + "PetiBiasa_S4");
        Put(c, s, S4 + "Soldier_S4", 2010, 408);
        Put(c, s, S4 + "Lampu_Petunjuk", 2120, G);
        Put(c, s, S4 + "PintuGorong_S4", 2152, G); Put(c, s, S4 + "TitikKembali_Shelter", 2188, G);
        Put(c, s, S4 + "ZombieMan_4", 2228, G);
        Put(c, s, "CP3/Checkpoint_CP3", 2268, G);
        // S5 ujian gabungan: kubangan limbah (gambar map), duri, duri jatuh dari jembatan layang, peti di atap mobil biru,
        // kelompok 2 Soldier di depan Radio Kota, Soldier bantuan keluar dari pintu Radio Kota.
        Put(c, s, S5 + "Spike_S5_1", 2584, G); Put(c, s, S5 + "Spike_S5_2", 2616, G);
        Put(c, s, S5 + "PetiBiasa_S5", 2948, 444, 4f);
        Put(c, s, S5 + "Soldier_S5_1", 3060, G); Put(c, s, S5 + "Soldier_S5_2", 3124, G);
        Follow(c, S5 + "KelompokSoldier_S5", S5 + "Soldier_S5_1");
        Put(c, s, S5 + "PintuBantuan_228", 3215, G);
        Put(c, s, "CP4/Checkpoint_CP4", 3296, G);
        // S5b penyelamatan NPC: penyintas terjebak di atas karung pasir, dikepung 4 Zombie Man (satu, satu, lalu dua bersamaan).
        Put(c, s, S5b + "ZombieMan_5", 3330, G); Put(c, s, S5b + "ZombieMan_6", 3384, G);
        Put(c, s, S5b + "ZombieMan_7", 3432, G); Put(c, s, S5b + "ZombieMan_8", 3458, G);
        Put(c, s, S5b + "NPC_Penyintas", 3512, 440, 1.16f);
        Put(c, s, "CP5/Checkpoint_CP5", 3580, G);
        // S6: peti persediaan, gerbang berkunci (rolling door) menutup pintu kaca mall. Kunci dari NPC membukanya.
        Put(c, s, S6 + "PetiPersediaan", 3620, G);
        Put(c, s, S6 + "GerbangKunci", 3664, G);
        var mallGate = Put(c, s, S6 + "Gerbang_Keluar", 3700, G);
        var keyGate = Kept<KeyGate>(c, S6 + "GerbangKunci");
        SetRef(keyGate, "exit", null); // pintu keluar area baru aktif setelah boss kalah

        // Ruang boss mall: pintu KELUAR (kiri) ditutup rolling door sampai Mutant Zombie kalah, lalu Area Result.
        var r = k.r;
        var exitGate = Object.Instantiate(mallGate.gameObject, r.root).transform;
        exitGate.name = "Pintu_KeluarRuangBoss";
        var eg = r.W(96f, G);
        exitGate.position = new Vector3(eg.x, eg.y + (mallGate.position.y - s.W(0f, G).y), mallGate.position.z);
        SetBool(exitGate.GetComponent<ArenaGate>(), "startClosed", true);
        Put(c, r, S6 + "PintuKeluar_Area1", 40, G);
        var arena = MakeArenaTrigger(r, r.W(240f, 540f), r.W(960f, 0f), k.boss, null, exitGate.GetComponent<ArenaGate>());
        SetRef(arena, "areaExit", Kept<AreaExit>(c, S6 + "PintuKeluar_Area1"));
        SetString(arena, "defeatedHint", "Boss kalah. Pintu KELUAR terbuka");

        Finish(c, s.W(k.j.spawn.x, k.j.spawn.y), k.lvMin, k.lvMax);
    }

    // ----- Level 2: Abandoned Factory di map Pabrik (koridor 1920 x 360 lantai y 318, arena 960 x 540 lantai y 498) -----

    static void BuildLevel2()
    {
        const string F1 = "F1_Conveyor/", F2 = "F2_LorongListrik/", F3 = "F3_KoridorTurret/", F4 = "F4_UjianGabungan/",
                     F5 = "F5_PenyelamatanNPC/", F6 = "F6_PanelFuse/", CP = "Checkpoint/";
        var keep = new[]
        {
            F1 + "PetiBiasa_F1", F1 + "ZombieWoman_1", F1 + "ZombieMan_1", CP + "Checkpoint_CP1",
            F2 + "PetiBiasa_F2_Bawah", F2 + "SoldierCepat_F2_1", F2 + "SoldierCepat_F2_2", F2 + "PetiBiasa_F2_Atas", CP + "Checkpoint_CP2",
            F3 + "ZombieWoman_2", F3 + "ZombieWoman_3", F3 + "Soldier_F3", F3 + "PetiBiasa_F3", F3 + "Lampu",
            F3 + "TitikKembali_Armory", F3 + "PintuServis_F3", CP + "Checkpoint_CP3",
            F4 + "PetiBiasa_F4", F4 + "SoldierCepat_F4", F4 + "Soldier_F4", F4 + "PintuPabrik_202",
            F4 + "PintuBantuan_202", F4 + "KelompokSoldier_F4", CP + "Checkpoint_CP4",
            F5 + "ZombieWoman_4", F5 + "ZombieWoman_5", F5 + "ZombieMan_2", F5 + "NPC_Penyintas", CP + "Checkpoint_CP5",
            F6 + "PetiPersediaan", F6 + "PanelFuse", F6 + "PanelFuse_Kunci", F6 + "Gerbang_Keluar", F6 + "PintuKeluar_Area2",
        };
        var c = OpenLevel("Level2_Factory", "SM_HiddenArmory", 297, keep);
        var p = PabrikMap(c);
        var s = p.s; const float G = 318f;

        // F1: peti di tumpukan peti kayu, Zombie Woman + Zombie Man, kolam limbah (gambar map) sebagai lubang.
        Put(c, s, F1 + "PetiBiasa_F1", 211, 258);
        Put(c, s, F1 + "ZombieWoman_1", 300, G); Put(c, s, F1 + "ZombieMan_1", 380, G);
        Put(c, s, CP + "Checkpoint_CP1", 575, G);
        // F2 lorong listrik: tuas mematikan 2 genangan, kabel di atas kontainer dan konveyor, Soldier cepat di catwalk dan kontainer.
        Put(c, s, F2 + "PetiBiasa_F2_Bawah", 752, G);
        Put(c, s, F2 + "PetiBiasa_F2_Atas", 562, 166, 4f);
        Put(c, s, F2 + "SoldierCepat_F2_1", 690, 166, 2f);
        Put(c, s, F2 + "SoldierCepat_F2_2", 930, 246, 4f);
        Put(c, s, CP + "Checkpoint_CP2", 1000, G);
        // F3 koridor turret: 2 Zombie Woman, Soldier, peti di perancah, turret di tiang menghadap kiri, pintu servis Hidden Armory.
        Put(c, s, F3 + "ZombieWoman_2", 1070, G); Put(c, s, F3 + "ZombieWoman_3", 1120, G);
        Put(c, s, F3 + "PetiBiasa_F3", 1190, 206, 2f);
        Put(c, s, F3 + "Soldier_F3", 1220, G);
        Put(c, s, F3 + "PintuServis_F3", 1340, G); Follow(c, F3 + "Lampu", F3 + "PintuServis_F3");
        Put(c, s, F3 + "TitikKembali_Armory", 1372, G);
        Put(c, s, CP + "Checkpoint_CP3", 1400, G);
        // F4 ujian gabungan: kabel di lantai, peti di lantai beton atas, kelompok Soldier, Soldier bantuan dari pintu di bawah tangga.
        Put(c, s, F4 + "PetiBiasa_F4", 1450, 190, 2f);
        Put(c, s, F4 + "SoldierCepat_F4", 1540, 190);
        Put(c, s, F4 + "Soldier_F4", 1520, G);
        Put(c, s, F4 + "PintuBantuan_202", 1590, G); Follow(c, F4 + "PintuPabrik_202", F4 + "PintuBantuan_202");
        Put(c, s, CP + "Checkpoint_CP4", 1612, G);
        // F5 penyelamatan NPC: penyintas di catwalk, dikepung 2 Zombie Woman + 1 Zombie Man.
        Put(c, s, F5 + "ZombieWoman_4", 1645, G); Put(c, s, F5 + "ZombieWoman_5", 1700, G);
        Put(c, s, F5 + "NPC_Penyintas", 1720, 238, 2f);
        Put(c, s, F5 + "ZombieMan_2", 1760, G);
        Put(c, s, CP + "Checkpoint_CP5", 1795, G);
        // F6: peti persediaan di atas mesin (generator gambar map), panel fuse, gerbang ke arena boss.
        Put(c, s, F6 + "PetiPersediaan", 1846, 266);
        Put(c, s, F6 + "PanelFuse_Kunci", 1896, G); Follow(c, F6 + "PanelFuse", F6 + "PanelFuse_Kunci");
        Put(c, s, F6 + "Gerbang_Keluar", 1912, G);
        // Pintu keluar area di ujung kanan arena, di balik pintu keluar arena (terbuka setelah Sang Jagal kalah).
        Put(c, p.a, F6 + "PintuKeluar_Area2", 940, 498);
        // Checkpoint di dalam arena: mati saat melawan boss tidak mengulang koridor dan panel fuse.
        MakeCheckpoint(p.a, "Checkpoint_MasukArena", p.a.W(110f, 498f));
        SetString(p.arena, "defeatedHint", "Boss kalah. Pintu keluar terbuka");

        Finish(c, new Vector2(p.j.spawn_x / 32f, p.j.spawn_y / 32f), p.kMin, p.kMax);
    }

    // ----- Level 3: Contaminated Zone di map Lab (2880 x 540, lantai y 480). Ruang boss menunggu boss Level 3. -----

    static void BuildLevel3()
    {
        const string C1 = "C1_HutanMutasi/", C2 = "C2_RawaGas/", C3 = "C3_GerbangLab/", C4 = "C4_UjianGabungan/",
                     C5 = "C5_PenyelamatanNPC/", C6 = "C6_RuangKatup/", CP = "Checkpoint/";
        var keep = new[]
        {
            C1 + "WildZombie_1", C1 + "ZombieWoman_1", C1 + "WildZombie_2", C1 + "PetiBiasa_C1", CP + "Checkpoint_CP1",
            C2 + "PetiBiasa_C2", C2 + "SoldierGranat_C2", C2 + "ZombieMan_1",
            C2 + "ZombieWoman_2", C2 + "AnakTangga_C2_Langkan", CP + "Checkpoint_CP2",
            C3 + "Spike_C3_1", C3 + "Spike_C3_2", C3 + "SoldierCepat_C3_1", C3 + "WildZombie_3", C3 + "SoldierCepat_C3_2",
            C3 + "PetiBiasa_C3", C3 + "Lampu", C3 + "TitikKembali_Lab", C3 + "PintuLab_C3", CP + "Checkpoint_CP3",
            C4 + "ZombieWoman_3", C4 + "PetiBiasa_C4", C4 + "SoldierGranat_C4", C4 + "SoldierCepat_C4", C4 + "PintuBantuan_211",
            C4 + "KelompokSoldier_C4", CP + "Checkpoint_CP4",
            C5 + "WildZombie_4", C5 + "ZombieWoman_4", C5 + "ZombieMan_2", C5 + "NPC_Penyintas", C5 + "PetiBiasa_C5", CP + "Checkpoint_CP5",
            C6 + "Gerbang_Keluar", C6 + "PintuRuangKatup", C6 + "PintuKeluar_Area3", C6 + "PintuKeycard", C6 + "Katup_1", C6 + "Katup_2", C6 + "PetiPersediaan", C6 + "KatupGerbangKeluar",
        };
        var c = OpenLevel("Level3_ContaminatedZone", "SM_CoreLaboratory", 307, keep);
        // 14 Desember 2026: ruang boss SUBJECT-07 dipasang (map revisi dipakai semua). Boss Level 3 belum ada, jadi pintu keluar
        // area ada di pintu keluar ruang boss dan langsung terbuka.
        var l = LabMap(c, true);
        var s = l.s; const float G = 480f, M = 272f; // M = mezzanine (ruang katup dan pintu LAB)

        // C1: peti di meja lab, 2 kabut gas, Wild Zombie + Zombie Woman di lantai, Wild Zombie di catwalk.
        Put(c, s, C1 + "PetiBiasa_C1", 200, 440);
        Put(c, s, C1 + "WildZombie_1", 480, G); Put(c, s, C1 + "ZombieWoman_1", 580, G);
        Put(c, s, C1 + "WildZombie_2", 600, 304);
        Put(c, s, CP + "Checkpoint_CP1", 930, G);
        // C2: langkan jadi anak tangga ke atas tabung kaca pecah (tabung 126 px > lompatan 96 px), peti dan Soldier granat di scaffold,
        // 3 semburan gas sebelum lubang lumpur kedua.
        var step = Put(c, s, C2 + "AnakTangga_C2_Langkan", 0, 416, 2f);
        if (step != null)
        {
            var col = step.GetComponent<BoxCollider2D>();
            float left = (col.offset.x - col.size.x * 0.5f) * step.lossyScale.x;
            step.position = new Vector3(s.W(980f, 0f).x - left, step.position.y, step.position.z);
        }
        Put(c, s, C2 + "ZombieMan_1", 1010, G);
        Put(c, s, C2 + "PetiBiasa_C2", 1180, 396, 2f);
        Put(c, s, C2 + "ZombieWoman_2", 1250, G);
        Put(c, s, C2 + "SoldierGranat_C2", 1280, 292, 4f);
        Put(c, s, CP + "Checkpoint_CP2", 1660, G);
        // C3 gerbang lab: peti, duri, Soldier cepat, kabel, Wild Zombie di bawah lengkungan pipa, Soldier cepat di atas pipa, pintu lab.
        Put(c, s, C3 + "PetiBiasa_C3", 1690, G);
        Put(c, s, C3 + "Spike_C3_1", 1720, G); Put(c, s, C3 + "Spike_C3_2", 1752, G);
        Put(c, s, C3 + "SoldierCepat_C3_1", 1800, G);
        Put(c, s, C3 + "SoldierCepat_C3_2", 1960, 352);
        Put(c, s, C3 + "WildZombie_3", 1990, G);
        Put(c, s, C3 + "PintuLab_C3", 2030, G); Follow(c, C3 + "Lampu", C3 + "PintuLab_C3");
        Put(c, s, C3 + "TitikKembali_Lab", 2064, G);
        Put(c, s, CP + "Checkpoint_CP3", 2084, G);
        // C4 (lantai di bawah tangga besi dan mezzanine): Zombie Woman, kabut, peti, kelompok Soldier, bantuan dari pintu gambar map.
        Put(c, s, CP + "Checkpoint_CP4", 2290, G);
        Put(c, s, C4 + "ZombieWoman_3", 2350, G);
        Put(c, s, C4 + "PetiBiasa_C4", 2470, G, 2f); // di scene lama peti ini di pijakan setinggi 2 tile
        Put(c, s, C4 + "SoldierGranat_C4", 2520, G); Put(c, s, C4 + "SoldierCepat_C4", 2552, G);
        Put(c, s, C4 + "PintuBantuan_211", 2600, G);
        // C5 ruang di bawah mezzanine (buntu): penyintas di pojok kanan, 3 penjaga, peti. Kembali ke tangga besi untuk naik.
        Put(c, s, C5 + "WildZombie_4", 2680, G);
        Put(c, s, C5 + "PetiBiasa_C5", 2720, G);
        Put(c, s, C5 + "ZombieWoman_4", 2780, G); Put(c, s, C5 + "ZombieMan_2", 2810, G);
        Put(c, s, C5 + "NPC_Penyintas", 2856, G, 2f);
        // C6 ruang katup di mezzanine: pintu keycard, CP5 sesudah pintu (keycard aman), 2 katup mematikan 2 semburan,
        // peti persediaan, gerbang keluar, pintu keluar area di pintu LAB.
        Put(c, s, C6 + "PintuKeycard", 2540, M); Put(c, s, C6 + "PintuRuangKatup", 2566, M);
        Put(c, s, CP + "Checkpoint_CP5", 2590, M);
        Put(c, s, C6 + "Katup_1", 2620, M); Put(c, s, C6 + "Katup_2", 2664, M);
        Put(c, s, C6 + "PetiPersediaan", 2752, M);
        Put(c, s, C6 + "Gerbang_Keluar", 2776, M);
        Put(c, l.r, C6 + "PintuKeluar_Area3", l.jb.pintu_keluar.x + l.jb.pintu_keluar.w * 0.5f, 480f);

        Finish(c, s.W(l.j.spawn_pemain_saran.x, l.j.spawn_pemain_saran.y), l.lvMin, l.lvMax);
    }

    // ================= Lain-lain =================

    static void SetRef(Object target, string prop, Object value)
    {
        var so = new SerializedObject(target);
        so.FindProperty(prop).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void SetBounds(CameraFollow cam, Vector2 min, Vector2 max)
    {
        var so = new SerializedObject(cam);
        so.FindProperty("useBounds").boolValue = true;
        so.FindProperty("boundsMin").vector2Value = min;
        so.FindProperty("boundsMax").vector2Value = max;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void AddToBuildSettings()
    {
        var list = EditorBuildSettings.scenes.ToList();
        foreach (var n in new[] { "Uji_Kota", "Uji_Pabrik", "Uji_Lab" })
        {
            string p = SceneDir + n + ".unity";
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(p) == null || list.Any(s => s.path == p)) continue;
            list.Add(new EditorBuildSettingsScene(p, true));
        }
        EditorBuildSettings.scenes = list.ToArray();
    }
}
