using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

// Hanya membaca file PNG (17 Desember 2026): per sheet boss, tinggi badan, jarak kaki ke dasar frame, dan frame yang
// menyentuh tepi (terpotong). unity command script run --file AgentScripts/UkurFrameBoss.cs --entry UkurFrameBoss.Run
public static class UkurFrameBoss
{
    public static string Run()
    {
        var log = new StringBuilder();
        foreach (var dir in new[] { "SatpamMutan", "SangJagal", "Subject07", "TheCommander" })
        {
            log.AppendLine("== " + dir);
            foreach (var f in Directory.GetFiles("Assets/_Project/Art/Bosses/" + dir, "*.png").OrderBy(x => x))
            {
                string name = Path.GetFileName(f);
                var m1 = Regex.Match(name, @"_(\d+)x(\d+)_(\d+)frame");
                var m2 = Regex.Match(name, @"_(\d+)frame_\d+fps");
                var tex = new Texture2D(2, 2);
                tex.LoadImage(File.ReadAllBytes(f));
                int n = m1.Success ? int.Parse(m1.Groups[3].Value) : int.Parse(m2.Groups[1].Value);
                int fw = tex.width / n, fh = tex.height;
                var px = tex.GetPixels32();
                var sb = new StringBuilder();
                for (int i = 0; i < n; i++)
                {
                    int minX = int.MaxValue, maxX = -1, minY = int.MaxValue, maxY = -1;
                    for (int y = 0; y < fh; y++)
                        for (int x = i * fw; x < (i + 1) * fw; x++)
                            if (px[y * tex.width + x].a > 127)
                            {
                                minX = Mathf.Min(minX, x - i * fw); maxX = Mathf.Max(maxX, x - i * fw);
                                minY = Mathf.Min(minY, y); maxY = Mathf.Max(maxY, y);
                            }
                    bool edge = minX == 0 || maxX == fw - 1 || maxY == fh - 1;
                    sb.Append($" [{i}] h{maxY - minY + 1} kaki{minY} x{minX}-{maxX}{(edge ? " TEPI" : "")}");
                }
                log.AppendLine($"  {name} ({tex.width}x{tex.height}){sb}");
                Object.DestroyImmediate(tex);
            }
        }
        return log.ToString();
    }
}
