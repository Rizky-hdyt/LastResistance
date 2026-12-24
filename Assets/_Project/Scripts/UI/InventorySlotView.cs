using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Satu kotak di panel Inventory (GDD 6.6): ikon item atau senjata dan jumlahnya. Klik memilih kotak, drag keluar
    /// panel membuang isinya. Logika ada di <see cref="InventoryPanel"/>.
    /// </summary>
    public class InventorySlotView : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public enum SlotKind { Melee, Ranged, Storage, Key }

        [SerializeField] Image icon;
        [SerializeField] Text count;
        [Tooltip("Bingkai yang menyala saat kotak dipilih")]
        [SerializeField] Image selection;

        InventoryPanel panel;

        public SlotKind Kind { get; private set; }
        public int Index { get; private set; }

        public void Bind(InventoryPanel owner, SlotKind kind, int index)
        {
            panel = owner;
            Kind = kind;
            Index = index;
        }

        public void Show(Sprite sprite, string amount, bool selected)
        {
            icon.enabled = sprite != null;
            icon.sprite = sprite;
            if (sprite != null)
            {
                // 1 piksel sprite = 1 unit UI (layar 640 × 360). Ikon berukuran ganjil digeser setengah agar tetap tepat di piksel.
                Vector2 size = sprite.rect.size, slot = ((RectTransform)transform).rect.size;
                icon.rectTransform.sizeDelta = size;
                icon.rectTransform.anchoredPosition = new Vector2(Mathf.Abs(slot.x - size.x) % 2f, Mathf.Abs(slot.y - size.y) % 2f) * 0.5f;
            }
            count.text = amount;
            selection.enabled = selected;
        }

        public void OnPointerClick(PointerEventData e)
        {
            if (e.button == PointerEventData.InputButton.Left) panel.Select(this);
            else if (e.button == PointerEventData.InputButton.Right) panel.UseItem(this); // klik kanan medkit: pakai
        }

        public void OnBeginDrag(PointerEventData e) => panel.BeginDrag(this, e);
        public void OnDrag(PointerEventData e) => panel.Drag(e);
        public void OnEndDrag(PointerEventData e) => panel.EndDrag(this, e);
    }
}
