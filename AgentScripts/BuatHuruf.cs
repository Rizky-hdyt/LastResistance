using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

// Font pixel Last Resistance (GDD 7.5, revisi 23 Desember 2026): membuat 3 font dari AgentScripts/huruf/huruf.json
// (gambarnya di huruf.js; jalankan node AgentScripts/huruf/huruf.js dulu setelah mengubah bentuk huruf).
//   LR_Pixel = tebal 7 px (label, tombol, angka) — aset lama diperbarui di tempat, GUID tetap
//   LR_Tipis = tipis 7 px (keterangan), LR_Judul = 15 px (judul layar)
// Huruf kecil memakai gambar huruf besar. Menggantikan BuildPixelFont.cs. Bisa dijalankan ulang.
public static class BuatHuruf
{
    const string Dir = "Assets/_Project/Art/UI/Fonts/";

    public static string Run()
    {
        var log = new StringBuilder();
        foreach (var f in JObject.Parse(File.ReadAllText("AgentScripts/huruf/huruf.json"))["jenis"])
        {
            string nama = (string)f["nama"];
            Buat(nama == "tebal" ? "LR_Pixel" : nama == "tipis" ? "LR_Tipis" : "LR_Judul", f, log);
        }
        AssetDatabase.SaveAssets();
        return log.ToString();
    }

    static void Buat(string nama, JToken f, StringBuilder log)
    {
        int naik = (int)f["tinggi"], turun = (int)f["turun"], jarak = (int)f["jarak"], spasi = (int)f["spasi"], baris = (int)f["baris"], rows = naik + turun;
        float[] terang = f["terang"].Select(t => (float)t).ToArray();
        var glyph = f["huruf"].ToDictionary(h => ((string)h["k"])[0], h => h["r"].Select(r => (string)r).ToArray());
        var chars = glyph.Keys.OrderBy(c => c).ToList(); chars.Insert(0, ' ');

        // Atlas: 1 piksel kosong di sekeliling setiap huruf agar tidak bocor ke tetangganya.
        int cw = glyph.Values.Max(g => g[0].Length) + 2, ch = rows + 2, cols = 16;
        int W = Mathf.NextPowerOfTwo(cols * cw), H = Mathf.NextPowerOfTwo(Mathf.CeilToInt(chars.Count / (float)cols) * ch);
        var px = Enumerable.Repeat(new Color32(255, 255, 255, 0), W * H).ToArray();
        var infos = new List<CharacterInfo>();
        for (int i = 0; i < chars.Count; i++)
        {
            char c = chars[i]; string[] g = c == ' ' ? new[] { "..." } : glyph[c];
            int gw = g[0].Length, x0 = (i % cols) * cw + 1, top = H - 1 - (i / cols) * ch - 1;
            for (int r = 0; r < g.Length; r++) for (int x = 0; x < gw; x++)
                    if (g[r][x] == '#') { byte v = (byte)(255 * (terang.Length > r ? terang[r] : 1f)); px[(top - r) * W + x0 + x] = new Color32(v, v, v, 255); }
            float u0 = x0 / (float)W, u1 = (x0 + gw) / (float)W, vT = (top + 1) / (float)H, vB = (top + 1 - rows) / (float)H;
            var info = new CharacterInfo
            {
                index = c, uvTopLeft = new Vector2(u0, vT), uvTopRight = new Vector2(u1, vT), uvBottomLeft = new Vector2(u0, vB), uvBottomRight = new Vector2(u1, vB),
                minX = 0, maxX = gw, minY = -turun, maxY = naik, advance = c == ' ' ? spasi : gw + jarak,
            };
            infos.Add(info);
            if (c >= 'A' && c <= 'Z') { info.index = char.ToLowerInvariant(c); infos.Add(info); }
            if (c == '-') foreach (char k in new[] { '\u2013', '\u2014' }) { info.index = k; infos.Add(info); }
            if (c == 'X') { info.index = '\u00D7'; infos.Add(info); }
        }

        string pTex = Dir + nama + ".png", pMat = Dir + nama + ".mat", pFont = Dir + nama + ".fontsettings";
        var tex = new Texture2D(W, H, TextureFormat.RGBA32, false); tex.SetPixels32(px); File.WriteAllBytes(pTex, tex.EncodeToPNG()); Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(pTex);
        var ti = (TextureImporter)AssetImporter.GetAtPath(pTex);
        ti.textureType = TextureImporterType.Default; ti.alphaIsTransparency = false; ti.filterMode = FilterMode.Point; ti.npotScale = TextureImporterNPOTScale.None;
        ti.textureCompression = TextureImporterCompression.Uncompressed; ti.mipmapEnabled = false; ti.wrapMode = TextureWrapMode.Clamp; ti.isReadable = false;
        ti.SaveAndReimport();

        var mat = AssetDatabase.LoadAssetAtPath<Material>(pMat);
        if (mat == null) { mat = new Material(Shader.Find("UI/Default")); AssetDatabase.CreateAsset(mat, pMat); }
        mat.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(pTex); EditorUtility.SetDirty(mat);
        var font = AssetDatabase.LoadAssetAtPath<Font>(pFont);
        if (font == null) { font = new Font(nama); AssetDatabase.CreateAsset(font, pFont); }
        font.material = mat; font.characterInfo = infos.ToArray();
        var so = new SerializedObject(font);
        void Isi(string p, float v) { var q = so.FindProperty(p); if (q == null) { log.AppendLine("  tidak ada " + p); return; } if (q.propertyType == SerializedPropertyType.Integer) q.intValue = (int)v; else q.floatValue = v; }
        Isi("m_LineSpacing", baris); Isi("m_FontSize", rows); Isi("m_Ascent", naik); Isi("m_Descent", -turun);
        so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(font);
        log.AppendLine($"{nama}: {infos.Count} karakter, atlas {W}x{H}, ukuran {font.fontSize}, baris {baris}");
    }
}
