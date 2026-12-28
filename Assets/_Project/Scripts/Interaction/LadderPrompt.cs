using LastResistance.Player;
using UnityEngine;

namespace LastResistance.Interaction
{
    /// <summary>
    /// Penanda tombol tangga (GDD 6.5, 25 Desember 2026, usulan): tutup tombol W muncul saat pemain berdiri di kaki tangga, dan S saat ia
    /// berdiri di ujung atasnya. Mengalah pada penanda [E] supaya dua penanda tidak bertumpuk.
    /// </summary>
    public class LadderPrompt : MonoBehaviour
    {
        [SerializeField] PlayerMovement movement;
        [SerializeField] PlayerInteractor interactor;
        [SerializeField] GameObject up;
        [SerializeField] GameObject down;
        [Tooltip("Tinggi penanda di atas telapak kaki pemain, tile")]
        [SerializeField] float height = 2.3f;

        void LateUpdate()
        {
            bool show = movement.CanUseLadder(out float x, out bool climbUp) && (interactor == null || interactor.Current == null);
            if (up.activeSelf != (show && climbUp)) up.SetActive(show && climbUp);
            if (down.activeSelf != (show && !climbUp)) down.SetActive(show && !climbUp);
            if (!show) return;
            // Kisi piksel gambar (1/32 tile), jadi hurufnya tidak bergetar.
            var place = new Vector3(Mathf.Round(x * 32f) / 32f, Mathf.Round((movement.Feet + height) * 32f) / 32f, 0f);
            (climbUp ? up : down).transform.position = place;
        }
    }
}
