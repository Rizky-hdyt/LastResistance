using System.Collections.Generic;
using System.Linq;
using System.Text;
using LastResistance.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Musik per area, musik boss, dan jingle Area Clear (GDD 8.2, 22 Desember 2026). Bisa dijalankan ulang.
// Volume lagu (Tabel Data 14) dihitung dari hasil ukur RMS agar lagu boss tidak jauh lebih keras daripada musik area.
public static class PasangMusik
{
    const string Bgm = "Assets/_Project/Audio/BGM/", Jingle = "Assets/_Project/Audio/SFX/sfx_ui_area_clear_01.wav";
    static AudioClip Clip(string p) => AssetDatabase.LoadAssetAtPath<AudioClip>(p) ?? throw new System.Exception("Tidak ada: " + p);

    public static string Run()
    {
        if (EditorApplication.isPlaying) return "Hentikan Play mode dulu";
        for (int i = 0; i < EditorSceneManager.sceneCount; i++)
            if (EditorSceneManager.GetSceneAt(i).isDirty) return "Ada scene yang belum disimpan: " + EditorSceneManager.GetSceneAt(i).path;
        string before = EditorSceneManager.GetActiveScene().path;
        var log = new StringBuilder();
        AssetDatabase.Refresh();

        // Pengaturan impor sama dengan Art & Audio Guide 7: BGM streaming Vorbis 0,6; SFX mono ADPCM.
        foreach (var n in new[] { "bgm_factory_loop", "bgm_contaminated_zone_loop", "bgm_boss_loop" })
        {
            var ai = (AudioImporter)AssetImporter.GetAtPath(Bgm + n + ".ogg");
            var s = ai.defaultSampleSettings;
            s.loadType = AudioClipLoadType.Streaming; s.compressionFormat = AudioCompressionFormat.Vorbis; s.quality = 0.6f; s.preloadAudioData = false;
            ai.defaultSampleSettings = s; ai.SaveAndReimport();
        }
        var ji = (AudioImporter)AssetImporter.GetAtPath(Jingle);
        var js = ji.defaultSampleSettings;
        js.loadType = AudioClipLoadType.DecompressOnLoad; js.compressionFormat = AudioCompressionFormat.ADPCM;
        ji.forceToMono = true; ji.defaultSampleSettings = js; ji.SaveAndReimport();

        var lib = AssetDatabase.LoadAssetAtPath<SoundLibrary>("Assets/_Project/Data/SoundLibrary.asset");
        var e = lib.Get(SfxId.AreaClear);
        if (e == null) { e = new SoundLibrary.Entry { id = SfxId.AreaClear, volume = 0.8f }; lib.entries.Add(e); }
        e.clips = new[] { Clip(Jingle) };
        lib.bossMusic = Clip(Bgm + "bgm_boss_loop.ogg");
        lib.tracks = new Dictionary<string, float> { { "bgm_main_menu_loop", 1f }, { "bgm_ruined_city_loop", 0.65f }, { "bgm_factory_loop", 1f }, { "bgm_contaminated_zone_loop", 1f }, { "bgm_boss_loop", 0.5f } }
            .Select(k => new SoundLibrary.Track { clip = Clip(Bgm + k.Key + ".ogg"), volume = k.Value }).ToList();
        EditorUtility.SetDirty(lib); AssetDatabase.SaveAssets();
        log.AppendLine($"SoundLibrary: {lib.entries.Count} efek, {lib.tracks.Count} lagu, boss {lib.bossMusic.name}");

        foreach (var (scene, bgm) in new[] { ("Level2_Factory", "bgm_factory_loop"), ("Level3_ContaminatedZone", "bgm_contaminated_zone_loop") })
        {
            var sc = EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{scene}.unity", OpenSceneMode.Single);
            var so = new SerializedObject(Object.FindAnyObjectByType<GameAudio>(FindObjectsInactive.Include));
            so.FindProperty("music").objectReferenceValue = Clip(Bgm + bgm + ".ogg");
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.MarkSceneDirty(sc);
            log.AppendLine($"{scene}: {bgm}, tersimpan {EditorSceneManager.SaveScene(sc)}");
        }
        if (!string.IsNullOrEmpty(before)) EditorSceneManager.OpenScene(before, OpenSceneMode.Single);
        return log.ToString();
    }
}
