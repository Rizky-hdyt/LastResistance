using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Cahaya api dan listrik dari "objek hidup" map revisi 5 (14 Desember 2026): sprite cahaya yang berkedip halus. Hanya
    /// tampilan. Kecerahan turun naik antara (1 - kedip) dan 1 kali alpha dasar, mengikuti noise agar tiap cahaya berbeda.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class GlowFlicker : MonoBehaviour
    {
        [Tooltip("Besar kedipan, 0–1 (dari objek_hidup.json: api 0,3, jendela 0,25, listrik 0,6)")]
        [Range(0f, 1f)] [SerializeField] float amount = 0.3f;
        [Tooltip("Kecepatan perubahan, siklus per detik")]
        [Min(0.1f)] [SerializeField] float speed = 6f;

        SpriteRenderer sr;
        float baseAlpha, seed;

        void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
            baseAlpha = sr.color.a;
            seed = transform.position.x * 0.37f + transform.position.y * 1.7f;
        }

        void Update()
        {
            float n = Mathf.PerlinNoise(seed, Time.time * speed);
            var c = sr.color;
            c.a = baseAlpha * (1f - amount * n);
            sr.color = c;
        }
    }
}
