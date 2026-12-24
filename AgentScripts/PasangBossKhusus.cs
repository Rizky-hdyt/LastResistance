using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Bosses;
using LastResistance.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

// Tiga serangan khusus per boss (24 Desember 2026, permintaan tim: Boss_Satpam_v2, Boss_Jagal_v5, Boss_Lab_v7).
// Sumber: _TinjauMap/BossBaru24Des (hasil ekstrak tiga zip di Assets, tidak diubah) dan _TinjauMap/BossMarah.
//  "sheet"  : sheet dipotong jadi strip per animasi, warna dipetakan ke palet master, frame yang melayang 1-2 px diturunkan
//             ke lantai (kecuali frame terbang Tinju Roket). Strip Satpam lama ikut diwarnai ulang seperti sheet v2:
//             v2 = sheet lama dengan empat warna bisul diganti, dan terjang hanya ada di sheet lama.
//  "aset"   : impor strip, buat prefab efek dan tiga aset data.
//  "satpam" | "jagal" | "lab" : pasang animasi dan komponen serangan khusus di Level 1 | 2 | 3.
// Urutan frame, lama frame, dan letak efek dari PANDUAN.txt tiap paket.
// unity command script run --file AgentScripts/PasangBossKhusus.cs --entry PasangBossKhusus.Run --args '["sheet"]'
public static class PasangBossKhusus
{
    const string Src = "_TinjauMap/BossBaru24Des/", Old = "_TinjauMap/BossMarah/Boss_Marah_";
    const string Art = "Assets/_Project/Art/Bosses/";
    const string OutS = Art + "SatpamMutan/Pentungan/satpam_", OutJ = Art + "SangJagal/V5/jagal_", OutL = Art + "Subject07/V7/lab_";
    const string Prefabs = "Assets/_Project/Prefabs/Bosses/", Data = "Assets/_Project/Data/";
    const float Ppu = 32f;

    class Strip
    {
        public string id, src, path;
        public int w, h, first, n;
        public Vector2 pivot = new Vector2(0.5f, 0f);
        public Dictionary<string, string> map;
        public bool feet;                 // turunkan tiap frame sampai menyentuh lantai
        public int[] fly = new int[0];    // frame yang memang di udara
    }

    static Strip S(string id, string src, int w, int h, int n, Dictionary<string, string> map, string outPrefix, string anim, int first = 0, bool feet = true) =>
        new Strip { id = id, src = src + ".png", path = $"{outPrefix}{anim}_{w}x{h}_{n}frame.png", w = w, h = h, first = first, n = n, map = map, feet = feet };

    static Strip Marah(string anim, string sheet, int row, int n) => S("s_" + anim, Old + sheet, 192, 160, n, SatpamLama, OutS, anim, row * 8);
    static Strip Sat(string anim, string sheet, int w, int h, int n) => S("s_" + anim, Src + "Satpam/Sheet_PNG/Boss_Satpam_v2_" + sheet, w, h, n, Peta, OutS, anim);
    static Strip SatFx(string anim, string sheet, int w, int h, int n) => S("s_" + anim, Src + "Satpam/Efek/Boss_Satpam_v2_Efek_" + sheet, w, h, n, Peta, OutS, "efek_" + anim, 0, false);
    static Strip Jag(string anim, string sheet, int w, int h, int n) => S("j_" + anim, Src + "Jagal/Sheet_PNG/Boss_Jagal_v5_" + sheet, w, h, n, Peta, OutJ, anim);
    static Strip JagFx(string anim, string sheet, int w, int h, int n) => S("j_" + anim, Src + "Jagal/Efek/Boss_Jagal_v5_Efek_" + sheet, w, h, n, Peta, OutJ, "efek_" + anim, 0, false);
    static Strip Lab(string anim, string sheet, int w, int h, int n, int first = 0) => S("l_" + anim, Src + "Lab/Boss_Lab_v7/Sheet_PNG/Boss_Lab_v7_" + sheet, w, h, n, PetaLab, OutL, anim, first);
    static Strip LabFx(string anim, string sheet, int w, int h, int n) => S("l_" + anim, Src + "Lab/Boss_Lab_v7/Efek/Boss_Lab_v7_Efek_" + sheet, w, h, n, PetaKimia, OutL, "efek_" + anim, 0, false);
    static Strip Tengah(Strip s) { s.pivot = new Vector2(0.5f, 0.5f); return s; }

