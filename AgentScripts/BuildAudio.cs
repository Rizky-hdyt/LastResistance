using System.Collections.Generic;
using System.Linq;
using System.Text;
using LastResistance.Core;
using LastResistance.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Audio prototipe (GDD 8): salinan klip terpilih dari "Assets/AUDIO PGIM" dengan nama sesuai Art & Audio Guide 7,
// SoundLibrary, suara senjata di data pistol, dan GameAudio di scene. File asli tidak diubah.
public static class BuildAudio
{
    const string Root = "Assets/_Project";
    const string Src = "Assets/AUDIO PGIM/AUDIO PGIM/";
    const string J = Src + "MUTANT/The Essential Retro Video Game Sound Effects Collection [512 sounds] By Juhani Junkala/";
    const string KImpact = Src + "SENJATA PEMAIN/kenney_impact-sounds/Audio/";
    const string KRpg = Src + "OBJEK UI/kenney_rpg-audio/Audio/";
    const string BgmDir = Root + "/Audio/BGM/";
    const string SfxDir = Root + "/Audio/SFX/";

    // nama tujuan → file sumber
    static readonly (string dst, string src)[] Files =
    {
        ("bgm_ruined_city_loop.ogg", Src + "BGM/Juhani Junkala - Post Apocalyptic Wastelands [Loop Ready].ogg"),
        ("bgm_main_menu_loop.ogg", Src + "BGM/EmptyCity.ogg"),
        ("sfx_ui_hover_01.wav", J + "General Sounds/Menu Sounds/sfx_menu_move1.wav"),
        ("sfx_ui_pause_01.wav", J + "General Sounds/Pause Sounds/sfx_sounds_pause1_in.wav"),
        ("sfx_ui_resume_01.wav", J + "General Sounds/Pause Sounds/sfx_sounds_pause1_out.wav"),
        ("sfx_medkit_start_01.ogg", KRpg + "cloth1.ogg"),
        ("sfx_medkit_done_01.wav", J + "General Sounds/Positive Sounds/sfx_sounds_powerup10.wav"),
        ("sfx_medkit_cancel_01.wav", J + "General Sounds/Negative Sounds/sfx_sounds_error1.wav"),
        ("sfx_player_land_01.wav", J + "Movement/Jumping and Landing/sfx_movement_jump9_landing.wav"),
        ("sfx_player_hit_01.wav", J + "General Sounds/Simple Damage Sounds/sfx_damage_hit2.wav"),
        ("sfx_player_death_01.wav", J + "Death Screams/Human/sfx_deathscream_human1.wav"),
        ("sfx_melee_swing_01.wav", J + "Weapons/Melee/sfx_wpn_sword1.wav"),
        ("sfx_melee_swing_02.wav", J + "Weapons/Melee/sfx_wpn_sword2.wav"),
        ("sfx_melee_hit_01.ogg", KImpact + "impactPunch_heavy_000.ogg"),
        ("sfx_melee_hit_02.ogg", KImpact + "impactPunch_heavy_001.ogg"),
        ("sfx_pistol_fire_01.wav", J + "Weapons/Single Shot Sounds/sfx_weapon_singleshot2.wav"),
        ("sfx_pistol_reload_01.wav", Src + "SENJATA PEMAIN/reload.wav"),
        ("sfx_gun_empty_01.wav", J + "Weapons/Out of Ammo/sfx_wpn_noammo1.wav"),
        ("sfx_bullet_hit_01.wav", J + "General Sounds/Impacts/sfx_sounds_impact1.wav"),
        ("sfx_chest_open_01.ogg", KRpg + "metalLatch.ogg"),
        ("sfx_item_pickup_weapon_01.wav", Src + "SENJATA PEMAIN/pickupCoin.wav"),
        ("sfx_checkpoint_01.wav", J + "General Sounds/Positive Sounds/sfx_sounds_powerup2.wav"),
        ("raw_mutant_alert.ogg", Src + "MUTANT/monster-snarl-5.ogg"),
        ("raw_mutant_attack.ogg", Src + "MUTANT/monster-snarl-attack.ogg"),
        ("raw_mutant_rage.ogg", Src + "MUTANT/monsters-snarls-3.ogg"),
        ("sfx_mutant_hit_01.wav", J + "General Sounds/Simple Damage Sounds/sfx_damage_hit5.wav"),
        ("sfx_mutant_death_01.wav", J + "Death Screams/Alien/sfx_deathscream_alien1.wav"),
        ("sfx_ui_click_01.wav", J + "General Sounds/Menu Sounds/sfx_menu_select1.wav"),
        ("sfx_ui_gameover_01.wav", J + "General Sounds/Negative Sounds/sfx_sounds_negative1.wav"),
        ("sfx_debris_crack_01.ogg", KImpact + "impactMining_000.ogg"),
        ("sfx_debris_crack_02.ogg", KImpact + "impactMining_001.ogg"),
        ("sfx_debris_crash_01.wav", J + "Explosions/Shortest/sfx_exp_shortest_hard1.wav"),
        // Soldier (GDD 5.1, 8.3). Panggilan radio sfx_soldier_radio_0x dibuat BuildOpeningAudio.BuildSoldierRadio (VoxCPM2).
        ("sfx_soldier_fire_01.wav", J + "Weapons/Single Shot Sounds/sfx_weapon_singleshot7.wav"),
        ("sfx_soldier_fire_02.wav", J + "Weapons/Single Shot Sounds/sfx_weapon_singleshot8.wav"),
        ("sfx_soldier_aim_01.wav", J + "Weapons/Out of Ammo/sfx_wpn_reload.wav"),
        ("sfx_soldier_hit_01.wav", J + "General Sounds/Simple Damage Sounds/sfx_damage_hit3.wav"),
        ("sfx_soldier_death_01.wav", J + "Death Screams/Human/sfx_deathscream_human3.wav"),
        ("sfx_soldier_death_02.wav", J + "Death Screams/Human/sfx_deathscream_human6.wav"),
        ("sfx_door_open_01.ogg", KRpg + "doorOpen_1.ogg"),
        ("sfx_door_open_02.ogg", KRpg + "doorOpen_2.ogg"),
        // Senjata tambahan dan granat (GDD 8.3).
        ("sfx_rifle_fire_01.wav", J + "Weapons/Single Shot Sounds/sfx_weapon_singleshot10.wav"),
        ("sfx_shotgun_fire_01.wav", J + "Weapons/Shotgun/sfx_weapon_shotgun1.wav"),
        ("sfx_grenade_throw_01.wav", J + "Weapons/Melee/sfx_wpn_sword3.wav"),
        ("sfx_grenade_explode_01.wav", J + "Explosions/Medium Length/sfx_exp_medium3.wav"),
    };

