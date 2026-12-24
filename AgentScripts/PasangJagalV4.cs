using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Bosses;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

// DIGANTIKAN 24 Desember 2026 untuk serangan khusus: AgentScripts/PasangBossKhusus.cs mode "jagal". Strip di SangJagal/V4 masih dipakai,
// tetapi mode "pasang" di sini mengisi field serangan khusus lama yang sudah dihapus. Jangan dijalankan lagi.
// Boss Level 2 Sang Jagal v4, zombie tukang jagal (23 Desember 2026, permintaan tim: ganti penuh, tinggi 118 px).
// Sumber: _TinjauMap/BossJagalV4 (hasil ekstrak Assets/Boss_Jagal_v4_Lengkap.zip, tidak diubah).
//  "sheet"  : baris sheet dipotong jadi strip per animasi, warna dipetakan ke palet master, frame yang melayang 1 px
//             diturunkan ke lantai. Frame di udara (lompat hentak, lompat tebas) juga diturunkan dan debu lantainya dibuang,
//             karena naik turunnya dilakukan SangJagalBoss supaya kolider ikut badan. Rantai di frame lempar terjauh
//             dipendekkan sesuai jangkauan 3 tile. Hasil ditulis ke Art/Bosses/SangJagal/V4.
//  "pasang" : impor strip, buat prefab gelombang batu dan semburan tanah, pasang animasi dan kolider di Level2_Factory.
// PasangBossBaru "level2" memasang sprite lama; jangan dijalankan lagi untuk Level 2.
// unity command script run --file AgentScripts/PasangJagalV4.cs --entry PasangJagalV4.Run --args '["sheet"]'
public static class PasangJagalV4
{
    const string Src = "_TinjauMap/BossJagalV4/";
    const string Out = "Assets/_Project/Art/Bosses/SangJagal/V4/";
    const string Prefabs = "Assets/_Project/Prefabs/Bosses/";
    const float Ppu = 32f;
    const int BodyPx = 118;

    class Strip
    {
        public string file, anim;
        public int cw, ch, first, n;      // sel sumber, frame pertama (0 = kiri atas), jumlah frame
        public int fw, fh;                // sel hasil
        public float pivotX = 0.5f;       // pivot sel hasil
        public int[] air = new int[0];    // frame di udara: diturunkan ke lantai, debu lantai dibuang
        public string Path => $"{Out}jagal_{anim}_{fw}x{fh}_{n}frame.png";
    }

    static Strip S(string file, string anim, int first, int n, params int[] air) =>
        new Strip { file = "Boss_Jagal_v4_" + file + ".png", anim = anim, cw = 192, ch = 160, first = first, n = n, fw = 192, fh = 160, air = air };

    static readonly Strip[] Strips =
    {
        S("Sheet1_Idle_Jalan", "diam", 0, 6),
        S("Sheet1_Idle_Jalan", "jalan", 8, 8),
        S("Sheet2_Tebasan", "tebas_atas", 0, 12),
        S("Sheet2_Tebasan", "tebas_samping", 12, 12),
        S("Sheet3_Terjang_Hentak", "terjang", 0, 8),
        S("Sheet3_Terjang_Hentak", "lompat_hentak", 8, 8, 3, 4),
        S("Sheet5_Hurt_Mati", "sakit_pusing", 0, 8),
        S("Sheet5_Hurt_Mati", "mati", 8, 8),
        // Lempar kait: pivot sumber x 96 dari 384; sisi kanan yang kosong setelah rantai dipendekkan dibuang.
        new Strip { file = "Boss_Jagal_v4_Sheet4_Lempar_Kait.png", anim = "lempar_kait", cw = 384, ch = 160, first = 0, n = 8, fw = 256, fh = 160, pivotX = 96f / 256f },
        new Strip { file = "Boss_Jagal_v4_Sheet6_Lompat_Tebas.png", anim = "lompat_tebas", cw = 256, ch = 256, first = 0, n = 16, fw = 256, fh = 192, air = new[] { 4, 5, 6, 7, 8, 9 } },
        new Strip { file = "Boss_Rapi_Efek_Tanah.png", anim = "gelombang_batu", cw = 64, ch = 64, first = 0, n = 8, fw = 64, fh = 64 },
        new Strip { file = "Boss_Rapi_Efek_Tanah.png", anim = "semburan_tanah", cw = 64, ch = 64, first = 8, n = 8, fw = 64, fh = 64 },
    };

