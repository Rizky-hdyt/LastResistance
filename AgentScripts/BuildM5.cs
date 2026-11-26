using System.Linq;
using System.Text;
using LastResistance.Combat;
using LastResistance.Health;
using LastResistance.Interaction;
using LastResistance.Level;
using LastResistance.Lives;
using LastResistance.Player;
using LastResistance.UI;
using LastResistance.Weapons;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

// M5 – Senjata: machete, peti senjata awal (pistol), tembak ke kursor, reload, ganti senjata 1/2.
public static class BuildM5
{
    const string Root = "Assets/_Project";
    const string ScenePath = Root + "/Scenes/Level1_RuinedCity.unity";
    const string PlayerPrefab = Root + "/Prefabs/Player_Rex.prefab";
    const string RexSprites = Root + "/Art/Characters/Rex/Prototype64/";
    const int GroundLayer = 6, EnemyLayer = 8;
    const float ChestX = 44.5f; // S1: tepat setelah duri (x 40–42), sebelum CP1 (48)

    static T Get<T>(GameObject go) where T : Component { var c = go.GetComponent<T>(); return c != null ? c : go.AddComponent<T>(); }

    static void SetRefs(Object target, params (string prop, Object value)[] refs)
    {
        var so = new SerializedObject(target);
        foreach (var (prop, value) in refs) so.FindProperty(prop).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void SetMask(Object target, string prop, int mask)
    {
        var so = new SerializedObject(target);
        so.FindProperty(prop).intValue = mask;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static GameObject Child(GameObject parent, string name, Vector3 localPos)
    {
        var t = parent.transform.Find(name);
        var go = t != null ? t.gameObject : new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        go.transform.localPosition = localPos;
        go.layer = parent.layer;
        return go;
    }

    public static string Run()
    {
        var log = new StringBuilder();

        // Layer musuh (dipakai peluru dan melee; musuh dibuat di M6).
        var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var layers = tagManager.FindProperty("layers");
        layers.GetArrayElementAtIndex(EnemyLayer).stringValue = "Enemy";
        tagManager.ApplyModifiedPropertiesWithoutUndo();
        int bulletMask = (1 << GroundLayer) | (1 << EnemyLayer);

        // Animasi melee: 4 frame dalam jeda 0,4 s (10 fps, Art & Audio Guide 2.1).
        var clipPath = Root + "/Animations/Rex/Rex_Melee.anim";
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
        if (clip == null) { clip = new AnimationClip(); AssetDatabase.CreateAsset(clip, clipPath); }
        clip.frameRate = 10f;
        var keys = new ObjectReferenceKeyframe[5];
        for (int i = 0; i <= 4; i++) keys[i] = new ObjectReferenceKeyframe { time = i / 10f, value = AssetDatabase.LoadAssetAtPath<Sprite>($"{RexSprites}Rex_Melee_{Mathf.Min(i, 3)}.png") };
        AnimationUtility.SetObjectReferenceCurve(clip, EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite"), keys);
        EditorUtility.SetDirty(clip);
        var ctrl = AssetDatabase.LoadAssetAtPath<AnimatorController>(Root + "/Animations/Rex/Rex.controller");
        var sm = ctrl.layers[0].stateMachine;
        var meleeState = sm.states.Select(s => s.state).FirstOrDefault(s => s.name == "Melee") ?? sm.AddState("Melee");
        meleeState.motion = clip;
        EditorUtility.SetDirty(ctrl);
        log.AppendLine("Animasi: Rex_Melee (4 frame, 10 fps) + state Melee");

        // Prefab peluru
        if (!AssetDatabase.IsValidFolder(Root + "/Prefabs/Weapons")) AssetDatabase.CreateFolder(Root + "/Prefabs", "Weapons");
        var bulletGo = new GameObject("Projectile_Bullet");
        var bsr = bulletGo.AddComponent<SpriteRenderer>();
        bsr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/VFX/Prototype32/Bullet.png");
        bsr.sortingOrder = 12;
        bulletGo.AddComponent<Projectile>();
        var bulletPrefab = PrefabUtility.SaveAsPrefabAsset(bulletGo, Root + "/Prefabs/Weapons/Projectile_Bullet.prefab");
        Object.DestroyImmediate(bulletGo);

        // Prefab pemain
        var playerData = AssetDatabase.LoadAssetAtPath<PlayerData>(Root + "/Data/PlayerData.asset");
        var rex = AssetDatabase.LoadAssetAtPath<CharacterData>(Root + "/Data/Character_Rex.asset");
        var machete = AssetDatabase.LoadAssetAtPath<MeleeData>(Root + "/Data/Melee_Machete.asset");
        var pistol = AssetDatabase.LoadAssetAtPath<RangedWeaponData>(Root + "/Data/Weapon_Pistol_Common.asset");

        var pr = PrefabUtility.LoadPrefabContents(PlayerPrefab);
        var facing = pr.GetComponent<PlayerFacing>();
        var anim = pr.GetComponent<PlayerAnimator>();
        var health = pr.GetComponent<PlayerHealth>();

        var weapons = Get<PlayerWeapons>(pr);
        SetRefs(weapons, ("melee", machete));

        var melee = Get<MeleeAttack>(pr);
        SetRefs(melee, ("melee", machete), ("character", rex), ("facing", facing), ("playerAnimator", anim));
        SetMask(melee, "hitMask", 1 << EnemyLayer);

        // Lengan/senjata: titik putar di bahu (±0,45 tile di atas tengah badan).
        var pivot = Child(pr, "AimPivot", new Vector3(0f, 0.45f, 0f));
        var gunGo = Child(pivot, "Gun", new Vector3(0.15f, 0f, 0f));
        var gunSr = Get<SpriteRenderer>(gunGo);
        gunSr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/Weapons/Prototype32/Pistol_Held.png");
        gunSr.sortingOrder = 11;
        var muzzle = Child(pivot, "Muzzle", new Vector3(0.55f, 0.06f, 0f));
        var flashSr = Get<SpriteRenderer>(muzzle);
        flashSr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/VFX/Prototype32/MuzzleFlash.png");
        flashSr.sortingOrder = 12;
        flashSr.enabled = false;

        var gun = Get<PlayerGun>(pr);
        SetRefs(gun, ("weapons", weapons), ("character", rex), ("facing", facing), ("health", health), ("playerAnimator", anim),
            ("melee", melee), ("aimPivot", pivot.transform), ("gunSprite", gunSr), ("muzzle", muzzle.transform),
            ("muzzleFlash", flashSr), ("projectilePrefab", bulletPrefab.GetComponent<Projectile>()));
        SetMask(gun, "hitMask", bulletMask);

        var interactor = Get<PlayerInteractor>(pr);
        SetRefs(interactor, ("data", playerData), ("body", pr.GetComponent<Collider2D>()));

        PrefabUtility.SaveAsPrefabAsset(pr, PlayerPrefab);
        PrefabUtility.UnloadPrefabContents(pr);
        log.AppendLine("Player_Rex: PlayerWeapons, MeleeAttack, PlayerGun (AimPivot/Gun/Muzzle), PlayerInteractor");

        // Prefab peti senjata
        var chestGo = new GameObject("WeaponChest");
        var csr = chestGo.AddComponent<SpriteRenderer>();
        var closed = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/Objects/Prototype32/WeaponChest_Closed.png");
        var open = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/Objects/Prototype32/WeaponChest_Open.png");
        csr.sprite = closed; csr.sortingOrder = 2;
        var area = chestGo.AddComponent<BoxCollider2D>();
        area.isTrigger = true; area.size = closed.bounds.size; area.offset = closed.bounds.center;
        var prompt = new GameObject("Prompt_E");
        prompt.transform.SetParent(chestGo.transform, false);
        prompt.transform.localPosition = new Vector3(0f, 1.1f, 0f);
        var tm = prompt.AddComponent<TextMesh>();
        tm.text = "[E]"; tm.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        tm.fontSize = 32; tm.characterSize = 0.09f; tm.anchor = TextAnchor.LowerCenter; tm.color = new Color(1f, 0.9f, 0.4f);
        var pmr = prompt.GetComponent<MeshRenderer>();
        pmr.sharedMaterial = tm.font.material; pmr.sortingOrder = 20;
        prompt.SetActive(false);
        var chest = chestGo.AddComponent<WeaponChest>();
        SetRefs(chest, ("prompt", prompt), ("area", area), ("weapon", pistol), ("sprite", csr), ("closedSprite", closed), ("openSprite", open));
        var so = new SerializedObject(chest);
        so.FindProperty("reserveAmmo").intValue = pistol.magazineSize; // Tabel Data 4: 1 magazine
        so.ApplyModifiedPropertiesWithoutUndo();
        var chestPrefab = PrefabUtility.SaveAsPrefabAsset(chestGo, Root + "/Prefabs/Level/WeaponChest.prefab");
        Object.DestroyImmediate(chestGo);
        log.AppendLine($"WeaponChest: pistol (magazine {pistol.magazineSize}) + cadangan {pistol.magazineSize}");

        // Scene
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var s1 = GameObject.Find("Level/S1_RintanganPertama").transform;
        var old = s1.Find("WeaponChest_Awal");
        if (old != null) Object.DestroyImmediate(old.gameObject);
        var inst = (GameObject)PrefabUtility.InstantiatePrefab(chestPrefab, s1);
        inst.name = "WeaponChest_Awal";
        inst.transform.position = new Vector3(ChestX, 0f, 0f);

        var player = scene.GetRootGameObjects().First(g => g.name == "Player_Rex");
        var status = Object.FindAnyObjectByType<TempStatusText>();
        SetRefs(status, ("weapons", player.GetComponent<PlayerWeapons>()), ("gun", player.GetComponent<PlayerGun>()));
        var rt = (RectTransform)status.transform;
        rt.sizeDelta = new Vector2(240f, 40f); rt.anchoredPosition = new Vector2(130f, -24f);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        log.AppendLine($"Scene: peti senjata awal di x={ChestX} (S1, setelah duri)");
        return log.ToString();
    }
}
