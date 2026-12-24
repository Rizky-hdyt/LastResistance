using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

// Memasang 40 efek suara action-shooter kelas studio (Michel Baradari, q009, SpringySpringo, Kenney, CC0)
// dengan rantai mastering "Warm Action-Shooter" (low-shelf bass punch + de-harshing LP agar TIDAK cempreng,
// karakter tebal & nendang ala Metal Slug / Broforce / Huntdown / Dead Cells).
// DIGANTIKAN 23 Desember 2026: suara tembakan, kena, dan reload sekarang dari AgentScripts/suara/bentuk.js dan PasangSuaraTembak.cs.
// Skrip ini menimpa klip baru, jangan dijalankan lagi.
public static class InstallRealAudio
{
    const string Pro = @"C:\Users\Lenovo\.gemini\antigravity-cli\brain\a3a719c1-31e9-4a86-b271-1819c7843b6e\scratch\pro_audio\";
    const string Cc0 = @"C:\Users\Lenovo\.gemini\antigravity-cli\brain\a3a719c1-31e9-4a86-b271-1819c7843b6e\scratch\cc0_audio\";
    const string Pgim = "Assets/AUDIO PGIM/AUDIO PGIM/";
    const string KImpact = Pgim + "SENJATA PEMAIN/kenney_impact-sounds/Audio/";
    const string KRpg = Pgim + "OBJEK UI/kenney_rpg-audio/Audio/";
    const string SfxDir = "Assets/_Project/Audio/SFX/";
    const string TmpDir = "Assets/_Project/Audio/_TmpImport/";

    struct Job
    {
        public string dst;
        public string src;
        public float maxSec;
        public float pitch;     // <1 = lebih tebal/berat
        public float bassBoost; // +gain low-shelf (< 260 Hz) agar tebal tidak cempreng
        public float lpCutoff;  // low-pass de-harshing (Hz), 0 = tanpa filter
        public float drive;     // saturasi hangat (1.0 - 1.5)
        public float peak;
    }

