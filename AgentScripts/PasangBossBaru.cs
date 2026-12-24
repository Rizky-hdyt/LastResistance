using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using LastResistance.Bosses;
using LastResistance.Core;
using LastResistance.Level;
using LastResistance.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

// DIGANTIKAN 24 Desember 2026: ketiga boss sekarang dipasang AgentScripts/PasangBossKhusus.cs (tiga serangan khusus per boss).
// Skrip ini mengisi field serangan khusus lama yang sudah dihapus, jadi tidak bisa dikompilasi lagi. Disimpan sebagai catatan.
// Memasang sprite boss revisi 16-17 Desember 2026 (tinggi badan 84-85 px, palet master 51 warna) ke project:
// 1. Impor: sheet baru (serangan khusus Satpam dan Jagal, SUBJECT-07, The Commander) dan layer map The CORE Facility
//    diiris/diatur seperti ImporBossDanMapCore. Sheet lama Satpam/Jagal yang ukurannya sama tidak diiris ulang (rujukan
//    sprite di scene tetap).
// 2. Level 1 Satpam Mutan: kolider untuk tinggi 84 px, titik mulut, animasi jalan + serangan khusus Erupsi Akar Parasit.
// 3. Level 2 Sang Jagal: spriteScale 85/70, kolider, aura, titik mulut, frame tanda/kena sheet baru, Sembur Uap Limbah.
// 4. Level 3 SUBJECT-07 di ruang boss Lab (MutantZombieBoss + Boss_Subject07.asset, Ledakan Belenggu Psikis). Pintu EXIT
//    terkunci sampai boss kalah, bar HP boss, zona kamera ruang boss.
// Efek tebasan tambahan (sulur Satpam, cakar Jagal ronde 3) dilepas: sheet baru sudah menggambar busur tebasannya.
// The Commander dan map Core hanya diimpor (Final_CoreFacility tetap disembunyikan, keputusan 17 Desember 2026).
// Jalankan: unity command script run --file AgentScripts/PasangBossBaru.cs --entry PasangBossBaru.Run --args '["all"]'
// (atau "impor", "level1", "level2", "level3"). Jangan jalankan "level1" dan "level2" lagi: boss-nya sudah diganti (PasangSatpamPentungan, PasangJagalV4).
public static class PasangBossBaru
{
    const string Root = "Assets/_Project";
    const string BossArt = Root + "/Art/Bosses/";
    const string CoreMap = Root + "/Art/Environment/Maps/Core/";
    const string LabMap = Root + "/Art/Environment/Maps/Lab/";
    const string Prefabs = Root + "/Prefabs/Bosses/";
    const float Ppu = 32f;
    const int GroundLayer = 6, EnemyLayer = 8;
    const string Crescent = "subject07_sembur_bulan"; // sprite tambahan di sheet sembur: bulan sabit psikis (proyektil)

    static StringBuilder log;

    public static string Run(string which)
    {
        log = new StringBuilder();
        Import();
        if (which == "all" || which == "level1") Level1();
        if (which == "all" || which == "level2") Level2();
        if (which == "all" || which == "level3") Level3();
        AssetDatabase.SaveAssets();
        return log.ToString();
    }

    // ================= Impor =================

