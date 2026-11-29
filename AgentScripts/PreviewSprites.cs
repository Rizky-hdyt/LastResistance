using System.IO;
using System.Text;
using UnityEngine;
// Gabungkan beberapa PNG berdampingan (diperbesar nearest) di latar gelap untuk dilihat.
public static class PreviewSprites
{
    public static string Run(string dst, int scale, string[] files)
    {
        var texs = new Texture2D[files.Length]; int w = 0, h = 0; var sb = new StringBuilder();
        for (int i = 0; i < files.Length; i++) { texs[i] = new Texture2D(2, 2); texs[i].LoadImage(File.ReadAllBytes(files[i])); w += texs[i].width + 4; h = Mathf.Max(h, texs[i].height); sb.Append($"{Path.GetFileName(files[i])} {texs[i].width}x{texs[i].height}; "); }
        var o = new Texture2D(w * scale, h * scale, TextureFormat.RGBA32, false);
        var bg = new Color(0.18f, 0.17f, 0.22f); var px = new Color[o.width * o.height]; for (int i = 0; i < px.Length; i++) px[i] = bg; o.SetPixels(px);
        int ox = 0;
        foreach (var t in texs)
        {
            for (int y = 0; y < t.height * scale; y++) for (int x = 0; x < t.width * scale; x++)
            { var c = t.GetPixel(x / scale, y / scale); if (c.a > 0.05f) o.SetPixel(ox * scale + x, y, Color.Lerp(bg, c, c.a)); }
            ox += t.width + 4;
        }
        o.Apply(); File.WriteAllBytes(dst, o.EncodeToPNG());
        return sb.ToString();
    }
}