    // Peta warna sheet -> palet master: gabungan peta Satpam pentungan dan Jagal v4, ditambah warna baru ketiga paket.
    static readonly Dictionary<string, string> Peta = new Dictionary<string, string>
    {
        // garis tepi, celana, sepatu
        {"191A19","1B1A20"}, {"210F0E","1B1A20"}, {"282621","2B2A31"}, {"2D2D2A","2B2A31"}, {"26282D","2B2A31"}, {"343431","3C3B43"}, {"34383E","3C3B43"},
        {"464541","3C3B43"}, {"54534E","55545C"}, {"4E545C","55545C"},
        // besi: golok, rantai, borgol, suntikan
        {"706966","55545C"}, {"8A847D","75747B"}, {"B2AEA9","9C9BA0"}, {"E9E5E1","C9C8C8"},
        // kemeja, celemek, debu
        {"E2DCC2","B5AC95"}, {"CCC5AA","B5AC95"}, {"A69D86","8E8574"}, {"928968","8E8574"}, {"827362","75747B"}, {"665C4A","55545C"},
        // seragam biru
        {"282D3C","1F2535"}, {"313A4A","2F3A52"}, {"3A4557","2F3A52"}, {"4E6278","46587A"},
        // darah
        {"462223","3A1A1C"}, {"50211E","5E2A28"}, {"5D2D2E","5E2A28"}, {"6C352E","5E2A28"}, {"7D4742","844038"}, {"8D5246","844038"},
        // kulit
        {"B0C181","A6AE9C"}, {"A1B079","868D5F"}, {"97A375","868D5F"}, {"849064","636B45"}, {"6D7656","636B45"}, {"5F634A","444B32"}, {"C5D684","A6AE9C"},
        {"4C473A","444B32"}, {"3C362E","2C3022"}, {"454226","444B32"}, {"2D2716","2C3022"},
        // kayu, kulit sabuk, tanah
        {"341E18","2C201C"}, {"4E3928","4A3529"}, {"67422C","66392A"}, {"735433","6A4D39"}, {"926A3F","8D5537"}, {"AC8555","B07650"},
        // emas, kilat pukulan
        {"967E48","8A7444"}, {"AB823A","8A7444"}, {"BC963A","B09A63"}, {"DECC88","F2D88A"}, {"EAC658","D99A45"}, {"F7D766","F2D88A"}, {"E0A53A","D99A45"},
        // bisul, mata
        {"8E9646","8A7444"}, {"ACBC48","B09A63"}, {"CFE655","F2D88A"}, {"E8F896","F2D88A"},
        // golok membara, api
        {"922A18","7A3F1C"}, {"D0461E","B0602A"}, {"F08226","D99A45"}, {"FBBE42","F2D88A"}, {"FFF4C4","FFF6DC"},
        // kaca
        {"A8D6CC","C9C8C8"}, {"6CA09A","7F8A78"}, {"3E706C","5D6658"},
        // cairan kimia
        {"F6FFD2","FFF6DC"}, {"AAD63C","868D5F"}, {"70A02C","636B45"}, {"3A541E","444B32"},
    };

    static readonly Dictionary<string, string> PetaLab = Peta;
    // Labu, ledakan, genangan, gelombang: bayangan cairan hijau, bukan cokelat bisul.
    static readonly Dictionary<string, string> PetaKimia = new Dictionary<string, string>(Peta) { ["ACBC48"] = "868D5F" };

    // Sheet Satpam lama: empat warna bisul jingga diganti seperti sheet v2 (sudah dibandingkan piksel per piksel), lalu dipetakan.
    static readonly Dictionary<string, string> SatpamLama = new Dictionary<string, string>(Peta)
    { ["96261C"] = Peta["8E9646"], ["DA421E"] = Peta["ACBC48"], ["FF802C"] = Peta["CFE655"], ["FFD67A"] = Peta["C5D684"] };

    // Bola racun dan cipratan Jagal -> cairan kimia SUBJECT-07.
    static readonly Dictionary<string, string> PetaCairan = new Dictionary<string, string>
    {
        {"1B1A20","1B1A20"}, {"F2D88A","F2D88A"}, {"D99A45","F2D88A"}, {"8A7444","868D5F"}, {"8E8574","868D5F"}, {"A8704F","868D5F"}, {"B07650","868D5F"},
        {"5E4D2A","636B45"}, {"8D5537","636B45"}, {"B0602A","636B45"}, {"636B45","444B32"}, {"7A4A38","444B32"},
    };

    static readonly HashSet<string> Master = new HashSet<string>((
        "1B1A20 2B2A31 3C3B43 55545C 75747B 9C9BA0 C9C8C8 E6E3DA 4B2D25 7A4A38 A8704F CF9B76 EBC39C 2C201C 4A3529 6A4D39 " +
        "3D241C 66392A 8D5537 B07650 2C3022 444B32 636B45 868D5F 1F2535 2F3A52 46587A 6A7FA0 3E443C 5D6658 7F8A78 A6AE9C " +
        "5E4D2A 8A7444 B09A63 3A1A1C 5E2A28 844038 A85F4E 4A3E44 6A5A60 8B7A7E AD9C9C 8E8574 B5AC95 DCD4BE " +
        "7A3F1C B0602A D99A45 F2D88A FFF6DC").Split(' '));

    static readonly Strip[] Strips = AllStrips();

