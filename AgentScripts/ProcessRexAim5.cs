using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

// Rex bidik 5 arah (Assets/rex_bidik_5_arah, BACA_DULU.txt): badan atas pistol/rifle disalin ke Art/Characters/Rex/Pixel/Aim5,
// dan sprite badan bersenjata lama (Rex_Gun*, hasil ProcessRexGunBody) dipotong di garis sabuk sehingga tinggal kaki.
// Badan atas baru dipasang di atas layer kaki itu. Kanvas baru = kanvas lama digeser 4 px ke bawah (kaki baris 82 vs 78),
// jadi garis potong sabuk baris 55 (baru) = baris 51 (lama).
public static class ProcessRexAim5
{
    const string Src = "Assets/rex_bidik_5_arah shotgun/"; // revisi: folder lengkap pistol, rifle, Wasteland Shotgun
    const string Dir = "Assets/_Project/Art/Characters/Rex/Pixel/";
    const string OutDir = Dir + "Aim5/";
    const int CW = 96, CH = 96;
    const int BeltOld = 51;            // baris terbawah badan atas baru, dalam koordinat kanvas lama
    const int Overlap = 2;             // baris kaki yang tetap disimpan di bawah badan atas (menutup sambungan)
    const float RestShoulderY = 1.328125f; // bahu GunIdle (_rex_shoulders.txt)

    static Color32[] Load(string path, out int w, out int h)
    {
        var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); t.LoadImage(File.ReadAllBytes(path)); w = t.width; h = t.height;
        var raw = t.GetPixels32(); Object.DestroyImmediate(t);
        var o = new Color32[raw.Length];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) o[y * w + x] = raw[(h - 1 - y) * w + x];
        return o;
    }

    static void Save(string path, Color32[] topDown, int w, int h)
    {
        var raw = new Color32[w * h];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) raw[(h - 1 - y) * w + x] = topDown[y * w + x];
        var t = new Texture2D(w, h, TextureFormat.RGBA32, false); t.SetPixels32(raw);
        File.WriteAllBytes(path, t.EncodeToPNG()); Object.DestroyImmediate(t);
    }

    static void Import(string p, Vector2 pivot)
    {
        var ti = (TextureImporter)AssetImporter.GetAtPath(p);
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = 32;
        ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.mipmapEnabled = false;
        var s = new TextureImporterSettings(); ti.ReadTextureSettings(s);
        s.spriteMeshType = SpriteMeshType.FullRect;
        s.spriteAlignment = (int)SpriteAlignment.Custom;
        s.spritePivot = pivot;
        ti.SetTextureSettings(s);
        ti.SaveAndReimport();
    }

    public static string Run()
    {
        var log = new StringBuilder();
        Directory.CreateDirectory(OutDir);
        var copied = new List<string>();
        foreach (var w in new[] { "pistol", "rifle", "shotgun" })
            for (int i = 0; i < 5; i++)
            {
                string dst = $"{OutDir}Rex_AimUpper_{char.ToUpper(w[0]) + w.Substring(1)}_{i}.png";
                File.Copy($"{Src}aim_{w}_upper/spr_rex_aim_{w}_upper_{i:00}.png", dst, true);
                copied.Add(dst);
            }

        // Kaki: buang semua piksel di atas sabuk (mengikuti naik-turun badan tiap frame).
        var map = File.ReadAllLines("AgentScripts/_rex_shoulders.txt").Select(l => l.Split(';')).ToArray();
        int cut = 0;
        foreach (var m in map)
        {
            string p = m[0];
            int dy = Mathf.RoundToInt((float.Parse(m[2]) - RestShoulderY) * 32f);
            var px = Load(p, out int w, out int h);
            int keepFrom = BeltOld - dy - (Overlap - 1);
            for (int y = 0; y < Mathf.Min(keepFrom, h); y++) for (int x = 0; x < w; x++) px[y * w + x] = new Color32(0, 0, 0, 0);
            Save(p, px, w, h);
            cut++;
        }
        AssetDatabase.Refresh();
        foreach (var p in copied) Import(p, new Vector2(0.5f, 1f - 83f / CH));
        foreach (var m in map) AssetDatabase.ImportAsset(m[0], ImportAssetOptions.ForceUpdate);
        log.AppendLine($"{copied.Count} sprite badan atas disalin ke {OutDir}, {cut} sprite Rex_Gun* dipotong jadi kaki");
        return log.ToString();
    }
}
