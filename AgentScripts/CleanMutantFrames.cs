using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

// Revisi 29 Nov 2026 (3): frame Mutant punya potongan kecil sisa pemotongan sheet di tepi gambar (terlihat di depan kaki
// saat menyerang). Buang komponen piksel terpisah yang kecil dan menempel di tepi kiri/kanan/bawah gambar. Efek cakaran
// (garis merah terpisah di tengah gambar) tidak menyentuh tepi, jadi tetap ada.
public static class CleanMutantFrames
{
    const string Dir = "Assets/_Project/Art/Enemies/Mutant/Prototype72/";

    public static string Run(bool apply, int maxSize)
    {
        var sb = new StringBuilder();
        foreach (var path in Directory.GetFiles(Dir, "Mutant_*.png").Select(p => p.Replace('\\', '/')).OrderBy(p => p))
        {
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false); tex.LoadImage(File.ReadAllBytes(path));
            int w = tex.width, h = tex.height; var px = tex.GetPixels32();
            var seen = new bool[px.Length];
            var comps = new List<List<int>>();
            for (int i = 0; i < px.Length; i++)
            {
                if (seen[i] || px[i].a < 20) continue;
                var c = new List<int>(); var st = new Stack<int>(); st.Push(i); seen[i] = true;
                while (st.Count > 0)
                {
                    int k = st.Pop(); c.Add(k); int x = k % w, y = k / w;
                    for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++)
                        {
                            int nx = x + dx, ny = y + dy; if (nx < 0 || ny < 0 || nx >= w || ny >= h) continue;
                            int n = ny * w + nx; if (!seen[n] && px[n].a >= 20) { seen[n] = true; st.Push(n); }
                        }
                }
                comps.Add(c);
            }
            int largest = comps.Max(c => c.Count);
            int removed = 0; var info = new List<string>();
            foreach (var c in comps)
            {
                if (c.Count == largest) continue;
                // y = 0 adalah baris bawah (GetPixels32 dari bawah).
                bool edge = c.Any(k => k % w == 0 || k % w == w - 1 || k / w == 0);
                info.Add($"{c.Count}{(edge ? "E" : "")}@{c[0] % w},{c[0] / w}");
                if (edge && c.Count <= maxSize)
                {
                    removed += c.Count;
                    if (apply) foreach (var k in c) px[k] = new Color32(0, 0, 0, 0);
                }
            }
            if (apply && removed > 0)
            {
                tex.SetPixels32(px); tex.Apply();
                File.WriteAllBytes(path, tex.EncodeToPNG());
            }
            Object.DestroyImmediate(tex);
            sb.AppendLine($"{Path.GetFileName(path)}: utama {largest}, lain [{string.Join(" ", info)}] → buang {removed}");
        }
        if (apply) AssetDatabase.Refresh();
        return sb.ToString();
    }
}
