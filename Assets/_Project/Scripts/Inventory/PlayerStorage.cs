using System;
using System.Collections.Generic;
using LastResistance.Lives;
using LastResistance.Player;
using LastResistance.Weapons;
using UnityEngine;

namespace LastResistance.Inventory
{
    /// <summary>Isi satu slot storage: satu jenis item dan jumlah tumpukannya.</summary>
    [Serializable]
    public class ItemStack
    {
        public ItemData item;
        public int count;

        public ItemStack(ItemData item, int count)
        {
            this.item = item;
            this.count = count;
        }

        public ItemStack Clone() => new ItemStack(item, count);
    }

    /// <summary>
    /// Storage 6 slot (GDD A.4, A.5, 4.2): setiap jenis item menempati satu slot dengan batas tumpukan sendiri, dan slot
    /// kosong kembali saat tumpukannya habis. Key item disimpan terpisah dan tidak memakai slot. Amunisi di dalam magazine
    /// senjata tidak memakai slot. Isi storage dipulihkan saat respawn seperti saat checkpoint dilewati (GDD A.8).
    /// </summary>
    public class PlayerStorage : MonoBehaviour, ICheckpointState
    {
        public enum AddResult
        {
            /// <summary>Semua item masuk.</summary>
            All,
            /// <summary>Hanya sebagian yang muat; sisanya tetap tergeletak (GDD A.4, usulan).</summary>
            Partial,
            /// <summary>Tumpukan jenis item itu sudah maksimal: "[nama item] penuh" (usulan).</summary>
            StackFull,
            /// <summary>Jenis baru, semua slot terisi: "storage penuh".</summary>
            StorageFull
        }

        [SerializeField] PlayerData data;
        [SerializeField] ItemCatalog catalog;
        [Tooltip("Item yang dibuang jatuh sebagai pickup di lokasi pemain (GDD A.4)")]
        [SerializeField] ItemPickup pickupPrefab;

        ItemStack[] slots;
        readonly List<ItemData> keyItems = new List<ItemData>();
        ItemStack[] savedSlots;
        List<ItemData> savedKeys = new List<ItemData>();

        public ItemCatalog Catalog => catalog;
        public int SlotCount => Slots.Length;
        public IReadOnlyList<ItemData> KeyItems => keyItems;

        /// <summary>Isi storage berubah (HUD, inventory).</summary>
        public event Action Changed;

        ItemStack[] Slots => slots ??= new ItemStack[Mathf.Max(1, data.storageSlots)];

        public ItemStack GetSlot(int index) => index >= 0 && index < Slots.Length ? Slots[index] : null;

        int IndexOf(ItemData item)
        {
            for (int i = 0; i < Slots.Length; i++) if (Slots[i] != null && Slots[i].item == item) return i;
            return -1;
        }

        public int Count(ItemData item)
        {
            if (item == null) return 0;
            if (item.kind == ItemKind.Key) return keyItems.Contains(item) ? 1 : 0;
            int i = IndexOf(item);
            return i < 0 ? 0 : Slots[i].count;
        }

        public int CountAmmo(AmmoType type) => Count(catalog.Ammo(type));
        public int CountKind(ItemKind kind) => Count(catalog.First(kind));

        /// <summary>Ambil item ke storage mengikuti aturan GDD A.4. <paramref name="added"/> = jumlah yang benar-benar masuk.</summary>
        public AddResult TryAdd(ItemData item, int amount, out int added)
        {
            added = 0;
            if (item == null || amount <= 0) return AddResult.All;
            if (item.kind == ItemKind.Key)
            {
                if (!keyItems.Contains(item)) keyItems.Add(item);
                added = amount;
                Changed?.Invoke();
                return AddResult.All;
            }

            int i = IndexOf(item);
            if (i >= 0)
            {
                int space = item.maxStack - Slots[i].count;
                if (space <= 0) return AddResult.StackFull;
                added = Mathf.Min(space, amount);
                Slots[i].count += added;
            }
            else
            {
                i = Array.IndexOf(Slots, null);
                if (i < 0) return AddResult.StorageFull;
                added = Mathf.Min(item.maxStack, amount);
                Slots[i] = new ItemStack(item, added);
            }
            Changed?.Invoke();
            return added < amount ? AddResult.Partial : AddResult.All;
        }

        /// <summary>Kurangi tumpukan (reload, lempar granat, medkit). Slot kosong kembali saat habis. Kembalikan jumlah yang diambil.</summary>
        public int Remove(ItemData item, int amount)
        {
            int i = IndexOf(item);
            if (i < 0 || amount <= 0) return 0;
            int take = Mathf.Min(amount, Slots[i].count);
            Slots[i].count -= take;
            if (Slots[i].count <= 0) Slots[i] = null;
            Changed?.Invoke();
            return take;
        }

        /// <summary>Isi storage diganti dengan bekal tersimpan (Pilih Arena, GDD 2). Key item tidak dibawa antar-area.</summary>
        public void ImportSlots(System.Collections.Generic.IList<(ItemData item, int count)> stacks)
        {
            for (int i = 0; i < Slots.Length; i++) Slots[i] = i < stacks.Count ? new ItemStack(stacks[i].item, Mathf.Min(stacks[i].count, stacks[i].item.maxStack)) : null;
            keyItems.Clear();
            Changed?.Invoke();
        }

        /// <summary>Pakai key item (otomatis saat interaksi dengan pintu atau panel, GDD 4.3). False jika tidak dibawa.</summary>
        public bool RemoveKey(ItemData key)
        {
            if (key == null || !keyItems.Remove(key)) return false;
            Changed?.Invoke();
            return true;
        }

        /// <summary>Buang seluruh tumpukan di slot ini (G atau drag keluar inventory). Item jatuh sebagai pickup (GDD A.4).</summary>
        public bool Drop(int index)
        {
            var s = GetSlot(index);
            if (s == null) return false;
            Slots[index] = null;
            if (pickupPrefab != null) Instantiate(pickupPrefab, GroundPoint(transform.position), Quaternion.identity).Init(s.item, s.count);
            Changed?.Invoke();
            return true;
        }

        /// <summary>Titik di tanah tepat di bawah posisi ini (tempat item atau senjata yang dibuang jatuh).</summary>
        public static Vector2 GroundPoint(Vector2 from)
        {
            var hit = Physics2D.Raycast(from, Vector2.down, 4f, 1 << 6); // layer 6 = Ground
            return hit.collider != null ? hit.point : from + Vector2.down;
        }

        public void SaveState()
        {
            savedSlots = new ItemStack[Slots.Length];
            for (int i = 0; i < Slots.Length; i++) savedSlots[i] = Slots[i]?.Clone();
            savedKeys = new List<ItemData>(keyItems);
        }

        public void RestoreState()
        {
            if (savedSlots == null) return;
            for (int i = 0; i < Slots.Length; i++) Slots[i] = savedSlots[i]?.Clone();
            keyItems.Clear();
            keyItems.AddRange(savedKeys);
            Changed?.Invoke();
        }
    }
}