    static readonly Job[] Jobs =
    {
        // --- Senjata Pemain (tebal, nendang, hangat ala action shooter 2D) ---
        new Job { dst = "sfx_rifle_fire_01.wav",         src = Pro + @"shots\shots\rifle.wav",            maxSec = 0.34f, pitch = 0.94f, bassBoost = 1.10f, lpCutoff = 4600f, drive = 1.35f, peak = 0.94f },
        new Job { dst = "sfx_pistol_fire_01.wav",        src = Pro + @"shots\shots\pistol.wav",           maxSec = 0.30f, pitch = 0.95f, bassBoost = 0.95f, lpCutoff = 4800f, drive = 1.30f, peak = 0.90f },
        new Job { dst = "sfx_shotgun_fire_01.wav",       src = Pro + @"shots\shots\shotgun.wav",          maxSec = 0.52f, pitch = 0.90f, bassBoost = 1.30f, lpCutoff = 4200f, drive = 1.40f, peak = 0.95f },
        new Job { dst = "sfx_pistol_reload_01.wav",      src = Cc0 + @"assaultriflereload1.wav",          maxSec = 1.45f, pitch = 0.92f, bassBoost = 0.65f, lpCutoff = 4400f, drive = 1.15f, peak = 0.88f },
        new Job { dst = "sfx_gun_empty_01.wav",          src = Pro + @"q009-sounds\q009\outofammo.ogg",   maxSec = 0.22f, pitch = 0.90f, bassBoost = 0.60f, lpCutoff = 3800f, drive = 1.15f, peak = 0.85f },
        new Job { dst = "sfx_bullet_hit_01.wav",         src = KImpact + "impactPunch_medium_003.ogg",    maxSec = 0.16f, pitch = 0.95f, bassBoost = 0.90f, lpCutoff = 3800f, drive = 1.25f, peak = 0.84f },

        // --- Gerak, Melee, Granat, Medkit, Pickup, Checkpoint ---
        new Job { dst = "sfx_player_land_01.wav",        src = KRpg + "footstep04.ogg",                   maxSec = 0.20f, pitch = 0.72f, bassBoost = 1.20f, lpCutoff = 2600f, drive = 1.20f, peak = 0.82f },
        new Job { dst = "sfx_player_hit_01.wav",         src = KImpact + "impactPunch_heavy_002.ogg",     maxSec = 0.28f, pitch = 0.85f, bassBoost = 1.10f, lpCutoff = 3200f, drive = 1.30f, peak = 0.90f },
        new Job { dst = "sfx_player_death_01.wav",       src = Pro + @"monsters_mb\monster\painb.wav",    maxSec = 0.85f, pitch = 0.84f, bassBoost = 0.95f, lpCutoff = 3200f, drive = 1.25f, peak = 0.90f },
        new Job { dst = "sfx_melee_swing_01.wav",        src = Cc0 + @"swishes\swishes\swish-1.wav",      maxSec = 0.24f, pitch = 0.78f, bassBoost = 0.90f, lpCutoff = 3000f, drive = 1.20f, peak = 0.88f },
        new Job { dst = "sfx_melee_swing_02.wav",        src = Cc0 + @"swishes\swishes\swish-4.wav",      maxSec = 0.24f, pitch = 0.74f, bassBoost = 0.90f, lpCutoff = 3000f, drive = 1.20f, peak = 0.88f },
        new Job { dst = "sfx_grenade_throw_01.wav",      src = Cc0 + @"swishes\swishes\swish-7.wav",      maxSec = 0.24f, pitch = 0.95f, bassBoost = 0.70f, lpCutoff = 3400f, drive = 1.15f, peak = 0.86f },
        new Job { dst = "sfx_grenade_explode_01.wav",    src = Pro + @"explosions\explosions\explode.wav",maxSec = 1.55f, pitch = 0.88f, bassBoost = 1.40f, lpCutoff = 3600f, drive = 1.45f, peak = 0.96f },
        new Job { dst = "sfx_debris_crash_01.wav",       src = Pro + @"explosions\explosions\explodemini.wav", maxSec = 0.95f, pitch = 0.82f, bassBoost = 1.25f, lpCutoff = 3400f, drive = 1.35f, peak = 0.92f },
        new Job { dst = "sfx_item_pickup_weapon_01.wav", src = Pro + @"q009-sounds\q009\weapswitch.ogg",  maxSec = 0.42f, pitch = 0.92f, bassBoost = 0.75f, lpCutoff = 4000f, drive = 1.20f, peak = 0.86f },
        new Job { dst = "sfx_checkpoint_01.wav",         src = Cc0 + @"sfx100\bell_02.ogg",               maxSec = 0.75f, pitch = 0.78f, bassBoost = 0.75f, lpCutoff = 2800f, drive = 1.10f, peak = 0.78f },
        new Job { dst = "sfx_medkit_done_01.wav",        src = Cc0 + @"sfx100\bell_01.ogg",               maxSec = 0.65f, pitch = 0.88f, bassBoost = 0.65f, lpCutoff = 3000f, drive = 1.10f, peak = 0.76f },
        new Job { dst = "sfx_medkit_cancel_01.wav",      src = KImpact + "impactWood_medium_001.ogg",     maxSec = 0.20f, pitch = 0.78f, bassBoost = 0.80f, lpCutoff = 2400f, drive = 1.15f, peak = 0.76f },

        // --- Soldier (tembakan karabin q009 tebal & beda dari senapan Rex) ---
        new Job { dst = "sfx_soldier_aim_01.wav",        src = Pro + @"q009-sounds\q009\outofammo.ogg",   maxSec = 0.18f, pitch = 1.05f, bassBoost = 0.60f, lpCutoff = 3600f, drive = 1.15f, peak = 0.78f },
        new Job { dst = "sfx_soldier_fire_01.wav",       src = Pro + @"q009-sounds\q009\minigun.ogg",     maxSec = 0.30f, pitch = 0.88f, bassBoost = 1.05f, lpCutoff = 4200f, drive = 1.30f, peak = 0.86f },
        new Job { dst = "sfx_soldier_fire_02.wav",       src = Pro + @"q009-sounds\q009\minigun2.ogg",    maxSec = 0.30f, pitch = 0.84f, bassBoost = 1.05f, lpCutoff = 4200f, drive = 1.30f, peak = 0.86f },
        new Job { dst = "sfx_soldier_hit_01.wav",        src = KImpact + "impactPunch_heavy_000.ogg",     maxSec = 0.22f, pitch = 0.90f, bassBoost = 0.95f, lpCutoff = 3200f, drive = 1.25f, peak = 0.86f },
        new Job { dst = "sfx_soldier_death_01.wav",      src = Pro + @"monsters_mb\monster\paind.wav",    maxSec = 0.55f, pitch = 0.96f, bassBoost = 0.85f, lpCutoff = 3200f, drive = 1.20f, peak = 0.86f },
        new Job { dst = "sfx_soldier_death_02.wav",      src = Pro + @"monsters_mb\monster\pains.wav",    maxSec = 0.55f, pitch = 0.92f, bassBoost = 0.85f, lpCutoff = 3200f, drive = 1.20f, peak = 0.86f },

        // --- Zombie / Mutant (suara monster Michel Baradari — garang, berat, dalam) ---
        new Job { dst = "sfx_mutant_hit_01.wav",         src = Pro + @"monsters_mb\monster\paine.wav",    maxSec = 0.32f, pitch = 0.92f, bassBoost = 0.95f, lpCutoff = 3400f, drive = 1.25f, peak = 0.86f },
        new Job { dst = "sfx_mutant_death_01.wav",       src = Pro + @"monsters_mb\monster\deathd.wav",   maxSec = 0.95f, pitch = 0.86f, bassBoost = 1.15f, lpCutoff = 3200f, drive = 1.30f, peak = 0.90f },

        // --- Boss (Satpam Mutan, Sang Jagal, SUBJECT-07 — berat, menggelegar, sinematik) ---
        new Job { dst = "sfx_brute_roar_01.wav",         src = Pro + @"monsters_mb\monster\deathr.wav",   maxSec = 1.40f, pitch = 0.72f, bassBoost = 1.35f, lpCutoff = 3000f, drive = 1.35f, peak = 0.95f },
        new Job { dst = "sfx_brute_growl_01.wav",        src = Pro + @"monsters_mb\monster\grunt1.wav",   maxSec = 0.90f, pitch = 0.74f, bassBoost = 1.30f, lpCutoff = 2800f, drive = 1.35f, peak = 0.92f },
        new Job { dst = "sfx_brute_stomp_01.wav",        src = Cc0 + @"sfx100\slam_03.ogg",               maxSec = 0.48f, pitch = 0.65f, bassBoost = 1.45f, lpCutoff = 2400f, drive = 1.35f, peak = 0.94f },
        new Job { dst = "sfx_brute_slam_01.wav",         src = Pro + @"explosions\explosions\explodemini.wav", maxSec = 1.05f, pitch = 0.74f, bassBoost = 1.50f, lpCutoff = 3000f, drive = 1.45f, peak = 0.96f },
        new Job { dst = "sfx_brute_crash_01.wav",        src = Pro + @"q009-sounds\q009\explosion.ogg",   maxSec = 0.88f, pitch = 0.76f, bassBoost = 1.45f, lpCutoff = 2900f, drive = 1.40f, peak = 0.95f },
        new Job { dst = "sfx_brute_hit_01.wav",          src = KImpact + "impactPunch_heavy_004.ogg",     maxSec = 0.25f, pitch = 0.76f, bassBoost = 1.25f, lpCutoff = 2800f, drive = 1.30f, peak = 0.90f },
        new Job { dst = "sfx_brute_death_01.wav",        src = Pro + @"monsters_mb\monster\deathb.wav",   maxSec = 1.55f, pitch = 0.66f, bassBoost = 1.45f, lpCutoff = 2800f, drive = 1.40f, peak = 0.95f },
        new Job { dst = "sfx_brute_grab_01.wav",         src = Pro + @"monsters_mb\monster\grunt2.wav",   maxSec = 0.60f, pitch = 0.78f, bassBoost = 1.20f, lpCutoff = 3000f, drive = 1.35f, peak = 0.92f },
        new Job { dst = "sfx_brute_step_01.wav",         src = KRpg + "footstep08.ogg",                   maxSec = 0.26f, pitch = 0.56f, bassBoost = 1.40f, lpCutoff = 2000f, drive = 1.25f, peak = 0.86f },

        // --- UI (tactile hangat & lembut — NOL klik plastik cempreng!) ---
        new Job { dst = "sfx_ui_hover_01.wav",           src = KImpact + "impactWood_light_002.ogg",      maxSec = 0.08f, pitch = 0.82f, bassBoost = 0.85f, lpCutoff = 2200f, drive = 1.05f, peak = 0.55f },
        new Job { dst = "sfx_ui_click_01.wav",           src = KImpact + "impactWood_medium_000.ogg",     maxSec = 0.11f, pitch = 0.78f, bassBoost = 1.00f, lpCutoff = 2500f, drive = 1.15f, peak = 0.80f },
        new Job { dst = "sfx_ui_pause_01.wav",           src = KImpact + "impactSoft_heavy_001.ogg",      maxSec = 0.16f, pitch = 0.72f, bassBoost = 1.05f, lpCutoff = 2200f, drive = 1.15f, peak = 0.78f },
        new Job { dst = "sfx_ui_resume_01.wav",          src = KImpact + "impactSoft_heavy_003.ogg",      maxSec = 0.16f, pitch = 0.92f, bassBoost = 0.95f, lpCutoff = 2500f, drive = 1.15f, peak = 0.78f },
        new Job { dst = "sfx_ui_gameover_01.wav",        src = Cc0 + @"sfx100\gong_01.ogg",               maxSec = 2.00f, pitch = 0.62f, bassBoost = 1.35f, lpCutoff = 2200f, drive = 1.25f, peak = 0.90f },
    };

