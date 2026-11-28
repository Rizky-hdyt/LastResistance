using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

// Audio cutscene pembuka (GDD 8.1 Narasi, usulan): narasi TTS mentah diolah agar terdengar seperti narator film
// (filter, kompresi, gema ruang), kalimat pesan radio diberi efek transmisi radio, dan suasana per panel dibuat
// (dentuman ledakan CORE, dengung, angin malam, listrik padam, geraman monster, statis radio, guntur). Hasil WAV.
public static class BuildOpeningAudio
{
    const string Root = "Assets/_Project";
    const string VoiceDir = Root + "/Audio/Voice/";
    const string RawDir = VoiceDir + "Raw/";
    const string AmbDir = Root + "/Audio/SFX/Cutscene/";
    const string Pgim = "Assets/AUDIO PGIM/AUDIO PGIM/";
    const int Fs = 44100;
    static readonly System.Random Rng = new System.Random(7);

    // ---------- DSP ----------
    class Biquad
    {
        float b0, b1, b2, a1, a2, z1, z2;
        static Biquad Make(float b0, float b1, float b2, float a0, float a1, float a2) => new Biquad { b0 = b0 / a0, b1 = b1 / a0, b2 = b2 / a0, a1 = a1 / a0, a2 = a2 / a0 };
        public static Biquad LP(float f, int fs, float q = 0.707f) { float w = 2 * Mathf.PI * f / fs, c = Mathf.Cos(w), al = Mathf.Sin(w) / (2 * q); return Make((1 - c) / 2, 1 - c, (1 - c) / 2, 1 + al, -2 * c, 1 - al); }
        public static Biquad HP(float f, int fs, float q = 0.707f) { float w = 2 * Mathf.PI * f / fs, c = Mathf.Cos(w), al = Mathf.Sin(w) / (2 * q); return Make((1 + c) / 2, -(1 + c), (1 + c) / 2, 1 + al, -2 * c, 1 - al); }
        public static Biquad LowShelf(float f, int fs, float db)
        {
            float A = Mathf.Pow(10, db / 40), w = 2 * Mathf.PI * f / fs, c = Mathf.Cos(w), s = Mathf.Sin(w), al = s / 2 * Mathf.Sqrt(2), sq = 2 * Mathf.Sqrt(A) * al;
            return Make(A * ((A + 1) - (A - 1) * c + sq), 2 * A * ((A - 1) - (A + 1) * c), A * ((A + 1) - (A - 1) * c - sq), (A + 1) + (A - 1) * c + sq, -2 * ((A - 1) + (A + 1) * c), (A + 1) + (A - 1) * c - sq);
        }
        public float P(float x) { float y = b0 * x + z1; z1 = b1 * x - a1 * y + z2; z2 = b2 * x - a2 * y; return y; }
    }

    static float[] Filter(float[] x, params Biquad[] fs) { var y = (float[])x.Clone(); foreach (var f in fs) for (int i = 0; i < y.Length; i++) y[i] = f.P(y[i]); return y; }

    static float[] Compress(float[] x, int fs, float thrDb, float ratio)
    {
        float thr = Mathf.Pow(10, thrDb / 20), env = 0, atk = Mathf.Exp(-1f / (0.005f * fs)), rel = Mathf.Exp(-1f / (0.12f * fs));
        var y = new float[x.Length];
        for (int i = 0; i < x.Length; i++)
        {
            float a = Mathf.Abs(x[i]);
            env = a > env ? atk * env + (1 - atk) * a : rel * env + (1 - rel) * a;
            float g = env > thr ? (thr + (env - thr) / ratio) / env : 1f;
            y[i] = x[i] * g;
        }
        return y;
    }

    static float[] Normalize(float[] x, float peakDb)
    {
        float m = 1e-6f; foreach (var v in x) m = Mathf.Max(m, Mathf.Abs(v));
        float g = Mathf.Pow(10, peakDb / 20) / m;
        var y = new float[x.Length]; for (int i = 0; i < x.Length; i++) y[i] = x[i] * g; return y;
    }

