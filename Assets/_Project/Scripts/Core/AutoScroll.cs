using UnityEngine;

namespace LastResistance.Core
{
    /// <summary>
    /// Menggeser objek terus-menerus (kamera Main Menu, kabut). Dengan <see cref="wrapWidth"/> &gt; 0 posisi kembali
    /// setelah satu lebar, cocok untuk lapisan yang punya salinan berdampingan.
    /// </summary>
    public class AutoScroll : MonoBehaviour
    {
        [Tooltip("Kecepatan geser, tile/detik (usulan)")]
        [SerializeField] float speed = 0.6f;
        [SerializeField] float wrapWidth;

        Vector3 start;

        void Start() => start = transform.position;

        void Update()
        {
            float offset = Time.unscaledTime * speed;
            if (wrapWidth > 0f) offset = Mathf.Repeat(offset, wrapWidth);
            transform.position = start + new Vector3(offset, 0f, 0f);
        }
    }
}
