using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

// Font pixel Last Resistance (GDD 7.5: "font pixel yang mudah dibaca"): glyph 5×7 digambar per piksel,
// 2 baris turunan untuk g j p q y, proporsional, 1 piksel jarak. Disimpan sebagai Font kustom untuk UI Text.
// DIGANTIKAN 23 Desember 2026: font sekarang dibuat AgentScripts/BuatHuruf.cs (bentuk huruf di AgentScripts/huruf/huruf.js). Jangan dijalankan lagi.
public static class BuildPixelFont
{
    const string Dir = "Assets/_Project/Art/UI/Fonts/";
    const int Asc = 7, Desc = 2, Rows = Asc + Desc;

    // Setiap glyph: 7 baris di atas garis dasar, opsional 2 baris turunan. '#' = piksel.
    static readonly Dictionary<char, string[]> G = new Dictionary<char, string[]>
    {
        ['A'] = new[] { ".###.", "##.##", "##.##", "#####", "##.##", "##.##", "##.##" },
        ['B'] = new[] { "####.", "##.##", "##.##", "####.", "##.##", "##.##", "####." },
        ['C'] = new[] { ".####", "##...", "##...", "##...", "##...", "##...", ".####" },
        ['D'] = new[] { "####.", "##.##", "##.##", "##.##", "##.##", "##.##", "####." },
        ['E'] = new[] { "#####", "##...", "##...", "####.", "##...", "##...", "#####" },
        ['F'] = new[] { "#####", "##...", "##...", "####.", "##...", "##...", "##..." },
        ['G'] = new[] { ".####", "##...", "##...", "##.##", "##.##", "##.##", ".####" },
        ['H'] = new[] { "##.##", "##.##", "##.##", "#####", "##.##", "##.##", "##.##" },
        ['I'] = new[] { "####", ".##.", ".##.", ".##.", ".##.", ".##.", "####" },
        ['J'] = new[] { "..###", "...##", "...##", "...##", "##.##", "##.##", ".###." },
        ['K'] = new[] { "##.##", "##.#.", "###..", "###..", "##.#.", "##.##", "##.##" },
        ['L'] = new[] { "##...", "##...", "##...", "##...", "##...", "##...", "#####" },
        ['M'] = new[] { "##.##", "#####", "#####", "#.#.#", "#...#", "#...#", "#...#" },
        ['N'] = new[] { "##..#", "###.#", "#####", "#.###", "#..##", "#..##", "#..##" },
        ['O'] = new[] { ".###.", "##.##", "##.##", "##.##", "##.##", "##.##", ".###." },
        ['P'] = new[] { "####.", "##.##", "##.##", "####.", "##...", "##...", "##..." },
        ['Q'] = new[] { ".###.", "##.##", "##.##", "##.##", "##.##", "####.", "..###" },
        ['R'] = new[] { "####.", "##.##", "##.##", "####.", "##.#.", "##.##", "##.##" },
        ['S'] = new[] { ".####", "##...", "##...", ".###.", "...##", "...##", "####." },
        ['T'] = new[] { "#####", "..#..", "..#..", "..#..", "..#..", "..#..", "..#.." },
        ['U'] = new[] { "##.##", "##.##", "##.##", "##.##", "##.##", "##.##", ".###." },
        ['V'] = new[] { "##.##", "##.##", "##.##", "##.##", "##.##", ".###.", "..#.." },
        ['W'] = new[] { "#...#", "#...#", "#...#", "#.#.#", "#####", "#####", "##.##" },
        ['X'] = new[] { "##.##", "##.##", ".###.", "..#..", ".###.", "##.##", "##.##" },
        ['Y'] = new[] { "##.##", "##.##", "##.##", ".###.", "..#..", "..#..", "..#.." },
        ['Z'] = new[] { "#####", "...##", "..##.", ".##..", "##...", "##...", "#####" },
        ['a'] = new[] { ".....", ".....", ".###.", "....#", ".####", "#...#", ".####" },
        ['b'] = new[] { "#....", "#....", "####.", "#...#", "#...#", "#...#", "####." },
        ['c'] = new[] { "....", "....", ".###", "#...", "#...", "#...", ".###" },
        ['d'] = new[] { "....#", "....#", ".####", "#...#", "#...#", "#...#", ".####" },
        ['e'] = new[] { ".....", ".....", ".###.", "#...#", "#####", "#....", ".###." },
        ['f'] = new[] { "..##", ".#..", ".#..", "###.", ".#..", ".#..", ".#.." },
        ['g'] = new[] { ".....", ".....", ".####", "#...#", "#...#", "#...#", ".####", "....#", ".###." },
        ['h'] = new[] { "#....", "#....", "####.", "#...#", "#...#", "#...#", "#...#" },
        ['i'] = new[] { ".#.", "...", "##.", ".#.", ".#.", ".#.", "###" },
        ['j'] = new[] { "..#", "...", ".##", "..#", "..#", "..#", "..#", "#.#", ".#." },
        ['k'] = new[] { "#...", "#...", "#..#", "#.#.", "##..", "#.#.", "#..#" },
        ['l'] = new[] { "##.", ".#.", ".#.", ".#.", ".#.", ".#.", "###" },
        ['m'] = new[] { ".....", ".....", "##.#.", "#.#.#", "#.#.#", "#.#.#", "#.#.#" },
        ['n'] = new[] { ".....", ".....", "####.", "#...#", "#...#", "#...#", "#...#" },
        ['o'] = new[] { ".....", ".....", ".###.", "#...#", "#...#", "#...#", ".###." },
        ['p'] = new[] { ".....", ".....", "####.", "#...#", "#...#", "#...#", "####.", "#....", "#...." },
        ['q'] = new[] { ".....", ".....", ".####", "#...#", "#...#", "#...#", ".####", "....#", "....#" },
        ['r'] = new[] { "....", "....", "#.##", "##..", "#...", "#...", "#..." },
        ['s'] = new[] { ".....", ".....", ".####", "#....", ".###.", "....#", "####." },
        ['t'] = new[] { ".#..", ".#..", "###.", ".#..", ".#..", ".#..", "..##" },
        ['u'] = new[] { ".....", ".....", "#...#", "#...#", "#...#", "#...#", ".####" },
        ['v'] = new[] { ".....", ".....", "#...#", "#...#", "#...#", ".#.#.", "..#.." },
        ['w'] = new[] { ".....", ".....", "#...#", "#...#", "#.#.#", "#.#.#", ".#.#." },
        ['x'] = new[] { ".....", ".....", "#...#", ".#.#.", "..#..", ".#.#.", "#...#" },
        ['y'] = new[] { ".....", ".....", "#...#", "#...#", "#...#", "#...#", ".####", "....#", ".###." },
        ['z'] = new[] { ".....", ".....", "#####", "...#.", "..#..", ".#...", "#####" },
        ['0'] = new[] { ".###.", "##.##", "##.##", "##.##", "##.##", "##.##", ".###." },
        ['1'] = new[] { "..##.", ".###.", "..##.", "..##.", "..##.", "..##.", "#####" },
        ['2'] = new[] { ".###.", "##.##", "...##", "..##.", ".##..", "##...", "#####" },
        ['3'] = new[] { "####.", "...##", "...##", ".###.", "...##", "...##", "####." },
        ['4'] = new[] { "..##.", ".###.", "##.##", "##.##", "#####", "...##", "...##" },
        ['5'] = new[] { "#####", "##...", "####.", "...##", "...##", "##.##", ".###." },
        ['6'] = new[] { ".###.", "##...", "##...", "####.", "##.##", "##.##", ".###." },
        ['7'] = new[] { "#####", "...##", "..##.", "..##.", ".##..", ".##..", ".##.." },
        ['8'] = new[] { ".###.", "##.##", "##.##", ".###.", "##.##", "##.##", ".###." },
        ['9'] = new[] { ".###.", "##.##", "##.##", ".####", "...##", "...##", ".###." },
        ['.'] = new[] { ".", ".", ".", ".", ".", ".", "#" },
        [','] = new[] { ".", ".", ".", ".", ".", ".", "#", "#" },
        [':'] = new[] { ".", ".", "#", ".", ".", ".", "#" },
        [';'] = new[] { ".", ".", "#", ".", ".", ".", "#", "#" },
        ['!'] = new[] { "#", "#", "#", "#", "#", ".", "#" },
        ['?'] = new[] { ".###.", "#...#", "....#", "...#.", "..#..", ".....", "..#.." },
        ['-'] = new[] { "...", "...", "...", "###", "...", "...", "..." },
        ['+'] = new[] { ".....", "..#..", "..#..", "#####", "..#..", "..#..", "....." },
        ['='] = new[] { "....", "....", "####", "....", "####", "....", "...." },
        ['/'] = new[] { "....#", "...#.", "...#.", "..#..", ".#...", ".#...", "#...." },
        ['\\'] = new[] { "#....", ".#...", ".#...", "..#..", "...#.", "...#.", "....#" },
        ['('] = new[] { ".#", "#.", "#.", "#.", "#.", "#.", ".#" },
        [')'] = new[] { "#.", ".#", ".#", ".#", ".#", ".#", "#." },
        ['['] = new[] { "##", "#.", "#.", "#.", "#.", "#.", "##" },
        [']'] = new[] { "##", ".#", ".#", ".#", ".#", ".#", "##" },
        ['\''] = new[] { "#", "#", ".", ".", ".", ".", "." },
        ['"'] = new[] { "#.#", "#.#", "...", "...", "...", "...", "..." },
        ['%'] = new[] { "##...", "##..#", "...#.", "..#..", ".#...", "#..##", "...##" },
        ['&'] = new[] { ".##..", "#..#.", ".##..", ".#...", "#.#.#", "#..#.", ".##.#" },
        ['*'] = new[] { ".....", "#.#.#", ".###.", "#####", ".###.", "#.#.#", "....." },
        ['<'] = new[] { "...#", "..#.", ".#..", "#...", ".#..", "..#.", "...#" },
        ['>'] = new[] { "#...", ".#..", "..#.", "...#", "..#.", ".#..", "#..." },
        ['#'] = new[] { ".#.#.", ".#.#.", "#####", ".#.#.", "#####", ".#.#.", ".#.#." },
        ['@'] = new[] { ".###.", "#...#", "#.###", "#.#.#", "#.###", "#....", ".###." },
        ['_'] = new[] { ".....", ".....", ".....", ".....", ".....", ".....", ".....", "#####" },
        ['|'] = new[] { "#", "#", "#", "#", "#", "#", "#", "#" },
    };

