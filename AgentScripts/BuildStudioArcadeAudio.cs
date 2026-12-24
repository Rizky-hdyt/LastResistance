using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Core;
using UnityEditor;
using UnityEngine;

// Memasang suara senjata rekaman studio CC0 asli (AK-47, AR-15, Mossberg 12G, Colt 1911 dari The Free Firearm Sound Library),
// melengkapi suara yang sebelumnya hilang (lompat PlayerJump & 3 variasi langkah lari PlayerStep),
// serta mengganti UI kembali ke klik mekanis rekaman asli yang seimbang (tanpa bunyi beep sintetis dan tanpa mendem).
// DIGANTIKAN 23 Desember 2026: suara tembakan, kena, dan reload sekarang dari AgentScripts/suara/bentuk.js dan PasangSuaraTembak.cs.
// Skrip ini menimpa klip baru, jangan dijalankan lagi.
public static class BuildStudioArcadeAudio
{
    const string Firearms = @"C:\Users\Lenovo\.gemini\antigravity-cli\brain\a3a719c1-31e9-4a86-b271-1819c7843b6e\scratch\studio_audio\firearms\Prepared SFX Library\";
    const string Cc0 = @"C:\Users\Lenovo\.gemini\antigravity-cli\brain\a3a719c1-31e9-4a86-b271-1819c7843b6e\scratch\cc0_audio\";
    const string Pgim = "Assets/AUDIO PGIM/AUDIO PGIM/";
    const string KRpg = Pgim + "OBJEK UI/kenney_rpg-audio/Audio/";
    const string KImpact = Pgim + "SENJATA PEMAIN/kenney_impact-sounds/Audio/";
    const string SfxDir = "Assets/_Project/Audio/SFX/";
    const string TmpDir = "Assets/_Project/Audio/_TmpStudio/";
    const int SR = 44100;