    // Biquad lowpass untuk membuang frekuensi cempreng/tajam berlebih
    static float[] LowPass(float[] x, float freq, int sr)
    {
        var y = new float[x.Length];
        double w0 = 2.0 * Math.PI * Math.Min(freq, sr * 0.45) / sr;
        double cosw = Math.Cos(w0), sinw = Math.Sin(w0);
        double alpha = sinw / (2.0 * 0.707);
        double b0 = (1 - cosw) / 2, b1 = 1 - cosw, b2 = (1 - cosw) / 2;
        double a0 = 1 + alpha, a1 = -2 * cosw, a2 = 1 - alpha;
        b0 /= a0; b1 /= a0; b2 /= a0; a1 /= a0; a2 /= a0;
        double x1 = 0, x2 = 0, y1 = 0, y2 = 0;
        for (int i = 0; i < x.Length; i++)
        {
            double x0 = x[i];
            double y0 = b0 * x0 + b1 * x1 + b2 * x2 - a1 * y1 - a2 * y2;
            y[i] = (float)y0;
            x2 = x1; x1 = x0; y2 = y1; y1 = y0;
        }
        return y;
    }

    static float[] MasterWarm(AudioClip clip, Job j)
    {
        int ch = clip.channels, freq = clip.frequency, total = clip.samples;
        var raw = new float[total * ch];
        clip.GetData(raw, 0);
        var mono = new float[total];
        for (int i = 0; i < total; i++)
        {
            float s = 0f;
            for (int c = 0; c < ch; c++) s += raw[i * ch + c];
            mono[i] = s / ch;
        }

        float globalPeak = 0f;
        for (int i = 0; i < mono.Length; i++) if (Mathf.Abs(mono[i]) > globalPeak) globalPeak = Mathf.Abs(mono[i]);
        if (globalPeak < 1e-5f) return mono;

        // Potong senyap awal & akhir (respons 0ms)
        float thr = globalPeak * 0.015f;
        int start = 0, end = mono.Length;
        while (start < mono.Length && Mathf.Abs(mono[start]) < thr) start++;
        start = Mathf.Max(0, start - Mathf.RoundToInt(0.002f * freq));
        while (end > start && Mathf.Abs(mono[end - 1]) < thr) end--;
        end = Mathf.Min(mono.Length, end + Mathf.RoundToInt(0.018f * freq));
        int cap = start + Mathf.RoundToInt(j.maxSec * j.pitch * freq);
        if (end > cap) end = cap;

        // Resample + pitch
        const int outFreq = 44100;
        int segLen = Mathf.Max(64, end - start);
        double rate = (freq / (double)outFreq) * j.pitch;
        int outLen = Mathf.Max(64, (int)(segLen / rate));
        var res = new float[outLen];
        for (int i = 0; i < outLen; i++)
        {
            double pos = start + i * rate;
            int idx = (int)pos;
            double frac = pos - idx;
            float a = idx < mono.Length ? mono[idx] : 0f;
            float b = idx + 1 < mono.Length ? mono[idx + 1] : a;
            res[i] = (float)(a + (b - a) * frac);
        }

        // 1) Low-shelf bass warmth boost (< 260 Hz) agar suara penuh & mantap
        if (j.bassBoost > 0f)
        {
            var lo = LowPass(res, 260f, outFreq);
            for (int i = 0; i < outLen; i++) res[i] += lo[i] * j.bassBoost;
        }

        // 2) De-harshing low-pass agar tidak cempreng / nyaring menyakitkan telinga
        if (j.lpCutoff > 0f) res = LowPass(res, j.lpCutoff, outFreq);

        // 3) Warm analog soft-clipping compression (punch ala Metal Slug / Broforce)
        if (j.drive > 1f)
        {
            float pk0 = 0f;
            for (int i = 0; i < outLen; i++) if (Mathf.Abs(res[i]) > pk0) pk0 = Mathf.Abs(res[i]);
            if (pk0 > 1e-5f)
            {
                float inv = j.drive / pk0;
                for (int i = 0; i < outLen; i++) res[i] = (float)Math.Tanh(res[i] * inv);
            }
        }

        // 4) Fade-in 1.5 ms, fade-out 30 ms, peak normalize
        int fi = Mathf.Min(outLen / 8, Mathf.RoundToInt(0.0015f * outFreq));
        int fo = Mathf.Min(outLen / 3, Mathf.RoundToInt(0.030f * outFreq));
        for (int i = 0; i < fi; i++) res[i] *= i / (float)fi;
        for (int i = 0; i < fo; i++) res[outLen - 1 - i] *= i / (float)fo;

        float pk = 0f;
        for (int i = 0; i < outLen; i++) if (Mathf.Abs(res[i]) > pk) pk = Mathf.Abs(res[i]);
        if (pk > 1e-5f)
        {
            float g = j.peak / pk;
            for (int i = 0; i < outLen; i++) res[i] = Mathf.Clamp(res[i] * g, -0.98f, 0.98f);
        }
        return res;
    }

