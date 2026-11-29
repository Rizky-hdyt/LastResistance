using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Revisi 29 Nov 2026 (3): jalan Ruined City dari tengah map sampai sebelum arena boss tidak lagi rata polos.
// Sprite pixel art dibuat di sini (rumput mati, retakan, lubang aspal, bongkahan aspal terangkat, kerikil) lalu disebar
// acak (seed tetap) di permukaan tanah x 48–262. Hanya hiasan: tanpa collider, digambar di belakang karakter.
// Tidak diletakkan di lubang, di atas duri/peti/mobil/puing/checkpoint, dan rumput tidak tumbuh di dalam gedung.
public static class BuildRoadDecor
{
    const string ScenePath = "Assets/_Project/Scenes/Level1_RuinedCity.unity";
    const string Dir = "Assets/_Project/Art/Environment/RuinedCity/Pixel/RoadDecor/";
    const float FromX = 48f, ToX = 262f;

    static readonly (int a, int b)[] Buildings = { (105, 131), (184, 191), (202, 217), (226, 232) };

    // ---------- Gambar ----------

    static Color32 C(int r, int g, int b, int a = 255) => new Color32((byte)r, (byte)g, (byte)b, (byte)a);
    static readonly Color32 Clear = new Color32(0, 0, 0, 0);