    static Strip[] AllStrips()
    {
        var laso = Jag("laso_kait", "Sheet4_Khusus_Laso_Kait", 384, 160, 15); laso.pivot = new Vector2(0.25f, 0f);
        var roket = Lab("tinju_roket", "Sheet5_Khusus_Tinju_Roket", 256, 160, 15); roket.fly = new[] { 6, 7, 8, 9 };
        return new[]
        {
            Marah("diam", "Sheet1_Idle_Jalan", 0, 6), Marah("jalan", "Sheet1_Idle_Jalan", 1, 8),
            Marah("pentung_hantam", "Sheet2_Pentungan", 0, 8), Marah("pentung_ayun", "Sheet2_Pentungan", 1, 8),
            Marah("cakar", "Sheet3_Cakar_Peluit", 0, 8), Marah("peluit", "Sheet3_Cakar_Peluit", 1, 8),
            Marah("sakit_pusing", "Sheet4_Hurt_Mati", 0, 8), Marah("mati", "Sheet4_Hurt_Mati", 1, 8),
            Marah("terjang", "Sheet5_Terjang_PukulTanah", 0, 8), Marah("pukul_tanah", "Sheet5_Terjang_PukulTanah", 1, 8),
            Sat("home_run_batu", "Sheet5_Khusus_Home_Run_Batu", 224, 208, 15),
            Sat("cakar_tanah", "Sheet6_Khusus_Cakar_Bawah_Tanah", 224, 144, 11),
            Sat("peluit_anjing", "Sheet7_Khusus_Peluit_Anjing", 192, 176, 12),
            Tengah(SatFx("batu", "Batu", 48, 48, 8)), SatFx("pecah", "Pecah", 128, 64, 8), SatFx("gundukan", "Gundukan", 64, 32, 4),
            SatFx("cakar_raksasa", "Cakar_Raksasa", 144, 112, 12), SatFx("anjing", "Anjing", 96, 80, 13),

            Jag("golok_membara", "Sheet3_Khusus_Golok_Membara", 224, 160, 21), laso, Jag("seret_golok", "Sheet5_Khusus_Seret_Golok", 240, 176, 15),
            JagFx("gelombang_api", "Gelombang_Api", 96, 80, 8), JagFx("gelombang_tanah", "Gelombang_Tanah", 112, 48, 8),

            Lab("diam", "Sheet1_Idle_Jalan", 192, 160, 6), Lab("jalan", "Sheet1_Idle_Jalan", 192, 160, 8, 8),
            Lab("hantam", "Sheet2_Hantam_Tusuk", 256, 160, 12), Lab("tusuk", "Sheet2_Hantam_Tusuk", 256, 160, 12, 12),
            Lab("lengan_raksasa", "Sheet3_Khusus_Lengan_Raksasa", 320, 256, 23), Lab("bom_kimia", "Sheet4_Khusus_Bom_Kimia", 256, 160, 15), roket,
            Lab("sakit_pusing", "Sheet6_Kena_Pusing_Mati", 256, 160, 8), Lab("mati", "Sheet6_Kena_Pusing_Mati", 256, 160, 8, 8),
            Tengah(LabFx("labu", "Labu", 48, 48, 8)), LabFx("ledakan", "Ledakan", 144, 112, 8), LabFx("genangan", "Genangan", 96, 32, 8), LabFx("gelombang", "Gelombang", 96, 64, 8),
            Tengah(new Strip { id = "l_cairan", path = OutL + "efek_cairan_28x20_4frame.png", w = 28, h = 20, n = 4 }),
            Tengah(new Strip { id = "l_cipratan", path = OutL + "efek_cipratan_40x28_3frame.png", w = 40, h = 28, n = 3 }),
        };
    }

    static StringBuilder log;

    public static string Run(string mode)
    {
        log = new StringBuilder();
        switch (mode)
        {
            case "sheet": Sheets(); break;
            case "aset": Assets(); break;
            case "satpam": Satpam(); break;
            case "jagal": Jagal(); break;
            case "lab": Subject07(); break;
            default: return "mode: sheet | aset | satpam | jagal | lab";
        }
        return log.ToString();
    }

    // ================= Sheet =================

    static void Sheets()
    {
        foreach (var dir in Strips.Select(s => Path.GetDirectoryName(s.path)).Distinct()) Directory.CreateDirectory(dir);
        var outside = SatpamLama.Values.Concat(PetaKimia.Values).Concat(PetaCairan.Values).Where(v => !Master.Contains(v)).Distinct().ToArray();
        log.AppendLine("tujuan peta di luar palet master: " + (outside.Length == 0 ? "tidak ada" : string.Join(" ", outside)));
        var unknown = new Dictionary<int, int>();
        foreach (var s in Strips.Where(s => s.src != null))
        {
            var map = s.map.ToDictionary(k => Key(Hex(k.Key)), k => Hex(k.Value));
            var t = Load(s.src);
            var px = t.GetPixels32(); int w = t.width, h = t.height, cols = w / s.w;
            var o = new Color32[s.w * s.n * s.h];
            var notes = new List<string>();
            for (int f = 0; f < s.n; f++)
            {
                int q = s.first + f, x0 = q % cols * s.w, y0 = h - (q / cols + 1) * s.h, drop = 0, count = 0;
                bool Solid(int y) { for (int x = 0; x < s.w; x++) if (px[(y0 + y) * w + x0 + x].a >= 128) return true; return false; }
                while (drop < s.h && !Solid(drop)) drop++;
                if (drop == s.h) { notes.Add($"{f + 1}: KOSONG"); continue; }
                if (!s.feet || s.fly.Contains(f)) drop = 0;
                if (drop > 0) notes.Add($"{f + 1}:-{drop}px");
                for (int y = drop; y < s.h; y++)
                    for (int x = 0; x < s.w; x++)
                    {
                        var c = px[(y0 + y) * w + x0 + x];
                        if (c.a < 128) continue;
                        if (map.TryGetValue(Key(c), out var m)) c = m;
                        else unknown[Key(c)] = unknown.TryGetValue(Key(c), out var v) ? v + 1 : 1;
                        c.a = 255; count++;
                        o[(y - drop) * s.w * s.n + f * s.w + x] = c;
                    }
            }
            Save(o, s.w * s.n, s.h, s.path);
            log.AppendLine($"{Path.GetFileName(s.path)}" + (notes.Count > 0 ? ": " + string.Join(" ", notes) : ""));
            Object.DestroyImmediate(t);
        }
        Recolor("bola_racun_0", 4, "l_cairan");
        Recolor("cipratan_0", 3, "l_cipratan");
        log.AppendLine("warna tanpa peta: " + (unknown.Count == 0 ? "tidak ada" : string.Join(" ", unknown.Select(k => k.Key.ToString("X6") + "x" + k.Value))));
        AssetDatabase.Refresh();
    }