    // ID → (awalan nama file, volume)
    static readonly (SfxId id, string prefix, float volume)[] Library =
    {
        // PlayerJump sengaja tanpa klip (dihapus atas permintaan tim, 26 Nov 2026).
        (SfxId.PlayerLand, "sfx_player_land", 0.5f),
        (SfxId.PlayerHit, "sfx_player_hit", 0.9f),
        (SfxId.PlayerDeath, "sfx_player_death", 0.9f),
        (SfxId.MeleeSwing, "sfx_melee_swing", 0.7f),
        (SfxId.MeleeHit, "sfx_melee_hit", 0.9f),
        (SfxId.GunEmpty, "sfx_gun_empty", 0.8f),
        (SfxId.BulletHit, "sfx_bullet_hit", 0.4f),
        (SfxId.ChestOpen, "sfx_chest_open", 0.9f),
        (SfxId.WeaponPickup, "sfx_item_pickup_weapon", 0.8f),
        (SfxId.Checkpoint, "sfx_checkpoint", 0.8f),
        (SfxId.MutantAlert, "sfx_mutant_alert", 0.7f),
        (SfxId.MutantAttack, "sfx_mutant_attack", 0.8f),
        (SfxId.MutantRage, "sfx_mutant_rage", 0.9f),
        (SfxId.MutantHit, "sfx_mutant_hit", 0.7f),
        (SfxId.MutantDeath, "sfx_mutant_death", 0.8f),
        (SfxId.UiClick, "sfx_ui_click", 0.8f),
        (SfxId.UiGameOver, "sfx_ui_gameover", 0.9f),
        (SfxId.DebrisCrack, "sfx_debris_crack", 0.9f),
        (SfxId.DebrisCrash, "sfx_debris_crash", 0.8f),
        (SfxId.UiHover, "sfx_ui_hover", 0.5f),
        (SfxId.UiPause, "sfx_ui_pause", 0.8f),
        (SfxId.UiResume, "sfx_ui_resume", 0.8f),
        (SfxId.MedkitStart, "sfx_medkit_start", 0.9f),
        (SfxId.MedkitDone, "sfx_medkit_done", 0.8f),
        (SfxId.MedkitCancel, "sfx_medkit_cancel", 0.7f),
        (SfxId.SoldierAim, "sfx_soldier_aim", 0.6f),
        (SfxId.SoldierFire, "sfx_soldier_fire", 0.7f),
        (SfxId.SoldierHit, "sfx_soldier_hit", 0.7f),
        (SfxId.SoldierDeath, "sfx_soldier_death", 0.8f),
        (SfxId.SoldierRadio, "sfx_soldier_radio", 0.95f),
        (SfxId.DoorOpen, "sfx_door_open", 0.8f),
        (SfxId.GrenadeThrow, "sfx_grenade_throw", 0.7f),
        (SfxId.GrenadeExplode, "sfx_grenade_explode", 1f),
    };

