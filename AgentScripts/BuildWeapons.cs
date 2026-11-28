using System;
using System.IO;
using System.Text;
using LastResistance.Core;
using LastResistance.Health;
using LastResistance.Player;
using LastResistance.UI;
using LastResistance.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// Senjata tambahan (GDD 4.1, Tabel Data 3 dan 4): data rifle dan shotgun Common, lengan Rex per senjata, prefab pickup
// senjata, granat (data, prefab, ledakan), PlayerGrenade di Rex, dan jumlah granat di HUD (GDD 6.5 kanan bawah).
// Jalankan sesudah ProcessWeaponSprites, AddWeaponActions, dan BuildAudio. Peti senjata dipasang BuildRuinedCityLayout.
public static class BuildWeapons
{
    const string Root = "Assets/_Project";
    const string ScenePath = Root + "/Scenes/Level1_RuinedCity.unity";
    const string PlayerPrefab = Root + "/Prefabs/Player_Rex.prefab";
    const string Wpn = Root + "/Art/Weapons/Prototype32/";
    const string Vfx = Root + "/Art/VFX/Prototype32/";
    const string Icons = Root + "/Art/UI/Prototype/";
    const string RexArt = Root + "/Art/Characters/Rex/Pixel/";
    const string Sfx = Root + "/Audio/SFX/";
    const int EnemyLayer = 8;

    static T L<T>(string p) where T : Object => AssetDatabase.LoadAssetAtPath<T>(p);

