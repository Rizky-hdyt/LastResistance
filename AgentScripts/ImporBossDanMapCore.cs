using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

// Mengimpor dan mengiris (slice) seluruh sprite sheet boss revisi (tinggi badan 84-85 px, terkunci ke 51 warna Assets/02_palet_master.png)
// untuk Level 1 (SatpamMutan), Level 2 (SangJagal), Level 3 (Subject07), dan Boss Final (TheCommander),
// serta seluruh layer map The CORE Facility (koridor 2880x540 + ruang boss 960x540).
// Jalankan lewat Unity CLI saat Editor ready: unity command execute ImporBossDanMapCore.Run
public static class ImporBossDanMapCore
{
    const float Ppu = 32f;
    const string BossRoot = "Assets/_Project/Art/Bosses/";
    const string CoreMapRoot = "Assets/_Project/Art/Environment/Maps/Core/";

    public static string Run()
    {
        var log = new StringBuilder();
        AssetDatabase.Refresh();

        // 1. Boss 1 (SatpamMutan), Boss 3 (Subject07), Boss Final (TheCommander): format <nama>_<W>x<H>_<N>frame.png
        foreach (string folder in new[] { "SatpamMutan", "Subject07", "TheCommander" })
        {
            string dir = BossRoot + folder;
            if (!Directory.Exists(dir)) continue;
            foreach (string raw in Directory.GetFiles(dir, "*.png"))
            {
                string p = raw.Replace('\\', '/');
                var m = Regex.Match(Path.GetFileName(p), @"_(\d+)x(\d+)_(\d+)frame\.png$");
                if (!m.Success) continue;
                int fw = int.Parse(m.Groups[1].Value);
                int fh = int.Parse(m.Groups[2].Value);
                int n = int.Parse(m.Groups[3].Value);
                ImportSheet(p, n, fw, fh, new Vector2(0.5f, 0f));
                log.AppendLine($"Boss {folder}: {Path.GetFileName(p)} ({n} frame {fw}x{fh}, pivot Bottom)");
            }
        }

        // 2. Boss 2 (SangJagal): format <anim>_<N>frame_<fps>fps.png
        string jagalDir = BossRoot + "SangJagal";
        if (Directory.Exists(jagalDir))
        {
            foreach (string raw in Directory.GetFiles(jagalDir, "*.png"))
            {
                string p = raw.Replace('\\', '/');
                var m = Regex.Match(Path.GetFileName(p), @"_(\d+)frame_\d+fps\.png$");
                if (!m.Success) continue;
                int n = int.Parse(m.Groups[1].Value);
                var sz = PngSize(p);
                int fw = sz.x / n;
                ImportSheet(p, n, fw, sz.y, new Vector2(0.5f, 0f));
                log.AppendLine($"Boss SangJagal: {Path.GetFileName(p)} ({n} frame {fw}x{sz.y}, pivot Bottom)");
            }
        }

        // 3. Map Final The CORE Facility (koridor + ruang boss): Single sprite, PPU 32, pivot TopLeft
        foreach (string sub in new[] { "", "Boss/" })
        {
            string dir = CoreMapRoot + sub;
            if (!Directory.Exists(dir)) continue;
            foreach (string raw in Directory.GetFiles(dir, "*.png"))
            {
                string p = raw.Replace('\\', '/');
                ImportMapLayer(p);
                log.AppendLine($"Map Core/{sub}: {Path.GetFileName(p)} (Single, TopLeft, PPU 32)");
            }
        }

        AssetDatabase.SaveAssets();
        return log.ToString();
    }

    static TextureImporter ConfigureBase(string path)
    {
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        ti.textureType = TextureImporterType.Sprite;
        ti.spritePixelsPerUnit = Ppu;
        ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        ti.maxTextureSize = 8192;
        ti.wrapMode = TextureWrapMode.Clamp;
        return ti;
    }

    static void ImportSheet(string path, int frames, int fw, int fh, Vector2 pivot)
    {
        var ti = ConfigureBase(path);
        ti.spriteImportMode = SpriteImportMode.Multiple;
        string prefix = Path.GetFileNameWithoutExtension(path);
#pragma warning disable 618
        ti.spritesheet = Enumerable.Range(0, frames).Select(i => new SpriteMetaData
        {
            name = $"{prefix}_{i}",
            rect = new Rect(i * fw, 0, fw, fh),
            alignment = (int)SpriteAlignment.Custom,
            pivot = pivot
        }).ToArray();
#pragma warning restore 618
        ti.SaveAndReimport();
    }

    static void ImportMapLayer(string path)
    {
        var ti = ConfigureBase(path);
        ti.spriteImportMode = SpriteImportMode.Single;
        var st = new TextureImporterSettings();
        ti.ReadTextureSettings(st);
        st.spriteAlignment = (int)SpriteAlignment.TopLeft;
        st.spritePivot = new Vector2(0f, 1f);
        st.spriteMeshType = SpriteMeshType.FullRect;
        ti.SetTextureSettings(st);
        ti.SaveAndReimport();
    }

    static Vector2Int PngSize(string path)
    {
        byte[] b = File.ReadAllBytes(path);
        return new Vector2Int(
            (b[16] << 24) | (b[17] << 16) | (b[18] << 8) | b[19],
            (b[20] << 24) | (b[21] << 16) | (b[22] << 8) | b[23]);
    }
}
