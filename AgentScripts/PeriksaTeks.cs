using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Daftar semua Text di scene dan prefab UI (23 Desember 2026): font, ukuran, skala, perataan, isi. Hanya membaca.
// Argumen: "ringkas" (hitungan per font dan scene) atau nama scene/prefab (rincian).
public static class PeriksaTeks
{
    static readonly string[] Scenes = { "SplashScreen", "MainMenu", "LevelSelect", "Ranking", "Level1_RuinedCity", "Level2_Factory", "Level3_ContaminatedZone", "Final_CoreFacility", "Ending", "Cutscene_Ending", "Secret1_ShelterB12", "Secret2_HiddenArmory", "Secret3_CoreLaboratory" };

    public static string Run(string mode)
    {
        var log = new StringBuilder();
        if (mode == "ringkas")
        {
            foreach (var g in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/_Project" }))
            {
                var p = AssetDatabase.GUIDToAssetPath(g); var go = AssetDatabase.LoadAssetAtPath<GameObject>(p);
                var ts = go.GetComponentsInChildren<Text>(true); var tm = go.GetComponentsInChildren<TextMesh>(true);
                if (ts.Length + tm.Length > 0) log.AppendLine($"prefab {p}: {Hitung(ts)}{(tm.Length > 0 ? " TextMesh " + string.Join("/", tm.Select(t => (t.font != null ? t.font.name : "bawaan") + ":" + t.text)) : "")}");
            }
        }
        foreach (var n in Scenes)
        {
            if (mode != "ringkas" && mode != n) continue;
            string path = $"Assets/_Project/Scenes/{n}.unity";
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null) { if (mode == "ringkas") log.AppendLine(n + ": tidak ada"); continue; }
            var s = SceneManager.GetSceneByPath(path); bool sudah = s.isLoaded;
            if (!sudah) s = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            var ts = s.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Text>(true)).ToArray();
            var tm = s.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<TextMesh>(true)).ToArray();
            if (mode == "ringkas") log.AppendLine($"{n}: {Hitung(ts)}{(tm.Length > 0 ? " TextMesh " + tm.Length : "")}");
            else
            {
                foreach (var t in ts) log.AppendLine($"{Jalur(t.transform)} | {(t.font != null ? t.font.name : "-")} {t.fontSize} x{t.transform.localScale.x} {t.alignment} {t.rectTransform.rect.size} pos {t.rectTransform.anchoredPosition} | {t.text.Replace("\n", "\\n")}");
                foreach (var t in tm) log.AppendLine($"TM {Jalur(t.transform)} | {(t.font != null ? t.font.name : "bawaan")} {t.fontSize} cs {t.characterSize} | {t.text.Replace("\n", "\\n")}");
            }
            if (!sudah) EditorSceneManager.CloseScene(s, true);
        }
        return log.ToString();
    }

    static string Hitung(Text[] ts) => ts.Length + " Text (" + string.Join(", ", ts.GroupBy(t => t.font != null ? t.font.name : "-").Select(g => g.Key + " " + g.Count())) + ")";
    static string Jalur(Transform t) { var l = new List<string>(); while (t != null) { l.Insert(0, t.name); t = t.parent; } return string.Join("/", l); }
}
