using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

// Sprite Rex baru (pixel art asli, tinggi badan ±60 px, kanvas 64–96 px): atur impor dan pivot di kaki,
// lalu buat sprite lengan + pistol dari frame bidik (Rex_Aim_2) dengan membuang badan, kepala, dan kaki.
// Lengan ini diputar di bahu mengikuti kursor (Art & Audio Guide 2.1, opsi lengan terpisah).
public static class ProcessRexPixel
{
    const string Dir = "Assets/_Project/Art/Characters/Rex/Pixel/";

    // Titik bahu dan batas lengan pada Rex_Aim_2 (koordinat piksel, y dari atas). Diukur dari frame bidik datar.
    static readonly Vector2 Shoulder = new Vector2(47.5f, 36.5f);
    static bool IsArm(int x, int y) =>
        (x >= 45 && x <= 49 && y >= 32 && y <= 38) ||      // lengan baju di bahu
        (x >= 47 && x <= 50 && y >= 38 && y <= 44) ||      // pangkal lengan atas
        (x >= 51 && x <= 57 && y >= 38 && y <= 45) ||      // lengan bawah
        (x >= 58 && y >= 37 && y <= 47);                   // tangan bersarung dan pistol

    class Img { public int w, h; public Color32[] px; public bool Solid(int x, int y) => px[y * w + x].a >= 128; }

    static Img Load(string path)
    {
        var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        tex.LoadImage(File.ReadAllBytes(path));
        var raw = tex.GetPixels32();
        var img = new Img { w = tex.width, h = tex.height, px = new Color32[raw.Length] };
        for (int y = 0; y < img.h; y++) for (int x = 0; x < img.w; x++) img.px[y * img.w + x] = raw[(img.h - 1 - y) * img.w + x];
        Object.DestroyImmediate(tex);
        return img;
    }

