using UnityEngine;

namespace LastResistance.Core
{
    /// <summary>
    /// Pembatas puncak di keluaran suara akhir, dipasang GameAudio pada AudioListener. Saat banyak suara berbunyi bersamaan
    /// (tembakan, geraman, ledakan, musik boss), puncaknya dilengkungkan halus alih-alih terpotong kasar.
    /// </summary>
    [RequireComponent(typeof(AudioListener))]
    public class OutputLimiter : MonoBehaviour
    {
        const float Knee = 0.6f; // di bawah ini suara tidak diubah sama sekali

        // Dipanggil Unity di thread audio untuk setiap potongan keluaran.
        void OnAudioFilterRead(float[] data, int channels)
        {
            for (int i = 0; i < data.Length; i++)
            {
                float a = System.Math.Abs(data[i]);
                if (a <= Knee) continue;
                float y = Knee + (1f - Knee) * (float)System.Math.Tanh((a - Knee) / (1f - Knee));
                data[i] = data[i] < 0f ? -y : y;
            }
        }
    }
}
