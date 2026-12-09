using System;
using LastResistance.Combat;
using LastResistance.Inventory;
using LastResistance.Lives;
using LastResistance.Player;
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
    /// Loadout pemain (GDD A.4, 4.1, 6.6, revisi 9 Desember 2026): 1 melee permanen + 1 senjata tembak tetap per karakter
    /// (Rex shotgun, Kai rifle) yang dibawa sejak awal dan tidak bisa ditukar atau dibuang. Tombol 1 = melee, 2 = slot 1
    /// (amunisi biasa), 3 = slot 2 (amunisi khusus dari Secret Mission; belum dibuat, slot 2 masih kosong).
    /// Tingkat senjata Common → Uncommon → Rare naik lewat kit upgrade (<see cref="TryUpgrade"/>).
    /// Cadangan amunisi disimpan di storage 6 slot (<see cref="PlayerStorage"/>).
    /// </summary>
    public class PlayerWeapons : MonoBehaviour, ICheckpointState
    {
        [SerializeField] MeleeData melee;
        [SerializeField] PlayerStorage storage;
        [Tooltip("Senjata tetap per tingkat dan bekal awal (GDD 4.1)")]
        [SerializeField] CharacterData character;

        readonly RangedWeaponSlot[] ranged = new RangedWeaponSlot[2];
        InputAction selectMelee, selectRanged1, selectRanged2;

        // Salinan kondisi saat checkpoint/masuk area.
        readonly RangedWeaponSlot[] savedRanged = new RangedWeaponSlot[2];
        WeaponSlot savedActive;
        int savedLevel;

        public MeleeData Melee => melee;
        public PlayerStorage Storage => storage;
        public WeaponSlot ActiveSlot { get; private set; } = WeaponSlot.Melee;
        public RangedWeaponSlot ActiveRanged => ActiveSlot == WeaponSlot.Melee ? null : ranged[(int)ActiveSlot - 1];

        /// <summary>Tingkat senjata tetap: 0 Common, 1 Uncommon, 2 Rare.</summary>
        public int WeaponLevel { get; private set; }
        public int MaxWeaponLevel => character != null ? Mathf.Max(0, CountLevels() - 1) : 0;
        public bool CanUpgrade => WeaponLevel < MaxWeaponLevel;

        /// <summary>Senjata aktif berganti (reload dibatalkan).</summary>
        public event Action ActiveSlotChanged;
        /// <summary>Isi loadout atau amunisi magazine berubah (untuk HUD dan inventory).</summary>
        public event Action Changed;

        void Awake()
        {
            selectMelee = InputSystem.actions.FindAction("Gameplay/SelectMelee", true);
            selectRanged1 = InputSystem.actions.FindAction("Gameplay/SelectRanged1", true);
            selectRanged2 = InputSystem.actions.FindAction("Gameplay/SelectRanged2", false);
            EquipStartingWeapon();
        }

        int CountLevels()
        {
            int n = 0;
            foreach (var w in character.weaponLevels) { if (w == null) break; n++; }
            return n;
        }

        // GDD 4.1: senjata karakter dibawa sejak awal Ruined City, magazine penuh + sekitar 1 magazine cadangan di storage.
        // Dijalankan di Awake, sebelum LivesManager menyimpan kondisi masuk area (Start).
        void EquipStartingWeapon()
        {
            if (character == null || CountLevels() == 0 || ranged[0] != null) return;
            var w = character.weaponLevels[0];
            WeaponLevel = 0;
            ranged[0] = new RangedWeaponSlot(w, w.magazineSize);
            if (storage != null && character.startingReserveMagazines > 0)
                AddAmmo(w.ammoType, w.magazineSize * character.startingReserveMagazines, out _);
            ActiveSlot = WeaponSlot.Ranged1;
        }

        void Update()
        {
            if (selectMelee.WasPressedThisFrame()) Select(WeaponSlot.Melee);
            if (selectRanged1.WasPressedThisFrame()) Select(WeaponSlot.Ranged1);
            if (selectRanged2 != null && selectRanged2.WasPressedThisFrame()) Select(WeaponSlot.Ranged2);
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

        /// <summary>
        /// Kit upgrade (GDD 4.1, 4.3): senjata tetap naik 1 tingkat. Isi magazine dipertahankan. False jika sudah Rare.
        /// </summary>
        public bool TryUpgrade()
        {
            if (!CanUpgrade || ranged[0] == null) return false;
            WeaponLevel++;
            ranged[0].data = character.weaponLevels[WeaponLevel];
            Changed?.Invoke();
            return true;
        }

        /// <summary>Senjata tembak tetap tidak bisa dibuang (GDD A.4).</summary>
        public bool CanDrop(int index) => false;

        /// <summary>Senjata tembak tetap tidak bisa dibuang (GDD A.4), jadi selalu false.</summary>
        public bool DropRanged(int index) => CanDrop(index);

        /// <summary>Cadangan amunisi jenis ini di storage (angka kanan "6 / 24" di HUD).</summary>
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
            savedLevel = WeaponLevel;
        }

        public void RestoreState()
        {
            for (int i = 0; i < ranged.Length; i++) ranged[i] = savedRanged[i]?.Clone();
            ActiveSlot = savedActive;
            WeaponLevel = savedLevel;
            ActiveSlotChanged?.Invoke();
            Changed?.Invoke();
        }
    }
}
