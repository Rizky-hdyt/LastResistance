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
            if (sprite != null) icon.rectTransform.sizeDelta = sprite.rect.size; // 1 piksel sprite = 1 unit UI (layar 640 × 360)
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
