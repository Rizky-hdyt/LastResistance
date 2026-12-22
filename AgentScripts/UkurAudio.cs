using System;
using System.Linq;
using System.Text;
using LastResistance.Core;
using UnityEditor;
using UnityEngine;
// Ukur keras-lembut klip yang dipakai game (22 Desember 2026). Hanya membaca: puncak dan RMS jendela 50 ms terkeras, sudah
// dikali volume SoundLibrary, dalam dB. Musik diambil dari sampel 20 detik di tengah, dikali volume bawaan 0,6.
public static class UkurAudio
{
    static float Db(float v) => v <= 0f ? -99f : 20f * Mathf.Log10(v);
    static (float peak, float rms) Ukur(AudioClip c, int offset, int frames)
    {
        var d = new float[frames * c.channels];
        if (!c.GetData(d, offset)) return (0, 0);
        float peak = d.Max(x => Mathf.Abs(x)), best = 0f; int w = Mathf.Max(1, Mathf.Min(d.Length, c.frequency / 20 * c.channels));
        for (int i = 0; i + w <= d.Length; i += w) { double s = 0; for (int k = i; k < i + w; k++) s += d[k] * d[k]; best = Mathf.Max(best, Mathf.Sqrt((float)(s / w))); }
        return (peak, best);
    }
    public static string Run()
    {
        var sb = new StringBuilder();
        var lib = AssetDatabase.LoadAssetAtPath<SoundLibrary>("Assets/_Project/Data/SoundLibrary.asset");
        foreach (var e in lib.entries.OrderBy(x => x.id))
            foreach (var c in e.clips)
            {
                if (c == null) { sb.AppendLine($"{e.id}: KLIP KOSONG"); continue; }
                c.LoadAudioData();
                var (p, r) = Ukur(c, 0, c.samples);
                sb.AppendLine($"{e.id,-15} {c.name,-28} {c.length,5:0.00}s puncak {Db(p * e.volume),6:0.0} rms {Db(r * e.volume),6:0.0}");
            }
        foreach (SfxId id in Enum.GetValues(typeof(SfxId))) if (lib.Get(id) == null) sb.AppendLine($"{id}: TIDAK ADA di SoundLibrary");
        foreach (var n in new[] { "bgm_main_menu_loop", "bgm_ruined_city_loop" })
        {
            var c = AssetDatabase.LoadAssetAtPath<AudioClip>($"Assets/_Project/Audio/BGM/{n}.ogg");
            sb.AppendLine($"{n} {c.length:0.0}s {c.channels}ch {c.loadType}");
        }
        return sb.ToString();
    }
}
