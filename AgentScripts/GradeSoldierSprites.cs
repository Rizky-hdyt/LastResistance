using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

// Revisi 29 Nov 2026 (3): badan Soldier terlalu gelap (hampir semua piksel bernilai < 64). Warna non-merah dicerahkan
// (lift + gain) dengan sedikit rona biru baja agar armor terlihat hidup; garis luar paling gelap dan bagian merah
// (visor, lampu armor) tidak diubah. Selalu dihitung dari salinan asli di AgentScripts/_soldier_raw (di luar Assets),
// jadi aman dijalankan ulang. Setelah ini jalankan BuildSoldierGlow lalu BuildSoldierLight.
public static class GradeSoldierSprites
{
    const string Dir = "Assets/_Project/Art/Enemies/Soldier/Prototype64/";
    const string Raw = "AgentScripts/_soldier_raw/";

    static bool IsRed(Color32 p) => p.a >= 128 && p.r > 70 && p.r > p.g * 1.5f && p.r > p.b * 1.4f;

    public static string Run(float gain, float lift, float sat)
    {
        Directory.CreateDirectory(Raw);
        int files = 0;
        foreach (var path in Directory.GetFiles(Dir, "Soldier_*.png").Select(p => p.Replace('\\', '/')))
        {
            string raw = Raw + Path.GetFileName(path);
            if (!File.Exists(raw)) File.Copy(path, raw);
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false); tex.LoadImage(File.ReadAllBytes(raw));
            var px = tex.GetPixels32();
            int w = tex.width, h = tex.height;
            var src = (Color32[])px.Clone();
            bool Outline(int k) { int x = k % w, y = k / w; for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) { int nx = x + dx, ny = y + dy; if (nx < 0 || ny < 0 || nx >= w || ny >= h || src[ny * w + nx].a < 128) return true; } return false; }
            for (int i = 0; i < px.Length; i++)
            {
                var p = px[i];
                if (p.a == 0 || IsRed(p)) continue;
                int mx = Mathf.Max(p.r, Mathf.Max(p.g, p.b));
                if (mx < 12 || Outline(i)) continue; // garis luar (tepi siluet dan piksel hitam) tetap gelap
                Color c = p;
                Color.RGBToHSV(c, out float hh, out float s, out float v);
                v = Mathf.Clamp01(lift + v * gain);
                s = Mathf.Clamp01(s * sat);
                var o = Color.HSVToRGB(hh, s, v);
                o = Color.Lerp(o, new Color(o.r * 0.94f, o.g * 0.98f, Mathf.Min(1f, o.b * 1.1f)), 0.6f); // rona biru baja
                px[i] = new Color32((byte)(o.r * 255f), (byte)(o.g * 255f), (byte)(o.b * 255f), p.a);
            }
            tex.SetPixels32(px); tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            files++;
        }
        AssetDatabase.Refresh();
        return $"{files} sprite Soldier dicerahkan (gain {gain}, lift {lift}, saturasi ×{sat})";
    }
}
