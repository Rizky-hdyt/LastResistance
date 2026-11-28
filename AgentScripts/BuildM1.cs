using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Combat;
using LastResistance.Player;
using LastResistance.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

// M1 – Fondasi: folder, Input Actions, ScriptableObject data, scene Level1_RuinedCity, Pixel Perfect Camera.
public static class BuildM1
{
    const string Root = "Assets/_Project";
    const string InputPath = Root + "/Settings/LastResistanceControls.inputactions";
    const string ScenePath = Root + "/Scenes/Level1_RuinedCity.unity";
    const string KbM = "Keyboard&Mouse";

    static readonly string[] Folders =
    {
        "Scenes", "Scripts/Player", "Scripts/Combat", "Scripts/Weapons", "Scripts/Health", "Scripts/Lives",
        "Scripts/Enemies", "Scripts/Bosses", "Scripts/Inventory", "Scripts/Interaction", "Scripts/Level",
        "Scripts/Meta", "Scripts/UI", "Scripts/Core", "Data", "Prefabs", "Art", "Audio/BGM", "Audio/SFX",
        "Animations", "Settings",
    };

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        int slash = path.LastIndexOf('/');
        EnsureFolder(path.Substring(0, slash));
        AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1));
    }

    public static string Run()
    {
        var log = new StringBuilder();
        foreach (var f in Folders) EnsureFolder(Root + "/" + f);
        log.AppendLine("Folder: " + Folders.Length + " dicek/dibuat");

        BuildInputActions(log);
        BuildData(log);
        BuildScene(log);

        AssetDatabase.SaveAssets();
        return log.ToString();
    }

    // GDD 6.1 – hanya aksi yang dipakai di prototipe M1–M7.
    static void BuildInputActions(StringBuilder log)
    {
        var asset = ScriptableObject.CreateInstance<InputActionAsset>();
        asset.name = "LastResistanceControls";
        asset.AddControlScheme(KbM).WithRequiredDevice("<Keyboard>").WithRequiredDevice("<Mouse>");

        var map = asset.AddActionMap("Gameplay");

        var move = map.AddAction("Move", InputActionType.Value, expectedControlLayout: "Axis");
        move.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/a", groups: KbM)
            .With("Positive", "<Keyboard>/d", groups: KbM);

        map.AddAction("Jump", InputActionType.Button).AddBinding("<Keyboard>/space", groups: KbM);
        map.AddAction("Aim", InputActionType.PassThrough, expectedControlLayout: "Vector2").AddBinding("<Mouse>/position", groups: KbM);

        var fire = map.AddAction("Fire", InputActionType.Button);
        fire.AddBinding("<Mouse>/leftButton", groups: KbM);
        fire.AddBinding("<Keyboard>/j", groups: KbM); // cadangan GDD 6.1

        var melee = map.AddAction("Melee", InputActionType.Button);
        melee.AddBinding("<Mouse>/rightButton", groups: KbM);
        melee.AddBinding("<Keyboard>/f", groups: KbM);

        map.AddAction("Reload", InputActionType.Button).AddBinding("<Keyboard>/r", groups: KbM);
        map.AddAction("Interact", InputActionType.Button).AddBinding("<Keyboard>/e", groups: KbM);
        map.AddAction("SelectMelee", InputActionType.Button).AddBinding("<Keyboard>/1", groups: KbM);
        map.AddAction("SelectRanged1", InputActionType.Button).AddBinding("<Keyboard>/2", groups: KbM);
        map.AddAction("UseMedkit", InputActionType.Button).AddBinding("<Keyboard>/c", groups: KbM);

        // Peta terpisah agar Esc tetap aktif saat input gameplay dimatikan (pause, settings, Game Over).
        var system = asset.AddActionMap("System");
        system.AddAction("Pause", InputActionType.Button).AddBinding("<Keyboard>/escape", groups: KbM);
        system.AddAction("Skip", InputActionType.Button).AddBinding("<Keyboard>/space", groups: KbM); // lewati cutscene

        File.WriteAllText(InputPath, asset.ToJson());
        Object.DestroyImmediate(asset);
        AssetDatabase.ImportAsset(InputPath, ImportAssetOptions.ForceUpdate);

        var imported = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputPath);
        InputSystem.actions = imported; // jadikan project-wide actions (Project Settings > Input System)
        log.AppendLine("Input Actions: " + InputPath + " (" + string.Join(", ", imported.FindActionMap("Gameplay").actions.Select(a => a.name)) + ")");
        log.AppendLine("Project-wide actions: " + AssetDatabase.GetAssetPath(InputSystem.actions));
    }

    static T CreateOrLoad<T>(string path) where T : ScriptableObject
    {
        var existing = AssetDatabase.LoadAssetAtPath<T>(path);
        if (existing != null) return existing;
        var so = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(so, path);
        return so;
    }

    static void BuildData(StringBuilder log)
    {
        // Tabel Data 1, GDD 4.1, 9.1, A.4, A.8
        var player = CreateOrLoad<PlayerData>(Root + "/Data/PlayerData.asset");
        player.moveSpeed = 5.5f;
        player.medkitMoveSpeed = 2.75f;
        player.coyoteTime = 0.1f;
        player.jumpBufferTime = 0.1f;
        player.maxJumpHeight = 3f;
        player.maxJumpGap = 4f;
        player.invulnerabilityAfterHit = 1f;
        player.knockbackDistance = 1f;
        player.livesPerArea = 3;
        player.interactRange = 1f;
        EditorUtility.SetDirty(player);

        // GDD B.4, 4.2
        var rex = CreateOrLoad<CharacterData>(Root + "/Data/Character_Rex.asset");
        rex.characterName = "Rex";
        rex.maxHP = 150;
        rex.meleeDamageMultiplier = 1.3f;
        rex.damageTakenMultiplier = 0.85f;
        rex.rangedDamageMultiplier = 1f;
        rex.rangedRangeMultiplier = 1f;
        rex.canDash = false;
        rex.canDoubleJump = false;
        EditorUtility.SetDirty(rex);

        // Tabel Data 2, GDD A.4
        var machete = CreateOrLoad<MeleeData>(Root + "/Data/Melee_Machete.asset");
        machete.weaponName = "Machete";
        machete.damage = 12;
        machete.range = 1.5f;
        machete.cooldown = 0.4f;
        EditorUtility.SetDirty(machete);

        // Tabel Data 3: Pistol (Common)
        var pistol = CreateOrLoad<RangedWeaponData>(Root + "/Data/Weapon_Pistol_Common.asset");
        pistol.weaponName = "Pistol";
        pistol.rarity = WeaponRarity.Common;
        pistol.ammoType = AmmoType.Pistol;
        pistol.damagePerProjectile = 12;
        pistol.projectilesPerShot = 1;
        pistol.spreadAngle = 0f;
        pistol.fireInterval = 0.3f;
        pistol.automatic = false;
        pistol.range = 10f;
        pistol.projectileSpeed = 20f;
        pistol.magazineSize = 12;
        pistol.reloadTime = 2f;
        EditorUtility.SetDirty(pistol);

        log.AppendLine("Data: PlayerData, Character_Rex, Melee_Machete, Weapon_Pistol_Common");
    }

    static void BuildScene(StringBuilder log)
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
            AssetDatabase.CopyAsset("Assets/Settings/Scenes/URP2DSceneTemplate.unity", ScenePath);

        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var camGo = scene.GetRootGameObjects().First(g => g.GetComponent<Camera>() != null);
        var cam = camGo.GetComponent<Camera>();
        cam.orthographic = true;
        camGo.transform.position = new Vector3(0f, 0f, -10f);

        var ppc = camGo.GetComponent<PixelPerfectCamera>() ?? camGo.AddComponent<PixelPerfectCamera>();
        ppc.assetsPPU = 32;          // Art & Audio Guide 1: PPU 32
        ppc.refResolutionX = 640;    // GDD Technical Specs: resolusi dasar 640 × 360
        ppc.refResolutionY = 360;
        ppc.cropFrame = PixelPerfectCamera.CropFrame.Windowbox; // bilah hitam untuk layar bukan kelipatan

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        var scenes = EditorBuildSettings.scenes.Where(s => s.path != ScenePath).ToList();
        foreach (var s in scenes) s.enabled = false; // SampleScene tidak dihapus, hanya tidak ikut build
        scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();

        log.AppendLine($"Scene: {ScenePath} | kamera ortho size {cam.orthographicSize}, PPC {ppc.assetsPPU} PPU, {ppc.refResolutionX}x{ppc.refResolutionY}, {ppc.cropFrame}");
        log.AppendLine("Build Settings: " + string.Join(", ", EditorBuildSettings.scenes.Select(s => s.path + (s.enabled ? "" : " (nonaktif)"))));
    }
}
