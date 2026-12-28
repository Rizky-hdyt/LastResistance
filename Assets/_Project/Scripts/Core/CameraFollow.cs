using LastResistance.Player;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LastResistance.Core
{
    /// <summary>
    /// Kamera mengikuti pemain secara horizontal dan vertikal (GDD 2, arah gerak dan kamera), menyusul dengan halus (25 Desember 2026).
    /// Bisa dibatasi ke area level agar ruang kosong di luar level tidak terlihat.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    [DefaultExecutionOrder(50)] // setelah pemain, sebelum latar parallax dan gambar pemain
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] Transform target;

        [Header("Batas area level (koordinat dunia, tile)")]
        [SerializeField] bool useBounds;
        [SerializeField] Vector2 boundsMin;
        [SerializeField] Vector2 boundsMax;

        [Header("Gerak halus (25 Desember 2026, usulan)")]
        [Tooltip("Waktu menyusul pemain secara mendatar, detik. 0 = menempel persis")]
        [Min(0f)] [SerializeField] float smoothX = 0.1f;
        [Tooltip("Waktu menyusul pemain secara tegak, detik")]
        [Min(0f)] [SerializeField] float smoothY = 0.16f;
        [Tooltip("Waktu menyusul pemain yang sedang jatuh, detik (lebih cepat supaya tempat mendarat terlihat)")]
        [Min(0f)] [SerializeField] float smoothFall = 0.07f;
        [Tooltip("Lompatan sampai setinggi ini dari pijakan terakhir tidak diikuti kamera, tile (sedikit di atas tinggi lompat maksimal)")]
        [Min(0f)] [SerializeField] float jumpHold = 3.2f;
        [Tooltip("Pemain berpindah lebih jauh dari ini dalam satu frame (respawn, pintu): kamera langsung ikut, tile")]
        [Min(0.1f)] [SerializeField] float snapDistance = 3f;
        [Tooltip("Tujuan kamera lebih jauh dari ini (bagian map lain): kamera langsung pindah, tidak meluncur, tile")]
        [Min(0.1f)] [SerializeField] float cutDistance = 14f;

        Camera cam;
        PixelPerfectCamera pixels;
        PlayerMovement player;
        Transform tracked;       // target yang sedang diikuti; berganti = kamera langsung di tempatnya
        Vector2 lastTarget, goal, spot, speed; // posisi target dan tujuan di frame sebelumnya, kamera tanpa guncangan, lajunya
        float holdY;             // tinggi pijakan terakhir

        /// <summary>Lebar satu piksel layar, tile (1/32 dibagi pembesaran layar). 0 = tanpa kamera pixel perfect.</summary>
        public float Pixel => pixels != null && pixels.isActiveAndEnabled && pixels.pixelRatio > 0 ? 1f / (pixels.assetsPPU * pixels.pixelRatio) : 0f;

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
            pixels = GetComponent<PixelPerfectCamera>();
        }

        void LateUpdate()
        {
            if (target == null) return;
            Vector2 p = target.position;
            // Ukuran kamera berubah selama animasi pembuka level, jadi saat itu kamera tidak menyusul pelan-pelan.
            bool snap = tracked != target || LevelIntro.Active || (p - lastTarget).magnitude > snapDistance;
            if (tracked != target) { tracked = target; player = target.GetComponent<PlayerMovement>(); }
            lastTarget = p;
            if (snap) holdY = p.y;

            // Kamera diam secara tegak selama lompatan biasa, supaya map tidak naik turun setiap kali melompat.
            bool jumping = player != null && !player.OnFloor && !player.IsClimbing && p.y > holdY && p.y < holdY + jumpHold;
            if (!jumping) holdY = p.y > holdY + jumpHold ? p.y - jumpHold : p.y;
            float x = p.x, y = holdY;

            if (useBounds)
            {
                float halfH = cam.orthographicSize;
                float halfW = halfH * cam.aspect;
                x = ClampAxis(x, boundsMin.x + halfW, boundsMax.x - halfW);
                y = ClampAxis(y, boundsMin.y + halfH, boundsMax.y - halfH);
            }

            float dt = Time.deltaTime;
            if (snap || (new Vector2(x, y) - spot).magnitude > cutDistance) { spot = goal = new Vector2(x, y); speed = Vector2.zero; }
            else if (dt > 0f)
            {
                bool falling = player != null && !player.OnFloor && player.Velocity.y < 0f && y < spot.y;
                spot.x = Follow(spot.x, goal.x, x, ref speed.x, smoothX, dt);
                spot.y = Follow(spot.y, goal.y, y, ref speed.y, falling ? smoothFall : smoothY, dt);
                goal = new Vector2(x, y);
            }
            x = spot.x;
            y = spot.y;

            // Guncangan singkat (hantaman boss, tabrakan), meredup sampai habis. Dibulatkan ke piksel (1/32 tile).
            if (Time.time < shakeUntil)
            {
                float k = (shakeUntil - Time.time) / Mathf.Max(0.01f, shakeDuration);
                x += Mathf.Round(Random.Range(-1f, 1f) * shakeAmplitude * k * 32f) / 32f;
                y += Mathf.Round(Random.Range(-1f, 1f) * shakeAmplitude * k * 32f) / 32f;
            }

            // Kamera selalu di kisi piksel layar, jadi map bergeser utuh. Gambar pemain dibulatkan terhadap kamera oleh PlayerVisual.
            float pixel = Pixel;
            if (pixel > 0f) { x = Mathf.Round(x / pixel) * pixel; y = Mathf.Round(y / pixel) * pixel; }
            transform.position = new Vector3(x, y, transform.position.z);
        }

        // Pegas teredam kritis yang dihitung persis untuk tujuan yang bergerak lurus dari "from" ke "to" selama frame ini. Hasilnya sama
        // di frame rate berapa pun: saat berlari tetap jarak tertinggalnya tetap (Mathf.SmoothDamp berubah-ubah mengikuti lama frame),
        // dan saat pemain berhenti kamera merapat tanpa kelewatan.
        static float Follow(float at, float from, float to, ref float velocity, float time, float dt)
        {
            if (time <= 0f) { velocity = 0f; return to; }
            float w = 2f / time, v = (to - from) / dt, lag = 2f * v / w;
            float e = at - from + lag, k = velocity - v + w * e, fade = Mathf.Exp(-w * dt), next = e + k * dt;
            velocity = v + (k - w * next) * fade;
            return to - lag + next * fade;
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
