using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

// Badan Rex saat memegang senjata tembak: lengan depan tidak boleh tampil dua kali (lengan menggantung di sheet +
// lengan bidik yang diputar). Badan atas diambil dari frame bidik datar (Rex_Aim_2) tanpa lengan bawah/pistol,
// kaki diambil dari frame idle/lari/lompat. Posisi bahu tiap sprite dicatat agar lengan bidik menempel tepat.
public static class ProcessRexGunBody
{
    const string Dir = "Assets/_Project/Art/Characters/Rex/Pixel/";
    const int CW = 96, CH = 96, PX = 48, PY = 79;        // kanvas hasil dan pivot (kaki) – sama dengan sheet Aim
    const int CutRun = 24;   // tinggi potong dari telapak kaki (px) untuk idle/lari: tangan yang terayun berada di atasnya
    const int CutJump = 33;  // lompat: paha terangkat setinggi pinggang, tangan terentang jauh dari kaki
    static readonly Vector2 Shoulder = new Vector2(47.5f, 36.5f);

    // Lengan bawah + tangan + pistol pada Rex_Aim_2 (sama dengan ProcessRexPixel.IsArm untuk x ≥ 51).
    static bool IsForearm(int x, int y) =>
        (x >= 51 && x <= 57 && y >= 38 && y <= 45) || (x >= 58 && y >= 37 && y <= 47);