    static void Save(string path, int w, int h, Color32[] topDown)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        var raw = new Color32[w * h];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) raw[(h - 1 - y) * w + x] = topDown[y * w + x];
        tex.SetPixels32(raw);
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }

    static void Import(string path, Vector2 pivot)
    {
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = 32;
        ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        var s = new TextureImporterSettings();
        ti.ReadTextureSettings(s);
        s.spriteMeshType = SpriteMeshType.FullRect;
        s.spriteAlignment = (int)SpriteAlignment.Custom;
        s.spritePivot = pivot;
        ti.SetTextureSettings(s);
        ti.SaveAndReimport();
    }

    public static string Run()
    {
        var log = new StringBuilder();
        AssetDatabase.Refresh();
        var groups = Directory.GetFiles(Dir, "Rex_*.png")
            .Select(p => p.Replace('\\', '/'))
            .Where(p => !p.Contains("Rex_Arm_"))
            .GroupBy(p => Path.GetFileNameWithoutExtension(p).Split('_')[1]);

        var pivotPx = new Dictionary<string, Vector2>();
        foreach (var g in groups)
        {
            var frames = g.Select(p => (p, img: Load(p))).ToList();
            int w = frames[0].img.w, h = frames[0].img.h;
            // Kaki: baris terbawah yang berisi piksel di semua frame (garis tanah animasi).
            int bottom = 0, top = h;
            foreach (var (_, img) in frames)
                for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
                        if (img.Solid(x, y)) { bottom = Mathf.Max(bottom, y + 1); top = Mathf.Min(top, y); }
            // Tengah badan: median x piksel di pita badan (baris 10–28 dari puncak kepala), dirata-rata antar-frame.
            var xs = new List<float>();
            foreach (var (_, img) in frames)
            {
                int ft = Enumerable.Range(0, h).First(y => Enumerable.Range(0, w).Any(x => img.Solid(x, y)));
                var row = new List<int>();
                for (int y = ft + 10; y <= Mathf.Min(h - 1, ft + 28); y++) for (int x = 0; x < w; x++) if (img.Solid(x, y)) row.Add(x);
                row.Sort();
                if (row.Count > 0) xs.Add(row[row.Count / 2] + 0.5f);
            }
            float cx = g.Key == "Death" ? xs[0] : xs.Average();
            cx = Mathf.Round(cx); // pivot di batas piksel agar tidak goyang setengah piksel
            pivotPx[g.Key] = new Vector2(cx, bottom);
            if (g.Key == "Jump")
            {
                // GIF "lompat di tempat" ikut menaikkan badan di kanvas, padahal fisika sudah menaikkan Rex.
                // Tiap frame disejajarkan lewat puncak kepala agar badan tetap di collider.
                int TopOf(Img img) => Enumerable.Range(0, h).First(y => Enumerable.Range(0, w).Any(x => img.Solid(x, y)));
                int BottomOf(Img img) => Enumerable.Range(0, h).Last(y => Enumerable.Range(0, w).Any(x => img.Solid(x, y))) + 1;
                int stand = BottomOf(frames[0].img) - TopOf(frames[0].img);
                foreach (var (p, img) in frames) Import(p, new Vector2(cx / w, 1f - (TopOf(img) + stand) / (float)h));
            }
            else foreach (var (p, _) in frames) Import(p, new Vector2(cx / w, 1f - bottom / (float)h));
            log.AppendLine($"{g.Key}: {frames.Count} frame {w}x{h}, pivot ({cx}, {bottom}) px, tinggi badan {bottom - top} px");
        }

        // Lengan + pistol dari frame bidik datar.
        var aim = Load(Dir + "Rex_Aim_2.png");
        int minX = int.MaxValue, minY = int.MaxValue, maxX = -1, maxY = -1;
        for (int y = 0; y < aim.h; y++) for (int x = 0; x < aim.w; x++)
                if (aim.Solid(x, y) && IsArm(x, y)) { minX = Mathf.Min(minX, x); minY = Mathf.Min(minY, y); maxX = Mathf.Max(maxX, x); maxY = Mathf.Max(maxY, y); }
        int aw = maxX - minX + 1, ah = maxY - minY + 1;
        var arm = new Color32[aw * ah];
        for (int y = minY; y <= maxY; y++) for (int x = minX; x <= maxX; x++)
                arm[(y - minY) * aw + (x - minX)] = aim.Solid(x, y) && IsArm(x, y) ? aim.px[y * aim.w + x] : new Color32(0, 0, 0, 0);
        string armPath = Dir + "Rex_Arm_Pistol.png";
        Save(armPath, aw, ah, arm);
        AssetDatabase.ImportAsset(armPath);
        Import(armPath, new Vector2((Shoulder.x - minX) / aw, 1f - (Shoulder.y - minY) / ah));

        // Ujung laras: piksel paling kanan lengan.
        int tipY = Enumerable.Range(minY, ah).Where(y => aim.Solid(maxX, y) && IsArm(maxX, y)).Average(y => y) is double d ? (int)d : minY;
        var body = pivotPx["Aim"];
        Vector2 shoulderFromFeet = new Vector2(Shoulder.x - body.x, body.y - Shoulder.y) / 32f;
        Vector2 muzzleFromShoulder = new Vector2(maxX + 1 - Shoulder.x, Shoulder.y - (tipY + 0.5f)) / 32f;
        log.AppendLine($"Lengan: {aw}x{ah} px, bahu dari kaki ({shoulderFromFeet.x:0.###}, {shoulderFromFeet.y:0.###}) unit, ujung laras dari bahu ({muzzleFromShoulder.x:0.###}, {muzzleFromShoulder.y:0.###}) unit");
        EditorPrefs.SetString("LR.RexArm", $"{shoulderFromFeet.x};{shoulderFromFeet.y};{muzzleFromShoulder.x};{muzzleFromShoulder.y}");
        return log.ToString();
    }
}
