using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

// Mengekspor klip audio proyek (misalnya OGG dari Kenney) menjadi WAV 16-bit untuk diolah AgentScripts/suara/bentuk.js.
// Argumen: "folder tujuan di dalam proyek|path aset|path aset|...". Hanya membaca aset; yang ditulis hanya folder tujuan.
public static class EksporKlipWav
{
    public static string Run(string daftar)
    {
        var a = daftar.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries); string dst = a[0]; Directory.CreateDirectory(dst); var log = new StringBuilder();
        foreach (var p in a.Skip(1))
        {
            var c = AssetDatabase.LoadAssetAtPath<AudioClip>(p);
            if (c == null) { log.AppendLine("TIDAK ADA " + p); continue; }
            c.LoadAudioData();
            var d = new float[c.samples * c.channels];
            if (!c.GetData(d, 0)) { log.AppendLine("GAGAL DIBACA " + p); continue; }
            using var w = new BinaryWriter(File.Create(Path.Combine(dst, Path.GetFileNameWithoutExtension(p) + ".wav")));
            int n = d.Length * 2;
            w.Write(Encoding.ASCII.GetBytes("RIFF")); w.Write(36 + n); w.Write(Encoding.ASCII.GetBytes("WAVEfmt ")); w.Write(16);
            w.Write((short)1); w.Write((short)c.channels); w.Write(c.frequency); w.Write(c.frequency * c.channels * 2); w.Write((short)(c.channels * 2)); w.Write((short)16);
            w.Write(Encoding.ASCII.GetBytes("data")); w.Write(n);
            foreach (var s in d) w.Write((short)Mathf.Clamp(Mathf.RoundToInt(s * 32767f), -32768, 32767));
            log.Append(c.name).Append(' ').Append(c.length.ToString("0.00")).Append("s  ");
        }
        return log.ToString();
    }
}
