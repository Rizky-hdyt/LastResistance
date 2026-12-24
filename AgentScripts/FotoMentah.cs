using System.IO;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
// Potongan layar asli tanpa diperkecil. Argumen: file tujuan | x | y | lebar | tinggi (piksel layar dari kiri atas)
public static class FotoMentah
{
    public static async Task<string> Run(string file, string x, string y, string w, string h)
    {
        string tmp = file + ".tmp.png"; if (File.Exists(tmp)) File.Delete(tmp);
        ScreenCapture.CaptureScreenshot(tmp);
        float end = Time.realtimeSinceStartup + 4f; while (!File.Exists(tmp) && Time.realtimeSinceStartup < end) await Task.Yield();
        await Task.Yield(); await Task.Yield();
        var t = new Texture2D(2, 2); t.LoadImage(File.ReadAllBytes(tmp)); File.Delete(tmp);
        int X = int.Parse(x), Y = int.Parse(y), W = Mathf.Min(int.Parse(w), t.width - X), H = Mathf.Min(int.Parse(h), t.height - Y);
        var r = new Texture2D(W, H); r.SetPixels(t.GetPixels(X, t.height - Y - H, W, H)); File.WriteAllBytes(file, r.EncodeToPNG());
        string s = $"{t.width}x{t.height}"; Object.DestroyImmediate(t); Object.DestroyImmediate(r); return s;
    }
}
