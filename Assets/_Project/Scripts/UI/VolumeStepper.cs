using System;
using UnityEngine;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Baris volume gaya desain Pengaturan (12 Desember 2026): tombol − dan +, bar beruas, dan angka 0–100.
    /// Satu ruas = satu langkah.
    /// </summary>
    public class VolumeStepper : MonoBehaviour
    {
        [SerializeField] Button minusButton;
        [SerializeField] Button plusButton;
        [SerializeField] SegmentBar bar;
        [SerializeField] Text valueText;
        [Tooltip("Jumlah ruas = jumlah langkah dari 0 sampai 100")]
        [Min(1)] [SerializeField] int steps = 10;

        float value;

        public float Value => value;
        public Button Minus => minusButton;
        public event Action<float> Changed;

        void Awake()
        {
            minusButton.onClick.AddListener(() => Step(-1));
            plusButton.onClick.AddListener(() => Step(1));
        }

        void Step(int dir)
        {
            float next = Mathf.Clamp01(Mathf.Round(value * steps + dir) / steps);
            if (Mathf.Approximately(next, value)) return;
            SetValueWithoutNotify(next);
            Changed?.Invoke(value);
        }

        public void SetValueWithoutNotify(float v)
        {
            value = Mathf.Clamp01(v);
            bar.Set(value * steps, steps, steps);
            valueText.text = Mathf.RoundToInt(value * 100f).ToString();
            minusButton.interactable = value > 0f;
            plusButton.interactable = value < 1f;
        }
    }
}