    static void Import()
    {
        AssetDatabase.Refresh();
        foreach (var dir in new[] { "SatpamMutan", "Subject07", "TheCommander" })
            foreach (var p in Pngs(BossArt + dir))
            {
                var m = Regex.Match(Path.GetFileName(p), @"_(\d+)x(\d+)_(\d+)frame\.png$");
                if (!m.Success) continue;
                int fw = int.Parse(m.Groups[1].Value), fh = int.Parse(m.Groups[2].Value), n = int.Parse(m.Groups[3].Value);
                SpriteMetaData? extra = p.EndsWith("subject07_sembur_192x128_4frame.png") ? CrescentMeta(p) : (SpriteMetaData?)null;
                if (!NeedsSlice(p, n + (extra != null ? 1 : 0))) continue;
                Slice(p, n, fw, fh, extra);
                log.Append($"impor {Path.GetFileName(p)}: {n} frame{(extra != null ? " + bulan sabit" : "")}\n");
            }
        foreach (var p in Pngs(BossArt + "SangJagal"))
        {
            var m = Regex.Match(Path.GetFileName(p), @"_(\d+)frame_\d+fps\.png$");
            if (!m.Success) continue;
            int n = int.Parse(m.Groups[1].Value);
            if (!NeedsSlice(p, n)) continue;
            var t = LoadTex(p);
            Slice(p, n, t.width / n, t.height, null);
            log.Append($"impor {Path.GetFileName(p)}: {n} frame\n");
            Object.DestroyImmediate(t);
        }
        // Efek baru Level 1 Satpam Mutan (strip multi-frame, palet master 51 warna)
        foreach (var p in Pngs(BossArt + "SatpamMutan/Efek"))
        {
            var m = Regex.Match(Path.GetFileName(p), @"_(\d+)x(\d+)_(\d+)frame\.png$");
            if (!m.Success) continue;
            int fw = int.Parse(m.Groups[1].Value), fh = int.Parse(m.Groups[2].Value), n = int.Parse(m.Groups[3].Value);
            string fn = Path.GetFileName(p);
            bool bottom = fn.Contains("gelombang") || fn.Contains("genangan") || fn.Contains("erupsi") || fn.Contains("debu");
            SlicePivot(p, n, fw, fh, bottom ? new Vector2(0.5f, 0f) : new Vector2(0.5f, 0.5f));
            log.Append($"impor efek Satpam {fn}: {n} frame ({(bottom ? "Bottom" : "Center")})\n");
        }
        // Efek baru Level 2 Sang Jagal (frame satuan palet master 51 warna, termasuk uap_limbah)
        foreach (var p in Pngs(BossArt + "SangJagal/Efek"))
        {
            string fn = Path.GetFileName(p);
            if (fn.StartsWith("tebasan")) continue;
            bool bottom = fn.StartsWith("gelombang") || fn.StartsWith("debu") || fn.StartsWith("genangan") || fn.StartsWith("cipratan") || fn.StartsWith("aura") || fn.StartsWith("penanda");
            ImportSinglePivot(p, bottom ? new Vector2(0.5f, 0f) : new Vector2(0.5f, 0.5f));
        }
        log.Append("impor efek Sang Jagal: selesai\n");
        foreach (var p in Pngs(CoreMap).Concat(Pngs(CoreMap + "Boss")))
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(p);
            if (ti.textureType == TextureImporterType.Sprite && ti.spriteImportMode == SpriteImportMode.Single && ti.spritePixelsPerUnit == Ppu
                && ti.filterMode == FilterMode.Point && ti.textureCompression == TextureImporterCompression.Uncompressed) continue;
            Base(ti);
            ti.spriteImportMode = SpriteImportMode.Single;
            var st = new TextureImporterSettings(); ti.ReadTextureSettings(st);
            st.spriteAlignment = (int)SpriteAlignment.TopLeft; st.spritePivot = new Vector2(0f, 1f); st.spriteMeshType = SpriteMeshType.FullRect;
            ti.SetTextureSettings(st);
            ti.SaveAndReimport();
            log.Append($"impor map Core {p.Substring(CoreMap.Length)}\n");
        }
    }

    static IEnumerable<string> Pngs(string dir) => Directory.Exists(dir)
        ? Directory.GetFiles(dir, "*.png").Select(f => f.Replace('\\', '/')).OrderBy(f => f) : Enumerable.Empty<string>();

    static bool NeedsSlice(string path, int sprites)
    {
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        return ti.textureType != TextureImporterType.Sprite || ti.spriteImportMode != SpriteImportMode.Multiple || ti.spritePixelsPerUnit != Ppu
            || ti.filterMode != FilterMode.Point || ti.textureCompression != TextureImporterCompression.Uncompressed
            || AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().Count() != sprites;
    }

    static void Base(TextureImporter ti)
    {
        ti.textureType = TextureImporterType.Sprite;
        ti.spritePixelsPerUnit = Ppu;
        ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        ti.maxTextureSize = 8192;
        ti.wrapMode = TextureWrapMode.Clamp;
    }

    static void Slice(string path, int n, int fw, int fh, SpriteMetaData? extra)
    {
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        Base(ti);
        ti.spriteImportMode = SpriteImportMode.Multiple;
        string prefix = Path.GetFileNameWithoutExtension(path);
#pragma warning disable 618
        var metas = Enumerable.Range(0, n).Select(i => new SpriteMetaData
        { name = $"{prefix}_{i}", rect = new Rect(i * fw, 0, fw, fh), alignment = (int)SpriteAlignment.Custom, pivot = new Vector2(0.5f, 0f) }).ToList();
        if (extra.HasValue) metas.Add(extra.Value);
        ti.spritesheet = metas.ToArray();
#pragma warning restore 618
        ti.SaveAndReimport();
    }

    static void SlicePivot(string path, int n, int fw, int fh, Vector2 pivot)
    {
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        Base(ti);
        ti.spriteImportMode = SpriteImportMode.Multiple;
        string prefix = Path.GetFileNameWithoutExtension(path);
#pragma warning disable 618
        ti.spritesheet = Enumerable.Range(0, n).Select(i => new SpriteMetaData
        { name = $"{prefix}_{i}", rect = new Rect(i * fw, 0, fw, fh), alignment = (int)SpriteAlignment.Custom, pivot = pivot }).ToArray();
#pragma warning restore 618
        ti.SaveAndReimport();
    }

    static void ImportSinglePivot(string path, Vector2 pivot)
    {
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        Base(ti);
        ti.spriteImportMode = SpriteImportMode.Single;
        var st = new TextureImporterSettings(); ti.ReadTextureSettings(st);
        st.spriteAlignment = (int)SpriteAlignment.Custom; st.spritePivot = pivot;
        ti.SetTextureSettings(st);
        ti.SaveAndReimport();
    }

    static Sprite[] JagalFx(string fx) => Pngs(BossArt + "SangJagal/Efek")
        .Where(f => Regex.IsMatch(Path.GetFileName(f), "^" + fx + @"_\d+\.png$"))
        .Select(f => AssetDatabase.LoadAssetAtPath<Sprite>(f)).ToArray();

    static BossVfx MakeVfxPrefab(string name, Sprite[] frames, float fps, float life, float grow, float fade, int order, float scale = 1f)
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
        var p = PrefabUtility.SaveAsPrefabAsset(go, Prefabs + name + ".prefab");
        Object.DestroyImmediate(go);
        return p.GetComponent<BossVfx>();
    }

    static BossShockwave MakeShockwavePrefab(string name, Sprite[] frames, float fps, Vector2 boxSize, LayerMask solid)
    {
        var go = new GameObject(name);
        var child = new GameObject("Sprite"); child.transform.SetParent(go.transform, false);
        var sr = child.AddComponent<SpriteRenderer>(); sr.sprite = frames[0]; sr.sortingOrder = 12;
        var col = go.AddComponent<BoxCollider2D>(); col.isTrigger = true; col.size = boxSize; col.offset = new Vector2(0f, boxSize.y * 0.5f);
        var w = go.AddComponent<BossShockwave>();
        var so = new SerializedObject(w);
        so.FindProperty("sprite").objectReferenceValue = sr;
        so.FindProperty("hitBox").objectReferenceValue = col;
        so.FindProperty("blockers").intValue = solid;
        so.FindProperty("fps").floatValue = fps;
        var fp = so.FindProperty("frames"); fp.arraySize = frames.Length;
        for (int i = 0; i < frames.Length; i++) fp.GetArrayElementAtIndex(i).objectReferenceValue = frames[i];
        so.ApplyModifiedPropertiesWithoutUndo();
        var p = PrefabUtility.SaveAsPrefabAsset(go, Prefabs + name + ".prefab");
        Object.DestroyImmediate(go);
        return p.GetComponent<BossShockwave>();
    }

    static BossSpore MakeSporePrefab(string name, Sprite[] frames, float fps, float hitRadius, BossVfx impact, BossVfx puddle, bool upright = false)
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
        so.FindProperty("fps").floatValue = fps;
        so.FindProperty("hitRadius").floatValue = hitRadius;
        so.FindProperty("impactPrefab").objectReferenceValue = impact;
        so.FindProperty("puddlePrefab").objectReferenceValue = puddle;
        so.ApplyModifiedPropertiesWithoutUndo();
        var p = PrefabUtility.SaveAsPrefabAsset(go, Prefabs + name + ".prefab");
        Object.DestroyImmediate(go);
        return p.GetComponent<BossSpore>();
    }

    /// <summary>Bulan sabit di frame 1 sheet sembur SUBJECT-07: kotak piksel berwarna (amber) di depan tangan.</summary>
    static SpriteMetaData CrescentMeta(string path)
    {
        var t = LoadTex(path);
        var px = t.GetPixels32();
        int minX = int.MaxValue, maxX = -1, minY = int.MaxValue, maxY = -1;
        for (int y = 0; y < t.height; y++)
            for (int x = 192 + 110; x < 384; x++) // di depan badan (badan frame 1 sampai x lokal ±130)
            {
                var c = px[y * t.width + x];
                if (c.a > 127 && c.r > 150 && c.r - c.b > 70 && c.r >= c.g) { minX = Mathf.Min(minX, x); maxX = Mathf.Max(maxX, x); minY = Mathf.Min(minY, y); maxY = Mathf.Max(maxY, y); }
            }
        Object.DestroyImmediate(t);
        // Ujung jari yang ikut terwarnai di tepi kiri tidak masalah: bulan sabit menempel di ujung cakar.
        var r = new Rect(minX - 1, minY - 1, maxX - minX + 3, maxY - minY + 3);
        log.Append($"  bulan sabit SUBJECT-07: {r}\n");
#pragma warning disable 618
        return new SpriteMetaData { name = Crescent, rect = r, alignment = (int)SpriteAlignment.Custom, pivot = new Vector2(0.5f, 0.5f) };
#pragma warning restore 618
    }

    static Texture2D LoadTex(string path)
    {
        var t = new Texture2D(2, 2);
        t.LoadImage(File.ReadAllBytes(path));
        return t;
    }

    static Sprite[] Frames(string path) => AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>()
        .Where(s => Regex.IsMatch(s.name, @"_\d+$"))
        .OrderBy(s => int.Parse(s.name.Substring(s.name.LastIndexOf('_') + 1))).ToArray();

    static string Sheet(string dir, string prefix, string anim) => Pngs(BossArt + dir)
        .First(f => Regex.IsMatch(Path.GetFileName(f), $"^{prefix}{anim}_(\\d+x\\d+_\\d+frame|\\d+frame_\\d+fps)\\.png$"));

    /// <summary>Tinggi badan (piksel) di frame 0 sheet diam.</summary>
    static int BodyHeight(string sheet)
    {
        var sp = Frames(sheet)[0];
        var t = LoadTex(sheet);
        var r = sp.rect; int top = -1, bottom = -1;
        for (int y = (int)r.y; y < (int)r.yMax; y++)
            for (int x = (int)r.x; x < (int)r.xMax; x++)
                if (t.GetPixel(x, y).a > 0.5f) { if (bottom < 0) bottom = y; top = y; break; }
        Object.DestroyImmediate(t);
        return top - bottom + 1;
    }

    /// <summary>Titik mulut (unit dari kaki, menghadap kanan): piksel terkanan di seperempat atas tubuh (pola BuildUjiMap).</summary>
    static Vector2 Mouth(string sheet, int frame)
    {
        var sp = Frames(sheet)[frame];
        var tex = LoadTex(sheet);
        var r = sp.rect; int top = -1, right = -1;
        for (int y = (int)r.yMax - 1; y >= (int)r.y && top < 0; y--)
            for (int x = (int)r.x; x < (int)r.xMax; x++) if (tex.GetPixel(x, y).a > 0.5f) { top = y; break; }
        int bottom = (int)r.y, bandLo = top - (top - bottom) / 4;
        for (int y = bandLo; y <= top; y++) for (int x = (int)r.xMax - 1; x >= (int)r.x; x--) if (tex.GetPixel(x, y).a > 0.5f) { right = Mathf.Max(right, x); break; }
        Object.DestroyImmediate(tex);
        return new Vector2(right - 2 - (r.x + r.width * 0.5f), (top - bottom) * 0.8f) / Ppu;
    }

    // ================= Animasi MutantZombieBoss =================

    struct Def
    {
        public string name, sheet; public int[] frames; public float fps; public bool loop; public int tell, hit;
        public Def(string name, string sheet, int[] frames, float fps, bool loop, int tell = -1, int hit = -1)
        { this.name = name; this.sheet = sheet; this.frames = frames; this.fps = fps; this.loop = loop; this.tell = tell; this.hit = hit; }
    }

    static void SetMutantAnims(SerializedObject so, string dir, string prefix, Def[] defs, SpriteRenderer sr)
    {
        var anims = so.FindProperty("animations");
        anims.arraySize = defs.Length;
        for (int i = 0; i < defs.Length; i++)
        {
            var d = defs[i];
            var all = Frames(Sheet(dir, prefix, d.sheet));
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
        }
        log.Append("  animasi: " + string.Join(", ", defs.Select(d => d.name)) + "\n");
    }

    // Kolider badan dan sentuh dari tinggi badan (piksel) dan lebar badan (tile). Badan sedikit lebih pendek dari gambar
    // (kepala/topi tidak dihitung penuh), sentuh sedikit lebih kecil dari badan (pola BuildUjiMap).
    static void SetBody(BoxCollider2D body, BoxCollider2D touch, int heightPx, float width)
    {
        float h = heightPx / Ppu - 0.1f;
        body.size = new Vector2(width, h); body.offset = new Vector2(0f, h * 0.5f);
        touch.size = new Vector2(width - 0.2f, h - 0.2f); touch.offset = new Vector2(0f, (h - 0.2f) * 0.5f);
        log.Append($"  kolider badan {body.size}, sentuh {touch.size}\n");
    }

    static void SetSpecial(MutantBossData data, bool radial)
    {
        data.specialDamage = 23;   // Ground Slam Brute, Tabel Data 7 (keputusan 17 Desember 2026)
        data.specialRange = 3f;
        data.specialFromPhase = 2;
        data.specialRadialNova = radial;
        EditorUtility.SetDirty(data);
    }

    // ================= Level 1: Satpam Mutan =================

    static void Level1()
    {
        var scene = EditorSceneManager.OpenScene(Root + "/Scenes/Level1_RuinedCity.unity", OpenSceneMode.Single);
        var boss = Object.FindAnyObjectByType<MutantZombieBoss>(FindObjectsInactive.Include);
        log.Append($"Level 1: {boss.name}\n");
        var so = new SerializedObject(boss);
        const string dir = "SatpamMutan", pre = "satpam_";
        int h = BodyHeight(Sheet(dir, pre, "diam"));
        SetBody((BoxCollider2D)so.FindProperty("bodyCollider").objectReferenceValue, (BoxCollider2D)so.FindProperty("contactTrigger").objectReferenceValue, h, 1.3f);
        so.FindProperty("mouthOffset").vector2Value = Mouth(Sheet(dir, pre, "aum"), 2);
        so.FindProperty("clawVfxPrefab").objectReferenceValue = null; // busur sulur sudah tergambar di sheet cambuk baru
        // Pasang VFX khusus Satpam Mutan (akar parasit merah tua, duri tulang, percikan cakar, debu beton mall)
        const string sFx = BossArt + "SatpamMutan/Efek/";
        if (Directory.Exists(sFx))
        {
            LayerMask solid = 1 << GroundLayer;
            var impact = MakeVfxPrefab("Satpam_ParasitPecah", Frames(sFx + "satpam_pecah_48x48_4frame.png"), 14f, 0.34f, 1.05f, 0.45f, 25);
            var puddle = MakeVfxPrefab("Satpam_GenanganDarah", Frames(sFx + "satpam_genangan_48x18_4frame.png"), 6f, 2.4f, 1.04f, 0.4f, 5);
            var spore = MakeSporePrefab("Satpam_BolaParasit", Frames(sFx + "satpam_proyektil_36x24_4frame.png"), 12f, 0.45f, impact, puddle);
            var shock = MakeShockwavePrefab("Satpam_Gelombang", Frames(sFx + "satpam_gelombang_64x40_4frame.png"), 12f, new Vector2(1.8f, 1f), solid);
            var splash = MakeVfxPrefab("Satpam_PercikanCakar", Frames(sFx + "satpam_percikan_40x40_4frame.png"), 16f, 0.32f, 1.08f, 0.45f, 25);
            var dust = MakeVfxPrefab("Satpam_DebuHantam", Frames(sFx + "satpam_debu_hantam_64x32_4frame.png"), 12f, 0.38f, 1.05f, 0.45f, 22);
            var erupt = MakeVfxPrefab("Satpam_ErupsiAkar", Frames(sFx + "satpam_erupsi_akar_64x64_6frame.png"), 12f, 0.56f, 1.02f, 0.32f, 14);
            so.FindProperty("shockwavePrefab").objectReferenceValue = shock;
            so.FindProperty("sporePrefab").objectReferenceValue = spore;
            so.FindProperty("acidSplashPrefab").objectReferenceValue = splash;
            so.FindProperty("slamVfxPrefab").objectReferenceValue = dust;
            so.FindProperty("specialVfxPrefab").objectReferenceValue = erupt;
            log.Append("  VFX Satpam Mutan: Gelombang, BolaParasit, ParasitPecah, GenanganDarah, PercikanCakar, DebuHantam, ErupsiAkar\n");
        }
        var sr = (SpriteRenderer)so.FindProperty("sprite").objectReferenceValue;
        // Pemetaan sama dengan BuildUjiMap (cakar = cambuk sulur, sembur = aum), ditambah jalan dan serangan khusus.
        SetMutantAnims(so, dir, pre, new[]
        {
            new Def("idle", "diam", null, 6f, true),
            new Def("walk", "jalan", null, 8f, true),
            new Def("claw", "cambuk_sulur", null, 10f, false, 1, 3),
            new Def("lunge", "terjang", null, 14f, false, 1, 2),
            new Def("slam", "hantam_tanah", null, 10f, false, 2, 3),
            new Def("spit", "aum", null, 8f, false, 1, 2),
            new Def("roar", "aum", null, 8f, true),
            new Def("death", "kena_serang_mati", new[] { 2, 3, 4, 5, 6, 7 }, 8f, false),
            // Erupsi akar parasit: frame 0 lengan terangkat (tanda), 1-2 menancap ke tanah, 3-5 akar meledak di depan.
            new Def("special", "serangan_khusus_erupsi_sulur", null, 10f, false, 0, 3),
        }, sr);
        so.ApplyModifiedPropertiesWithoutUndo();
        SetSpecial((MutantBossData)so.FindProperty("data").objectReferenceValue, false);
        log.Append($"  tinggi {h} px, mulut {so.FindProperty("mouthOffset").vector2Value}\n");
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    // ================= Level 2: Sang Jagal =================

    static void Level2()
    {
        var scene = EditorSceneManager.OpenScene(Root + "/Scenes/Level2_Factory.unity", OpenSceneMode.Single);
        var boss = Object.FindAnyObjectByType<SangJagalBoss>(FindObjectsInactive.Include);
        log.Append($"Level 2: {boss.name}\n");
        var so = new SerializedObject(boss);
        const string dir = "SangJagal";
        int h = BodyHeight(Sheet(dir, "", "diam"));
        float scale = h / 70f; // terhadap sprite paket pertama 70 px (pola BuildUjiMap)
        so.FindProperty("spriteScale").floatValue = scale;
        // Ukuran badan paket: 1,0 × 2,1 unit untuk 70 px, sentuh 0,9 × 1,9.
        var body = (BoxCollider2D)so.FindProperty("bodyCollider").objectReferenceValue;
        var touch = (BoxCollider2D)so.FindProperty("contactTrigger").objectReferenceValue;
        body.size = new Vector2(1.0f, 2.1f) * scale; body.offset = new Vector2(0f, 1.05f * scale);
        touch.size = new Vector2(0.9f, 1.9f) * scale; touch.offset = new Vector2(0f, 0.95f * scale);
        var aura = (SpriteRenderer)so.FindProperty("aura").objectReferenceValue;
        if (aura != null) { aura.transform.localPosition = new Vector3(0.1f, -0.05f, 0f) * scale; aura.transform.localScale = Vector3.one * scale; }
        so.FindProperty("mouthOffset").vector2Value = Mouth(Sheet(dir, "", "ludah"), 2);
        // Busur tebasan sudah tergambar di sheet cakar baru (frame 1, 3, 5): efek tebasan tambahan dilepas.
        so.FindProperty("slashVfx").objectReferenceValue = null;
        so.FindProperty("slashCombo").arraySize = 0;
        // Perbarui seluruh VFX Sang Jagal (lumpur mustard-olive, uap limbah tekanan tinggi, cincin aum, aura uap tangki, penanda asam)
        {
            LayerMask solid = 1 << GroundLayer;
            var splash = MakeVfxPrefab("Jagal_Cipratan", JagalFx("cipratan"), 14f, 0.28f, 1.05f, 0.4f, 25);
            var dust = MakeVfxPrefab("Jagal_Debu", JagalFx("debu"), 12f, 0.36f, 1.05f, 0.45f, 9);
            var puddle = MakeVfxPrefab("Jagal_Genangan", JagalFx("genangan"), 6f, 2.5f, 1.03f, 0.4f, 5);
            var roar = MakeVfxPrefab("Jagal_CincinAum", JagalFx("aum"), 12f, 0.42f, 1.1f, 0.45f, 23, scale);
            var marker = MakeVfxPrefab("Jagal_Penanda", JagalFx("penanda"), 8f, 5f, 1f, 0f, 6);
            var steam = MakeVfxPrefab("Jagal_UapLimbah", JagalFx("uap_limbah"), 12f, 0.56f, 1.12f, 0.42f, 23);
            var spit = MakeSporePrefab("Jagal_BolaRacun", JagalFx("bola_racun"), 12f, 0.38f, splash, puddle, false);
            var drop = MakeSporePrefab("Jagal_TetesAsam", JagalFx("tetes"), 12f, 0.3f, splash, null, true);
            var shock = MakeShockwavePrefab("Jagal_Gelombang", JagalFx("gelombang"), 12f, new Vector2(1.25f, 0.85f), solid);
            var auraFrames = JagalFx("aura");
            var af = so.FindProperty("auraFrames"); af.arraySize = auraFrames.Length;
            for (int k = 0; k < auraFrames.Length; k++) af.GetArrayElementAtIndex(k).objectReferenceValue = auraFrames[k];
            if (aura != null && auraFrames.Length > 0) aura.sprite = auraFrames[0];
            so.FindProperty("shockwavePrefab").objectReferenceValue = shock;
            so.FindProperty("spitPrefab").objectReferenceValue = spit;
            so.FindProperty("acidDropPrefab").objectReferenceValue = drop;
            so.FindProperty("dustVfx").objectReferenceValue = dust;
            so.FindProperty("splashVfx").objectReferenceValue = splash;
            so.FindProperty("markerVfx").objectReferenceValue = marker;
            so.FindProperty("roarVfx").objectReferenceValue = roar;
            so.FindProperty("steamVfx").objectReferenceValue = steam;
            so.FindProperty("rageTint").colorValue = new Color(0.92f, 0.86f, 0.62f); // denyut oker-olive hangat (palet 51 warna)
            log.Append("  VFX Sang Jagal: Gelombang, BolaRacun, TetesAsam, Cipratan, Genangan, CincinAum, Penanda, Aura, Debu, UapLimbah\n");
        }

        var loops = new HashSet<string> { "diam", "jalan", "terjang_lari", "pusing", "aum" };
        var names = new[] { "diam", "jalan", "cakar", "terjang_siap", "terjang_lari", "tabrak", "pusing", "lompat_siap", "lompat_naik",
            "lompat_turun", "hantam", "ludah", "rantai", "aum", "sakit", "mati", "sembur_limbah" };
        // Frame tanda dan kena sheet baru (dilihat dari gambar 17 Desember 2026). Rentang tinggi = kaki pemain relatif kaki boss,
        // sebelum dikali spriteScale: rantai lurus setinggi tangan (±1,8 tile), uap setinggi masker (±1,7 tile).
        var tell = new Dictionary<string, int> { { "cakar", 0 }, { "rantai", 0 }, { "ludah", 1 }, { "terjang_siap", 1 }, { "sembur_limbah", 2 } };
        var hits = new Dictionary<string, int[]> { { "cakar", new[] { 1, 3, 5 } }, { "rantai", new[] { 1, 2, 3 } }, { "ludah", new[] { 2 } }, { "sembur_limbah", new[] { 3, 4, 5 } } };
        var bands = new Dictionary<string, Vector2> { { "rantai", new Vector2(-0.5f, 1.5f) }, { "sembur_limbah", new Vector2(-0.4f, 1.6f) } };
        var sr = (SpriteRenderer)so.FindProperty("sprite").objectReferenceValue;
        var anims = so.FindProperty("animations");
        anims.arraySize = names.Length;
        for (int i = 0; i < names.Length; i++)
        {
            string path = Sheet(dir, "", names[i] == "sembur_limbah" ? "serangan_khusus_sembur_limbah" : names[i]);
            var fr = Frames(path);
            var e = anims.GetArrayElementAtIndex(i);
            e.FindPropertyRelative("name").stringValue = names[i];
            e.FindPropertyRelative("fps").floatValue = float.Parse(Regex.Match(Path.GetFileName(path), @"_(\d+)fps").Groups[1].Value);
            e.FindPropertyRelative("loop").boolValue = loops.Contains(names[i]);
            e.FindPropertyRelative("tellFrame").intValue = tell.TryGetValue(names[i], out var t) ? t : -1;
            var hf = e.FindPropertyRelative("hitFrames");
            var hv = hits.TryGetValue(names[i], out var hh) ? hh : new int[0];
            hf.arraySize = hv.Length;
            for (int k = 0; k < hv.Length; k++) hf.GetArrayElementAtIndex(k).intValue = hv[k];
            var hb = e.FindPropertyRelative("hitBands");
            hb.arraySize = bands.ContainsKey(names[i]) ? 1 : 0;
            if (hb.arraySize == 1) hb.GetArrayElementAtIndex(0).vector2Value = bands[names[i]];
            var fp = e.FindPropertyRelative("frames"); fp.arraySize = fr.Length;
            for (int k = 0; k < fr.Length; k++) fp.GetArrayElementAtIndex(k).objectReferenceValue = fr[k];
            if (i == 0) sr.sprite = fr[0];
        }
        so.ApplyModifiedPropertiesWithoutUndo();
        var data = (SangJagalData)so.FindProperty("data").objectReferenceValue;
        data.specialDamage = 23; data.specialRange = 3f; data.specialFromPhase = 2; // Ground Slam Brute, keputusan 17 Desember 2026
        EditorUtility.SetDirty(data);
        log.Append($"  tinggi {h} px, spriteScale {scale:0.###}, kolider {body.size}, mulut {so.FindProperty("mouthOffset").vector2Value}, {names.Length} animasi\n");
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    // ================= Level 3: SUBJECT-07 =================

    [System.Serializable] class P { public float x, y; }
    [System.Serializable] class LabBossJ { public P spawn_pemain_saran, spawn_boss_saran; }

    static void Level3()
    {
        var scene = EditorSceneManager.OpenScene(Root + "/Scenes/Level3_ContaminatedZone.unity", OpenSceneMode.Single);
        var all = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToList();
        var room = all.First(t => t.name == "Lab_RuangBoss");
        foreach (var old in all.Where(t => t != null && t.parent == room && (t.name == "Boss_Subject07" || t.name == "PemicuBoss" || t.name == "ZonaKamera_RuangBoss")).ToList())
            Object.DestroyImmediate(old.gameObject); // jalankan ulang: buat baru
        // Ruang boss Lab: 960 x 540 px, pojok kiri bawah 10 unit di kanan level 2880 px (BuildUjiMap.LabMap).
        Vector2 origin = new Vector2(2880f / Ppu + 10f, 0f);
        Vector2 W(float x, float y) => new Vector2(origin.x + x / Ppu, origin.y + (540f - y) / Ppu);
        var jb = Newtonsoft.Json.JsonConvert.DeserializeObject<LabBossJ>(File.ReadAllText(LabMap + "Boss/collision.json"));
        Vector2 rMin = origin, rMax = origin + new Vector2(960f / Ppu, 540f / Ppu);

        var boss = BuildSubject07(room, W(jb.spawn_boss_saran.x, jb.spawn_boss_saran.y));

        // Pemicu pertarungan: seluruh ruang kecuali 4 tile pertama dari pintu masuk (pola ruang boss mall Level 1).
        var min = W(jb.spawn_pemain_saran.x + 128f, 540f); var max = W(960f, 0f);
        var trig = new GameObject("PemicuBoss");
        trig.transform.SetParent(room, false);
        trig.transform.position = (min + max) * 0.5f;
        var tc = trig.AddComponent<BoxCollider2D>(); tc.isTrigger = true; tc.size = new Vector2(Mathf.Abs(max.x - min.x), Mathf.Abs(max.y - min.y));
        var arena = trig.AddComponent<BossArena>();
        var exit = all.First(t => t.name == "PintuKeluar_Area3").GetComponent<AreaExit>();
        var aso = new SerializedObject(arena);
        aso.FindProperty("boss").objectReferenceValue = boss;
        aso.FindProperty("areaExit").objectReferenceValue = exit;
        aso.FindProperty("defeatedHint").stringValue = "Boss kalah. Pintu EXIT terbuka";
        aso.ApplyModifiedPropertiesWithoutUndo();
        var eso = new SerializedObject(exit);
        eso.FindProperty("unlocked").boolValue = false; // pintu EXIT terkunci sampai SUBJECT-07 kalah
        eso.ApplyModifiedPropertiesWithoutUndo();
        var bar = Object.FindAnyObjectByType<BossHealthBar>(FindObjectsInactive.Include);
        var bso = new SerializedObject(bar);
        bso.FindProperty("boss").objectReferenceValue = boss;
        bso.ApplyModifiedPropertiesWithoutUndo();

        // Batas kamera ruang boss dipasang lagi selama pemain di dalam (setelah respawn di checkpoint ruang boss).
        var cam = Object.FindAnyObjectByType<CameraFollow>(FindObjectsInactive.Include);
        var zone = new GameObject("ZonaKamera_RuangBoss");
        zone.transform.SetParent(room, false);
        Vector2 zMin = rMin + new Vector2(0.5f, -5f), zMax = rMax + new Vector2(-0.5f, 5f);
        zone.transform.position = (zMin + zMax) * 0.5f;
        var zc = zone.AddComponent<BoxCollider2D>(); zc.isTrigger = true; zc.size = zMax - zMin;
        var z = zone.AddComponent<CameraBoundsZone>();
        var zso = new SerializedObject(z);
        zso.FindProperty("cameraFollow").objectReferenceValue = cam;
        zso.FindProperty("boundsMin").vector2Value = rMin;
        zso.FindProperty("boundsMax").vector2Value = rMax;
        zso.ApplyModifiedPropertiesWithoutUndo();

        log.Append($"Level 3: SUBJECT-07 di {boss.transform.position}, pemicu x {min.x:0.##}..{max.x:0.##}, pintu EXIT {exit.transform.position} terkunci\n");
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static MutantZombieBoss BuildSubject07(Transform room, Vector2 feet)
    {
        // Angka: salinan Boss_MutantZombie (acuan Brute, Tabel Data 7), nama dan bentuk serangan khusus sendiri.
        string dataPath = Root + "/Data/Boss_Subject07.asset";
        var data = AssetDatabase.LoadAssetAtPath<MutantBossData>(dataPath);
        if (data == null)
        {
            data = Object.Instantiate(AssetDatabase.LoadAssetAtPath<MutantBossData>(Root + "/Data/Boss_MutantZombie.asset"));
            AssetDatabase.CreateAsset(data, dataPath);
        }
        data.bossName = "SUBJECT-07";
        SetSpecial(data, true);
        var common = AssetDatabase.LoadAssetAtPath<BossData>(Root + "/Data/Boss_Common.asset");
        LayerMask solid = 1 << GroundLayer;

        const string dir = "Subject07", pre = "subject07_";
        string sembur = Sheet(dir, pre, "sembur");
        var crescent = AssetDatabase.LoadAllAssetsAtPath(sembur).OfType<Sprite>().First(s => s.name == Crescent);
        var dust = AssetDatabase.LoadAssetAtPath<BossVfx>(Prefabs + "Vfx_DebuHantam.prefab");
        var projectile = MakeCrescent(crescent, dust);

        var go = new GameObject("Boss_Subject07") { layer = EnemyLayer };
        go.transform.SetParent(room, false);
        go.transform.position = feet;
        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 3f; rb.mass = 1000f; rb.freezeRotation = true; rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        var body = go.AddComponent<BoxCollider2D>();
        body.sharedMaterial = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(Root + "/Settings/NoFriction.physicsMaterial2D");
        var touchGo = new GameObject("Sentuh") { layer = EnemyLayer };
        touchGo.transform.SetParent(go.transform, false);
        var touch = touchGo.AddComponent<BoxCollider2D>(); touch.isTrigger = true;
        int h = BodyHeight(Sheet(dir, pre, "diam"));
        SetBody(body, touch, h, 1.3f);
        var visual = new GameObject("Visual");
        visual.transform.SetParent(go.transform, false);
        var sr = visual.AddComponent<SpriteRenderer>(); sr.sortingOrder = 8;

        var boss = go.AddComponent<MutantZombieBoss>();
        var so = new SerializedObject(boss);
        so.FindProperty("common").objectReferenceValue = common;
        so.FindProperty("data").objectReferenceValue = data;
        so.FindProperty("bodyCollider").objectReferenceValue = body;
        so.FindProperty("contactTrigger").objectReferenceValue = touch;
        so.FindProperty("visual").objectReferenceValue = visual.transform;
        so.FindProperty("sprite").objectReferenceValue = sr;
        so.FindProperty("shockwavePrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<BossShockwave>(Prefabs + "Boss_Gelombang.prefab");
        so.FindProperty("sporePrefab").objectReferenceValue = projectile;
        so.FindProperty("acidSplashPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<BossVfx>(Prefabs + "Vfx_PercikanAsam.prefab");
        so.FindProperty("slamVfxPrefab").objectReferenceValue = dust;
        so.FindProperty("clawVfxPrefab").objectReferenceValue = null; // busur cakar sudah tergambar di sheet serang
        so.FindProperty("solidMask").intValue = solid;
        // Bulan sabit keluar dari ujung cakar: tengah sprite bulan sabit relatif terhadap kaki (tengah bawah frame 1).
        var c = crescent.rect.center;
        so.FindProperty("mouthOffset").vector2Value = new Vector2(c.x - (192f + 96f), c.y) / Ppu;
        so.FindProperty("rageTint").colorValue = new Color(1f, 0.75f, 0.45f); // berdenyut amber seperti celah helm (fase 3)
        // Pemetaan ke serangan MutantZombieBoss: cakar = serang, terjang, hantam, sembur = lontaran bulan sabit,
        // aum (awal pertarungan, pindah fase) = memegangi kepala (frame 0-2 serangan khusus), mati = frame 2-7.
        SetMutantAnims(so, dir, pre, new[]
        {
            new Def("idle", "diam", null, 6f, true),
            new Def("walk", "jalan", null, 8f, true),
            new Def("claw", "serang", null, 10f, false, 1, 3),
            new Def("lunge", "terjang", null, 10f, false, 1, 3),
            new Def("slam", "hantam", null, 10f, false, 2, 3),
            new Def("spit", "sembur", new[] { 0, 1, 2, 3 }, 8f, false, 1, 2),
            new Def("roar", "serangan_khusus_ledakan_belenggu", new[] { 0, 1, 2 }, 6f, true),
            new Def("death", "kena_serang_mati", new[] { 2, 3, 4, 5, 6, 7 }, 8f, false),
            // Ledakan belenggu psikis: frame 0-2 memegangi kepala (tanda), 3-5 ledakan di sekitar tubuh.
            new Def("special", "serangan_khusus_ledakan_belenggu", null, 10f, false, 2, 3),
        }, sr);
        so.ApplyModifiedPropertiesWithoutUndo();
        visual.transform.localScale = new Vector3(-1f, 1f, 1f); // menghadap kiri (ke pintu masuk) saat diam
        log.Append($"  SUBJECT-07 tinggi {h} px, mulut {so.FindProperty("mouthOffset").vector2Value}\n");
        return boss;
    }

    /// <summary>Proyektil bulan sabit psikis SUBJECT-07 (BossSpore, terbang melengkung dan berputar mengikuti arah).</summary>
    static BossSpore MakeCrescent(Sprite crescent, BossVfx impact)
    {
        var go = new GameObject("Subject07_BulanSabit");
        var sr = go.AddComponent<SpriteRenderer>(); sr.sprite = crescent; sr.sortingOrder = 24;
        var s = go.AddComponent<BossSpore>();
        var so = new SerializedObject(s);
        so.FindProperty("sprite").objectReferenceValue = sr;
        var fp = so.FindProperty("flyFrames"); fp.arraySize = 1;
        fp.GetArrayElementAtIndex(0).objectReferenceValue = crescent;
        so.FindProperty("impactPrefab").objectReferenceValue = impact;
        so.FindProperty("puddlePrefab").objectReferenceValue = null;
        so.ApplyModifiedPropertiesWithoutUndo();
        var p = PrefabUtility.SaveAsPrefabAsset(go, Prefabs + "Subject07_BulanSabit.prefab");
        Object.DestroyImmediate(go);
        return p.GetComponent<BossSpore>();
    }
}
