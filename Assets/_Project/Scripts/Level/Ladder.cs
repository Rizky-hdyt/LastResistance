using System.Collections.Generic;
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

        BoxCollider2D area;

        public Bounds Bounds => area.bounds;
        public float CenterX => area.bounds.center.x;
        public float Top => area.bounds.max.y;
        public float Bottom => area.bounds.min.y;

        void Awake()
        {
            area = GetComponent<BoxCollider2D>();
            area.isTrigger = true;
        }

        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);

        /// <summary>Tangga di depan pemain: tengah badan dalam lebar tangga (± <paramref name="reach"/>), kaki di antara
        /// dasar dan puncak tangga (berdiri di puncak juga dihitung, untuk turun).</summary>
        public static Ladder Find(Bounds player, float reach)
        {
            Ladder best = null;
            float bestDx = float.MaxValue;
            foreach (var l in All)
            {
                var b = l.Bounds;
                float dx = Mathf.Abs(player.center.x - b.center.x);
                if (dx > b.extents.x + reach) continue;
                float feet = player.min.y;
                if (feet < b.min.y - 0.1f || feet > b.max.y + 0.15f) continue;
                if (dx < bestDx) { bestDx = dx; best = l; }
            }
            return best;
        }
    }
}
