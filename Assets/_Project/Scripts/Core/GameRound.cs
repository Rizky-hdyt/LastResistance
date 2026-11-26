using UnityEngine;

namespace LastResistance.Core
{
    /// <summary>
    /// Pembulatan angka gameplay (Tabel Data: "dibulatkan ke bilangan bulat terdekat").
    /// Mathf.RoundToInt membulatkan .5 ke bilangan genap (16,5 → 16); di sini .5 selalu ke atas (16,5 → 17).
    /// </summary>
    public static class GameRound
    {
        public static int ToInt(float value) => Mathf.FloorToInt(value + 0.5f);
    }
}
