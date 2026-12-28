using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Level;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
// Foto satu wilayah map langsung dari scene (mode Edit), 32 piksel per tile, dengan garis kolider bila diminta (25 Desember 2026).
// Argumen: scene | file tujuan | x0 | y0 | x1 | y1 (tile dunia) | "polos", "kolisi", atau "nama" (kolisi + daftar nama di log).
// Warna garis: biru muda = padat, kuning = satu arah, ungu = tangga panjat, hijau = tangga miring, merah = bahaya, putih = lainnya.
// Hanya membaca, scene tidak disimpan.
public static class FotoPeta
{
    public static string Run(string scene, string file, string x0, string y0, string x1, string y1, string mode)
    {
        string path = $"Assets/_Project/Scenes/{scene}.unity";
        if (EditorSceneManager.GetActiveScene().path != path) EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        float X0 = P(x0), Y0 = P(y0), X1 = P(x1), Y1 = P(y1);
        int w = Mathf.RoundToInt((X1 - X0) * 32f), h = Mathf.RoundToInt((Y1 - Y0) * 32f);
        var go = new GameObject("FotoPeta_sementara") { hideFlags = HideFlags.HideAndDontSave };
        var log = new StringBuilder();
        try
        {
            var cam = go.AddComponent<Camera>();
            var main = Object.FindObjectsByType<Camera>(FindObjectsInactive.Include).FirstOrDefault(c => c != cam && c.CompareTag("MainCamera"));
            cam.orthographic = true; cam.orthographicSize = h / 64f; cam.aspect = w / (float)h;
            cam.transform.position = new Vector3((X0 + X1) / 2f, (Y0 + Y1) / 2f, -10f);
            cam.nearClipPlane = 0.1f; cam.farClipPlane = 100f; cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = main != null ? main.backgroundColor : Color.black; if (main != null) cam.cullingMask = main.cullingMask;
            var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { filterMode = FilterMode.Point, antiAliasing = 1 };
            rt.Create();
            cam.targetTexture = rt;
            var req = new UniversalRenderPipeline.SingleCameraRequest { destination = rt };
            RenderPipeline.SubmitRenderRequest(cam, req);
            var old = RenderTexture.active; RenderTexture.active = rt;
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false); t.ReadPixels(new Rect(0, 0, w, h), 0, 0); t.Apply(); RenderTexture.active = old;
            var px = t.GetPixels32(); for (int i = 0; i < px.Length; i++) px[i].a = 255;
            if (mode != "polos")
            {
                Physics2D.SyncTransforms();
                foreach (var c in Object.FindObjectsByType<Collider2D>())
                {
                    if (!c.enabled || c.compositeOperation != Collider2D.CompositeOperation.None) continue;
                    var b = c.bounds; if (b.max.x < X0 || b.min.x > X1 || b.max.y < Y0 || b.min.y > Y1) continue;
                    var col = Warna(c);
                    foreach (var line in Garis(c)) for (int i = 0; i + 1 < line.Count; i++) Tarik(px, w, h, (line[i] - new Vector2(X0, Y0)) * 32f, (line[i + 1] - new Vector2(X0, Y0)) * 32f, col);
                    if (mode == "nama") log.AppendLine($"{Jalur(c.transform)} [{c.GetType().Name}{(c.isTrigger ? " trigger" : "")}{(c.usedByEffector ? " satuarah" : "")}] x {b.min.x:0.##}..{b.max.x:0.##} y {b.min.y:0.##}..{b.max.y:0.##}");
                }
            }
            t.SetPixels32(px); Directory.CreateDirectory(Path.GetDirectoryName(file)); File.WriteAllBytes(file, t.EncodeToPNG());
            Object.DestroyImmediate(t); cam.targetTexture = null; rt.Release(); Object.DestroyImmediate(rt);
            log.AppendLine($"{file}: {w}x{h}");
        }
        finally { Object.DestroyImmediate(go); }
        return log.ToString();
    }

    static float P(string s) => float.Parse(s, System.Globalization.CultureInfo.InvariantCulture);

    static Color32 Warna(Collider2D c)
    {
        if (c.GetComponent<Ladder>() != null) return new Color32(255, 60, 255, 255);
        if (c.GetComponent<StairSlope>() != null) return new Color32(60, 255, 60, 255);
        if (c.GetComponentInParent<Hazard>() != null) return new Color32(255, 40, 40, 255);
        if (c.isTrigger) return new Color32(255, 255, 255, 255);
        return c.usedByEffector ? new Color32(255, 230, 0, 255) : new Color32(0, 220, 255, 255);
    }

    static IEnumerable<List<Vector2>> Garis(Collider2D c)
    {
        var tr = c.transform;
        switch (c)
        {
            case BoxCollider2D b:
                {
                    Vector2 o = b.offset, s = b.size / 2f;
                    yield return new[] { new Vector2(-s.x, -s.y), new Vector2(s.x, -s.y), new Vector2(s.x, s.y), new Vector2(-s.x, s.y), new Vector2(-s.x, -s.y) }.Select(p => (Vector2)tr.TransformPoint(p + o)).ToList(); break;
                }
            case EdgeCollider2D e: yield return e.points.Select(p => (Vector2)tr.TransformPoint(p + e.offset)).ToList(); break;
            case PolygonCollider2D g:
                for (int i = 0; i < g.pathCount; i++) { var l = g.GetPath(i).Select(p => (Vector2)tr.TransformPoint(p + g.offset)).ToList(); if (l.Count > 0) { l.Add(l[0]); yield return l; } } break;
            case CompositeCollider2D k:
                for (int i = 0; i < k.pathCount; i++) { var a = new Vector2[k.GetPathPointCount(i)]; k.GetPath(i, a); var l = a.Select(p => (Vector2)tr.TransformPoint(p)).ToList(); if (l.Count > 0) { l.Add(l[0]); yield return l; } } break;
            default: { var b = c.bounds; yield return new List<Vector2> { new(b.min.x, b.min.y), new(b.max.x, b.min.y), new(b.max.x, b.max.y), new(b.min.x, b.max.y), new(b.min.x, b.min.y) }; break; }
        }
    }

    static void Tarik(Color32[] px, int w, int h, Vector2 a, Vector2 b, Color32 c)
    {
        int n = Mathf.CeilToInt(Mathf.Max(Mathf.Abs(b.x - a.x), Mathf.Abs(b.y - a.y))) + 1;
        for (int i = 0; i <= n; i++)
        {
            var p = Vector2.Lerp(a, b, i / (float)n); int x = Mathf.FloorToInt(p.x), y = Mathf.FloorToInt(p.y);
            if (x == w) x--; if (y == h) y--;
            if (x >= 0 && y >= 0 && x < w && y < h) px[y * w + x] = c;
        }
    }

    static string Jalur(Transform t) { var l = new List<string>(); while (t != null && l.Count < 4) { l.Insert(0, t.name); t = t.parent; } return string.Join("/", l); }
}
