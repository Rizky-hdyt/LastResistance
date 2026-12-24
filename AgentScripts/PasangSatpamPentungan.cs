using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Bosses;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

// DIGANTIKAN 24 Desember 2026: AgentScripts/PasangBossKhusus.cs mode "sheet" dan "satpam" (warna sheet v2 dan tiga serangan khusus).
// Mode "pasang" di sini mengisi field serangan khusus lama yang sudah dihapus. Jangan dijalankan lagi.
// Boss Level 1 Satpam Mutan versi pentungan (22 Desember 2026, permintaan tim: ganti penuh, tinggi 118 px, frame 192 x 160).
// Sumber: _TinjauMap/BossMarah (hasil ekstrak Assets/Boss_Marah_Sheet1_sampai_5.zip, tidak diubah).
//  "sheet"  : baris sheet dipotong jadi strip per animasi, 35 warna dipetakan ke palet master, frame yang melayang diturunkan
//             ke lantai, hasil ditulis ke Art/Bosses/SatpamMutan/Pentungan. Gelombang lantai = gelombang lama tanpa merah.
//  "pasang" : impor strip, pasang animasi, kolider, efek, dan objek yang dilewati boss di Level1_RuinedCity.
// PasangBossBaru "level1" memasang sprite lama; jangan dijalankan lagi untuk Level 1.
// unity command script run --file AgentScripts/PasangSatpamPentungan.cs --entry PasangSatpamPentungan.Run --args '["sheet"]'
public static class PasangSatpamPentungan
{
    const string Src = "_TinjauMap/BossMarah/";
    const string Out = "Assets/_Project/Art/Bosses/SatpamMutan/Pentungan/";
    const string OldFx = "Assets/_Project/Art/Bosses/SatpamMutan/Efek/";
    const string Prefabs = "Assets/_Project/Prefabs/Bosses/";
    const int FW = 192, FH = 160;
    const float Ppu = 32f;

    // berkas sumber, baris (0 = atas), jumlah frame, nama animasi
    static readonly (string file, int row, int n, string anim)[] Strips =
    {
        ("Boss_Marah_Sheet1_Idle_Jalan.png", 0, 6, "diam"),
        ("Boss_Marah_Sheet1_Idle_Jalan.png", 1, 8, "jalan"),
        ("Boss_Marah_Sheet2_Pentungan.png", 0, 8, "pentung_hantam"),
        ("Boss_Marah_Sheet2_Pentungan.png", 1, 8, "pentung_ayun"),
        ("Boss_Marah_Sheet3_Cakar_Peluit.png", 0, 8, "cakar"),
        ("Boss_Marah_Sheet3_Cakar_Peluit.png", 1, 8, "peluit"),
        ("Boss_Marah_Sheet4_Hurt_Mati.png", 0, 8, "sakit_pusing"),
        ("Boss_Marah_Sheet4_Hurt_Mati.png", 1, 8, "mati"),
        ("Boss_Marah_Sheet5_Terjang_PukulTanah.png", 0, 8, "terjang"),
        ("Boss_Marah_Sheet5_Terjang_PukulTanah.png", 1, 8, "pukul_tanah"),
    };

    // Peta warna sheet -> palet master. Kemeja turun satu tingkat (B5AC95, bukan DCD4BE) agar senada dengan Rex/Zombie/Soldier.
    static readonly Dictionary<string, string> Map = new Dictionary<string, string>
    {
        // garis tepi dan gelap
        {"191A19","1B1A20"}, {"282621","2B2A31"}, {"343431","3C3B43"}, {"54534E","55545C"},
        // kemeja
        {"E2DCC2","B5AC95"}, {"CCC5AA","B5AC95"}, {"A69D86","8E8574"}, {"928968","8E8574"}, {"827362","75747B"}, {"665C4A","55545C"},
        // seragam biru
        {"282D3C","1F2535"}, {"313A4A","2F3A52"}, {"3A4557","2F3A52"}, {"4E6278","46587A"},
        // kulit
        {"B0C181","A6AE9C"}, {"A1B079","868D5F"}, {"97A375","868D5F"}, {"849064","636B45"}, {"6D7656","636B45"}, {"5F634A","444B32"}, {"4C473A","444B32"}, {"3C362E","2C3022"},
        // pentungan
        {"341E18","2C201C"}, {"4E3928","4A3529"}, {"67422C","66392A"}, {"735433","6A4D39"}, {"926A3F","8D5537"}, {"AC8555","B07650"},
        // emas (lencana, tali, gesper) dan bisul
        {"AB823A","8A7444"}, {"BC963A","B09A63"}, {"EAC658","D99A45"}, {"FFD67A","F2D88A"}, {"FF802C","D99A45"}, {"DA421E","B0602A"}, {"96261C","7A3F1C"},
    };

