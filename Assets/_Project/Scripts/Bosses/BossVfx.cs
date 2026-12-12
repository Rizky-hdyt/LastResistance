using UnityEngine;

namespace LastResistance.Bosses
{
    /// <summary>
    /// Efek sekali tampil (percikan, debu hantaman, ledakan spora, genangan): memutar frame lalu, untuk efek 1 frame,
    /// sedikit membesar dan memudar (saran README sprite pack), kemudian hilang.
    /// </summary>
    public class BossVfx : MonoBehaviour
    {
        [SerializeField] SpriteRenderer sprite;
        [SerializeField] Sprite[] frames;
        [Min(1f)] [SerializeField] float fps = 12f;
        [Tooltip("Lama tampil, detik")]
        [Min(0.05f)] [SerializeField] float lifetime = 0.5f;
        [Tooltip("Membesar sebesar ini di akhir (1 = tetap)")]
        [Min(0f)] [SerializeField] float growTo = 1.15f;
        [Tooltip("Bagian akhir lifetime yang dipakai untuk memudar (0..1)")]
        [Range(0f, 1f)] [SerializeField] float fadePortion = 0.6f;

        float t0;
        Vector3 baseScale;

        void Start()
        {
            t0 = Time.time;
            baseScale = sprite.transform.localScale;
            if (frames != null && frames.Length > 0) sprite.sprite = frames[0];
        }

        void Update()
        {
            float t = Time.time - t0;
            float k = Mathf.Clamp01(t / lifetime);
            if (frames != null && frames.Length > 1) sprite.sprite = frames[Mathf.Min(frames.Length - 1, Mathf.FloorToInt(t * fps))];
            sprite.transform.localScale = baseScale * Mathf.Lerp(1f, growTo, k);
            var c = sprite.color;
            c.a = fadePortion <= 0f ? 1f : Mathf.Clamp01((1f - k) / fadePortion);
            sprite.color = c;
            if (k >= 1f) Destroy(gameObject);
        }
    }
}
