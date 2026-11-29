using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using LastResistance.Health;
using LastResistance.Player;
using LastResistance.Weapons;
using UnityEditor;
using UnityEngine;

// Rex bidik 5 arah: lengan yang diputar di bahu diganti badan atas per arah (Art/Characters/Rex/Pixel/Aim5, dari
// ProcessRexAim5). Badan atas = anak Visual (ikut dibalik), dipasang di atas kaki (Rex_Gun*). Ujung laras tiap arah
// dari info_bidik_*.json (pistol, rifle, dan Wasteland Shotgun).
public static class BuildRexAim5
{
    const string Root = "Assets/_Project";
    const string PrefabPath = Root + "/Prefabs/Player_Rex.prefab";
    const string AimDir = Root + "/Art/Characters/Rex/Pixel/Aim5/";
    const string Src = "Assets/rex_bidik_5_arah shotgun/";

    static Vector2[] Muzzles(string json)
    {
        var ms = Regex.Matches(File.ReadAllText(json), @"offset_unity_dari_pivot""\s*:\s*\[\s*([-\d.]+)\s*,\s*([-\d.]+)\s*\]");
        return ms.Cast<Match>().Select(m => new Vector2(float.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture),
                                                         float.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture))).ToArray();
    }

    static Sprite[] Sprites(string w) =>
        Enumerable.Range(0, 5).Select(i => AssetDatabase.LoadAssetAtPath<Sprite>($"{AimDir}Rex_AimUpper_{w}_{i}.png")).ToArray();

    public static string Run()
    {
        var log = new StringBuilder();
        var pistolSprites = Sprites("Pistol"); var rifleSprites = Sprites("Rifle"); var shotgunSprites = Sprites("Shotgun");
        var shotgunMuzzles = Muzzles(Src + "info_bidik_shotgun.json"); // Wasteland Shotgun resmi (folder rex_bidik_5_arah shotgun)
        var pistolMuzzles = Muzzles(Src + "info_bidik_pistol.json"); var rifleMuzzles = Muzzles(Src + "info_bidik_rifle.json");
        if (pistolSprites.Any(s => s == null) || rifleSprites.Any(s => s == null) || shotgunSprites.Any(s => s == null) || pistolMuzzles.Length != 5 || rifleMuzzles.Length != 5 || shotgunMuzzles.Length != 5)
            return "GAGAL: sprite atau titik laras tidak lengkap";

        // Semua data senjata tembak (Common, Uncommon, Rare).
        foreach (var guid in AssetDatabase.FindAssets("t:RangedWeaponData"))
        {
            var d = AssetDatabase.LoadAssetAtPath<RangedWeaponData>(AssetDatabase.GUIDToAssetPath(guid));
            var set = d.ammoType == AmmoType.Pistol ? ("pistol", pistolSprites, pistolMuzzles)
                    : d.ammoType == AmmoType.Shotgun ? ("shotgun", shotgunSprites, shotgunMuzzles) : ("rifle", rifleSprites, rifleMuzzles);
            d.aimSprites = set.Item2.ToArray();
            d.aimMuzzles = set.Item3.ToArray();
            EditorUtility.SetDirty(d);
            log.AppendLine($"{d.name}: pose {set.Item1}");
        }
        AssetDatabase.SaveAssets();

        var root = PrefabUtility.LoadPrefabContents(PrefabPath);
        var visual = root.transform.Find("Visual");
        var bodySr = visual.GetComponent<SpriteRenderer>();
        var pivot = root.transform.Find("AimPivot");

        var upper = visual.Find("BadanAtas");
        if (upper == null)
        {
            upper = new GameObject("BadanAtas") { layer = root.layer }.transform;
            upper.SetParent(visual, false);
            upper.gameObject.AddComponent<SpriteRenderer>();
        }
        upper.localPosition = Vector3.zero; upper.localRotation = Quaternion.identity; upper.localScale = Vector3.one;
        var upperSr = upper.GetComponent<SpriteRenderer>();
        upperSr.sprite = pistolSprites[2];
        upperSr.sharedMaterial = bodySr.sharedMaterial;
        upperSr.sortingLayerID = bodySr.sortingLayerID;
        upperSr.sortingOrder = bodySr.sortingOrder + 1;
        upperSr.enabled = false;

        // Ujung laras pindah ke badan atas (ikut dibalik dan naik-turun bersama badan).
        var muzzle = pivot.Find("Muzzle");
        if (muzzle == null) muzzle = upper.Find("Muzzle");
        muzzle.SetParent(upper, false);
        muzzle.localPosition = pistolMuzzles[2]; muzzle.localRotation = Quaternion.identity; muzzle.localScale = Vector3.one;
        var flash = muzzle.GetComponent<SpriteRenderer>();
        flash.sortingLayerID = bodySr.sortingLayerID;
        flash.sortingOrder = bodySr.sortingOrder + 2;

        // Lengan lama dihapus; AimPivot tetap sebagai titik asal arah bidik (bahu).
        var gun = pivot.Find("Gun");
        if (gun != null) Object.DestroyImmediate(gun.gameObject);
        pivot.localRotation = Quaternion.identity; pivot.localScale = Vector3.one;

        var anchor = root.GetComponent<ShoulderAnchor>();
        var aso = new SerializedObject(anchor);
        aso.FindProperty("restShoulderY").floatValue = 1.328125f;
        aso.ApplyModifiedPropertiesWithoutUndo();

        var pg = root.GetComponent<PlayerGun>();
        var so = new SerializedObject(pg);
        so.FindProperty("aimPivot").objectReferenceValue = pivot;
        so.FindProperty("anchor").objectReferenceValue = anchor;
        so.FindProperty("upperBody").objectReferenceValue = upperSr;
        so.FindProperty("damageFlash").objectReferenceValue = root.GetComponent<DamageFlash>();
        so.FindProperty("muzzle").objectReferenceValue = muzzle;
        so.FindProperty("muzzleFlash").objectReferenceValue = flash;
        so.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        PrefabUtility.UnloadPrefabContents(root);
        log.AppendLine("Player_Rex: Visual/BadanAtas + Muzzle dipasang, AimPivot/Gun dihapus");
        return log.ToString();
    }
}
