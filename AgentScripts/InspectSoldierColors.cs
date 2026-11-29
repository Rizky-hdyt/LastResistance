using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
// Hitung warna piksel sprite Soldier untuk menentukan bagian merah yang akan menyala.
public static class InspectSoldierColors
{
    public static string Run(string file)
    {
        var tex = new Texture2D(2, 2); tex.LoadImage(File.ReadAllBytes("Assets/_Project/Art/Enemies/Soldier/Prototype64/" + file));
        var px = tex.GetPixels32();
        var sb = new StringBuilder($"{tex.width}x{tex.height}\n");
        foreach (var g in px.Where(p => p.a > 0).GroupBy(p => (p.r / 16, p.g / 16, p.b / 16)).OrderByDescending(g => g.Count()).Take(45))
            sb.AppendLine($"{g.Key.Item1 * 16},{g.Key.Item2 * 16},{g.Key.Item3 * 16} x{g.Count()}");
        // peta ASCII: # gelap, + abu, R merah
        for (int y = tex.height - 1; y >= 0; y--)
        {
            for (int x = 0; x < tex.width; x++)
            {
                var p = px[y * tex.width + x];
                if (p.a < 128) { sb.Append('.'); continue; }
                bool red = p.r > 70 && p.r > p.g * 1.5f && p.r > p.b * 1.4f;
                sb.Append(red ? 'R' : (p.r + p.g + p.b) / 3 < 50 ? '#' : '+');
            }
            sb.AppendLine();
        }
        return sb.ToString();
    }
}
