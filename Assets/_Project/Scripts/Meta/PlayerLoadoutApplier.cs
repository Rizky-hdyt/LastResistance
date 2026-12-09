using LastResistance.Inventory;
using LastResistance.Weapons;
using UnityEngine;

namespace LastResistance.Meta
{
    /// <summary>
    /// Saat arena dipilih lewat Pilih Arena, pemain mulai dengan bekal yang tersimpan untuk arena itu (GDD 2). Dijalankan
    /// sebelum LivesManager menyimpan kondisi masuk area, jadi Game Over juga kembali ke bekal ini.
    /// </summary>
    [DefaultExecutionOrder(-150)]
    public class PlayerLoadoutApplier : MonoBehaviour
    {
        [SerializeField] PlayerWeapons weapons;
        [SerializeField] PlayerStorage storage;

        void Start()
        {
            var l = RunSession.PendingLoadout;
            if (l == null) return;
            LoadoutSnapshot.Apply(l, weapons, storage);
            RunSession.PendingLoadout = null;
        }
    }
}
