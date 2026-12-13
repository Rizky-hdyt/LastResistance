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
    /// <b>Peti biasa:</b> 1 item acak. Kit upgrade (4%) atau amunisi 60% / medkit 20% / granat 20%. Jenis isi diundi
    /// sekali saat pertama kali masuk area dan tetap sama setelah respawn dan Game Over (<see cref="RunSession.ChestRoll"/>).
    /// Amunisi mengikuti senjata tetap pemain. Kit upgrade saat senjata sudah Rare diganti amunisi (GDD 4.3: item biasa).
    /// <b>Peti persediaan:</b> berisi 1 medkit dan 2 amunisi, ditambah peluang kit upgrade 25% (revisi GDD 9 Desember 2026).
    /// Isi yang tidak muat di storage tetap di dalam peti dan bisa diambil lagi dengan E. Peti yang dibuka setelah checkpoint
    /// tertutup kembali dengan isi yang sama saat respawn.
    /// </summary>
    public class ItemChest : Interactable, ICheckpointState
    {
        public enum Mode { Regular, Supply, Secret }
        enum Kind { Ammo = 0, Medkit = 1, Grenade = 2, Upgrade = 3 }

        class Loot
        {
            public ItemData item;
            public bool upgrade; // kit upgrade: senjata tetap naik 1 tingkat
            public SpecialAmmoData special; // amunisi khusus peti Secret Mission (amount = jumlah peluru)
            public int amount;
            public Loot Clone() => (Loot)MemberwiseClone();
        }

        [SerializeField] Mode mode = Mode.Regular;
        [SerializeField] ChestLootData data;
        [Tooltip("Peti Secret Mission: amunisi khusus hadiahnya (GDD 4.3). Jumlah peluru dari CharacterData (Tabel Data 4)")]
        [SerializeField] SpecialAmmoData specialAmmo;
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
        /// <summary>Peti Secret Mission terkunci sampai misi ruang rahasia selesai (SecretObjectiveGroup, usulan revisi
        /// 13 Desember 2026).</summary>
        public bool Locked { get; set; }
        [Tooltip("Pesan saat peti masih terkunci")]
        [SerializeField] string lockedMessage = "Peti terkunci. Selesaikan misi rahasia dulu";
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

        // Undian jenis isi peti biasa: kind × 100.
        int RollKind()
        {
            if (Random.value < data.upgradeChance) return (int)Kind.Upgrade * 100;
            float r = Random.value;
            if (r < data.ammoChance) return (int)Kind.Ammo * 100;
            if (r < data.ammoChance + data.medkitChance) return (int)Kind.Medkit * 100;
            return (int)Kind.Grenade * 100;
        }

        /// <summary>Isi peti biasa sesuai hasil undian. Bisa dipakai uji untuk memaksa jenis isi.</summary>
        public void ForceRoll(int value) => roll = value;

        // ---------- Isi ----------

        Loot AmmoFor(RangedWeaponData weapon, PlayerStorage storage) =>
            new Loot { item = storage.Catalog.Ammo(weapon.ammoType), amount = weapon.magazineSize * data.ammoMagazines };

        Loot Item(ItemKind kind, int amount, PlayerStorage storage) => new Loot { item = storage.Catalog.First(kind), amount = amount };

        // Tanpa senjata tembak (tidak terjadi lagi sejak senjata tetap): amunisi diganti medkit atau granat (usulan).
        Loot NoWeaponFallback(PlayerStorage storage) =>
            Random.value < 0.5f ? Item(ItemKind.Medkit, data.medkitAmount, storage) : Item(ItemKind.Grenade, data.grenadeAmount, storage);

        Loot Ammo(PlayerWeapons weapons, PlayerStorage storage)
        {
            var w = weapons.GetRanged(0); // senjata tetap
            return w != null ? AmmoFor(w.data, storage) : NoWeaponFallback(storage);
        }

        List<Loot> Resolve(PlayerWeapons weapons, PlayerStorage storage)
        {
            var list = new List<Loot>();
            if (mode == Mode.Secret)
            {
                // Peti Secret Mission: isi tetap, amunisi khusus sejumlah peluru karakter (GDD 4.3, Tabel Data 4).
                if (specialAmmo != null) list.Add(new Loot { special = specialAmmo, amount = weapons.Character.specialAmmoRounds });
                return list;
            }
            if (mode == Mode.Supply)
            {
                if (data.supplyMedkits > 0) list.Add(Item(ItemKind.Medkit, data.supplyMedkits, storage));
                for (int i = 0; i < data.supplyAmmoPickups; i++) list.Add(Ammo(weapons, storage));
                if (weapons.CanUpgrade && Random.value < data.supplyUpgradeChance) list.Insert(0, new Loot { upgrade = true });
                return list;
            }

            var kind = (Kind)(roll / 100);
            switch (kind)
            {
                case Kind.Upgrade:
                    // Senjata sudah Rare: peti berisi item biasa (GDD 4.3), yaitu amunisi.
                    list.Add(weapons.CanUpgrade ? new Loot { upgrade = true } : Ammo(weapons, storage));
                    break;
                case Kind.Ammo:
                    list.Add(Ammo(weapons, storage));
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
            if (Locked && !opened)
            {
                GameAudio.Play(SfxId.GunEmpty);
                HintBanner.Show(lockedMessage);
                return;
            }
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
                if (l.upgrade)
                {
                    if (weapons.TryUpgrade())
                    {
                        got.Add(UpgradeMessage(weapons));
                        GameAudio.Play(SfxId.WeaponPickup);
                    }
                    contents.RemoveAt(i--);
                    continue;
                }
                if (l.special != null)
                {
                    int took = weapons.AddSpecialAmmo(l.special, l.amount);
                    if (took > 0) { got.Add($"+{took} {l.special.displayName} (tombol 3)"); GameAudio.Play(SfxId.WeaponPickup); }
                    l.amount -= took;
                    if (l.amount <= 0) { contents.RemoveAt(i--); continue; }
                    problem ??= "Storage penuh, sisa amunisi tetap di peti";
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

        /// <summary>Notifikasi kit upgrade (GDD 6.5, usulan): "Kit upgrade: Shotgun naik ke Uncommon".</summary>
        public static string UpgradeMessage(PlayerWeapons weapons)
        {
            var w = weapons.GetRanged(0)?.data;
            return w == null ? "Kit upgrade" : $"Kit upgrade: {w.weaponName} naik ke {w.rarity}";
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
            foreach (var l in contents) parts.Add(l.upgrade ? "Kit upgrade" : l.special != null ? $"{l.special.displayName} x{l.amount}" : $"{l.item?.itemName} x{l.amount}");
            return string.Join(", ", parts);
        }

        /// <summary>Jenis isi hasil undian peti biasa: Ammo, Medkit, Grenade, atau Upgrade.</summary>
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
