using System.Collections.Generic;
using LastResistance.Combat;
using LastResistance.Core;
using UnityEngine;

namespace LastResistance.Weapons
{
    /// <summary>
    /// Granat yang dilempar (GDD 4.1, Tabel Data 4): terbang melengkung, memantul di tanah, lalu meledak saat mengenai musuh
    /// atau 1 detik setelah dilempar. Ledakan memberi damage yang sama ke semua musuh dalam radius 2 tile dan tidak
    /// melukai pemain (usulan).
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class Grenade : MonoBehaviour
    {
        [SerializeField] Collider2D bodyCollider;
        [Tooltip("Efek ledakan (animasi + cahaya), dihapus sendiri")]
        [SerializeField] GameObject explosionPrefab;
        [Tooltip("Layer musuh yang terkena ledakan dan memicu ledakan saat tersentuh")]
        [SerializeField] LayerMask enemyMask;

        Rigidbody2D body;
        GrenadeData data;
        float explodeAt;
        bool exploded;

        void Awake() => body = GetComponent<Rigidbody2D>();

        public void Launch(Vector2 velocity, GrenadeData grenade, Collider2D thrower)
        {
            data = grenade;
            body.gravityScale = data.gravity / Mathf.Abs(Physics2D.gravity.y);
            body.linearVelocity = velocity;
            body.angularVelocity = -Mathf.Sign(velocity.x) * 540f;
            explodeAt = Time.time + data.fuseTime;
            if (thrower != null) Physics2D.IgnoreCollision(bodyCollider, thrower);
        }

        void Update()
        {
            if (!exploded && data != null && Time.time >= explodeAt) Explode();
        }

        bool IsEnemy(GameObject go) => ((1 << go.layer) & enemyMask) != 0;

        void OnCollisionEnter2D(Collision2D c)
        {
            if (IsEnemy(c.gameObject)) Explode();
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (IsEnemy(other.gameObject)) Explode();
        }

        void Explode()
        {
            if (exploded) return;
            exploded = true;
            var done = new HashSet<IDamageable>();
            foreach (var hit in Physics2D.OverlapCircleAll(transform.position, data.radius, enemyMask))
            {
                var target = hit.GetComponentInParent<IDamageable>();
                if (target != null && done.Add(target)) target.TakeHit(data.damage, transform.position, HitKind.Explosion);
            }
            if (explosionPrefab != null) Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            GameAudio.Play(SfxId.GrenadeExplode);
            Destroy(gameObject);
        }

        void OnDrawGizmosSelected()
        {
            if (data == null) return;
            Gizmos.color = new Color(1f, 0.5f, 0.1f);
            Gizmos.DrawWireSphere(transform.position, data.radius);
        }
    }
}