    // Gema ruang ala Freeverb (4 comb + 2 allpass), wet = porsi gema.
    static float[] Reverb(float[] x, int fs, float wet, float room = 0.8f, float damp = 0.35f, float tail = 1.5f)
    {
        int n = x.Length + (int)(tail * fs);
        var y = new float[n];
        float[] combMs = { 29.7f, 37.1f, 41.1f, 43.7f }, apMs = { 5.0f, 1.7f };
        var acc = new float[n];
        foreach (var ms in combMs)
        {
            var buf = new float[(int)(ms * fs / 1000f)]; int bi = 0; float store = 0;
            for (int i = 0; i < n; i++)
            {
                float input = i < x.Length ? x[i] : 0f;
                float o = buf[bi]; store = o * (1 - damp) + store * damp; buf[bi] = input + store * room;
                bi = (bi + 1) % buf.Length; acc[i] += o * 0.25f;
            }
        }
        foreach (var ms in apMs)
        {
            var buf = new float[(int)(ms * fs / 1000f)]; int bi = 0;
            for (int i = 0; i < n; i++) { float b = buf[bi]; float o = -acc[i] + b; buf[bi] = acc[i] + b * 0.5f; bi = (bi + 1) % buf.Length; acc[i] = o; }
        }
        for (int i = 0; i < n; i++) y[i] = (i < x.Length ? x[i] * (1 - wet * 0.5f) : 0f) + acc[i] * wet;
        return y;
    }

    static float[] Resample(float[] x, int from, int to)
    {
        if (from == to) return x;
        int n = (int)((long)x.Length * to / from); var y = new float[n];
        for (int i = 0; i < n; i++) { float p = i * (float)from / to; int a = (int)p; float t = p - a; y[i] = a + 1 < x.Length ? Mathf.Lerp(x[a], x[a + 1], t) : x[Mathf.Min(a, x.Length - 1)]; }
        return y;
    }

    static float[] Load(string path)
    {
        var imp = (AudioImporter)AssetImporter.GetAtPath(path);
        var s = imp.defaultSampleSettings; s.loadType = AudioClipLoadType.DecompressOnLoad; imp.defaultSampleSettings = s;
        imp.forceToMono = true; imp.SaveAndReimport();
        var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        clip.LoadAudioData();
        var data = new float[clip.samples * clip.channels];
        clip.GetData(data, 0);
        if (clip.channels > 1) { var m = new float[clip.samples]; for (int i = 0; i < m.Length; i++) { float sum = 0; for (int c = 0; c < clip.channels; c++) sum += data[i * clip.channels + c]; m[i] = sum / clip.channels; } data = m; }
        return Resample(data, clip.frequency, Fs);
    }

    static void SaveWav(string path, float[] x)
    {
        using (var w = new BinaryWriter(File.Create(path)))
        {
            int bytes = x.Length * 2;
            w.Write(Encoding.ASCII.GetBytes("RIFF")); w.Write(36 + bytes); w.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
            w.Write(16); w.Write((short)1); w.Write((short)1); w.Write(Fs); w.Write(Fs * 2); w.Write((short)2); w.Write((short)16);
            w.Write(Encoding.ASCII.GetBytes("data")); w.Write(bytes);
            foreach (var v in x) w.Write((short)(Mathf.Clamp(v, -1f, 1f) * 32767));
        }
    }

    static float White() => (float)(Rng.NextDouble() * 2 - 1);
    static float[] Noise(float sec) { var y = new float[(int)(sec * Fs)]; for (int i = 0; i < y.Length; i++) y[i] = White(); return y; }
    static float[] Brown(float sec) { var y = new float[(int)(sec * Fs)]; float b = 0; for (int i = 0; i < y.Length; i++) { b = (b + 0.02f * White()) / 1.02f; y[i] = b * 3.5f; } return y; }

    // Loop mulus: ujung disilangkan dengan awal.
    static float[] MakeLoop(float[] x, float xfadeSec)
    {
        int f = (int)(xfadeSec * Fs); var y = new float[x.Length - f];
        for (int i = 0; i < y.Length; i++) y[i] = x[i];
        for (int i = 0; i < f; i++) { float t = i / (float)f; y[i] = x[i] * t + x[y.Length + i] * (1 - t); }
        return y;
    }

    static float[] Mix(int len, params (float[] s, float gain, int offset)[] parts)
    {
        var y = new float[len];
        foreach (var (s, g, o) in parts) for (int i = 0; i < s.Length && o + i < len; i++) if (o + i >= 0) y[o + i] += s[i] * g;
        return y;
    }

