using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Lampu alarm map yang berdenyut atau berkedip teratur (25 Desember 2026, usulan tampilan). Kecerahannya bertingkat supaya tetap
    /// terlihat seperti pixel art. Hanya tampilan.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class PulseGlow : MonoBehaviour
    {
        [Tooltip("Lama satu denyut, detik")]
        [Min(0.1f)] [SerializeField] float period = 1.8f;
        [Tooltip("Kecerahan paling redup, bagian dari kecerahan penuh")]
        [Range(0f, 1f)] [SerializeField] float low;
        [Tooltip("Geser waktu denyut supaya lampu yang berdampingan tidak bersamaan, 0–1")]
        [Range(0f, 1f)] [SerializeField] float phase;
        [Tooltip("Menyala-padam langsung, tidak meredup pelan")]
        [SerializeField] bool blink;
        [Range(2, 8)] [SerializeField] int steps = 5;

        SpriteRenderer sr;
        float full;

        void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
            full = sr.color.a;
        }

        void Update()
        {
            float t = Mathf.Repeat(Time.time / period + phase, 1f);
            float k = blink ? (t < 0.5f ? 1f : 0f) : Mathf.Round((0.5f - 0.5f * Mathf.Cos(t * Mathf.PI * 2f)) * steps) / steps;
            var c = sr.color;
            c.a = full * Mathf.Lerp(low, 1f, k);
            sr.color = c;
        }
    }
}
