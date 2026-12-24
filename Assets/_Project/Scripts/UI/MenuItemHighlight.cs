using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Sorotan pilihan menu gaya desain Main Menu (12 Desember 2026): pilihan yang terpilih mendapat pita terang, panah
    /// oranye, dan huruf oranye. Arahkan mouse = memilih, jadi mouse dan keyboard (W/S, Enter) memakai sorotan yang sama.
    /// Kartu map juga naik sedikit saat terpilih (desain "Pilih map").
    /// </summary>
    [RequireComponent(typeof(Selectable))]
    public class MenuItemHighlight : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler, IPointerMoveHandler
    {
        [Tooltip("Pita terang dan panah, tampil saat terpilih")]
        [SerializeField] GameObject highlight;
        [SerializeField] Text label;
        [SerializeField] Color normalColor = new Color32(0xF4, 0xE9, 0xD8, 0xFF);
        [SerializeField] Color selectedColor = new Color32(0xF5, 0xB0, 0x41, 0xFF);
        [Tooltip("Geseran saat terpilih, piksel (0 = tetap di tempat)")]
        [SerializeField] Vector2 selectedOffset;

        bool raised;

        void OnEnable() => Apply(EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject);
        void OnDisable() => Apply(false);

        public void OnSelect(BaseEventData e) => Apply(true);
        public void OnDeselect(BaseEventData e) => Apply(false);

        public void OnPointerEnter(PointerEventData e) => SelectThis();

        // Kursor sudah di atas tombol ini lalu pilihan dipindah dengan keyboard: gerakan mouse berikutnya memilihnya lagi.
        public void OnPointerMove(PointerEventData e) => SelectThis();

        void SelectThis()
        {
            var es = EventSystem.current;
            if (es != null && es.currentSelectedGameObject != gameObject && GetComponent<Selectable>().IsInteractable()) es.SetSelectedGameObject(gameObject);
        }

        void Apply(bool on)
        {
            if (highlight != null) highlight.SetActive(on);
            if (label != null) label.color = on ? selectedColor : normalColor;
            if (on == raised) return;
            raised = on;
            ((RectTransform)transform).anchoredPosition += on ? selectedOffset : -selectedOffset;
        }
    }
}