    static void SetRefs(Object target, params (string prop, Object value)[] refs)
    {
        var so = new SerializedObject(target);
        foreach (var (prop, value) in refs) so.FindProperty(prop).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // Ujung laras relatif pivot (bahu): kolom terisi paling kanan, tinggi rata-rata piksel di kolom itu.
    static Vector2 Muzzle(Sprite s)
    {
        var tex = new Texture2D(2, 2); tex.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(s)));
        int right = -1; float ySum = 0; int n = 0;
        for (int x = tex.width - 1; x >= 0 && right < 0; x--)
            for (int y = 0; y < tex.height; y++) if (tex.GetPixel(x, y).a > 0.5f) { right = x; ySum += y; n++; }
        Object.DestroyImmediate(tex);
        return new Vector2((right + 1 - s.pivot.x) / 32f, (ySum / Mathf.Max(1, n) + 0.5f - s.pivot.y) / 32f);
    }

    static RangedWeaponData Weapon(string file, Action<RangedWeaponData> set)
    {
        string path = Root + "/Data/" + file + ".asset";
        var d = L<RangedWeaponData>(path);
        if (d == null) { d = ScriptableObject.CreateInstance<RangedWeaponData>(); AssetDatabase.CreateAsset(d, path); }
        set(d);
        EditorUtility.SetDirty(d);
        return d;
    }

    static GameObject Prompt(Transform parent, float y)
    {
        var prompt = new GameObject("Prompt_E");
        prompt.transform.SetParent(parent, false);
        prompt.transform.localPosition = new Vector3(0f, y, 0f);
        var tm = prompt.AddComponent<TextMesh>();
        tm.text = "[E]"; tm.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        tm.fontSize = 32; tm.characterSize = 0.09f; tm.anchor = TextAnchor.LowerCenter; tm.color = new Color(1f, 0.9f, 0.4f);
        var mr = prompt.GetComponent<MeshRenderer>(); mr.sharedMaterial = tm.font.material; mr.sortingOrder = 20;
        prompt.SetActive(false);
        return prompt;
    }

    public static string Run()
    {
        var log = new StringBuilder();
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single); // dibuka dulu sebelum memuat aset

        var unlitGuid = AssetDatabase.FindAssets("Sprite-Unlit-Default t:Material");
        var unlit = unlitGuid.Length > 0 ? L<Material>(AssetDatabase.GUIDToAssetPath(unlitGuid[0])) : null;
        var reload = L<AudioClip>(Sfx + "sfx_pistol_reload_01.wav");

        // ---- Data senjata (Tabel Data 3) ----
        var pistol = L<RangedWeaponData>(Root + "/Data/Weapon_Pistol_Common.asset");
        pistol.heldSprite = L<Sprite>(RexArt + "Rex_Arm_Pistol.png");
        pistol.muzzleOffset = new Vector2(0.765625f, -0.125f); // diukur ProcessRexPixel (EditorPrefs LR.RexArm)
        EditorUtility.SetDirty(pistol);

        var rifleArm = L<Sprite>(RexArt + "Rex_Arm_Rifle.png");
        var rifle = Weapon("Weapon_Rifle_Common", d =>
        {
            d.weaponName = "Rifle"; d.rarity = WeaponRarity.Common; d.ammoType = AmmoType.Rifle;
            d.icon = L<Sprite>(Icons + "Icon_Rifle.png"); d.heldSprite = rifleArm; d.muzzleOffset = Muzzle(rifleArm); d.worldSprite = L<Sprite>(Wpn + "Rifle_World.png");
            d.fireSound = L<AudioClip>(Sfx + "sfx_rifle_fire_01.wav"); d.reloadSound = reload;
            d.damagePerProjectile = 8; d.projectilesPerShot = 1; d.spreadAngle = 0f; d.fireInterval = 0.12f; d.automatic = true;
            d.range = 16f; d.projectileSpeed = 28f; d.magazineSize = 30; d.reloadTime = 3f;
        });
        var shotArm = L<Sprite>(RexArt + "Rex_Arm_Shotgun.png");
        var shotgun = Weapon("Weapon_Shotgun_Common", d =>
        {
            d.weaponName = "Shotgun"; d.rarity = WeaponRarity.Common; d.ammoType = AmmoType.Shotgun;
            d.icon = L<Sprite>(Icons + "Icon_Shotgun.png"); d.heldSprite = shotArm; d.muzzleOffset = Muzzle(shotArm); d.worldSprite = L<Sprite>(Wpn + "Shotgun_World.png");
            d.fireSound = L<AudioClip>(Sfx + "sfx_shotgun_fire_01.wav"); d.reloadSound = reload;
            d.damagePerProjectile = 6; d.projectilesPerShot = 5; d.spreadAngle = 30f; d.fireInterval = 0.7f; d.automatic = false;
            d.range = 6f; d.projectileSpeed = 22f; d.magazineSize = 6; d.reloadTime = 3.5f;
        });
        log.AppendLine($"Rifle: 8 dmg, 0,12 s otomatis, 30 peluru, 16 tile, 28 t/s, laras {rifle.muzzleOffset}. Shotgun: 6 × 5 butir, sebaran 30°, 0,7 s, 6 peluru, 6 tile, laras {shotgun.muzzleOffset}");

        // ---- Granat (Tabel Data 4) ----
        string gPath = Root + "/Data/Grenade.asset";
        var gData = L<GrenadeData>(gPath);
        if (gData == null) { gData = ScriptableObject.CreateInstance<GrenadeData>(); AssetDatabase.CreateAsset(gData, gPath); }
        gData.damage = 50; gData.radius = 2f; gData.fuseTime = 1f; gData.maxThrowDistance = 8f; gData.throwInterval = 0.5f; gData.hurtsPlayer = false;
        gData.maxCarry = 5; gData.releaseDelay = 0.12f; gData.minFlightTime = 0.4f; gData.maxFlightTime = 0.9f; gData.gravity = 30f;
        EditorUtility.SetDirty(gData);

        if (!AssetDatabase.IsValidFolder(Root + "/Prefabs/Weapons")) AssetDatabase.CreateFolder(Root + "/Prefabs", "Weapons");

        // Ledakan: 3 frame, kilatan cahaya 2D jingga yang meredup.
        var exGo = new GameObject("Ledakan_Granat");
        var exSr = exGo.AddComponent<SpriteRenderer>(); exSr.sortingOrder = 14; if (unlit != null) exSr.sharedMaterial = unlit;
        var flashGo = new GameObject("Kilatan"); flashGo.transform.SetParent(exGo.transform, false);
        var flash = flashGo.AddComponent<Light2D>(); flash.lightType = Light2D.LightType.Point;
        flash.pointLightOuterRadius = 6f; flash.pointLightInnerRadius = 1f; flash.intensity = 2.4f; flash.color = new Color(1f, 0.62f, 0.3f); flash.falloffIntensity = 0.6f;
        var fb = exGo.AddComponent<SpriteFlipbook>();
        var fso = new SerializedObject(fb);
        var frames = fso.FindProperty("frames"); frames.arraySize = 3;
        for (int i = 0; i < 3; i++) frames.GetArrayElementAtIndex(i).objectReferenceValue = L<Sprite>(Vfx + $"Explosion_{i}.png");
        fso.FindProperty("fps").floatValue = 12f;
        fso.FindProperty("flash").objectReferenceValue = flash;
        fso.ApplyModifiedPropertiesWithoutUndo();
        var exPrefab = PrefabUtility.SaveAsPrefabAsset(exGo, Root + "/Prefabs/Weapons/Explosion_Grenade.prefab");
        Object.DestroyImmediate(exGo);

        // Granat: badan kecil memantul (bahan fisika sendiri), memicu ledakan saat menyentuh musuh.
        string matPath = Root + "/Settings/GrenadeBounce.physicsMaterial2D";
        var mat = L<PhysicsMaterial2D>(matPath);
        if (mat == null) { mat = new PhysicsMaterial2D("GrenadeBounce"); AssetDatabase.CreateAsset(mat, matPath); }
        mat.bounciness = 0.35f; mat.friction = 0.6f; EditorUtility.SetDirty(mat);
        var gGo = new GameObject("Granat");
        var gSr = gGo.AddComponent<SpriteRenderer>(); gSr.sprite = L<Sprite>(Wpn + "Grenade.png"); gSr.sortingOrder = 12;
        var gBody = gGo.AddComponent<Rigidbody2D>(); gBody.interpolation = RigidbodyInterpolation2D.Interpolate; gBody.collisionDetectionMode = CollisionDetectionMode2D.Continuous; gBody.sharedMaterial = mat;
        var gCol = gGo.AddComponent<CircleCollider2D>(); gCol.radius = 0.13f; gCol.sharedMaterial = mat;
        var grenade = gGo.AddComponent<Grenade>();
        SetRefs(grenade, ("bodyCollider", gCol), ("explosionPrefab", exPrefab));
        var gso = new SerializedObject(grenade); gso.FindProperty("enemyMask").intValue = 1 << EnemyLayer; gso.ApplyModifiedPropertiesWithoutUndo();
        var gPrefab = PrefabUtility.SaveAsPrefabAsset(gGo, Root + "/Prefabs/Weapons/Grenade.prefab");
        Object.DestroyImmediate(gGo);

        // Pickup senjata (senjata yang ditukar jatuh ke tanah).
        var pGo = new GameObject("WeaponPickup");
        var pSr = pGo.AddComponent<SpriteRenderer>(); pSr.sortingOrder = 3;
        var pArea = pGo.AddComponent<BoxCollider2D>(); pArea.isTrigger = true; pArea.size = new Vector2(1.3f, 0.8f); pArea.offset = new Vector2(0f, 0.4f);
        var pickup = pGo.AddComponent<WeaponPickup>();
        SetRefs(pickup, ("prompt", Prompt(pGo.transform, 0.8f)), ("area", pArea), ("sprite", pSr));
        var pickupPrefab = PrefabUtility.SaveAsPrefabAsset(pGo, Root + "/Prefabs/Weapons/WeaponPickup.prefab");
        Object.DestroyImmediate(pGo);
        log.AppendLine("Prefab: Grenade (memantul, sumbu 1 s), Explosion_Grenade (3 frame + cahaya), WeaponPickup ([E])");

        // ---- Rex: PlayerGrenade + prefab pickup ----
        var pr = PrefabUtility.LoadPrefabContents(PlayerPrefab);
        var pg = pr.GetComponent<PlayerGrenade>(); if (pg == null) pg = pr.AddComponent<PlayerGrenade>();
        SetRefs(pg, ("data", gData), ("grenadePrefab", gPrefab.GetComponent<Grenade>()), ("facing", pr.GetComponent<PlayerFacing>()),
            ("playerAnimator", pr.GetComponent<PlayerAnimator>()), ("health", pr.GetComponent<PlayerHealth>()), ("body", pr.GetComponent<Collider2D>()));
        SetRefs(pr.GetComponent<PlayerWeapons>(), ("pickupPrefab", pickupPrefab.GetComponent<WeaponPickup>()));
        PrefabUtility.SaveAsPrefabAsset(pr, PlayerPrefab);
        PrefabUtility.UnloadPrefabContents(pr);

        // ---- HUD: jumlah granat di kanan bawah (GDD 6.5, usulan) ----
        var scene = EditorSceneManager.GetActiveScene();
        var hudT = GameObject.Find("UI").transform.Find("HUD");
        var old = hudT.Find("KananBawah"); if (old != null) Object.DestroyImmediate(old.gameObject);
        var font = L<Font>(Root + "/Art/UI/Fonts/LR_Pixel.fontsettings");
        var plate = new GameObject("KananBawah", typeof(RectTransform)); plate.transform.SetParent(hudT, false);
        var prt = (RectTransform)plate.transform; prt.anchorMin = prt.anchorMax = prt.pivot = new Vector2(1f, 0f); prt.anchoredPosition = new Vector2(-6f, 6f); prt.sizeDelta = new Vector2(42f, 19f);
        var plateImg = plate.AddComponent<Image>(); plateImg.sprite = L<Sprite>(Root + "/Art/UI/Skin/Hud/Hud_Plate.png"); plateImg.type = Image.Type.Sliced; plateImg.pixelsPerUnitMultiplier = 100f / 32f; plateImg.raycastTarget = false;
        var icon = new GameObject("IkonGranat", typeof(RectTransform)); icon.transform.SetParent(plate.transform, false);
        var irt = (RectTransform)icon.transform; irt.anchorMin = irt.anchorMax = irt.pivot = new Vector2(0f, 0.5f); irt.anchoredPosition = new Vector2(6f, 0f); irt.sizeDelta = new Vector2(8f, 9f);
        var iImg = icon.AddComponent<Image>(); iImg.sprite = L<Sprite>(Icons + "Icon_Grenade.png"); iImg.raycastTarget = false;
        var txtGo = new GameObject("JumlahGranat", typeof(RectTransform)); txtGo.transform.SetParent(plate.transform, false);
        var trt = (RectTransform)txtGo.transform; trt.anchorMin = trt.anchorMax = trt.pivot = new Vector2(0f, 0.5f); trt.anchoredPosition = new Vector2(17f, 0f); trt.sizeDelta = new Vector2(22f, 9f);
        var txt = txtGo.AddComponent<Text>(); txt.font = font; txt.fontSize = font.fontSize; txt.text = "x0"; txt.alignment = TextAnchor.MiddleLeft; txt.color = new Color(0.93f, 0.89f, 0.8f);
        txt.horizontalOverflow = HorizontalWrapMode.Overflow; txt.verticalOverflow = VerticalWrapMode.Overflow; txt.raycastTarget = false;
        txtGo.AddComponent<Shadow>().effectDistance = new Vector2(1, -1);
        var player = Object.FindAnyObjectByType<PlayerGrenade>();
        SetRefs(hudT.GetComponent<HUD>(), ("grenades", player), ("grenadeText", txt));
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        log.AppendLine($"Rex: PlayerGrenade (Q, granat {gData.damage} dmg radius {gData.radius}); HUD kanan bawah: ikon granat + jumlah ({(player != null ? "terhubung" : "PEMAIN TIDAK ADA")})");
        return log.ToString();
    }
}
