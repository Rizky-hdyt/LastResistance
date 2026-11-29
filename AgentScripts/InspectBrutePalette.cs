using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
// Bandingkan palet antar animasi Brute: warna unik per animasi dan warna yang tidak ada di palet idle.
public static class InspectBrutePalette
{
    const string Dir = "Assets/brute_animasi_gpt_lengkap/brute_animasi_gpt/";
    public static string Run()
    {
        var sb = new StringBuilder();
        var pal = new Dictionary<string, HashSet<int>>();
        foreach (var anim in Directory.GetDirectories(Dir).Select(Path.GetFileName))
        {
            var set = new HashSet<int>();
            foreach (var f in Directory.GetFiles(Dir + anim, "*.png"))
            {
                var t = new Texture2D(2, 2); t.LoadImage(File.ReadAllBytes(f));
                foreach (var p in t.GetPixels32()) if (p.a > 0) set.Add(p.r << 16 | p.g << 8 | p.b);
                Object.DestroyImmediate(t);
            }
            pal[anim] = set;
        }
        var idle = pal["idle"];
        string Hex(int c) => $"#{c:X6}";
        sb.AppendLine("idle: " + string.Join(" ", idle.OrderBy(c => c).Select(Hex)));
        foreach (var kv in pal.OrderBy(k => k.Key))
            sb.AppendLine($"{kv.Key}: {kv.Value.Count} warna, di luar idle: {string.Join(" ", kv.Value.Except(idle).Select(Hex))}");
        return sb.ToString();
    }
}
