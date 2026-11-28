using System.Collections.Generic;
using System.Linq;
using LastResistance.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// Settings (GDD 6.8 ubah tombol): menambah baris "Pilih senjata 2" (3) dan "Lempar granat" (Q) ke prefab SettingsPanel
// yang sudah ada, dengan menyalin baris yang ada. Baris lama tidak dibuat ulang, jadi referensi di scene tetap utuh.
// Tata letak 14 baris: 2 kolom × 7 baris, jarak 21 px (BuildMenus memakai susunan yang sama).
public static class AddWeaponRebindRows
{
    const string PrefabPath = "Assets/_Project/Prefabs/UI/SettingsPanel.prefab";
    static readonly (string label, string action)[] NewRows = { ("Pilih senjata 2", "Gameplay/SelectRanged2"), ("Lempar granat", "Gameplay/ThrowGrenade") };

    public static string Run()
    {
        var root = PrefabUtility.LoadPrefabContents(PrefabPath);
        var menu = root.GetComponent<SettingsMenu>();
        var so = new SerializedObject(menu);
        var arr = so.FindProperty("rebindRows");
        var rows = new List<RebindRow>();
        for (int i = 0; i < arr.arraySize; i++) rows.Add((RebindRow)arr.GetArrayElementAtIndex(i).objectReferenceValue);
        var panel = rows[0].transform.parent;
        var template = rows.Last();
        var templateLabel = panel.Find("L_" + template.name.Substring(2));

        foreach (var (label, action) in NewRows)
        {
            if (rows.Any(r => new SerializedObject(r).FindProperty("actionPath").stringValue == action)) continue;
            var b = Object.Instantiate(template.gameObject, panel); b.name = "B_" + label;
            var l = Object.Instantiate(templateLabel.gameObject, panel); l.name = "L_" + label;
            l.GetComponent<Text>().text = label;
            var rr = b.GetComponent<RebindRow>();
            var rso = new SerializedObject(rr);
            rso.FindProperty("actionPath").stringValue = action;
            rso.FindProperty("bindingIndex").intValue = 0;
            rso.FindProperty("bindingText").objectReferenceValue = b.GetComponentInChildren<Text>();
            rso.FindProperty("button").objectReferenceValue = b.GetComponent<Button>();
            rso.ApplyModifiedPropertiesWithoutUndo();
            rows.Add(rr);
        }

        // Susun ulang: 2 kolom × 7 baris.
        for (int i = 0; i < rows.Count; i++)
        {
            int col = i < 7 ? 0 : 1, row = i < 7 ? i : i - 7;
            float x = col == 0 ? 28 : 220, y = -152 - row * 21;
            var b = (RectTransform)rows[i].transform;
            b.anchoredPosition = new Vector2(x + 132, y);
            b.sizeDelta = new Vector2(78, 20);
            var l = (RectTransform)panel.Find("L_" + rows[i].name.Substring(2));
            if (l != null) l.anchoredPosition = new Vector2(x, y);
        }
        arr.arraySize = rows.Count;
        for (int i = 0; i < rows.Count; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = rows[i];
        so.ApplyModifiedPropertiesWithoutUndo();
        string result = $"SettingsPanel: {rows.Count} baris ubah tombol (" + string.Join(", ", rows.Select(r => r.name.Substring(2))) + ")";
        PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        PrefabUtility.UnloadPrefabContents(root);
        return result;
    }
}
