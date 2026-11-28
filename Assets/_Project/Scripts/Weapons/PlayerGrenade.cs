using System;
using System.Collections;
using LastResistance.Core;
using LastResistance.Health;
using LastResistance.Lives;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastResistance.Weapons
{
    /// <summary>
    /// Melempar granat dengan Q ke arah kursor (GDD A.4, 4.1, 6.1): lintasan melengkung sampai posisi kursor, paling jauh
    /// 8 tile, jeda 0,5 detik (Tabel Data 4). Rex memainkan animasi lempar. Jumlah granat di sini sementara, sampai
    /// storage 6 slot dibuat (GDD A.5: tumpukan maks. 5). Jumlah granat dipulihkan saat respawn (GDD A.8).
    /// </summary>
    public class PlayerGrenade : MonoBehaviour, ICheckpointState
    {
        [SerializeField] GrenadeData data;
        [SerializeField] Grenade grenadePrefab;
        [SerializeField] PlayerFacing facing;
        [SerializeField] PlayerAnimator playerAnimator;
        [SerializeField] PlayerHealth health;
        [SerializeField] Collider2D body;
        [Tooltip("Titik lepas granat relatif tengah badan (tangan di atas bahu), tile; x mengikuti arah hadap")]
        [SerializeField] Vector2 releaseOffset = new Vector2(0.35f, 0.7f);
        [Tooltip("Granat yang dibawa saat masuk area. UJI SAJA sampai storage dibuat; nilai game = 0")]
        [Min(0)] [SerializeField] int startingGrenades;

        InputAction throwAction;
        float nextThrow;
        int saved;

        public int Count { get; private set; }
        public GrenadeData Data => data;
        public event Action<int> CountChanged;

        void Awake()
        {
            throwAction = InputSystem.actions.FindAction("Gameplay/ThrowGrenade", false);
            Count = Mathf.Min(startingGrenades, data.maxCarry);
        }

        void Update()
        {
            if (throwAction != null && throwAction.WasPressedThisFrame()) TryThrow(facing.CursorWorldPosition);
        }

        /// <summary>Tambah granat (peti), paling banyak sebatas tumpukan storage.</summary>
        public void Add(int amount)
        {
            Count = Mathf.Clamp(Count + amount, 0, data.maxCarry);
            CountChanged?.Invoke(Count);
        }

        public bool TryThrow(Vector2 target)
        {
            if (Count <= 0 || Time.time < nextThrow || health.IsDead || playerAnimator.BlocksActions) return false;
            Count--;
            CountChanged?.Invoke(Count);
            nextThrow = Time.time + data.throwInterval;
            facing.FaceCursorFor(data.releaseDelay + 0.3f); // badan menghadap ke arah lemparan
            playerAnimator.PlayGrenade();
            StartCoroutine(Release(target));
            return true;
        }

        IEnumerator Release(Vector2 target)
        {
            yield return new WaitForSeconds(data.releaseDelay);
            if (health.IsDead) yield break;
            int dir = target.x >= transform.position.x ? 1 : -1;
            Vector2 from = (Vector2)transform.position + new Vector2(releaseOffset.x * dir, releaseOffset.y);
            Vector2 to = target - from;
            if (to.magnitude > data.maxThrowDistance) to = to.normalized * data.maxThrowDistance;
            // Lintasan balistik yang tiba di titik tujuan setelah waktu terbang T (dekat cepat, jauh lebih lama).
            float t = Mathf.Lerp(data.minFlightTime, data.maxFlightTime, Mathf.Clamp01(to.magnitude / data.maxThrowDistance));
            var velocity = new Vector2(to.x / t, to.y / t + 0.5f * data.gravity * t);
            var g = Instantiate(grenadePrefab, from, Quaternion.identity);
            g.Launch(velocity, data, body);
            GameAudio.Play(SfxId.GrenadeThrow);
        }

        public void SaveState() => saved = Count;

        public void RestoreState()
        {
            StopAllCoroutines();
            Count = saved;
            nextThrow = 0f;
            CountChanged?.Invoke(Count);
        }
    }
}
