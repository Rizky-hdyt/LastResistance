using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using LastResistance.Bosses;
using LastResistance.Core;
using LastResistance.Enemies;
using LastResistance.Level;
using LastResistance.Meta;
using LastResistance.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// Boss The Mutated Brute (GDD 5.2, 7.2, LDD 1.4, Tabel Data 7) dari folder Assets/brute_animasi_gpt_lengkap:
// - 11 animasi (55 frame 256 px) disalin ke Art/Bosses/MutatedBrute TANPA mengubah warna (palet 37 warna yang sama di
//   semua animasi), impor PPU 32 / Point / tanpa kompresi / pivot kaki (0,5; 0,03125) sesuai BACA_DULU.txt. Tinggi tubuh
//   ±188 px = 5,9 tile (GDD 7.2: 192 px).
// - Lapisan menyala (unlit): organ merah Rage Mode (warna khusus frame rage) dan bintil organ/titik lemah saat terdiam.
// - Siluet putih untuk kilasan saat terkena, gelombang Ground Slam, debu hantaman, barikade arena, rolling door pabrik.
// - Suara boss dari klip yang sudah ada, nadanya diturunkan (lebih berat).
// - Data, prefab, penempatan di S6, BossArena, peti persediaan, bar HP boss di HUD.
public static class BuildBrute
{
    const string Root = "Assets/_Project";
    const string Src = "Assets/brute_animasi_gpt_lengkap/brute_animasi_gpt/";
    const string Art = Root + "/Art/Bosses/MutatedBrute/";
    const string ScenePath = Root + "/Scenes/Level1_RuinedCity.unity";
    const string Sfx = Root + "/Audio/SFX/";
    const string Kenney = "Assets/AUDIO PGIM/AUDIO PGIM/SENJATA PEMAIN/kenney_impact-sounds/Audio/";
    const int EnemyLayer = 8, GroundLayer = 6;
    static readonly Vector2 FeetPivot = new Vector2(0.5f, 0.03125f);
    static readonly string[] Anims = { "idle", "walk", "charge_windup", "charge_run", "crash", "stunned", "slam", "grab_throw", "roar", "rage", "defeat" };

    static T L<T>(string p) where T : Object => AssetDatabase.LoadAssetAtPath<T>(p);
    static Color32 C(int r, int g, int b, int a = 255) => new Color32((byte)r, (byte)g, (byte)b, (byte)a);
    static readonly List<(string path, Vector2 pivot, Vector4 border)> Imports = new List<(string, Vector2, Vector4)>();

    static void SetRefs(Object target, params (string prop, Object value)[] refs)
    {
        var so = new SerializedObject(target);
        foreach (var (prop, value) in refs)
        {
            var p = so.FindProperty(prop) ?? throw new Exception($"{target.GetType().Name}.{prop} tidak ada");
            p.objectReferenceValue = value;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static Texture2D Read(string path) { var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); t.LoadImage(File.ReadAllBytes(path)); return t; }

    static void WritePng(string path, int w, int h, Color32[] bottomUp, Vector2 pivot, Vector4 border = default)
    {
        var t = new Texture2D(w, h, TextureFormat.RGBA32, false); t.SetPixels32(bottomUp); t.Apply();
        File.WriteAllBytes(path, t.EncodeToPNG()); Object.DestroyImmediate(t);
        Imports.Add((path, pivot, border));
    }

    static void ImportAll()
    {
        AssetDatabase.Refresh();
        foreach (var (p, pivot, border) in Imports)
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(p);
            ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 32; ti.filterMode = FilterMode.Point; ti.mipmapEnabled = false;
            ti.textureCompression = TextureImporterCompression.Uncompressed; ti.wrapMode = TextureWrapMode.Clamp;
            ti.alphaIsTransparency = true;
            var s = new TextureImporterSettings(); ti.ReadTextureSettings(s);
            s.spriteMeshType = SpriteMeshType.FullRect; s.spriteAlignment = (int)SpriteAlignment.Custom; s.spritePivot = pivot; s.spriteBorder = border;
            ti.SetTextureSettings(s); ti.SaveAndReimport();
        }
        Imports.Clear();
    }

    // ---------- 1. Frame Brute + glow + siluet ----------
    static int Key(Color32 c) => c.r << 16 | c.g << 8 | c.b;

