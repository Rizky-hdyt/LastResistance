using LastResistance.Core;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LastResistance.Level
{
    /// <summary>
    /// Pintu gedung tempat Soldier bantuan keluar (GDD 5.1, Level Design Document 1.2a S5). Saat dipakai, pintu terbuka:
    /// bagian dalam gelap dengan cahaya lampu dari dalam gedung yang jatuh ke tanah, berbunyi, lalu Soldier melangkah keluar
    /// dari kegelapan (Soldier.BeginEmerge). Pintu menutup lagi setelah tidak dipakai sebentar.
    /// </summary>
    public class ReinforcementDoor : MonoBehaviour
    {
        [Tooltip("Bagian dalam pintu yang terbuka (gelap, ada cahaya dari dalam)")]
        [SerializeField] SpriteRenderer openOverlay;
        [Tooltip("Cahaya dari dalam gedung yang jatuh ke tanah di depan pintu")]
        [SerializeField] SpriteRenderer lightSpill;
        [Tooltip("Cahaya 2D merah-jingga dari dalam gedung yang menerangi Soldier yang keluar")]
        [SerializeField] Light2D doorLight;
        [Min(0f)] [SerializeField] float lightIntensity = 1.6f;
        [Tooltip("Titik kaki Soldier bantuan saat mulai keluar (tengah pintu)")]
        [SerializeField] Transform spawnPoint;
        [Tooltip("Lama pintu membuka/menutup, detik (usulan)")]
        [Min(0.01f)] [SerializeField] float fadeTime = 0.3f;
        [Tooltip("Pintu menutup setelah tidak dipakai selama ini, detik (usulan)")]
        [Min(0f)] [SerializeField] float closeDelay = 1.6f;

        float openUntil = -1f;
        float amount;

        public Vector2 SpawnPoint => spawnPoint.position;
        public bool IsOpen => amount >= 0.99f;
        public float OpenAmount => amount;

        void Awake() => Apply();

        /// <summary>Buka (atau tahan terbuka) pintu. Bunyi pintu hanya saat mulai membuka.</summary>
        public void Open()
        {
            if (amount <= 0.01f && Time.time >= openUntil) GameAudio.Play(SfxId.DoorOpen);
            openUntil = Time.time + closeDelay;
        }

        public void CloseNow()
        {
            openUntil = -1f;
            amount = 0f;
            Apply();
        }

        void Update()
        {
            float target = Time.time < openUntil ? 1f : 0f;
            if (Mathf.Approximately(amount, target) && target == 0f) return;
            amount = Mathf.MoveTowards(amount, target, Time.deltaTime / fadeTime);
            Apply();
        }

        void Apply()
        {
            if (openOverlay != null)
            {
                openOverlay.enabled = amount > 0f;
                openOverlay.color = new Color(1f, 1f, 1f, amount);
            }
            float flicker = 0.85f + 0.15f * Mathf.PerlinNoise(Time.time * 6f, 0.3f); // lampu di dalam gedung berkedip pelan
            if (lightSpill != null)
            {
                lightSpill.enabled = amount > 0f;
                lightSpill.color = new Color(1f, 1f, 1f, amount * flicker);
            }
            if (doorLight != null)
            {
                doorLight.enabled = amount > 0f;
                doorLight.intensity = lightIntensity * amount * flicker;
            }
        }

        void OnDrawGizmos()
        {
            if (spawnPoint == null) return;
            Gizmos.color = new Color(1f, 0.6f, 0.2f);
            Gizmos.DrawWireCube(spawnPoint.position + Vector3.up, new Vector3(1f, 2f, 0f));
        }
    }
}
