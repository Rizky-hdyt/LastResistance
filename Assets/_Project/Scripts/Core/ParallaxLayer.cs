using UnityEngine;

namespace LastResistance.Core
{
    /// <summary>
    /// Lapisan latar parallax (Art &amp; Audio Guide 5: latar parallax per area). Lapisan bergerak lebih lambat
    /// dari kamera; tiga salinan berdampingan diulang agar latar tidak habis di level yang panjang.
    /// </summary>
    [DefaultExecutionOrder(100)] // setelah kamera bergerak di frame yang sama
    public class ParallaxLayer : MonoBehaviour
    {
        [Tooltip("0 = diam di dunia (sejajar level), 1 = menempel di kamera. Lapisan jauh mendekati 1")]
        [Range(0f, 1f)] [SerializeField] float factorX = 0.8f;
        [Range(0f, 1f)] [SerializeField] float factorY = 0.8f;
        [Tooltip("Lebar satu salinan gambar, unit")]
        [SerializeField] float width = 52.25f;

        Transform cam;
        Vector3 startPos;
        Vector3 camStart;

        void Start()
        {
            cam = Camera.main.transform;
            startPos = transform.position;
            camStart = cam.position;
        }

        void LateUpdate()
        {
            Vector3 d = cam.position - camStart;
            float x = startPos.x + d.x * factorX;
            float y = startPos.y + d.y * factorY;

            // Geser salinan ketika kamera melewati satu lebar gambar relatif terhadap lapisan.
            float relative = cam.position.x - x;
            if (relative > width * 0.5f) startPos.x += width;
            else if (relative < -width * 0.5f) startPos.x -= width;

            transform.position = new Vector3(startPos.x + d.x * factorX, y, transform.position.z);
        }
    }
}
