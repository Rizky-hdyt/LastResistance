using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Menaruh huruf pixel tepat di kisi piksel kanvas 640 × 360 (GDD 7.5, revisi 23 Desember 2026). Perataan dihitung dari
    /// gambar hurufnya sendiri, bukan dari kotak baris font: rata tengah benar-benar di tengah tombol, rata atas berarti
    /// puncak huruf menempel di tepi atas kotak, dan tidak ada huruf yang jatuh di setengah piksel. Pasang di atas Shadow.
    /// </summary>
    [RequireComponent(typeof(Text))]
    public class PixelText : BaseMeshEffect
    {
        [Tooltip("Baris font di bawah garis dasar (ekor koma dan titik koma), piksel. LR_Pixel dan LR_Tipis 2, LR_Judul 1")]
        [Min(0)] [SerializeField] int descent = 2;
        [Tooltip("Jarak tambahan antar-huruf, piksel (judul menu dan tombol utama)")]
        [Min(0)] [SerializeField] int letterSpacing;

        public int LetterSpacing => letterSpacing;

        struct Line { public float top, min, max; public int count; }
        static readonly List<Line> lines = new List<Line>();

        public override void ModifyMesh(VertexHelper vh)
        {
            int n = vh.currentVertCount;
            if (!IsActive() || n < 4) return;
            var text = (Text)graphic;
            Rect box = text.rectTransform.rect;

            // Kelompokkan huruf per baris: semua huruf satu baris punya tepi atas yang sama.
            lines.Clear();
            UIVertex v = default;
            float bottom = float.MaxValue;
            for (int i = 0; i + 3 < n; i += 4)
            {
                Quad(vh, i, ref v, out float x0, out float x1, out float y0, out float y1);
                if (x1 - x0 < 0.01f) continue; // spasi
                bottom = Mathf.Min(bottom, y0);
                int k = lines.Count - 1;
                if (k < 0 || Mathf.Abs(lines[k].top - y1) > 1f) lines.Add(new Line { top = y1, min = x0, max = x1, count = 1 });
                else { var l = lines[k]; l.min = Mathf.Min(l.min, x0); l.max = Mathf.Max(l.max, x1); l.count++; lines[k] = l; }
            }

            if (lines.Count == 0) return;

            int column = (int)text.alignment % 3, row = (int)text.alignment / 3; // 0 kiri/atas, 1 tengah, 2 kanan/bawah
            float top = lines[0].top, height = top - bottom - descent;
            float wantTop = row == 0 ? box.yMax : row == 2 ? box.yMin + height : box.yMin + Mathf.Floor((box.height + height) * 0.5f);
            float dy = wantTop - top;

            int line = 0, letter = 0;
            for (int i = 0; i + 3 < n; i += 4)
            {
                Quad(vh, i, ref v, out float x0, out float x1, out _, out float y1);
                if (x1 - x0 < 0.01f) continue;
                while (line < lines.Count - 1 && Mathf.Abs(lines[line].top - y1) > 1f) { line++; letter = 0; }
                var l = lines[line];
                float width = l.max - l.min + (l.count - 1) * letterSpacing;
                float x = column == 0 ? box.xMin : column == 2 ? box.xMax - width : box.xMin + Mathf.Floor((box.width - width) * 0.5f);
                var move = new Vector3(x - l.min + letter++ * letterSpacing, dy, 0f);
                for (int j = i; j < i + 4; j++)
                {
                    vh.PopulateUIVertex(ref v, j);
                    v.position += move;
                    vh.SetUIVertex(v, j);
                }
            }
        }

        static void Quad(VertexHelper vh, int i, ref UIVertex v, out float x0, out float x1, out float y0, out float y1)
        {
            x0 = y0 = float.MaxValue; x1 = y1 = float.MinValue;
            for (int j = i; j < i + 4; j++)
            {
                vh.PopulateUIVertex(ref v, j);
                x0 = Mathf.Min(x0, v.position.x); x1 = Mathf.Max(x1, v.position.x);
                y0 = Mathf.Min(y0, v.position.y); y1 = Mathf.Max(y1, v.position.y);
            }
        }

        /// <summary>Lebar tulisan satu baris dalam piksel kanvas (tanpa jarak di belakang huruf terakhir).</summary>
        public static int Width(Font font, string text, int letterSpacing = 0)
        {
            if (font == null || string.IsNullOrEmpty(text)) return 0;
            int width = 0, gap = 0, count = 0;
            foreach (char c in text)
            {
                if (!font.GetCharacterInfo(c, out var info)) continue;
                width += info.advance;
                gap = info.advance - info.maxX;
                count++;
            }
            return Mathf.Max(0, width - gap + Mathf.Max(0, count - 1) * letterSpacing);
        }

        /// <summary>Lebar tulisan yang sedang tampil di sebuah Text, termasuk jarak huruf tambahannya.</summary>
        public static int Width(Text text) =>
            Width(text.font, text.text, text.TryGetComponent<PixelText>(out var p) ? p.letterSpacing : 0);
    }
}