    public static string Run()
    {
        var log = new StringBuilder();
        Directory.CreateDirectory(Dir);
        var chars = G.Keys.OrderBy(c => c).ToList();
        chars.Insert(0, ' ');

        // Atlas: sel 8 × 12 piksel (glyph ≤ 5 × 9 + ruang kosong agar tidak bocor), 16 kolom.
        const int cw = 8, ch = 12, cols = 16;
        int rowsAtlas = Mathf.CeilToInt(chars.Count / (float)cols);
        int W = cols * cw, H = Mathf.NextPowerOfTwo(rowsAtlas * ch);
        var px = new Color32[W * H];
        var infos = new List<CharacterInfo>();
        for (int i = 0; i < chars.Count; i++)
        {
            char c = chars[i];
            string[] g = c == ' ' ? new[] { "...", "...", "...", "...", "...", "...", "..." } : G[c];
            int gw = g[0].Length;
            int cx = (i % cols) * cw + 1, cyTop = H - 1 - (i / cols) * ch - 1; // baris 0 glyph di atas
            for (int r = 0; r < g.Length; r++)
                for (int x = 0; x < gw; x++)
                    if (g[r][x] == '#') px[(cyTop - r) * W + cx + x] = new Color32(255, 255, 255, 255);

            // UV kotak glyph: lebar gw, tinggi Rows (7 atas + 2 turunan).
            float u0 = cx / (float)W, u1 = (cx + gw) / (float)W;
            float vTop = (cyTop + 1) / (float)H, vBottom = (cyTop + 1 - Rows) / (float)H;
            infos.Add(new CharacterInfo
            {
                index = c,
                uvTopLeft = new Vector2(u0, vTop), uvTopRight = new Vector2(u1, vTop),
                uvBottomLeft = new Vector2(u0, vBottom), uvBottomRight = new Vector2(u1, vBottom),
                minX = 0, maxX = gw, minY = -Desc, maxY = Asc,
                advance = c == ' ' ? 3 : gw + 1,
            });
        }

        string texPath = Dir + "LR_Pixel.png";
        var tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
        tex.SetPixels32(px);
        File.WriteAllBytes(texPath, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(texPath);
        var ti = (TextureImporter)AssetImporter.GetAtPath(texPath);
        ti.textureType = TextureImporterType.Default;
        ti.alphaIsTransparency = true;
        ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.mipmapEnabled = false;
        ti.wrapMode = TextureWrapMode.Clamp;
        ti.isReadable = false;
        ti.SaveAndReimport();
        var atlas = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);

        string matPath = Dir + "LR_Pixel.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (mat == null) { mat = new Material(Shader.Find("UI/Default")); AssetDatabase.CreateAsset(mat, matPath); }
        mat.mainTexture = atlas;
        EditorUtility.SetDirty(mat);

        string fontPath = Dir + "LR_Pixel.fontsettings";
        var font = AssetDatabase.LoadAssetAtPath<Font>(fontPath);
        if (font == null) { font = new Font("LR_Pixel"); AssetDatabase.CreateAsset(font, fontPath); }
        font.material = mat;
        font.characterInfo = infos.ToArray();
        var so = new SerializedObject(font);
        void SetF(string prop, float v) { var p = so.FindProperty(prop); if (p != null) { if (p.propertyType == SerializedPropertyType.Integer) p.intValue = (int)v; else p.floatValue = v; } else log.AppendLine("(tidak ada properti " + prop + ")"); }
        SetF("m_LineSpacing", Rows + 2);
        SetF("m_FontSize", Rows);
        SetF("m_Ascent", Asc);
        SetF("m_Descent", -Desc);
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(font);
        AssetDatabase.SaveAssets();
        log.AppendLine($"Font pixel: {chars.Count} karakter, atlas {W}×{H}, tinggi 7 + 2 turunan, jarak baris {Rows + 2} px");
        return log.ToString();
    }
}
