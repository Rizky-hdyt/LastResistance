using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

// Menambah aksi Gameplay/SelectRanged2 (tombol 3, GDD 6.1 ganti senjata) dan Gameplay/ThrowGrenade (Q, GDD 6.1) ke
// Input Actions yang sudah ada, tanpa mengubah binding lain.
public static class AddWeaponActions
{
    const string Path = "Assets/_Project/Settings/LastResistanceControls.inputactions";

    public static string Run()
    {
        var asset = Object.Instantiate(AssetDatabase.LoadAssetAtPath<InputActionAsset>(Path));
        var map = asset.FindActionMap("Gameplay", true);
        string log = "";
        if (map.FindAction("SelectRanged2") == null) { map.AddAction("SelectRanged2", InputActionType.Button).AddBinding("<Keyboard>/3", groups: "Keyboard&Mouse"); log += "SelectRanged2 (3) ditambahkan. "; }
        if (map.FindAction("ThrowGrenade") == null) { map.AddAction("ThrowGrenade", InputActionType.Button).AddBinding("<Keyboard>/q", groups: "Keyboard&Mouse"); log += "ThrowGrenade (Q) ditambahkan. "; }
        File.WriteAllText(Path, asset.ToJson());
        Object.DestroyImmediate(asset);
        AssetDatabase.ImportAsset(Path, ImportAssetOptions.ForceUpdate);
        var check = AssetDatabase.LoadAssetAtPath<InputActionAsset>(Path);
        return log + $"Cek: 3 → {check.FindAction("Gameplay/SelectRanged2")?.bindings[0].path}, Q → {check.FindAction("Gameplay/ThrowGrenade")?.bindings[0].path}";
    }
}
