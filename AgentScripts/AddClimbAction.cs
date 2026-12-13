using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Memanjat tangga (GDD 4.1, 6.1, revisi 13 Desember 2026): aksi Gameplay/Climb (sumbu 1D, W naik, S turun) dan dua baris
// ubah tombol "Panjat naik" / "Panjat turun" di tab KONTROL Settings (GDD 6.8). Baris lama tidak dibuat ulang. Tata letak
// 2 kolom, jarak baris 23 px agar 8 baris per kolom muat di halaman setinggi 184 px. Bisa dijalankan ulang.
public static class AddClimbAction
{
    const string ActionsPath = "Assets/_Project/Settings/LastResistanceControls.inputactions";
    const string PrefabPath = "Assets/_Project/Prefabs/UI/SettingsPanel.prefab";
    static readonly (string label, int index)[] NewRows = { ("Panjat naik", 2), ("Panjat turun", 1) }; // 0 = komposit, 1 = S, 2 = W

    public static string Run()
    {
        var log = new StringBuilder();
        var asset = Object.Instantiate(AssetDatabase.LoadAssetAtPath<InputActionAsset>(ActionsPath));
        var map = asset.FindActionMap("Gameplay", true);
        if (map.FindAction("Climb") == null)
        {
            var climb = map.AddAction("Climb", InputActionType.Value);
            climb.expectedControlType = "Axis";
            climb.AddCompositeBinding("1DAxis")
                .With("Negative", "<Keyboard>/s", groups: "Keyboard&Mouse")
                .With("Positive", "<Keyboard>/w", groups: "Keyboard&Mouse");
            File.WriteAllText(ActionsPath, asset.ToJson());
            AssetDatabase.ImportAsset(ActionsPath, ImportAssetOptions.ForceUpdate);
            log.AppendLine("Aksi Gameplay/Climb ditambahkan (S turun, W naik)");
        }
        else log.AppendLine("Aksi Gameplay/Climb sudah ada");
        Object.DestroyImmediate(asset);
        var check = AssetDatabase.LoadAssetAtPath<InputActionAsset>(ActionsPath).FindAction("Gameplay/Climb");
        log.AppendLine("Binding Climb: " + string.Join(", ", check.bindings.Select(b => b.isComposite ? "1DAxis" : b.path)));

        var root = PrefabUtility.LoadPrefabContents(PrefabPath);
        var menu = root.GetComponent<SettingsMenu>();
        var so = new SerializedObject(menu);
        var arr = so.FindProperty("rebindRows");
        var rows = new List<RebindRow>();
        for (int i = 0; i < arr.arraySize; i++) rows.Add((RebindRow)arr.GetArrayElementAtIndex(i).objectReferenceValue);
        // Baris = induk tombol (Baris_<label>), tombol = B_<label> berisi RebindRow.
        var template = rows.Last().transform.parent;
        var page = template.parent;
        foreach (var (label, index) in NewRows)
        {
            if (rows.Any(r => { var s = new SerializedObject(r); return s.FindProperty("actionPath").stringValue == "Gameplay/Climb" && s.FindProperty("bindingIndex").intValue == index; }))
                continue;
            var row = Object.Instantiate(template.gameObject, page).transform;
            row.name = "Baris_" + label;
            var text = row.Find("Label").GetComponent<Text>();
            text.text = label.ToUpperInvariant();
            var rr = row.GetComponentInChildren<RebindRow>(true);
            rr.gameObject.name = "B_" + label;
            var rso = new SerializedObject(rr);
            rso.FindProperty("actionPath").stringValue = "Gameplay/Climb";
            rso.FindProperty("bindingIndex").intValue = index;
            rso.FindProperty("bindingText").objectReferenceValue = rr.GetComponentInChildren<Text>(true);
            rso.FindProperty("button").objectReferenceValue = rr.GetComponent<Button>();
            rso.ApplyModifiedPropertiesWithoutUndo();
            rows.Add(rr);
        }
        // 9 baris per kolom: tinggi baris 19 px, jarak 20 px (8 × 20 + 19 = 179 px ≤ 184 px halaman).
        int perCol = Mathf.CeilToInt(rows.Count / 2f);
        for (int i = 0; i < rows.Count; i++)
        {
            int col = i < perCol ? 0 : 1, r = i < perCol ? i : i - perCol;
            var row = (RectTransform)rows[i].transform.parent;
            row.anchoredPosition = new Vector2(col * 220, -r * 20);
            row.sizeDelta = new Vector2(212, 19);
            ((RectTransform)row.Find("Pita")).sizeDelta = new Vector2(212, 19);
            ((RectTransform)row.Find("Label")).anchoredPosition = new Vector2(8, -4);
            var b = (RectTransform)rows[i].transform;
            b.anchoredPosition = new Vector2(124, -2);
            b.sizeDelta = new Vector2(84, 15);
        }
        arr.arraySize = rows.Count;
        for (int i = 0; i < rows.Count; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = rows[i];
        so.ApplyModifiedPropertiesWithoutUndo();
        log.AppendLine($"SettingsPanel: {rows.Count} baris ubah tombol: " + string.Join(", ", rows.Select(r => r.gameObject.name.Substring(2))));
        PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        PrefabUtility.UnloadPrefabContents(root);
        return log.ToString();
    }
}
