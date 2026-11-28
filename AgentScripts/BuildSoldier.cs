using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Enemies;
using LastResistance.Level;
using LastResistance.Player;
using LastResistance.UI;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Dominion Soldier (GDD 5.1, Tabel Data 6, Art & Audio Guide 3): data Ruined City, sprite peluru/kilau bidik/pintu
// menyala, animasi, prefab peluru dan Soldier, serta panel petunjuk sekali tampil (GDD 6.5) di HUD Level1.
// Penempatan di level dilakukan BuildRuinedCityLayout. Jalankan sesudah ProcessSoldierSprites.
public static class BuildSoldier
{
    const string Root = "Assets/_Project";
    const string ScenePath = Root + "/Scenes/Level1_RuinedCity.unity";
    const string Sprites = Root + "/Art/Enemies/Soldier/Prototype64/";
    const string AnimDir = Root + "/Animations/Soldier/";
    const string VfxDir = Root + "/Art/VFX/Prototype32/";
    const string DoorDir = Root + "/Art/Environment/RuinedCity/Pixel/Building/";
    const int GroundLayer = 6, EnemyLayer = 8;

    // Kecepatan frame (USULAN; Art & Audio Guide 3 hanya menyebut daftar animasi).
    static readonly (string state, string prefix, int[] frames, float fps, bool loop)[] Clips =
    {
        ("Idle", "Idle", new[] { 0, 1, 2, 3 }, 5f, true),
        ("Walk", "Walk", new[] { 0, 1, 2, 3, 4, 5 }, 8f, true),   // patroli 2 tile/detik: satu siklus 0,75 s
        ("Alert", "Alert", new[] { 0 }, 1f, true),                  // siaga di antara tembakan
        ("Aim", "Aim", new[] { 0 }, 1f, true),                      // tanda 0,4 s sebelum menembak
        ("Shoot", "Shoot", new[] { 0 }, 1f, true),                  // hentakan tembak
        ("Hurt", "Hurt", new[] { 0 }, 1f, true),
        ("Radio", "Radio", new[] { 0, 1, 2, 1 }, 4f, true),          // memegang radio (GDD 5.1 tanda)
        ("Death", "Death", new[] { 0, 1, 2, 3, 4 }, 10f, false),
    };

