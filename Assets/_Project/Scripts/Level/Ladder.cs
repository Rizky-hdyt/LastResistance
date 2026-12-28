using System.Collections.Generic;
using LastResistance.Interaction;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Tangga panjat (GDD 4.1, 6.1, revisi 13 Desember 2026): area trigger setinggi tangga. Pemain di depan tangga menekan
    /// W untuk naik atau S untuk turun (dari atas tangga juga bisa turun). Puncak tangga = tepi atas collider; pijakan di
    /// puncak berasal dari platform map. Logika memanjat ada di PlayerMovement.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class Ladder : MonoBehaviour
    {
        public static readonly List<Ladder> All = new List<Ladder>();

        [Tooltip("Pintu yang langsung dipakai saat pemain memanjat sampai ujung atas, misalnya palka (25 Desember 2026). Kosong = " +
                 "tangga biasa")]
        [SerializeField] Interactable topExit;
        [Tooltip("Jarak kaki dari puncak tangga saat pintu itu dipakai, tile")]
        [Min(0f)] [SerializeField] float topExitDrop = 2.5f;

        BoxCollider2D area;
        bool landingKnown;
        float landingY, landingX;

        public Bounds Bounds => area.bounds;
        public float CenterX => area.bounds.center.x;
        public float Top => area.bounds.max.y;
        public float Bottom => area.bounds.min.y;
        public Interactable TopExit => topExit;
        /// <summary>Tinggi kaki saat pintu di ujung atas dipakai.</summary>
        public float TopExitFeet => Top - topExitDrop;

        void Awake()
        {
            area = GetComponent<BoxCollider2D>();
            area.isTrigger = true;
        }

        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);

        /// <summary>Pijakan di puncak tangga (bisa beberapa piksel di bawah ujung tangga, atau di sampingnya) dan tempat berdiri di sana.
        /// Tanpa pijakan, puncaknya ujung tangga itu sendiri.</summary>
        public void Landing(LayerMask ground, out float y, out float x)
        {
            if (!landingKnown)
            {
                landingKnown = true;
                var hit = Physics2D.Raycast(new Vector2(CenterX, Top + 0.6f), Vector2.down, 1.2f, ground);
                if (hit.collider == null)
                {
                    float side = Bounds.extents.x + 0.5f;
                    var left = Physics2D.Raycast(new Vector2(CenterX - side, Top + 0.3f), Vector2.down, 1.1f, ground);
                    var right = Physics2D.Raycast(new Vector2(CenterX + side, Top + 0.3f), Vector2.down, 1.1f, ground);
                    hit = right.collider == null || (left.collider != null && left.point.y > right.point.y) ? left : right;
                }
                landingY = hit.collider != null ? hit.point.y : Top;
                landingX = CenterX;
                if (hit.collider != null)
                {
                    var floor = hit.collider.bounds;
                    landingX = floor.size.x > 1f ? Mathf.Clamp(CenterX, floor.min.x + 0.5f, floor.max.x - 0.5f) : floor.center.x;
                }
            }
            y = landingY;
            x = landingX;
        }

        /// <summary>Tangga di depan pemain: tengah badan dalam lebar tangga (± <paramref name="reach"/>), kaki di antara dasar dan puncak
        /// tangga. Berdiri di pijakan puncaknya juga dihitung (untuk turun), walau pijakan itu ada di samping tangga.</summary>
        public static Ladder Find(Vector2 feet, float reach, LayerMask ground)
        {
            Ladder best = null;
            float bestDx = float.MaxValue;
            foreach (var l in All)
            {
                var b = l.Bounds;
                if (feet.y < b.min.y - 0.15f || feet.y > b.max.y + 0.1f || Mathf.Abs(feet.x - b.center.x) > b.extents.x + 2f) continue;
                float dx = Mathf.Abs(feet.x - b.center.x);
                if (dx > b.extents.x + reach)
                {
                    l.Landing(ground, out float y, out float x);
                    if (Mathf.Abs(feet.y - y) > 0.1f || Mathf.Abs(feet.x - x) > reach) continue;
                }
                if (dx < bestDx) { bestDx = dx; best = l; }
            }
            return best;
        }
    }
}
