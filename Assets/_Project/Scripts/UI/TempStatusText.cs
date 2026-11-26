using LastResistance.Health;
using LastResistance.Lives;
using LastResistance.Weapons;
using UnityEngine;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// SEMENTARA untuk menguji M4–M5: menampilkan HP, nyawa, senjata aktif, dan amunisi sebagai teks.
    /// Diganti HUD sesuai GDD 6.5 di M7.
    /// </summary>
    public class TempStatusText : MonoBehaviour
    {
        [SerializeField] Text label;
        [SerializeField] PlayerHealth health;
        [SerializeField] LivesManager lives;
        [SerializeField] PlayerWeapons weapons;
        [SerializeField] PlayerGun gun;

        void Update()
        {
            string weapon;
            var r = weapons != null ? weapons.ActiveRanged : null;
            if (weapons == null) weapon = "";
            else if (r == null) weapon = $"[1] {weapons.Melee.weaponName}";
            else
            {
                weapon = $"[2] {r.data.weaponName} {r.ammoInMagazine} / {weapons.GetReserve(r.data.ammoType)}";
                if (gun != null && gun.IsReloading) weapon += $"  Reload {gun.ReloadProgress * 100f:0}%";
            }
            label.text = $"HP {health.CurrentHP}/{health.MaxHP}   Nyawa {lives.Lives}\n{weapon}";
        }
    }
}
