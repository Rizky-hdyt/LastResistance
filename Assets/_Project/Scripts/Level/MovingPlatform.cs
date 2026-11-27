using LastResistance.Lives;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Platform bergerak (GDD 5.3): bolak-balik di jalur tetap dari titik awal ke <see cref="travel"/>, berhenti sejenak
    /// di setiap ujung, tidak melukai. Pemain yang berdiri di atasnya ikut terbawa (PlayerMovement membaca
    /// <see cref="Velocity"/>). Saat respawn kembali ke kondisi awal (GDD 5.3: rintangan kembali ke kondisi awal).
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class MovingPlatform : MonoBehaviour, ICheckpointState
    {
        [SerializeField] MovingPlatformData data;
        [Tooltip("Jarak dari titik awal ke ujung lain, tile")]
        [SerializeField] Vector2 travel = new Vector2(4f, 0f);

        Rigidbody2D body;
        Vector2 start;
        float t;            // 0 = titik awal, 1 = ujung lain
        int dir = 1;
        float pauseUntil;

        /// <summary>Kecepatan platform pada langkah fisika terakhir, tile/detik.</summary>
        public Vector2 Velocity { get; private set; }

        void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            start = body.position;
            pauseUntil = Time.time + data.endPause;
        }

        void FixedUpdate()
        {
            if (Time.time < pauseUntil) { Velocity = Vector2.zero; return; }
            float length = travel.magnitude;
            t += dir * data.speed * Time.fixedDeltaTime / length;
            if (t >= 1f || t <= 0f)
            {
                t = Mathf.Clamp01(t);
                dir = -dir;
                pauseUntil = Time.time + data.endPause;
            }
            Vector2 next = start + travel * t;
            Velocity = (next - body.position) / Time.fixedDeltaTime;
            body.MovePosition(next);
        }

        public void SaveState() { }

        public void RestoreState()
        {
            t = 0f; dir = 1; Velocity = Vector2.zero;
            body.position = start; transform.position = start;
            pauseUntil = Time.time + data.endPause;
        }
    }
}
