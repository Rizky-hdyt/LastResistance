using System.Text;
using UnityEditor;

public static class CheckImport
{
    // Memastikan Filter Point dan Compression None, termasuk override per-platform yang aktif.
    public static string Run(bool fix)
    {
        var sb = new StringBuilder();
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/_Project/Art" }))
        {
            string p = AssetDatabase.GUIDToAssetPath(guid);
            var ti = (TextureImporter)AssetImporter.GetAtPath(p);
            bool changed = false;
            var overrides = new StringBuilder();
            foreach (var plat in new[] { "Standalone", "Android", "iPhone", "WebGL" })
            {
                var s = ti.GetPlatformTextureSettings(plat);
                if (!s.overridden) continue;
                overrides.Append($" {plat}:{s.textureCompression}/{s.format}");
                if (fix && (s.textureCompression != TextureImporterCompression.Uncompressed || s.format != TextureImporterFormat.Automatic))
                {
                    s.textureCompression = TextureImporterCompression.Uncompressed;
                    s.format = TextureImporterFormat.Automatic;
                    ti.SetPlatformTextureSettings(s);
                    changed = true;
                }
            }
            if (changed) ti.SaveAndReimport();
            sb.AppendLine($"{System.IO.Path.GetFileName(p),-62} filter={ti.filterMode} comp={ti.textureCompression} ppu={ti.spritePixelsPerUnit} override:{(overrides.Length == 0 ? " -" : overrides.ToString())}{(changed ? " (diperbaiki)" : "")}");
        }
        return sb.ToString();
    }
}
