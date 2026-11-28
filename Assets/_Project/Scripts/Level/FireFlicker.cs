using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LastResistance.Level
{
    /// <summary>
    /// Api unggun dekorasi kamp pengungsian (S0): bingkai nyala api berganti, dan cahaya 2D bergoyang seperti api
    /// sungguhan. Hanya tampilan, tidak memengaruhi gameplay.
    /// </summary>
    public class FireFlicker : MonoBehaviour
    {
        [SerializeField] SpriteRenderer flame;
        [SerializeField] Sprite[] frames;
        [Tooltip("Bingkai per detik (usulan tampilan)")]
        [SerializeField] float fps = 10f;
        [SerializeField] Light2D fireLight;

        float baseIntensity, baseRadius;

        void Start()
        {
            if (fireLight != null) { baseIntensity = fireLight.intensity; baseRadius = fireLight.pointLightOuterRadius; }
        }

        void Update()
        {
            float t = Time.time;
            if (frames != null && frames.Length > 0) flame.sprite = frames[(int)(t * fps) % frames.Length];
            if (fireLight == null) return;
            float n = Mathf.PerlinNoise(t * 3.1f, 0.37f) * 0.6f + Mathf.PerlinNoise(t * 9.7f, 2.1f) * 0.4f; // goyangan api
            fireLight.intensity = baseIntensity * (0.75f + 0.5f * n);
            fireLight.pointLightOuterRadius = baseRadius * (0.92f + 0.16f * n);
        }
    }
}
