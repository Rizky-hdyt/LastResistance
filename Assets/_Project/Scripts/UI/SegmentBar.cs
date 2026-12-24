using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Bar beruas gaya HUD kit (12 Desember 2026): HP 1 ruas = 10 HP, amunisi 1 ruas = 1 peluru. Ruas dibuat saat jumlahnya
    /// berubah (misalnya karakter lain atau senjata lain), lebar ruas menyesuaikan agar bar tidak melebihi lebar maksimal.
    /// Ruas terakhir yang terisi sebagian digambar sebagian. Bisa berkedip (HP kritis).
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class SegmentBar : MonoBehaviour
    {
        [Tooltip("Sprite satu ruas (abu-abu berbayang, diwarnai lewat warna di bawah)")]
        [SerializeField] Sprite segment;
        [SerializeField] Color fullColor = new Color(1f, 0.353f, 0.353f);
        [SerializeField] Color emptyColor = new Color(0.165f, 0.13f, 0.25f);
        [Tooltip("Lebar bar paling besar, piksel")]
        [Min(4)] [SerializeField] int maxWidth = 106;
        [Tooltip("Jarak antar-ruas paling besar dan celahnya, piksel")]
        [Min(2)] [SerializeField] int maxPitch = 7;
        [Min(0)] [SerializeField] int gap = 1;
        [Min(1)] [SerializeField] int height = 7;
        [Tooltip("Bingkai gelap di belakang bar (opsional, saudara di belakang bar), ukurannya mengikuti bar + 1 px tiap sisi")]
        [SerializeField] RectTransform frame;

        readonly List<Image> fills = new List<Image>();
        readonly List<Image> backs = new List<Image>();
        int count = -1;

        public Color FullColor { get => fullColor; set => fullColor = value; }
        public bool Blink { get; set; }

        void OnEnable() => ShowFrame(true);
        void OnDisable() => ShowFrame(false);

        // Bingkai bukan anak bar, jadi ikut disembunyikan saat bar diganti petunjuk lain (misalnya isi ulang).
        void ShowFrame(bool show)
        {
            if (frame != null && frame.TryGetComponent<Image>(out var image)) image.enabled = show;
        }

        /// <summary>Isi bar: <paramref name="value"/> dari <paramref name="max"/>, dibagi <paramref name="segments"/> ruas.</summary>
        public void Set(float value, float max, int segments)
        {
            segments = Mathf.Max(1, segments);
            if (segments != count) Build(segments);
            float perSeg = max > 0f ? max / segments : 1f;
            float alpha = Blink ? 0.35f + 0.65f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 6f)) : 1f;
            var c = fullColor; c.a *= alpha;
            for (int i = 0; i < count; i++)
            {
                float k = Mathf.Clamp01((value - i * perSeg) / perSeg);
                fills[i].fillAmount = k;
                fills[i].color = c;
                backs[i].color = emptyColor;
            }
        }

        void Build(int segments)
        {
            for (int i = transform.childCount - 1; i >= 0; i--) DestroyImmediate(transform.GetChild(i).gameObject);
            fills.Clear(); backs.Clear();
            count = segments;
            int pitch = Mathf.Clamp((maxWidth + gap) / segments, 2, maxPitch);
            int w = pitch - gap;
            for (int i = 0; i < segments; i++)
            {
                var back = NewImage($"Ruas_{i + 1}", transform, new Vector2(i * pitch, 0f), new Vector2(w, height));
                backs.Add(back);
                var fill = NewImage("Isi", back.transform, Vector2.zero, new Vector2(w, height));
                fill.type = Image.Type.Filled; fill.fillMethod = Image.FillMethod.Horizontal; fill.fillOrigin = 0;
                fills.Add(fill);
            }
            ((RectTransform)transform).sizeDelta = new Vector2(segments * pitch - gap, height);
            if (frame != null) frame.sizeDelta = new Vector2(segments * pitch - gap + 2, height + 2);
        }

        Image NewImage(string name, Transform parent, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(pos.x, -pos.y);
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.sprite = segment;
            img.raycastTarget = false;
            img.pixelsPerUnitMultiplier = 100f / 32f;
            return img;
        }
    }
}