    static void SetRefs(Object target, params (string prop, Object value)[] refs)
    {
        var so = new SerializedObject(target);
        foreach (var (prop, value) in refs) so.FindProperty(prop).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ---------- Gambar kecil buatan (piksel) ----------
    static void SavePng(string path, int w, int h, System.Func<int, int, Color32> pixel, Vector2 pivot)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) tex.SetPixel(x, y, pixel(x, y)); // y dari bawah
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path);
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = 32; ti.filterMode = FilterMode.Point; ti.textureCompression = TextureImporterCompression.Uncompressed; ti.mipmapEnabled = false;
        var s = new TextureImporterSettings(); ti.ReadTextureSettings(s);
        s.spriteMeshType = SpriteMeshType.FullRect; s.spriteAlignment = (int)SpriteAlignment.Custom; s.spritePivot = pivot;
        ti.SetTextureSettings(s); ti.SaveAndReimport();
    }

    static Color32 C(int r, int g, int b, int a = 255) => new Color32((byte)r, (byte)g, (byte)b, (byte)a);

    static void MakeArt(StringBuilder log)
    {
        // Peluru Soldier: pelacak merah Dominion 8 × 3 px, ujung depan putih panas (menghadap kanan).
        string[] bullet = { "..1122w.", "0122oWWW", "..1122w." };
        SavePng(VfxDir + "EnemyBullet.png", 8, 3, (x, y) =>
        {
            char ch = bullet[2 - y][x];
            return ch switch { '0' => C(130, 20, 20, 150), '1' => C(200, 40, 30), '2' => C(255, 90, 50), 'o' => C(255, 170, 90), 'w' => C(255, 230, 190), 'W' => C(255, 255, 240), _ => C(0, 0, 0, 0) };
        }, new Vector2(0.5f, 0.5f));

        // Kilau bidik: bintang merah 5 × 5 px di laras selama tanda 0,4 detik (usulan tampilan).
        SavePng(VfxDir + "AimGlint.png", 5, 5, (x, y) =>
        {
            int dx = Mathf.Abs(x - 2), dy = Mathf.Abs(y - 2);
            if (dx == 0 && dy == 0) return C(255, 255, 255);
            if (dx + dy == 1) return C(255, 120, 100);
            if ((dx == 0 || dy == 0) && dx + dy == 2) return C(220, 40, 30, 200);
            return C(0, 0, 0, 0);
        }, new Vector2(0.5f, 0.5f));

        // Bagian dalam pintu Door_Ruined (64 × 96 px, pivot kiri bawah) saat menyala: lampu darurat merah-jingga dari dalam
        // gedung, paling terang di lantai tengah, gelap di tepi kusen. Hanya lubang pintu (x 10–53, y 0–58) yang diisi.
        SavePng(DoorDir + "Door_Inside_Lit.png", 64, 96, (x, y) =>
        {
            if (x < 10 || x > 53 || y > 58) return C(0, 0, 0, 0);
            float u = (x - 10) / 43f, v = y / 58f;
            float across = 1f - Mathf.Pow(Mathf.Abs(u - 0.5f) * 2f, 1.6f);           // terang di tengah
            float floor = Mathf.Pow(1f - v, 1.3f);                                    // terang di bawah
            float edge = Mathf.Clamp01(Mathf.Min(x - 10, 53 - x) / 4f);               // bayangan kusen
            float top = Mathf.Clamp01((58 - y) / 6f);                                 // bayangan di bawah papan atas
            float k = Mathf.Clamp01((0.25f + 0.75f * floor) * (0.35f + 0.65f * across) * edge * top);
            k = Mathf.Round(k * 6f) / 6f;                                             // tingkat warna pixel art
            var dark = new Color(0.10f, 0.04f, 0.04f); var lit = new Color(0.95f, 0.45f, 0.22f);
            var c = Color.Lerp(dark, lit, k);
            return (Color32)new Color(c.r, c.g, c.b, 1f);
        }, Vector2.zero);

        // Cahaya pintu di tanah: elips jingga lembut 160 × 40 px (5 × 1,25 tile), pivot di tengah ambang pintu.
        SavePng(DoorDir + "Door_LightSpill_Red.png", 160, 40, (x, y) =>
        {
            float ex = (x - 79.5f) / 80f, ey = (y - 14f) / 16f;
            float d = Mathf.Sqrt(ex * ex + ey * ey);
            float a = Mathf.Clamp01(1f - d);
            a = Mathf.Round(a * a * 5f) / 5f * 0.5f;
            return a <= 0f ? C(0, 0, 0, 0) : (Color32)new Color(1f, 0.5f, 0.25f, a);
        }, new Vector2(0.5f, 14f / 40f));
        log.AppendLine("Gambar: EnemyBullet 8×3, AimGlint 5×5, Door_Inside_Lit 64×96, Door_LightSpill_Red 160×40");
    }

    // Ujung laras di frame membidik: kolom terisi paling kanan, tinggi rata-rata piksel di kolom itu (unit lokal dari pivot).
    static Vector2 MuzzleFromSprite(Sprite s)
    {
        var tex = new Texture2D(2, 2); tex.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(s)));
        int right = -1; float ySum = 0; int n = 0;
        for (int x = tex.width - 1; x >= 0 && right < 0; x--)
            for (int y = 0; y < tex.height; y++) if (tex.GetPixel(x, y).a > 0.5f) { right = x; ySum += y; n++; }
        Object.DestroyImmediate(tex);
        Vector2 pivotPx = s.pivot;
        return new Vector2((right + 1 - pivotPx.x) / 32f, (ySum / Mathf.Max(1, n) + 0.5f - pivotPx.y) / 32f);
    }

    public static string Run()
    {
        var log = new StringBuilder();
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single); // dibuka dulu sebelum memuat aset (lihat BuildRuinedCityReskin)

        // Data Ruined City (Tabel Data 6, GDD 5.1) + usulan.
        string dataPath = Root + "/Data/Enemy_Soldier_RuinedCity.asset";
        var data = AssetDatabase.LoadAssetAtPath<SoldierData>(dataPath);
        if (data == null) { data = ScriptableObject.CreateInstance<SoldierData>(); AssetDatabase.CreateAsset(data, dataPath); }
        data.hpMultiplier = 1f; data.patrolSpeed = 2f; data.sightRange = 12f; data.bulletSpeed = 6f; data.telegraphTime = 0.4f; data.fireInterval = 2f;
        data.callDelay = 3f; data.radioTime = 1.5f; data.reinforcementCount = 5; data.maxReinforcementsOnScreen = 3;
        data.bulletRange = 14f; data.maxAimAngle = 35f; data.patrolDistance = 2f; data.patrolPause = 1f; data.loseSightDelay = 1.5f;
        data.reinforcementInterval = 1.2f; data.emergeFadeTime = 0.6f; data.doorMinAhead = 3f; data.doorMaxDistance = 16f;
        data.hitFlashTime = 0.1f; data.hurtTime = 0.2f; data.shootPoseTime = 0.15f; data.corpseTime = 2f;
        EditorUtility.SetDirty(data);
        log.AppendLine("Enemy_Soldier_RuinedCity: Tabel Data 6 (patroli 2, pandang 12, peluru 6, tanda 0,4, jeda 2; radio 3 + 1,5 s; bantuan 5, maks 3) + usulan");

        MakeArt(log);

        // Animasi
        if (!AssetDatabase.IsValidFolder(Root + "/Animations/Soldier")) AssetDatabase.CreateFolder(Root + "/Animations", "Soldier");
        string ctrlPath = AnimDir + "Soldier.controller";
        AssetDatabase.DeleteAsset(ctrlPath);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
        var sm = ctrl.layers[0].stateMachine;
        foreach (var (state, prefix, frames, fps, loop) in Clips)
        {
            string clipPath = AnimDir + "Soldier_" + state + ".anim";
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
            if (clip == null) { clip = new AnimationClip(); AssetDatabase.CreateAsset(clip, clipPath); }
            clip.frameRate = fps;
            var keys = new ObjectReferenceKeyframe[frames.Length + 1];
            for (int i = 0; i <= frames.Length; i++)
                keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = AssetDatabase.LoadAssetAtPath<Sprite>($"{Sprites}Soldier_{prefix}_{frames[Mathf.Min(i, frames.Length - 1)]}.png") };
            AnimationUtility.SetObjectReferenceCurve(clip, EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite"), keys);
            var st = AnimationUtility.GetAnimationClipSettings(clip); st.loopTime = loop; AnimationUtility.SetAnimationClipSettings(clip, st);
            EditorUtility.SetDirty(clip);
            var s = sm.AddState(state); s.motion = clip;
            if (state == "Idle") sm.defaultState = s;
        }
        log.AppendLine("Animasi Soldier: " + string.Join(", ", Clips.Select(c => $"{c.state} {c.frames.Length}f@{c.fps}")));

        // Sprite yang memancarkan cahaya (peluru, kilau bidik, kilatan moncong) tidak ikut diredupkan malam (unlit).
        var unlitGuid = AssetDatabase.FindAssets("Sprite-Unlit-Default t:Material").FirstOrDefault();
        var unlit = unlitGuid != null ? AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(unlitGuid)) : null;

        // Prefab peluru
        var bulletGo = new GameObject("EnemyBullet_Soldier");
        var bsr = bulletGo.AddComponent<SpriteRenderer>();
        bsr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(VfxDir + "EnemyBullet.png");
        bsr.sortingOrder = 12;
        if (unlit != null) bsr.sharedMaterial = unlit;
        bulletGo.AddComponent<EnemyBullet>();
        var bulletPrefab = PrefabUtility.SaveAsPrefabAsset(bulletGo, Root + "/Prefabs/Enemies/EnemyBullet_Soldier.prefab");
        Object.DestroyImmediate(bulletGo);

        // Prefab Soldier (tinggi 2 tile, GDD 7.2)
        var playerData = AssetDatabase.LoadAssetAtPath<PlayerData>(Root + "/Data/PlayerData.asset");
        var go = new GameObject("Soldier") { layer = EnemyLayer };
        var body = go.AddComponent<Rigidbody2D>();
        body.freezeRotation = true;
        body.gravityScale = playerData.JumpGravity / Mathf.Abs(Physics2D.gravity.y); // gravitasi sama dengan pemain
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.sleepMode = RigidbodySleepMode2D.NeverSleep;
        body.sharedMaterial = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(Root + "/Settings/NoFriction.physicsMaterial2D");
        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.8f, 1.9f); col.offset = new Vector2(0f, 0.97f); // kaki di pivot
        var trig = go.AddComponent<BoxCollider2D>();
        trig.isTrigger = true; trig.size = new Vector2(0.7f, 1.8f); trig.offset = new Vector2(0f, 0.92f);

        var visual = new GameObject("Visual") { layer = EnemyLayer };
        visual.transform.SetParent(go.transform, false);
        var sr = visual.AddComponent<SpriteRenderer>();
        var aimSprite = AssetDatabase.LoadAssetAtPath<Sprite>(Sprites + "Soldier_Aim_0.png");
        sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Sprites + "Soldier_Idle_0.png");
        sr.sortingOrder = 9;
        var anim = visual.AddComponent<Animator>();
        anim.runtimeAnimatorController = ctrl;

        var muzzlePos = MuzzleFromSprite(aimSprite);
        var muzzle = new GameObject("Muzzle");
        muzzle.transform.SetParent(visual.transform, false);
        muzzle.transform.localPosition = muzzlePos;
        var flash = new GameObject("MuzzleFlash").AddComponent<SpriteRenderer>();
        flash.transform.SetParent(muzzle.transform, false);
        flash.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(VfxDir + "MuzzleFlash.png");
        flash.sortingOrder = 12; flash.color = new Color(1f, 0.75f, 0.6f); flash.enabled = false;
        var glint = new GameObject("KilauBidik").AddComponent<SpriteRenderer>();
        glint.transform.SetParent(muzzle.transform, false);
        glint.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(VfxDir + "AimGlint.png");
        glint.sortingOrder = 13; glint.enabled = false;
        if (unlit != null) { flash.sharedMaterial = unlit; glint.sharedMaterial = unlit; }

        var radio = go.AddComponent<AudioSource>();
        radio.playOnAwake = false; radio.spatialBlend = 0f; radio.loop = false;

        var soldier = go.AddComponent<Soldier>();
        SetRefs(soldier, ("data", data), ("bodyCollider", col), ("contactTrigger", trig), ("visual", visual.transform), ("sprite", sr), ("animator", anim),
            ("muzzle", muzzle.transform), ("muzzleFlash", flash), ("aimGlint", glint), ("bulletPrefab", bulletPrefab.GetComponent<EnemyBullet>()),
            ("radioVoice", radio));
        var so = new SerializedObject(soldier); so.FindProperty("sightBlockers").intValue = 1 << GroundLayer; so.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.SaveAsPrefabAsset(go, Root + "/Prefabs/Enemies/Soldier.prefab");
        Object.DestroyImmediate(go);
        log.AppendLine($"Prefab: Enemies/Soldier (collider 0,8 × 1,9, trigger sentuhan, laras di {muzzlePos.x:0.00}, {muzzlePos.y:0.00}) + EnemyBullet_Soldier");

        // Panel petunjuk sekali tampil (GDD 6.5) di HUD.
        var scene = EditorSceneManager.GetActiveScene();
        var hudT = GameObject.Find("UI").transform.Find("HUD");
        var old = hudT.Find("Petunjuk"); if (old != null) Object.DestroyImmediate(old.gameObject);
        var font = AssetDatabase.LoadAssetAtPath<Font>(Root + "/Art/UI/Fonts/LR_Pixel.fontsettings");
        var panel = new GameObject("Petunjuk", typeof(RectTransform)); panel.transform.SetParent(hudT, false);
        var prt = (RectTransform)panel.transform;
        prt.anchorMin = prt.anchorMax = new Vector2(0.5f, 1f); prt.pivot = new Vector2(0.5f, 1f); prt.anchoredPosition = new Vector2(0f, -48f); prt.sizeDelta = new Vector2(250f, 19f);
        var group = panel.AddComponent<CanvasGroup>(); group.alpha = 0f; group.blocksRaycasts = false; group.interactable = false;
        var plate = panel.AddComponent<Image>();
        plate.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/UI/Skin/Hud/Hud_Plate.png"); plate.type = Image.Type.Sliced;
        plate.pixelsPerUnitMultiplier = 100f / 32f; plate.raycastTarget = false; plate.color = new Color(1f, 0.85f, 0.8f);
        var textGo = new GameObject("Teks", typeof(RectTransform)); textGo.transform.SetParent(panel.transform, false);
        var trt = (RectTransform)textGo.transform; trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one; trt.sizeDelta = Vector2.zero; trt.anchoredPosition = new Vector2(0f, 0f);
        var text = textGo.AddComponent<Text>();
        text.font = font; text.fontSize = font.fontSize; text.alignment = TextAnchor.MiddleCenter; text.color = new Color(1f, 0.82f, 0.55f);
        text.horizontalOverflow = HorizontalWrapMode.Overflow; text.verticalOverflow = VerticalWrapMode.Overflow; text.raycastTarget = false;
        text.text = "Kalahkan Soldier sebelum bantuan datang!";
        textGo.AddComponent<Shadow>().effectDistance = new Vector2(1, -1);
        var banner = panel.AddComponent<HintBanner>();
        SetRefs(banner, ("group", group), ("label", text));
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        log.AppendLine("HUD: panel Petunjuk (tengah atas, memudar) untuk \"Kalahkan Soldier sebelum bantuan datang!\"");
        return log.ToString();
    }
}
