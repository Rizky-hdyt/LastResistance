using LastResistance.Health;
using UnityEngine;

namespace LastResistance.Bosses
{
    /// <summary>
    /// Gelombang Ground Slam (Tabel Data 7): bergerak di tanah ke kiri atau kanan, setinggi 1 tile, bisa dilompati. Memberi
    /// damage sekali ke pemain yang tersentuh. Berhenti saat menabrak penghalang (mobil) atau dinding arena.
    /// </summary>
    public class BruteShockwave : MonoBehaviour
    {
        [SerializeField] SpriteRenderer sprite;
        [SerializeField] BoxCollider2D hitBox;
        [Tooltip("Layer yang menghentikan gelombang (tanah, penghalang, dinding arena)")]
        [SerializeField] LayerMask blockers;
        [Tooltip("Jarak tempuh paling jauh, tile (usulan: selebar arena)")]
        [SerializeField] float maxDistance = 40f;
        [SerializeField] Sprite[] frames;
        [SerializeField] float fps = 12f;

        int direction = 1, damage;
        float speed, travelled, t0;
        bool hit, ending;

        public void Launch(int dir, float tilesPerSecond, int dmg, float height)
        {
            direction = dir >= 0 ? 1 : -1;
            speed = tilesPerSecond;
            damage = dmg;
            t0 = Time.time;
            hitBox.size = new Vector2(hitBox.size.x, height);
            hitBox.offset = new Vector2(0f, height * 0.5f);
            var s = transform.localScale; s.x = Mathf.Abs(s.x) * direction; transform.localScale = s;
        }

        void Update()
        {
            if (frames != null && frames.Length > 0) sprite.sprite = frames[Mathf.FloorToInt((Time.time - t0) * fps) % frames.Length];
            if (ending)
            {
                var c = sprite.color; c.a -= Time.deltaTime * 6f; sprite.color = c;
                if (c.a <= 0f) Destroy(gameObject);
                return;
            }
            float step = speed * Time.deltaTime;
            // Penghalang di depan, setinggi pinggang gelombang.
            var block = Physics2D.Raycast((Vector2)transform.position + new Vector2(0f, 0.4f), new Vector2(direction, 0f), hitBox.size.x * 0.5f + step, blockers);
            if (block.collider != null && !block.collider.isTrigger) { ending = true; return; }
            transform.position += new Vector3(direction * step, 0f, 0f);
            travelled += step;
            if (travelled >= maxDistance) ending = true;
        }

        void OnTriggerStay2D(Collider2D other)
        {
            if (hit || ending) return;
            var h = other.GetComponentInParent<PlayerHealth>();
            if (h != null && h.TakeDamage(damage, transform.position)) hit = true;
        }
    }
}
