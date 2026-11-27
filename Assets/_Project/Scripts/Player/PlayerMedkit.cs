using System;
using LastResistance.Core;
using LastResistance.Health;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastResistance.Player
{
    /// <summary>
    /// Memakai medkit dengan C (GDD A.4, 4.3): jongkok sebentar tanpa bisa bergerak, lalu berdiri dan berjalan pelan
    /// dengan bar progres sampai 3 detik selesai, lalu +50 HP. Batal jika terkena serangan atau mati; medkit tidak terpakai.
    /// Jumlah medkit di sini sementara, sampai storage 6 slot dibuat (GDD 4.3); nanti diambil dari storage.
    /// </summary>
    public class PlayerMedkit : MonoBehaviour
    {
        [SerializeField] PlayerData data;
        [SerializeField] PlayerHealth health;
        [SerializeField] PlayerMovement movement;
        [SerializeField] PlayerAnimator playerAnimator;
        [Tooltip("Medkit yang dibawa saat masuk area. UJI SAJA sampai storage dibuat; nilai game = 0")]
        [SerializeField] int startingMedkits;

        InputAction useAction;
        float startTime;
        bool kneeling;

        public int Count { get; private set; }
        public bool IsUsing { get; private set; }
        /// <summary>0..1 selama dipakai.</summary>
        public float Progress => IsUsing ? Mathf.Clamp01((Time.time - startTime) / data.medkitUseDuration) : 0f;

        public event Action<int> CountChanged;

        void Awake()
        {
            useAction = InputSystem.actions.FindAction("Gameplay/UseMedkit", true);
            Count = Mathf.Min(startingMedkits, data.medkitMaxStack);
        }

        void OnEnable() { health.Damaged += OnDamaged; health.Died += Cancel; }
        void OnDisable() { health.Damaged -= OnDamaged; health.Died -= Cancel; }

        void OnDamaged(int _) => Cancel(); // GDD A.4: terkena serangan membatalkan pemulihan

        /// <summary>Tambah medkit (nanti dari storage/peti), paling banyak sebatas tumpukan GDD 4.3.</summary>
        public void Add(int amount)
        {
            Count = Mathf.Clamp(Count + amount, 0, data.medkitMaxStack);
            CountChanged?.Invoke(Count);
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
                if (useAction.WasPressedThisFrame()) TryUse();
                return;
            }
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
                Count--;
                CountChanged?.Invoke(Count);
                End();
                GameAudio.Play(SfxId.MedkitDone);
            }
        }
    }
}
