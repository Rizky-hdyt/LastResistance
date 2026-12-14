using System.Collections.Generic;
using System.Linq;
using UnityEditor;
// 14 Desember 2026 (permintaan tim): cutscene pembuka dihapus. Ruined City langsung dimulai dari menu Pilih Map.
// Scene Cutscene_Opening dan 10 aset yang hanya dipakai scene itu dihapus; gambar panel lain tetap (dipakai cutscene ending).
public static class HapusCutscenePembuka
{
    public static string Run()
    {
        const string S = "Assets/_Project/";
        var paths = new[]
        {
            "Scenes/Cutscene_Opening.unity",
            "Audio/SFX/Cutscene/sfx_opening_boom.wav", "Audio/SFX/Cutscene/sfx_opening_listrik_padam.wav",
            "Audio/SFX/Cutscene/sfx_opening_geraman.wav", "Audio/SFX/Cutscene/sfx_opening_guntur.wav",
            "Art/Cutscenes/Opening/Layers/P3_DialGlow.png", "Art/Cutscenes/Opening/Layers/P3_Needle.png", "Art/Cutscenes/Opening/Layers/P3_Dust.png",
            "Art/Cutscenes/Opening/Layers/P3_Led.png", "Art/Cutscenes/Opening/Layers/P3_Wave.png", "Art/Cutscenes/Opening/Layers/P3_Room.png",
        }.Select(p => S + p).Where(p => AssetDatabase.LoadMainAssetAtPath(p) != null).ToArray();
        var failed = new List<string>();
        AssetDatabase.DeleteAssets(paths, failed);
        EditorBuildSettings.scenes = EditorBuildSettings.scenes.Where(s => !s.path.EndsWith("Cutscene_Opening.unity")).ToArray();
        return $"dihapus {paths.Length - failed.Count}, gagal {failed.Count}; Build Settings: {string.Join(", ", EditorBuildSettings.scenes.Select(s => System.IO.Path.GetFileNameWithoutExtension(s.path)))}";
    }
}
