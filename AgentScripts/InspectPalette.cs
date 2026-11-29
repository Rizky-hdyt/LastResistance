using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
// Palet sprite + peta ASCII (huruf = indeks warna terbanyak) untuk memisahkan bagian gambar per warna.
public static class InspectPalette
{
    public static string Run(string file, int x0, int y0, int w, int h)
    {
        var t = new Texture2D(2, 2); t.LoadImage(File.ReadAllBytes(file));
        var px = t.GetPixels32(); int W = t.width, H = t.height;
        var groups = px.Where(p => p.a > 0).GroupBy(p => (p.r, p.g, p.b)).OrderByDescending(g => g.Count()).ToList();
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        var sb = new StringBuilder($"{W}x{H} {groups.Count} warna\n");
        for (int i = 0; i < groups.Count; i++) sb.Append($"{(i < chars.Length ? chars[i] : '?')}={groups[i].Key.r},{groups[i].Key.g},{groups[i].Key.b}({groups[i].Count()}) ");
        sb.AppendLine();
        var idx = groups.Select((g, i) => (g.Key, i)).ToDictionary(k => k.Key, k => k.i);
        for (int y = y0; y < y0 + h; y++) // y dari atas
        {
            sb.Append($"{y,2} ");
            for (int x = x0; x < x0 + w; x++)
            {
                var p = px[(H - 1 - y) * W + x];
                sb.Append(p.a == 0 ? '.' : idx[(p.r, p.g, p.b)] < chars.Length ? chars[idx[(p.r, p.g, p.b)]] : '?');
            }
            sb.AppendLine();
        }
        return sb.ToString();
    }
}
