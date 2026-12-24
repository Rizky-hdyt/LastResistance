using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Tutup tombol gaya HUD kit ("ESC JEDA", "R ISI ULANG"): huruf tombol diambil dari binding action sekarang, jadi ikut
    /// berubah setelah tombol diganti di Settings (GDD 6.8). Lebar tutup tombol dan letak label menyesuaikan panjang huruf.
    /// </summary>
    public class HudKeyHint : MonoBehaviour
    {
        [Tooltip("Nama action, misalnya Gameplay/Reload atau System/Pause")]
        [SerializeField] string action = "Gameplay/Reload";
        [SerializeField] RectTransform keyCap;
        [SerializeField] Text keyText;
        [Tooltip("Label di kanan tutup tombol (opsional)")]
        [SerializeField] RectTransform label;
        [Tooltip("Ruang kosong di kiri dan kanan huruf tombol, piksel")]
        [Min(0)] [SerializeField] int padding = 3;
        [Tooltip("Jarak tutup tombol ke label, piksel")]
        [Min(0)] [SerializeField] int labelGap = 4;
        [Tooltip("Lebar nama tombol paling panjang, piksel. Nama yang lebih panjang dipendekkan (0 = tanpa batas)")]
        [Min(0)] [SerializeField] int maxKeyWidth;

        InputAction input;
        string shown;
        float nextCheck;

        void OnEnable()
        {
            if (input == null && InputSystem.actions != null) input = InputSystem.actions.FindAction(action);
            nextCheck = 0f;
        }

        void Update()
        {
            if (Time.unscaledTime < nextCheck || input == null) return;
            nextCheck = Time.unscaledTime + 0.5f; // cukup sesekali; binding jarang berubah
            string key = KeyNames.Fit(keyText.font, KeyNames.First(input), maxKeyWidth);
            if (key == shown) return;
            shown = key;
            keyText.text = key;
            if (keyCap == null) return; // hanya huruf (pojok slot HUD)
            float w = KeyNames.CapWidth(keyText.font, key, padding);
            keyCap.sizeDelta = new Vector2(w, keyCap.sizeDelta.y);
            if (label != null) label.anchoredPosition = new Vector2(keyCap.anchoredPosition.x + w + labelGap, label.anchoredPosition.y);
        }
    }
}
