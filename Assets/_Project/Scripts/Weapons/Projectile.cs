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
            if (special != null && special.pierce)
            {
                if (PierceStep(step)) return;
            }
            else
            {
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
            }
            transform.position += (Vector3)(direction * step);
            remaining -= step;
            if (remaining <= 0f) Destroy(gameObject);
        }

        // Amunisi CORE (GDD 4.1, Tabel Data 3): peluru menembus semua musuh biasa sampai batas jangkauan; berhenti di tanah,
        // dinding, turret, atau boss. Setiap musuh hanya terkena sekali oleh satu peluru. True = peluru sudah berhenti.
        readonly System.Collections.Generic.HashSet<Component> pierced = new System.Collections.Generic.HashSet<Component>();

        bool PierceStep(float step)
        {
            var hits = Physics2D.RaycastAll(transform.position, direction, step, mask);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            foreach (var h in hits)
            {
                var regular = h.collider.GetComponentInParent<IKnockback>() as Component; // musuh biasa
                if (regular != null)
                {
                    if (!pierced.Add(regular)) continue;
                    if (regular is IDamageable d) d.TakeHit(damage, transform.position, HitKind.Ranged);
                    ApplySpecial(h.collider);
                    continue;
                }
                var target = h.collider.GetComponentInParent<IDamageable>();
                if (target != null) { target.TakeHit(damage, transform.position, HitKind.Ranged); ApplySpecial(h.collider); }
                else LastResistance.Core.GameAudio.Play(LastResistance.Core.SfxId.BulletHit);
                Destroy(gameObject);
                return true;
            }
            return false;
        }

        // Sambaran Amunisi Listrik terakhir dari senjata otomatis (rifle): dibatasi sekali per chainCooldownAutomatic.
        static float nextAutomaticChain;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => nextAutomaticChain = 0f;

        void ApplySpecial(Collider2D hit)
        {
            if (special == null) return;
            float push = automatic ? special.knockbackAutomatic : special.knockback;
            if (push > 0f && hit.GetComponentInParent<IKnockback>() is IKnockback k)
                k.Knockback(Mathf.Sign(direction.x), push, special.stunTime, special.pushDuration);
            if (special.shockTime > 0f && hit.GetComponentInParent<IShockable>() is IShockable s) s.Shock(special.shockTime);
            if (special.chainTargets > 0) Chain(hit);
        }

        // Amunisi Listrik (GDD 4.1, Tabel Data 3): petir menyambar paling banyak chainTargets musuh biasa lain dalam
        // chainRange dari musuh yang terkena. Shotgun: sekali per tembakan (butir lain dari tembakan yang sama dalam
        // waktu yang sama diabaikan lewat jeda sangat singkat). Rifle: paling sering sekali per chainCooldownAutomatic.
        void Chain(Collider2D hit)
        {
            float now = Time.time;
            float cooldown = automatic ? special.chainCooldownAutomatic : 0.05f;
            if (now < nextAutomaticChain) return;
            nextAutomaticChain = now + cooldown;
            var first = hit.GetComponentInParent<IKnockback>() as Component;
            Vector2 origin = first != null ? (Vector2)first.transform.position + Vector2.up : (Vector2)transform.position;
            int done = 0;
            var struck = new System.Collections.Generic.HashSet<Component>(); // satu musuh punya beberapa collider
            foreach (var c in Physics2D.OverlapCircleAll(origin, special.chainRange, mask))
            {
                if (done >= special.chainTargets) break;
                var enemy = c.GetComponentInParent<IKnockback>() as Component; // musuh biasa (boss tidak termasuk)
                if (enemy == null || enemy == first || !struck.Add(enemy) || !(enemy is IDamageable d)) continue;
                if (!d.TakeHit(special.chainDamage, origin, HitKind.Ranged)) continue;
                Bolt(origin, (Vector2)enemy.transform.position + Vector2.up);
                done++;
            }
        }

        // Garis petir singkat (usulan tampilan).
        void Bolt(Vector2 a, Vector2 b)
        {
            var go = new GameObject("Petir");
            var lr = go.AddComponent<LineRenderer>();
            lr.positionCount = 5;
            for (int i = 0; i < 5; i++)
            {
                float t = i / 4f;
                var p = Vector2.Lerp(a, b, t) + (i == 0 || i == 4 ? Vector2.zero : Random.insideUnitCircle * 0.25f);
                lr.SetPosition(i, p);
            }
            lr.startWidth = lr.endWidth = 0.08f;
            var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default") ?? Shader.Find("Sprites/Default");
            lr.material = new Material(shader);
            lr.startColor = lr.endColor = special.tint;
            lr.sortingOrder = 20;
            Destroy(go, 0.12f);
        }
    }
}
