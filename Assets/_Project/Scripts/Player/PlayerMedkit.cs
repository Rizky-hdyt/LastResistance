using System;
using LastResistance.Core;
using LastResistance.Health;
using LastResistance.Inventory;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastResistance.Player
{
    /// <summary>
    /// Memakai medkit dengan C (GDD A.4, 4.3): jongkok sebentar tanpa bisa bergerak, lalu berdiri dan berjalan pelan
    /// dengan bar progres sampai 3 detik selesai, lalu +50 HP. Batal jika terkena serangan atau mati; medkit tidak terpakai.
    /// Medkit diambil dari storage 6 slot (GDD A.5: tumpukan maks. 3) dan baru dikonsumsi saat pemulihan selesai.
    /// </summary>
    public class PlayerMedkit : MonoBehaviour
    {
        [SerializeField] PlayerData data;
        [SerializeField] PlayerHealth health;
        [SerializeField] PlayerMovement movement;
        [SerializeField] PlayerAnimator playerAnimator;
        [SerializeField] PlayerStorage storage;

        InputAction useAction;
        float startTime;
        bool kneeling;

        ItemData Item => storage.Catalog.First(ItemKind.Medkit);
        public int Count => storage.Count(Item);
        public bool IsUsing { get; private set; }
        /// <summary>0..1 selama dipakai.</summary>
        public float Progress => IsUsing ? Mathf.Clamp01((Time.time - startTime) / data.medkitUseDuration) : 0f;

        void Awake()
        {
            useAction = InputSystem.actions.FindAction("Gameplay/UseMedkit", true);
        }

        void OnEnable() { health.Damaged += OnDamaged; health.Died += Cancel; }
        void OnDisable() { health.Damaged -= OnDamaged; health.Died -= Cancel; }

        void OnDamaged(int _) => Cancel(); // GDD A.4: terkena serangan membatalkan pemulihan

        /// <summary>Tambah medkit ke storage. Kembalikan jumlah yang masuk.</summary>
        public int Add(int amount)
        {
            storage.TryAdd(Item, amount, out int added);
            return added;
        }

        public bool TryUse()
        {
            if (IsUsing || Count <= 0 || health.IsDead || playerAnimator.BlocksActions) return false;
            IsUsing = true;
            kneeling = true;
            startTime = Time.time;
            movement.SetMovementLocked(true);
            playerAnimator.Busy = true;
            playerAnimator.PlayMedkit(data.medkitKneelDuration);
            GameAudio.Play(SfxId.MedkitStart);
            return true;
        }

        public void Cancel()
        {
            if (!IsUsing) return;
            End();
            GameAudio.Play(SfxId.MedkitCancel);
        }

        void End()
        {
            IsUsing = false;
            if (kneeling) movement.SetMovementLocked(false);
            kneeling = false;
            movement.SlowedByMedkit = false;
            playerAnimator.Busy = false;
            playerAnimator.StopAction();
        }

        void Update()
        {
            if (!IsUsing)
            {
                // Saat inventory terbuka, C ditangani panel inventory (medkit yang dipilih dipakai lalu panel ditutup).
                if (useAction.WasPressedThisFrame() && !LastResistance.UI.InventoryPanel.IsOpen && !TryUse() && Count <= 0 && !health.IsDead)
                    LastResistance.UI.HintBanner.Show("Tidak ada medkit");
                return;
            }
            if (Count <= 0) { Cancel(); return; } // medkit dibuang lewat inventory saat sedang dipakai
            float t = Time.time - startTime;
            if (kneeling && t >= data.medkitKneelDuration)
            {
                // Selesai jongkok: berdiri, boleh berjalan pelan sampai bar penuh.
                kneeling = false;
                movement.SetMovementLocked(false);
                movement.SlowedByMedkit = true;
            }
            if (t >= data.medkitUseDuration)
            {
                health.Heal(data.medkitHealAmount);
                storage.Remove(Item, 1);
                End();
                GameAudio.Play(SfxId.MedkitDone);
            }
        }
    }
}
