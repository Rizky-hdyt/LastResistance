using System;
using LastResistance.Core;
using LastResistance.Health;
using UnityEngine;

namespace LastResistance.Bosses
{
    /// <summary>
    /// Bola spora semburan boss Mutant Zombie (usulan, uji coba): terbang melengkung ke posisi pemain saat disembur.
    /// Mengenai pemain → damage; menyentuh tanah atau dinding → pecah dan meninggalkan genangan (hanya tampilan).
    /// Sejak 24 Desember 2026 juga batu dan labu serangan khusus (<see cref="Landed"/> memunculkan pecahan atau ledakannya).
    /// </summary>
    public class BossSpore : MonoBehaviour
    {
        [SerializeField] SpriteRenderer sprite;
        [SerializeField] Sprite[] flyFrames;
        [Min(1f)] [SerializeField] float fps = 12f;
        [Tooltip("Jarak ke badan pemain yang dihitung kena, tile")]
        [Min(0f)] [SerializeField] float hitRadius = 0.5f;
        [SerializeField] BossVfx impactPrefab;
        [Tooltip("Genangan yang tertinggal di tanah (hanya tampilan, opsional)")]
        [SerializeField] BossVfx puddlePrefab;
        [Tooltip("True = sprite diputar mengikuti arah terbang (bola berekor). False = sprite sudah berputar sendiri (batu, labu)")]
        [SerializeField] bool faceFlight = true;
        [SerializeField] SfxId burstSfx = SfxId.GrenadeExplode;

        /// <summary>Pecah: letaknya, dan apakah mengenai lantai (bukan dinding atau pemain).</summary>
        public event Action<Vector2, bool> Landed;

        Vector2 velocity;
        float gravity;
        int damage;
        LayerMask groundMask;
        Collider2D target;
        bool done;
        float t0;
        Collider2D[] startedInside = new Collider2D[0]; // objek tempat bola muncul (boss sedang melewati patung) tidak memecahkannya

        public void Launch(Vector2 targetPos, float flightTime, float gravityTiles, int dmg, LayerMask ground)
        {
            gravity = gravityTiles; damage = dmg; groundMask = ground;
            Vector2 from = transform.position;
            float t = Mathf.Max(0.1f, flightTime);
            velocity = new Vector2((targetPos.x - from.x) / t, (targetPos.y - from.y + 0.5f * gravity * t * t) / t);
            var p = FindAnyObjectByType<PlayerHealth>();
            if (p != null) target = p.GetComponent<Collider2D>();
            t0 = Time.time;
            startedInside = Physics2D.OverlapPointAll(from, ground);
        }

        void Update()
        {
            if (done) return;
            if (flyFrames != null && flyFrames.Length > 0) sprite.sprite = flyFrames[Mathf.FloorToInt((Time.time - t0) * fps) % flyFrames.Length];
            float dt = Time.deltaTime;
            Vector2 p = transform.position;
            Vector2 step = velocity * dt;
            velocity.y -= gravity * dt;
            // Ekor bola mengikuti arah terbang (sprite menghadap kanan).
            if (faceFlight) transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg);

            if (target != null && Vector2.Distance(target.ClosestPoint(p), p) <= hitRadius)
            {
                var h = target.GetComponentInParent<PlayerHealth>();
                if (h != null) h.TakeDamage(damage, p);
                Burst(p, false);
                return;
            }
            foreach (var hit in Physics2D.RaycastAll(p, step.normalized, step.magnitude + 0.05f, groundMask))
            {
                if (System.Array.IndexOf(startedInside, hit.collider) >= 0) continue;
                if (hit.collider.isTrigger || (velocity.y >= 0f && hit.normal.y >= 0.5f)) break;
                Burst(hit.point, hit.normal.y > 0.5f);
                return;
            }
            transform.position = p + step;
            if (transform.position.y < -30f) Destroy(gameObject);
        }

        void Burst(Vector2 at, bool onGround)
        {
            done = true;
            GameAudio.Play(burstSfx);
            if (impactPrefab != null) Instantiate(impactPrefab, at, Quaternion.identity);
            if (onGround && puddlePrefab != null) Instantiate(puddlePrefab, at, Quaternion.identity);
            Landed?.Invoke(onGround ? at : (Vector2)transform.position, onGround); // di dinding: titik sebelum menyentuh, bukan di dalamnya
            Destroy(gameObject);
        }
    }
}
