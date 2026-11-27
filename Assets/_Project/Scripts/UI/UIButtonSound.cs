using LastResistance.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>Suara hover dan klik tombol (GDD 8.3 UI).</summary>
    [RequireComponent(typeof(Selectable))]
    public class UIButtonSound : MonoBehaviour, IPointerEnterHandler, ISelectHandler
    {
        Selectable selectable;
        float lastHover;

        void Awake()
        {
            selectable = GetComponent<Selectable>();
            if (selectable is Button b) b.onClick.AddListener(() => GameAudio.Play(SfxId.UiClick));
            if (selectable is Toggle t) t.onValueChanged.AddListener(_ => GameAudio.Play(SfxId.UiClick));
        }

        public void OnPointerEnter(PointerEventData eventData) => Hover();
        public void OnSelect(BaseEventData eventData) => Hover();

        void Hover()
        {
            if (!selectable.IsInteractable() || Time.unscaledTime - lastHover < 0.05f) return;
            lastHover = Time.unscaledTime;
            GameAudio.Play(SfxId.UiHover);
        }
    }
}