    static float[] Envelope(float[] x, float attack, float decay)
    {
        var y = new float[x.Length];
        for (int i = 0; i < x.Length; i++) { float t = i / (float)Fs; float e = t < attack ? t / attack : Mathf.Exp(-(t - attack) / decay); y[i] = x[i] * e; }
        return y;
    }

    static float[] Loudest(float[] x, float sec)
    {
        int w = (int)(sec * Fs), best = 0; double bestE = -1, e = 0;
        for (int i = 0; i < x.Length; i++) { e += x[i] * x[i]; if (i >= w) e -= x[i - w] * x[i - w]; if (i >= w - 1 && e > bestE) { bestE = e; best = i - w + 1; } }
        var y = new float[Mathf.Min(w, x.Length)]; Array.Copy(x, best, y, 0, y.Length);
        int f = Fs / 20; for (int i = 0; i < f && i < y.Length; i++) { y[i] *= i / (float)f; y[y.Length - 1 - i] *= i / (float)f; }
        return y;
    }

    // ---------- Narasi ----------
    static float[] Narrator(float[] v)
    {
        v = Filter(v, Biquad.HP(75, Fs), Biquad.LowShelf(180, Fs, 3.5f), Biquad.LP(9000, Fs));
        v = Compress(v, Fs, -20, 3.5f);
        v = Normalize(v, -3);
        v = Reverb(v, Fs, 0.22f, 0.82f, 0.4f, 1.4f);
        return Normalize(v, -2);
    }

    static float[] Radio(float[] v, float[] staticBed)
    {
        v = Filter(v, Biquad.HP(450, Fs), Biquad.HP(450, Fs), Biquad.LP(2600, Fs), Biquad.LP(2600, Fs));
        v = Normalize(v, -3);
        for (int i = 0; i < v.Length; i++) v[i] = (float)Math.Tanh(v[i] * 2.6f) * 0.8f;           // sinyal pecah
        int pad = Fs / 4;
        var squelch = Envelope(Filter(Noise(0.18f), Biquad.HP(1500, Fs)), 0.005f, 0.06f);
        int len = v.Length + pad * 2;
        var bed = new float[len]; for (int i = 0; i < len; i++) bed[i] = staticBed[i % staticBed.Length];
        var crackle = new float[len]; for (int i = 0; i < len; i++) if (Rng.NextDouble() < 0.0006) crackle[i] = White() * 0.6f;
        var y = Mix(len, (v, 1f, pad), (bed, 0.16f, 0), (crackle, 1f, 0), (squelch, 0.5f, 0), (squelch, 0.5f, len - squelch.Length));
        y = Reverb(y, Fs, 0.06f, 0.7f, 0.5f, 0.6f);
        return Normalize(y, -3);
    }

    // ---------- Naskah baru: frasa dirakit dengan jeda (AgentScripts/_naskah_opening.json) ----------
    [Serializable] class Line { public string id; public string text; public bool radio; public int[] pauses; }
    [Serializable] class Script { public Line[] lines; }
    const string Raw2 = VoiceDir + "Raw2/";

    static Script LoadScript() { AssetDatabase.Refresh(); return Newtonsoft.Json.JsonConvert.DeserializeObject<Script>(File.ReadAllText("AgentScripts/_naskah_opening.json")); }

    // Frasa disambung dengan jeda sesuai naskah; ujung frasa dipudarkan singkat agar sambungan halus.
    static float[] Assemble(string narrator, Line line)
    {
        var parts = new System.Collections.Generic.List<float>();
        for (int k = 0; k < line.pauses.Length; k++)
        {
            var p = Load($"{Raw2}{narrator}/{line.id}_{k}.mp3");
            p = TrimSilence(p);
            int f = Fs / 100; for (int i = 0; i < f && i < p.Length; i++) { p[i] *= i / (float)f; p[p.Length - 1 - i] *= i / (float)f; }
            parts.AddRange(p);
            parts.AddRange(new float[(int)(line.pauses[k] / 1000f * Fs)]);
        }
        return parts.ToArray();
    }

    static float[] TrimSilence(float[] x)
    {
        int a = 0, b = x.Length - 1;
        while (a < b && Mathf.Abs(x[a]) < 0.01f) a++;
        while (b > a && Mathf.Abs(x[b]) < 0.01f) b--;
        a = Mathf.Max(0, a - Fs / 50); b = Mathf.Min(x.Length - 1, b + Fs / 25);
        var y = new float[b - a + 1]; Array.Copy(x, a, y, 0, y.Length); return y;
    }

