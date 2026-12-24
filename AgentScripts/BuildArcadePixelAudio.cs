using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

// Audio gaya "Arcade Pixel / 16-bit Modern" (referensi: Metal Slug, Contra, Katana ZERO):
// Crisp, punchy, snappy, seimbang (~48-58% punch bass/low-mid + ~42-52% attack mid-high yang bersih),
// tanpa mud/mendem dan tanpa frekuensi cempreng melengking.
// Fokus khusus pada: Tembakan senjata & reload, UI menu/checkpoint/medkit, langkah/pendaratan, melee, granat, dan hit.
// (BGM dan suara monster/boss tetap dipertahankan seperti yang sudah ada.)
// DIGANTIKAN 23 Desember 2026: suara tembakan, kena, dan reload sekarang dari AgentScripts/suara/bentuk.js dan PasangSuaraTembak.cs.
// Skrip ini menimpa klip baru, jangan dijalankan lagi.
public static class BuildArcadePixelAudio
{
    const string Pro = @"C:\Users\Lenovo\.gemini\antigravity-cli\brain\a3a719c1-31e9-4a86-b271-1819c7843b6e\scratch\pro_audio\";
    const string Cc0 = @"C:\Users\Lenovo\.gemini\antigravity-cli\brain\a3a719c1-31e9-4a86-b271-1819c7843b6e\scratch\cc0_audio\";
    const string Pgim = "Assets/AUDIO PGIM/AUDIO PGIM/";
    const string KImpact = Pgim + "SENJATA PEMAIN/kenney_impact-sounds/Audio/";
    const string KRpg = Pgim + "OBJEK UI/kenney_rpg-audio/Audio/";
    const string SfxDir = "Assets/_Project/Audio/SFX/";
    const string TmpDir = "Assets/_Project/Audio/_TmpArcade/";
    const int SR = 44100;

    static Dictionary<string, AudioClip> loaded = new Dictionary<string, AudioClip>();

    static float[] ReadMono(AudioClip clip, bool singlePeak, float maxSec, float pitch)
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
        if (singlePeak)
        {
            int hit = 0;
            for (int i = 0; i < mono.Length; i++) if (Mathf.Abs(mono[i]) >= gpk * 0.72f) { hit = i; break; }
            int back = Mathf.Max(0, hit - Mathf.RoundToInt(0.018f * freq));
            start = hit;
            for (int i = hit; i >= back; i--) if (Mathf.Abs(mono[i]) > gpk * 0.03f) start = i;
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
        return Normalize(res, 1f);
    }

