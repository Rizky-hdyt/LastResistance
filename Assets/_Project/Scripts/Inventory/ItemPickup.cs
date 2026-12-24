using LastResistance.Core;
using LastResistance.Interaction;
using LastResistance.Lives;
using LastResistance.UI;
using UnityEngine;

namespace LastResistance.Inventory
{
    /// <summary>
    /// Item tergeletak (amunisi, medkit, granat, key item), diambil dengan E ke storage (GDD A.4, 4.3). Jika tidak muat
    /// semua, sisanya tetap tergeletak (usulan). Item yang dibuang pemain hanya bisa diambil lagi selama pemain belum
    /// melewati checkpoint berikutnya (GDD A.4). Respawn: pickup yang muncul setelah checkpoint terakhir dihapus.
    /// </summary>
    public class ItemPickup : Interactable, ICheckpointState
    {
        [SerializeField] SpriteRenderer sprite;
        [Tooltip("Isi pickup yang diletakkan di level. Pickup buangan pemain diisi lewat Init")]
        [SerializeField] ItemData item;
        [Min(1)] [SerializeField] int amount = 1;

        bool dropped;
        bool existedAtSave;
        bool savedActive = true;
        int savedAmount;

        public ItemData Item => item;
        public int Amount => amount;
        public override bool CanInteract => item != null && amount > 0;

        void Start() => RefreshSprite();

        public void Init(ItemData data, int count)
        {
            item = data;
            amount = count;
            dropped = true;
            RefreshSprite();
        }

        void RefreshSprite()
        {
            if (item != null && sprite != null) sprite.sprite = item.worldSprite != null ? item.worldSprite : item.icon;
        }

        public override void Interact(GameObject player)
        {
            var storage = player.GetComponent<PlayerStorage>();
            if (storage == null || !CanInteract) return;
            var result = storage.TryAdd(item, amount, out int added);
            switch (result)
            {
                case PlayerStorage.AddResult.StackFull:
                    HintBanner.Show($"{item.itemName} penuh");
                    return;
                case PlayerStorage.AddResult.StorageFull:
                    HintBanner.Show($"Storage penuh! Buang item lewat inventory ({KeyNames.First("Gameplay/Inventory")})");
                    return;
            }
            amount -= added;
            GameAudio.Play(SfxId.WeaponPickup);
            HintBanner.Show(amount > 0 ? $"+{added} {item.itemName} (sisa {amount} tidak muat)" : $"+{added} {item.itemName}");
            if (amount <= 0) gameObject.SetActive(false);
        }

        public void SaveState()
        {
            // Item buangan tidak bisa diambil lagi setelah checkpoint berikutnya dilewati (GDD A.4).
            if (dropped) { Destroy(gameObject); return; }
            existedAtSave = true;
            savedActive = gameObject.activeSelf;
            savedAmount = amount;
        }

        public void RestoreState()
        {
            if (!existedAtSave) { Destroy(gameObject); return; }
            amount = savedAmount;
            gameObject.SetActive(savedActive);
        }
    }
}
