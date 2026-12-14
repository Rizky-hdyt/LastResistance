using System.Collections.Generic;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Tangga miring (map revisi, 14 Desember 2026): lereng satu arah (EdgeCollider2D + PlatformEffector2D) yang bisa dijalani
    /// naik turun tanpa melompat. Lereng mulai 1 tile di atas lantai agar lantai di bawah tangga tetap bisa dilewati; di kaki
    /// tangga pemain menekan W (aksi Panjat) untuk langsung naik ke lereng, atau melompat ke lereng. Posisi dalam koordinat dunia.
    /// </summary>
    public class StairSlope : MonoBehaviour
    {
        public static readonly List<StairSlope> All = new List<StairSlope>();

        [Tooltip("Kaki tangga di lantai bawah (dunia)")]
        [SerializeField] Vector2 foot;
        [Tooltip("Ujung bawah lereng yang bisa diinjak (1 tile di atas lantai)")]
        [SerializeField] Vector2 start;
        [Tooltip("Ujung atas tangga di lantai atas")]
        [SerializeField] Vector2 top;

        public Vector2 Foot => foot;
        public Vector2 Start => start;
        public Vector2 Top => top;
        /// <summary>Arah naik: 1 ke kanan, −1 ke kiri.</summary>
        public int Direction => top.x >= foot.x ? 1 : -1;

        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);

        /// <summary>Tinggi permukaan lereng di x (dunia), dibatasi ke ujung lereng.</summary>
        public float SurfaceY(float x) => Mathf.Lerp(foot.y, top.y, Mathf.Clamp01(Mathf.InverseLerp(foot.x, top.x, x)));

        /// <summary>Tangga yang kakinya dekat kaki pemain: lantai sama (±0,3 tile) dan jarak mendatar ke kaki tangga paling jauh
        /// <paramref name="reach"/>, di sisi bawah lereng (belum melewati ujung bawah lereng).</summary>
        public static StairSlope FindFoot(Vector2 feet, float reach)
        {
            foreach (var s in All)
            {
                if (Mathf.Abs(feet.y - s.foot.y) > 0.3f) continue;
                float along = (feet.x - s.foot.x) * s.Direction;          // >0 = ke arah naik
                float startAlong = (s.start.x - s.foot.x) * s.Direction;
                if (along >= -reach && along <= startAlong + 0.2f) return s;
            }
            return null;
        }
    }
}
