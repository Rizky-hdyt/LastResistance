using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Papan neon yang korslet (25 Desember 2026, usulan tampilan): menyala, lalu sesekali berkedip cepat beberapa kali. Huruf menyala sudah
    /// ada di gambar map; <see cref="off"/> menutupinya dengan warna padam.
    /// </summary>
    public class NeonFlicker : MonoBehaviour
    {
        [Tooltip("Huruf warna padam, tampil hanya saat neon mati")]
        [SerializeField] SpriteRenderer off;
        [Tooltip("Cahaya di sekitar huruf, tampil hanya saat neon menyala")]
        [SerializeField] SpriteRenderer glow;
        [Tooltip("Lama menyala di antara dua gangguan, detik (paling singkat, paling lama)")]
        [SerializeField] Vector2 steady = new Vector2(1.5f, 6f);
        [Tooltip("Lama satu kedipan, detik (paling singkat, paling lama)")]
        [SerializeField] Vector2 flick = new Vector2(0.04f, 0.14f);
        [Min(1)] [SerializeField] int maxBlinks = 4;

        System.Random random;
        float nextAt;
        int flips;

        void OnEnable()
        {
            random = new System.Random(Mathf.RoundToInt(transform.position.x * 53f));
            flips = 0;
            Show(true);
            nextAt = Time.time + Pick(steady);
        }

        float Pick(Vector2 range) => Mathf.Lerp(range.x, range.y, (float)random.NextDouble());

        void Update()
        {
            if (Time.time < nextAt) return;
            if (flips == 0) flips = random.Next(1, maxBlinks + 1) * 2; // selalu berakhir menyala
            flips--;
            Show(flips % 2 == 0);
            nextAt = Time.time + Pick(flips == 0 ? steady : flick);
        }

        void Show(bool on)
        {
            if (off != null) off.enabled = !on;
            if (glow != null) glow.enabled = on;
        }
    }
}
