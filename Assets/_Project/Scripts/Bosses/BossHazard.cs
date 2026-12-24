using LastResistance.Health;
using UnityEngine;

namespace LastResistance.Bosses
{
    /// <summary>
    /// Benda serangan boss yang beranimasi di tempat dan melukai selama frame tertentu (24 Desember 2026): pecahan batu, gundukan
    /// dan cakar raksasa Satpam Mutan, ledakan dan genangan kimia SUBJECT-07. Hilang sendiri setelah frame terakhir.
    /// </summary>
    public class BossHazard : MonoBehaviour
    {
        [SerializeField] SpriteRenderer sprite;
        [SerializeField] Sprite[] frames;
        [Tooltip("Lama tiap frame, milidetik (PANDUAN.txt paket sprite)")]
        [SerializeField] float[] frameMs;
        [Tooltip("Rentang frame yang diulang selama loopSeconds di Launch. -1 = tidak ada")]
        [SerializeField] int loopFrom = -1, loopTo = -1;
        [Tooltip("Rentang frame yang melukai")]
        [SerializeField] int hitFrom, hitTo;
        [Tooltip("Area yang melukai, unit: ukuran dan titik tengahnya dari letak benda")]
        [SerializeField] Vector2 hitSize = Vector2.one, hitCenter;

        PlayerHealth target;
        Collider2D targetBody;
        int damage;
        float tick, nextTick, frameStart, loopUntil;
        bool hit;

        public int Frame { get; private set; }
        public int HitFrom => hitFrom;
        public int HitTo => hitTo;

        /// <param name="tickSeconds">0 = kena sekali dengan dorongan dan kebal 1 detik. Lebih dari 0 = damage berulang tiap
        /// sekian detik tanpa dorongan, seperti gas beracun (GDD 5.3).</param>
        public void Launch(PlayerHealth player, int dmg, float loopSeconds = 0f, float tickSeconds = 0f)
        {
            target = player;
            targetBody = player.GetComponent<Collider2D>();
            damage = dmg;
            tick = tickSeconds;
            frameStart = Time.time;
            loopUntil = Time.time + loopSeconds;
            sprite.sprite = frames[0];
        }

        void Update()
        {
            while (Time.time - frameStart >= frameMs[Frame] / 1000f)
            {
                frameStart += frameMs[Frame] / 1000f;
                if (Frame == loopTo && Time.time < loopUntil) Frame = loopFrom;
                else if (++Frame >= frames.Length) { Frame = frames.Length - 1; Destroy(gameObject); return; }
            }
            sprite.sprite = frames[Frame];
            if (damage <= 0 || Frame < hitFrom || Frame > hitTo || !Touching()) return;
            if (tick <= 0f) hit = hit || target.TakeDamage(damage, transform.position);
            else if (Time.time >= nextTick)
            {
                nextTick = Time.time + tick;
                target.TakeTickDamage(damage);
            }
        }

        bool Touching() => new Bounds((Vector2)transform.position + hitCenter, hitSize).Intersects(new Bounds((Vector2)targetBody.bounds.center, targetBody.bounds.size));

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(transform.position + (Vector3)hitCenter, hitSize);
        }
    }
}
