using UnityEngine;
using UnityEngine.InputSystem;

namespace LastResistance.Player
{
    /// <summary>
    /// Karakter otomatis menghadap ke sisi kursor (GDD A.4): kursor di belakang karakter membuatnya berbalik.
    /// Membalik objek visual, bukan root, agar collider dan anak fisika tidak ikut terbalik.
    /// </summary>
    public class PlayerFacing : MonoBehaviour
    {
        [Tooltip("Objek visual yang dibalik (sprite placeholder)")]
        [SerializeField] Transform visual;

        InputAction aimAction;
        Camera cam;

        /// <summary>1 = menghadap kanan, -1 = menghadap kiri.</summary>
        public int Direction { get; private set; } = 1;

        /// <summary>Posisi kursor di dunia game.</summary>
        public Vector2 CursorWorldPosition { get; private set; }

        void Awake()
        {
            aimAction = InputSystem.actions.FindAction("Gameplay/Aim", true);
        }

        void Update()
        {
            if (cam == null) cam = Camera.main;
            if (cam == null) return;

            Vector2 screen = aimAction.ReadValue<Vector2>();
            Vector3 world = cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -cam.transform.position.z));
            CursorWorldPosition = world;

            float dx = world.x - transform.position.x;
            if (dx > 0f) Direction = 1;
            else if (dx < 0f) Direction = -1;

            if (visual != null)
            {
                Vector3 s = visual.localScale;
                s.x = Mathf.Abs(s.x) * Direction;
                visual.localScale = s;
            }
        }
    }
}