    // Peta warna sheet -> palet master. Warna yang sama dengan sheet Satpam pentungan memakai peta yang sama (PasangSatpamPentungan).
    static readonly Dictionary<string, string> Map = new Dictionary<string, string>
    {
        // garis tepi, celana, sepatu
        {"191A19","1B1A20"}, {"210F0E","1B1A20"}, {"282621","2B2A31"}, {"2D2D2A","2B2A31"}, {"343431","3C3B43"}, {"464541","3C3B43"}, {"54534E","55545C"},
        // golok, rantai
        {"706966","55545C"}, {"8A847D","75747B"}, {"B2AEA9","9C9BA0"}, {"E9E5E1","C9C8C8"},
        // celemek
        {"CCC5AA","B5AC95"}, {"A69D86","8E8574"}, {"928968","8E8574"}, {"827362","75747B"}, {"665C4A","55545C"},
        // baju dan darah
        {"462223","3A1A1C"}, {"50211E","5E2A28"}, {"5D2D2E","5E2A28"}, {"6C352E","5E2A28"}, {"7D4742","844038"}, {"8D5246","844038"},
        // kulit
        {"B0C181","A6AE9C"}, {"A1B079","868D5F"}, {"97A375","868D5F"}, {"849064","636B45"}, {"6D7656","636B45"}, {"C5D684","A6AE9C"},
        {"4C473A","444B32"}, {"3C362E","2C3022"}, {"454226","444B32"}, {"2D2716","2C3022"},
        // kulit sabuk, gagang, tanah
        {"341E18","2C201C"}, {"4E3928","4A3529"}, {"67422C","66392A"}, {"735433","6A4D39"}, {"926A3F","8D5537"},
        // bisul, mata, percikan (hijau neon -> kuning palet, sama dengan bisul Satpam)
        {"ACBC48","B09A63"}, {"CFE655","F2D88A"}, {"F7D766","F2D88A"}, {"E0A53A","D99A45"},
        // debu
        {"E2DCC2","DCD4BE"},
    };

