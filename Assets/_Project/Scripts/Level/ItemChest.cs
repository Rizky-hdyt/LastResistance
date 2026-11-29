using System;
using System.Collections.Generic;
using LastResistance.Core;
using LastResistance.Interaction;
using LastResistance.Inventory;
using LastResistance.Lives;
using LastResistance.Meta;
using LastResistance.UI;
using LastResistance.Weapons;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

namespace LastResistance.Level
{
    /// <summary>
    /// Peti yang dibuka dengan E (GDD 4.3, Tabel Data 4 dan 5).
    /// <b>Peti biasa:</b> 1 item acak. Senjata Uncommon/Rare (4%) atau amunisi 60% / medkit 20% / granat 20%. Jenis isi diundi
    /// sekali saat pertama kali masuk area dan tetap sama setelah respawn dan Game Over (<see cref="RunSession.ChestRoll"/>).
    /// Jenis amunisi baru ditentukan saat peti dibuka, mengikuti salah satu senjata tembak yang dibawa. Jika pemain tidak
    /// membawa senjata tembak, amunisi diganti medkit atau granat (usulan).
    /// <b>Peti persediaan:</b> muncul setelah boss kalah, berisi 1 medkit dan 2 amunisi sesuai senjata yang dibawa, ditambah
    /// peluang senjata Rare 25%. Pintu keluar arena terbuka setelah peti ini dibuka (GDD 2, 9.5).
    /// Isi yang tidak muat di storage tetap di dalam peti dan bisa diambil lagi dengan E. Peti yang dibuka setelah checkpoint
    /// tertutup kembali dengan isi yang sama saat respawn.
    /// </summary>
    public class ItemChest : Interactable, ICheckpointState
    {
        public enum Mode { Regular, Supply }
        enum Kind { Ammo = 0, Medkit = 1, Grenade = 2, Weapon = 3 }

        class Loot
        {
            public ItemData item;
            public RangedWeaponData weapon;
            public int amount;
            public Loot Clone() => (Loot)MemberwiseClone();
        }

        [SerializeField] Mode mode = Mode.Regular;
        [SerializeField] ChestLootData data;
        [SerializeField] SpriteRenderer sprite;
        [SerializeField] Sprite closedSprite;
        [SerializeField] Sprite openSprite;
        [Tooltip("Penanda unik peti di area untuk menyimpan hasil undian. Kosong = nama objek")]
        [SerializeField] string chestId;

        int roll = -1;
        bool opened;
        List<Loot> contents = new List<Loot>();
        bool savedOpened;
        List<Loot> savedContents = new List<Loot>();

        /// <summary>Peti persediaan sudah dibuka (pintu keluar arena terbuka).</summary>
        public event Action Opened;

        public bool IsOpened => opened;
        public Mode ChestMode => mode;
        public override bool CanInteract => !opened || contents.Count > 0;

        void Start()
        {
            if (mode == Mode.Regular)
            {
                string key = SceneManager.GetActiveScene().name + ":" + (string.IsNullOrEmpty(chestId) ? name : chestId);
                roll = RunSession.ChestRoll(key, RollKind);
            }
            SetOpened(false);
        }

        // Undian jenis isi peti biasa: kind × 100 + indeks senjata (kind × 100 untuk item).
        int RollKind()
        {
            if (Random.value < data.weaponChance)
            {
                bool uncommon = Random.value < data.uncommonShare;
                var pool = uncommon ? data.uncommonWeapons : data.rareWeapons;
                int idx = pool != null && pool.Length > 0 ? Random.Range(0, pool.Length) : 0;
                return (int)Kind.Weapon * 100 + (uncommon ? 0 : 50) + idx;
            }
            float r = Random.value;
            if (r < data.ammoChance) return (int)Kind.Ammo * 100;
            if (r < data.ammoChance + data.medkitChance) return (int)Kind.Medkit * 100;
            return (int)Kind.Grenade * 100;
        }

        /// <summary>Isi peti biasa sesuai hasil undian. Bisa dipakai uji untuk memaksa jenis isi.</summary>
        public void ForceRoll(int value) => roll = value;

        // ---------- Isi ----------

        static List<RangedWeaponData> Carried(PlayerWeapons w)
        {
            var list = new List<RangedWeaponData>();
            for (int i = 0; i < 2; i++) { var r = w.GetRanged(i); if (r != null) list.Add(r.data); }
            return list;
        }

        Loot AmmoFor(RangedWeaponData weapon, PlayerStorage storage) =>
            new Loot { item = storage.Catalog.Ammo(weapon.ammoType), amount = weapon.magazineSize * data.ammoMagazines };

        Loot Item(ItemKind kind, int amount, PlayerStorage storage) => new Loot { item = storage.Catalog.First(kind), amount = amount };

        // Tanpa senjata tembak: amunisi diganti medkit atau granat (usulan).
        Loot NoWeaponFallback(PlayerStorage storage) =>
            Random.value < 0.5f ? Item(ItemKind.Medkit, data.medkitAmount, storage) : Item(ItemKind.Grenade, data.grenadeAmount, storage);

