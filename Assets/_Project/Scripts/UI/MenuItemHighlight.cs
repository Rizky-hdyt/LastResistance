using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Sorotan pilihan menu gaya desain Main Menu (12 Desember 2026): pilihan yang terpilih mendapat pita terang, panah
    /// oranye, dan huruf oranye. Arahkan mouse = memilih, jadi mouse dan keyboard (W/S, Enter) memakai sorotan yang sama.
    /// </summary>
    [RequireComponent(typeof(Selectable))]
    public class MenuItemHighlight : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler
    {
        [Tooltip("Pita terang dan panah, tampil saat terpilih")]
        [SerializeField] GameObject highlight;
        [SerializeField] Text label;
        [SerializeField] Color normalColor = new Color32(0xF4, 0xE9, 0xD8, 0xFF);
        [SerializeField] Color selectedColor = new Color32(0xF5, 0xB0, 0x41, 0xFF);

        void OnEnable() => Apply(EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject);
        void OnDisable() => Apply(false);

        public void OnSelect(BaseEventData e) => Apply(true);
        public void OnDeselect(BaseEventData e) => Apply(false);

        public void OnPointerEnter(PointerEventData e)
        {
            if (EventSystem.current != null && GetComponent<Selectable>().interactable) EventSystem.current.SetSelectedGameObject(gameObject);
        }

        void Apply(bool on)
        {
            if (highlight != null) highlight.SetActive(on);
            if (label != null) label.color = on ? selectedColor : normalColor;
        }
    }
}