    // Gelombang lama: akar merah -> pecahan lantai abu (boss baru tidak punya akar parasit).
    static readonly Dictionary<string, string> NoRed = new Dictionary<string, string>
    { {"3A1A1C","2B2A31"}, {"5E2A28","3C3B43"}, {"844038","55545C"}, {"A85F4E","75747B"}, {"4B2D25","3C3B43"}, {"7A4A38","55545C"}, {"A8704F","75747B"} };

    static StringBuilder log;

    public static string Run(string mode)
    {
        log = new StringBuilder();
        if (mode == "sheet") Sheets();
        else if (mode == "pasang") Install();
        else return "mode: sheet | pasang";
        return log.ToString();
    }

    // ================= Sheet =================

    static void Sheets()
    {
        Directory.CreateDirectory(Out);
        var map = Map.ToDictionary(k => Key(Hex(k.Key)), k => Hex(k.Value));
        var unknown = new Dictionary<int, int>();
        foreach (var group in Strips.GroupBy(s => s.file))
        {
            var t = Load(Src + group.Key);
            var px = t.GetPixels32(); int w = t.width, h = t.height;
            foreach (var s in group)
            {
                var o = new Color32[FW * s.n * FH];
                int y0 = h - (s.row + 1) * FH; var shifts = new List<string>();
                for (int f = 0; f < s.n; f++)
                {
                    int drop = FloorGap(px, w, f * FW, y0);
                    if (drop > 0) shifts.Add($"{f}:-{drop}px");
                    for (int y = drop; y < FH; y++)
                        for (int x = 0; x < FW; x++)
                        {
                            var c = px[(y0 + y) * w + f * FW + x];
                            if (c.a < 128) continue;
                            if (map.TryGetValue(Key(c), out var m)) c = m;
                            else unknown[Key(c)] = unknown.TryGetValue(Key(c), out var v) ? v + 1 : 1;
                            o[(y - drop) * FW * s.n + f * FW + x] = c;
                        }
                }
                Save(o, FW * s.n, FH, $"{Out}satpam_{s.anim}_{FW}x{FH}_{s.n}frame.png");
                log.AppendLine($"satpam_{s.anim}: {s.n} frame" + (shifts.Count > 0 ? ", diturunkan " + string.Join(" ", shifts) : ""));
            }
            Object.DestroyImmediate(t);
        }
        var g = Load(OldFx + "satpam_gelombang_64x40_4frame.png");
        var gp = g.GetPixels32(); var nr = NoRed.ToDictionary(k => Key(Hex(k.Key)), k => Hex(k.Value));
        for (int i = 0; i < gp.Length; i++) if (gp[i].a >= 128 && nr.TryGetValue(Key(gp[i]), out var m)) gp[i] = m;
        Save(gp, g.width, g.height, Out + "satpam_gelombang_lantai_64x40_4frame.png");
        Object.DestroyImmediate(g);
        log.AppendLine("warna tanpa peta: " + (unknown.Count == 0 ? "tidak ada" : string.Join(" ", unknown.Select(k => k.Key.ToString("X6") + "x" + k.Value))));
        AssetDatabase.Refresh();
    }

    // Jarak kosong di bawah kaki (frame jalan 6-8 melayang 2 px).
    static int FloorGap(Color32[] px, int w, int x0, int y0)
    {
        for (int y = 0; y < FH; y++) for (int x = 0; x < FW; x++) if (px[(y0 + y) * w + x0 + x].a >= 128) return y;
        return 0;
    }