    static void WriteWav(string path, float[] samples, int freq = 44100)
    {
        using (var fs = new FileStream(path, FileMode.Create))
        using (var w = new BinaryWriter(fs))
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
        Directory.CreateDirectory(TmpDir);
        var staged = new Dictionary<string, string>();

        int idx = 0;
        foreach (var j in Jobs)
        {
            if (j.src.StartsWith("Assets/")) continue;
            if (!File.Exists(j.src)) { log.AppendLine("MISSING: " + j.src); continue; }
            if (staged.ContainsKey(j.src)) continue;
            string ext = Path.GetExtension(j.src);
            string tmpAsset = TmpDir + $"src_{idx++:00}{ext}";
            File.Copy(j.src, tmpAsset, true);
            staged[j.src] = tmpAsset;
        }
        AssetDatabase.Refresh();

        foreach (var tmpAsset in staged.Values)
        {
            var ai = (AudioImporter)AssetImporter.GetAtPath(tmpAsset);
            if (ai == null) continue;
            var s = ai.defaultSampleSettings;
            s.loadType = AudioClipLoadType.DecompressOnLoad;
            ai.defaultSampleSettings = s;
            ai.SaveAndReimport();
        }

        int ok = 0;
        foreach (var j in Jobs)
        {
            string assetPath = j.src.StartsWith("Assets/") ? j.src : (staged.TryGetValue(j.src, out var sp) ? sp : null);
            if (string.IsNullOrEmpty(assetPath)) continue;
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(assetPath);
            if (clip == null) { log.AppendLine("FAIL LOAD: " + assetPath); continue; }
            clip.LoadAudioData();
            var samples = MasterWarm(clip, j);
            string outPath = SfxDir + j.dst;
            WriteWav(outPath, samples, 44100);
            AssetDatabase.ImportAsset(outPath, ImportAssetOptions.ForceUpdate);
            var ai = (AudioImporter)AssetImporter.GetAtPath(outPath);
            if (ai != null)
            {
                ai.forceToMono = true;
                var s = ai.defaultSampleSettings;
                s.loadType = AudioClipLoadType.DecompressOnLoad;
                s.compressionFormat = AudioCompressionFormat.ADPCM;
                ai.defaultSampleSettings = s;
                ai.SaveAndReimport();
            }
            log.AppendLine($"OK {j.dst} <- {Path.GetFileName(j.src)} ({samples.Length / 44100f:0.00}s, LP {j.lpCutoff}Hz, +bass {j.bassBoost:0.00})");
            ok++;
        }

        AssetDatabase.DeleteAsset(TmpDir.TrimEnd('/'));
        File.WriteAllText("Assets/_Project/Audio/CREDITS_AUDIO.txt",
            "Last Resistance — Audio SFX Credits\n" +
            "- Weapon Shots, Explosions, Monster Voices: Michel Baradari (OpenGameArt.org, CC-BY 3.0)\n" +
            "- Action Weapon & Reload Handling SFX: q009 (OpenGameArt.org, CC-BY 3.0)\n" +
            "- Assault Rifle Reload: SpringySpringo (OpenGameArt.org, CC0)\n" +
            "- Impact, Wood/Soft UI & Footstep Foley: Kenney.nl (CC0)\n" +
            "- Weapon Swishes & General SFX: OpenGameArt.org Community / rubberduck (CC0)\n");
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        log.AppendLine($"SELESAI: {ok}/{Jobs.Length} efek suara Warm Action-Shooter dipasang!");
        return log.ToString();
    }
}
