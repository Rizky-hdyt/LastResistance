using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Enemies;
using LastResistance.Player;
using LastResistance.Weapons;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Sprite ronde 2 (13 Desember 2026, sprite_ronde2.zip): Rex, Zombie Man, dan Soldier dasar.
// Semua strip 1 piksel art = 1 piksel game, frame 96 × 96, kaki di baris paling bawah (BACA_DULU.txt).
// 1. Impor strip: Sprite Multiple, PPU 32, Point, tanpa kompresi. Pivot = tengah kaki pose diam frame 0, sama untuk semua
//    strip satu karakter (strip sudah disejajarkan pembuatnya).
// 2. Strip "lari bidik" dibuat dari lari_tembak_depan dengan kilatan dibuang (kilatan dari PlayerGun saat menembak).
// 3. Animator Controller Rex, Zombie Man, Soldier dasar + prefab, data karakter, ujung laras, potret HUD.
// Tembak serong dan ke atas tidak dipakai karena tembakan hanya horizontal (GDD A.4). Panjat diimpor untuk fitur tangga.
// Bisa dijalankan ulang.
public static class BuildSpriteRonde2
{
    const string Root = "Assets/_Project";
    const string RexArt = Root + "/Art/Characters/Rex/Ronde2/";
    const string ZombieArt = Root + "/Art/Enemies/Zombies/Ronde2/";
    const string SoldierArt = Root + "/Art/Enemies/Soldiers/Ronde2/";
    const int Frame = 96;

    static Texture2D Load(string path)
    {
        var t = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        t.LoadImage(File.ReadAllBytes(path));
        return t;
    }

    // Tengah kaki (rata-rata x piksel 4 baris terbawah) dan baris terbawah pada frame 0.
    static (int x, int y) FootPivot(string path)
    {
        var tex = Load(path);
        int bottom = -1;
        for (int y = 0; y < Frame && bottom < 0; y++)
            for (int x = 0; x < Frame; x++) if (tex.GetPixel(x, y).a > 0.5f) { bottom = y; break; }
        int sum = 0, n = 0;
        for (int y = bottom; y < bottom + 4; y++)
            for (int x = 0; x < Frame; x++) if (tex.GetPixel(x, y).a > 0.5f) { sum += x; n++; }
        Object.DestroyImmediate(tex);
        return (Mathf.RoundToInt(sum / (float)n), bottom);
    }

    // Tengah kepala (4 baris teratas) frame 0, untuk memeriksa apakah strip sejajar.
    static float HeadX(string path, int frameIndex = 0)
    {
        var tex = Load(path);
        int x0 = frameIndex * Frame, top = -1;
        for (int y = Frame - 1; y >= 0 && top < 0; y--)
            for (int x = x0; x < x0 + Frame; x++) if (tex.GetPixel(x, y).a > 0.5f) { top = y; break; }
        int sum = 0, n = 0;
        for (int y = top; y > top - 4; y--)
            for (int x = x0; x < x0 + Frame; x++) if (tex.GetPixel(x, y).a > 0.5f) { sum += x - x0; n++; }
        Object.DestroyImmediate(tex);
        return sum / (float)n;
    }

    static void ImportSheet(string path, string prefix, (int x, int y) pivot)
    {
        var tex = Load(path); int frames = tex.width / Frame; Object.DestroyImmediate(tex);
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Multiple;
        ti.spritePixelsPerUnit = 32;
        ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        var pv = new Vector2(pivot.x / (float)Frame, pivot.y / (float)Frame);
        var metas = new SpriteMetaData[frames];
        for (int i = 0; i < frames; i++)
            metas[i] = new SpriteMetaData { name = $"{prefix}_{i}", rect = new Rect(i * Frame, 0, Frame, Frame), alignment = (int)SpriteAlignment.Custom, pivot = pv };
#pragma warning disable 618
        ti.spritesheet = metas;
#pragma warning restore 618
        ti.SaveAndReimport();
    }

    static string Key(string file) => Path.GetFileNameWithoutExtension(file).Split(new[] { "_96x96" }, System.StringSplitOptions.None)[0];

