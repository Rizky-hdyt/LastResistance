using LastResistance.Core;
using LastResistance.Health;
using LastResistance.Lives;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Aliran listrik (GDD 5.3, Tabel Data 8): genangan atau kabel putus. Ada yang aktif terus dan ada yang berselang
    /// (aktif 2 s, mati 2 s, memercik 0,5 s sebagai tanda). Mengurangi HP sebesar damage sentuhan area dan mendorong pemain
    /// (kebal 1 detik mencegah damage beruntun). Sebagian bisa dimatikan lewat tuas (GDD 5.3); kondisinya mengikuti
    /// checkpoint saat respawn (GDD A.8).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class ElectricHazard : MonoBehaviour, ICheckpointState, IPuzzleSwitchable, IHazardState
    {
        [SerializeField] HazardData data;
        [Tooltip("Berselang (aktif/mati bergantian). False = aktif terus")]
        [SerializeField] bool intermittent;
        [Tooltip("Geser fase berselang, detik (agar beberapa kabel tidak menyala bersamaan)")]
        [SerializeField] float phaseOffset;
        [Tooltip("Gambar listrik menyala")]
        [SerializeField] SpriteRenderer[] arcs;
        [Tooltip("Gambar percikan tanda sebelum aktif")]
        [SerializeField] SpriteRenderer[] sparks;

        bool disabledByPuzzle, savedDisabled;

        public bool IsActive { get; private set; }
        public bool IsWarning { get; private set; }

        /// <summary>Dimatikan tuas (GDD 5.3). Tetap mati sampai respawn ke checkpoint sebelum tuas ditarik.</summary>
        public void SetDisabled(bool off) => disabledByPuzzle = off;

        void Update()
        {
            if (disabledByPuzzle) { IsActive = IsWarning = false; Apply(); return; }
            if (!intermittent) { IsActive = true; IsWarning = false; Apply(); return; }
            float cycle = data.electricOnTime + data.electricOffTime;
            float t = Mathf.Repeat(Time.time + phaseOffset, cycle);
            IsActive = t < data.electricOnTime;
            IsWarning = !IsActive && t >= cycle - data.electricWarnTime;
            Apply();
        }

        void Apply()
        {
            float flicker = 0.75f + 0.25f * Mathf.PingPong(Time.time * 18f, 1f);
            foreach (var a in arcs) if (a != null) { a.enabled = IsActive; a.color = new Color(1f, 1f, 1f, flicker); }
            foreach (var s in sparks) if (s != null) s.enabled = IsWarning && Mathf.PingPong(Time.time * 12f, 1f) > 0.4f;
        }

        void OnTriggerStay2D(Collider2D other)
        {
            if (!IsActive || AreaContext.Current == null) return;
            var health = other.GetComponentInParent<PlayerHealth>();
            if (health == null) return;
            health.TakeDamage(GameRound.ToInt(AreaContext.Current.Data.touchDamage * data.electricDamageMultiplier), transform.position);
        }

        public void SaveState() => savedDisabled = disabledByPuzzle;
        public void RestoreState() => disabledByPuzzle = savedDisabled;
    }
}
