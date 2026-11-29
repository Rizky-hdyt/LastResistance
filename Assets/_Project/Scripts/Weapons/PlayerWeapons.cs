using System;
using LastResistance.Combat;
using LastResistance.Inventory;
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
    /// Loadout pemain (GDD A.4, 4.1, 6.6): 1 melee permanen + maksimal 2 senjata tembak. Tombol 1 = melee, 2 = ranged slot 1,
    /// 3 = ranged slot 2. Cadangan amunisi disimpan di storage 6 slot (<see cref="PlayerStorage"/>). Jika kedua slot penuh,
    /// senjata baru tidak bisa diambil ("slot senjata penuh"); pemain membuang senjata lewat inventory, lalu menekan E lagi.
    /// </summary>
    public class PlayerWeapons : MonoBehaviour, ICheckpointState
    {
        [SerializeField] MeleeData melee;
        [SerializeField] PlayerStorage storage;

        [Tooltip("Senjata yang dibuang jatuh sebagai pickup lengkap dengan sisa amunisi magazine-nya (GDD A.4)")]
        [SerializeField] WeaponPickup pickupPrefab;

        readonly RangedWeaponSlot[] ranged = new RangedWeaponSlot[2];
        InputAction selectMelee, selectRanged1, selectRanged2;

        // Salinan kondisi saat checkpoint/masuk area.
        readonly RangedWeaponSlot[] savedRanged = new RangedWeaponSlot[2];
        WeaponSlot savedActive;

        public MeleeData Melee => melee;
        public PlayerStorage Storage => storage;
        public WeaponSlot ActiveSlot { get; private set; } = WeaponSlot.Melee;
        public RangedWeaponSlot ActiveRanged => ActiveSlot == WeaponSlot.Melee ? null : ranged[(int)ActiveSlot - 1];

        /// <summary>Senjata aktif berganti (reload dibatalkan).</summary>
        public event Action ActiveSlotChanged;
        /// <summary>Isi loadout atau amunisi magazine berubah (untuk HUD dan inventory).</summary>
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

        /// <summary>
        /// Buang senjata tembak di slot ranged <paramref name="index"/> (0 atau 1) lewat inventory (GDD A.4, 6.6). Senjata jatuh
        /// sebagai pickup di lokasi pemain lengkap dengan sisa amunisi magazine-nya. Melee tidak bisa dibuang.
        /// </summary>
        public bool DropRanged(int index)
        {
            if (index < 0 || index >= ranged.Length || ranged[index] == null) return false;
            var old = ranged[index];
            ranged[index] = null;
            if (pickupPrefab != null)
                Instantiate(pickupPrefab, PlayerStorage.GroundPoint(transform.position), Quaternion.identity).Init(old.data, old.ammoInMagazine);
            if (ActiveSlot == (WeaponSlot)(index + 1))
            {
                // Pegang senjata tembak lain jika ada, jika tidak kembali ke melee.
                int other = 1 - index;
                ActiveSlot = ranged[other] != null ? (WeaponSlot)(other + 1) : WeaponSlot.Melee;
                ActiveSlotChanged?.Invoke();
            }
            Changed?.Invoke();
            return true;
        }

        int CountRanged() { int n = 0; foreach (var r in ranged) if (r != null) n++; return n; }

        /// <summary>Cadangan amunisi jenis ini di storage (angka kanan "12 / 48" di HUD).</summary>
        public int GetReserve(AmmoType type) => storage.CountAmmo(type);

        /// <summary>Tambah cadangan amunisi ke storage mengikuti aturan mengambil item (GDD A.4).</summary>
        public PlayerStorage.AddResult AddAmmo(AmmoType type, int amount, out int added)
        {
            added = 0;
            var item = storage.Catalog.Ammo(type);
            return item == null ? PlayerStorage.AddResult.StorageFull : storage.TryAdd(item, amount, out added);
        }

        /// <summary>Ambil amunisi dari storage untuk reload.</summary>
        public int TakeAmmo(AmmoType type, int amount) => storage.Remove(storage.Catalog.Ammo(type), amount);

        public void NotifyChanged() => Changed?.Invoke();

        public void SaveState()
        {
            for (int i = 0; i < ranged.Length; i++) savedRanged[i] = ranged[i]?.Clone();
            savedActive = ActiveSlot;
        }

        public void RestoreState()
        {
            for (int i = 0; i < ranged.Length; i++) ranged[i] = savedRanged[i]?.Clone();
            ActiveSlot = savedActive;
            ActiveSlotChanged?.Invoke();
            Changed?.Invoke();
        }
    }
}