    // Narator bercerita: pengolahan ringan (tidak mengubah karakter suara), gema ruang tipis.
    static float[] Storyteller(float[] v)
    {
        v = Filter(v, Biquad.HP(70, Fs), Biquad.LowShelf(200, Fs, 2f), Biquad.LP(8500, Fs));
        v = Compress(v, Fs, -22, 2.2f);
        v = Normalize(v, -3);
        v = Reverb(v, Fs, 0.12f, 0.78f, 0.45f, 1.0f);
        return Normalize(v, -2);
    }

    /// <summary>Contoh dengar: baris panel 1 untuk setiap narator, disimpan ke folder di luar proyek.</summary>
    public static string Samples(string outDir)
    {
        var script = LoadScript();
        var log = new StringBuilder();
        foreach (var narrator in new[] { "Ava", "Ardi" })
        {
            var all = new System.Collections.Generic.List<float>();
            foreach (var line in script.lines.Where(l => l.id.StartsWith("1_"))) { all.AddRange(Storyteller(Assemble(narrator, line))); all.AddRange(new float[Fs / 3]); }
            string path = Path.Combine(outDir, $"Contoh3_{narrator}.wav");
            SaveWav(path, all.ToArray());
            log.Append($"{narrator}: {all.Count / (float)Fs:0.0} s; ");
        }
        return log.ToString();
    }

    /// <summary>Narasi akhir dari naskah baru dengan narator pilihan.</summary>
    public static string BuildNarration(string narrator)
    {
        var script = LoadScript();
        var radioStatic = Normalize(Load(Pgim + "SOLDIER/radio_noise_loop.wav"), -6);
        var log = new StringBuilder($"Narator {narrator}: ");
        foreach (var f in Directory.GetFiles(VoiceDir, "vo_opening_*.wav")) AssetDatabase.DeleteAsset(f.Replace('\\', '/'));
        foreach (var line in script.lines)
        {
            var raw = Assemble(narrator, line);
            var y = line.radio ? Radio(raw, radioStatic) : Storyteller(raw);
            SaveWav($"{VoiceDir}vo_opening_{line.id}.wav", y);
            log.Append($"{line.id} {y.Length / (float)Fs:0.0}s; ");
        }
        AssetDatabase.Refresh();
        foreach (var f in Directory.GetFiles(VoiceDir, "vo_opening_*.wav")) Mono(f.Replace('\\', '/'), false);
        File.WriteAllText("AgentScripts/_narator_opening.txt", narrator);
        return log.ToString();
    }

    // ---------- VoxCPM2 (TTS lokal, Apache-2.0): satu rekaman utuh per kalimat ----------
    const string Raw3 = VoiceDir + "Raw3/";
    const string SfxDir = Root + "/Audio/SFX/";

    /// <summary>Salin hasil VoxCPM2 (folder per suara: narator, Radio, Soldier) ke Audio/Voice/Raw3. Klip acuan "_*.wav" tidak ikut.</summary>
    public static string ImportVox(string srcRoot)
    {
        int n = 0;
        foreach (var dir in Directory.GetDirectories(srcRoot))
        {
            string name = Path.GetFileName(dir);
            if (name.StartsWith("_")) continue;
            Directory.CreateDirectory(Raw3 + name);
            foreach (var f in Directory.GetFiles(dir, "*.wav"))
            {
                if (Path.GetFileName(f).StartsWith("_")) continue;
                File.Copy(f, $"{Raw3}{name}/{Path.GetFileName(f)}", true);
                n++;
            }
        }
        AssetDatabase.Refresh();
        return $"{n} rekaman VoxCPM2 disalin ke {Raw3}";
    }

