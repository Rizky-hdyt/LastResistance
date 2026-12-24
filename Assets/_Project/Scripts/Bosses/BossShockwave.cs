using LastResistance.Health;
using UnityEngine;

namespace LastResistance.Bosses
{
    /// <summary>
    /// Gelombang hantaman tanah boss (Ground Slam, Tabel Data 7): bergerak di tanah ke kiri atau kanan, setinggi 1 tile,
    /// bisa dilompati. Memberi damage sekali ke pemain yang tersentuh, berhenti saat menabrak dinding.
    /// </summary>
    public class BossShockwave : MonoBehaviour
    {
        [SerializeField] SpriteRenderer sprite;
        [SerializeField] BoxCollider2D hitBox;
        [Tooltip("Layer yang menghentikan gelombang (tanah dan dinding)")]
        [SerializeField] LayerMask blockers;
        [Tooltip("Jarak tempuh paling jauh, tile (usulan: selebar ruang boss)")]
        [SerializeField] float maxDistance = 32f;
        [Tooltip("Frame animasi gelombang (opsional). Kosong = sprite 1 frame yang berdenyut")]
        [SerializeField] Sprite[] frames;
        [Min(1f)] [SerializeField] float fps = 12f;
        [Tooltip("Rentang frame yang diulang selama bergerak. Frame sebelum loopFrom tampil sekali saat muncul, sesudah loopTo saat " +
                 "menghilang. loopTo -1 = semua frame diulang, lalu memudar")]
        [SerializeField] int loopFrom, loopTo = -1;

        int direction = 1, damage;
        float speed, travelled, startedAt, endedAt;
        bool hit, ending;
        Collider2D[] startedInside = new Collider2D[0]; // objek tempat gelombang muncul (boss sedang melewati kolam) tidak menghentikannya

        public void Launch(int dir, float tilesPerSecond, int dmg, float height)
        {
            direction = dir >= 0 ? 1 : -1;
            speed = tilesPerSecond;
            damage = dmg;
            startedAt = Time.time;
            if (frames != null && frames.Length > 0) sprite.sprite = frames[0];
            hitBox.size = new Vector2(hitBox.size.x, height);
            hitBox.offset = new Vector2(0f, height * 0.5f);
            var s = transform.localScale; s.x = Mathf.Abs(s.x) * direction; transform.localScale = s;
            startedInside = Physics2D.OverlapPointAll((Vector2)transform.position + new Vector2(0f, 0.4f), blockers);
        }

        void Update()
        {
            if (ending)
            {
                if (loopTo >= 0)
                {
                    int left = loopTo + 1 + Mathf.FloorToInt((Time.time - endedAt) * fps);
                    if (left < frames.Length) sprite.sprite = frames[left]; else Destroy(gameObject);
                    return;
                }
                var c = sprite.color; c.a -= Time.deltaTime * 6f; sprite.color = c;
                if (c.a <= 0f) Destroy(gameObject);
                return;
            }
            float step = speed * Time.deltaTime;
            foreach (var block in Physics2D.RaycastAll((Vector2)transform.position + new Vector2(0f, 0.4f), new Vector2(direction, 0f), hitBox.size.x * 0.5f + step, blockers))
                if (!block.collider.isTrigger && System.Array.IndexOf(startedInside, block.collider) < 0) { End(); return; }
            transform.position += new Vector3(direction * step, 0f, 0f);
            travelled += step;
            if (frames != null && frames.Length > 1)
            {
                int n = Mathf.FloorToInt((Time.time - startedAt) * fps);
                sprite.sprite = frames[loopTo < 0 ? n % frames.Length : n <= loopTo ? n : loopFrom + (n - loopFrom) % (loopTo - loopFrom + 1)];
            }
            else
            {
                // Sedikit berdenyut agar terlihat bergerak (sprite pack hanya 1 frame).
                float pulse = 1f + 0.08f * Mathf.Sin(Time.time * 30f);
                sprite.transform.localScale = new Vector3(1f, pulse, 1f);
            }
            if (travelled >= maxDistance) End();
        }

        void End()
        {
            ending = true;
            endedAt = Time.time;
        }

        void OnTriggerStay2D(Collider2D other)
        {
            if (hit || ending) return;
            var h = other.GetComponentInParent<PlayerHealth>();
            if (h != null && h.TakeDamage(damage, transform.position)) hit = true;
        }
    }
}
