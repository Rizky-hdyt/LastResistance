using System.Collections.Generic;
using UnityEngine;

namespace LastResistance.Enemies
{
    /// <summary>
    /// Lapisan menyala di atas sprite musuh (revisi 29 Nov 2026, usulan tampilan): untuk setiap frame animasi ada sprite
    /// glow (bagian merah seperti visor dan lampu armor, ditambah garis tepi tipis) dengan material unlit, jadi tetap terang
    /// di level malam dan musuh mudah terlihat. Frame glow mengikuti frame sprite utama setiap frame.
    /// </summary>
    public class SpriteGlow : MonoBehaviour
    {
        [Tooltip("Sprite utama yang diikuti (frame, tampil/sembunyi, transparansi)")]
        [SerializeField] SpriteRenderer source;
        [Tooltip("Sprite lapisan glow (anak Visual, material unlit)")]
        [SerializeField] SpriteRenderer glow;
        [Tooltip("Frame sprite utama dan frame glow-nya, urutan sama")]
        [SerializeField] Sprite[] frames;
        [SerializeField] Sprite[] glowFrames;
        [Tooltip("Denyut terang glow: kecerahan minimum (0..1) dan kecepatan denyut per detik. Usulan: 0,75 dan 1,6")]
        [Range(0f, 1f)] [SerializeField] float pulseMin = 0.75f;
        [Min(0f)] [SerializeField] float pulseSpeed = 1.6f;

        readonly Dictionary<Sprite, Sprite> map = new Dictionary<Sprite, Sprite>();

        /// <summary>Pengali kecerahan dari pemilik (keluar dari kegelapan pintu, mayat memudar). 0..1.</summary>
        public float Brightness { get; set; } = 1f;

        void Awake()
        {
            for (int i = 0; i < frames.Length && i < glowFrames.Length; i++)
                if (frames[i] != null) map[frames[i]] = glowFrames[i];
        }

        void LateUpdate()
        {
            Sprite g = null;
            bool show = source.enabled && source.sprite != null && map.TryGetValue(source.sprite, out g) && g != null && Brightness > 0.001f;
            glow.enabled = show;
            if (!show) return;
            glow.sprite = g;
            float pulse = Mathf.Lerp(pulseMin, 1f, 0.5f + 0.5f * Mathf.Sin(Time.time * pulseSpeed * Mathf.PI * 2f));
            glow.color = new Color(1f, 1f, 1f, source.color.a * Brightness * pulse);
        }
    }
}
