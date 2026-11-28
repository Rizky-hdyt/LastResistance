using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

// Menambah aksi System/Skip (Spasi: lewati cutscene, GDD 6.1) ke Input Actions tanpa mengubah binding lain.
public static class AddSkipAction
{
    const string Path = "Assets/_Project/Settings/LastResistanceControls.inputactions";

    public static string Run()
    {
        var asset = Object.Instantiate(AssetDatabase.LoadAssetAtPath<InputActionAsset>(Path));
        var map = asset.FindActionMap("System", true);
        if (map.FindAction("Skip") != null) return "Skip sudah ada";
        map.AddAction("Skip", InputActionType.Button).AddBinding("<Keyboard>/space", groups: "Keyboard&Mouse");
        File.WriteAllText(Path, asset.ToJson());
        Object.DestroyImmediate(asset);
        AssetDatabase.ImportAsset(Path, ImportAssetOptions.ForceUpdate);
        var check = AssetDatabase.LoadAssetAtPath<InputActionAsset>(Path).FindAction("System/Skip");
        return "Skip ditambahkan: " + (check != null ? check.bindings[0].path : "GAGAL");
    }
}
