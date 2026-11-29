using System.Linq;
using System.Text;
using LastResistance.Core;
using LastResistance.Enemies;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Revisi 29 Nov 2026: hapus tulisan "Kelompok 6 - Prototipe" di Main Menu, semua label penjelas di level (nama segmen,
// jebakan, letak peti, dan lain-lain), petunjuk radio Soldier, dan narasi suara (dubbing) cutscene pembuka.
public static class CleanupTextsAndVoice
{
    const string Scenes = "Assets/_Project/Scenes/";
    const string VoiceDir = "Assets/_Project/Audio/Voice";

    public static string Run()
    {
        var log = new StringBuilder();

        // Main Menu: catatan "Kelompok 6 - Prototipe".
        var menu = EditorSceneManager.OpenScene(Scenes + "MainMenu.unity", OpenSceneMode.Single);
        var note = GameObject.Find("UI/Area/Catatan");
        if (note != null) { Object.DestroyImmediate(note); log.AppendLine("MainMenu: Catatan dihapus"); }
        EditorSceneManager.SaveScene(menu);

        // Level 1: semua label TextMesh di bawah Level (kecuali penanda [E]), wadah _Labels, petunjuk radio Soldier.
        var level = EditorSceneManager.OpenScene(Scenes + "Level1_RuinedCity.unity", OpenSceneMode.Single);
        int n = 0;
        foreach (var tm in Object.FindObjectsByType<TextMesh>(FindObjectsInactive.Include).ToArray())
        {
            if (tm == null || tm.text == "[E]" || !tm.gameObject.name.StartsWith("Label")) continue;
            Object.DestroyImmediate(tm.gameObject); n++;
        }
        var labels = GameObject.Find("Level/_Labels");
        if (labels != null && labels.transform.childCount == 0) Object.DestroyImmediate(labels);
        log.AppendLine($"Level1: {n} label dihapus");
        foreach (var sq in Object.FindObjectsByType<SoldierSquad>(FindObjectsInactive.Include))
        {
            var so = new SerializedObject(sq);
            so.FindProperty("showRadioHint").boolValue = false;
            so.ApplyModifiedPropertiesWithoutUndo();
            log.AppendLine($"Level1: petunjuk radio {sq.name} dimatikan");
        }
        EditorSceneManager.MarkSceneDirty(level);
        EditorSceneManager.SaveScene(level);

        // Cutscene pembuka: lepas narasi suara dari semua panel, lalu hapus folder Voice (masih ada di riwayat git).
        var cut = EditorSceneManager.OpenScene(Scenes + "Cutscene_Opening.unity", OpenSceneMode.Single);
        var player = Object.FindAnyObjectByType<CutscenePlayer>(FindObjectsInactive.Include);
        var sp = new SerializedObject(player);
        var panels = sp.FindProperty("panels");
        for (int i = 0; i < panels.arraySize; i++) panels.GetArrayElementAtIndex(i).FindPropertyRelative("voice").arraySize = 0;
        sp.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.MarkSceneDirty(cut);
        EditorSceneManager.SaveScene(cut);
        log.AppendLine($"Cutscene_Opening: narasi suara dilepas dari {panels.arraySize} panel");
        if (AssetDatabase.IsValidFolder(VoiceDir))
            log.AppendLine("Folder Audio/Voice dihapus: " + AssetDatabase.DeleteAsset(VoiceDir));

        return log.ToString();
    }
}