    static float[] Biquad(float[] x, string type, float freq, float Q = 0.707f)
    {
        var y = new float[x.Length];
        double w0 = 2.0 * Math.PI * Math.Min(Math.Max(freq, 25f), SR * 0.45f) / SR;
        double cosw = Math.Cos(w0), sinw = Math.Sin(w0), alpha = sinw / (2.0 * Q);
        double b0, b1, b2, a0, a1, a2;
        if (type == "lp") { b0 = (1 - cosw) / 2; b1 = 1 - cosw; b2 = (1 - cosw) / 2; a0 = 1 + alpha; a1 = -2 * cosw; a2 = 1 - alpha; }
        else if (type == "hp") { b0 = (1 + cosw) / 2; b1 = -(1 + cosw); b2 = (1 + cosw) / 2; a0 = 1 + alpha; a1 = -2 * cosw; a2 = 1 - alpha; }
        else { b0 = alpha; b1 = 0; b2 = -alpha; a0 = 1 + alpha; a1 = -2 * cosw; a2 = 1 - alpha; }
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

    // Sentuhan karakter 16-bit arcade (Neo-Geo / Metal Slug / Katana ZERO):
    // sedikit downsampling 22 kHz + warm punch + pemotongan sub-mud (<55Hz) & shrill (>7kHz)
    static float[] ArcadeFinish(float[] x, float targetPeak, float arcadeHoldMix = 0.25f, float lpHz = 6800f, float fadeOutSec = 0.025f, float drive = 1.25f)
    {
        var y = Biquad(x, "hp", 55f, 0.7f);
        if (lpHz > 0f) y = Biquad(y, "lp", lpHz, 0.75f);

        // Subtle 22kHz 16-bit arcade texture blend (membuat audio menyatu organik dengan pixel art!)
        if (arcadeHoldMix > 0f)
        {
            for (int i = 1; i < y.Length; i += 2)
                y[i] = Mathf.Lerp(y[i], y[i - 1], arcadeHoldMix);
        }

        // Clean punch limiter
        float pk0 = 0f;
        for (int i = 0; i < y.Length; i++) if (Mathf.Abs(y[i]) > pk0) pk0 = Mathf.Abs(y[i]);
        if (pk0 > 1e-5f)
        {
            float inv = drive / pk0;
            for (int i = 0; i < y.Length; i++) y[i] = (float)Math.Tanh(y[i] * inv);
        }

        int fi = Mathf.Min(y.Length / 10, Mathf.RoundToInt(0.0012f * SR));
        int fo = Mathf.Min(y.Length / 3, Mathf.RoundToInt(fadeOutSec * SR));
        for (int i = 0; i < fi; i++) y[i] *= i / (float)fi;
        for (int i = 0; i < fo; i++) y[y.Length - 1 - i] *= i / (float)fo;
        return Normalize(y, targetPeak);
    }

    static float[] Normalize(float[] x, float peak)
    {
        float p = 0f;
        for (int i = 0; i < x.Length; i++) if (Mathf.Abs(x[i]) > p) p = Mathf.Abs(x[i]);
        if (p < 1e-5f) return x;
        float g = peak / p;
        var outArr = new float[x.Length];
        for (int i = 0; i < x.Length; i++) outArr[i] = Mathf.Clamp(x[i] * g, -0.98f, 0.98f);
        return outArr;
    }

    static float[] Mix(params (float[] buf, float offsetSec, float gain)[] layers)
    {
        int len = 0;
        foreach (var l in layers) len = Mathf.Max(len, Mathf.RoundToInt(l.offsetSec * SR) + l.buf.Length);
        var outArr = new float[Mathf.Max(64, len)];
        foreach (var l in layers)
        {
            int off = Mathf.RoundToInt(l.offsetSec * SR);
            for (int i = 0; i < l.buf.Length; i++)
                if (off + i >= 0 && off + i < outArr.Length) outArr[off + i] += l.buf[i] * l.gain;
        }
        return outArr;
    }

    static float[] PunchKick(float dur, float fStart, float fEnd, float decay)
    {
        int n = Mathf.RoundToInt(dur * SR);
        var a = new float[n];
        double ph = 0;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)SR;
            float f = fEnd + (fStart - fEnd) * Mathf.Exp(-t / 0.012f);
            ph += 2.0 * Math.PI * f / SR;
            a[i] = (float)Math.Sin(ph) * Mathf.Exp(-t / decay);
        }
        return a;
    }

    // Modern 16-bit pixel UI tone (Katana ZERO / Celeste / Dead Cells — bersih, lembut, hangat, tak cempreng)
    static float[] UiTone(float dur, float f0, float f1, float attack = 0.004f, float decay = 0.045f, float harm2 = 0.20f)
    {
        int n = Mathf.RoundToInt(dur * SR);
        var a = new float[n];
        double ph = 0;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)SR;
            float p = t / dur;
            float f = Mathf.Lerp(f0, f1, p);
            ph += 2.0 * Math.PI * f / SR;
            // Warm triangle-sine hybrid (khas 16-bit modern!)
            float tri = (float)(2.0 / Math.PI * Math.Asin(Math.Sin(ph)));
            float s = (float)Math.Sin(ph) * 0.72f + tri * 0.28f + (float)Math.Sin(ph * 2.0) * harm2;
            float env = Mathf.Min(1f, t / attack) * Mathf.Exp(-t / decay);
            a[i] = s * env;
        }
        return a;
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

    static void SaveSfx(string name, float[] samples, StringBuilder log)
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

    static AudioClip LoadSrc(string key, string path, Dictionary<string, string> staged)
    {
        if (loaded.TryGetValue(key, out var c)) return c;
        string ap = path.StartsWith("Assets/") ? path : staged[path];
        c = AssetDatabase.LoadAssetAtPath<AudioClip>(ap);
        c.LoadAudioData();
        loaded[key] = c;
        return c;
    }

    public static string Run()
    {
        loaded.Clear();
        var log = new StringBuilder();
        Directory.CreateDirectory(TmpDir);

        string[] external =
        {
            Pro + @"shots\shots\cg1.wav",
            Pro + @"shots\shots\rifle.wav",
            Pro + @"shots\shots\pistol.wav",
            Pro + @"shots\shots\shotgun.wav",
            Pro + @"q009-sounds\q009\minigun.ogg",
            Pro + @"q009-sounds\q009\minigun2.ogg",
            Pro + @"q009-sounds\q009\outofammo.ogg",
            Pro + @"q009-sounds\q009\weapswitch.ogg",
            Pro + @"explosions\explosions\explode.wav",
            Pro + @"explosions\explosions\explodemini.wav",
            Cc0 + @"gunshots\sounds\sks.wav",
            Cc0 + @"assaultriflereload1.wav",
            Cc0 + @"swishes\swishes\swish-1.wav",
            Cc0 + @"swishes\swishes\swish-4.wav",
            Cc0 + @"swishes\swishes\swish-7.wav",
            Cc0 + @"ui_sfx51\click2.wav",
            Cc0 + @"ui_sfx51\rollover2.wav",
            Cc0 + @"sfx100\gong_01.ogg",
        };
        var staged = new Dictionary<string, string>();
        for (int i = 0; i < external.Length; i++)
        {
            string dst = TmpDir + $"a_{i:00}{Path.GetExtension(external[i])}";
            File.Copy(external[i], dst, true);
            staged[external[i]] = dst;
        }
        AssetDatabase.Refresh();
        foreach (var p in staged.Values)
        {
            var ai = (AudioImporter)AssetImporter.GetAtPath(p);
            var s = ai.defaultSampleSettings; s.loadType = AudioClipLoadType.DecompressOnLoad; ai.defaultSampleSettings = s;
            ai.SaveAndReimport();
        }

        // ============ 1. SENJATA (Metal Slug Heavy Machine Gun / Contra / Katana ZERO crisp punch!) ============
        // AK-47 Rex: lapisan crisp 7.62mm transient (sks) + punchy arcade body (cg1) + tight kick 170->68Hz, durasi 0.19s (tajam untuk full-auto!)
        var sks = ReadMono(LoadSrc("sks", Cc0 + @"gunshots\sounds\sks.wav", staged), true, 0.17f, 1.04f);
        var cg1 = ReadMono(LoadSrc("cg1", Pro + @"shots\shots\cg1.wav", staged), false, 0.19f, 1.06f);
        var akKick = PunchKick(0.065f, 185f, 68f, 0.022f);
        var akMix = Mix((cg1, 0f, 0.85f), (Biquad(sks, "bp", 2400f, 0.85f), 0f, 0.55f), (akKick, 0f, 0.50f));
        SaveSfx("sfx_rifle_fire_01.wav", ArcadeFinish(akMix, 0.88f, 0.25f, 6400f, 0.030f, 1.35f), log);

        // Pistol 9mm: snappy arcade crack
        var pis = ReadMono(LoadSrc("pis", Pro + @"shots\shots\pistol.wav", staged), false, 0.19f, 1.12f);
        var pisMix = Mix((pis, 0f, 0.90f), (PunchKick(0.05f, 210f, 82f, 0.018f), 0f, 0.40f));
        SaveSfx("sfx_pistol_fire_01.wav", ArcadeFinish(pisMix, 0.86f, 0.22f, 6600f, 0.025f, 1.25f), log);

        // Shotgun: Metal Slug iconic chunky boom!
        var shg = ReadMono(LoadSrc("shg", Pro + @"shots\shots\shotgun.wav", staged), false, 0.42f, 0.98f);
        var shgMix = Mix((shg, 0f, 0.95f), (PunchKick(0.11f, 145f, 48f, 0.042f), 0f, 0.65f));
        SaveSfx("sfx_shotgun_fire_01.wav", ArcadeFinish(shgMix, 0.92f, 0.25f, 5800f, 0.040f, 1.40f), log);

        // Soldier Fire: 2 variasi tajam & agak berbeda dari AK Rex
        var m1 = ReadMono(LoadSrc("m1", Pro + @"q009-sounds\q009\minigun.ogg", staged), false, 0.17f, 1.05f);
        var m2 = ReadMono(LoadSrc("m2", Pro + @"q009-sounds\q009\minigun2.ogg", staged), false, 0.17f, 0.98f);
        SaveSfx("sfx_soldier_fire_01.wav", ArcadeFinish(Mix((m1, 0f, 0.85f), (PunchKick(0.05f, 195f, 76f, 0.018f), 0f, 0.35f)), 0.82f, 0.25f, 6000f, 0.024f, 1.25f), log);
        SaveSfx("sfx_soldier_fire_02.wav", ArcadeFinish(Mix((m2, 0f, 0.85f), (PunchKick(0.05f, 185f, 72f, 0.018f), 0f, 0.35f)), 0.82f, 0.25f, 6000f, 0.024f, 1.25f), log);

        // Reload, Empty, Pickup, Soldier Aim: jernih metalik (LP 7800Hz, tanpa mendem!)
        var rel = ReadMono(LoadSrc("rel", Cc0 + @"assaultriflereload1.wav", staged), false, 1.22f, 1.08f);
        SaveSfx("sfx_pistol_reload_01.wav", ArcadeFinish(rel, 0.86f, 0.15f, 7800f, 0.025f, 1.18f), log);

        var emp = ReadMono(LoadSrc("emp", Pro + @"q009-sounds\q009\outofammo.ogg", staged), false, 0.13f, 1.10f);
        SaveSfx("sfx_gun_empty_01.wav", ArcadeFinish(emp, 0.82f, 0.15f, 7600f, 0.015f, 1.15f), log);
        SaveSfx("sfx_soldier_aim_01.wav", ArcadeFinish(ReadMono(LoadSrc("emp", Pro + @"q009-sounds\q009\outofammo.ogg", staged), false, 0.14f, 1.22f), 0.74f, 0.15f, 7200f, 0.015f, 1.12f), log);

        var pkp = ReadMono(LoadSrc("pkp", Pro + @"q009-sounds\q009\weapswitch.ogg", staged), false, 0.30f, 1.06f);
        var pkpMix = Mix((pkp, 0f, 0.90f), (UiTone(0.14f, 587f, 880f, 0.005f, 0.055f, 0.15f), 0.08f, 0.32f));
        SaveSfx("sfx_item_pickup_weapon_01.wav", ArcadeFinish(pkpMix, 0.84f, 0.18f, 7400f, 0.025f, 1.15f), log);

        // ============ 2. LANGKAH, MELEE, GRANAT, HIT (snappy arcade pixel!) ============
        var land = ReadMono(LoadSrc("land", KRpg + "footstep04.ogg", staged), false, 0.12f, 1.02f);
        SaveSfx("sfx_player_land_01.wav", ArcadeFinish(Mix((land, 0f, 0.85f), (PunchKick(0.05f, 130f, 58f, 0.018f), 0f, 0.38f)), 0.76f, 0.18f, 5200f, 0.018f, 1.15f), log);

        var sw1 = ReadMono(LoadSrc("sw1", Cc0 + @"swishes\swishes\swish-1.wav", staged), false, 0.15f, 1.08f);
        var sw2 = ReadMono(LoadSrc("sw2", Cc0 + @"swishes\swishes\swish-4.wav", staged), false, 0.16f, 1.02f);
        var sw7 = ReadMono(LoadSrc("sw7", Cc0 + @"swishes\swishes\swish-7.wav", staged), false, 0.16f, 1.15f);
        SaveSfx("sfx_melee_swing_01.wav", ArcadeFinish(sw1, 0.84f, 0.18f, 6800f, 0.020f, 1.20f), log);
        SaveSfx("sfx_melee_swing_02.wav", ArcadeFinish(sw2, 0.84f, 0.18f, 6800f, 0.020f, 1.20f), log);
        SaveSfx("sfx_grenade_throw_01.wav", ArcadeFinish(Mix((UiTone(0.05f, 1900f, 2400f, 0.002f, 0.018f, 0.1f), 0f, 0.32f), (sw7, 0.025f, 0.90f)), 0.82f, 0.18f, 7000f, 0.020f, 1.15f), log);

        // Granat & Reruntuhan: Metal Slug crunchy arcade explosion (punch bass + crunchy mid-high crackle, tidak mendem!)
        var exp = ReadMono(LoadSrc("exp", Pro + @"explosions\explosions\explode.wav", staged), false, 1.15f, 1.02f);
        var expMix = Mix((exp, 0f, 0.95f), (PunchKick(0.18f, 135f, 42f, 0.075f), 0f, 0.60f), (Biquad(exp, "hp", 1200f, 0.7f), 0f, 0.45f));
        SaveSfx("sfx_grenade_explode_01.wav", ArcadeFinish(expMix, 0.94f, 0.32f, 6200f, 0.065f, 1.45f), log);

        var deb = ReadMono(LoadSrc("deb", Pro + @"explosions\explosions\explodemini.wav", staged), false, 0.75f, 1.00f);
        var debMix = Mix((deb, 0f, 0.90f), (Biquad(deb, "hp", 1100f, 0.7f), 0f, 0.40f));
        SaveSfx("sfx_debris_crash_01.wav", ArcadeFinish(debMix, 0.88f, 0.28f, 6000f, 0.050f, 1.35f), log);

        // Bullet Hit & Player Hit: juicy crisp arcade hit feedback ("THWACK-TIK!" khas Katana ZERO / Metal Slug)
        var bhit = ReadMono(LoadSrc("bhit", KImpact + "impactGeneric_light_002.ogg", staged), false, 0.09f, 1.15f);
        var bhitMix = Mix((bhit, 0f, 0.85f), (PunchKick(0.035f, 240f, 95f, 0.012f), 0f, 0.55f));
        SaveSfx("sfx_bullet_hit_01.wav", ArcadeFinish(bhitMix, 0.80f, 0.22f, 6400f, 0.012f, 1.25f), log);

        var phit = ReadMono(LoadSrc("phit", KImpact + "impactPunch_heavy_002.ogg", staged), false, 0.20f, 1.04f);
        var phitMix = Mix((phit, 0f, 0.92f), (PunchKick(0.07f, 175f, 62f, 0.025f), 0f, 0.55f));
        SaveSfx("sfx_player_hit_01.wav", ArcadeFinish(phitMix, 0.88f, 0.22f, 5800f, 0.020f, 1.30f), log);

        // ============ 3. UI MENU, CHECKPOINT, MEDKIT (Katana ZERO / Celeste / Metal Slug 16-bit modern!) ============
        var rawClk = ReadMono(LoadSrc("clk", Cc0 + @"ui_sfx51\click2.wav", staged), false, 0.045f, 0.92f);
        var rawHov = ReadMono(LoadSrc("hov", Cc0 + @"ui_sfx51\rollover2.wav", staged), false, 0.035f, 0.95f);

        // Hover: halus, modern-pixel soft blip + micro tick
        var hovMix = Mix((UiTone(0.045f, 620f, 760f, 0.003f, 0.016f, 0.12f), 0f, 0.65f), (rawHov, 0f, 0.25f));
        SaveSfx("sfx_ui_hover_01.wav", ArcadeFinish(hovMix, 0.52f, 0.10f, 5200f, 0.012f, 1.05f), log);

        // Click: tegas, crisp 16-bit modern confirm ("tik-blup!" hangat & responsif)
        var clkMix = Mix((UiTone(0.075f, 520f, 780f, 0.003f, 0.028f, 0.18f), 0f, 0.72f), (rawClk, 0f, 0.42f));
        SaveSfx("sfx_ui_click_01.wav", ArcadeFinish(clkMix, 0.78f, 0.12f, 5800f, 0.018f, 1.12f), log);

        // Pause / Resume: dua nada 16-bit modern bersih (turun saat jeda, naik saat lanjut)
        var pDown = Mix((UiTone(0.08f, 659f, 659f, 0.003f, 0.032f, 0.15f), 0f, 0.7f), (UiTone(0.11f, 440f, 440f, 0.003f, 0.048f, 0.15f), 0.055f, 0.75f));
        var pUp   = Mix((UiTone(0.08f, 440f, 440f, 0.003f, 0.032f, 0.15f), 0f, 0.7f), (UiTone(0.11f, 659f, 659f, 0.003f, 0.048f, 0.15f), 0.055f, 0.75f));
        SaveSfx("sfx_ui_pause_01.wav", ArcadeFinish(pDown, 0.74f, 0.10f, 5000f, 0.022f, 1.06f), log);
        SaveSfx("sfx_ui_resume_01.wav", ArcadeFinish(pUp, 0.74f, 0.10f, 5000f, 0.022f, 1.06f), log);

        // Checkpoint & Medkit Done / Cancel: melodi 16-bit modern bersih & hangat
        var chk = Mix(
            (UiTone(0.14f, 440f, 440f, 0.004f, 0.065f, 0.18f), 0.00f, 0.70f),
            (UiTone(0.16f, 554.37f, 554.37f, 0.004f, 0.075f, 0.18f), 0.08f, 0.75f),
            (UiTone(0.32f, 659.25f, 659.25f, 0.004f, 0.140f, 0.18f), 0.16f, 0.82f)
        );
        SaveSfx("sfx_checkpoint_01.wav", ArcadeFinish(chk, 0.76f, 0.10f, 5400f, 0.040f, 1.05f), log);

        var medOk = Mix(
            (UiTone(0.12f, 523.25f, 523.25f, 0.004f, 0.055f, 0.15f), 0.00f, 0.70f),
            (UiTone(0.24f, 783.99f, 783.99f, 0.004f, 0.110f, 0.15f), 0.09f, 0.80f)
        );
        SaveSfx("sfx_medkit_done_01.wav", ArcadeFinish(medOk, 0.74f, 0.10f, 5200f, 0.035f, 1.05f), log);

        var medNo = Mix(
            (UiTone(0.08f, 340f, 290f, 0.003f, 0.035f, 0.15f), 0.00f, 0.72f),
            (UiTone(0.11f, 260f, 210f, 0.003f, 0.048f, 0.15f), 0.06f, 0.72f)
        );
        SaveSfx("sfx_medkit_cancel_01.wav", ArcadeFinish(medNo, 0.70f, 0.10f, 4400f, 0.025f, 1.05f), log);

        // Game Over: kadens minor 16-bit gelap dramatis + ekor gong rendah
        var gong = ReadMono(LoadSrc("gong", Cc0 + @"sfx100\gong_01.ogg", staged), false, 1.45f, 0.68f);
        var goCad = Mix(
            (gong, 0f, 0.55f),
            (UiTone(0.32f, 293.66f, 293.66f, 0.01f, 0.18f, 0.25f), 0.00f, 0.65f),
            (UiTone(0.32f, 261.63f, 261.63f, 0.01f, 0.18f, 0.25f), 0.26f, 0.65f),
            (UiTone(0.75f, 220.00f, 214.00f, 0.01f, 0.42f, 0.28f), 0.52f, 0.75f)
        );
        SaveSfx("sfx_ui_gameover_01.wav", ArcadeFinish(goCad, 0.84f, 0.12f, 4200f, 0.080f, 1.12f), log);

        AssetDatabase.DeleteAsset(TmpDir.TrimEnd('/'));
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        log.AppendLine("SELESAI: 23 SFX inti (senjata, reload, UI, langkah, melee, granat, hit) diperbarui ke gaya Arcade Pixel 16-bit Modern!");
        return log.ToString();
    }
}
