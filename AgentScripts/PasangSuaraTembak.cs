using System.Linq;
using System.Text;
using LastResistance.Core;
using LastResistance.Weapons;
using UnityEditor;
using UnityEngine;

// Memasang efek suara seputar tembakan (revisi 23 Desember 2026, Tabel Data 15).
// Sebelumnya jalankan: node AgentScripts/suara/bentuk.js Assets/_Project/Audio/SFX
public static class PasangSuaraTembak
{
    const string Sfx = "Assets/_Project/Audio/SFX/", Data = "Assets/_Project/Data/";

    // ID, awalan nama klip, volume, jeda terpendek (detik).
    static readonly (SfxId id, string awalan, float volume, float jeda)[] Daftar =
    {
        (SfxId.RifleFire, "sfx_rifle_fire", 0.75f, 0f),
        (SfxId.PistolFire, "sfx_pistol_fire", 0.75f, 0f),
        (SfxId.ShotgunFire, "sfx_shotgun_fire", 0.75f, 0f),
        (SfxId.SoldierFire, "sfx_soldier_fire", 0.5f, 0.04f),
        (SfxId.SoldierAim, "sfx_soldier_aim", 0.6f, 0.05f),
        (SfxId.BulletHit, "sfx_bullet_hit", 0.4f, 0.05f),
        (SfxId.MutantHit, "sfx_mutant_hit", 0.5f, 0.05f),
        (SfxId.SoldierHit, "sfx_soldier_hit", 0.5f, 0.05f),
        (SfxId.BruteHit, "sfx_brute_hit", 0.55f, 0.05f),
        (SfxId.MutantPain, "sfx_mutant_pain", 0.4f, 0.9f),
        (SfxId.PlayerHit, "sfx_player_hit", 0.8f, 0f),
        (SfxId.GunEmpty, "sfx_gun_empty", 0.7f, 0.35f),
        (SfxId.ReloadStart, "sfx_rifle_reload_start", 0.8f, 0f),
        (SfxId.ReloadInsert, "sfx_rifle_reload_insert", 0.6f, 0f),
        (SfxId.ReloadDone, "sfx_rifle_reload_done", 0.6f, 0f),
        (SfxId.ReloadCancel, "sfx_rifle_reload_cancel", 0.6f, 0.1f),
    };

    // Suara pertempuran lain: klipnya tetap, hanya volumenya diseimbangkan supaya tidak menenggelamkan tembakan.
    static readonly (SfxId id, float volume, float jeda)[] Seimbang =
    {
        (SfxId.MutantAlert, 0.3f, 0.25f), (SfxId.MutantAttack, 0.4f, 0.08f), (SfxId.MutantRage, 0.6f, 0.1f), (SfxId.MutantDeath, 0.45f, 0.08f),
        (SfxId.SoldierDeath, 0.55f, 0.08f), (SfxId.SoldierRadio, 0.5f, 0f),
        (SfxId.BruteRoar, 0.8f, 0f), (SfxId.BruteGrowl, 0.8f, 0f), (SfxId.BruteStomp, 0.6f, 0f), (SfxId.BruteCrash, 0.55f, 0f),
        (SfxId.BruteGrab, 0.7f, 0f), (SfxId.BruteDeath, 0.75f, 0f),
    };

    public static string Run()
    {
        var log = new StringBuilder();
        AssetDatabase.Refresh();
        var lib = AssetDatabase.LoadAssetAtPath<SoundLibrary>(Data + "SoundLibrary.asset");
        foreach (var (id, awalan, volume, jeda) in Daftar)
        {
            var paths = AssetDatabase.FindAssets("t:AudioClip", new[] { Sfx.TrimEnd('/') }).Select(AssetDatabase.GUIDToAssetPath)
                .Where(p => System.Text.RegularExpressions.Regex.IsMatch(p, "/" + awalan + @"_\d\d\.\w+$")).OrderBy(p => p).ToArray();
            foreach (var p in paths) if (id != SfxId.PistolFire && id != SfxId.ShotgunFire) Impor(p);
            var e = lib.entries.FirstOrDefault(x => x.id == id);
            if (e == null) lib.entries.Add(e = new SoundLibrary.Entry { id = id });
            e.clips = paths.Select(AssetDatabase.LoadAssetAtPath<AudioClip>).ToArray();
            e.volume = volume; e.minInterval = jeda;
            log.AppendLine($"{id}: {e.clips.Length} klip, volume {volume}, jeda {jeda}" + (e.clips.Length == 0 ? "  <-- KOSONG" : ""));
        }
        foreach (var (id, volume, jeda) in Seimbang)
        {
            var e = lib.entries.First(x => x.id == id);
            log.AppendLine($"{id}: volume {e.volume} -> {volume}, jeda {jeda}");
            e.volume = volume; e.minInterval = jeda;
        }
        EditorUtility.SetDirty(lib);

        foreach (var g in AssetDatabase.FindAssets("t:RangedWeaponData", new[] { Data.TrimEnd('/') }))
        {
            var w = AssetDatabase.LoadAssetAtPath<RangedWeaponData>(AssetDatabase.GUIDToAssetPath(g));
            w.fireSfx = w.ammoType == AmmoType.Shotgun ? SfxId.ShotgunFire : w.ammoType == AmmoType.Rifle ? SfxId.RifleFire : SfxId.PistolFire;
            EditorUtility.SetDirty(w);
            log.AppendLine(w.name + ": " + w.fireSfx);
        }

        // Penyangga suara 1024 sampel (21 ms) membuat jarak tembakan rifle terdengar pincang; 512 ("Good Latency") separuhnya.
        var audio = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/AudioManager.asset")[0]);
        var minta = audio.FindProperty("m_RequestedDSPBufferSize"); var pakai = audio.FindProperty("m_DSPBufferSize");
        log.AppendLine($"Penyangga suara: {pakai.intValue} (diminta {minta.intValue}) -> 512");
        minta.intValue = 512; pakai.intValue = 512;
        audio.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();
        return log.ToString();
    }

    // Klip sudah mono dan sudah disetel keras-lembutnya, jadi impor tidak boleh menormalkannya lagi. PCM: letupan tetap tajam.
    static void Impor(string path)
    {
        var im = (AudioImporter)AssetImporter.GetAtPath(path);
        im.forceToMono = false;
        var s = im.defaultSampleSettings;
        s.loadType = AudioClipLoadType.DecompressOnLoad; s.compressionFormat = AudioCompressionFormat.PCM; s.preloadAudioData = true;
        s.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate;
        im.defaultSampleSettings = s;
        im.SaveAndReimport();
    }
}
