using LastResistance.Combat;
using LastResistance.Core;
using LastResistance.Enemies;
using LastResistance.Health;
using LastResistance.Lives;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Turret dinding (GDD 5.3, Tabel Data 8): aktif saat pemain berada di jangkauannya dan terlihat, lampu merah menyala
    /// 0,5 s sebagai tanda, lalu menembak rentetan 3 peluru lurus horizontal (revisi 9 Desember 2026) dan jeda 2 s.
    /// Bisa dihancurkan selama aktif (tembakan, melee, granat); HP = HP dasar musuh area. Amunisi Listrik mematikannya
    /// sesaat. Turret yang dimatikan puzzle atau hanya hiasan (startOff) tidak menyerang dan tidak bisa dihancurkan.
    /// Kembali ke kondisi awal saat pemain respawn (GDD 5.3).
    /// </summary>
    public class Turret : MonoBehaviour, IDamageable, IShockable, ICheckpointState
    {
        enum State { Idle, Warn, Burst, Pause }

        [SerializeField] HazardData data;
        [SerializeField] SpriteRenderer body;
        [SerializeField] SpriteRenderer warnLight;
        [SerializeField] Transform muzzle;
        [SerializeField] EnemyBullet bulletPrefab;
        [Tooltip("Layer yang menghalangi pandangan dan peluru")]
        [SerializeField] LayerMask sightBlockers;
        [Tooltip("Arah tembak: -1 kiri, 1 kanan")]
        [SerializeField] int facing = -1;
        [Tooltip("Mati sejak awal (hiasan atau dimatikan puzzle): tidak menyerang dan tidak bisa dihancurkan")]
        [SerializeField] bool startOff;

        State state;
        float stateUntil, shockedUntil;
        int shotsLeft, hp;
        bool destroyed, off;
        PlayerHealth player;

        public bool IsDestroyed => destroyed;
        public bool IsActive => !destroyed && !off && Time.time >= shockedUntil;
        public int HP => hp;

        int TouchDamage => AreaContext.Current != null ? AreaContext.Current.Data.touchDamage : 0;
        int MaxHP => AreaContext.Current != null ? GameRound.ToInt(AreaContext.Current.Data.enemyBaseHP * data.turretHpMultiplier) : 1;

        void Start()
        {
            player = FindAnyObjectByType<PlayerHealth>();
            ResetTurret();
        }

        void ResetTurret()
        {
            hp = MaxHP;
            destroyed = false;
            off = startOff;
            state = State.Idle;
            shockedUntil = 0f;
            if (body != null) body.color = off ? new Color(0.45f, 0.45f, 0.5f) : Color.white;
        }

        /// <summary>Dimatikan lewat puzzle (GDD 5.3).</summary>
        public void TurnOff() { off = true; if (body != null) body.color = new Color(0.45f, 0.45f, 0.5f); }

        bool SeesPlayer()
        {
            if (player == null) return false;
            Vector2 from = muzzle.position;
            Vector2 to = player.transform.position;
            float dx = (to.x - from.x) * facing;
            if (dx <= 0f || dx > data.turretRange) return false;
            if (Mathf.Abs(to.y - from.y) > 1.2f) return false; // tembakan horizontal hanya mengenai pemain sejajar
            return Physics2D.Linecast(from, to, sightBlockers).collider == null;
        }

        void Update()
        {
            float now = Time.time;
            bool active = IsActive;
            if (warnLight != null) warnLight.enabled = active && (state == State.Warn || state == State.Burst) && Mathf.PingPong(now * 10f, 1f) > 0.3f;
            if (!active) { if (state != State.Idle) state = State.Idle; return; }

            switch (state)
            {
                case State.Idle:
                    if (SeesPlayer()) { state = State.Warn; stateUntil = now + data.turretWarnTime; }
                    break;
                case State.Warn:
                    if (now >= stateUntil) { state = State.Burst; shotsLeft = data.turretBurst; stateUntil = now; }
                    break;
                case State.Burst:
                    if (now < stateUntil) break;
                    Fire();
                    shotsLeft--;
                    stateUntil = now + data.turretShotInterval;
                    if (shotsLeft <= 0) { state = State.Pause; stateUntil = now + data.turretPause; }
                    break;
                case State.Pause:
                    if (now >= stateUntil) state = State.Idle;
                    break;
            }
        }

        void Fire()
        {
            int mask = sightBlockers | (player != null ? 1 << player.gameObject.layer : 0);
            Instantiate(bulletPrefab, muzzle.position, Quaternion.identity)
                .Launch(new Vector2(facing, 0f), data.turretBulletSpeed, data.turretRange, TouchDamage, mask, transform.position);
            GameAudio.Play(SfxId.SoldierFire); // klip turret khusus menyusul (GDD 8.3)
        }

        public bool TakeHit(int damage, Vector2 sourcePosition, HitKind kind)
        {
            if (destroyed || off) return false; // turret mati tidak bisa dihancurkan (GDD 5.3)
            hp = Mathf.Max(0, hp - damage);
            if (hp == 0)
            {
                destroyed = true;
                if (body != null) body.color = new Color(0.25f, 0.22f, 0.22f);
                GameAudio.Play(SfxId.GrenadeExplode); // klip turret hancur menyusul (GDD 8.3)
            }
            else GameAudio.Play(SfxId.BulletHit);
            return true;
        }

        /// <summary>Amunisi Listrik (GDD 4.1): mati sesaat.</summary>
        public void Shock(float duration) { if (!destroyed && !off) shockedUntil = Time.time + duration; }

        public void SaveState() { }
        public void RestoreState() => ResetTurret();
    }
}
