using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

// Menambah aksi Gameplay/UseMedkit (C, GDD 6.1) ke Input Actions yang sudah ada, tanpa mengubah binding lain.
public static class AddMedkitAction
{
    const string Path = "Assets/_Project/Settings/LastResistanceControls.inputactions";

    public static string Run()
    {
        var asset = Object.Instantiate(AssetDatabase.LoadAssetAtPath<InputActionAsset>(Path));
        var map = asset.FindActionMap("Gameplay", true);
        if (map.FindAction("UseMedkit") != null) return "UseMedkit sudah ada";
        map.AddAction("UseMedkit", InputActionType.Button).AddBinding("<Keyboard>/c", groups: "Keyboard&Mouse");
        File.WriteAllText(Path, asset.ToJson());
        Object.DestroyImmediate(asset);
        AssetDatabase.ImportAsset(Path, ImportAssetOptions.ForceUpdate);
        var check = AssetDatabase.LoadAssetAtPath<InputActionAsset>(Path).FindAction("Gameplay/UseMedkit");
        return "UseMedkit ditambahkan: " + (check != null ? check.bindings[0].path : "GAGAL");
    }
}
