using System;
using UnityEngine;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Pilihan dua tombol berdampingan (misalnya Layar PENUH / JENDELA), gaya desain Pengaturan: pilihan aktif berlatar
    /// oranye dengan huruf gelap.
    /// </summary>
    public class OptionSwitch : MonoBehaviour
    {
        [SerializeField] Button onButton;
        [SerializeField] Button offButton;
        [SerializeField] Image onBackground;
        [SerializeField] Image offBackground;
        [SerializeField] Text onLabel;
        [SerializeField] Text offLabel;
        [SerializeField] Sprite activeSprite;
        [SerializeField] Sprite idleSprite;
        [SerializeField] Color activeText = new Color32(0x16, 0x10, 0x24, 0xFF);
        [SerializeField] Color idleText = new Color32(0xB8, 0xA9, 0xD9, 0xFF);

        bool value;

        public bool Value => value;
        public Button OnButton => onButton;
        public event Action<bool> Changed;

        void Awake()
        {
            onButton.onClick.AddListener(() => Pick(true));
            offButton.onClick.AddListener(() => Pick(false));
        }

        void Pick(bool v)
        {
            if (v == value) return;
            SetValueWithoutNotify(v);
            Changed?.Invoke(value);
        }

        public void SetValueWithoutNotify(bool v)
        {
            value = v;
            onBackground.sprite = v ? activeSprite : idleSprite;
            offBackground.sprite = v ? idleSprite : activeSprite;
            onLabel.color = v ? activeText : idleText;
            offLabel.color = v ? idleText : activeText;
        }
    }
}
