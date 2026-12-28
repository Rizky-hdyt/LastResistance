using System.Collections.Generic;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Tangga miring (GDD 4.1). Revisi 25 Desember 2026: hanya garis dari kaki tangga di lantai bawah ke ujungnya di lantai atas,
    /// tanpa collider. PlayerMovement menjalankan pemain tepat di garis itu, jadi tidak ada sentakan, celah 1 tile di kaki tangga,
    /// atau anak tangga tak terlihat yang menahan peluru dan pandangan musuh. Posisi dalam koordinat dunia.
    /// </summary>
    public class StairSlope : MonoBehaviour
    {
        public static readonly List<StairSlope> All = new List<StairSlope>();

        [Tooltip("Kaki tangga di lantai bawah (dunia)")]
        [SerializeField] Vector2 foot;
        [Tooltip("Ujung atas tangga di lantai atas (dunia)")]
        [SerializeField] Vector2 top;
        [Tooltip("Kaki tangga ada di ujung pijakan (tidak ada lantai di bawah tangga): berjalan ke arah tangga langsung naik, tanpa W")]
        [SerializeField] bool autoBoard;

        [Header("Pagar sisi depan (boleh kosong)")]
        [Tooltip("Digambar di depan pemain hanya selama pemain di tangga. Saat pemain lewat di lantai, pagar ada di belakangnya")]
        [SerializeField] SpriteRenderer frontRail;
        [SerializeField] int riderOrder = 15;
        [SerializeField] int restOrder = -15;

        public Vector2 Foot => foot;
        public Vector2 Top => top;
        public bool AutoBoard => autoBoard;
        /// <summary>Arah naik: 1 ke kanan, −1 ke kiri.</summary>
        public int Direction => top.x >= foot.x ? 1 : -1;
        /// <summary>Panjang mendatar tangga, tile.</summary>
        public float Run => Mathf.Abs(top.x - foot.x);
        /// <summary>Bagian mendatar dari kecepatan sepanjang tangga.</summary>
        public float Cos => Run / Mathf.Max(0.01f, Vector2.Distance(foot, top));

        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);

        /// <summary>Jarak mendatar dari kaki tangga ke arah naik (kurang dari 0 = belum sampai kaki, lebih dari Run = lantai atas).</summary>
        public float Along(float x) => (x - foot.x) * Direction;

        /// <summary>Tinggi permukaan tangga di x (dunia). Di luar tangga = tinggi lantai bawah atau lantai atas.</summary>
        public float SurfaceY(float x) => Mathf.Lerp(foot.y, top.y, Mathf.InverseLerp(foot.x, top.x, x));

        /// <summary>Pemain mulai atau selesai berjalan di tangga ini.</summary>
        public void SetRider(bool on)
        {
            if (frontRail != null) frontRail.sortingOrder = on ? riderOrder : restOrder;
        }
    }
}