    static string Frames(Dictionary<string, (int n, float[] dur, bool loop)> info)
    {
        foreach (var d in new[] { Art, Art + "Glow/", Art + "Flash/" }) Directory.CreateDirectory(d);
        // Palet idle = palet dasar; warna di luar palet ini (hanya ada di frame rage) = organ menyala merah.
        var basePal = new HashSet<int>();
        foreach (var f in Directory.GetFiles(Src + "idle", "*.png")) { var t = Read(f); foreach (var p in t.GetPixels32()) if (p.a > 0) basePal.Add(Key(p)); Object.DestroyImmediate(t); }
        // Bintil organ (titik lemah) = warna paling terang dan jingga di palet.
        var organ = new HashSet<int> { 0xFFB054, 0xF27028, 0xFFE296 };
        int glowRage = 0, glowStun = 0;
        foreach (var a in Anims)
        {
            for (int i = 0; i < info[a].n; i++)
            {
                string src = $"{Src}{a}/spr_brute_{a}_{i:00}.png";
                string dst = $"{Art}Brute_{a}_{i}.png";
                File.Copy(src, dst, true); // salinan persis, warna tidak diubah
                Imports.Add((dst, FeetPivot, Vector4.zero));
                var t = Read(src);
                var px = t.GetPixels32();
                // Siluet putih untuk kilasan saat terkena.
                var flash = new Color32[px.Length];
                for (int k = 0; k < px.Length; k++) if (px[k].a > 0) flash[k] = C(255, 255, 255, 255);
                WritePng($"{Art}Flash/Brute_{a}_{i}_Flash.png", t.width, t.height, flash, FeetPivot);
                // Glow: rage → organ merah; stunned → bintil organ berdenyut (titik lemah aktif).
                if (a == "rage" || a == "stunned")
                {
                    var g = new Color32[px.Length];
                    for (int k = 0; k < px.Length; k++)
                    {
                        if (px[k].a == 0) continue;
                        int key = Key(px[k]);
                        if (a == "rage" && !basePal.Contains(key)) { g[k] = px[k]; glowRage++; }
                        else if (a == "stunned" && organ.Contains(key)) { g[k] = C(255, 190, 90); glowStun++; }
                    }
                    WritePng($"{Art}Glow/Brute_{a}_{i}_Glow.png", t.width, t.height, g, FeetPivot);
                }
                Object.DestroyImmediate(t);
            }
        }
        return $"Frame Brute: {Anims.Sum(a => info[a].n)} frame disalin tanpa ubah warna; glow rage {glowRage} px, titik lemah {glowStun} px; siluet kilasan";
    }

    static Dictionary<string, (int n, float[] dur, bool loop)> ReadInfo()
    {
        string json = File.ReadAllText(Src + "info.json");
        var r = new Dictionary<string, (int, float[], bool)>();
        foreach (var a in Anims)
        {
            var m = Regex.Match(json, "\"" + a + "\"\\s*:\\s*\\{\\s*\"frames\"\\s*:\\s*(\\d+)\\s*,\\s*\"durasi_ms_usulan\"\\s*:\\s*\\[([^\\]]*)\\]\\s*,\\s*\"loop\"\\s*:\\s*(true|false)");
            if (!m.Success) throw new Exception("info.json: " + a);
            var dur = m.Groups[2].Value.Split(',').Select(s => float.Parse(s.Trim(), System.Globalization.CultureInfo.InvariantCulture) / 1000f).ToArray();
            r[a] = (int.Parse(m.Groups[1].Value), dur, m.Groups[3].Value == "true");
        }
        return r;
    }