    // Jeda dramatis "..." di tengah kalimat: celah sunyi terdekat dari posisi "..." (perbandingan huruf) diperpanjang.
    static float[] ExtendPauses(float[] x, string text, float addSec)
    {
        var marks = new List<float>();
        string t = text.Trim();
        for (int i = t.IndexOf("..."); i >= 0; i = t.IndexOf("...", i + 3))
            if (i > 0 && i + 3 < t.Length - 1) marks.Add(i / (float)t.Length);
        if (marks.Count == 0) return x;
        int hop = Fs / 100, frames = x.Length / hop;
        var rms = new float[frames]; float peak = 1e-6f;
        for (int f = 0; f < frames; f++) { double s = 0; for (int i = 0; i < hop; i++) { float v = x[f * hop + i]; s += v * v; } rms[f] = (float)Math.Sqrt(s / hop); peak = Mathf.Max(peak, rms[f]); }
        var gaps = new List<(int a, int b)>(); int start = -1;
        for (int f = 0; f <= frames; f++)
        {
            bool quiet = f < frames && rms[f] < peak * 0.06f;
            if (quiet && start < 0) start = f;
            else if (!quiet && start >= 0) { if (f - start >= 5 && start > 10 && f < frames - 10) gaps.Add((start, f)); start = -1; }
        }
        var inserts = new List<int>();
        foreach (var m in marks)
        {
            int best = -1; float bestD = 1e9f;
            foreach (var g in gaps) { float c = (g.a + g.b) * 0.5f / frames, d = Mathf.Abs(c - m); if (d < bestD) { bestD = d; best = (g.a + g.b) / 2 * hop; } }
            if (best >= 0 && bestD < 0.25f) inserts.Add(best);
        }
        inserts.Sort();
        var y = new List<float>(x.Length + inserts.Count * (int)(addSec * Fs));
        int prev = 0;
        foreach (var p in inserts) { for (int i = prev; i < p; i++) y.Add(x[i]); y.AddRange(new float[(int)(addSec * Fs)]); prev = p; }
        for (int i = prev; i < x.Length; i++) y.Add(x[i]);
        return y.ToArray();
    }

    // Pengolahan sangat ringan (revisi 28 Nov 2026: "nada biasa seperti bercerita, jangan diberatkan"): tanpa penebalan
    // bass, kompresi lembut, gema ruang tipis. Karakter suara VoxCPM2 dibiarkan apa adanya.
    static float[] Natural(float[] v)
    {
        v = Filter(v, Biquad.HP(80, Fs), Biquad.LP(11000, Fs));
        v = Compress(v, Fs, -24, 1.6f);
        v = Normalize(v, -3);
        v = Reverb(v, Fs, 0.05f, 0.7f, 0.5f, 0.5f);
        return Normalize(v, -2);
    }

    static float[] VoxLine(string narrator, Line line, float[] radioStatic) => line.radio
        ? Radio(TrimSilence(Load($"{Raw3}Radio/{line.id}.wav")), radioStatic)
        : Natural(ExtendPauses(TrimSilence(Load($"{Raw3}{narrator}/{line.id}.wav")), line.text, 0.3f));

    /// <summary>Narasi akhir dari rekaman VoxCPM2 dengan narator pilihan (Sari atau Bima). Pesan radio memakai suara Dominion.</summary>
    public static string BuildNarrationVox(string narrator)
    {
        var script = LoadScript();
        var radioStatic = Normalize(Load(Pgim + "SOLDIER/radio_noise_loop.wav"), -6);
        var log = new StringBuilder($"Narator {narrator} (VoxCPM2): ");
        foreach (var f in Directory.GetFiles(VoiceDir, "vo_opening_*.wav")) AssetDatabase.DeleteAsset(f.Replace('\\', '/'));
        foreach (var line in script.lines)
        {
            var y = VoxLine(narrator, line, radioStatic);
            SaveWav($"{VoiceDir}vo_opening_{line.id}.wav", y);
            log.Append($"{line.id} {y.Length / (float)Fs:0.0}s; ");
        }
        AssetDatabase.Refresh();
        foreach (var f in Directory.GetFiles(VoiceDir, "vo_opening_*.wav")) Mono(f.Replace('\\', '/'), false);
        File.WriteAllText("AgentScripts/_narator_opening.txt", narrator + " (VoxCPM2)");
        return log.ToString();
    }

    /// <summary>Contoh dengar panel 1 untuk setiap narator VoxCPM2, disimpan ke folder di luar proyek.</summary>
    public static string SamplesVox(string outDir)
    {
        var script = LoadScript();
        var log = new StringBuilder();
        foreach (var narrator in new[] { "Sari", "Bima" })
        {
            var all = new List<float>();
            foreach (var line in script.lines.Where(l => !l.radio)) { all.AddRange(VoxLine(narrator, line, null)); all.AddRange(new float[Fs / 2]); }
            string path = Path.Combine(outDir, $"Narator_{narrator}.wav");
            SaveWav(path, all.ToArray());
            log.Append($"{narrator}: {all.Count / (float)Fs:0.0} s; ");
        }
        return log.ToString();
    }

