using UnityEngine;
using UnityEngine.InputSystem;

namespace LastResistance.Player
{
    /// <summary>
    /// Arah hadap (GDD A.4, revisi 26 Nov 2026): saat bergerak menghadap arah gerak; saat diam,
    /// menembak, atau melee menghadap ke sisi kursor. Membalik objek visual, bukan root.
    /// </summary>
    public class PlayerFacing : MonoBehaviour
    {
        [Tooltip("Objek visual yang dibalik (sprite)")]
        [SerializeField] Transform visual;

        InputAction aimAction;
        InputAction moveAction;
        Camera cam;
        float faceCursorUntil = float.NegativeInfinity;
        bool forceCursor;

        /// <summary>1 = menghadap kanan, -1 = menghadap kiri.</summary>
        public int Direction { get; private set; } = 1;

        /// <summary>Posisi kursor di dunia game.</summary>
        public Vector2 CursorWorldPosition { get; private set; }

        /// <summary>Sisi kursor relatif terhadap karakter: 1 kanan, -1 kiri.</summary>
        public int CursorSide { get; private set; } = 1;

        void Awake()
        {
            aimAction = InputSystem.actions.FindAction("Gameplay/Aim", true);
            moveAction = InputSystem.actions.FindAction("Gameplay/Move", true);
        }

        /// <summary>Menghadap kursor selama <paramref name="seconds"/> detik ke depan (dipanggil saat menembak atau melee).</summary>
        public void FaceCursorFor(float seconds)
        {
            faceCursorUntil = Mathf.Max(faceCursorUntil, Time.time + seconds);
            Direction = CursorSide;
            Apply();
        }

        /// <summary>Paksa menghadap kursor selama <paramref name="on"/> true (misalnya tombol tembak ditahan).</summary>
        public void SetForceCursor(bool on) => forceCursor = on;

        /// <summary>Arah hadap dikunci (misalnya selama animasi mati dan bangun), kursor tidak membalik badan.</summary>
        public bool Frozen { get; set; }

        void Update()
        {
            if (cam == null) cam = Camera.main;
            if (cam == null) return;

            Vector2 screen = aimAction.ReadValue<Vector2>();
            Vector3 world = cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -cam.transform.position.z));
            CursorWorldPosition = world;
            float dx = world.x - transform.position.x;
            if (dx > 0f) CursorSide = 1;
            else if (dx < 0f) CursorSide = -1;

            if (Frozen) return;

            float move = moveAction.ReadValue<float>();
            bool attacking = forceCursor || Time.time < faceCursorUntil;
            if (!attacking && Mathf.Abs(move) > 0.01f) Direction = move > 0f ? 1 : -1;
            else Direction = CursorSide;

            Apply();
        }

        void Apply()
        {
            if (visual == null) return;
            Vector3 s = visual.localScale;
            s.x = Mathf.Abs(s.x) * Direction;
            visual.localScale = s;
        }
    }
}