    static Texture2D Load(string p) { var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); t.LoadImage(File.ReadAllBytes(p)); return t; }
    static void Save(Color32[] px, int w, int h, string path)
    {
        var t = new Texture2D(w, h, TextureFormat.RGBA32, false); t.SetPixels32(px); t.Apply();
        File.WriteAllBytes(path, t.EncodeToPNG()); Object.DestroyImmediate(t);
    }
    static Color32 Hex(string h) => new Color32(System.Convert.ToByte(h.Substring(0, 2), 16), System.Convert.ToByte(h.Substring(2, 2), 16), System.Convert.ToByte(h.Substring(4, 2), 16), 255);
    static int Key(Color32 c) => (c.r << 16) | (c.g << 8) | c.b;

    // ================= Pasang =================

    static void Slice(string path, int n, int fw, int fh)
    {
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        if (ti.spriteImportMode == SpriteImportMode.Multiple && ti.spritePixelsPerUnit == Ppu && Frames(path).Length == n) return; // sudah diiris: rujukan tetap
        ti.textureType = TextureImporterType.Sprite; ti.spritePixelsPerUnit = Ppu; ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed; ti.mipmapEnabled = false; ti.alphaIsTransparency = true;
        ti.maxTextureSize = 8192; ti.wrapMode = TextureWrapMode.Clamp; ti.spriteImportMode = SpriteImportMode.Multiple;
        string prefix = Path.GetFileNameWithoutExtension(path);
#pragma warning disable 618
        ti.spritesheet = Enumerable.Range(0, n).Select(i => new SpriteMetaData
        { name = $"{prefix}_{i}", rect = new Rect(i * fw, 0, fw, fh), alignment = (int)SpriteAlignment.Custom, pivot = new Vector2(0.5f, 0f) }).ToArray();
#pragma warning restore 618
        ti.SaveAndReimport();
    }

    static Sprite[] Frames(string path) => AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>()
        .OrderBy(s => int.Parse(s.name.Substring(s.name.LastIndexOf('_') + 1))).ToArray();

    static void Install()
    {
        AssetDatabase.Refresh();
        foreach (var s in Strips) Slice($"{Out}satpam_{s.anim}_{FW}x{FH}_{s.n}frame.png", s.n, FW, FH);
        string wave = Out + "satpam_gelombang_lantai_64x40_4frame.png";
        Slice(wave, 4, 64, 40);

        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Level1_RuinedCity.unity", OpenSceneMode.Single);
        var boss = Object.FindAnyObjectByType<MutantZombieBoss>(FindObjectsInactive.Include);
        var so = new SerializedObject(boss);

        // Kolider: tinggi badan 118 px (pola PasangBossBaru: 0,1 unit di bawah puncak topi), lebar = badan tanpa lengan dan pentungan.
        float hgt = 118f / Ppu - 0.1f; const float wid = 2.2f;
        var body = (BoxCollider2D)so.FindProperty("bodyCollider").objectReferenceValue;
        var touch = (BoxCollider2D)so.FindProperty("contactTrigger").objectReferenceValue;
        body.size = new Vector2(wid, hgt); body.offset = new Vector2(0f, hgt * 0.5f);
        touch.size = new Vector2(wid - 0.2f, hgt - 0.2f); touch.offset = new Vector2(0f, (hgt - 0.2f) * 0.5f);

        // Bola dilempar dari ujung pentungan di frame ayunan mendatar (x 165, y 80 px dari kaki).
        so.FindProperty("mouthOffset").vector2Value = new Vector2(165f - 96f, 80f) / Ppu;

        // Gelombang pecahan lantai: salinan prefab gelombang lama dengan sprite baru.
        string wavePrefab = Prefabs + "Satpam_GelombangLantai.prefab";
        var go = PrefabUtility.LoadPrefabContents(Prefabs + "Satpam_Gelombang.prefab");
        go.name = "Satpam_GelombangLantai";
        var wso = new SerializedObject(go.GetComponent<BossShockwave>());
        var wf = Frames(wave); var wp = wso.FindProperty("frames"); wp.arraySize = wf.Length;
        for (int i = 0; i < wf.Length; i++) wp.GetArrayElementAtIndex(i).objectReferenceValue = wf[i];
        ((SpriteRenderer)wso.FindProperty("sprite").objectReferenceValue).sprite = wf[0];
        wso.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.SaveAsPrefabAsset(go, wavePrefab);
        PrefabUtility.UnloadPrefabContents(go);
        so.FindProperty("shockwavePrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<BossShockwave>(wavePrefab);
        // Serangan khusus memakai debu hantaman di sepanjang jangkauan (akar parasit tidak dipakai lagi).
        so.FindProperty("specialVfxPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<BossVfx>(Prefabs + "Satpam_DebuHantam.prefab");

        // Objek yang dilewati boss: kolam, alas patung, dan semua platform satu arah ruang boss.
        var pass = boss.transform.parent.GetComponentsInChildren<Collider2D>(true)
            .Where(c => c.name == "Padat_kolam air mancur" || c.name == "Padat_alas patung" || c.name.StartsWith("SatuArah_")).ToArray();
        var pp = so.FindProperty("passThrough"); pp.arraySize = pass.Length;
        for (int i = 0; i < pass.Length; i++) pp.GetArrayElementAtIndex(i).objectReferenceValue = pass[i];
        log.AppendLine("dilewati boss: " + string.Join(", ", pass.Select(c => c.name)));

        var defs = new (string name, string sheet, int[] frames, float fps, bool loop, int tell, int hit, int loopEnd)[]
        {
            ("idle", "diam", null, 6f, true, -1, -1, -1),
            ("walk", "jalan", null, 8f, true, -1, -1, -1),
            ("claw", "cakar", null, 10f, false, 3, 4, -1),            // tangan terangkat -> sabetan
            ("lunge", "terjang", null, 12f, false, 2, 3, 6),          // membungkuk -> lari (3-6) -> mengerem (7)
            ("slam", "pukul_tanah", null, 10f, false, 3, 5, -1),      // tangan terangkat -> tinju menghantam lantai
            ("spit", "pentung_ayun", null, 10f, false, 2, 4, -1),     // pentungan ditarik ke belakang -> ayunan melempar bola
            ("special", "pentung_hantam", null, 10f, false, 3, 5, -1),// pentungan di atas kepala -> hantaman ke lantai
            ("roar", "peluit", null, 8f, true, -1, -1, -1),           // awal pertarungan dan pindah fase
            ("stun", "sakit_pusing", new[] { 4, 5, 6, 7 }, 6f, true, -1, -1, -1),
            ("death", "mati", null, 8f, false, -1, -1, -1),
        };
        var sr = (SpriteRenderer)so.FindProperty("sprite").objectReferenceValue;
        var anims = so.FindProperty("animations"); anims.arraySize = defs.Length;
        for (int i = 0; i < defs.Length; i++)
        {
            var d = defs[i];
            var strip = Strips.First(s => s.anim == d.sheet);
            var all = Frames($"{Out}satpam_{d.sheet}_{FW}x{FH}_{strip.n}frame.png");
            var fr = d.frames != null ? d.frames.Select(k => all[k]).ToArray() : all;
            var e = anims.GetArrayElementAtIndex(i);
            e.FindPropertyRelative("name").stringValue = d.name;
            e.FindPropertyRelative("fps").floatValue = d.fps;
            e.FindPropertyRelative("loop").boolValue = d.loop;
            e.FindPropertyRelative("tellFrame").intValue = d.tell;
            e.FindPropertyRelative("hitFrame").intValue = d.hit;
            e.FindPropertyRelative("loopEndFrame").intValue = d.loopEnd;
            var fp = e.FindPropertyRelative("frames"); fp.arraySize = fr.Length;
            for (int k = 0; k < fr.Length; k++) fp.GetArrayElementAtIndex(k).objectReferenceValue = fr[k];
            if (i == 0) sr.sprite = fr[0];
            log.AppendLine($"  {d.name} = {d.sheet} ({fr.Length} frame)");
        }
        so.ApplyModifiedPropertiesWithoutUndo();
        log.AppendLine($"badan {body.size}, sentuh {touch.size}");
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
    }
}