    /// <summary>
    /// Panggilan radio Soldier (GDD 5.1 tanda suara, 8.1): dua bip tombol radio, suara VoxCPM2 dengan efek radio, statis.
    /// Hasil Audio/SFX/sfx_soldier_radio_0x.wav (dipakai SoundLibrary lewat BuildAudio).
    /// </summary>
    public static string BuildSoldierRadio()
    {
        var radioStatic = Normalize(Load(Pgim + "SOLDIER/radio_noise_loop.wav"), -6);
        var files = Directory.GetFiles(Raw3 + "Soldier", "soldier_radio_*.wav").Select(f => f.Replace('\\', '/')).OrderBy(f => f).ToArray();
        var log = new StringBuilder("Radio Soldier: ");
        for (int k = 0; k < files.Length; k++)
        {
            var v = TrimSilence(Load(files[k]));
            var chirp = new float[(int)(0.16f * Fs)];
            for (int i = 0; i < chirp.Length; i++) { float t = i / (float)Fs; bool on = t < 0.06f || (t > 0.09f && t < 0.15f); chirp[i] = on ? 0.45f * Mathf.Sin(2 * Mathf.PI * 1600f * t) : 0f; }
            var voice = new List<float>(chirp); voice.AddRange(new float[Fs / 20]); voice.AddRange(v);
            var y = Radio(voice.ToArray(), radioStatic);
            string path = $"{SfxDir}sfx_soldier_radio_{k + 1:00}.wav";
            SaveWav(path, y);
            log.Append($"{Path.GetFileName(path)} {y.Length / (float)Fs:0.0}s; ");
        }
        AssetDatabase.Refresh();
        for (int k = 0; k < files.Length; k++) Mono($"{SfxDir}sfx_soldier_radio_{k + 1:00}.wav", false);
        return log.ToString();
    }