    // ---------- 2. Efek dan pintu (pixel art prosedural) ----------
    static string Effects()
    {
        Directory.CreateDirectory(Art + "FX/");
        var rng = new System.Random(5);
        // Gelombang tanah 3 frame, 28 × 32 px: dinding debu dan serpihan aspal, ujung depan tajam (kanan).
        for (int f = 0; f < 3; f++)
        {
            int w = 28, h = 32; var px = new Color32[w * h];
            for (int x = 0; x < w; x++)
            {
                float k = x / (float)(w - 1);
                float top = h * Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Lerp(0.1f, 0.62f, k)), 1.4f) * (0.85f + 0.15f * Mathf.Sin(f * 2.1f + x * 0.7f));
                for (int y = 0; y < (int)top; y++)
                {
                    float v = y / Mathf.Max(1f, top);
                    Color32 c = v > 0.85f ? C(224, 176, 120) : v > 0.55f ? C(176, 120, 78) : v > 0.25f ? C(128, 84, 58) : C(84, 56, 44);
                    if (rng.NextDouble() < 0.12) c = C(60, 42, 36);
                    c.a = (byte)(x < 3 ? 160 : 255);
                    px[y * w + x] = c;
                }
            }
            for (int s = 0; s < 6; s++) { int x = rng.Next(4, w - 2), y = rng.Next(18, h - 1); if (px[y * w + x].a == 0) px[y * w + x] = C(150, 110, 80); }
            WritePng($"{Art}FX/Shockwave_{f}.png", w, h, px, new Vector2(0.5f, 0f));
        }
        // Debu hantaman 4 frame, 64 × 28 px: awan melebar lalu menipis.
        for (int f = 0; f < 4; f++)
        {
            int w = 64, h = 28; var px = new Color32[w * h];
            float rx = 12 + f * 7, ry = 8 + f * 3; byte alpha = (byte)(230 - f * 50);
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
            {
                for (int b = -1; b <= 1; b++)
                {
                    float cx = w / 2f + b * rx * 0.8f, cy = 4 + Mathf.Abs(b) * -1f;
                    float dx = (x - cx) / (rx * 0.6f), dy = (y - cy) / ry;
                    if (dx * dx + dy * dy <= 1f && rng.NextDouble() > 0.08 + f * 0.12)
                        px[y * w + x] = dy > 0.4f ? C(170, 140, 120, alpha) : C(120, 96, 84, alpha);
                }
            }
            WritePng($"{Art}FX/Dust_{f}.png", w, h, px, new Vector2(0.5f, 0f));
        }
        // Barikade masuk arena 22 × 104 px: tiang baja dengan pita hazard dan kawat di atas.
        {
            int w = 22, h = 104; var px = new Color32[w * h];
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
            {
                bool edge = x == 0 || x == w - 1 || y == 0 || y == h - 1;
                Color32 c = edge ? C(14, 12, 18) : x < 4 ? C(92, 96, 108) : x > w - 5 ? C(40, 42, 52) : C(64, 68, 80);
                if (!edge && ((y / 6) % 4 == 0)) c = C(36, 38, 46); // sambungan pelat
                bool band = y > h - 30 && y < h - 10 || y > 12 && y < 30;
                if (!edge && band) c = ((x + y) / 5) % 2 == 0 ? C(232, 170, 40) : C(28, 24, 26);
                px[y * w + x] = c;
            }
            WritePng($"{Art}FX/Gate_Barricade.png", w, h, px, new Vector2(0.5f, 0f));
        }
        // Rolling door pabrik 88 × 112 px: seng bergelombang abu kebiruan, pita hazard di bawah. Pivot atas (menggulung naik).
        {
            int w = 88, h = 112; var px = new Color32[w * h];
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
            {
                int row = (h - 1 - y) % 6;
                Color32 c = row == 0 ? C(30, 32, 40) : row == 1 ? C(104, 110, 124) : row < 4 ? C(78, 84, 98) : C(58, 62, 74);
                if (x == 0 || x == w - 1) c = C(20, 20, 26);
                if (y < 10) c = ((x + y) / 6) % 2 == 0 ? C(226, 168, 44) : C(26, 24, 28);
                if (y >= 10 && y < 12) c = C(20, 20, 26);
                if (rng.NextDouble() < 0.03 && y > 12) c = C(120, 76, 52); // karat
                px[y * w + x] = c;
            }
            WritePng($"{Art}FX/Gate_RollingDoor.png", w, h, px, new Vector2(0f, 1f));
        }
        return "Efek: gelombang 3 frame, debu 4 frame, barikade, rolling door";
    }

    // ---------- 3. Suara ----------
    static float[] Mono(AudioClip clip)
    {
        var data = new float[clip.samples * clip.channels];
        if (!clip.GetData(data, 0)) throw new Exception("GetData gagal: " + clip.name);
        var m = new float[clip.samples];
        for (int i = 0; i < clip.samples; i++) { float s = 0; for (int c = 0; c < clip.channels; c++) s += data[i * clip.channels + c]; m[i] = s / clip.channels; }
        return m;
    }

    static AudioClip LoadDecoded(string path)
    {
        var imp = (AudioImporter)AssetImporter.GetAtPath(path);
        var st = imp.defaultSampleSettings;
        if (st.loadType != AudioClipLoadType.DecompressOnLoad || imp.loadInBackground)
        {
            st.loadType = AudioClipLoadType.DecompressOnLoad; imp.defaultSampleSettings = st; imp.loadInBackground = false; imp.SaveAndReimport();
        }
        var clip = L<AudioClip>(path);
        clip.LoadAudioData();
        return clip;
    }

    // Turunkan nada (resample) + normalisasi + pudar akhir, tulis WAV 16-bit mono.
    static string Pitched(string src, string dstName, float pitch, float gainDb = -1f, float maxSeconds = 4f)
    {
        var clip = LoadDecoded(src);
        var m = Mono(clip);
        int rate = clip.frequency;
        int n = Mathf.Min((int)(m.Length / pitch), (int)(rate * maxSeconds));
        var o = new float[n];
        for (int i = 0; i < n; i++) { float p = i * pitch; int a = (int)p; float f = p - a; o[i] = a + 1 < m.Length ? Mathf.Lerp(m[a], m[a + 1], f) : 0f; }
        float peak = 1e-5f; foreach (var v in o) peak = Mathf.Max(peak, Mathf.Abs(v));
        float g = Mathf.Pow(10f, gainDb / 20f) / peak;
        int fade = Mathf.Min(n, rate / 20);
        for (int i = 0; i < n; i++) { o[i] *= g; if (i > n - fade) o[i] *= (n - i) / (float)fade; }
        string dst = Sfx + dstName;
        using (var fs = new FileStream(dst, FileMode.Create))
        using (var bw = new BinaryWriter(fs))
        {
            bw.Write(Encoding.ASCII.GetBytes("RIFF")); bw.Write(36 + n * 2); bw.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
            bw.Write(16); bw.Write((short)1); bw.Write((short)1); bw.Write(rate); bw.Write(rate * 2); bw.Write((short)2); bw.Write((short)16);
            bw.Write(Encoding.ASCII.GetBytes("data")); bw.Write(n * 2);
            foreach (var v in o) bw.Write((short)Mathf.Clamp(v * 32767f, -32768f, 32767f));
        }
        return dst;
    }

    static string Audio()
    {
        var made = new List<(SfxId id, string path, float vol)>
        {
            (SfxId.BruteRoar, Pitched(Sfx + "sfx_mutant_rage_01.wav", "sfx_brute_roar_01.wav", 0.6f), 1f),
            (SfxId.BruteGrowl, Pitched(Sfx + "sfx_mutant_alert_01.wav", "sfx_brute_growl_01.wav", 0.68f), 0.9f),
            (SfxId.BruteStomp, Pitched(Kenney + "impactSoft_heavy_000.ogg", "sfx_brute_stomp_01.wav", 0.7f), 1f),
            (SfxId.BruteSlam, Pitched(Sfx + "sfx_grenade_explode_01.wav", "sfx_brute_slam_01.wav", 0.72f), 1f),
            (SfxId.BruteCrash, Pitched(Kenney + "impactMetal_heavy_000.ogg", "sfx_brute_crash_01.wav", 0.8f), 1f),
            (SfxId.BruteHit, Pitched(Sfx + "sfx_mutant_hit_01.wav", "sfx_brute_hit_01.wav", 0.72f, -4f), 0.7f),
            (SfxId.BruteDeath, Pitched(Sfx + "sfx_mutant_death_01.wav", "sfx_brute_death_01.wav", 0.6f), 1f),
            (SfxId.BruteGrab, Pitched(Sfx + "sfx_melee_hit_01.ogg", "sfx_brute_grab_01.wav", 0.8f), 1f),
            (SfxId.BruteStep, Pitched(Kenney + "impactSoft_heavy_001.ogg", "sfx_brute_step_01.wav", 0.65f, -6f), 0.45f),
        };
        AssetDatabase.Refresh();
        var lib = L<SoundLibrary>(Root + "/Data/SoundLibrary.asset");
        lib.entries.RemoveAll(e => made.Any(m => m.id == e.id));
        foreach (var (id, path, vol) in made) lib.entries.Add(new SoundLibrary.Entry { id = id, clips = new[] { L<AudioClip>(path) }, volume = vol });
        EditorUtility.SetDirty(lib);
        return "Suara: " + string.Join(", ", made.Select(m => Path.GetFileName(m.path)));
    }

    // ---------- 4. UI ----------
    static Font font;
    static RectTransform R(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform)); go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform; rt.anchorMin = rt.anchorMax = anchor; rt.pivot = pivot; rt.anchoredPosition = pos; rt.sizeDelta = size;
        return rt;
    }
    static Image I(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, Sprite sprite, bool sliced = false)
    {
        var img = R(name, parent, anchor, anchor, pos, size).gameObject.AddComponent<Image>();
        img.sprite = sprite; img.type = sliced ? Image.Type.Sliced : Image.Type.Simple; img.pixelsPerUnitMultiplier = 100f / 32f; img.raycastTarget = false;
        return img;
    }

    static string BossBar(MutatedBrute boss)
    {
        var hud = GameObject.Find("UI").transform.Find("HUD");
        var old = hud.Find("AtasTengah"); if (old != null) Object.DestroyImmediate(old.gameObject);
        string H = Root + "/Art/UI/Skin/Hud/";
        var plate = I("AtasTengah", hud, new Vector2(0.5f, 1f), new Vector2(0, -6), new Vector2(236, 28), L<Sprite>(H + "Hud_Plate.png"), true);
        plate.rectTransform.pivot = new Vector2(0.5f, 1f); plate.rectTransform.anchoredPosition = new Vector2(0, -6);
        var group = plate.gameObject.AddComponent<CanvasGroup>(); group.alpha = 0f; group.interactable = false; group.blocksRaycasts = false;
        var name = R("NamaBoss", plate.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -4), new Vector2(220, 9)).gameObject.AddComponent<Text>();
        name.font = font; name.fontSize = font.fontSize; name.alignment = TextAnchor.UpperCenter; name.color = new Color(1f, 0.72f, 0.3f);
        name.horizontalOverflow = HorizontalWrapMode.Overflow; name.raycastTarget = false; name.text = "THE MUTATED BRUTE";
        name.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(1, -1);
        I("HP_Frame", plate.transform, new Vector2(0.5f, 0f), new Vector2(0, 4), new Vector2(222, 11), L<Sprite>(H + "Hud_BarFrame.png"), true);
        Image Bar(string n, Color c)
        {
            var b = I(n, plate.transform, new Vector2(0.5f, 0f), new Vector2(0, 6), new Vector2(218, 7), L<Sprite>(H + "Hud_BarFill.png"));
            b.type = Image.Type.Filled; b.fillMethod = Image.FillMethod.Horizontal; b.fillOrigin = 0; b.color = c;
            return b;
        }
        var trail = Bar("HP_Jejak", new Color(1f, 0.86f, 0.6f, 0.9f));
        var fill = Bar("HP_Fill", new Color(0.82f, 0.2f, 0.14f));
        var bar = plate.gameObject.AddComponent<BossHealthBar>();
        SetRefs(bar, ("boss", boss), ("group", group), ("fill", fill), ("trail", trail), ("nameText", name));
        return "HUD: bar HP boss di atas tengah (nama + bar, tampil saat Boss Battle)";
    }

    // ---------- Utama ----------
    public static string Run()
    {
        var log = new StringBuilder();
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var info = ReadInfo();
        log.AppendLine(Frames(info));
        log.AppendLine(Effects());
        ImportAll();
        log.AppendLine(Audio());
        font = L<Font>(Root + "/Art/UI/Fonts/LR_Pixel.fontsettings");

        // Data
        T Data<T>(string file) where T : ScriptableObject
        {
            string p = $"{Root}/Data/{file}.asset";
            var d = L<T>(p); if (d == null) { d = ScriptableObject.CreateInstance<T>(); AssetDatabase.CreateAsset(d, p); }
            return d;
        }
        var common = Data<BossData>("Boss_Common");
        var bruteData = Data<BruteData>("Boss_MutatedBrute");
        AssetDatabase.SaveAssets();

        Sprite S(string p) => L<Sprite>(p);
        var unlit = L<Material>(AssetDatabase.GUIDToAssetPath(AssetDatabase.FindAssets("Sprite-Unlit-Default t:Material")[0]));
        var lit = L<Material>(AssetDatabase.GUIDToAssetPath(AssetDatabase.FindAssets("Sprite-Lit-Default t:Material")[0]));
        if (!AssetDatabase.IsValidFolder(Root + "/Prefabs/Bosses")) AssetDatabase.CreateFolder(Root + "/Prefabs", "Bosses");

        // Prefab gelombang dan debu.
        var wGo = new GameObject("BruteShockwave");
        var wSr = wGo.AddComponent<SpriteRenderer>(); wSr.sprite = S(Art + "FX/Shockwave_0.png"); wSr.sortingOrder = 11; wSr.sharedMaterial = unlit;
        var wBox = wGo.AddComponent<BoxCollider2D>(); wBox.isTrigger = true; wBox.size = new Vector2(0.75f, 1f); wBox.offset = new Vector2(0f, 0.5f);
        var wRb = wGo.AddComponent<Rigidbody2D>(); wRb.bodyType = RigidbodyType2D.Kinematic;
        var wave = wGo.AddComponent<BruteShockwave>();
        SetRefs(wave, ("sprite", wSr), ("hitBox", wBox));
        var wso = new SerializedObject(wave);
        wso.FindProperty("blockers").intValue = 1 << GroundLayer;
        var wf = wso.FindProperty("frames"); wf.arraySize = 3; for (int i = 0; i < 3; i++) wf.GetArrayElementAtIndex(i).objectReferenceValue = S($"{Art}FX/Shockwave_{i}.png");
        wso.ApplyModifiedPropertiesWithoutUndo();
        var wavePrefab = PrefabUtility.SaveAsPrefabAsset(wGo, Root + "/Prefabs/Bosses/BruteShockwave.prefab").GetComponent<BruteShockwave>();
        Object.DestroyImmediate(wGo);

        var dGo = new GameObject("BruteDust");
        var dSr = dGo.AddComponent<SpriteRenderer>(); dSr.sortingOrder = 12; dSr.sharedMaterial = unlit; dSr.color = new Color(0.8f, 0.75f, 0.72f, 0.85f);
        var fb = dGo.AddComponent<SpriteFlipbook>();
        var fso = new SerializedObject(fb);
        var ff = fso.FindProperty("frames"); ff.arraySize = 4; for (int i = 0; i < 4; i++) ff.GetArrayElementAtIndex(i).objectReferenceValue = S($"{Art}FX/Dust_{i}.png");
        fso.FindProperty("fps").floatValue = 10f;
        fso.ApplyModifiedPropertiesWithoutUndo();
        var dustPrefab = PrefabUtility.SaveAsPrefabAsset(dGo, Root + "/Prefabs/Bosses/BruteDust.prefab");
        Object.DestroyImmediate(dGo);

        // Prefab Brute.
        var playerData = L<LastResistance.Player.PlayerData>(Root + "/Data/PlayerData.asset");
        var go = new GameObject("MutatedBrute") { layer = EnemyLayer };
        var body = go.AddComponent<Rigidbody2D>();
        body.freezeRotation = true; body.mass = 50f;
        body.gravityScale = playerData.JumpGravity / Mathf.Abs(Physics2D.gravity.y);
        body.interpolation = RigidbodyInterpolation2D.Interpolate; body.sleepMode = RigidbodySleepMode2D.NeverSleep;
        body.sharedMaterial = L<PhysicsMaterial2D>(Root + "/Settings/NoFriction.physicsMaterial2D");
        var col = go.AddComponent<BoxCollider2D>(); col.size = new Vector2(2.3f, 4.6f); col.offset = new Vector2(0.05f, 2.3f);
        var trig = go.AddComponent<BoxCollider2D>(); trig.isTrigger = true; trig.size = new Vector2(2.1f, 4.4f); trig.offset = new Vector2(0.05f, 2.25f);

        var visual = new GameObject("Visual") { layer = EnemyLayer }; visual.transform.SetParent(go.transform, false);
        var sr = visual.AddComponent<SpriteRenderer>(); sr.sprite = S(Art + "Brute_idle_0.png"); sr.sortingOrder = 8; sr.sharedMaterial = lit;
        SpriteRenderer Layer(string n, int order)
        {
            var c = new GameObject(n) { layer = EnemyLayer }; c.transform.SetParent(visual.transform, false);
            var r = c.AddComponent<SpriteRenderer>(); r.sortingOrder = order; r.sharedMaterial = unlit; r.enabled = false;
            return r;
        }
        var glowSr = Layer("Glow", 9);
        var flashSr = Layer("Flash", 10);

        SpriteGlow GlowComp(string n, SpriteRenderer target, Func<string, int, string> map, float pulseMin, float pulseSpeed)
        {
            var holder = new GameObject(n); holder.transform.SetParent(go.transform, false);
            var sg = holder.AddComponent<SpriteGlow>();
            var src = new List<Sprite>(); var dst = new List<Sprite>();
            foreach (var a in Anims) for (int i = 0; i < info[a].n; i++)
            {
                string p = map(a, i); if (p == null) continue;
                src.Add(S($"{Art}Brute_{a}_{i}.png")); dst.Add(S(p));
            }
            var so = new SerializedObject(sg);
            so.FindProperty("source").objectReferenceValue = sr;
            so.FindProperty("glow").objectReferenceValue = target;
            var f = so.FindProperty("frames"); f.arraySize = src.Count; var g = so.FindProperty("glowFrames"); g.arraySize = dst.Count;
            for (int i = 0; i < src.Count; i++) { f.GetArrayElementAtIndex(i).objectReferenceValue = src[i]; g.GetArrayElementAtIndex(i).objectReferenceValue = dst[i]; }
            so.FindProperty("pulseMin").floatValue = pulseMin; so.FindProperty("pulseSpeed").floatValue = pulseSpeed;
            so.ApplyModifiedPropertiesWithoutUndo();
            return sg;
        }
        var glow = GlowComp("GlowOrgan", glowSr, (a, i) => a == "rage" || a == "stunned" ? $"{Art}Glow/Brute_{a}_{i}_Glow.png" : null, 0.45f, 2.2f);
        var flash = GlowComp("KilasanTerkena", flashSr, (a, i) => $"{Art}Flash/Brute_{a}_{i}_Flash.png", 1f, 0f);
        flash.Brightness = 0f;

        // Titik lemah (LDD 1.4): kepala dan organ punggung. Anak Visual agar ikut terbalik saat menghadap kiri.
        Collider2D Weak(string n, Vector2 center, Vector2 size)
        {
            var c = new GameObject(n) { layer = EnemyLayer }; c.transform.SetParent(visual.transform, false);
            var b = c.AddComponent<BoxCollider2D>(); b.isTrigger = true; b.size = size; b.offset = center;
            c.AddComponent<BossWeakPoint>();
            return b;
        }
        var head = Weak("TitikLemah_Kepala", new Vector2(1.1f, 5.25f), new Vector2(1.1f, 1.1f));
        var back = Weak("TitikLemah_Punggung", new Vector2(-0.95f, 4.4f), new Vector2(1.0f, 1.8f));

        // Cahaya lembut seperti cahaya di sekitar Rex.
        var lightGo = new GameObject("Cahaya"); lightGo.transform.SetParent(go.transform, false); lightGo.transform.localPosition = new Vector3(0f, 3f, 0f);
        var light = lightGo.AddComponent<Light2D>();
        light.lightType = Light2D.LightType.Point; light.pointLightOuterRadius = 5f; light.pointLightInnerRadius = 1.2f;
        light.intensity = 0.9f; light.color = new Color(1f, 0.88f, 0.78f); light.falloffIntensity = 0.65f;

        var brute = go.AddComponent<MutatedBrute>();
        foreach (var wpComp in go.GetComponentsInChildren<BossWeakPoint>(true)) SetRefs(wpComp, ("boss", brute));
        SetRefs(brute, ("common", common), ("data", bruteData), ("bodyCollider", col), ("contactTrigger", trig), ("visual", visual.transform),
            ("sprite", sr), ("glow", glow), ("hitFlash", flash), ("shockwavePrefab", wavePrefab), ("impactDustPrefab", dustPrefab), ("bodyLight", light));
        var bso = new SerializedObject(brute);
        bso.FindProperty("solidMask").intValue = 1 << GroundLayer;
        var wps = bso.FindProperty("weakPoints"); wps.arraySize = 2; wps.GetArrayElementAtIndex(0).objectReferenceValue = head; wps.GetArrayElementAtIndex(1).objectReferenceValue = back;
        var an = bso.FindProperty("animations"); an.arraySize = Anims.Length;
        for (int k = 0; k < Anims.Length; k++)
        {
            var a = Anims[k]; var e = an.GetArrayElementAtIndex(k);
            e.FindPropertyRelative("name").stringValue = a;
            e.FindPropertyRelative("loop").boolValue = info[a].loop;
            var fr = e.FindPropertyRelative("frames"); fr.arraySize = info[a].n;
            var du = e.FindPropertyRelative("durations"); du.arraySize = info[a].n;
            for (int i = 0; i < info[a].n; i++)
            {
                fr.GetArrayElementAtIndex(i).objectReferenceValue = S($"{Art}Brute_{a}_{i}.png");
                du.GetArrayElementAtIndex(i).floatValue = info[a].dur[Mathf.Min(i, info[a].dur.Length - 1)];
            }
        }
        bso.ApplyModifiedPropertiesWithoutUndo();
        var brutePrefab = PrefabUtility.SaveAsPrefabAsset(go, Root + "/Prefabs/Bosses/MutatedBrute.prefab");
        Object.DestroyImmediate(go);
        log.AppendLine("Prefab: Bosses/MutatedBrute (collider 2,3 × 4,6, titik lemah kepala + punggung, glow organ, kilasan, cahaya), BruteShockwave, BruteDust");

        // ---------- Scene: arena S6 ----------
        var s6 = GameObject.Find("Level").transform.Find("S6_ArenaBoss");
        foreach (var n in new[] { "MutatedBrute", "BossArena", "Gerbang_Masuk", "Gerbang_Keluar", "PetiPersediaan" })
        { var o = s6.Find(n); if (o != null) Object.DestroyImmediate(o.gameObject); }

        var bruteInst = (GameObject)PrefabUtility.InstantiatePrefab(brutePrefab, s6);
        bruteInst.name = "MutatedBrute"; bruteInst.transform.position = new Vector3(289f, 0f, 0f);

        ArenaGate Gate(string n, Vector3 pos, string spritePath, Vector2 blockerOffset, Vector2 blockerSize, bool closed, float openScale, int order)
        {
            var g = new GameObject(n) { layer = GroundLayer }; g.transform.SetParent(s6, false); g.transform.position = pos;
            var v = new GameObject("Visual"); v.transform.SetParent(g.transform, false);
            var vsr = v.AddComponent<SpriteRenderer>(); vsr.sprite = S(spritePath); vsr.sortingOrder = order; vsr.sharedMaterial = lit;
            var bc = g.AddComponent<BoxCollider2D>(); bc.offset = blockerOffset; bc.size = blockerSize;
            var gate = g.AddComponent<ArenaGate>();
            SetRefs(gate, ("visual", v.transform), ("blocker", bc));
            var gso = new SerializedObject(gate);
            gso.FindProperty("startClosed").boolValue = closed; gso.FindProperty("openScale").floatValue = openScale;
            gso.ApplyModifiedPropertiesWithoutUndo();
            if (!closed) v.transform.localScale = new Vector3(1f, 0f, 1f);
            return gate;
        }
        var entrance = Gate("Gerbang_Masuk", new Vector3(263.6f, 0f, 0f), Art + "FX/Gate_Barricade.png", new Vector2(0f, 7f), new Vector2(0.6f, 14f), false, 0f, 3);
        // Rolling door menutup bukaan pintu pabrik (x 304,6–307,35, tinggi 3,5); collider di ambang pintu.
        var exitGate = Gate("Gerbang_Keluar", new Vector3(304.6f, 3.5f, 0f), Art + "FX/Gate_RollingDoor.png", new Vector2(0.05f, 3.5f), new Vector2(0.4f, 14f), true, 0.08f, 1);

        var chestPrefab = L<GameObject>(Root + "/Prefabs/Level/ItemChest.prefab");
        var supply = (GameObject)PrefabUtility.InstantiatePrefab(chestPrefab, s6);
        supply.name = "PetiPersediaan"; supply.transform.position = new Vector3(284f, 0f, 0f); supply.transform.localScale = new Vector3(1.25f, 1.25f, 1f);
        var sc = supply.GetComponent<ItemChest>();
        var cso = new SerializedObject(sc);
        cso.FindProperty("mode").enumValueIndex = (int)ItemChest.Mode.Supply; cso.FindProperty("chestId").stringValue = "PetiPersediaan_S6";
        cso.ApplyModifiedPropertiesWithoutUndo();
        var supplyLight = new GameObject("Cahaya"); supplyLight.transform.SetParent(supply.transform, false); supplyLight.transform.localPosition = new Vector3(0f, 0.5f, 0f);
        var sl = supplyLight.AddComponent<Light2D>(); sl.lightType = Light2D.LightType.Point; sl.pointLightOuterRadius = 2.2f; sl.pointLightInnerRadius = 0.3f;
        sl.intensity = 0.9f; sl.color = new Color(1f, 0.8f, 0.45f); sl.falloffIntensity = 0.65f;

        var exit = Object.FindAnyObjectByType<AreaExit>();
        var eso = new SerializedObject(exit); eso.FindProperty("unlocked").boolValue = false; eso.ApplyModifiedPropertiesWithoutUndo();

        var arenaGo = new GameObject("BossArena"); arenaGo.transform.SetParent(s6, false);
        var area = arenaGo.AddComponent<BoxCollider2D>(); area.isTrigger = true; area.offset = new Vector2(285f, 5f); area.size = new Vector2(38f, 10f);
        var arena = arenaGo.AddComponent<BossArena>();
        SetRefs(arena, ("boss", bruteInst.GetComponent<MutatedBrute>()), ("entranceGate", entrance), ("exitGate", exitGate), ("exit", exit),
            ("supplyChest", sc), ("timer", Object.FindAnyObjectByType<AreaTimer>()), ("cameraFollow", Object.FindAnyObjectByType<CameraFollow>()));
        log.AppendLine("Arena S6: Brute x 289, barikade x 263,6 (tertutup saat Boss Battle), rolling door x 304,6 (terangkat setelah peti persediaan dibuka), " +
                       "peti persediaan x 284 (muncul setelah Brute kalah), pemicu arena x 266–304, pintu keluar terkunci");

        log.AppendLine(BossBar(bruteInst.GetComponent<MutatedBrute>()));
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        return log.ToString();
    }
}
