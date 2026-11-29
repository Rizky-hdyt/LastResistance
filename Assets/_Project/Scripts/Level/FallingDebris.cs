using System.Collections.Generic;
using LastResistance.Core;
using LastResistance.Health;
using LastResistance.Lives;
using LastResistance.Player;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Reruntuhan jatuh (GDD 5.3, Tabel Data 8): dipicu saat pemain masuk area pemicu (mulai 2,5 tile sebelum reruntuhan),
    /// debu dan kerikil berjatuhan sebagai tanda selama waktu acak 0,2–1,2 s, lalu jatuh 16–22 tile/detik (acak) sekali dan
    /// hancur (revisi 29 Nov 2026: acak agar pemain yang terus berlari kadang kena, kadang sempat lewat).
    /// Damage = 1,5 × damage sentuhan area. Kembali ke kondisi awal saat pemain respawn (GDD 5.3).
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class FallingDebris : MonoBehaviour, ICheckpointState
    {
        enum State { Idle, Warning, Falling, Broken }

        [SerializeField] Transform chunk;
        [SerializeField] SpriteRenderer chunkSprite;
        [Tooltip("Ukuran kotak kena reruntuhan, tile")]
        [SerializeField] Vector2 hitSize = new Vector2(1.8f, 1f);

        [Header("Tabel Data 8")]
        [Tooltip("Pengali damage sentuhan area: 1,5")]
        [Min(0f)] [SerializeField] float damageMultiplier = 1.5f;
        [Tooltip("Lama tanda sebelum jatuh, detik, diacak tiap kali terpicu (min, maks): 0,2–1,2 (revisi 29 Nov 2026: acak, pemain yang terus berlari kena ±45%; awal tetap 0,8)")]
        [SerializeField] Vector2 warningTimeRange = new Vector2(0.2f, 1.2f);
        [Tooltip("Kecepatan jatuh, tile/detik, diacak tiap kali terpicu (min, maks): 16–22 (awal tetap 12)")]
        [SerializeField] Vector2 fallSpeedRange = new Vector2(16f, 22f);

        [Header("Tanda: debu dan kerikil (GDD 5.3)")]
        [SerializeField] Sprite pebbleSprite;
        [Tooltip("Jeda antar kerikil saat tanda, detik (usulan)")]
        [SerializeField] float pebbleInterval = 0.06f;
        [SerializeField] LayerMask groundMask;

        State state = State.Idle;
        float warningTime, fallSpeed; // hasil acak untuk jatuhan kali ini
        Vector3 chunkStartLocal;
        float stateStart;
        float groundY;
        bool hitPlayer;
        float nextPebble;
        readonly List<(Transform t, Vector2 v, float until)> pebbles = new List<(Transform, Vector2, float)>();

        public bool IsBroken => state == State.Broken;
        public bool IsFalling => state == State.Falling;
        public bool IsWarning => state == State.Warning;
        public int Damage => AreaContext.Current != null ? GameRound.ToInt(AreaContext.Current.Data.touchDamage * damageMultiplier) : 0;

        void Awake()
        {
            chunkStartLocal = chunk.localPosition;
        }

        void Start()
        {
            var hit = Physics2D.Raycast(chunk.position, Vector2.down, 50f, groundMask);
            groundY = hit.collider != null ? hit.point.y : transform.position.y;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (state != State.Idle || other.GetComponentInParent<PlayerMovement>() == null) return;
            state = State.Warning;
            warningTime = Random.Range(warningTimeRange.x, warningTimeRange.y);
            fallSpeed = Random.Range(fallSpeedRange.x, fallSpeedRange.y);
            stateStart = Time.time;
            GameAudio.Play(SfxId.DebrisCrack);
        }

        void Update()
        {
            float now = Time.time;
            switch (state)
            {
                case State.Warning:
                    // Bergetar ±1 piksel dan menjatuhkan kerikil.
                    chunk.localPosition = chunkStartLocal + new Vector3((Mathf.PingPong(now * 50f, 2f) - 1f) / 32f, 0f, 0f);
                    if (now >= nextPebble) { SpawnPebble(new Vector2(Random.Range(-0.8f, 0.8f), -0.1f), new Vector2(0f, -4f)); nextPebble = now + pebbleInterval; }
                    if (now - stateStart >= warningTime) { state = State.Falling; chunk.localPosition = chunkStartLocal; hitPlayer = false; }
                    break;

                case State.Falling:
                    chunk.position += Vector3.down * fallSpeed * Time.deltaTime;
                    if (!hitPlayer)
                    {
                        Vector2 c = (Vector2)chunk.position + new Vector2(0f, hitSize.y * 0.5f);
                        foreach (var h in Physics2D.OverlapBoxAll(c, hitSize, 0f))
                        {
                            var health = h.GetComponentInParent<PlayerHealth>();
                            if (health == null) continue;
                            health.TakeDamage(Damage, chunk.position);
                            hitPlayer = true;
                            break;
                        }
                    }
                    if (chunk.position.y <= groundY)
                    {
                        state = State.Broken;
                        chunkSprite.enabled = false;
                        GameAudio.Play(SfxId.DebrisCrash);
                        for (int i = 0; i < 10; i++)
                            SpawnPebble(new Vector2(Random.Range(-0.9f, 0.9f), 0.1f), new Vector2(Random.Range(-3f, 3f), Random.Range(2f, 6f)), true);
                    }
                    break;
            }
            UpdatePebbles();
        }

        void SpawnPebble(Vector2 offset, Vector2 velocity, bool fromGround = false)
        {
            if (pebbleSprite == null) return;
            var go = new GameObject("Kerikil");
            go.transform.SetParent(transform, false);
            go.transform.position = (fromGround ? new Vector3(chunk.position.x, groundY, 0f) : chunk.position) + (Vector3)offset;
            go.transform.localScale = Vector3.one * Random.Range(0.06f, 0.12f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = pebbleSprite;
            sr.color = Color.Lerp(new Color(0.45f, 0.4f, 0.36f), new Color(0.62f, 0.55f, 0.47f), Random.value);
            sr.sortingOrder = 3;
            pebbles.Add((go.transform, velocity, Time.time + 0.8f));
        }

        void UpdatePebbles()
        {
            float dt = Time.deltaTime;
            for (int i = pebbles.Count - 1; i >= 0; i--)
            {
                var (t, v, until) = pebbles[i];
                if (t == null || Time.time >= until) { if (t != null) Destroy(t.gameObject); pebbles.RemoveAt(i); continue; }
                v.y -= 30f * dt;
                t.position += (Vector3)(v * dt);
                pebbles[i] = (t, v, until);
            }
        }

        public void SaveState() { }

        public void RestoreState()
        {
            state = State.Idle;
            chunk.localPosition = chunkStartLocal;
            chunkSprite.enabled = true;
            foreach (var p in pebbles) if (p.t != null) Destroy(p.t.gameObject);
            pebbles.Clear();
        }
    }
}