    public static string Run()
    {
        var log = new StringBuilder();
        Directory.CreateDirectory(RawDir); Directory.CreateDirectory(AmbDir);
        string tts = Path.Combine(Path.GetTempPath(), "claude", "4c93e266856f4baa", "b1e9a8d6-f0cc-409a-b9ed-c800fe28287c", "scratchpad", "tts", "out");
        string[] ids = { "1_1", "1_2", "2_1", "2_2", "3_1", "3_2", "4_1", "4_2" };
        foreach (var id in ids)
        {
            string src = Path.Combine(tts, $"narasi_opening_{id}.mp3");
            if (File.Exists(src)) File.Copy(src, $"{RawDir}vo_opening_raw_{id}.mp3", true);
        }
        AssetDatabase.Refresh();

        // Bahan
        var radioStatic = Load(Pgim + "SOLDIER/radio_noise_loop.wav");
        radioStatic = Normalize(radioStatic, -6);
        var snarl = Load(Pgim + "MUTANT/monster-snarls-2.ogg");

        foreach (var id in ids)
        {
            var raw = Load($"{RawDir}vo_opening_raw_{id}.mp3");
            var y = id == "3_2" ? Radio(raw, radioStatic) : Narrator(raw);
            SaveWav($"{VoiceDir}vo_opening_{id}.wav", y);
            log.Append($"{id} {y.Length / (float)Fs:0.0}s{(id == "3_2" ? " (radio)" : "")}; ");
        }
        foreach (var id in ids) AssetDatabase.DeleteAsset($"{VoiceDir}vo_opening_{id}.mp3"); // versi mp3 lama diganti WAV olahan

        // Suasana: dengung rendah (panel 1), angin malam (panel 2 dan 4), statis radio + dengung listrik (panel 3).
        var drone = Filter(Brown(9f), Biquad.LP(110, Fs), Biquad.LP(110, Fs));
        for (int i = 0; i < drone.Length; i++) drone[i] += 0.25f * Mathf.Sin(2 * Mathf.PI * 41f * i / Fs) * (0.7f + 0.3f * Mathf.Sin(2 * Mathf.PI * 0.2f * i / Fs));
        SaveWav(AmbDir + "amb_opening_drone_loop.wav", Normalize(MakeLoop(drone, 1f), -10));
        var wind = Filter(Noise(11f), Biquad.HP(180, Fs), Biquad.LP(900, Fs));
        for (int i = 0; i < wind.Length; i++) { float t = i / (float)Fs; wind[i] *= 0.5f + 0.35f * Mathf.Sin(2 * Mathf.PI * 0.13f * t) + 0.15f * Mathf.Sin(2 * Mathf.PI * 0.37f * t + 1f); }
        SaveWav(AmbDir + "amb_opening_wind_loop.wav", Normalize(MakeLoop(wind, 1.5f), -12));
        var hum = new float[radioStatic.Length];
        for (int i = 0; i < hum.Length; i++) hum[i] = radioStatic[i] * 0.6f + 0.15f * Mathf.Sin(2 * Mathf.PI * 50f * i / Fs) + 0.06f * Mathf.Sin(2 * Mathf.PI * 100f * i / Fs);
        SaveWav(AmbDir + "amb_opening_radio_loop.wav", Normalize(MakeLoop(hum, 0.3f), -14));

        // Stinger: dentuman ledakan CORE, listrik padam, geraman monster jauh, guntur.
        var boom = Envelope(Filter(Brown(5f), Biquad.LP(140, Fs)), 0.03f, 1.6f);
        var sub = new float[boom.Length]; for (int i = 0; i < sub.Length; i++) { float t = i / (float)Fs; sub[i] = Mathf.Sin(2 * Mathf.PI * Mathf.Lerp(62f, 32f, Mathf.Clamp01(t / 2f)) * t) * Mathf.Exp(-t / 1.4f); }
        var crack = Envelope(Filter(Noise(1f), Biquad.HP(800, Fs)), 0.002f, 0.12f);
        SaveWav(AmbDir + "sfx_opening_boom.wav", Normalize(Reverb(Mix(boom.Length, (boom, 1f, 0), (sub, 0.7f, 0), (crack, 0.35f, 0)), Fs, 0.3f, 0.86f, 0.3f, 2f), -1));
        var zap = new float[(int)(1.3f * Fs)];
        for (int i = 0; i < zap.Length; i++) { float t = i / (float)Fs; float f = Mathf.Lerp(420f, 55f, Mathf.Clamp01(t / 1.1f)); zap[i] = (Mathf.Sign(Mathf.Sin(2 * Mathf.PI * f * t)) * 0.4f + White() * 0.15f) * Mathf.Clamp01(1.3f - t) * (t < 0.02f ? t / 0.02f : 1f); }
        SaveWav(AmbDir + "sfx_opening_listrik_padam.wav", Normalize(Filter(zap, Biquad.LP(2500, Fs)), -6));
        var growl = Reverb(Filter(Loudest(snarl, 2.4f), Biquad.LP(2200, Fs)), Fs, 0.35f, 0.85f, 0.4f, 1.6f);
        SaveWav(AmbDir + "sfx_opening_geraman.wav", Normalize(growl, -4));
        var thunder = Envelope(Filter(Brown(6f), Biquad.LP(220, Fs)), 0.4f, 1.8f);
        for (int i = 0; i < thunder.Length; i++) thunder[i] *= 0.6f + 0.4f * Mathf.Sin(2 * Mathf.PI * 3.1f * i / Fs) * Mathf.Sin(2 * Mathf.PI * 1.7f * i / Fs);
        SaveWav(AmbDir + "sfx_opening_guntur.wav", Normalize(Reverb(thunder, Fs, 0.3f, 0.85f, 0.4f, 1.5f), -6));

        AssetDatabase.Refresh();
        foreach (var f in Directory.GetFiles(VoiceDir, "vo_opening_*.wav")) Mono(f.Replace('\\', '/'), false);
        foreach (var f in Directory.GetFiles(AmbDir, "*.wav")) Mono(f.Replace('\\', '/'), f.Contains("_loop"));
        log.AppendLine("\nSuasana: dengung, angin, radio (loop); dentuman, listrik padam, geraman, guntur");
        return log.ToString();
    }

    static void Mono(string path, bool loop)
    {
        var imp = (AudioImporter)AssetImporter.GetAtPath(path);
        imp.forceToMono = true;
        var s = imp.defaultSampleSettings;
        s.loadType = AudioClipLoadType.CompressedInMemory; s.compressionFormat = AudioCompressionFormat.Vorbis; s.quality = 0.7f;
        imp.defaultSampleSettings = s;
        imp.SaveAndReimport();
    }
}
