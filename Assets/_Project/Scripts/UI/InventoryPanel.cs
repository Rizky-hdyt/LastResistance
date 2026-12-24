using LastResistance.Core;
using LastResistance.Inventory;
using LastResistance.Lives;
using LastResistance.Weapons;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Panel Inventory (Tab, GDD 6.6): loadout senjata (melee permanen, ranged slot 1, ranged slot 2), storage 6 slot
    /// (2 × 3), dan baris key item. Game dan timer tetap berjalan (GDD A.8). Selama panel terbuka, klik kiri dipakai untuk
    /// memilih dan menyeret item, jadi pemain tidak bisa menembak; gerak dengan keyboard tetap bisa (usulan).
    /// Membuang: pilih item lalu tekan G, atau seret item keluar panel. Item atau senjata jatuh sebagai pickup (GDD A.4).
    /// </summary>
    public class InventoryPanel : MonoBehaviour
    {
        [SerializeField] PlayerWeapons weapons;
        [SerializeField] PlayerStorage storage;
        [Tooltip("Medkit dipakai dari inventory: pilih medkit lalu C, atau klik kanan medkit")]
        [SerializeField] LastResistance.Player.PlayerMedkit medkit;

        [Header("Tampilan")]
        [SerializeField] GameObject panel;
        [Tooltip("Lapisan gelap selayar di belakang panel: dunia game diredupkan agar fokus ke inventory (boleh kosong)")]
        [SerializeField] GameObject dimmer;
        [Tooltip("Area panel: item yang dilepas di luar area ini dibuang")]
        [SerializeField] RectTransform panelArea;
        [SerializeField] InventorySlotView meleeSlot;
        [SerializeField] InventorySlotView[] rangedSlots;
        [SerializeField] InventorySlotView[] storageSlots;
        [SerializeField] InventorySlotView[] keySlots;
        [Tooltip("Nama item yang dipilih")]
        [SerializeField] Text infoTitle;
        [Tooltip("Keterangan item yang dipilih")]
        [SerializeField] Text infoText;
        [Tooltip("Ikon yang mengikuti kursor saat item diseret")]
        [SerializeField] Image dragIcon;

        const string DefaultTitle = "Pilih item", DefaultInfo = "Klik item untuk melihat isinya. Seret keluar untuk membuang.";

        static InventoryPanel instance;
        InputAction toggleAction, dropAction, useMedkitAction;
        InventorySlotView selected, dragging;

        /// <summary>Panel inventory sedang terbuka (klik kiri tidak menembak).</summary>
        public static bool IsOpen => instance != null && instance.panel.activeSelf;

        void Awake()
        {
            instance = this;
            toggleAction = InputSystem.actions.FindAction("Gameplay/Inventory", true);
            dropAction = InputSystem.actions.FindAction("Gameplay/DropItem", true);
            useMedkitAction = InputSystem.actions.FindAction("Gameplay/UseMedkit", true);
            meleeSlot.Bind(this, InventorySlotView.SlotKind.Melee, 0);
            for (int i = 0; i < rangedSlots.Length; i++) rangedSlots[i].Bind(this, InventorySlotView.SlotKind.Ranged, i);
            for (int i = 0; i < storageSlots.Length; i++) storageSlots[i].Bind(this, InventorySlotView.SlotKind.Storage, i);
            for (int i = 0; i < keySlots.Length; i++) keySlots[i].Bind(this, InventorySlotView.SlotKind.Key, i);
            panel.SetActive(false);
            if (dimmer != null) dimmer.SetActive(false);
            dragIcon.enabled = false;
        }

        void OnDestroy()
        {
            if (instance == this) instance = null;
        }

        /// <summary>Tutup panel (dipanggil saat pause, Game Over, dan area selesai).</summary>
        public static void CloseIfOpen()
        {
            if (IsOpen) instance.SetOpen(false);
        }

        bool CanOpen => !LevelIntro.Active && !LastResistance.Level.AreaExit.AreaFinished
                        && (LivesManager.Instance == null || (!LivesManager.Instance.IsGameOver && !LivesManager.Instance.IsDying));

        void Update()
        {
            if (toggleAction.WasPressedThisFrame())
            {
                if (IsOpen) SetOpen(false);
                else if (CanOpen) SetOpen(true);
            }
            if (!IsOpen) return;
            if (!CanOpen) { SetOpen(false); return; }
            if (dropAction.WasPressedThisFrame() && selected != null) Drop(selected);
            if (useMedkitAction.WasPressedThisFrame()) UseItem(selected != null && IsMedkit(selected) ? selected : FirstMedkitSlot());
            Refresh();
        }

        void SetOpen(bool open)
        {
            panel.SetActive(open);
            if (dimmer != null) dimmer.SetActive(open);
            selected = null;
            dragging = null;
            dragIcon.enabled = false;
            Info((DefaultTitle, DefaultInfo));
            GameAudio.Play(open ? SfxId.UiPause : SfxId.UiResume); // usulan: suara buka/tutup panel sama seperti Pause
            if (open) Refresh();
        }

        // ---------- Isi kotak ----------

        void Refresh()
        {
            meleeSlot.Show(weapons.Melee.icon, "", selected == meleeSlot); // melee tanpa amunisi; angka di slot ranged = isi magazine
            for (int i = 0; i < rangedSlots.Length; i++)
            {
                var r = weapons.GetRanged(i);
                rangedSlots[i].Show(r == null ? null : r.special != null && r.special.item != null ? r.special.item.icon : r.data.icon, r != null ? r.ammoInMagazine.ToString() : "", selected == rangedSlots[i]);
            }
            for (int i = 0; i < storageSlots.Length; i++)
            {
                var s = storage.GetSlot(i);
                storageSlots[i].Show(s?.item.icon, s != null ? s.count.ToString() : "", selected == storageSlots[i]);
            }
            var keys = storage.KeyItems;
            for (int i = 0; i < keySlots.Length; i++)
                keySlots[i].Show(i < keys.Count ? keys[i].icon : null, "", selected == keySlots[i]);
        }

        void Info((string title, string text) info)
        {
            infoTitle.text = info.title;
            infoText.text = info.text;
        }

        (string title, string text) Describe(InventorySlotView v)
        {
            switch (v.Kind)
            {
                case InventorySlotView.SlotKind.Melee:
                    return (weapons.Melee.weaponName, "Melee permanen, tidak bisa dibuang.");
                case InventorySlotView.SlotKind.Ranged:
                    var r = weapons.GetRanged(v.Index);
                    if (r == null) return ("Slot kosong", v.Index == 1 ? "Untuk amunisi khusus dari Secret Mission." : "Belum ada senjata.");
                    string ammo = $"Magazine {r.ammoInMagazine}/{r.data.magazineSize}, cadangan {weapons.GetReserve(r.ammo)}.";
                    if (r.special != null) return (r.special.displayName, ammo);
                    return ($"{r.data.weaponName} {r.data.rarity}", ammo + " Tidak bisa dibuang.");
                case InventorySlotView.SlotKind.Storage:
                    var s = storage.GetSlot(v.Index);
                    if (s == null) return ("Slot kosong", "Item yang diambil masuk ke sini.");
                    return ($"{s.item.itemName} {s.count}/{s.item.maxStack}", s.item.kind == ItemKind.Medkit
                        ? $"Tekan {KeyNames.First(useMedkitAction)} atau klik kanan untuk memakai."
                        : $"Tekan {KeyNames.First(dropAction)} atau seret keluar panel untuk membuang.");
                default:
                    var keys = storage.KeyItems;
                    return (v.Index < keys.Count ? keys[v.Index].itemName : "Slot kosong", "Key item tidak memakai slot storage.");
            }
        }

        bool HasContent(InventorySlotView v) => v.Kind switch
        {
            InventorySlotView.SlotKind.Ranged => weapons.GetRanged(v.Index) != null && weapons.CanDrop(v.Index),
            InventorySlotView.SlotKind.Storage => storage.GetSlot(v.Index) != null,
            _ => false // melee permanen, senjata tetap, dan key item tidak bisa dibuang
        };

        // ---------- Aksi ----------

        public void Select(InventorySlotView v)
        {
            selected = v;
            Info(Describe(v));
            GameAudio.Play(SfxId.UiClick);
        }

        bool IsMedkit(InventorySlotView v)
        {
            if (v == null || v.Kind != InventorySlotView.SlotKind.Storage) return false;
            var s = storage.GetSlot(v.Index);
            return s != null && s.item.kind == ItemKind.Medkit;
        }

        InventorySlotView FirstMedkitSlot()
        {
            foreach (var v in storageSlots) if (IsMedkit(v)) return v;
            return null;
        }

        /// <summary>Pakai item dari inventory (sekarang hanya medkit): panel ditutup, lalu medkit dipakai seperti tombol C.</summary>
        public void UseItem(InventorySlotView v)
        {
            if (!IsMedkit(v))
            {
                Info(v == null ? ("Medkit", "Tidak ada medkit di storage.") : (Describe(v).title, "Tidak bisa dipakai dari inventory."));
                return;
            }
            if (medkit == null) return;
            SetOpen(false);
            if (!medkit.TryUse()) HintBanner.Show(medkit.IsUsing ? "Medkit sedang dipakai" : "Medkit tidak bisa dipakai sekarang");
        }

        void Drop(InventorySlotView v)
        {
            if (!HasContent(v))
            {
                Info(Describe(v));
                return;
            }
            string what = v.Kind == InventorySlotView.SlotKind.Ranged ? weapons.GetRanged(v.Index).data.weaponName : storage.GetSlot(v.Index).item.itemName;
            bool ok = v.Kind == InventorySlotView.SlotKind.Ranged ? weapons.DropRanged(v.Index) : storage.Drop(v.Index);
            if (!ok) return;
            Info((what, "Dibuang."));
            GameAudio.Play(SfxId.UiClick);
            selected = null;
            Refresh();
        }

        public void BeginDrag(InventorySlotView v, PointerEventData e)
        {
            if (e.button != PointerEventData.InputButton.Left || !HasContent(v)) return;
            dragging = v;
            selected = v;
            Info(Describe(v));
            dragIcon.sprite = v.Kind == InventorySlotView.SlotKind.Ranged ? weapons.GetRanged(v.Index).data.icon : storage.GetSlot(v.Index).item.icon;
            dragIcon.rectTransform.sizeDelta = dragIcon.sprite.rect.size;
            dragIcon.enabled = true;
            Drag(e);
        }

        public void Drag(PointerEventData e)
        {
            if (dragging == null) return;
            var parent = (RectTransform)dragIcon.rectTransform.parent;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, e.position, e.pressEventCamera, out var local))
                dragIcon.rectTransform.anchoredPosition = local;
        }

        public void EndDrag(InventorySlotView v, PointerEventData e)
        {
            if (dragging == null) return;
            dragIcon.enabled = false;
            var d = dragging;
            dragging = null;
            // Dilepas di luar panel = dibuang (GDD 6.6).
            if (!RectTransformUtility.RectangleContainsScreenPoint(panelArea, e.position, e.pressEventCamera)) Drop(d);
        }
    }
}
