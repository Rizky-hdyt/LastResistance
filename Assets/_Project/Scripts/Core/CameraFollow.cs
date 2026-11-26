using UnityEngine;

namespace LastResistance.Core
{
    /// <summary>
    /// Kamera mengikuti pemain secara horizontal dan vertikal (GDD 2, arah gerak dan kamera).
    /// Batas kamera per segmen dan arena boss ditambahkan saat level dibangun.
    /// </summary>
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] Transform target;

        public Transform Target { get => target; set => target = value; }

        void LateUpdate()
        {
            if (target == null) return;
            Vector3 p = target.position;
            transform.position = new Vector3(p.x, p.y, transform.position.z);
        }
    }
}