    class Canvas
    {
        public int w, h; public Color32[] px;
        public Canvas(int w, int h) { this.w = w; this.h = h; px = Enumerable.Repeat(Clear, w * h).ToArray(); }
        public void Set(int x, int y, Color32 c) { if (x >= 0 && y >= 0 && x < w && y < h) px[y * w + x] = c; } // y = 0 bawah
        public Color32 Get(int x, int y) => x >= 0 && y >= 0 && x < w && y < h ? px[y * w + x] : Clear;
        public void Save(string path)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false); t.SetPixels32(px); t.Apply();
            File.WriteAllBytes(path, t.EncodeToPNG()); Object.DestroyImmediate(t);
        }
    }

    static readonly Color32[] GrassCols = { C(64, 52, 32), C(98, 80, 46), C(128, 108, 62), C(156, 132, 78), C(112, 106, 80) };

    static Canvas Grass(System.Random r, int w, int h)
    {
        var c = new Canvas(w, h);
        int blades = w + r.Next(2, 6);
        for (int i = 0; i < blades; i++)
        {
            float x = 1 + (float)r.NextDouble() * (w - 2);
            int len = r.Next(h / 2, h + 1);
            float lean = ((float)r.NextDouble() - 0.5f) * 1.4f;
            bool pale = r.Next(4) == 0;
            for (int y = 0; y < len; y++)
            {
                float t = y / (float)len;
                int xi = Mathf.RoundToInt(x + lean * t * t * len * 0.35f);
                var col = t < 0.3f ? GrassCols[0] : t < 0.6f ? GrassCols[1] : pale ? GrassCols[4] : t < 0.85f ? GrassCols[2] : GrassCols[3];
                c.Set(xi, y, col);
            }
        }
        for (int x = 1; x < w - 1; x++) if (r.Next(3) > 0) c.Set(x, 0, GrassCols[0]); // pangkal rumpun
        return c;
    }

    static Canvas Crack(System.Random r, int w)
    {
        var c = new Canvas(w, 7);
        var dark = C(22, 20, 30); var mid = C(40, 38, 54); var lit = C(96, 94, 124);
        int y = r.Next(2, 5);
        for (int x = 1; x < w - 1; x++)
        {
            if (r.Next(3) == 0) y = Mathf.Clamp(y + (r.Next(2) == 0 ? -1 : 1), 1, 5);
            c.Set(x, y, dark);
            if (r.Next(3) == 0) c.Set(x, y + 1, mid);
            if (r.Next(4) == 0) c.Set(x, y - 1, lit);
            if (r.Next(9) == 0) // cabang pendek
            {
                int by = y, bx = x;
                for (int k = 0; k < r.Next(2, 4); k++) { bx++; by += r.Next(2) == 0 ? -1 : 1; c.Set(bx, Mathf.Clamp(by, 0, 6), mid); }
            }
        }
        return c;
    }

    static Canvas Pothole(System.Random r, int w)
    {
        int h = 7;
        var c = new Canvas(w, h);
        var deep = C(14, 12, 20); var dark = C(26, 22, 34); var rim = C(100, 96, 128); var rimDark = C(52, 50, 70);
        float cx = (w - 1) / 2f, rx = w / 2f - 1, ry = h / 2f;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float d = Mathf.Pow((x - cx) / rx, 2) + Mathf.Pow((y - (h - 1) / 2f) / ry, 2);
                d += ((float)r.NextDouble() - 0.5f) * 0.25f;
                if (d < 0.45f) c.Set(x, y, deep);
                else if (d < 0.85f) c.Set(x, y, dark);
                else if (d < 1.05f) c.Set(x, y, y <= h / 2 ? rim : rimDark); // tepi bawah terkena cahaya
            }
        return c;
    }

    static Canvas Slab(System.Random r, int w, int h)
    {
        var c = new Canvas(w, h + 2);
        var body = C(72, 72, 102); var shade = C(48, 46, 68); var top = C(150, 118, 124); var line = C(28, 26, 38);
        int tilt = r.Next(2) == 0 ? 1 : -1;
        for (int x = 0; x < w; x++)
        {
            int hh = Mathf.Clamp(h + Mathf.RoundToInt(tilt * (x - w / 2f) * 0.35f), 2, h + 1);
            for (int y = 0; y <= hh; y++)
            {
                var col = y == hh ? top : y == 0 || x == 0 || x == w - 1 ? line : (x + y) % 5 == 0 ? shade : body;
                if (y == hh && (x == 0 || x == w - 1)) col = line;
                c.Set(x, y, col);
            }
            c.Set(x, hh + 1, line);
        }
        return c;
    }

    static Canvas Pebbles(System.Random r, int w)
    {
        var c = new Canvas(w, 4);
        var a = C(84, 82, 110); var b = C(56, 54, 76); var hi = C(140, 116, 120);
        int x = 1;
        while (x < w - 2)
        {
            int s = r.Next(1, 3);
            for (int i = 0; i <= s; i++) { c.Set(x + i, 0, b); if (s > 1) c.Set(x + i, 1, a); }
            c.Set(x + s / 2, s > 1 ? 2 : 1, hi);
            x += s + r.Next(2, 4);
        }
        return c;
    }

    static Sprite Import(string path, Vector2 pivot)
    {
        AssetDatabase.ImportAsset(path);
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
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
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    // ---------- Penyebaran ----------

    enum Kind { Grass, Crack, Pothole, Slab, Pebbles }

    public static string Run(int seed)
    {
        var log = new StringBuilder();
        if (!AssetDatabase.IsValidFolder(Dir.TrimEnd('/'))) AssetDatabase.CreateFolder("Assets/_Project/Art/Environment/RuinedCity/Pixel", "RoadDecor");
        var r = new System.Random(seed);
        var sprites = new Dictionary<Kind, List<Sprite>>();
        void Add(Kind k, Canvas c, string name, Vector2 pivot)
        {
            string p = Dir + name + ".png"; c.Save(p);
            if (!sprites.ContainsKey(k)) sprites[k] = new List<Sprite>();
            sprites[k].Add(Import(p, pivot));
        }
        // Rumput dan bongkahan berdiri di atas permukaan (pivot bawah); retakan dan lubang menempel di pita batu
        // permukaan tile (pivot atas, 1 px di bawah permukaan).
        for (int i = 0; i < 6; i++) Add(Kind.Grass, Grass(r, 16 + 3 * i, 12 + (i % 3) * 4), $"DeadGrass_{i}", new Vector2(0.5f, 0f));
        for (int i = 0; i < 4; i++) { var c = Crack(r, 32 + 8 * i); Add(Kind.Crack, c, $"RoadCrack_{i}", new Vector2(0.5f, 1f + 1f / c.h)); }
        for (int i = 0; i < 3; i++) { var c = Pothole(r, 26 + 7 * i); Add(Kind.Pothole, c, $"Pothole_{i}", new Vector2(0.5f, 1f + 1f / c.h)); }
        for (int i = 0; i < 4; i++) { var c = Slab(r, 14 + 4 * i, 5 + i); Add(Kind.Slab, c, $"AsphaltSlab_{i}", new Vector2(0.5f, 2f / c.h)); }
        for (int i = 0; i < 2; i++) Add(Kind.Pebbles, Pebbles(r, 10 + 4 * i), $"Pebbles_{i}", new Vector2(0.5f, 0f));

        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var level = GameObject.Find("Level").transform;
        var old = level.Find("HiasanJalan"); if (old != null) Object.DestroyImmediate(old.gameObject);
        var parent = new GameObject("HiasanJalan").transform; parent.SetParent(level, false);
        var groundCol = level.Find("Ground").GetComponent<Collider2D>();
        var groundTr = level.Find("Ground");
        var tilemapRenderer = groundTr.GetComponent<UnityEngine.Tilemaps.TilemapRenderer>();
        var mat = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(AssetDatabase.FindAssets("Sprite-Lit-Default t:Material").First()));
        Physics2D.SyncTransforms();

        bool InBuilding(float x) => Buildings.Any(b => x >= b.a - 0.5f && x <= b.b + 0.5f);
        bool Blocked(float x, float y, float halfW)
        {
            foreach (var c in Physics2D.OverlapBoxAll(new Vector2(x, y + 0.3f), new Vector2(halfW * 2f + 0.4f, 0.5f), 0f))
            {
                if (c == groundCol || c.transform.IsChildOf(groundTr)) continue;
                if (c.isTrigger && c.bounds.size.x > 4.5f) continue; // pemicu area lebar (kamera, segmen, reruntuhan)
                if (c.gameObject.layer == 7 || c.gameObject.layer == 8) continue; // pemain dan musuh (berpindah)
                return true;
            }
            // Penutup peti dan hiasan bersprite tanpa collider di dekat permukaan.
            foreach (var sr in Object.FindObjectsByType<SpriteRenderer>())
            {
                if (sr.transform.IsChildOf(parent) || sr.sortingOrder < 1 || sr.sortingOrder > 4) continue;
                var b = sr.bounds;
                if (b.min.y < y + 0.6f && b.max.y > y - 0.1f && b.max.x > x - halfW - 0.2f && b.min.x < x + halfW + 0.2f && b.size.x < 6f) return true;
            }
            return false;
        }

        int count = 0; var perKind = new Dictionary<Kind, int>();
        float xCur = FromX;
        while (xCur < ToX)
        {
            xCur += 0.6f + (float)r.NextDouble() * 1.0f;
            if (xCur >= ToX) break;
            // Permukaan tanah tepat di bawah.
            var hit = Physics2D.Raycast(new Vector2(xCur, 3f), Vector2.down, 6f, 1 << 6);
            if (hit.collider != groundCol) continue;
            // Harus tanah datar selebar hiasan (bukan tepi lubang atau anak tangga).
            float y = hit.point.y;
            var hl = Physics2D.Raycast(new Vector2(xCur - 0.6f, y + 0.5f), Vector2.down, 1f, 1 << 6);
            var hr = Physics2D.Raycast(new Vector2(xCur + 0.6f, y + 0.5f), Vector2.down, 1f, 1 << 6);
            if (hl.collider != groundCol || hr.collider != groundCol || Mathf.Abs(hl.point.y - y) > 0.01f || Mathf.Abs(hr.point.y - y) > 0.01f) continue;

            int roll = r.Next(100);
            Kind k = roll < 42 ? Kind.Grass : roll < 64 ? Kind.Crack : roll < 76 ? Kind.Pothole : roll < 89 ? Kind.Slab : Kind.Pebbles;
            if (InBuilding(xCur) && (k == Kind.Grass)) k = Kind.Crack;
            var list = sprites[k];
            var spr = list[r.Next(list.Count)];
            float halfW = spr.bounds.size.x / 2f;
            if (Blocked(xCur, y, halfW)) continue;

            var go = new GameObject($"{k}_{xCur:0.0}");
            go.transform.SetParent(parent, false);
            // Posisi kelipatan 1 px agar tetap pixel-perfect.
            go.transform.position = new Vector3(Mathf.Round(xCur * 32f) / 32f, y, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = spr;
            sr.sharedMaterial = mat;
            sr.sortingLayerID = tilemapRenderer.sortingLayerID;
            sr.sortingOrder = 1; // di atas tanah, di belakang peti (2) dan karakter
            sr.flipX = r.Next(2) == 0;
            count++;
            perKind[k] = perKind.TryGetValue(k, out int n) ? n + 1 : 1;

            // Rumput sering tumbuh berkelompok.
            if (k == Kind.Grass && r.Next(3) == 0)
            {
                float x2 = xCur + 0.45f + (float)r.NextDouble() * 0.4f;
                if (!Blocked(x2, y, halfW))
                {
                    var g2 = Object.Instantiate(go, parent); g2.name = $"Grass_{x2:0.0}";
                    g2.transform.position = new Vector3(Mathf.Round(x2 * 32f) / 32f, y, 0f);
                    g2.GetComponent<SpriteRenderer>().sprite = list[r.Next(list.Count)];
                    count++; perKind[k]++;
                }
                xCur = x2;
            }
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.AppendLine($"{sprites.Values.Sum(v => v.Count)} sprite hiasan dibuat di {Dir}");
        log.AppendLine($"{count} hiasan disebar x {FromX}–{ToX}: " + string.Join(", ", perKind.Select(p => $"{p.Key} {p.Value}")));
        return log.ToString();
    }
}