    // Efek Jagal yang sudah ada (satu berkas per frame) -> strip berwarna cairan kimia.
    static void Recolor(string file, int n, string id)
    {
        var s = Strips.First(x => x.id == id);
        var map = PetaCairan.ToDictionary(k => Key(Hex(k.Key)), k => Hex(k.Value));
        var o = new Color32[s.w * n * s.h];
        for (int f = 0; f < n; f++)
        {
            var t = Load($"{Art}SangJagal/Efek/{file}{f}.png"); var px = t.GetPixels32();
            if (t.width != s.w || t.height != s.h) throw new System.Exception($"{file}{f}: {t.width}x{t.height}");
            for (int i = 0; i < px.Length; i++)
                if (px[i].a >= 128) o[i / s.w * s.w * n + f * s.w + i % s.w] = map[Key(px[i])];
            Object.DestroyImmediate(t);
        }
        Save(o, s.w * n, s.h, s.path);
        log.AppendLine(Path.GetFileName(s.path));
    }

    static Texture2D Load(string p) { var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); t.LoadImage(File.ReadAllBytes(p)); return t; }
    static void Save(Color32[] px, int w, int h, string path)
    {
        var t = new Texture2D(w, h, TextureFormat.RGBA32, false); t.SetPixels32(px); t.Apply();
        File.WriteAllBytes(path, t.EncodeToPNG()); Object.DestroyImmediate(t);
    }
    static Color32 Hex(string h) => new Color32(System.Convert.ToByte(h.Substring(0, 2), 16), System.Convert.ToByte(h.Substring(2, 2), 16), System.Convert.ToByte(h.Substring(4, 2), 16), 255);
    static int Key(Color32 c) => (c.r << 16) | (c.g << 8) | c.b;

    // ================= Impor =================

    static void Slice(Strip s)
    {
        var ti = (TextureImporter)AssetImporter.GetAtPath(s.path);
        if (ti.spriteImportMode == SpriteImportMode.Multiple && ti.spritePixelsPerUnit == Ppu && Frames(s.id).Length == s.n) return; // sudah diiris: rujukan tetap
        ti.textureType = TextureImporterType.Sprite; ti.spritePixelsPerUnit = Ppu; ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed; ti.mipmapEnabled = false; ti.alphaIsTransparency = true;
        ti.maxTextureSize = 8192; ti.wrapMode = TextureWrapMode.Clamp; ti.spriteImportMode = SpriteImportMode.Multiple;
        string prefix = Path.GetFileNameWithoutExtension(s.path);
#pragma warning disable 618
        ti.spritesheet = Enumerable.Range(0, s.n).Select(i => new SpriteMetaData
        { name = $"{prefix}_{i}", rect = new Rect(i * s.w, 0, s.w, s.h), alignment = (int)SpriteAlignment.Custom, pivot = s.pivot }).ToArray();
#pragma warning restore 618
        ti.SaveAndReimport();
    }

    static Sprite[] Frames(string id) => AssetDatabase.LoadAllAssetsAtPath(Strips.First(s => s.id == id).path).OfType<Sprite>()
        .OrderBy(s => int.Parse(s.name.Substring(s.name.LastIndexOf('_') + 1))).ToArray();

    static Sprite[] Frames(string id, params int[] frames) { var all = Frames(id); return frames.Select(f => all[f - 1]).ToArray(); }

    // ================= Prefab dan aset data =================

    static void Assets()
    {
        AssetDatabase.Refresh();
        foreach (var s in Strips) Slice(s);

        Spore("Satpam_Batu", "Satpam_BolaParasit", Frames("s_batu"), 45f, 0.6f, null, false, SfxId.DebrisCrash);
        Hazard("Satpam_BatuPecah", Frames("s_pecah"), new float[] { 60, 70, 80, 90, 100, 110, 110, 90 }, -1, -1, 0, 2, new Vector2(3f, 1.5f), 25);
        Hazard("Satpam_Gundukan", Frames("s_gundukan"), new float[] { 70, 70, 70, 70 }, 0, 3, 0, -1, Vector2.zero, 13);
        // Retak 1-2 diulang dua kali sebagai tanda, keluar 3-4, melukai 5-6, mencengkeram, turun.
        Hazard("Satpam_CakarRaksasa", Frames("s_cakar_raksasa", 1, 2, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12),
            new float[] { 100, 100, 100, 100, 70, 55, 110, 60, 60, 90, 90, 90, 100, 130 }, -1, -1, 6, 7, new Vector2(2.2f, 3.3f), 13);
        Dog();

        Wave("Jagal_GelombangApi", Frames("j_gelombang_api"), 60f, 1.5f);
        Wave("Jagal_GelombangTanah", Frames("j_gelombang_tanah"), 55f, 1.6f);

        Wave("Subject07_GelombangKimia", Frames("l_gelombang"), 60f, 1.6f);
        Spore("Subject07_Labu", "Satpam_BolaParasit", Frames("l_labu"), 55f, 0.5f, null, false, SfxId.GrenadeExplode);
        Hazard("Subject07_Ledakan", Frames("l_ledakan"), new float[] { 70, 60, 70, 80, 90, 100, 110, 120 }, -1, -1, 1, 3, new Vector2(3f, 2.2f), 25);
        Hazard("Subject07_GenanganKimia", Frames("l_genangan"), Enumerable.Repeat(130f, 8).ToArray(), 2, 5, 1, 5, new Vector2(2.6f, 0.5f), 13);
        Copy("Subject07_Cipratan", "Jagal_Cipratan", go =>
        {
            var v = new SerializedObject(go.GetComponent<BossVfx>());
            SetArray(v.FindProperty("frames"), Frames("l_cipratan"));
            ((SpriteRenderer)v.FindProperty("sprite").objectReferenceValue).sprite = Frames("l_cipratan")[0];
            v.ApplyModifiedPropertiesWithoutUndo();
        });
        Spore("Subject07_CairanKimia", "Jagal_BolaRacun", Frames("l_cairan"), 83f, 0.45f, Prefab<BossVfx>("Subject07_Cipratan"), true, SfxId.GrenadeExplode);

        DataAsset<SatpamSpecialData>("Boss_Khusus_Satpam");
        DataAsset<JagalSpecialData>("Boss_Khusus_Jagal");
        DataAsset<LabSpecialData>("Boss_Khusus_Subject07");
        foreach (var n in new[] { "Boss_MutantZombie", "Boss_SangJagal", "Boss_Subject07" }) // angka serangan khusus lama ikut hilang
            EditorUtility.SetDirty(AssetDatabase.LoadAssetAtPath<ScriptableObject>(Data + n + ".asset"));
        AssetDatabase.SaveAssets();
    }

    static T Prefab<T>(string name) where T : Component => AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + name + ".prefab").GetComponent<T>();

    static void DataAsset<T>(string name) where T : ScriptableObject
    {
        string path = Data + name + ".asset";
        if (AssetDatabase.LoadAssetAtPath<T>(path) != null) return; // angka yang sudah diatur tim tidak ditimpa
        AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<T>(), path);
        log.AppendLine("data " + name);
    }

    static void Copy(string name, string from, System.Action<GameObject> edit)
    {
        var go = PrefabUtility.LoadPrefabContents(Prefabs + from + ".prefab");
        go.name = name;
        edit(go);
        PrefabUtility.SaveAsPrefabAsset(go, Prefabs + name + ".prefab");
        PrefabUtility.UnloadPrefabContents(go);
        log.AppendLine("prefab " + name);
    }

    static void Spore(string name, string from, Sprite[] f, float ms, float radius, BossVfx impact, bool faceFlight, SfxId sfx) => Copy(name, from, go =>
    {
        var so = new SerializedObject(go.GetComponent<BossSpore>());
        SetArray(so.FindProperty("flyFrames"), f);
        so.FindProperty("fps").floatValue = 1000f / ms;
        so.FindProperty("hitRadius").floatValue = radius;
        so.FindProperty("impactPrefab").objectReferenceValue = impact;
        so.FindProperty("puddlePrefab").objectReferenceValue = null;
        so.FindProperty("faceFlight").boolValue = faceFlight;
        so.FindProperty("burstSfx").intValue = (int)sfx;
        ((SpriteRenderer)so.FindProperty("sprite").objectReferenceValue).sprite = f[0];
        so.ApplyModifiedPropertiesWithoutUndo();
    });

    // Frame 1-2 muncul, 3-6 berjalan (diulang), 7-8 hilang.
    static void Wave(string name, Sprite[] f, float ms, float width) => Copy(name, "Satpam_GelombangLantai", go =>
    {
        var so = new SerializedObject(go.GetComponent<BossShockwave>());
        SetArray(so.FindProperty("frames"), f);
        so.FindProperty("fps").floatValue = 1000f / ms;
        so.FindProperty("loopFrom").intValue = 2; so.FindProperty("loopTo").intValue = 5;
        ((SpriteRenderer)so.FindProperty("sprite").objectReferenceValue).sprite = f[0];
        so.ApplyModifiedPropertiesWithoutUndo();
        go.GetComponent<BoxCollider2D>().size = new Vector2(width, 1f);
    });

    static GameObject NewSprite(string name, Sprite first, int order, out SpriteRenderer sr)
    {
        var like = Prefab<BossVfx>("Satpam_DebuHantam").GetComponentInChildren<SpriteRenderer>();
        var go = new GameObject(name);
        var child = new GameObject("Sprite");
        child.transform.SetParent(go.transform, false);
        sr = child.AddComponent<SpriteRenderer>();
        sr.sharedMaterial = like.sharedMaterial; sr.sortingLayerID = like.sortingLayerID; sr.sortingOrder = order; sr.sprite = first;
        return go;
    }

    static void SavePrefab(GameObject go)
    {
        PrefabUtility.SaveAsPrefabAsset(go, Prefabs + go.name + ".prefab");
        log.AppendLine("prefab " + go.name);
        Object.DestroyImmediate(go);
    }

    // hitSize = area yang melukai, berdiri di lantai (titik tengahnya setengah tinggi area).
    static void Hazard(string name, Sprite[] f, float[] ms, int loopFrom, int loopTo, int hitFrom, int hitTo, Vector2 hitSize, int order)
    {
        if (f.Length != ms.Length) throw new System.Exception(name + ": jumlah frame dan lama tidak sama");
        var go = NewSprite(name, f[0], order, out var sr);
        var so = new SerializedObject(go.AddComponent<BossHazard>());
        so.FindProperty("sprite").objectReferenceValue = sr;
        SetArray(so.FindProperty("frames"), f);
        SetFloats(so.FindProperty("frameMs"), ms);
        so.FindProperty("loopFrom").intValue = loopFrom; so.FindProperty("loopTo").intValue = loopTo;
        so.FindProperty("hitFrom").intValue = hitFrom; so.FindProperty("hitTo").intValue = hitTo;
        so.FindProperty("hitSize").vector2Value = hitSize; so.FindProperty("hitCenter").vector2Value = new Vector2(0f, hitSize.y * 0.5f);
        so.ApplyModifiedPropertiesWithoutUndo();
        SavePrefab(go);
    }

    static void Dog()
    {
        var f = Frames("s_anjing");
        var go = NewSprite("Satpam_AnjingPenjaga", f[0], 13, out var sr);
        var so = new SerializedObject(go.AddComponent<BossDog>());
        so.FindProperty("sprite").objectReferenceValue = sr;
        SetArray(so.FindProperty("runFrames"), f.Take(6).ToArray());
        SetArray(so.FindProperty("leapFrames"), f.Skip(6).Take(4).ToArray());
        SetArray(so.FindProperty("biteFrames"), f.Skip(10).ToArray());
        so.ApplyModifiedPropertiesWithoutUndo();
        SavePrefab(go);
    }

    static void SetArray(SerializedProperty p, Object[] v) { p.arraySize = v.Length; for (int i = 0; i < v.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = v[i]; }
    static void SetFloats(SerializedProperty p, float[] v) { p.arraySize = v.Length; for (int i = 0; i < v.Length; i++) p.GetArrayElementAtIndex(i).floatValue = v[i]; }
    static void SetInts(SerializedProperty p, int[] v) { p.arraySize = v?.Length ?? 0; for (int i = 0; i < p.arraySize; i++) p.GetArrayElementAtIndex(i).intValue = v[i]; }

    // ================= Animasi =================

    class Anim
    {
        public string name;
        public (string strip, int frame, float ms)[] fr;
        public bool loop;
        public int tell = -1, tellLoop = -1, hit = -1, loopEnd = -1;
        public int[] marks;
    }

    // Potongan animasi: strip, frame pertama (dihitung dari 1 seperti di PANDUAN.txt), lama tiap frame dalam milidetik.
    static (string, int, float)[] F(string strip, int first, params float[] ms) => ms.Select((m, i) => (strip, first + i, m)).ToArray();
    static float[] Same(int n, float ms) => Enumerable.Repeat(ms, n).ToArray();
    static (string, int, float)[] Join(params (string, int, float)[][] parts) => parts.SelectMany(p => p).ToArray();

    static void Write(SerializedProperty e, Anim a)
    {
        e.FindPropertyRelative("name").stringValue = a.name;
        e.FindPropertyRelative("fps").floatValue = 1000f / a.fr.Average(f => f.ms);
        e.FindPropertyRelative("loop").boolValue = a.loop;
        e.FindPropertyRelative("tellFrame").intValue = a.tell;
        SetFloats(e.FindPropertyRelative("frameMs"), a.fr.Select(f => f.ms).ToArray());
        SetArray(e.FindPropertyRelative("frames"), a.fr.Select(f => (Object)Frames(f.strip)[f.frame - 1]).ToArray());
        SetInts(e.FindPropertyRelative("marks"), a.marks);
        log.AppendLine($"  {a.name}: {a.fr.Length} frame, {a.fr.Sum(f => f.ms)} ms, tanda {a.tell}" + (a.marks != null ? ", kejadian " + string.Join(" ", a.marks) : ""));
    }

    static void WriteAll(SerializedObject boss, Anim[] list)
    {
        var anims = boss.FindProperty("animations"); anims.arraySize = list.Length;
        for (int i = 0; i < list.Length; i++)
        {
            var e = anims.GetArrayElementAtIndex(i);
            Write(e, list[i]);
            e.FindPropertyRelative("hitFrame").intValue = list[i].hit;
            e.FindPropertyRelative("loopEndFrame").intValue = list[i].loopEnd;
        }
        ((SpriteRenderer)boss.FindProperty("sprite").objectReferenceValue).sprite = Frames(list[0].fr[0].strip)[0];
    }

    // Komponen serangan khusus di objek boss; komponen lama jenis lain dibuang supaya skrip bisa dijalankan ulang.
    static SerializedObject Specials<T>(MonoBehaviour boss, string data, string hitVfx) where T : BossSpecials
    {
        foreach (var o in boss.GetComponents<BossSpecials>()) if (!(o is T)) Object.DestroyImmediate(o);
        var s = boss.GetComponent<T>(); if (s == null) s = boss.gameObject.AddComponent<T>();
        var so = new SerializedObject(s);
        so.FindProperty("data").objectReferenceValue = AssetDatabase.LoadAssetAtPath<ScriptableObject>(Data + data + ".asset");
        so.FindProperty("hitVfx").objectReferenceValue = Prefab<BossVfx>(hitVfx);
        return so;
    }

    static void Link<T>(SerializedObject so, string field, string prefab) where T : Component => so.FindProperty(field).objectReferenceValue = Prefab<T>(prefab);

    static void Colliders(SerializedObject boss, float width)
    {
        const float hgt = 118f / Ppu - 0.1f; // 0,1 unit di bawah puncak kepala
        var body = (BoxCollider2D)boss.FindProperty("bodyCollider").objectReferenceValue;
        var touch = (BoxCollider2D)boss.FindProperty("contactTrigger").objectReferenceValue;
        body.size = new Vector2(width, hgt); body.offset = new Vector2(0f, hgt * 0.5f);
        touch.size = new Vector2(width - 0.2f, hgt - 0.2f); touch.offset = new Vector2(0f, (hgt - 0.2f) * 0.5f);
        log.AppendLine($"badan {body.size}, sentuh {touch.size}");
    }

    static void SaveScene(UnityEngine.SceneManagement.Scene scene)
    {
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
    }

    // ================= Level 1: Satpam Mutan =================

    static void Satpam()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Level1_RuinedCity.unity", OpenSceneMode.Single);
        var boss = Object.FindAnyObjectByType<MutantZombieBoss>(FindObjectsInactive.Include);
        var so = new SerializedObject(boss);
        WriteAll(so, new[]
        {
            new Anim { name = "idle", fr = F("s_diam", 1, Same(6, 150)), loop = true },
            new Anim { name = "walk", fr = F("s_jalan", 1, Same(8, 120)), loop = true },
            new Anim { name = "claw", fr = F("s_cakar", 1, 110, 110, 110, 260, 60, 90, 150, 130), tell = 3, hit = 4 },
            new Anim { name = "lunge", fr = F("s_terjang", 1, Same(8, 83)), tell = 2, hit = 3, loopEnd = 6 }, // membungkuk -> lari -> mengerem
            new Anim { name = "slam", fr = F("s_pentung_hantam", 1, 120, 110, 110, 260, 60, 110, 190, 130), tell = 3, hit = 5 }, // pentungan di atas kepala -> lantai
            new Anim { name = "spit", fr = F("s_pentung_ayun", 1, 110, 110, 230, 60, 70, 130, 110, 110), tell = 2, hit = 4 }, // ayunan melempar bola
            new Anim { name = "roar", fr = F("s_peluit", 1, 120, 130, 240, 110, 110, 110, 110, 130), loop = true }, // awal pertarungan, pindah fase
            new Anim { name = "stun", fr = F("s_sakit_pusing", 5, Same(4, 160)), loop = true },
            new Anim { name = "death", fr = F("s_mati", 1, 110, 130, 120, 200, 160, 80, 140, 140) },
            new Anim { name = "home_run", fr = F("s_home_run_batu", 1, 110, 120, 150, 110, 120, 130, 110, 230, 70, 110, 60, 100, 120, 110, 100), tell = 7, marks = new[] { 9, 10 } },
            new Anim { name = "cakar_tanah", fr = F("s_cakar_tanah", 1, 110, 120, 110, 320, 50, 90, 130, 120, 110, 130, 120), tell = 3, marks = new[] { 5, 6, 7, 8 } },
            new Anim { name = "peluit_anjing", fr = Join(F("s_peluit_anjing", 1, 110, 150, 110, 250), F("s_peluit_anjing", 5, Same(4, 90)), F("s_peluit_anjing", 5, Same(4, 90)), F("s_peluit_anjing", 9, 60, 70, 340, 130)), tell = 3, marks = new[] { 13 } },
        });
        so.ApplyModifiedPropertiesWithoutUndo();

        var sp = Specials<SatpamSpecials>(boss, "Boss_Khusus_Satpam", "Satpam_PercikanCakar");
        Link<BossSpore>(sp, "rockPrefab", "Satpam_Batu");
        Link<BossHazard>(sp, "rockBurstPrefab", "Satpam_BatuPecah");
        Link<BossHazard>(sp, "moundPrefab", "Satpam_Gundukan");
        Link<BossHazard>(sp, "giantClawPrefab", "Satpam_CakarRaksasa");
        Link<BossDog>(sp, "dogPrefab", "Satpam_AnjingPenjaga");
        sp.ApplyModifiedPropertiesWithoutUndo();
        SaveScene(scene);
    }

    // ================= Level 2: Sang Jagal =================

    static void Jagal()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Level2_Factory.unity", OpenSceneMode.Single);
        var boss = Object.FindAnyObjectByType<SangJagalBoss>(FindObjectsInactive.Include);
        var so = new SerializedObject(boss);
        var baru = new[]
        {
            new Anim { name = "golok_membara", fr = F("j_golok_membara", 1, 110, 120, 80, 90, 80, 90, 130, 100, 170, 170, 60, 60, 110, 80, 150, 60, 80, 130, 150, 110, 100), tell = 9, tellLoop = 8, marks = new[] { 10, 12, 15, 16, 17 } },
            new Anim { name = "laso_kait", fr = Join(F("j_laso_kait", 1, 110, 120), F("j_laso_kait", 3, Same(4, 60)), F("j_laso_kait", 3, Same(4, 60)), F("j_laso_kait", 3, Same(4, 60)), F("j_laso_kait", 7, 150, 55, 90, 230, 75, 75, 80, 120, 100)), tell = 14, marks = new[] { 15, 16, 18 } },
            new Anim { name = "seret_golok", fr = F("j_seret_golok", 1, 110, 120, 110, 260, 75, 75, 75, 75, 90, 50, 60, 110, 140, 120, 100), tell = 3, marks = new[] { 4, 7, 9, 10, 11 } },
        };
        // Animasi lain (sheet v5 sama piksel dengan v4 yang terpasang) tidak disentuh; Lompat Tebas dihapus.
        var anims = so.FindProperty("animations");
        for (int i = anims.arraySize - 1; i >= 0; i--)
        {
            string n = anims.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue;
            if (n == "lompat_tebas" || baru.Any(b => b.name == n)) anims.DeleteArrayElementAtIndex(i);
        }
        foreach (var a in baru)
        {
            anims.arraySize++;
            var e = anims.GetArrayElementAtIndex(anims.arraySize - 1);
            Write(e, a);
            e.FindPropertyRelative("tellLoopFrom").intValue = a.tellLoop;
            e.FindPropertyRelative("hitFrames").arraySize = 0;
            e.FindPropertyRelative("hitBands").arraySize = 0;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
        log.AppendLine("animasi: " + string.Join(", ", Enumerable.Range(0, anims.arraySize).Select(i => anims.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue)));

        var sp = Specials<JagalSpecials>(boss, "Boss_Khusus_Jagal", "Jagal_Cipratan");
        Link<BossShockwave>(sp, "fireWavePrefab", "Jagal_GelombangApi");
        Link<BossShockwave>(sp, "groundWavePrefab", "Jagal_GelombangTanah");
        sp.ApplyModifiedPropertiesWithoutUndo();
        SaveScene(scene);
    }

    // ================= Level 3: SUBJECT-07 =================

    static void Subject07()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Level3_ContaminatedZone.unity", OpenSceneMode.Single);
        var boss = Object.FindAnyObjectByType<MutantZombieBoss>(FindObjectsInactive.Include);
        var so = new SerializedObject(boss);
        WriteAll(so, new[]
        {
            new Anim { name = "idle", fr = F("l_diam", 1, Same(6, 150)), loop = true },
            new Anim { name = "walk", fr = F("l_jalan", 1, Same(8, 130)), loop = true },
            new Anim { name = "claw", fr = F("l_tusuk", 1, 110, 90, 100, 240, 60, 50, 80, 130, 150, 110, 110, 100), tell = 3, hit = 5 }, // tusukan suntikan
            // Paket tidak punya sheet lari: badan merunduk (tanda) -> langkah jalan dipercepat -> terhuyung menabrak dinding.
            new Anim { name = "lunge", fr = Join(F("l_tinju_roket", 2, 110), F("l_tinju_roket", 14, 300), F("l_jalan", 1, Same(8, 50)), F("l_sakit_pusing", 2, 90, 90)), tell = 1, hit = 2, loopEnd = 9 },
            new Anim { name = "slam", fr = F("l_hantam", 1, 110, 90, 90, 80, 250, 60, 50, 110, 140, 120, 110, 100), tell = 4, hit = 7 },
            // Suntikan diangkat dan diputar (tanda) -> ditusukkan ke depan, cairannya menyembur.
            new Anim { name = "spit", fr = Join(F("l_lengan_raksasa", 1, 110, 90, 240), F("l_tusuk", 6, 50, 80, 130, 150, 110, 110, 100)), tell = 2, hit = 4 },
            new Anim { name = "roar", fr = F("l_lengan_raksasa", 3, 110, 170, 90, 120, 140, 120) }, // menyuntik diri: awal pertarungan, pindah fase
            new Anim { name = "stun", fr = F("l_sakit_pusing", 5, Same(4, 160)), loop = true },
            new Anim { name = "death", fr = F("l_mati", 1, 110, 130, 120, 200, 160, 80, 140, 140) },
            new Anim { name = "lengan_raksasa", fr = F("l_lengan_raksasa", 1, 110, 90, 110, 170, 90, 120, 140, 120, 110, 90, 280, 100, 80, 250, 60, 45, 60, 100, 130, 140, 120, 110, 100), tell = 13, marks = new[] { 15, 16, 18 } },
            new Anim { name = "bom_kimia", fr = F("l_bom_kimia", 1, 110, 120, 120, 110, 120, 120, 140, 90, 230, 60, 60, 90, 120, 110, 100), tell = 8, marks = new[] { 10 } },
            new Anim { name = "tinju_roket", fr = Join(F("l_tinju_roket", 1, 110, 100, 110, 110), F("l_tinju_roket", 3, 110, 110, 130, 60, 55, 55, 55, 55, 60, 70, 130, 120, 100)), tell = 5, marks = new[] { 8, 11, 13 } },
        });
        Colliders(so, 2f);
        so.FindProperty("mouthOffset").vector2Value = new Vector2(108f, 67f) / Ppu; // ujung jarum di frame tusukan terjauh
        Link<BossShockwave>(so, "shockwavePrefab", "Subject07_GelombangKimia");
        Link<BossSpore>(so, "sporePrefab", "Subject07_CairanKimia");
        Link<BossVfx>(so, "acidSplashPrefab", "Subject07_Cipratan");
        so.FindProperty("clawVfxPrefab").objectReferenceValue = null; // tusukan tidak memakai cambuk

        // Boss 118 px lebih tinggi dari lift samping: lift dan platform satu arah tidak menahannya, sama seperti di ruang boss Level 1.
        var pass = boss.transform.parent.GetComponentsInChildren<Collider2D>(true).Where(c => c.usedByEffector).ToArray();
        SetArray(so.FindProperty("passThrough"), pass);
        log.AppendLine("dilewati boss: " + string.Join(", ", pass.Select(c => c.name)));
        so.ApplyModifiedPropertiesWithoutUndo();

        var sp = Specials<LabSpecials>(boss, "Boss_Khusus_Subject07", "Subject07_Cipratan");
        Link<BossShockwave>(sp, "wavePrefab", "Subject07_GelombangKimia");
        Link<BossSpore>(sp, "flaskPrefab", "Subject07_Labu");
        Link<BossHazard>(sp, "blastPrefab", "Subject07_Ledakan");
        Link<BossHazard>(sp, "poolPrefab", "Subject07_GenanganKimia");
        sp.ApplyModifiedPropertiesWithoutUndo();
        SaveScene(scene);
    }
}
