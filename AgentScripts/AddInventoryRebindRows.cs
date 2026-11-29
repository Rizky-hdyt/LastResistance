using System.Collections.Generic;
using System.Linq;
using LastResistance.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// Settings (GDD 6.8 ubah tombol): menambah baris "Inventory" (Tab) dan "Buang item" (G) ke prefab SettingsPanel dengan
// menyalin baris yang ada. Agar 16 baris muat di atas tombol Default/Kembali, bagian Audio dan Tampilan dirapatkan
// (jarak 16 px) dan baris ubah tombol disusun 2 kolom × 8 baris, jarak 21 px.
public static class AddInventoryRebindRows
{
    const string PrefabPath = "Assets/_Project/Prefabs/UI/SettingsPanel.prefab";
    static readonly (string label, string action)[] NewRows = { ("Inventory", "Gameplay/Inventory"), ("Buang item", "Gameplay/DropItem") };

    static void Y(Transform panel, string name, float y)
    {
        var rt = (RectTransform)panel.Find(name);
        if (rt != null) rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, y);
    }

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

        // Bagian atas dirapatkan.
        Y(panel, "H_Audio", -38); Y(panel, "L_Musik", -54); Y(panel, "MusikSlider", -54); Y(panel, "V_Musik", -54);
        Y(panel, "L_Efek", -70); Y(panel, "EfekSlider", -70); Y(panel, "V_Efek", -70);
        Y(panel, "H_Tampilan", -86); Y(panel, "L_Layar", -102); Y(panel, "LayarPenuh", -102); Y(panel, "L_LayarInfo", -102);
        Y(panel, "H_Kontrol", -118);

        // Baris ubah tombol: 2 kolom × 8 baris.
        int perCol = Mathf.CeilToInt(rows.Count / 2f);
        for (int i = 0; i < rows.Count; i++)
        {
            int col = i < perCol ? 0 : 1, row = i < perCol ? i : i - perCol;
            float x = col == 0 ? 28 : 220, y = -137 - row * 21;
            var b = (RectTransform)rows[i].transform;
            b.anchoredPosition = new Vector2(x + 132, y);
            b.sizeDelta = new Vector2(78, 20);
            var l = (RectTransform)panel.Find("L_" + rows[i].name.Substring(2));
            if (l != null) l.anchoredPosition = new Vector2(x, y);
        }
        arr.arraySize = rows.Count;
        for (int i = 0; i < rows.Count; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = rows[i];
        so.ApplyModifiedPropertiesWithoutUndo();
        string result = $"SettingsPanel: {rows.Count} baris ubah tombol, {perCol} per kolom (" + string.Join(", ", rows.Select(r => r.name.Substring(2))) + ")";
        PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        PrefabUtility.UnloadPrefabContents(root);
        return result;
    }
}
