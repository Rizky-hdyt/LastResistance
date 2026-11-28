using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LastResistance.Core
{
    /// <summary>
    /// Animasi efek sekali main (misalnya ledakan granat, GDD 7.4): bingkai sprite berganti dengan kecepatan tetap,
    /// cahaya 2D opsional meredup, lalu objek dihapus.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpriteFlipbook : MonoBehaviour
    {
        [SerializeField] Sprite[] frames;
        [Min(1f)] [SerializeField] float fps = 14f;
        [Tooltip("Cahaya kilatan yang meredup selama animasi (opsional)")]
        [SerializeField] Light2D flash;
        [SerializeField] bool destroyWhenDone = true;

        SpriteRenderer sr;
        float t0, flashBase;

        void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
            t0 = Time.time;
            if (flash != null) flashBase = flash.intensity;
            if (frames.Length > 0) sr.sprite = frames[0];
        }

        void Update()
        {
            float t = (Time.time - t0) * fps;
            int i = Mathf.FloorToInt(t);
            if (i >= frames.Length)
            {
                if (destroyWhenDone) Destroy(gameObject);
                else enabled = false;
                return;
            }
            sr.sprite = frames[i];
            if (flash != null) flash.intensity = flashBase * Mathf.Clamp01(1f - t / frames.Length);
        }
    }
}
