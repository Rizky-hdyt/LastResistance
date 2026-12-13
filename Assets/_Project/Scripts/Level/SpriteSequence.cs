using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Pemutar urutan frame sprite sederhana untuk objek map (pintu rahasia, lampu, item berkilau, objek misi). Urutan bisa
    /// diulang, atau diputar sekali lalu disambung urutan berikutnya yang diulang (misalnya pintu membuka → terbuka).
    /// </summary>
    public class SpriteSequence : MonoBehaviour
    {
        [SerializeField] SpriteRenderer target;
        [SerializeField] Sprite[] frames;
        [Min(0.1f)] [SerializeField] float fps = 8f;
        [SerializeField] bool loop = true;

        Sprite[] next;
        float startTime;

        public SpriteRenderer Target => target;

        void OnEnable() => startTime = Time.time;

        /// <summary>Putar <paramref name="sequence"/>. Jika <paramref name="then"/> diisi, urutan diputar sekali lalu
        /// <paramref name="then"/> diulang.</summary>
        public void Play(Sprite[] sequence, bool repeat = true, Sprite[] then = null)
        {
            frames = sequence;
            loop = repeat && then == null;
            next = then;
            startTime = Time.time;
            Update();
        }

        void Update()
        {
            if (target == null || frames == null || frames.Length == 0) return;
            int i = Mathf.FloorToInt((Time.time - startTime) * fps);
            if (!loop && i >= frames.Length)
            {
                if (next != null) { var n = next; next = null; frames = n; loop = true; startTime = Time.time; i = 0; }
                else i = frames.Length - 1;
            }
            target.sprite = frames[loop ? i % frames.Length : i];
        }
    }
}
