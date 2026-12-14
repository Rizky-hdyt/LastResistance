using LastResistance.Player;
using UnityEngine;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Crosshair di posisi mouse selama gameplay (revisi 14 Desember 2026, GDD A.4). Kursor sistem disembunyikan selama
    /// crosshair tampil, dan muncul lagi saat menu terbuka (jeda, pengaturan, inventory, hasil area, game over), saat jendela
    /// game tidak aktif, atau setelah membidik dengan keyboard (J) sampai mouse digerakkan lagi.
    /// </summary>
    public class Crosshair : MonoBehaviour
    {
        [SerializeField] Image image;
        [Tooltip("Arah hadap pemain (mode bidik mouse/keyboard). Kosong = dicari saat mulai")]
        [SerializeField] PlayerFacing facing;
        [Tooltip("Panel menu: selama salah satu aktif, crosshair disembunyikan dan kursor sistem tampil")]
        [SerializeField] GameObject[] menus;

        Canvas canvas;

        void Awake() => canvas = GetComponentInParent<Canvas>();

        void LateUpdate() // sesudah PlayerFacing membaca posisi kursor frame ini
        {
            if (facing == null) facing = FindAnyObjectByType<PlayerFacing>();
            bool show = facing != null && facing.isActiveAndEnabled && facing.MouseAiming && Application.isFocused
                        && Time.timeScale > 0f && !InventoryPanel.IsOpen && !AnyMenuOpen();
            image.enabled = show;
            Cursor.visible = !show;
            if (!show) return;
            // Titik tengah crosshair (ukuran ganjil) di tengah piksel kanvas yang ditunjuk mouse, agar garisnya tetap tajam.
            float scale = canvas != null && canvas.scaleFactor > 0f ? canvas.scaleFactor : 1f;
            Vector2 p = facing.CursorScreenPosition;
            image.rectTransform.position = new Vector3((Mathf.Floor(p.x / scale) + 0.5f) * scale, (Mathf.Floor(p.y / scale) + 0.5f) * scale, 0f);
        }

        bool AnyMenuOpen()
        {
            if (menus == null) return false;
            foreach (var m in menus) if (m != null && m.activeInHierarchy) return true;
            return false;
        }

        void OnDisable() => Cursor.visible = true;
    }
}
