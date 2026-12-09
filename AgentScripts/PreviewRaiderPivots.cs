using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
// Lembar pratinjau: frame pertama tiap state Rex disejajarkan di pivot kaki (garis merah), untuk mengecek pivot per sheet.
public static class PreviewRaiderPivots
{
    public static string Run()
    {
        string[] sheets = { "Idle", "Run", "Walk", "Jump", "Attack_1", "Attack_2", "Hurt", "Dead", "Shot", "Recharge" };
        int cell = 96, scale = 3;
        var outTex = new Texture2D(cell * sheets.Length * scale, cell * scale, TextureFormat.RGBA32, false);
        var clear = Enumerable.Repeat(new Color(0.15f, 0.15f, 0.2f, 1f), outTex.width * outTex.height).ToArray();
        outTex.SetPixels(clear);
        for (int s = 0; s < sheets.Length; s++)
        {
            string path = $"Assets/_Project/Art/Characters/Raider/Raider_1/{sheets[s]}.png";
            var sprites = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().OrderBy(x => int.Parse(x.name.Split('_').Last())).ToArray();
            var src = new Texture2D(2, 2); src.LoadImage(File.ReadAllBytes(path));
            foreach (int fi in new[] { 0, sprites.Length / 2 })
            {
                var sp = sprites[fi];
                int px = (int)sp.pivot.x, ox = (int)sp.rect.x;
                for (int y = 0; y < 96; y++)
                    for (int x = -48; x < 48; x++)
                    {
                        int sx = ox + px + x; if (sx < ox || sx >= ox + 128) continue;
                        var c = src.GetPixel(sx, y); if (c.a < 0.5f) continue;
                        if (fi != 0) c = Color.Lerp(c, Color.cyan, 0.5f) * new Color(1, 1, 1, 0.6f);
                        for (int a = 0; a < scale; a++) for (int b = 0; b < scale; b++)
                            outTex.SetPixel((s * cell + 48 + x) * scale + a, y * scale + b, c);
                    }
            }
            for (int y = 0; y < cell * scale; y++) outTex.SetPixel((s * cell + 48) * scale, y, Color.red);
        }
        File.WriteAllBytes("Screenshots/raider1_pivots.png", outTex.EncodeToPNG());
        return "Screenshots/raider1_pivots.png: " + string.Join(", ", sheets);
    }
}
