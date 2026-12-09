using LastResistance.Core;
using LastResistance.Health;
using UnityEngine;

namespace LastResistance.Enemies
{
    /// <summary>
    /// Granat Soldier granat (GDD 5.1, Tabel Data 6): terbang melengkung ke posisi pemain saat dilempar, meledak saat
    /// menyentuh tanah dengan damage area. Titik merah di tanah menandai tempat jatuhnya selama granat terbang.
    /// </summary>
    public class EnemyGrenade : MonoBehaviour
    {
        [SerializeField] SpriteRenderer marker;
        [SerializeField] GameObject explosionPrefab;

        Vector2 velocity;
        float gravity, radius;
        int damage;
        LayerMask groundMask;
        bool done;

        /// <summary>Lempar dari posisi ini ke <paramref name="target"/> (sudah dibatasi jarak terjauh) dalam <paramref name="flightTime"/> detik.</summary>
        public void Launch(Vector2 target, float flightTime, float gravityTiles, float radiusTiles, int dmg, LayerMask ground)
        {
            gravity = gravityTiles; radius = radiusTiles; damage = dmg; groundMask = ground;
            Vector2 from = transform.position;
            float t = Mathf.Max(0.1f, flightTime);
            velocity = new Vector2((target.x - from.x) / t, (target.y - from.y + 0.5f * gravity * t * t) / t);
            if (marker != null)
            {
                marker.transform.SetParent(null, true);
                marker.transform.position = target;
            }
        }

        void Update()
        {
            if (done) return;
            if (marker != null) marker.color = new Color(1f, 0.2f, 0.15f, 0.5f + 0.5f * Mathf.PingPong(Time.time * 8f, 1f));
            float dt = Time.deltaTime;
            Vector2 p = transform.position;
            Vector2 step = velocity * dt;
            velocity.y -= gravity * dt;
            var hit = Physics2D.Raycast(p, step.normalized, step.magnitude + 0.05f, groundMask);
            if (hit.collider != null && velocity.y < 0f) { transform.position = hit.point; Explode(); return; }
            transform.position = p + step;
            transform.Rotate(0f, 0f, -600f * dt);
            if (transform.position.y < -20f) Explode();
        }

        void Explode()
        {
            done = true;
            Vector2 at = transform.position;
            var player = FindAnyObjectByType<PlayerHealth>();
            if (player != null && Vector2.Distance(at, (Vector2)player.transform.position) <= radius + 0.5f) player.TakeDamage(damage, at);
            if (explosionPrefab != null) Instantiate(explosionPrefab, at, Quaternion.identity);
            GameAudio.Play(SfxId.GrenadeExplode);
            if (marker != null) Destroy(marker.gameObject);
            Destroy(gameObject);
        }
    }
}
