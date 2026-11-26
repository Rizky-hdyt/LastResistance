using LastResistance.Combat;
using UnityEngine;

namespace LastResistance.Weapons
{
    /// <summary>
    /// Peluru lurus: bergerak dengan kecepatan tetap, berhenti saat mengenai tanah/musuh atau mencapai jangkauan.
    /// Memakai raycast per frame agar peluru cepat tidak menembus dinding tipis.
    /// </summary>
    public class Projectile : MonoBehaviour
    {
        Vector2 direction;
        float speed;
        float remaining;
        int damage;
        LayerMask mask;

        public void Launch(Vector2 dir, float speedTilesPerSecond, float range, int dmg, LayerMask hitMask)
        {
            direction = dir.normalized;
            speed = speedTilesPerSecond;
            remaining = range;
            damage = dmg;
            mask = hitMask;
            transform.right = direction;
        }

        void Update()
        {
            float step = Mathf.Min(speed * Time.deltaTime, remaining);
            var hit = Physics2D.Raycast(transform.position, direction, step, mask);
            if (hit.collider != null)
            {
                var target = hit.collider.GetComponentInParent<IDamageable>();
                if (target != null) target.TakeHit(damage, transform.position, HitKind.Ranged);
                else LastResistance.Core.GameAudio.Play(LastResistance.Core.SfxId.BulletHit); // kena tanah/dinding
                Destroy(gameObject);
                return;
            }
            transform.position += (Vector3)(direction * step);
            remaining -= step;
            if (remaining <= 0f) Destroy(gameObject);
        }
    }
}
