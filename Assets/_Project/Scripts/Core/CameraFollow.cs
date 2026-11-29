using UnityEngine;

namespace LastResistance.Core
{
    /// <summary>
    /// Kamera mengikuti pemain secara horizontal dan vertikal (GDD 2, arah gerak dan kamera).
    /// Bisa dibatasi ke area level agar ruang kosong di luar level tidak terlihat.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] Transform target;

        [Header("Batas area level (koordinat dunia, tile)")]
        [SerializeField] bool useBounds;
        [SerializeField] Vector2 boundsMin;
        [SerializeField] Vector2 boundsMax;

        Camera cam;

        public Transform Target { get => target; set => target = value; }
        public bool UseBounds => useBounds;
        public Vector2 BoundsMin => boundsMin;
        public Vector2 BoundsMax => boundsMax;

        public void SetBounds(Vector2 min, Vector2 max)
        {
            useBounds = true;
            boundsMin = min;
            boundsMax = max;
        }

        void Awake()
        {
            cam = GetComponent<Camera>();
        }

        void LateUpdate()
        {
            if (target == null) return;
            Vector3 p = target.position;
            float x = p.x, y = p.y;

            if (useBounds)
            {
                float halfH = cam.orthographicSize;
                float halfW = halfH * cam.aspect;
                x = ClampAxis(x, boundsMin.x + halfW, boundsMax.x - halfW);
                y = ClampAxis(y, boundsMin.y + halfH, boundsMax.y - halfH);
            }

            // Guncangan singkat (hantaman boss, tabrakan), meredup sampai habis. Dibulatkan ke piksel (1/32 tile).
            if (Time.time < shakeUntil)
            {
                float k = (shakeUntil - Time.time) / Mathf.Max(0.01f, shakeDuration);
                x += Mathf.Round(Random.Range(-1f, 1f) * shakeAmplitude * k * 32f) / 32f;
                y += Mathf.Round(Random.Range(-1f, 1f) * shakeAmplitude * k * 32f) / 32f;
            }

            transform.position = new Vector3(x, y, transform.position.z);
        }

        static float shakeUntil = float.NegativeInfinity, shakeAmplitude, shakeDuration;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetShake() => shakeUntil = float.NegativeInfinity; // Editor tanpa domain reload

        /// <summary>Guncang kamera sebesar <paramref name="amplitude"/> tile selama <paramref name="duration"/> detik (usulan tampilan).</summary>
        public static void Shake(float amplitude, float duration)
        {
            shakeAmplitude = amplitude;
            shakeDuration = duration;
            shakeUntil = Time.time + duration;
        }

        static float ClampAxis(float v, float min, float max)
        {
            // Jika area lebih sempit dari layar, kamera di tengah area.
            return min > max ? (min + max) * 0.5f : Mathf.Clamp(v, min, max);
        }
    }
}