    static float[] LowPass(float[] x, float freq)
    {
        var y = new float[x.Length];
        double w0 = 2.0 * Math.PI * Math.Min(Math.Max(freq, 30f), SR * 0.45f) / SR;
        double cosw = Math.Cos(w0), sinw = Math.Sin(w0), alpha = sinw / (2.0 * 0.707);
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

    static float[] ProcessClip(AudioClip clip, bool singleShot, float maxSec, float pitch, float bassBoost, float lpHz, float targetPeak)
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
        float gpk = 0f;
        for (int i = 0; i < mono.Length; i++) if (Mathf.Abs(mono[i]) > gpk) gpk = Mathf.Abs(mono[i]);
        if (gpk < 1e-5f) return mono;

        int start = 0, end = mono.Length;
        if (singleShot)
        {
            // Temukan puncak ledakan tembakan TERAKHIR yang >= 70% globalPeak agar 100% single-shot murni
            // dengan ekor gema alami penuh dan NOL tembakan susulan di belakangnya!
            int hit = 0;
            for (int i = mono.Length - 1; i >= 0; i--) if (Mathf.Abs(mono[i]) >= gpk * 0.70f) { hit = i; break; }
            // Mundur mencari puncak awal tembakan terakhir itu (dalam 35ms) lalu onset sinyal > 2.5%
            int winStart = Mathf.Max(0, hit - Mathf.RoundToInt(0.035f * freq));
            for (int i = winStart; i <= hit; i++) if (Mathf.Abs(mono[i]) >= gpk * 0.65f) { hit = i; break; }
            int back = Mathf.Max(0, hit - Mathf.RoundToInt(0.015f * freq));
            start = hit;
            for (int i = hit; i >= back; i--) if (Mathf.Abs(mono[i]) > gpk * 0.025f) start = i;
            start = Mathf.Max(0, start - Mathf.RoundToInt(0.0015f * freq));
            end = Mathf.Min(mono.Length, start + Mathf.RoundToInt(maxSec * pitch * freq));
        }
        else
        {
            float thr = gpk * 0.018f;
            while (start < mono.Length && Mathf.Abs(mono[start]) < thr) start++;
            start = Mathf.Max(0, start - Mathf.RoundToInt(0.0015f * freq));
            while (end > start && Mathf.Abs(mono[end - 1]) < thr) end--;
            end = Mathf.Min(mono.Length, end + Mathf.RoundToInt(0.012f * freq));
            int cap = start + Mathf.RoundToInt(maxSec * pitch * freq);
            if (end > cap) end = cap;
        }

        int segLen = Mathf.Max(64, end - start);
        double rate = (freq / (double)SR) * pitch;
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

        // Sedikit kehangatan low-shelf (< 240Hz) tanpa membuat mendem
        if (bassBoost > 0f)
        {
            var lo = LowPass(res, 240f);
            for (int i = 0; i < outLen; i++) res[i] += lo[i] * bassBoost;
        }
        if (lpHz > 0f) res = LowPass(res, lpHz);

        // Soft limiter lembut agar transien tajam tetap utuh dan tidak pecah
        float pk0 = 0f;
        for (int i = 0; i < outLen; i++) if (Mathf.Abs(res[i]) > pk0) pk0 = Mathf.Abs(res[i]);
        if (pk0 > 1e-5f)
        {
            float inv = 1.18f / pk0;
            for (int i = 0; i < outLen; i++) res[i] = (float)Math.Tanh(res[i] * inv);
        }

        int fi = Mathf.Min(outLen / 10, Mathf.RoundToInt(0.0012f * SR));
        int fo = Mathf.Min(outLen / 3, Mathf.RoundToInt((singleShot ? 0.035f : 0.020f) * SR));
        for (int i = 0; i < fi; i++) res[i] *= i / (float)fi;
        for (int i = 0; i < fo; i++) res[outLen - 1 - i] *= i / (float)fo;

        float pk = 0f;
        for (int i = 0; i < outLen; i++) if (Mathf.Abs(res[i]) > pk) pk = Mathf.Abs(res[i]);
        if (pk > 1e-5f)
        {
            float g = targetPeak / pk;
            for (int i = 0; i < outLen; i++) res[i] = Mathf.Clamp(res[i] * g, -0.98f, 0.98f);
        }
        return res;
    }

    static void WriteWav(string path, float[] samples)
    {
        using (var fs = new FileStream(path, FileMode.Create))
        using (var w = new BinaryWriter(fs))
        {
            int bytes = samples.Length * 2;
            w.Write(Encoding.ASCII.GetBytes("RIFF")); w.Write(36 + bytes); w.Write(Encoding.ASCII.GetBytes("WAVE"));
            w.Write(Encoding.ASCII.GetBytes("fmt ")); w.Write(16); w.Write((short)1); w.Write((short)1);
            w.Write(SR); w.Write(SR * 2); w.Write((short)2); w.Write((short)16);
            w.Write(Encoding.ASCII.GetBytes("data")); w.Write(bytes);
            foreach (var s in samples) w.Write((short)Mathf.Clamp(Mathf.RoundToInt(s * 32767f), -32768, 32767));
        }
    }

    static void SaveWav(string name, float[] samples, StringBuilder log)
    {
        string outPath = SfxDir + name;
        WriteWav(outPath, samples);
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
        log.AppendLine($"OK {name} ({samples.Length / (float)SR:0.00}s)");
    }

    struct Spec
    {
        public string dst, src;
        public bool singleShot;
        public float maxSec, pitch, bass, lp, peak;
    }

