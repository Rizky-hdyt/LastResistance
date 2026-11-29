using LastResistance.Core;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Pintu arena boss (GDD 2, 9.5): barikade masuk yang tertutup saat Boss Battle dimulai, atau rolling door pintu keluar
    /// yang baru terangkat setelah peti persediaan dibuka. Tampilan menggulung (skala Y dari pivot) dan collider ikut aktif.
    /// </summary>
    public class ArenaGate : MonoBehaviour
    {
        [Tooltip("Gambar pintu. Pivot di tepi yang diam (barikade: bawah, rolling door: atas)")]
        [SerializeField] Transform visual;
        [Tooltip("Collider yang menahan pemain dan boss saat tertutup")]
        [SerializeField] Collider2D blocker;
        [SerializeField] bool startClosed;
        [Tooltip("Lama membuka/menutup, detik (usulan tampilan)")]
        [Min(0.01f)] [SerializeField] float moveTime = 0.6f;
        [Tooltip("Skala Y saat terbuka (rolling door tersisa sedikit di atas)")]
        [Range(0f, 1f)] [SerializeField] float openScale = 0f;

        float from, to, t0;
        public bool IsClosed { get; private set; }

        void Awake() => Set(startClosed, true);

        public void Set(bool closed, bool instant = false)
        {
            IsClosed = closed;
            blocker.enabled = closed;
            from = visual.localScale.y;
            to = closed ? 1f : openScale;
            t0 = instant ? -999f : Time.time;
            if (!instant) GameAudio.Play(SfxId.DoorOpen);
            Apply(instant ? 1f : 0f);
        }

        void Update()
        {
            float k = Mathf.Clamp01((Time.time - t0) / moveTime);
            if (k < 1f || visual.localScale.y != to) Apply(k);
        }

        void Apply(float k)
        {
            var s = visual.localScale;
            s.y = Mathf.Lerp(from, to, k * k * (3f - 2f * k));
            visual.localScale = s;
            visual.gameObject.SetActive(s.y > 0.01f);
        }
    }
}
