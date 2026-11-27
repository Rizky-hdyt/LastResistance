using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

// Menambah peta aksi "System" dengan Pause (Esc, GDD 6.1) ke Input Actions yang sudah ada, tanpa mengubah binding lain.
public static class AddPauseAction
{
    const string Path = "Assets/_Project/Settings/LastResistanceControls.inputactions";

    public static string Run()
    {
        var src = AssetDatabase.LoadAssetAtPath<InputActionAsset>(Path);
        var asset = Object.Instantiate(src);
        if (asset.FindActionMap("System") != null) return "Peta System sudah ada";
        var system = asset.AddActionMap("System");
        system.AddAction("Pause", InputActionType.Button).AddBinding("<Keyboard>/escape", groups: "Keyboard&Mouse");
        File.WriteAllText(Path, asset.ToJson());
        Object.DestroyImmediate(asset);
        AssetDatabase.ImportAsset(Path, ImportAssetOptions.ForceUpdate);
        var check = AssetDatabase.LoadAssetAtPath<InputActionAsset>(Path).FindAction("System/Pause");
        return "Pause ditambahkan: " + (check != null ? check.bindings[0].path : "GAGAL");
    }
}
