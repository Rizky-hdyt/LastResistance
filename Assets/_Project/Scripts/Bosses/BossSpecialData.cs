using UnityEngine;

namespace LastResistance.Bosses
{
    /// <summary>Angka yang sama untuk serangan khusus semua boss area (GDD A.1 revisi 24 Desember 2026, Tabel Data 7).</summary>
    public abstract class BossSpecialData : ScriptableObject
    {
        [Tooltip("Fase pertama serangan khusus dipakai. Keputusan 17 Desember 2026: fase 2")]
        [Range(1, 3)] public int fromPhase = 2;
        [Tooltip("Peluang memakai serangan khusus tiap giliran menyerang, kecuali tepat setelah serangan khusus lain. USULAN: 0,65")]
        [Range(0f, 1f)] public float chance = 0.65f;
    }
}
