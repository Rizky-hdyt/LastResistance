using LastResistance.Combat;
using UnityEngine;

namespace LastResistance.Weapons
{
    /// <summary>
    /// Peluru lurus: bergerak dengan kecepatan tetap, berhenti saat mengenai tanah/musuh atau mencapai jangkauan.
    /// Memakai raycast per frame agar peluru cepat tidak menembus dinding tipis. Peluru amunisi khusus membawa efeknya
    /// (GDD 4.1): Amunisi Kejut mendorong musuh biasa yang terkena (<see cref="IKnockback"/>).
    /// </summary>
    public class Projectile : MonoBehaviour
    {
        Vector2 direction;
        float speed;
        float remaining;
        int damage;
        LayerMask mask;
        SpecialAmmoData special;
        bool automatic;

        public void Launch(Vector2 dir, float speedTilesPerSecond, float range, int dmg, LayerMask hitMask)
        {
            direction = dir.normalized;
            speed = speedTilesPerSecond;
            remaining = range;
            damage = dmg;
            mask = hitMask;
            transform.right = direction;
        }

        /// <summary>Peluru amunisi khusus. <paramref name="fromAutomatic"/>: ditembakkan senjata otomatis (rifle).</summary>
        public void SetSpecial(SpecialAmmoData data, bool fromAutomatic)
        {
            special = data;
            automatic = fromAutomatic;
            foreach (var sr in GetComponentsInChildren<SpriteRenderer>()) sr.color = data.tint; // usulan tampilan
        }

        void Update()
        {
            float step = Mathf.Min(speed * Time.deltaTime, remaining);
            var hit = Physics2D.Raycast(transform.position, direction, step, mask);
            if (hit.collider != null)
            {
                var target = hit.collider.GetComponentInParent<IDamageable>();
                if (target != null)
                {
                    target.TakeHit(damage, transform.position, HitKind.Ranged);
                    ApplySpecial(hit.collider);
                }
                else LastResistance.Core.GameAudio.Play(LastResistance.Core.SfxId.BulletHit); // kena tanah/dinding
                Destroy(gameObject);
                return;
            }
            transform.position += (Vector3)(direction * step);
            remaining -= step;
            if (remaining <= 0f) Destroy(gameObject);
        }

        void ApplySpecial(Collider2D hit)
        {
            if (special == null) return;
            float push = automatic ? special.knockbackAutomatic : special.knockback;
            if (push > 0f && hit.GetComponentInParent<IKnockback>() is IKnockback k)
                k.Knockback(Mathf.Sign(direction.x), push, special.stunTime, special.pushDuration);
        }
    }
}
