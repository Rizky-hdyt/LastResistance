using System;
using System.Collections.Generic;
using LastResistance.Combat;
using LastResistance.Lives;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastResistance.Weapons
{
    public enum WeaponSlot
    {
        Melee = 0,
        Ranged1 = 1,
        Ranged2 = 2
    }

    /// <summary>
    /// Loadout pemain (GDD A.4, 4.1): 1 melee permanen + maksimal 2 senjata tembak, dan cadangan amunisi per jenis.
    /// Tombol 1 = melee, 2 = ranged slot 1, 3 = ranged slot 2.
    /// Cadangan amunisi di sini sementara; nanti dipindah ke storage 6 slot (GDD A.5).
    /// </summary>
    public class PlayerWeapons : MonoBehaviour, ICheckpointState
    {
        public enum ReceiveResult { Added, Swapped, Full }

        [SerializeField] MeleeData melee;

        [Tooltip("Batas tumpukan amunisi per jenis (GDD A.5: 60)")]
        [Min(1)] [SerializeField] int maxReservePerType = 60;

        [Tooltip("Senjata yang ditukar jatuh sebagai pickup lengkap dengan sisa amunisinya (GDD 4.2)")]
        [SerializeField] WeaponPickup pickupPrefab;

        readonly RangedWeaponSlot[] ranged = new RangedWeaponSlot[2];
        readonly Dictionary<AmmoType, int> reserve = new Dictionary<AmmoType, int>();
        InputAction selectMelee, selectRanged1, selectRanged2;

        // Salinan kondisi saat checkpoint/masuk area.
        RangedWeaponSlot[] savedRanged = new RangedWeaponSlot[2];
        Dictionary<AmmoType, int> savedReserve = new Dictionary<AmmoType, int>();
        WeaponSlot savedActive;

        public MeleeData Melee => melee;
        public WeaponSlot ActiveSlot { get; private set; } = WeaponSlot.Melee;
        public RangedWeaponSlot ActiveRanged => ActiveSlot == WeaponSlot.Melee ? null : ranged[(int)ActiveSlot - 1];

        /// <summary>Senjata aktif berganti (reload dibatalkan).</summary>
        public event Action ActiveSlotChanged;
        /// <summary>Isi loadout atau amunisi berubah (untuk HUD).</summary>
        public event Action Changed;

        void Awake()
        {
            selectMelee = InputSystem.actions.FindAction("Gameplay/SelectMelee", true);
            selectRanged1 = InputSystem.actions.FindAction("Gameplay/SelectRanged1", true);
            selectRanged2 = InputSystem.actions.FindAction("Gameplay/SelectRanged2", false);
        }

        void Update()
        {
            if (selectMelee.WasPressedThisFrame()) Select(WeaponSlot.Melee);
            if (selectRanged1.WasPressedThisFrame()) Select(WeaponSlot.Ranged1);
            if (selectRanged2 != null && selectRanged2.WasPressedThisFrame()) Select(WeaponSlot.Ranged2);
        }

        public bool IsFull => ranged[0] != null && ranged[1] != null;

        /// <summary>
        /// Ambil senjata dari peti atau pickup (GDD 4.2). Ada slot kosong → masuk. Kedua slot penuh → senjata tembak yang
        /// sedang dipegang ditukar dan senjata lama jatuh sebagai pickup lengkap dengan sisa amunisinya
        /// (<b>usulan</b>: menggantikan pilihan lewat inventory sampai inventory dibuat). Jika yang dipegang melee → Full.
        /// </summary>
        public ReceiveResult Receive(RangedWeaponData data, int ammoInMagazine, Vector2 dropPosition, out RangedWeaponData replaced)
        {
            replaced = null;
            if (TryAddWeapon(data, ammoInMagazine)) return ReceiveResult.Added;
            if (ActiveSlot == WeaponSlot.Melee) return ReceiveResult.Full;
            int i = (int)ActiveSlot - 1;
            var old = ranged[i];
            ranged[i] = new RangedWeaponSlot(data, ammoInMagazine);
            if (old != null)
            {
                replaced = old.data;
                if (pickupPrefab != null) Instantiate(pickupPrefab, dropPosition, Quaternion.identity).Init(old.data, old.ammoInMagazine);
            }
            ActiveSlotChanged?.Invoke(); // reload batal, lengan berganti senjata
            Changed?.Invoke();
            return ReceiveResult.Swapped;
        }

        /// <summary>Nomor tombol slot tempat senjata ini dibawa (2 atau 3), atau 0 jika tidak dibawa.</summary>
        public int KeyOf(RangedWeaponData data)
        {
            for (int i = 0; i < ranged.Length; i++) if (ranged[i] != null && ranged[i].data == data) return i + 2;
            return 0;
        }

        public RangedWeaponSlot GetRanged(int index) => ranged[index];

        public bool Select(WeaponSlot slot)
        {
            if (slot != WeaponSlot.Melee && ranged[(int)slot - 1] == null) return false;
            if (slot == ActiveSlot) return true;
            ActiveSlot = slot;
            ActiveSlotChanged?.Invoke();
            Changed?.Invoke();
            return true;
        }

        /// <summary>Masukkan senjata ke slot ranged kosong pertama. False jika kedua slot penuh ("slot senjata penuh").</summary>
        public bool TryAddWeapon(RangedWeaponData data, int ammoInMagazine)
        {
            for (int i = 0; i < ranged.Length; i++)
            {
                if (ranged[i] != null) continue;
                ranged[i] = new RangedWeaponSlot(data, ammoInMagazine);
                // USULAN: senjata tembak pertama langsung dipegang agar pemain tahu bisa menembak.
                if (ActiveSlot == WeaponSlot.Melee && CountRanged() == 1) Select((WeaponSlot)(i + 1));
                Changed?.Invoke();
                return true;
            }
            return false;
        }

        int CountRanged() { int n = 0; foreach (var r in ranged) if (r != null) n++; return n; }

        public int GetReserve(AmmoType type) => reserve.TryGetValue(type, out int n) ? n : 0;

        /// <summary>Tambah cadangan amunisi sampai batas tumpukan. Kembalikan jumlah yang benar-benar masuk.</summary>
        public int AddAmmo(AmmoType type, int amount)
        {
            int before = GetReserve(type);
            int after = Mathf.Min(maxReservePerType, before + amount);
            reserve[type] = after;
            Changed?.Invoke();
            return after - before;
        }

        /// <summary>Ambil amunisi dari cadangan untuk reload.</summary>
        public int TakeAmmo(AmmoType type, int amount)
        {
            int have = GetReserve(type);
            int take = Mathf.Min(have, amount);
            reserve[type] = have - take;
            Changed?.Invoke();
            return take;
        }

        public void NotifyChanged() => Changed?.Invoke();

        public void SaveState()
        {
            for (int i = 0; i < ranged.Length; i++) savedRanged[i] = ranged[i]?.Clone();
            savedReserve = new Dictionary<AmmoType, int>(reserve);
            savedActive = ActiveSlot;
        }

        public void RestoreState()
        {
            for (int i = 0; i < ranged.Length; i++) ranged[i] = savedRanged[i]?.Clone();
            reserve.Clear();
            foreach (var kv in savedReserve) reserve[kv.Key] = kv.Value;
            ActiveSlot = savedActive;
            ActiveSlotChanged?.Invoke();
            Changed?.Invoke();
        }
    }
}