    class Img
    {
        public int w, h; public Color32[] px;
        public bool Solid(int x, int y) => x >= 0 && y >= 0 && x < w && y < h && px[y * w + x].a >= 128;
        public int Top() { for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) if (Solid(x, y)) return y; return 0; }
        public int Bottom() { for (int y = h - 1; y >= 0; y--) for (int x = 0; x < w; x++) if (Solid(x, y)) return y + 1; return h; }
        public float TorsoX()
        {
            int t = Top(); var xs = new List<int>();
            for (int y = t + 10; y <= Mathf.Min(h - 1, t + 28); y++) for (int x = 0; x < w; x++) if (Solid(x, y)) xs.Add(x);
            xs.Sort(); return xs[xs.Count / 2] + 0.5f;
        }
    }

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

    static void Save(string path, Color32[] topDown)
    {
        var tex = new Texture2D(CW, CH, TextureFormat.RGBA32, false);
        var raw = new Color32[CW * CH];
        for (int y = 0; y < CH; y++) for (int x = 0; x < CW; x++) raw[(CH - 1 - y) * CW + x] = topDown[y * CW + x];
        tex.SetPixels32(raw);
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }

    // Kaki dari src (pivot kaki fx, fy), dibersihkan dari potongan tangan; badan bidik digeser naik dy px.
    static Color32[] Compose(Img legs, float fx, int fy, Img torso, int dy, bool legsAreTorsoSource, int CutH = CutRun)
    {
        var o = new Color32[CW * CH];
        var keep = new bool[CW * CH];
        int ox = Mathf.RoundToInt(PX - fx), oy = PY - fy;
        for (int y = 0; y < legs.h; y++)
            for (int x = 0; x < legs.w; x++)
            {
                if (!legs.Solid(x, y) || fy - y > CutH) continue;
                int X = x + ox, Y = y + oy;
                if (X < 0 || Y < 0 || X >= CW || Y >= CH) continue;
                o[Y * CW + X] = legs.px[y * legs.w + x]; keep[Y * CW + X] = true;
            }
        if (!legsAreTorsoSource)
        {
            // Buang potongan kecil (sisa tangan di bawah garis potong): kurang dari ¼ potongan kaki terbesar.
            var comps = new List<List<int>>();
            var seen = new bool[CW * CH];
            for (int i = 0; i < keep.Length; i++)
            {
                if (!keep[i] || seen[i]) continue;
                var comp = new List<int>(); var st = new Stack<int>(); st.Push(i); seen[i] = true;
                while (st.Count > 0)
                {
                    int c = st.Pop(); comp.Add(c); int cx = c % CW, cy = c / CW;
                    for (int ddy = -1; ddy <= 1; ddy++) for (int ddx = -1; ddx <= 1; ddx++)
                        {
                            int nx = cx + ddx, ny = cy + ddy; if (nx < 0 || ny < 0 || nx >= CW || ny >= CH) continue;
                            int n = ny * CW + nx; if (keep[n] && !seen[n]) { seen[n] = true; st.Push(n); }
                        }
                }
                comps.Add(comp);
            }
            int largest = comps.Count > 0 ? comps.Max(c => c.Count) : 0;
            foreach (var comp in comps)
                if (comp.Count * 4 < largest) foreach (var c in comp) o[c] = new Color32(0, 0, 0, 0);
        }
        // Badan atas (dengan 2 baris tumpang tindih agar sambungan tertutup).
        for (int y = 0; y < torso.h; y++)
            for (int x = 0; x < torso.w; x++)
            {
                if (!torso.Solid(x, y) || PY - y <= CutH - 2) continue;
                int Y = y - dy; if (Y < 0 || Y >= CH) continue;
                o[Y * CW + x] = torso.px[y * torso.w + x];
            }
        return o;
    }

    public static string Run()
    {
        var log = new StringBuilder();
        var aim = Load(Dir + "Rex_Aim_2.png");
        // Badan bidik tanpa lengan bawah, tangan, dan pistol (lengan atas tetap sebagai bahu).
        var body = new Img { w = aim.w, h = aim.h, px = (Color32[])aim.px.Clone() };
        for (int y = 0; y < body.h; y++) for (int x = 0; x < body.w; x++) if (IsForearm(x, y)) body.px[y * body.w + x] = new Color32(0, 0, 0, 0);
        int aimHead = PY - aim.Top();

        var outputs = new List<(string path, Vector2 shoulder)>();
        void Emit(string name, Color32[] px, int dy)
        {
            string p = Dir + name + ".png";
            Save(p, px);
            outputs.Add((p, new Vector2(Shoulder.x - PX, PY - Shoulder.y + dy) / 32f));
        }

        // Idle: badan bidik utuh, naik-turun mengikuti napas di sheet Idle.
        var idle = Enumerable.Range(0, 9).Select(i => Load($"{Dir}Rex_Idle_{i}.png")).ToList();
        int idleRef = idle[0].Bottom() - idle[0].Top();
        for (int i = 0; i < idle.Count; i++)
        {
            int dy = (idle[i].Bottom() - idle[i].Top()) - idleRef;
            Emit($"Rex_GunIdle_{i}", Compose(body, PX, PY, body, dy, true), dy);
        }
        // Lari: kaki dari sheet Run, badan bidik mengikuti tinggi kepala tiap frame.
        var run = Enumerable.Range(0, 8).Select(i => Load($"{Dir}Rex_Run_{i}.png")).ToList();
        int runBottom = run.Max(r => r.Bottom());
        var dys = new List<int>();
        for (int i = 0; i < run.Count; i++)
        {
            int dy = (runBottom - run[i].Top()) - aimHead;
            dys.Add(dy);
            Emit($"Rex_GunRun_{i}", Compose(run[i], run[i].TorsoX(), runBottom, body, dy, false), dy);
        }
        log.AppendLine("Lari: geser badan " + string.Join(", ", dys) + " px");
        // Lompat/jatuh: frame 3–6, disejajarkan lewat puncak kepala (sama dengan ProcessRexPixel).
        var j0 = Load(Dir + "Rex_Jump_0.png");
        int stand = j0.Bottom() - j0.Top();
        for (int i = 3; i <= 6; i++)
        {
            var j = Load($"{Dir}Rex_Jump_{i}.png");
            int fy = j.Top() + stand;
            int dy = stand - aimHead;
            Emit($"Rex_GunJump_{i}", Compose(j, j.TorsoX(), fy, body, dy, false, CutJump), dy);
        }

        AssetDatabase.Refresh();
        foreach (var (p, _) in outputs)
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(p);
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 32;
            ti.filterMode = FilterMode.Point;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.mipmapEnabled = false;
            var s = new TextureImporterSettings();
            ti.ReadTextureSettings(s);
            s.spriteMeshType = SpriteMeshType.FullRect;
            s.spriteAlignment = (int)SpriteAlignment.Custom;
            s.spritePivot = new Vector2(PX / (float)CW, 1f - PY / (float)CH);
            ti.SetTextureSettings(s);
            ti.SaveAndReimport();
        }
        // Simpan peta sprite → bahu untuk builder.
        File.WriteAllLines("AgentScripts/_rex_shoulders.txt", outputs.Select(o => $"{o.path};{o.shoulder.x};{o.shoulder.y}"));
        log.AppendLine($"{outputs.Count} sprite badan bersenjata dibuat (GunIdle 9, GunRun 8, GunJump 4)");
        return log.ToString();
    }
}