        List<Loot> Resolve(PlayerWeapons weapons, PlayerStorage storage)
        {
            var list = new List<Loot>();
            var carried = Carried(weapons);
            if (mode == Mode.Supply)
            {
                if (data.supplyMedkits > 0) list.Add(Item(ItemKind.Medkit, data.supplyMedkits, storage));
                for (int i = 0; i < data.supplyAmmoPickups; i++)
                    list.Add(carried.Count > 0 ? AmmoFor(carried[i % carried.Count], storage) : NoWeaponFallback(storage));
                if (data.rareWeapons != null && data.rareWeapons.Length > 0 && Random.value < data.supplyRareChance)
                    list.Insert(0, new Loot { weapon = data.rareWeapons[Random.Range(0, data.rareWeapons.Length)] });
                return list;
            }

            var kind = (Kind)(roll / 100);
            switch (kind)
            {
                case Kind.Weapon:
                    int rest = roll % 100;
                    var pool = rest >= 50 ? data.rareWeapons : data.uncommonWeapons;
                    if (pool != null && pool.Length > 0) list.Add(new Loot { weapon = pool[Mathf.Clamp(rest % 50, 0, pool.Length - 1)] });
                    break;
                case Kind.Ammo:
                    list.Add(carried.Count > 0 ? AmmoFor(carried[Random.Range(0, carried.Count)], storage) : NoWeaponFallback(storage));
                    break;
                case Kind.Medkit:
                    list.Add(Item(ItemKind.Medkit, data.medkitAmount, storage));
                    break;
                default:
                    list.Add(Item(ItemKind.Grenade, data.grenadeAmount, storage));
                    break;
            }
            return list;
        }

        // ---------- Interaksi ----------

        public override void Interact(GameObject player)
        {
            if (!CanInteract) return;
            var weapons = player.GetComponent<PlayerWeapons>();
            var storage = player.GetComponent<PlayerStorage>();
            if (weapons == null || storage == null) return;

            bool first = !opened;
            if (first)
            {
                contents = Resolve(weapons, storage);
                SetOpened(true);
                GameAudio.Play(SfxId.ChestOpen);
            }

            var got = new List<string>();
            string problem = null;
            for (int i = 0; i < contents.Count; i++)
            {
                var l = contents[i];
                if (l.weapon != null)
                {
                    if (!weapons.TryAddWeapon(l.weapon, l.weapon.magazineSize)) { problem ??= WeaponPickup.WeaponFullMessage; continue; }
                    got.Add($"{l.weapon.weaponName} didapat (tombol {weapons.KeyOf(l.weapon)})");
                    GameAudio.Play(SfxId.WeaponPickup);
                    contents.RemoveAt(i--);
                    continue;
                }
                if (l.item == null) { contents.RemoveAt(i--); continue; }
                var r = storage.TryAdd(l.item, l.amount, out int added);
                if (added > 0) got.Add($"+{added} {l.item.itemName}");
                l.amount -= added;
                if (l.amount <= 0) { contents.RemoveAt(i--); continue; }
                problem ??= r switch
                {
                    PlayerStorage.AddResult.StorageFull => "Storage penuh, sisa isi tetap di peti",
                    PlayerStorage.AddResult.StackFull => $"{l.item.itemName} penuh, sisa isi tetap di peti",
                    _ => "Sebagian tidak muat, sisa isi tetap di peti"
                };
            }
            if (got.Count > 0 && first == false) GameAudio.Play(SfxId.WeaponPickup);

            string msg = string.Join(", ", got);
            if (problem != null) msg = msg.Length > 0 ? $"{msg}. {problem}" : problem;
            if (msg.Length > 0) HintBanner.Show(msg);
            SetPromptVisible(false);
            if (first && mode == Mode.Supply) Opened?.Invoke();
        }

        void SetOpened(bool value)
        {
            opened = value;
            if (sprite != null) sprite.sprite = opened ? openSprite : closedSprite;
            SetPromptVisible(false);
        }

        /// <summary>Isi yang tersisa di peti (untuk uji): nama item × jumlah.</summary>
        public string Describe()
        {
            var parts = new List<string>();
            foreach (var l in contents) parts.Add(l.weapon != null ? l.weapon.weaponName : $"{l.item?.itemName} x{l.amount}");
            return string.Join(", ", parts);
        }

        /// <summary>Jenis isi hasil undian peti biasa: Ammo, Medkit, Grenade, atau Weapon.</summary>
        public string RolledKind => mode == Mode.Supply ? "Supply" : ((Kind)(roll / 100)).ToString();

        public void SaveState()
        {
            savedOpened = opened;
            savedContents = contents.ConvertAll(l => l.Clone());
        }

        public void RestoreState()
        {
            // Peti yang dibuka setelah checkpoint tertutup kembali (GDD 4.3). Jenis isi tetap; jenis amunisi ditentukan lagi saat dibuka.
            contents = savedContents.ConvertAll(l => l.Clone());
            SetOpened(savedOpened);
        }
    }
}
