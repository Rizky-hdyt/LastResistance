using System.Collections.Generic;
using LastResistance.Core;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastResistance.Combat
{
    /// <summary>
    /// Serangan melee (GDD A.4, 4.1; Tabel Data 2): tanpa amunisi, jeda 0,4 s, jangkauan 1,5 tile di depan karakter.
    /// Damage = damage melee × modifier karakter (Rex ×1,3 → 16), dibulatkan. Menghadap ke sisi kursor saat menyerang.
    /// </summary>
    public class MeleeAttack : MonoBehaviour
    {
        [SerializeField] MeleeData melee;
        [SerializeField] CharacterData character;
        [SerializeField] PlayerFacing facing;
        [SerializeField] PlayerAnimator playerAnimator;
        [Tooltip("Layer yang bisa terkena melee (musuh)")]
        [SerializeField] LayerMask hitMask;

        InputAction meleeAction;
        float nextAttackTime;
        readonly List<Collider2D> hits = new List<Collider2D>();
        readonly HashSet<IDamageable> struck = new HashSet<IDamageable>();

        public int Damage => GameRound.ToInt(melee.damage * character.meleeDamageMultiplier);

        /// <summary>Karakter pilihan: modifier melee dan data melee (PlayerCharacterApplier).</summary>
        public void SetCharacter(LastResistance.Player.CharacterData c)
        {
            character = c;
            if (c.melee != null) melee = c.melee;
        }
        public bool IsReady => Time.time >= nextAttackTime;

        /// <summary>Kotak serangan terakhir (pusat, ukuran) untuk debug/uji.</summary>
        public Rect LastHitBox { get; private set; }

        void Awake()
        {
            meleeAction = InputSystem.actions.FindAction("Gameplay/Melee", true);
        }

        void Update()
        {
            if (meleeAction.WasPressedThisFrame()) TryAttack();
        }

        /// <summary>Serang jika jeda sudah lewat. Kembalikan jumlah sasaran yang terkena, atau -1 jika masih jeda.</summary>
        public int TryAttack()
        {
            if (!IsReady) return -1;
            if (playerAnimator != null && playerAnimator.BlocksActions) return -1; // sedang mati atau bangun
            nextAttackTime = Time.time + melee.cooldown;
            facing.FaceCursorFor(melee.cooldown);
            if (playerAnimator != null) playerAnimator.PlayMelee(melee.cooldown);

            // Kotak setinggi badan (2 tile), mulai dari tepi depan badan sejauh jangkauan.
            float dir = facing.Direction;
            Vector2 center = (Vector2)transform.position + new Vector2(dir * (0.5f + melee.range * 0.5f), 0f);
            Vector2 size = new Vector2(melee.range, 2f);
            LastHitBox = new Rect(center - size * 0.5f, size);

            var filter = new ContactFilter2D { useLayerMask = true, layerMask = hitMask, useTriggers = true };
            hits.Clear(); struck.Clear();
            Physics2D.OverlapBox(center, size, 0f, filter, hits);
            foreach (var c in hits)
            {
                var target = c.GetComponentInParent<IDamageable>();
                if (target == null || !struck.Add(target)) continue;
                target.TakeHit(Damage, transform.position, HitKind.Melee);
            }
            GameAudio.Play(struck.Count > 0 ? SfxId.MeleeHit : SfxId.MeleeSwing);
            return struck.Count;
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(LastHitBox.center, LastHitBox.size);
        }
    }
}
