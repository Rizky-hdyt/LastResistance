using System.IO;
using System.Text;
using UnityEngine;

// Pratinjau calon gambar kecil kartu map (potongan layer map, 128 x 72): ditulis ke _TinjauMap/thumb_pratinjau.png (diperbesar 2x).
public static class PratinjauThumbnail
{
    const string M = "Assets/_Project/Art/Environment/Maps/";

    public static string Run()
    {
        var cands = new (string map, int x, int y)[]
        {
            ("kota", 0, 120), ("kota", 500, 120), ("kota", 1100, 100), ("kota", 1700, 100), ("kota", 2400, 120), ("kota", 3000, 100),
            ("pabrik", 0, 220), ("pabrik", 300, 200), ("pabrik", 700, 200), ("pabrik", 1100, 200), ("pabrik", 1500, 200), ("pabrik", 1780, 200),
            ("lab", 0, 300), ("lab", 600, 300), ("lab", 1200, 300), ("lab", 1800, 300), ("lab", 2400, 300), ("labboss", 100, 250),
        };
        const int W = 128, H = 72, cols = 6;
        var sheet = new Texture2D(cols * (W + 4), (cands.Length / cols) * (H + 4), TextureFormat.RGBA32, false);
        sheet.SetPixels32(new Color32[sheet.width * sheet.height]);
        for (int i = 0; i < cands.Length; i++)
        {
            var t = Compose(cands[i].map, cands[i].x, cands[i].y);
            int cx = (i % cols) * (W + 4), cy = sheet.height - (i / cols + 1) * (H + 4);
            sheet.SetPixels(cx, cy, W, H, t.GetPixels());
        }
        var big = new Texture2D(sheet.width * 2, sheet.height * 2, TextureFormat.RGBA32, false);
        for (int y = 0; y < big.height; y++) for (int x = 0; x < big.width; x++) big.SetPixel(x, y, sheet.GetPixel(x / 2, y / 2));
        File.WriteAllBytes("_TinjauMap/thumb_pratinjau.png", big.EncodeToPNG());
        return "ditulis";
    }

    static Texture2D Load(string p) { var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); t.LoadImage(File.ReadAllBytes(p)); return t; }

    /// <summary>Potongan 128 x 72 dari titik kiri-atas (x, y) gambar map. Kota/Lab dilukis 2x, jadi diambil 256 x 144 lalu
    /// dikecilkan tepat 2x; Pabrik dilukis 1x, jadi dipotong langsung.</summary>
    internal static Texture2D Compose(string map, int x0, int y0)
    {
        string[] layers; int scale; string[] tile;
        switch (map)
        {
            case "kota": layers = new[] { "Kota/0_langit_960x540_diam", "Kota/1_kota_jauh_1920x540_tileable", "Kota/2_kota_tengah_1920x540_tileable", "Kota/3_level_main_3840x540", "Kota/4_depan_3840x540" }; scale = 2; break;
            case "pabrik": layers = new[] { "Pabrik/layer_0_langit", "Pabrik/layer_1_dinding", "Pabrik/layer_2_mesin", "Pabrik/layer_3_cahaya", "Pabrik/layer_4_platform", "Pabrik/layer_5_depan" }; scale = 1; break;
            case "lab": layers = new[] { "Lab/layer0_dinding_belakang", "Lab/layer1_peralatan_lab", "Lab/layer2_platform_gameplay", "Lab/layer3_foreground" }; scale = 2; break;
            default: layers = new[] { "Lab/Boss/layer0_dinding", "Lab/Boss/layer1_peralatan_eksperimen", "Lab/Boss/layer2_platform_gameplay", "Lab/Boss/layer3_foreground" }; scale = 2; break;
        }
        const int W = 128, H = 72;
        var outPx = new Color[W * H];
        foreach (var l in layers)
        {
            var t = Load(M + l + ".png");
            for (int j = 0; j < H; j++)
                for (int i = 0; i < W; i++)
                {
                    int sx = (x0 + i * scale) % t.width, sy = t.height - 1 - (y0 + j * scale);
                    if (sy < 0 || sy >= t.height) continue;
                    var c = t.GetPixel(sx, sy);
                    var o = outPx[(H - 1 - j) * W + i];
                    outPx[(H - 1 - j) * W + i] = new Color(Mathf.Lerp(o.r, c.r, c.a), Mathf.Lerp(o.g, c.g, c.a), Mathf.Lerp(o.b, c.b, c.a), Mathf.Max(o.a, c.a));
                }
            Object.DestroyImmediate(t);
        }
        var r = new Texture2D(W, H, TextureFormat.RGBA32, false);
        for (int k = 0; k < outPx.Length; k++) outPx[k].a = 1f;
        r.SetPixels(outPx);
        return r;
    }
}
