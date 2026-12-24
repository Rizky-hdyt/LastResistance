using UnityEngine;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Menata anak-anaknya dalam satu baris (tutup tombol, ikon, tulisan) dengan jarak tetap, tepat di kisi piksel. Lebar
    /// tulisan diukur dari hurufnya, jadi baris tetap rapi dan rata saat isinya berubah (nama area, waktu, tombol yang
    /// diganti di Pengaturan). Anak yang tidak aktif dilewati. Letak vertikal anak tidak diubah.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class PixelRow : MonoBehaviour
    {
        public enum Side { Left, Center, Right }

        [Tooltip("Baris menempel ke sisi mana dari kotaknya")]
        [SerializeField] Side side = Side.Left;
        [Tooltip("Jarak antar-anak, piksel. Jarak lebih lebar: sisipkan objek kosong selebar yang diinginkan")]
        [Min(0)] [SerializeField] int gap = 4;

        float lastTotal = -1f;
        int lastCount = -1;

        void OnEnable() { lastTotal = -1f; Layout(); }
        void LateUpdate() => Layout();

        static float WidthOf(RectTransform child) =>
            child.TryGetComponent<Text>(out var text) ? PixelText.Width(text) : child.sizeDelta.x;

        /// <summary>Susun ulang bila isi atau jumlah anak berubah.</summary>
        public void Layout()
        {
            var rt = (RectTransform)transform;
            float total = 0f, sum = rt.rect.width * 7.13f;
            int count = 0;
            foreach (RectTransform c in rt)
            {
                if (!c.gameObject.activeSelf) continue;
                float w = WidthOf(c);
                total += w + (count > 0 ? gap : 0);
                sum += w * (++count * 3.7f);
            }
            if (count == lastCount && Mathf.Approximately(sum, lastTotal)) return;
            lastCount = count;
            lastTotal = sum;

            float x = side == Side.Left ? 0f : side == Side.Right ? rt.rect.width - total : Mathf.Floor((rt.rect.width - total) * 0.5f);
            foreach (RectTransform c in rt)
            {
                if (!c.gameObject.activeSelf) continue;
                float w = WidthOf(c);
                c.anchorMin = new Vector2(0f, c.anchorMin.y);
                c.anchorMax = new Vector2(0f, c.anchorMax.y);
                c.pivot = new Vector2(0f, c.pivot.y);
                c.sizeDelta = new Vector2(w, c.sizeDelta.y);
                c.anchoredPosition = new Vector2(x, c.anchoredPosition.y);
                x += w + gap;
            }
        }
    }
}
