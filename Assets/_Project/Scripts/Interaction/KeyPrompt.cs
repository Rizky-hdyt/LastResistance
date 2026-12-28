using System.Collections.Generic;
using LastResistance.UI;
using UnityEngine;

namespace LastResistance.Interaction
{
    /// <summary>
    /// Penanda tombol di atas objek yang bisa dipakai (GDD 6.5), berupa tutup tombol yang sama dengan HUD dan menu (revisi
    /// 23 Desember 2026, sebelumnya tulisan "[E]"). Hurufnya mengikuti tombol Interaksi di Pengaturan.
    /// </summary>
    public class KeyPrompt : MonoBehaviour
    {
        [SerializeField] string action = "Gameplay/Interact";
        [Tooltip("Bagian aksi gabungan yang ditulis: -1 = tombol utama, 0 = bagian pertama (naik), 1 = bagian kedua (turun)")]
        [SerializeField] int part = -1;
        [SerializeField] SpriteRenderer cap;
        [Tooltip("Huruf digambar dari font pixel, 1 piksel huruf = 1 piksel gambar")]
        [SerializeField] MeshFilter letters;
        [SerializeField] Font font;
        [SerializeField] Color32 ink = new Color32(22, 16, 36, 255);
        [Tooltip("Ruang kosong di kiri dan kanan huruf, piksel")]
        [Min(0)] [SerializeField] int padding = 3;
        [Tooltip("Lebar tutup tombol paling kecil, piksel")]
        [Min(1)] [SerializeField] int minWidth = 13;

        const float Pixel = 1f / 32f;
        string shown;
        Mesh mesh;

        void OnEnable()
        {
            string key = part < 0 ? KeyNames.First(action) : KeyNames.Short(KeyNames.Part(action, part));
            if (key == shown) return;
            shown = key;
            int text = PixelText.Width(font, key), width = KeyNames.CapWidth(font, key, padding, minWidth);
            cap.size = new Vector2(width * Pixel, cap.size.y);
            // Tutup berlebar ganjil digeser setengah piksel supaya tepinya tetap di kisi piksel.
            float left = -Mathf.Floor(width * 0.5f) * Pixel;
            cap.transform.localPosition = new Vector3(left + width * 0.5f * Pixel, cap.transform.localPosition.y, 0f);
            Draw(key, left + (width - text) * 0.5f * Pixel);
        }

        void OnDestroy() { if (mesh != null) Destroy(mesh); }

        void Draw(string key, float x)
        {
            if (mesh == null) { mesh = new Mesh { name = "Huruf tombol" }; letters.sharedMesh = mesh; }
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var c = new List<Color32>(); var tri = new List<int>();
            foreach (char ch in key)
            {
                if (!font.GetCharacterInfo(ch, out var g)) continue;
                if (g.maxX > g.minX && ch != ' ')
                {
                    int n = v.Count;
                    float x0 = x + g.minX * Pixel, x1 = x + g.maxX * Pixel, y0 = g.minY * Pixel, y1 = g.maxY * Pixel;
                    v.Add(new Vector3(x0, y0)); v.Add(new Vector3(x0, y1)); v.Add(new Vector3(x1, y1)); v.Add(new Vector3(x1, y0));
                    uv.Add(g.uvBottomLeft); uv.Add(g.uvTopLeft); uv.Add(g.uvTopRight); uv.Add(g.uvBottomRight);
                    for (int i = 0; i < 4; i++) c.Add(ink);
                    tri.Add(n); tri.Add(n + 1); tri.Add(n + 2); tri.Add(n + 2); tri.Add(n + 3); tri.Add(n);
                }
                x += g.advance * Pixel;
            }
            mesh.Clear();
            mesh.SetVertices(v); mesh.SetUVs(0, uv); mesh.SetColors(c); mesh.SetTriangles(tri, 0);
        }
    }
}