    static readonly Spec[] Specs =
    {
        // Senjata studio asli CC0 (Free Firearm Sound Library: AK-47, Colt 1911, Mossberg 12G, AR-15)
        new Spec { dst = "sfx_rifle_fire_01.wav",     src = Firearms + @"AK-47\C_27P.wav",        singleShot = true,  maxSec = 0.26f, pitch = 1.00f, bass = 0.45f, lp = 7200f, peak = 0.90f },
        new Spec { dst = "sfx_pistol_fire_01.wav",    src = Firearms + @"1911\A_34P.wav",         singleShot = true,  maxSec = 0.24f, pitch = 1.00f, bass = 0.40f, lp = 7400f, peak = 0.88f },
        new Spec { dst = "sfx_shotgun_fire_01.wav",   src = Firearms + @"Mossberg\N_26P.wav",     singleShot = true,  maxSec = 0.48f, pitch = 0.96f, bass = 0.65f, lp = 6800f, peak = 0.94f },
        new Spec { dst = "sfx_soldier_fire_01.wav",   src = Firearms + @"AR-15\D_24P.wav",        singleShot = true,  maxSec = 0.24f, pitch = 1.02f, bass = 0.35f, lp = 7000f, peak = 0.84f },
        new Spec { dst = "sfx_soldier_fire_02.wav",   src = Firearms + @"AR-15\D_32P.wav",        singleShot = true,  maxSec = 0.24f, pitch = 0.97f, bass = 0.35f, lp = 7000f, peak = 0.84f },

        // Suara lompat & 3 variasi langkah lari Rex (yang sebelumnya belum terpasang!)
        new Spec { dst = "sfx_player_jump_01.wav",    src = KRpg + "cloth2.ogg",                  singleShot = false, maxSec = 0.14f, pitch = 1.25f, bass = 0.35f, lp = 5600f, peak = 0.78f },
        new Spec { dst = "sfx_player_step_01.wav",    src = KRpg + "footstep00.ogg",              singleShot = false, maxSec = 0.10f, pitch = 1.05f, bass = 0.30f, lp = 4800f, peak = 0.72f },
        new Spec { dst = "sfx_player_step_02.wav",    src = KRpg + "footstep02.ogg",              singleShot = false, maxSec = 0.10f, pitch = 1.00f, bass = 0.30f, lp = 4800f, peak = 0.72f },
        new Spec { dst = "sfx_player_step_03.wav",    src = KRpg + "footstep05.ogg",              singleShot = false, maxSec = 0.10f, pitch = 0.96f, bass = 0.30f, lp = 4800f, peak = 0.72f },

        // UI & Notifikasi: 100% rekaman foley/switch/bell asli (NOL bunyi beep sintetis!)
        new Spec { dst = "sfx_ui_hover_01.wav",       src = Cc0 + @"ui_sfx51\rollover4.wav",      singleShot = false, maxSec = 0.06f, pitch = 0.92f, bass = 0.30f, lp = 5400f, peak = 0.62f },
        new Spec { dst = "sfx_ui_click_01.wav",       src = Cc0 + @"ui_sfx51\click1.wav",         singleShot = false, maxSec = 0.09f, pitch = 0.82f, bass = 0.60f, lp = 4800f, peak = 0.85f },
        new Spec { dst = "sfx_ui_pause_01.wav",       src = Cc0 + @"ui_sfx51\switch13.wav",       singleShot = false, maxSec = 0.12f, pitch = 0.82f, bass = 0.45f, lp = 5200f, peak = 0.80f },
        new Spec { dst = "sfx_ui_resume_01.wav",      src = Cc0 + @"ui_sfx51\switch14.wav",       singleShot = false, maxSec = 0.12f, pitch = 0.98f, bass = 0.40f, lp = 5600f, peak = 0.80f },
        new Spec { dst = "sfx_checkpoint_01.wav",     src = Cc0 + @"sfx100\bell_02.ogg",          singleShot = false, maxSec = 0.60f, pitch = 0.92f, bass = 0.35f, lp = 5200f, peak = 0.80f },
        new Spec { dst = "sfx_medkit_done_01.wav",    src = Cc0 + @"sfx100\key_open_01.ogg",      singleShot = false, maxSec = 0.45f, pitch = 1.05f, bass = 0.30f, lp = 5800f, peak = 0.80f },
        new Spec { dst = "sfx_medkit_cancel_01.wav",  src = KImpact + "impactWood_light_001.ogg", singleShot = false, maxSec = 0.14f, pitch = 0.86f, bass = 0.40f, lp = 4200f, peak = 0.76f },
        new Spec { dst = "sfx_ui_gameover_01.wav",    src = Cc0 + @"sfx100\gong_01.ogg",          singleShot = false, maxSec = 1.70f, pitch = 0.68f, bass = 0.70f, lp = 3800f, peak = 0.88f },
    };

