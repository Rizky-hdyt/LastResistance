using System.IO;
using System.Linq;
using UnityEngine;
// Berapa piksel sprite A yang warnanya persis ada di sprite B.
public static class InspectColorOverlap
{
    public static string Run(string a, string b)
    {
        Color32[] L(string p) { var t = new Texture2D(2, 2); t.LoadImage(File.ReadAllBytes(p)); return t.GetPixels32(); }
        var set = L(b).Where(p => p.a > 0).Select(p => (p.r, p.g, p.b)).ToHashSet();
        var pa = L(a).Where(p => p.a > 0).ToArray();
        return $"{pa.Count(p => set.Contains((p.r, p.g, p.b)))}/{pa.Length} piksel A memakai warna B ({set.Count} warna)";
    }
}
