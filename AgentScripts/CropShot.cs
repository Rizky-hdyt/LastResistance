using System.IO;
using UnityEngine;
// Potong bagian screenshot lalu perbesar (nearest) untuk melihat detail piksel.
public static class CropShot
{
    public static string Run(string src, string dst, int x, int y, int w, int h, int scale)
    {
        var t = new Texture2D(2, 2); t.LoadImage(File.ReadAllBytes(src));
        var o = new Texture2D(w * scale, h * scale, TextureFormat.RGBA32, false);
        for (int j = 0; j < h * scale; j++) for (int i = 0; i < w * scale; i++)
            o.SetPixel(i, j, t.GetPixel(x + i / scale, t.height - y - h + j / scale));
        o.Apply(); File.WriteAllBytes(dst, o.EncodeToPNG());
        return dst;
    }
}