    public static string Run()
    {
        var log = new StringBuilder();
        Directory.CreateDirectory(TmpDir);
        var staged = new Dictionary<string, string>();
        int idx = 0;
        foreach (var sp in Specs)
        {
            if (sp.src.StartsWith("Assets/")) continue;
            if (!File.Exists(sp.src)) { log.AppendLine("MISSING: " + sp.src); continue; }
            if (staged.ContainsKey(sp.src)) continue;
            string tmp = TmpDir + $"st_{idx++:00}{Path.GetExtension(sp.src)}";
            File.Copy(sp.src, tmp, true);
            staged[sp.src] = tmp;
        }
        AssetDatabase.Refresh();
        foreach (var tmp in staged.Values)
        {
            var ai = (AudioImporter)AssetImporter.GetAtPath(tmp);
            if (ai == null) continue;
            var s = ai.defaultSampleSettings; s.loadType = AudioClipLoadType.DecompressOnLoad; ai.defaultSampleSettings = s;
            ai.SaveAndReimport();
        }

        foreach (var sp in Specs)
        {
            string ap = sp.src.StartsWith("Assets/") ? sp.src : (staged.TryGetValue(sp.src, out var t) ? t : null);
            if (string.IsNullOrEmpty(ap)) continue;
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(ap);
            if (clip == null) { log.AppendLine("FAIL LOAD: " + ap); continue; }
            clip.LoadAudioData();
            var samples = ProcessClip(clip, sp.singleShot, sp.maxSec, sp.pitch, sp.bass, sp.lp, sp.peak);
            SaveWav(sp.dst, samples, log);
        }

        AssetDatabase.DeleteAsset(TmpDir.TrimEnd('/'));

        // Perbarui SoundLibrary: pasang PlayerJump, PlayerStep (3 variasi), serta seimbangkan volume SFX agar terasa jelas.
        var lib = AssetDatabase.LoadAssetAtPath<SoundLibrary>("Assets/_Project/Data/SoundLibrary.asset");
        if (lib != null)
        {
            void SetEntry(SfxId id, string[] files, float vol)
            {
                var clips = files.Select(f => AssetDatabase.LoadAssetAtPath<AudioClip>(SfxDir + f)).Where(c => c != null).ToArray();
                var existing = lib.entries.FirstOrDefault(e => e.id == id);
                if (existing != null) { existing.clips = clips; existing.volume = vol; }
                else lib.entries.Add(new SoundLibrary.Entry { id = id, clips = clips, volume = vol });
            }
            SetEntry(SfxId.PlayerJump, new[] { "sfx_player_jump_01.wav" }, 0.58f);
            SetEntry(SfxId.PlayerStep, new[] { "sfx_player_step_01.wav", "sfx_player_step_02.wav", "sfx_player_step_03.wav" }, 0.44f);
            foreach (var e in lib.entries)
            {
                if (e.id == SfxId.BulletHit) e.volume = 0.65f;
                if (e.id == SfxId.PlayerLand) e.volume = 0.65f;
                if (e.id == SfxId.UiHover) e.volume = 0.62f;
                if (e.id == SfxId.UiClick) e.volume = 0.88f;
            }
            EditorUtility.SetDirty(lib);
            log.AppendLine($"SoundLibrary diperbarui: total {lib.entries.Count} entri (termasuk PlayerJump & PlayerStep×3)");
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        return log.ToString();
    }
}
