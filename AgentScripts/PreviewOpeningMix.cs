using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
// Pratinjau audio seluruh opening (untuk didengar di luar Unity, misalnya di HP): 4 panel dengan suasana, efek,
// dan narasi, waktu sama dengan CutscenePlayer (fade 0,9 s, jeda kalimat, efek per panel dari BuildOpening).
public static class PreviewOpeningMix
{
    class Line { public string id; public string text; }
    class Script { public Line[] lines; }
    const int Fs = 44100;
    const string V = "Assets/_Project/Audio/Voice/", A = "Assets/_Project/Audio/SFX/Cutscene/";

    static readonly List<string> touched = new List<string>();
    static float[] Get(string p)
    {
        var imp = (AudioImporter)AssetImporter.GetAtPath(p); var s = imp.defaultSampleSettings;
        if (s.loadType != AudioClipLoadType.DecompressOnLoad) { s.loadType = AudioClipLoadType.DecompressOnLoad; imp.defaultSampleSettings = s; imp.SaveAndReimport(); touched.Add(p); }
        var c = AssetDatabase.LoadAssetAtPath<AudioClip>(p); c.LoadAudioData();
        var d = new float[c.samples * c.channels]; c.GetData(d, 0); return d;
    }

    public static string Run(string outPath)
    {
        touched.Clear();
        var script = Newtonsoft.Json.JsonConvert.DeserializeObject<Script>(File.ReadAllText("AgentScripts/_naskah_opening.json"));
        float LineTime(string id, string text) { float typed = text.Length / 30f + 1.2f, len = Get($"{V}vo_opening_{id}.wav").Length / (float)Fs; return Mathf.Max(len + 0.5f, Mathf.Min(typed, len + 1.2f)); }
        var amb = new[] { ("amb_opening_drone_loop", 0.55f), ("amb_opening_wind_loop", 0.45f), ("amb_opening_radio_loop", 0.4f), ("amb_opening_wind_loop", 0.35f) };
        var mix = new List<float>();
        void Add(float[] x, float at, float g, float until = -1f)
        {
            int o = (int)(at * Fs), end = until > 0 ? (int)(until * Fs) : o + x.Length;
            while (mix.Count < end) mix.Add(0f);
            for (int i = o; i < end; i++)
            {
                float fade = until > 0 ? Mathf.Clamp01((i - o) / (0.9f * Fs)) * Mathf.Clamp01((end - i) / (0.9f * Fs)) : 1f;
                mix[i] += x[(i - o) % x.Length] * g * fade;
            }
        }
        float t = 0f;
        for (int p = 1; p <= 4; p++)
        {
            var lines = script.lines.Where(l => l.id.StartsWith(p + "_")).ToArray();
            float start = t, cursor = t + 0.9f;
            var starts = new List<float>();
            foreach (var l in lines) { starts.Add(cursor - start); Add(Get($"{V}vo_opening_{l.id}.wav"), cursor, 1f); cursor += LineTime(l.id, l.text); }
            float end = cursor + 0.9f;
            Add(Get(A + amb[p - 1].Item1 + ".wav"), start, amb[p - 1].Item2, end);
            if (p == 1) Add(Get(A + "sfx_opening_boom.wav"), start + 0.45f, 1f);
            if (p == 2) { Add(Get(A + "sfx_opening_listrik_padam.wav"), start + starts[1] + 1.6f - 0.2f, 1f); Add(Get(A + "sfx_opening_geraman.wav"), start + starts[2] + 0.6f, 1f); }
            if (p == 4) Add(Get(A + "sfx_opening_guntur.wav"), start + 1.8f, 1f);
            t = end;
        }
        float m = 0.001f; foreach (var s in mix) m = Mathf.Max(m, Mathf.Abs(s)); float g = 0.9f / m;
        using (var w = new BinaryWriter(File.Create(outPath)))
        {
            int bytes = mix.Count * 2;
            w.Write(Encoding.ASCII.GetBytes("RIFF")); w.Write(36 + bytes); w.Write(Encoding.ASCII.GetBytes("WAVEfmt ")); w.Write(16); w.Write((short)1); w.Write((short)1); w.Write(Fs); w.Write(Fs * 2); w.Write((short)2); w.Write((short)16);
            w.Write(Encoding.ASCII.GetBytes("data")); w.Write(bytes); foreach (var s in mix) w.Write((short)(Mathf.Clamp(s * g, -1f, 1f) * 32767));
        }
        foreach (var p in touched) { var imp = (AudioImporter)AssetImporter.GetAtPath(p); var s = imp.defaultSampleSettings; s.loadType = AudioClipLoadType.CompressedInMemory; imp.defaultSampleSettings = s; imp.SaveAndReimport(); }
        return $"Pratinjau: {outPath} ({mix.Count / (float)Fs:0} detik)";
    }
}