    // Geraman Mutant aslinya 17–19 detik: potong bagian paling keras menjadi efek sekali bunyi.
    static readonly (string raw, string final, float seconds)[] Trims =
    {
        ("raw_mutant_alert.ogg", "sfx_mutant_alert_01.wav", 1.2f),
        ("raw_mutant_attack.ogg", "sfx_mutant_attack_01.wav", 0.8f),
        ("raw_mutant_rage.ogg", "sfx_mutant_rage_01.wav", 1.5f),
    };

    static string TrimLoudest(AudioClip clip, string outPath, float seconds)
    {
        int ch = clip.channels, freq = clip.frequency;
        var data = new float[clip.samples * ch];
        clip.GetData(data, 0);
        // Mono
        var mono = new float[clip.samples];
        for (int i = 0; i < clip.samples; i++) { float s = 0; for (int c = 0; c < ch; c++) s += data[i * ch + c]; mono[i] = s / ch; }
        int win = Mathf.Min(mono.Length, Mathf.RoundToInt(seconds * freq));
        // Jendela dengan energi terbesar (jumlah kuadrat bergeser)
        double sum = 0; for (int i = 0; i < win; i++) sum += mono[i] * mono[i];
        double best = sum; int bestStart = 0;
        for (int i = win; i < mono.Length; i++)
        {
            sum += mono[i] * mono[i] - mono[i - win] * mono[i - win];
            if (sum > best) { best = sum; bestStart = i - win + 1; }
        }
        var seg = new float[win];
        System.Array.Copy(mono, bestStart, seg, 0, win);
        int fadeIn = Mathf.Min(win / 4, freq / 100), fadeOut = Mathf.Min(win / 3, freq * 8 / 100); // 10 ms / 80 ms
        for (int i = 0; i < fadeIn; i++) seg[i] *= i / (float)fadeIn;
        for (int i = 0; i < fadeOut; i++) seg[win - 1 - i] *= i / (float)fadeOut;
        // Normalisasi puncak ke 0,9
        float peak = 0; foreach (var v in seg) peak = Mathf.Max(peak, Mathf.Abs(v));
        if (peak > 0.0001f) for (int i = 0; i < win; i++) seg[i] *= 0.9f / peak;
        WriteWav(outPath, seg, freq);
        return $"{bestStart / (float)freq:0.00}–{(bestStart + win) / (float)freq:0.00} s";
    }

    static void WriteWav(string path, float[] samples, int freq)
    {
        using (var fs = new System.IO.FileStream(path, System.IO.FileMode.Create))
        using (var w = new System.IO.BinaryWriter(fs))
        {
            int bytes = samples.Length * 2;
            w.Write(Encoding.ASCII.GetBytes("RIFF")); w.Write(36 + bytes); w.Write(Encoding.ASCII.GetBytes("WAVE"));
            w.Write(Encoding.ASCII.GetBytes("fmt ")); w.Write(16); w.Write((short)1); w.Write((short)1);
            w.Write(freq); w.Write(freq * 2); w.Write((short)2); w.Write((short)16);
            w.Write(Encoding.ASCII.GetBytes("data")); w.Write(bytes);
            foreach (var s in samples) w.Write((short)Mathf.Clamp(Mathf.RoundToInt(s * 32767f), -32768, 32767));
        }
    }

