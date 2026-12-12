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
        [Tooltip("Lebar satu huruf font pixel + jarak, piksel")]
        [Min(1)] [SerializeField] int charWidth = 6;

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
            string key = input.GetBindingDisplayString().ToUpperInvariant();
            if (key == shown) return;
            shown = key;
            keyText.text = key;
            float w = key.Length * charWidth + 5;
            keyCap.sizeDelta = new Vector2(w, keyCap.sizeDelta.y);
            if (label != null) label.anchoredPosition = new Vector2(keyCap.anchoredPosition.x + w + 3f, label.anchoredPosition.y);
        }
    }
}
