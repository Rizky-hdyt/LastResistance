using System.Collections;
using LastResistance.Core;
using LastResistance.Health;
using LastResistance.Inventory;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastResistance.Weapons
{
    /// <summary>
    /// Melempar granat dengan Q ke arah kursor (GDD A.4, 4.1, 6.1): lintasan melengkung sampai posisi kursor, paling jauh
    /// 8 tile, jeda 0,5 detik (Tabel Data 4). Rex memainkan animasi lempar. Granat diambil dari storage 6 slot
    /// (GDD A.5: tumpukan maks. 5); storage yang memulihkan jumlahnya saat respawn (GDD A.8).
    /// </summary>
    public class PlayerGrenade : MonoBehaviour, LastResistance.Lives.ICheckpointState
    {
        [SerializeField] GrenadeData data;
        [SerializeField] Grenade grenadePrefab;
        [SerializeField] PlayerStorage storage;
        [SerializeField] PlayerFacing facing;
        [SerializeField] PlayerAnimator playerAnimator;
        [SerializeField] PlayerHealth health;
        [SerializeField] Collider2D body;
        [Tooltip("Titik lepas granat relatif tengah badan (tangan di atas bahu), tile; x mengikuti arah hadap")]
        [SerializeField] Vector2 releaseOffset = new Vector2(0.35f, 0.7f);

        InputAction throwAction;
        float nextThrow;

        ItemData Item => storage.Catalog.First(ItemKind.Grenade);
        public int Count => storage.Count(Item);
        public GrenadeData Data => data;

        void Awake()
        {
            throwAction = InputSystem.actions.FindAction("Gameplay/ThrowGrenade", false);
        }

        void Update()
        {
            if (throwAction != null && throwAction.WasPressedThisFrame()) TryThrow(facing.CursorWorldPosition);
        }

        /// <summary>Tambah granat ke storage. Kembalikan jumlah yang masuk.</summary>
        public int Add(int amount)
        {
            storage.TryAdd(Item, amount, out int added);
            return added;
        }

        public bool TryThrow(Vector2 target)
        {
            if (Count <= 0 || Time.time < nextThrow || health.IsDead || playerAnimator.BlocksActions) return false;
            storage.Remove(Item, 1);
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

        public void SaveState() { }

        // Respawn: lemparan yang belum lepas dibatalkan (jumlah granat dipulihkan storage).
        public void RestoreState()
        {
            StopAllCoroutines();
            nextThrow = 0f;
        }
    }
}