    public static string Run()
    {
        var log = new StringBuilder();
        int copied = 0;
        // Salinan lama yang tidak dipakai lagi (versi sebelumnya builder ini).
        foreach (var old in new[] { "sfx_mutant_alert_01.ogg", "sfx_mutant_attack_01.ogg", "sfx_mutant_rage_01.ogg", "sfx_player_jump_01.wav" })
            if (AssetDatabase.LoadAssetAtPath<AudioClip>(SfxDir + old) != null) AssetDatabase.DeleteAsset(SfxDir + old);
        foreach (var (dst, src) in Files)
        {
            string path = (dst.StartsWith("bgm_") ? BgmDir : SfxDir) + dst;
            if (AssetDatabase.LoadAssetAtPath<AudioClip>(path) == null)
            {
                if (!AssetDatabase.CopyAsset(src, path)) { log.AppendLine("GAGAL salin: " + src); continue; }
                copied++;
            }
            var ai = (AudioImporter)AssetImporter.GetAtPath(path);
            var s = ai.defaultSampleSettings;
            if (dst.StartsWith("bgm_"))
            {
                ai.forceToMono = false;
                s.loadType = AudioClipLoadType.Streaming;   // musik panjang: di-stream (Art & Audio Guide 7)
                s.compressionFormat = AudioCompressionFormat.Vorbis;
                s.quality = 0.6f;
            }
            else
            {
                ai.forceToMono = true;                      // SFX mono (Art & Audio Guide 7)
                s.loadType = AudioClipLoadType.DecompressOnLoad;
                s.compressionFormat = AudioCompressionFormat.ADPCM;
            }
            ai.defaultSampleSettings = s;
            ai.SaveAndReimport();
        }
        log.AppendLine($"Klip: {Files.Length} ({copied} baru disalin) ke Audio/BGM dan Audio/SFX");

        foreach (var (raw, final, seconds) in Trims)
        {
            var rawClip = AssetDatabase.LoadAssetAtPath<AudioClip>(SfxDir + raw);
            if (rawClip == null) continue;
            rawClip.LoadAudioData();
            float rawLength = rawClip.length;
            string range = TrimLoudest(rawClip, SfxDir + final, seconds);
            AssetDatabase.DeleteAsset(SfxDir + raw);
            AssetDatabase.ImportAsset(SfxDir + final);
            var ai = (AudioImporter)AssetImporter.GetAtPath(SfxDir + final);
            var s = ai.defaultSampleSettings;
            ai.forceToMono = true; s.loadType = AudioClipLoadType.DecompressOnLoad; s.compressionFormat = AudioCompressionFormat.ADPCM;
            ai.defaultSampleSettings = s; ai.SaveAndReimport();
            log.AppendLine($"Dipotong: {final} ({seconds} s, bagian {range} dari klip {rawLength:0.0} s)");
        }

        // SoundLibrary
        string libPath = Root + "/Data/SoundLibrary.asset";
        var lib = AssetDatabase.LoadAssetAtPath<SoundLibrary>(libPath);
        if (lib == null) { lib = ScriptableObject.CreateInstance<SoundLibrary>(); AssetDatabase.CreateAsset(lib, libPath); }
        lib.entries = new List<SoundLibrary.Entry>();
        foreach (var (id, prefix, vol) in Library)
        {
            var clips = AssetDatabase.FindAssets(prefix + "_", new[] { SfxDir.TrimEnd('/') })
                .Select(g => AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(g)))
                .Where(c => c != null && c.name.StartsWith(prefix + "_")).OrderBy(c => c.name).ToArray();
            lib.entries.Add(new SoundLibrary.Entry { id = id, clips = clips, volume = vol });
            if (clips.Length == 0) log.AppendLine("PERINGATAN: tidak ada klip untuk " + id);
        }
        EditorUtility.SetDirty(lib);

        // Suara senjata di data pistol
        var pistol = AssetDatabase.LoadAssetAtPath<RangedWeaponData>(Root + "/Data/Weapon_Pistol_Common.asset");
        pistol.fireSound = AssetDatabase.LoadAssetAtPath<AudioClip>(SfxDir + "sfx_pistol_fire_01.wav");
        pistol.reloadSound = AssetDatabase.LoadAssetAtPath<AudioClip>(SfxDir + "sfx_pistol_reload_01.wav");
        EditorUtility.SetDirty(pistol);

        // GameAudio di scene
        var scene = EditorSceneManager.OpenScene(Root + "/Scenes/Level1_RuinedCity.unity", OpenSceneMode.Single);
        foreach (var g in scene.GetRootGameObjects().Where(g => g.name == "GameAudio")) Object.DestroyImmediate(g);
        var ga = new GameObject("GameAudio").AddComponent<GameAudio>();
        var so = new SerializedObject(ga);
        so.FindProperty("library").objectReferenceValue = lib;
        so.FindProperty("music").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(BgmDir + "bgm_ruined_city_loop.ogg");
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        log.AppendLine("SoundLibrary: " + string.Join(", ", lib.entries.Select(e => $"{e.id}×{e.clips.Length}")));
        log.AppendLine("GameAudio di scene dengan BGM Ruined City (loop)");
        return log.ToString();
    }
}
