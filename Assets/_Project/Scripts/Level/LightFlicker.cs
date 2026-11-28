using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Lampu dekorasi gedung rusak (GDD 7.3 Ruined City: lampu jalan yang berkedip). Hanya tampilan, tidak memengaruhi
    /// gameplay. Stabil = menyala dengan sedikit denyut; Berkedip = menyala lalu sesekali padam-nyala cepat;
    /// Sekarat = hampir selalu padam, sesekali menyala sebentar. Jeda acak per lampu (usulan tampilan).
    /// </summary>
    public class LightFlicker : MonoBehaviour
    {
        public enum Mode { Steady, Flicker, Dying }

        [SerializeField] Mode mode = Mode.Flicker;
        [Tooltip("Sprite yang dinyalakan/dipadamkan (cahaya jendela, bohlam, pendar)")]
        [SerializeField] SpriteRenderer[] lights;
        [Tooltip("Sprite yang tampil saat padam (opsional, misalnya bohlam mati)")]
        [SerializeField] SpriteRenderer[] offSprites;
        [Tooltip("Cahaya 2D yang ikut menyala/padam bersama lampu")]
        [SerializeField] Behaviour[] lightComponents;

        float nextEvent;
        int burstLeft;
        bool on = true;
        float baseAlpha = 1f;
        System.Random rng;

        float R(float min, float max) => min + (float)rng.NextDouble() * (max - min);
        int RI(int min, int maxExclusive) => rng.Next(min, maxExclusive);

        void Start()
        {
            // Pengacak sendiri per lampu (tidak mengubah Random global), benih dari posisi agar tiap lampu berbeda.
            rng = new System.Random(Mathf.RoundToInt(transform.position.x * 97f + transform.position.y * 7919f));
            if (lights.Length > 0) baseAlpha = lights[0].color.a;
            on = mode != Mode.Dying;
            nextEvent = Time.time + R(0.5f, 4f);
            Apply();
        }

        void Update()
        {
            float now = Time.time;
            if (mode == Mode.Steady)
            {
                SetAlpha(baseAlpha * (0.92f + 0.08f * Mathf.Sin(now * 3f + transform.position.x)));
                return;
            }
            if (now < nextEvent) return;
            if (burstLeft > 0)
            {
                on = !on; burstLeft--;
                nextEvent = now + R(0.04f, 0.12f);
                if (burstLeft == 0) { on = mode == Mode.Flicker; nextEvent = now + (mode == Mode.Flicker ? R(1.5f, 5f) : R(2f, 6f)); }
            }
            else
            {
                burstLeft = RI(2, 7) * 2 - (mode == Mode.Dying ? 1 : 0);
                on = !on;
                nextEvent = now + R(0.04f, 0.12f);
                if (mode == Mode.Dying && rng.NextDouble() < 0.35) { on = true; burstLeft = 1; nextEvent = now + R(0.3f, 0.9f); } // menyala agak lama
            }
            Apply();
        }

        void Apply()
        {
            foreach (var l in lights) if (l != null) l.enabled = on;
            foreach (var o in offSprites) if (o != null) o.enabled = !on;
            if (lightComponents != null) foreach (var c in lightComponents) if (c != null) c.enabled = on;
        }

        void SetAlpha(float a)
        {
            foreach (var l in lights) { if (l == null) continue; var c = l.color; c.a = a; l.color = c; }
        }
    }
}
