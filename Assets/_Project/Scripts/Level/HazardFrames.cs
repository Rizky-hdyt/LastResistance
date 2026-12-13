using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Animasi sprite bahaya berselang dari paket ruang rahasia (kabel memercik, semburan uap, tetesan racun, pagar listrik):
    /// frame aman, tanda, dan bahaya dipilih dari kondisi <see cref="ElectricHazard"/> atau <see cref="GasHazard"/>.
    /// Waktu nyala/mati tetap dari HazardData (Tabel Data 8), bukan dari gambar.
    /// </summary>
    public class HazardFrames : MonoBehaviour
    {
        [Tooltip("ElectricHazard atau GasHazard")]
        [SerializeField] MonoBehaviour hazard;
        [SerializeField] SpriteRenderer target;
        [SerializeField] Sprite[] idleFrames;
        [SerializeField] Sprite[] warningFrames;
        [SerializeField] Sprite[] activeFrames;
        [Min(0.1f)] [SerializeField] float fps = 10f;

        void Update()
        {
            if (!(hazard is IHazardState state) || target == null) return;
            var set = state.IsActive ? activeFrames : state.IsWarning && warningFrames.Length > 0 ? warningFrames : idleFrames;
            if (set == null || set.Length == 0) return;
            target.sprite = set[Mathf.FloorToInt(Time.time * fps) % set.Length];
        }
    }
}
