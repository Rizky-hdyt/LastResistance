using System.Collections;
using LastResistance.Core;
using LastResistance.Health;
using UnityEngine;

namespace LastResistance.Bosses
{
    /// <summary>
    /// Anjing penjaga dari serangan khusus Peluit Anjing Satpam Mutan (24 Desember 2026): berlari lurus di lantai, menerkam sekali
    /// saat pemain masuk jarak terkam, lalu terus berlari sampai keluar layar. Bagian dari serangan boss, bukan musuh: tidak punya
    /// HP dan tidak menghalangi tembakan. Terkamannya bisa dilompati.
    /// </summary>
    public class BossDog : MonoBehaviour
    {
        [SerializeField] SpriteRenderer sprite;
        [SerializeField] Sprite[] runFrames, leapFrames, biteFrames;
        [Min(1f)] [SerializeField] float runMs = 58f, biteMs = 80f;
        [Tooltip("Lama tiap frame terkaman, milidetik")]
        [SerializeField] float[] leapMs = { 110f, 70f, 90f, 70f };
        [Tooltip("Geser mendatar tiap frame terkaman, unit (paket: 10, 24, 30, 20 px)")]
        [SerializeField] float[] leapShift = { 10f / 32f, 24f / 32f, 30f / 32f, 20f / 32f };
        [Tooltip("Frame terkaman pertama yang melukai")]
        [Min(0)] [SerializeField] int leapHitFrom = 1;
        [Tooltip("Area rahang dari kaki anjing, unit: x ke arah lari")]
        [SerializeField] Rect jaws = new Rect(0f, 0.3f, 1.4f, 1.5f);
        [Tooltip("Lama menggigit setelah mengenai pemain, detik (hanya gerakan, tidak menambah damage)")]
        [Min(0f)] [SerializeField] float biteTime = 0.48f;

        int direction, damage;
        float speed, leapDistance;
        PlayerHealth target;
        Collider2D targetBody;

        public void Launch(int dir, PlayerHealth player, float tilesPerSecond, float leapFrom, int dmg)
        {
            direction = dir >= 0 ? 1 : -1;
            target = player;
            targetBody = player.GetComponent<Collider2D>();
            speed = tilesPerSecond;
            leapDistance = leapFrom;
            damage = dmg;
            var s = transform.localScale; s.x = Mathf.Abs(s.x) * direction; transform.localScale = s;
            StartCoroutine(Hunt());
        }

        float Gap => (targetBody.bounds.center.x - transform.position.x) * direction;

        IEnumerator Hunt()
        {
            bool leapt = false;
            float t0 = Time.time;
            while (!LeftScreen())
            {
                sprite.sprite = runFrames[Mathf.FloorToInt((Time.time - t0) * 1000f / runMs) % runFrames.Length];
                Move(speed * Time.deltaTime);
                if (!leapt && Gap > 0f && Gap <= leapDistance) { leapt = true; yield return Leap(); }
                yield return null;
            }
            Destroy(gameObject);
        }

        IEnumerator Leap()
        {
            for (int i = 0; i < leapFrames.Length; i++)
            {
                sprite.sprite = leapFrames[i];
                float seconds = leapMs[i] / 1000f;
                for (float t = 0f; t < seconds; t += Time.deltaTime)
                {
                    Move(leapShift[i] / seconds * Time.deltaTime);
                    if (i >= leapHitFrom && Bites()) { yield return Bite(); yield break; }
                    yield return null;
                }
            }
        }

        bool Bites()
        {
            var b = targetBody.bounds;
            float y = b.min.y - transform.position.y;
            return Gap + b.extents.x >= jaws.xMin && Gap - b.extents.x <= jaws.xMax && y <= jaws.yMax && y + b.size.y >= jaws.yMin
                && target.TakeDamage(damage, transform.position);
        }

        IEnumerator Bite()
        {
            GameAudio.Play(SfxId.MutantAttack);
            float t0 = Time.time;
            while (Time.time - t0 < biteTime)
            {
                sprite.sprite = biteFrames[Mathf.FloorToInt((Time.time - t0) * 1000f / biteMs) % biteFrames.Length];
                Move(Mathf.Max(0f, Gap - jaws.xMax * 0.7f)); // tetap menempel di pemain yang terdorong
                yield return null;
            }
        }

        void Move(float ahead) => transform.position += new Vector3(direction * ahead, 0f, 0f);

        bool LeftScreen()
        {
            var cam = Camera.main;
            return (transform.position.x - cam.transform.position.x) * direction > cam.orthographicSize * cam.aspect + 1.5f;
        }
    }
}
