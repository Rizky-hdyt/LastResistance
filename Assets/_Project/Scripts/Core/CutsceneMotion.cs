using UnityEngine;

namespace LastResistance.Core
{
    /// <summary>
    /// Gerak lapisan gambar cutscene (hanya tampilan): parallax terhadap kamera, bergeser, berdenyut, berputar,
    /// cincin yang membesar lalu pudar (gelombang kejut, gelombang suara), bingkai animasi, getaran, kedip, dan
    /// lampu yang berkedip lalu padam. Waktu dihitung sejak panel tampil.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class CutsceneMotion : MonoBehaviour
    {
        [Tooltip("Ikut gerak kamera: 0 = diam di dunia (paling dekat), 1 = menempel kamera (paling jauh)")]
        [Range(0f, 1f)] public float follow;
        [Tooltip("Gerak tetap, tile/detik")]
        public Vector2 velocity;
        [Header("Denyut")]
        public float pulseScale;
        public float pulseAlpha;
        public float pulseSpeed = 1f;
        [Header("Putar")]
        public float rotateSpeed;
        [Header("Cincin membesar (detik per putaran, 0 = mati)")]
        public float ringPeriod;
        public float ringStartScale = 0.2f;
        public float ringEndScale = 2f;
        public float ringDelay;
        [Header("Bingkai animasi")]
        public Sprite[] frames;
        public float fps = 8f;
        [Header("Getar dan kedip")]
        public float jitter;
        public float blinkPeriod;
        [Tooltip("Lampu berkedip lalu padam pada detik ini (0 = tidak)")]
        public float dieAt;

        SpriteRenderer sr;
        Transform cam;
        Vector3 basePos, camStart, baseScale;
        Color baseColor;
        float t0;

        void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
            basePos = transform.position; baseScale = transform.localScale; baseColor = sr.color;
        }

        void OnEnable()
        {
            if (sr == null) Awake();
            cam = Camera.main != null ? Camera.main.transform : null;
            camStart = cam != null ? cam.position : Vector3.zero;
            t0 = Time.time;
            transform.position = basePos; transform.localScale = baseScale; sr.color = baseColor; sr.enabled = true;
        }

        void LateUpdate()
        {
            float t = Time.time - t0;
            Vector3 camDelta = cam != null ? cam.position - camStart : Vector3.zero;
            Vector3 pos = basePos + new Vector3(camDelta.x, camDelta.y, 0f) * follow + (Vector3)(velocity * t);
            if (jitter > 0f) pos += new Vector3(Mathf.PerlinNoise(t * 9f, 0f) - 0.5f, 0f, 0f) * jitter;
            transform.position = pos;

            float scale = 1f; float alpha = baseColor.a;
            if (pulseScale != 0f || pulseAlpha != 0f)
            {
                float s = Mathf.Sin(t * pulseSpeed * Mathf.PI * 2f);
                scale += s * pulseScale; alpha *= 1f - pulseAlpha * (0.5f + 0.5f * s);
            }
            if (ringPeriod > 0f)
            {
                float k = t < ringDelay ? -1f : ((t - ringDelay) % ringPeriod) / ringPeriod;
                if (k < 0f) alpha = 0f;
                else { scale = Mathf.Lerp(ringStartScale, ringEndScale, 1f - (1f - k) * (1f - k)); alpha *= 1f - k; }
            }
            transform.localScale = baseScale * scale;
            if (rotateSpeed != 0f) transform.rotation = Quaternion.Euler(0f, 0f, t * rotateSpeed);
            if (frames != null && frames.Length > 0) sr.sprite = frames[(int)(t * fps) % frames.Length];
            if (blinkPeriod > 0f && (t % blinkPeriod) > blinkPeriod * 0.5f) alpha = 0f;
            if (dieAt > 0f)
            {
                if (t > dieAt) alpha = 0f;
                else if (t > dieAt - 0.6f && Mathf.PerlinNoise(t * 25f, 3f) > 0.5f) alpha *= 0.15f;   // berkedip sebelum padam
            }
            sr.color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);
        }
    }
}
