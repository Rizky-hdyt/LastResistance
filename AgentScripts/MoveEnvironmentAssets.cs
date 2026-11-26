using System.Collections.Generic;
using System.Text;
using UnityEditor;

// Memindahkan aset "Lingkungan dan objek Ruined City" lewat AssetDatabase (file .meta ikut pindah),
// lalu mengatur Filter Point + Compression None (opsi 2a: file asli menjadi acuan).
public static class MoveEnvironmentAssets
{
    const string Src = "Assets/Lingkungan dan objek Ruined City/";
    const string Art = "Assets/_Project/Art/";

    static readonly (string file, string to)[] Moves =
    {
        ("Tata Letak Medan Kota Reruntuhan.png", "Environment/RuinedCity"),
        ("Pixel Art Post-Apocalyptic Sunset Layers.png", "Environment/RuinedCity"),
        ("Pixel-Art Ruined City Prop Lineup.png", "Environment/RuinedCity"),
        ("Lit and Unlit Industrial Streetlamps.png", "Environment/RuinedCity"),
        ("Industrial Spike Trap Tile.png", "Objects"),
        ("Pixel Art Military Loot Chests.png", "Objects"),
        ("Pixel Art Hazard Gear Cases.png", "Objects"),
        ("Industrial Beacon Lamp Sprite Variants.png", "Objects"),
    };

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        int slash = path.LastIndexOf('/');
        EnsureFolder(path.Substring(0, slash));
        AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1));
    }

    public static string Run()
    {
        var log = new StringBuilder();
        var moved = new List<string>();
        foreach (var (file, to) in Moves)
        {
            EnsureFolder(Art + to);
            string dst = Art + to + "/" + file;
            string err = AssetDatabase.MoveAsset(Src + file, dst);
            if (string.IsNullOrEmpty(err)) { moved.Add(dst); log.AppendLine("PINDAH  " + dst); }
            else log.AppendLine("GAGAL   " + file + " : " + err);
        }
        foreach (var p in moved)
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(p);
            ti.filterMode = UnityEngine.FilterMode.Point;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.SaveAndReimport();
            log.AppendLine($"  import: filter={ti.filterMode} comp={ti.textureCompression}");
        }
        return log.ToString();
    }
}
