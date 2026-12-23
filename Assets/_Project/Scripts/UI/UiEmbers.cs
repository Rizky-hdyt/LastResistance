using UnityEngine;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Bara api kecil yang melayang naik di layar pembuka (GDD 6.14, revisi 23 Desember 2026). Setiap bara 1 atau 2 piksel,
    /// digambar dalam satu mesh UI. Posisinya dihitung dari waktu, jadi tidak ada objek yang dibuat atau dihapus.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public class UiEmbers : MaskableGraphic
    {
        [Range(0, 200)] [SerializeField] int count = 46;
        [Tooltip("Kecepatan naik paling lambat dan paling cepat, piksel/detik")]
        [SerializeField] Vector2 riseSpeed = new Vector2(10f, 34f);
        [Tooltip("Dorongan angin ke kanan, piksel/detik")]
        [SerializeField] float wind = 12f;
        [SerializeField] Color hot = new Color(1f, 0.85f, 0.45f);
        [SerializeField] Color cool = new Color(0.83f, 0.25f, 0.17f);

        void Update() => SetVerticesDirty();

        static float Hash(int i, int salt) => Mathf.Repeat(Mathf.Sin(i * 127.1f + salt * 311.7f) * 43758.55f, 1f);

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = rectTransform.rect;
            if (r.width < 1f || r.height < 1f) return;
            float t = Application.isPlaying ? Time.unscaledTime : 0f;
            for (int i = 0; i < count; i++)
            {
                float speed = Mathf.Lerp(riseSpeed.x, riseSpeed.y, Hash(i, 1));
                float life = Mathf.Repeat(Hash(i, 2) + t * speed / r.height, 1f); // 0 di bawah, 1 di atas
                float x = Mathf.Repeat(Hash(i, 3) * r.width + t * wind * (0.5f + Hash(i, 4)) + Mathf.Sin(t * 1.3f + i) * 7f, r.width);
                float size = Hash(i, 5) > 0.7f ? 2f : 1f;
                Color c = Color.Lerp(hot, cool, life) * color;
                c.a *= Mathf.Clamp01((1f - life) * 1.6f) * (0.55f + 0.45f * Mathf.Sin(t * (3f + Hash(i, 6) * 5f) + i));
                Quad(vh, r.xMin + Mathf.Floor(x), r.yMin + Mathf.Floor(life * r.height), size, c);
            }
        }

        static void Quad(VertexHelper vh, float x, float y, float s, Color32 c)
        {
            int n = vh.currentVertCount;
            vh.AddVert(new Vector3(x, y), c, Vector4.zero);
            vh.AddVert(new Vector3(x, y + s), c, Vector4.zero);
            vh.AddVert(new Vector3(x + s, y + s), c, Vector4.zero);
            vh.AddVert(new Vector3(x + s, y), c, Vector4.zero);
            vh.AddTriangle(n, n + 1, n + 2);
            vh.AddTriangle(n + 2, n + 3, n);
        }
    }
}
