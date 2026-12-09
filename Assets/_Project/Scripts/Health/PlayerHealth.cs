using System;
using LastResistance.Player;
using UnityEngine;

namespace LastResistance.Health
{
    /// <summary>
    /// HP pemain (GDD A.4, 4.2): damage diterima dikali modifier karakter (Rex −15%) dan dibulatkan,
    /// lalu kebal 1 detik dan terdorong 1 tile. HP 0 → nyawa berkurang (LivesManager).
    /// </summary>
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] CharacterData character;
        [SerializeField] PlayerData data;
        [SerializeField] PlayerMovement movement;

        public int MaxHP => character.maxHP;

        /// <summary>Karakter pilihan (PlayerCharacterApplier, sebelum Awake komponen ini).</summary>
        public void SetCharacter(LastResistance.Player.CharacterData c) { character = c; CurrentHP = MaxHP; }
        public int CurrentHP { get; private set; }
        public bool IsInvulnerable => Time.time < invulnerableUntil;
        public bool IsDead => dead;
        public float InvulnerableRemaining => Mathf.Max(0f, invulnerableUntil - Time.time);

        /// <summary>(hp sekarang, hp maksimal)</summary>
        public event Action<int, int> HealthChanged;
        /// <summary>(damage setelah modifier)</summary>
        public event Action<int> Damaged;
        public event Action Died;

        float invulnerableUntil = float.NegativeInfinity;
        bool dead;

        void Awake()
        {
            CurrentHP = MaxHP;
        }

        void Start() => HealthChanged?.Invoke(CurrentHP, MaxHP);

        /// <summary>
        /// Damage terus-menerus dari gas beracun (GDD 5.3): tanpa dorongan, tanpa kebal 1 detik, dan tanpa animasi terkena.
        /// Modifier karakter (Rex −15%) tetap berlaku.
        /// </summary>
        public bool TakeTickDamage(int rawDamage)
        {
            if (dead || rawDamage <= 0) return false;
            int damage = LastResistance.Core.GameRound.ToInt(rawDamage * character.damageTakenMultiplier);
            CurrentHP = Mathf.Max(0, CurrentHP - damage);
            HealthChanged?.Invoke(CurrentHP, MaxHP);
            if (CurrentHP == 0)
            {
                dead = true;
                LastResistance.Core.GameAudio.Play(LastResistance.Core.SfxId.PlayerDeath);
                Died?.Invoke();
            }
            return true;
        }

        /// <summary>Terima damage dari sumber di <paramref name="sourcePosition"/>. Diabaikan selama kebal.</summary>
        public bool TakeDamage(int rawDamage, Vector2 sourcePosition)
        {
            if (dead || IsInvulnerable || rawDamage <= 0) return false;

            // Tabel Data: hasil pengali dibulatkan ke bilangan bulat terdekat.
            int damage = LastResistance.Core.GameRound.ToInt(rawDamage * character.damageTakenMultiplier);
            CurrentHP = Mathf.Max(0, CurrentHP - damage);
            invulnerableUntil = Time.time + data.invulnerabilityAfterHit;

            float dir = Mathf.Sign(transform.position.x - sourcePosition.x);
            if (dir == 0f) dir = -1f;
            movement.ApplyKnockback(dir);

            Damaged?.Invoke(damage);
            HealthChanged?.Invoke(CurrentHP, MaxHP);

            if (CurrentHP == 0)
            {
                dead = true;
                LastResistance.Core.GameAudio.Play(LastResistance.Core.SfxId.PlayerDeath);
                Died?.Invoke();
            }
            else LastResistance.Core.GameAudio.Play(LastResistance.Core.SfxId.PlayerHit);
            return true;
        }

        /// <summary>Pulihkan HP (medkit), paling banyak sampai HP maksimal.</summary>
        public void Heal(int amount)
        {
            if (dead || amount <= 0) return;
            CurrentHP = Mathf.Min(MaxHP, CurrentHP + amount);
            HealthChanged?.Invoke(CurrentHP, MaxHP);
        }

        /// <summary>HP penuh dan status kebal dihapus (respawn, masuk area baru).</summary>
        public void RestoreFull()
        {
            dead = false;
            CurrentHP = MaxHP;
            invulnerableUntil = float.NegativeInfinity;
            HealthChanged?.Invoke(CurrentHP, MaxHP);
        }
    }
}
