using LastResistance.Core;
using LastResistance.Health;
using LastResistance.Lives;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Gas beracun (GDD 5.3, Tabel Data 8): kabut yang diam (aktif terus) atau semburan pipa yang berselang (aktif 2 s,
    /// mati 3 s, didahului desis 0,5 s). Mengurangi HP 4 setiap 0,5 s selama pemain berada di dalam gas, tanpa dorongan
    /// dan tanpa kebal 1 detik. Sebagian bisa dimatikan lewat katup (GDD 5.3); kondisinya mengikuti checkpoint (GDD A.8).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class GasHazard : MonoBehaviour, ICheckpointState, IPuzzleSwitchable, IHazardState
    {
        [SerializeField] HazardData data;
        [Tooltip("Semburan berselang. False = kabut diam yang aktif terus")]
        [SerializeField] bool intermittent;
        [SerializeField] float phaseOffset;
        [Tooltip("Gambar gas")]
        [SerializeField] SpriteRenderer[] clouds;
        [Tooltip("Gambar tanda (uap tipis) sebelum menyembur")]
        [SerializeField] SpriteRenderer[] warnings;

        bool disabledByPuzzle, savedDisabled;
        float nextTick;

        public bool IsActive { get; private set; }
        public bool IsWarning { get; private set; }

        public void SetDisabled(bool off) => disabledByPuzzle = off;

        void Update()
        {
            if (disabledByPuzzle) IsActive = IsWarning = false;
            else if (!intermittent) { IsActive = true; IsWarning = false; }
            else
            {
                float cycle = data.gasOnTime + data.gasOffTime;
                float t = Mathf.Repeat(Time.time + phaseOffset, cycle);
                IsActive = t < data.gasOnTime;
                IsWarning = !IsActive && t >= cycle - data.gasWarnTime;
            }
            float wobble = 0.55f + 0.15f * Mathf.Sin(Time.time * 3f + phaseOffset);
            foreach (var c in clouds) if (c != null) { c.enabled = IsActive; var col = c.color; col.a = wobble; c.color = col; }
            foreach (var w in warnings) if (w != null) w.enabled = IsWarning;
        }

        void OnTriggerStay2D(Collider2D other)
        {
            if (!IsActive || Time.time < nextTick) return;
            var health = other.GetComponentInParent<PlayerHealth>();
            if (health == null) return;
            nextTick = Time.time + data.gasTickInterval;
            health.TakeTickDamage(data.gasTickDamage);
        }

        public void SaveState() => savedDisabled = disabledByPuzzle;
        public void RestoreState() => disabledByPuzzle = savedDisabled;
    }
}
