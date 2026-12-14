using UnityEngine;
using UnityEngine.InputSystem;

namespace LastResistance.Player
{
    /// <summary>
    /// Arah hadap (GDD A.4). Revisi 14 Desember 2026: selama membidik dengan mouse, badan selalu menghadap sisi crosshair,
    /// juga saat bergerak (lari mundur bila arah gerak berlawanan). Setelah menembak dengan keyboard (J) sampai mouse digerakkan
    /// lagi: menghadap arah gerak, dan saat diam tetap pada arah terakhir. Membalik objek visual, bukan root.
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

        /// <summary>Posisi kursor di layar (piksel), sumber yang sama dengan arah bidik (dipakai crosshair).</summary>
        public Vector2 CursorScreenPosition { get; private set; }

        /// <summary>Posisi kursor di dunia game.</summary>
        public Vector2 CursorWorldPosition { get; private set; }

        /// <summary>Sisi kursor relatif terhadap karakter: 1 kanan, -1 kiri.</summary>
        public int CursorSide { get; private set; } = 1;

        /// <summary>Pemain membidik dengan mouse: crosshair tampil dan badan serta pose bidik mengikuti crosshair. Mati setelah
        /// tembakan keyboard (<see cref="UseKeyboardAim"/>), hidup lagi begitu mouse digerakkan atau diklik.</summary>
        public bool MouseAiming { get; private set; } = true;

        /// <summary>Tembakan keyboard (J): arah bidik dari W/S dan arah hadap, bukan dari crosshair.</summary>
        public void UseKeyboardAim() => MouseAiming = false;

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
            CursorScreenPosition = screen;
            Vector3 world = cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -cam.transform.position.z));
            CursorWorldPosition = world;
            float dx = world.x - transform.position.x;
            if (dx > 0f) CursorSide = 1;
            else if (dx < 0f) CursorSide = -1;

            var mouse = Mouse.current;
            if (mouse != null && (mouse.delta.ReadValue().sqrMagnitude > 0.25f || mouse.leftButton.wasPressedThisFrame
                                  || mouse.rightButton.wasPressedThisFrame)) MouseAiming = true;

            if (Frozen) return;

            float move = moveAction.ReadValue<float>();
            bool attacking = forceCursor || Time.time < faceCursorUntil;
            if (MouseAiming || attacking) Direction = CursorSide;
            else if (Mathf.Abs(move) > 0.01f) Direction = move > 0f ? 1 : -1;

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