    // Impor semua strip satu folder. Kunci strip = nama file tanpa ukuran, misalnya "rex_lari".
    static string ImportFolder(string dir, string idleKey, Dictionary<string, string> paths)
    {
        var files = Directory.GetFiles(dir, "*.png").Select(p => p.Replace('\\', '/')).ToArray();
        foreach (var f in files) paths[Key(f)] = f;
        var pivot = FootPivot(paths[idleKey]);
        var parts = new List<string>();
        foreach (var f in files)
        {
            ImportSheet(f, Key(f), pivot);
            parts.Add($"{Key(f)} kepala {HeadX(f):0.#}");
        }
        return $"pivot ({pivot.x},{pivot.y}); " + string.Join(", ", parts);
    }

    static Sprite Frm(Dictionary<string, string> paths, string key, int i) =>
        AssetDatabase.LoadAllAssetsAtPath(paths[key]).OfType<Sprite>().First(s => s.name == $"{key}_{i}");

    static AnimationClip MakeClip(string path, Dictionary<string, string> paths, string key, int[] frames, float fps, bool loop)
    {
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null) { clip = new AnimationClip(); AssetDatabase.CreateAsset(clip, path); }
        clip.frameRate = fps;
        int n = loop ? frames.Length : frames.Length + 1; // klip berulang tanpa kunci ganda di akhir (25 Desember 2026), supaya tidak tersendat
        var keys = new ObjectReferenceKeyframe[n];
        for (int i = 0; i < n; i++)
            keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = Frm(paths, key, frames[Mathf.Min(i, frames.Length - 1)]) };
        clip.ClearCurves();
        AnimationUtility.SetObjectReferenceCurve(clip, EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite"), keys);
        var st = AnimationUtility.GetAnimationClipSettings(clip); st.loopTime = loop; AnimationUtility.SetAnimationClipSettings(clip, st);
        EditorUtility.SetDirty(clip);
        return clip;
    }

    static void EnsureFolder(string dir)
    {
        if (AssetDatabase.IsValidFolder(dir)) return;
        EnsureFolder(Path.GetDirectoryName(dir).Replace('\\', '/'));
        AssetDatabase.CreateFolder(Path.GetDirectoryName(dir).Replace('\\', '/'), Path.GetFileName(dir));
    }

    // clips: (state, strip, frame, fps, loop). alias: state tambahan yang memakai klip state lain. speedStates: dikali RunSpeed.
    static AnimatorController MakeController(string dir, string name, Dictionary<string, string> paths,
        (string state, string key, int[] f, float fps, bool loop)[] clips, (string alias, string of)[] aliases = null,
        string[] speedStates = null)
    {
        EnsureFolder(dir);
        string ctrlPath = $"{dir}/{name}.controller";
        AssetDatabase.DeleteAsset(ctrlPath);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
        if (speedStates != null)
            ctrl.AddParameter(new AnimatorControllerParameter { name = "RunSpeed", type = AnimatorControllerParameterType.Float, defaultFloat = 1f });
        var sm = ctrl.layers[0].stateMachine;
        var made = new Dictionary<string, AnimationClip>();
        void Add(string state, AnimationClip clip)
        {
            var s = sm.AddState(state); s.motion = clip;
            if (state == "Idle") sm.defaultState = s;
            if (speedStates != null && speedStates.Contains(state)) { s.speedParameterActive = true; s.speedParameter = "RunSpeed"; }
        }
        foreach (var (state, key, f, fps, loop) in clips)
        {
            made[state] = MakeClip($"{dir}/{name}_{state}.anim", paths, key, f, fps, loop);
            Add(state, made[state]);
        }
        if (aliases != null) foreach (var (alias, of) in aliases) Add(alias, made[of]);
        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(ctrlPath, ImportAssetOptions.ForceUpdate);
        return AssetDatabase.LoadAssetAtPath<AnimatorController>(ctrlPath);
    }

    static int[] R(int n) => Enumerable.Range(0, n).ToArray();

    // Ujung laras: piksel paling kanan frame 0 strip tembak (sebelum kilatan), dalam tile dari pivot (menghadap kanan).
    static Vector2 Muzzle(string shotPath, (int x, int y) pivot)
    {
        var tex = Load(shotPath);
        int bx = -1, by = 0;
        for (int x = Frame - 1; x >= 0 && bx < 0; x--)
            for (int y = 0; y < Frame; y++) if (tex.GetPixel(x, y).a > 0.5f) { bx = x; by = y; break; }
        Object.DestroyImmediate(tex);
        return new Vector2((bx + 1 - pivot.x) / 32f, (by + 0.5f - pivot.y) / 32f);
    }

    // Piksel kilatan satu frame: inti terang (merah > 0,93, hijau > 0,85) lalu ditelusuri 8 arah lewat piksel terang
    // kekuningan (merah > 0,6, tidak kebiruan) paling jauh 6 px dari inti. Laras gelap memisahkan kilatan dari tangan dan wajah.
    static HashSet<Vector2Int> FlashPixels(Texture2D tex, int f)
    {
        var seeds = new List<Vector2Int>();
        for (int y = 0; y < Frame; y++)
            for (int x = 0; x < Frame; x++)
            {
                var c = tex.GetPixel(f * Frame + x, y);
                if (c.a > 0.5f && c.r > 0.93f && c.g > 0.85f) seeds.Add(new Vector2Int(x, y));
            }
        // Hanya gugus inti terbesar (piksel terang lain di badan, misalnya kilau, bukan kilatan).
        var groups = new List<List<Vector2Int>>();
        foreach (var s in seeds)
        {
            var near = groups.Where(g => g.Any(q => (q - s).sqrMagnitude <= 9)).ToList();
            var merged = new List<Vector2Int> { s };
            foreach (var g in near) { merged.AddRange(g); groups.Remove(g); }
            groups.Add(merged);
        }
        seeds = groups.OrderByDescending(g => g.Count).FirstOrDefault() ?? new List<Vector2Int>();
        var found = new HashSet<Vector2Int>();
        var stack = new Stack<Vector2Int>(seeds);
        while (stack.Count > 0)
        {
            var q = stack.Pop();
            if (q.x < 0 || q.y < 0 || q.x >= Frame || q.y >= Frame || found.Contains(q)) continue;
            var c = tex.GetPixel(f * Frame + q.x, q.y);
            if (c.a <= 0.1f || c.r <= 0.6f || c.r < c.b) continue;
            if (seeds.Min(s => (s - q).sqrMagnitude) > 36) continue;
            found.Add(q);
            for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) if (dx != 0 || dy != 0) stack.Push(new Vector2Int(q.x + dx, q.y + dy));
        }
        return found;
    }

    // Strip lari bidik: salinan strip lari tembak, kilatan di frame genap dibuang (kilatan dari PlayerGun saat menembak).
    static string MakeRunAim(string src, string dstKey, StringBuilder log)
    {
        var tex = Load(src);
        var removed = new List<int>();
        int frames = tex.width / Frame;
        for (int f = 0; f < frames; f++)
        {
            var flash = FlashPixels(tex, f);
            foreach (var q in flash) tex.SetPixel(f * Frame + q.x, q.y, Color.clear);
            removed.Add(flash.Count);
        }
        tex.Apply();
        string dst = RexArt + dstKey + "_96x96_8frame.png";
        File.WriteAllBytes(dst, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(dst, ImportAssetOptions.ForceUpdate);
        log.AppendLine($"{dstKey}: piksel kilatan dibuang per frame: " + string.Join(" ", removed));
        return dst;
    }

    // Ujung laras satu pose = piksel kilatan paling dekat ke badan (dot terkecil dengan arah tembak), dalam tile dari pivot
    // (menghadap kanan).
    static Vector2 FlashMuzzle(string sheet, int frame, Vector2 dir, (int x, int y) pivot)
    {
        var tex = Load(sheet);
        var flash = FlashPixels(tex, frame);
        Object.DestroyImmediate(tex);
        if (flash.Count == 0) return Vector2.zero;
        var start = flash.OrderBy(q => Vector2.Dot(q, dir)).First();
        return new Vector2((start.x + 0.5f - pivot.x) / 32f, (start.y + 0.5f - pivot.y) / 32f);
    }

    // Potret kepala 24 × 24 untuk HUD, ditimpa di file lama agar GUID dan pengaturan impor tetap.
    static void HudPortrait(Sprite portrait, string outPath, StringBuilder log)
    {
        var src = Load(AssetDatabase.GetAssetPath(portrait.texture));
        var r = portrait.rect;
        int x0 = (int)r.x, w = (int)r.width, h = (int)r.height, y0 = (int)r.y;
        int top = -1;
        for (int y = y0 + h - 1; y >= y0 && top < 0; y--) for (int x = x0; x < x0 + w; x++) if (src.GetPixel(x, y).a > 0.5f) { top = y; break; }
        // Tengah kepala = tengah piksel kulit/rambut di 10 baris teratas, tanpa pipa tas punggung (abu-abu di kiri).
        float sx = 0; int n = 0;
        for (int y = top; y > top - 10; y--)
            for (int x = x0; x < x0 + w; x++)
            {
                var c = src.GetPixel(x, y);
                if (c.a > 0.5f && c.r > c.b + 0.08f) { sx += x; n++; }
            }
        int cx = n > 0 ? Mathf.RoundToInt(sx / n) : x0 + w / 2;
        var crop = new Texture2D(24, 24, TextureFormat.RGBA32, false);
        for (int yy = 0; yy < 24; yy++)
            for (int xx = 0; xx < 24; xx++)
            {
                int sxp = cx - 12 + xx, syp = top + 2 - 23 + yy;
                var c = sxp >= x0 && sxp < x0 + w && syp >= y0 && syp < y0 + h ? src.GetPixel(sxp, syp) : Color.clear;
                crop.SetPixel(xx, yy, c.a > 0.1f ? c : Color.clear);
            }
        crop.Apply();
        File.WriteAllBytes(outPath, crop.EncodeToPNG());
        Object.DestroyImmediate(src); Object.DestroyImmediate(crop);
        AssetDatabase.ImportAsset(outPath, ImportAssetOptions.ForceUpdate);
        log.AppendLine($"Potret HUD: {outPath} (tengah kepala x {cx - x0})");
    }

    public static string Run()
    {
        var log = new StringBuilder();
        AssetDatabase.Refresh();

        // ---------- 1. Impor ----------
        var rex = new Dictionary<string, string>();
        var zom = new Dictionary<string, string>();
        var sol = new Dictionary<string, string>();
        log.AppendLine("Rex: " + ImportFolder(RexArt.TrimEnd('/'), "rex_diam", rex));
        // Lari tembak 4 arah (revisi 13 Desember 2026: tembakan ke atas dan bawah).
        foreach (var (srcKey, dstKey) in new[] { ("rex_lari_tembak_depan", "rex_lari_bidik"), ("rex_lari_tembak_serong_atas", "rex_lari_bidik_serong_atas"),
                     ("rex_lari_tembak_atas", "rex_lari_bidik_atas"), ("rex_lari_tembak_serong_bawah", "rex_lari_bidik_serong_bawah") })
        {
            rex[dstKey] = MakeRunAim(rex[srcKey], dstKey, log);
            ImportSheet(rex[dstKey], dstKey, FootPivot(rex["rex_diam"]));
        }
        log.AppendLine("Zombie: " + ImportFolder(ZombieArt.TrimEnd('/'), "zombie_diam", zom));
        log.AppendLine("Soldier: " + ImportFolder(SoldierArt.TrimEnd('/'), "soldier_diam", sol));
        var rexPivot = FootPivot(rex["rex_diam"]);
        var solPivot = FootPivot(sol["soldier_diam"]);

        // ---------- 2. Rex ----------
        // Kecepatan mengikuti Art & Audio Guide 2.1 (idle 6, lari 12, lompat 10, jatuh 8). Klip yang punya durasi di data
        // dihitung dari datanya: popor 6 frame dalam jeda melee, tembak dalam jeda tembak shotgun, bangun 0,6 s, jongkok medkit 0,6 s.
        var shotguns = new[] { "Common", "Uncommon", "Rare" }
            .Select(r => AssetDatabase.LoadAssetAtPath<RangedWeaponData>($"{Root}/Data/Weapon_Shotgun_{r}.asset")).ToArray();
        var rexData = AssetDatabase.LoadAssetAtPath<CharacterData>(Root + "/Data/Character_Rex.asset");
        var pdata = AssetDatabase.FindAssets("t:PlayerData").Select(g => AssetDatabase.LoadAssetAtPath<PlayerData>(AssetDatabase.GUIDToAssetPath(g))).First();
        float meleeCd = rexData.melee != null ? rexData.melee.cooldown : 0.4f;
        float shotInt = shotguns[0].fireInterval;
        var rexClips = new (string state, string key, int[] f, float fps, bool loop)[]
        {
            ("Idle", "rex_diam", R(4), 6f, true),
            ("Run", "rex_lari", R(8), 12f, true),
            ("Jump", "rex_lompat", new[] { 1, 2, 3 }, 12f, false),
            ("Fall", "rex_lompat", new[] { 4, 5, 6, 5 }, 10f, true),
            ("Melee", "rex_pukul_popor", R(6), 6f / meleeCd, false),
            ("Hit", "rex_kena_mati", new[] { 0, 1 }, 10f, false),
            ("Death", "rex_kena_mati", R(8), 10f, false),
            ("Rise", "rex_kena_mati", new[] { 7, 6, 5, 4, 2, 0 }, 6f / pdata.respawnRiseDuration, false),
            ("Medkit", "rex_lompat", new[] { 0, 0, 0, 0, 0, 0 }, 6f / pdata.medkitKneelDuration, false), // jongkok (tidak ada animasi medkit)
            ("Grenade", "rex_pukul_popor", new[] { 1, 2, 3 }, 10f, false),                              // ayunan lengan (tidak ada animasi granat)
            ("Shot", "rex_tembak", new[] { 1, 2, 3, 3, 3, 3, 3, 3 }, 8f / shotInt, false),               // kilatan langsung saat menembak
            ("Reload", "rex_isi_peluru", new[] { 0, 1, 2, 3, 2, 1 }, 6f, true),
            ("RunShot", "rex_lari_bidik", R(8), 12f, true),
            // Tembak 5 arah: frame kilatan dulu, lalu pose membidik ditahan sepanjang jeda tembak. Urutan sheet tembak 4 arah:
            // 0–1 serong atas, 2–3 atas, 4–5 serong bawah, 6–7 bawah sambil melompat (frame pertama membidik, kedua menembak).
            ("ShotUpDiag", "rex_tembak_4arah", new[] { 1, 0, 0, 0, 0, 0, 0, 0 }, 8f / shotInt, false),
            ("ShotUp", "rex_tembak_4arah", new[] { 3, 2, 2, 2, 2, 2, 2, 2 }, 8f / shotInt, false),
            ("ShotDownDiag", "rex_tembak_4arah", new[] { 5, 4, 4, 4, 4, 4, 4, 4 }, 8f / shotInt, false),
            ("ShotDown", "rex_tembak_4arah", new[] { 7, 6, 6, 6, 6, 6, 6, 6 }, 8f / shotInt, false),
            // Membidik di udara (tanpa kilatan) dan lari sambil membidik 3 arah lain.
            ("AimFwd", "rex_tembak", new[] { 0 }, 1f, true),
            ("AimUpDiag", "rex_tembak_4arah", new[] { 0 }, 1f, true),
            ("AimUp", "rex_tembak_4arah", new[] { 2 }, 1f, true),
            ("AimDownDiag", "rex_tembak_4arah", new[] { 4 }, 1f, true),
            ("AimDown", "rex_tembak_4arah", new[] { 6 }, 1f, true),
            ("RunShotUpDiag", "rex_lari_bidik_serong_atas", R(8), 12f, true),
            ("RunShotUp", "rex_lari_bidik_atas", R(8), 12f, true),
            ("RunShotDownDiag", "rex_lari_bidik_serong_bawah", R(8), 12f, true),
            ("Climb", "rex_panjat", R(4), 8f, true),                                                     // untuk tangga (belum dibuat)
        };
        var rexCtrl = MakeController(Root + "/Animations/Rex/Ronde2", "Rex_R2", rex, rexClips,
            new[] { ("GunIdle", "Idle"), ("GunRun", "Run"), ("GunJump", "Jump"), ("GunFall", "Fall") },
            new[] { "Run", "GunRun", "RunShot", "RunShotUpDiag", "RunShotUp", "RunShotDownDiag", "Climb" });
        float Len(string s) { var c = rexClips.First(x => x.state == s); return c.f.Length / c.fps; }
        log.AppendLine("Animasi Rex: " + string.Join(", ", rexClips.Select(c => $"{c.state} {c.f.Length}f@{c.fps:0.#}")));

        // Ujung laras 5 pose (PlayerGun.AimPose: 0 atas, 1 serong atas, 2 depan, 3 serong bawah, 4 bawah) dari frame kilatan.
        var d45 = new Vector2(1f, 1f).normalized;
        var muzzles = new[]
        {
            FlashMuzzle(rex["rex_tembak_4arah"], 3, Vector2.up, rexPivot),
            FlashMuzzle(rex["rex_tembak_4arah"], 1, d45, rexPivot),
            FlashMuzzle(rex["rex_tembak"], 1, Vector2.right, rexPivot),
            FlashMuzzle(rex["rex_tembak_4arah"], 5, new Vector2(1f, -1f).normalized, rexPivot),
            FlashMuzzle(rex["rex_tembak_4arah"], 7, Vector2.down, rexPivot),
        };
        foreach (var w in shotguns.Concat(rexData.weaponLevels).Where(x => x != null).Distinct()) // senjata Rex (rifle sejak 13 Des malam)
        {
            w.aimMuzzles = (Vector2[])muzzles.Clone();
            EditorUtility.SetDirty(w);
        }
        log.AppendLine("Ujung laras Rex per pose (tile dari kaki): " + string.Join(", ", muzzles.Select(m => $"({m.x:0.##}, {m.y:0.##})")));

        rexData.animator = rexCtrl;
        rexData.hitAnimDuration = Len("Hit");
        rexData.grenadeAnimDuration = Len("Grenade");
        rexData.portrait = Frm(rex, "rex_diam", 0);
        EditorUtility.SetDirty(rexData);
        if (rexData.hudPortrait != null) HudPortrait(rexData.portrait, AssetDatabase.GetAssetPath(rexData.hudPortrait), log);

        const string playerPath = Root + "/Prefabs/Player_Rex.prefab";
        var root = PrefabUtility.LoadPrefabContents(playerPath);
        var visual = root.transform.Find("Visual");
        visual.GetComponent<SpriteRenderer>().sprite = Frm(rex, "rex_diam", 0);
        visual.GetComponent<Animator>().runtimeAnimatorController = rexCtrl;
        var pa = new SerializedObject(root.GetComponent<PlayerAnimator>());
        pa.FindProperty("fullBodyGun").boolValue = true;
        pa.FindProperty("hitDuration").floatValue = Len("Hit");
        pa.FindProperty("grenadeDuration").floatValue = Len("Grenade");
        pa.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.SaveAsPrefabAsset(root, playerPath);
        PrefabUtility.UnloadPrefabContents(root);

        // ---------- 3. Zombie Man ----------
        // Tanda serangan = serang frame 0–1 selama telegraphTime, terjangan = frame 2–4 selama lungeDuration (GDD 5.1).
        var zd = AssetDatabase.LoadAssetAtPath<ZombieData>(Root + "/Data/Enemy_ZombieMan.asset");
        var zctrl = MakeController(Root + "/Animations/Zombie/Ronde2", "ZombieMan_R2", zom, new (string, string, int[], float, bool)[]
        {
            ("Idle", "zombie_diam", R(4), 6f, true),
            ("Walk", "zombie_jalan", R(8), 10f, true),
            ("Telegraph", "zombie_serang", new[] { 0, 1 }, 2f / zd.telegraphTime, false),
            ("Lunge", "zombie_serang", new[] { 2, 3, 4 }, 3f / zd.lungeDuration, false),
            ("Death", "zombie_kena_mati", R(8), 10f, false),
        });
        const string zPath = Root + "/Prefabs/Enemies/Zombie_Man.prefab";
        var zroot = PrefabUtility.LoadPrefabContents(zPath);
        var zvis = zroot.transform.Find("Visual");
        zvis.GetComponent<SpriteRenderer>().sprite = Frm(zom, "zombie_diam", 0);
        zvis.GetComponent<Animator>().runtimeAnimatorController = zctrl;
        PrefabUtility.SaveAsPrefabAsset(zroot, zPath);
        PrefabUtility.UnloadPrefabContents(zroot);
        log.AppendLine("Zombie_Man: Idle, Walk, Telegraph, Lunge, Death");

        // ---------- 4. Soldier dasar ----------
        // Siaga dan membidik = tembak frame 0 (senapan lurus), tembak frame 1–3 selama shootPoseTime, radio = diam (tidak ada
        // animasi radio), terkena serangan = kena_mati frame 0–1.
        var sdata = AssetDatabase.LoadAssetAtPath<SoldierData>(Root + "/Data/Enemy_Soldier_RuinedCity.asset");
        var sctrl = MakeController(Root + "/Animations/Soldier/Ronde2", "Soldier_R2", sol, new (string, string, int[], float, bool)[]
        {
            ("Idle", "soldier_diam", R(4), 6f, true),
            ("Walk", "soldier_jalan", R(8), 10f, true),
            ("Alert", "soldier_tembak", new[] { 0 }, 1f, true),
            ("Aim", "soldier_tembak", new[] { 0 }, 1f, true),
            ("Shoot", "soldier_tembak", new[] { 1, 2, 3 }, 3f / sdata.shootPoseTime, false),
            ("Hurt", "soldier_kena_mati", new[] { 0, 1 }, 12f, false),
            ("Radio", "soldier_diam", R(4), 6f, true),
            ("Death", "soldier_kena_mati", R(8), 10f, false),
        });
        var smuzzle = Muzzle(sol["soldier_tembak"], solPivot);
        const string sPath = Root + "/Prefabs/Enemies/Soldier.prefab";
        var sroot = PrefabUtility.LoadPrefabContents(sPath);
        var svis = sroot.transform.Find("Visual");
        svis.GetComponent<SpriteRenderer>().sprite = Frm(sol, "soldier_diam", 0);
        svis.GetComponent<Animator>().runtimeAnimatorController = sctrl;
        var sm = sroot.GetComponentsInChildren<Transform>(true).First(t => t.name == "Muzzle");
        sm.localPosition = new Vector3(smuzzle.x, smuzzle.y, 0f);
        PrefabUtility.SaveAsPrefabAsset(sroot, sPath);
        PrefabUtility.UnloadPrefabContents(sroot);
        log.AppendLine($"Soldier: ujung laras ({smuzzle.x:0.###}, {smuzzle.y:0.###}) tile dari kaki");

        AssetDatabase.SaveAssets();
        return log.ToString();
    }

    // Pembaruan cepat khusus sheet lompat & jatuh Rex (rex_lompat_96x96_7frame.png) tanpa menyentuh Zombie/Soldier/muzzle.
    public static string UpdateRexJump()
    {
        AssetDatabase.Refresh();
        var idlePath = RexArt + "rex_diam_96x96_4frame.png";
        var jumpPath = Directory.GetFiles(RexArt.TrimEnd('/'), "rex_lompat_96x96*.png").Select(p => p.Replace('\\', '/')).First();
        var pivot = FootPivot(idlePath);
        ImportSheet(jumpPath, "rex_lompat", pivot);
        var paths = new Dictionary<string, string> { ["rex_lompat"] = jumpPath };
        var pdata = AssetDatabase.FindAssets("t:PlayerData").Select(g => AssetDatabase.LoadAssetAtPath<PlayerData>(AssetDatabase.GUIDToAssetPath(g))).First();
        string animDir = Root + "/Animations/Rex/Ronde2";
        MakeClip($"{animDir}/Rex_R2_Jump.anim", paths, "rex_lompat", new[] { 1, 2, 3 }, 12f, false);
        MakeClip($"{animDir}/Rex_R2_Fall.anim", paths, "rex_lompat", new[] { 4, 5, 6, 5 }, 10f, true);
        MakeClip($"{animDir}/Rex_R2_Medkit.anim", paths, "rex_lompat", new[] { 0, 0, 0, 0, 0, 0 }, 6f / pdata.medkitKneelDuration, false);
        AssetDatabase.SaveAssets();
        return $"OK UpdateRexJump: {jumpPath} pivot=({pivot.x},{pivot.y}) Jump=[1,2,3]@12fps Fall=[4,5,6,5]@10fps(loop) Medkit=[0]@kneel";
    }
}