    static readonly HashSet<string> Master = new HashSet<string>((
        "1B1A20 2B2A31 3C3B43 55545C 75747B 9C9BA0 C9C8C8 E6E3DA 4B2D25 7A4A38 A8704F CF9B76 EBC39C 2C201C 4A3529 6A4D39 " +
        "3D241C 66392A 8D5537 B07650 2C3022 444B32 636B45 868D5F 1F2535 2F3A52 46587A 6A7FA0 3E443C 5D6658 7F8A78 A6AE9C " +
        "5E4D2A 8A7444 B09A63 3A1A1C 5E2A28 844038 A85F4E 4A3E44 6A5A60 8B7A7E AD9C9C 8E8574 B5AC95 DCD4BE " +
        "7A3F1C B0602A D99A45 F2D88A FFF6DC").Split(' '));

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
        log.AppendLine("tujuan peta di luar palet master: " + (Map.Values.All(Master.Contains) ? "tidak ada" : string.Join(" ", Map.Values.Where(v => !Master.Contains(v)))));
        var map = Map.ToDictionary(k => Key(Hex(k.Key)), k => Hex(k.Value));
        var unknown = new Dictionary<int, int>();
        foreach (var s in Strips)
        {
            var t = Load(Src + s.file);
            var px = t.GetPixels32(); int w = t.width, h = t.height, cols = w / s.cw;
            var o = new Color32[s.fw * s.n * s.fh];
            var notes = new List<string>();
            for (int f = 0; f < s.n; f++)
            {
                int src = s.first + f, x0 = src % cols * s.cw, y0 = h - (src / cols + 1) * s.ch;
                var cell = new Color32[s.cw * s.ch];
                for (int y = 0; y < s.ch; y++)
                    for (int x = 0; x < s.cw; x++)
                    {
                        var c = px[(y0 + y) * w + x0 + x];
                        if (c.a < 128) continue;
                        if (map.TryGetValue(Key(c), out var m)) c = m;
                        else unknown[Key(c)] = unknown.TryGetValue(Key(c), out var v) ? v + 1 : 1;
                        c.a = 255;
                        cell[y * s.cw + x] = c;
                    }
                if (s.anim == "lempar_kait" && f == 5) notes.Add(ShortenChain(cell, s.cw, s.ch));
                int drop = s.air.Contains(f) ? DropAirborne(cell, s.cw, s.ch) : s.cw == 64 ? 0 : FloorGap(cell, s.cw, s.ch);
                if (drop > 0) notes.Add($"{f}:-{drop}px");
                int lost = 0;
                for (int y = drop; y < s.ch; y++)
                    for (int x = 0; x < s.cw; x++)
                    {
                        var c = cell[y * s.cw + x];
                        if (c.a == 0) continue;
                        int oy = y - drop;
                        if (x >= s.fw || oy >= s.fh) { lost++; continue; }
                        o[oy * s.fw * s.n + f * s.fw + x] = c;
                    }
                if (lost > 0) notes.Add($"{f}: {lost} px TERPOTONG");
            }
            Save(o, s.fw * s.n, s.fh, s.Path);
            log.AppendLine($"jagal_{s.anim}: {s.n} frame {s.fw}x{s.fh}" + (notes.Count > 0 ? ", " + string.Join(" ", notes) : ""));
            Object.DestroyImmediate(t);
        }
        log.AppendLine("warna tanpa peta: " + (unknown.Count == 0 ? "tidak ada" : string.Join(" ", unknown.Select(k => k.Key.ToString("X6") + "x" + k.Value))));
        AssetDatabase.Refresh();
    }

    // Jarak kosong di bawah kaki.
    static int FloorGap(Color32[] c, int w, int h)
    {
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) if (c[y * w + x].a > 0) return y;
        return 0;
    }

    // Frame di udara: badan = komponen terbesar. Debu yang tertinggal di lantai dihapus, lalu badan diturunkan sampai lantai.
    static int DropAirborne(Color32[] c, int w, int h)
    {
        var id = new int[w * h]; int next = 0, best = 0, bestN = 0;
        var info = new Dictionary<int, (int n, int min, int max)>();
        var q = new Stack<int>();
        for (int i = 0; i < c.Length; i++)
        {
            if (c[i].a == 0 || id[i] != 0) continue;
            next++; int n = 0, min = h, max = 0; q.Push(i); id[i] = next;
            while (q.Count > 0)
            {
                int p = q.Pop(), x = p % w, y = p / w; n++; min = Mathf.Min(min, y); max = Mathf.Max(max, y);
                for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++)
                {
                    int X = x + dx, Y = y + dy; if (X < 0 || Y < 0 || X >= w || Y >= h) continue;
                    int k = Y * w + X; if (c[k].a > 0 && id[k] == 0) { id[k] = next; q.Push(k); }
                }
            }
            info[next] = (n, min, max);
            if (n > bestN) { bestN = n; best = next; }
        }
        int feet = info[best].min;
        for (int i = 0; i < c.Length; i++) if (id[i] != 0 && id[i] != best && info[id[i]].max < feet) c[i] = default;
        return feet;
    }

    // Frame lempar terjauh: kait sampai 8 tile dari tengah badan, padahal serangan hanya 3 tile dari tepi badan (Tabel Data).
    // Ruas rantai di tengah dibuang (kelipatan satu mata rantai) sampai ujung kait sejajar frame sebelumnya (x 245).
    static string ShortenChain(Color32[] c, int w, int h)
    {
        const int cut = 214, tip = 245;
        int right = 0;
        for (int i = 0; i < c.Length; i++) if (c[i].a > 0) right = Mathf.Max(right, i % w);
        int want = right - tip, bestN = want, bestDy = 0; float bestErr = float.MaxValue;
        for (int n = want - 4; n <= want + 4; n++)
            for (int dy = 8; dy <= 20; dy++)
            {
                float err = 0f;
                for (int x = cut - 3; x < cut + 10; x++) for (int y = dy; y < h; y++)
                {
                    var a = c[y * w + x]; var b = c[(y - dy) * w + x + n]; // rantai menurun ke kanan: ruas asal lebih rendah dy
                    if (a.a == 0 && b.a == 0) continue;
                    err += a.a != b.a ? 600f : Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b);
                }
                if (err < bestErr) { bestErr = err; bestN = n; bestDy = dy; }
            }
        var src = (Color32[])c.Clone();
        for (int y = 0; y < h; y++) for (int x = cut; x < w; x++)
        {
            int sx = x + bestN, sy = y - bestDy;
            c[y * w + x] = sx < w && sy >= 0 ? src[sy * w + sx] : default;
        }
        return $"rantai frame 5 dipendekkan {bestN} px (naik {bestDy} px, ujung x {right - bestN})";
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

    static void Slice(Strip s)
    {
        var ti = (TextureImporter)AssetImporter.GetAtPath(s.Path);
        if (ti.spriteImportMode == SpriteImportMode.Multiple && ti.spritePixelsPerUnit == Ppu && Frames(s.anim).Length == s.n) return; // sudah diiris: rujukan tetap
        ti.textureType = TextureImporterType.Sprite; ti.spritePixelsPerUnit = Ppu; ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed; ti.mipmapEnabled = false; ti.alphaIsTransparency = true;
        ti.maxTextureSize = 8192; ti.wrapMode = TextureWrapMode.Clamp; ti.spriteImportMode = SpriteImportMode.Multiple;
        string prefix = Path.GetFileNameWithoutExtension(s.Path);
#pragma warning disable 618
        ti.spritesheet = Enumerable.Range(0, s.n).Select(i => new SpriteMetaData
        { name = $"{prefix}_{i}", rect = new Rect(i * s.fw, 0, s.fw, s.fh), alignment = (int)SpriteAlignment.Custom, pivot = new Vector2(s.pivotX, 0f) }).ToArray();
#pragma warning restore 618
        ti.SaveAndReimport();
    }

    static Sprite[] Frames(string anim) => AssetDatabase.LoadAllAssetsAtPath(Strips.First(s => s.anim == anim).Path).OfType<Sprite>()
        .OrderBy(s => int.Parse(s.name.Substring(s.name.LastIndexOf('_') + 1))).ToArray();

    // Potongan animasi: strip, frame ke-, lama tiap frame (milidetik, dari PANDUAN.txt paket).
    static (string strip, int frame, int ms)[] F(string strip, int first, params int[] ms) => ms.Select((m, i) => (strip, first + i, m)).ToArray();
    static int[] Same(int n, int ms) => Enumerable.Repeat(ms, n).ToArray();

    static void SetArray(SerializedProperty p, Object[] v) { p.arraySize = v.Length; for (int i = 0; i < v.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = v[i]; }

    static void Install()
    {
        AssetDatabase.Refresh();
        foreach (var s in Strips) Slice(s);

        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Level2_Factory.unity", OpenSceneMode.Single);
        var boss = Object.FindAnyObjectByType<SangJagalBoss>(FindObjectsInactive.Include);
        var so = new SerializedObject(boss);

        // Kolider: lebar = badan dan kaki tanpa lengan dan golok (x 64..128 di sel 192), tinggi 0,1 unit di bawah kepala.
        float scale = BodyPx / 70f, hgt = BodyPx / Ppu - 0.1f; const float wid = 2f;
        so.FindProperty("spriteScale").floatValue = scale;
        var body = (BoxCollider2D)so.FindProperty("bodyCollider").objectReferenceValue;
        var touch = (BoxCollider2D)so.FindProperty("contactTrigger").objectReferenceValue;
        body.size = new Vector2(wid, hgt); body.offset = new Vector2(0f, hgt * 0.5f);
        touch.size = new Vector2(wid - 0.2f, hgt - 0.2f); touch.offset = new Vector2(0f, (hgt - 0.2f) * 0.5f);
        var aura = (SpriteRenderer)so.FindProperty("aura").objectReferenceValue;
        if (aura != null) { aura.transform.localPosition = new Vector3(0f, -0.05f, 0f) * scale; aura.transform.localScale = Vector3.one * scale; }

        // Bola racun lepas dari ujung golok di frame ayunan mendatar; cincin aum di depan mulut (96 px dari kaki).
        so.FindProperty("mouthOffset").vector2Value = new Vector2(170f - 96f, 62f) / Ppu;
        so.FindProperty("roarOffset").vector2Value = new Vector2(16f, 96f) / Ppu;

        so.FindProperty("shockwavePrefab").objectReferenceValue = WavePrefab();
        so.FindProperty("specialVfx").objectReferenceValue = BurstPrefab();

        float K(float tile) => tile / scale; // rentang tinggi di data animasi dikalikan spriteScale lagi oleh SangJagalBoss
        var none = new Vector2[0];
        var defs = new (string name, (string strip, int frame, int ms)[] fr, bool loop, int tell, int tellLoop, int[] hits, Vector2[] bands)[]
        {
            ("diam", F("diam", 0, Same(6, 150)), true, -1, -1, null, none),
            ("jalan", F("jalan", 0, Same(8, 125)), true, -1, -1, null, none),
            // Tebasan dari atas (golok terangkat = tanda), langsung disambung tebasan menyamping.
            ("cakar", F("tebas_atas", 0, 110, 90, 80, 80, 240, 60, 50, 110, 130, 110, 110).Concat(F("tebas_samping", 2, 90, 230, 60, 50, 50, 60, 130, 110, 110, 100)).ToArray(),
                false, 4, -1, new[] { 7, 15 }, new[] { new Vector2(-0.5f, 3.4f), new Vector2(-0.5f, 2.2f) }),
            ("terjang_siap", F("terjang", 0, 110, 130, 300), false, 2, -1, null, none),
            ("terjang_lari", F("terjang", 3, Same(4, 75)), true, -1, -1, null, none),
            ("tabrak", F("terjang", 7, 180), false, -1, -1, null, none),
            ("pusing", F("sakit_pusing", 4, Same(4, 160)), true, -1, -1, null, none),
            ("lompat_siap", F("lompat_hentak", 0, 110, 110, 260), false, -1, -1, null, none),
            ("lompat_naik", F("lompat_hentak", 3, 130), false, -1, -1, null, none),
            ("lompat_turun", F("lompat_hentak", 4, 110), false, -1, -1, null, none),
            ("hantam", F("lompat_hentak", 5, 90, 190, 170), false, -1, -1, null, none),
            ("ludah", F("tebas_samping", 0, 110, 90, 90, 230, 60, 50, 50, 60, 130, 110, 110, 100), false, 3, -1, new[] { 7 }, none), // golok ditarik -> ayunan melempar bola
            ("rantai", F("lempar_kait", 0, 120, 130, 110, 110, 70, 200, 120, 160), false, 3, 2, new[] { 4, 5 }, new[] { new Vector2(-0.5f, 2.2f) }), // rantai diputar = tanda
            ("aum", F("lempar_kait", 2, 110, 110), true, -1, -1, null, none), // awal pertarungan, pindah fase, hujan asam
            ("sakit", F("sakit_pusing", 0, 70, 90, 90, 110), false, -1, -1, null, none),
            ("mati", F("mati", 0, 110, 130, 120, 200, 160, 80, 140, 140), false, -1, -1, null, none),
            ("lompat_tebas", F("lompat_tebas", 0, 110, 90, 90, 230, 60, 70, 80, 190, 60, 45, 90, 110, 130, 120, 110, 100), false, 3, -1, new[] { 10, 11, 12 }, new[] { new Vector2(-0.5f, 1.5f) }),
        };
        var sr = (SpriteRenderer)so.FindProperty("sprite").objectReferenceValue;
        var anims = so.FindProperty("animations"); anims.arraySize = defs.Length;
        for (int i = 0; i < defs.Length; i++)
        {
            var d = defs[i];
            var e = anims.GetArrayElementAtIndex(i);
            e.FindPropertyRelative("name").stringValue = d.name;
            e.FindPropertyRelative("fps").floatValue = 1000f / (float)d.fr.Average(f => f.ms);
            e.FindPropertyRelative("loop").boolValue = d.loop;
            e.FindPropertyRelative("tellFrame").intValue = d.tell;
            e.FindPropertyRelative("tellLoopFrom").intValue = d.tellLoop;
            var hf = e.FindPropertyRelative("hitFrames"); hf.arraySize = d.hits?.Length ?? 0;
            for (int k = 0; k < hf.arraySize; k++) hf.GetArrayElementAtIndex(k).intValue = d.hits[k];
            var hb = e.FindPropertyRelative("hitBands"); hb.arraySize = d.bands.Length;
            for (int k = 0; k < d.bands.Length; k++) hb.GetArrayElementAtIndex(k).vector2Value = new Vector2(K(d.bands[k].x), K(d.bands[k].y));
            var ms = e.FindPropertyRelative("frameMs"); ms.arraySize = d.fr.Length;
            for (int k = 0; k < d.fr.Length; k++) ms.GetArrayElementAtIndex(k).floatValue = d.fr[k].ms;
            SetArray(e.FindPropertyRelative("frames"), d.fr.Select(f => (Object)Frames(f.strip)[f.frame]).ToArray());
            log.AppendLine($"  {d.name}: {d.fr.Length} frame, {d.fr.Sum(f => f.ms)} ms");
        }
        sr.sprite = Frames("diam")[0];
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(so.FindProperty("data").objectReferenceValue); // angka baru Lompat Tebas ikut tertulis di aset data
        log.AppendLine($"badan {body.size}, sentuh {touch.size}, spriteScale {scale:0.###}");
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
    }

    // Gelombang batu dari paket: salinan prefab gelombang lama dengan sprite baru (frame puncak 2-4 bolak-balik).
    static BossShockwave WavePrefab()
    {
        const string path = Prefabs + "Jagal_GelombangBatu.prefab";
        var go = PrefabUtility.LoadPrefabContents(Prefabs + "Jagal_Gelombang.prefab");
        go.name = "Jagal_GelombangBatu";
        var w = new SerializedObject(go.GetComponent<BossShockwave>());
        var f = Frames("gelombang_batu");
        SetArray(w.FindProperty("frames"), new Object[] { f[2], f[3], f[4], f[3] });
        var sr = (SpriteRenderer)w.FindProperty("sprite").objectReferenceValue;
        sr.sprite = f[3]; sr.transform.localPosition = Vector3.zero;
        w.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.SaveAsPrefabAsset(go, path);
        PrefabUtility.UnloadPrefabContents(go);
        return AssetDatabase.LoadAssetAtPath<BossShockwave>(path);
    }

    // Semburan tanah dari paket: penanda ujung jangkauan Lompat Tebas.
    static BossVfx BurstPrefab()
    {
        const string path = Prefabs + "Jagal_SemburanTanah.prefab";
        var go = PrefabUtility.LoadPrefabContents(Prefabs + "Jagal_Debu.prefab");
        go.name = "Jagal_SemburanTanah";
        var v = new SerializedObject(go.GetComponent<BossVfx>());
        var f = Frames("semburan_tanah");
        SetArray(v.FindProperty("frames"), f);
        v.FindProperty("fps").floatValue = 16f; v.FindProperty("lifetime").floatValue = f.Length / 16f;
        v.FindProperty("growTo").floatValue = 1f; v.FindProperty("fadePortion").floatValue = 0.2f;
        var sr = (SpriteRenderer)v.FindProperty("sprite").objectReferenceValue;
        sr.sprite = f[0]; sr.transform.localPosition = Vector3.zero;
        v.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.SaveAsPrefabAsset(go, path);
        PrefabUtility.UnloadPrefabContents(go);
        return AssetDatabase.LoadAssetAtPath<BossVfx>(path);
    }
}
