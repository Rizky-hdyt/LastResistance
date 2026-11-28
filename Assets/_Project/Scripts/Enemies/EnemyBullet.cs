using LastResistance.Core;
using LastResistance.Health;
using UnityEngine;

namespace LastResistance.Enemies
{
    /// <summary>
    /// Peluru lurus musuh (Soldier, Tabel Data 6): kecepatan tetap, berhenti saat mengenai tanah/dinding atau pemain, atau
    /// mencapai jangkauan. Damage = damage sentuhan area (GDD 5.1). Memakai raycast per frame agar tidak menembus dinding tipis.
    /// Tidak mengenai musuh lain.
    /// </summary>
    public class EnemyBullet : MonoBehaviour
    {
        Vector2 direction;
        Vector2 source;
        float speed;
        float remaining;
        int damage;
        LayerMask mask;

        /// <param name="sourcePosition">Posisi penembak: pemain terdorong menjauhinya saat terkena.</param>
        public void Launch(Vector2 dir, float speedTilesPerSecond, float range, int dmg, LayerMask hitMask, Vector2 sourcePosition)
        {
            direction = dir.normalized;
            speed = speedTilesPerSecond;
            remaining = range;
            damage = dmg;
            mask = hitMask;
            source = sourcePosition;
            transform.right = direction;
        }

        void Update()
        {
            float step = Mathf.Min(speed * Time.deltaTime, remaining);
            var hit = Physics2D.Raycast(transform.position, direction, step, mask);
            if (hit.collider != null)
            {
                var player = hit.collider.GetComponentInParent<PlayerHealth>();
                if (player != null) player.TakeDamage(damage, source);
                else GameAudio.Play(SfxId.BulletHit); // kena tanah/dinding
                Destroy(gameObject);
                return;
            }
            transform.position += (Vector3)(direction * step);
            remaining -= step;
            if (remaining <= 0f) Destroy(gameObject);
        }
    }
}
