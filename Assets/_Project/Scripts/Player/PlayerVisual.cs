using LastResistance.Core;
using UnityEngine;

namespace LastResistance.Player
{
    /// <summary>
    /// Letak gambar pemain terhadap badan fisiknya (25 Desember 2026, usulan). Letaknya di layar dibulatkan ke piksel dan hanya berubah
    /// kalau selisihnya lebih dari 3/4 piksel, jadi saat berlari bersama kamera gambarnya benar-benar diam di layar (tidak bergetar).
    /// Telapak kaki tepat di lantai, dan saat memanjat gambarnya digeser supaya kedua tangan tepat di tiang tangga.
    /// </summary>
    [DefaultExecutionOrder(100)] // setelah CameraFollow
    public class PlayerVisual : MonoBehaviour
    {
        [SerializeField] PlayerMovement movement;
        [Tooltip("Gambar badan (yang dibalik saat menghadap kiri)")]
        [SerializeField] Transform body;
        [Tooltip("Objek lain yang menempel di pemain: bilah isi ulang dan bilah medkit")]
        [SerializeField] Transform[] attached = new Transform[0];
        [Tooltip("Geseran gambar saat memanjat, piksel (gambar panjat condong ke kanan)")]
        [SerializeField] float climbShift = -3.5f;
        [Tooltip("Celah fisika antara badan dan lantai yang ditutup, tile")]
        [Min(0f)] [SerializeField] float floorGap = 0.0155f;

        CameraFollow cam;
        Vector2 bodyRest, held;
        Vector2[] rest;

        void Awake()
        {
            bodyRest = body.localPosition;
            rest = new Vector2[attached.Length];
            for (int i = 0; i < attached.Length; i++) rest[i] = attached[i].localPosition;
        }

        void Start() => cam = FindAnyObjectByType<CameraFollow>();

        void LateUpdate()
        {
            Vector2 root = transform.position, place = root + bodyRest + Vector2.down * floorGap;
            if (movement.IsClimbing) place.x += climbShift / 32f * Mathf.Sign(body.localScale.x);
            Vector2 shown = place;
            float pixel = cam != null ? cam.Pixel : 0f;
            if (pixel > 0f)
            {
                Vector2 at = cam.transform.position;
                held.x = Hold(held.x, place.x - at.x, pixel);
                held.y = Hold(held.y, place.y - at.y, pixel);
                shown = at + held;
            }
            body.position = new Vector3(shown.x, shown.y, body.position.z);
            for (int i = 0; i < attached.Length; i++) attached[i].localPosition = rest[i] + shown - place;
        }

        static float Hold(float current, float value, float pixel) =>
            Mathf.Abs(value - current) < pixel * 0.75f ? current : Mathf.Round(value / pixel) * pixel;
    }
}
