using LastResistance.Health;
using LastResistance.Lives;
using LastResistance.Meta;
using LastResistance.Player;
using LastResistance.Weapons;
using UnityEngine;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// HUD dasar (GDD 6.5, gaya 7.5): kiri atas bar HP dan ikon nyawa, kanan atas timer area,
    /// kiri bawah ikon senjata aktif dan amunisi "isi magazine / cadangan di storage", kanan bawah jumlah granat dan medkit.
    /// </summary>
    public class HUD : MonoBehaviour
    {
        [Header("Sumber data")]
        [SerializeField] PlayerHealth health;
        [SerializeField] LivesManager lives;
        [SerializeField] PlayerWeapons weapons;
        [SerializeField] AreaTimer timer;

        [Header("HP dan nyawa")]
        [SerializeField] Image hpFill;
        [SerializeField] Text hpText;
        [SerializeField] Image[] lifeIcons;
        [Tooltip("Ikon nyawa penuh dan kosong. Jika kosong tidak diisi, ikon nyawa yang hilang disembunyikan")]
        [SerializeField] Sprite lifeFull;
        [SerializeField] Sprite lifeEmpty;
        [Tooltip("Bar HP berubah merah saat HP di bawah bagian ini (GDD 7.5 'menipis'). USULAN: 30%")]
        [Range(0f, 1f)] [SerializeField] float lowHpFraction = 0.3f;
        [SerializeField] Color hpColor = new Color(0.36f, 0.72f, 0.24f);
        [SerializeField] Color lowHpColor = new Color(0.85f, 0.2f, 0.15f);

        [Header("Senjata")]
        [SerializeField] Image weaponIcon;
        [SerializeField] Text ammoText;
        [Tooltip("Nama senjata + tingkat, atau nama amunisi khusus saat slot 2 aktif (GDD 6.5)")]
        [SerializeField] Text weaponLabel;
        [Tooltip("Ikon peluru di samping amunisi; disembunyikan saat memegang senjata melee")]
        [SerializeField] Image ammoIcon;

        [Header("Timer")]
        [SerializeField] Text timerText;

        [Header("Granat dan medkit (GDD 6.5 kanan bawah, usulan)")]
        [SerializeField] PlayerGrenade grenades;
        [SerializeField] Text grenadeText;
        [SerializeField] PlayerMedkit medkits;
        [SerializeField] Text medkitText;

        void Update()
        {
            // HP
            float f = health.MaxHP > 0 ? health.CurrentHP / (float)health.MaxHP : 0f;
            hpFill.fillAmount = f;
            hpFill.color = f <= lowHpFraction ? lowHpColor : hpColor;
            hpText.text = health.CurrentHP.ToString();

            // Nyawa: ikon berkurang saat nyawa hilang (GDD 4.2)
            for (int i = 0; i < lifeIcons.Length; i++)
            {
                if (lifeEmpty != null) lifeIcons[i].sprite = i < lives.Lives ? lifeFull : lifeEmpty; // nyawa hilang = hati kosong
                else lifeIcons[i].enabled = i < lives.Lives;
            }

            // Senjata aktif dan amunisi
            var r = weapons.ActiveRanged;
            if (r == null)
            {
                weaponIcon.sprite = weapons.Melee.icon;
                ammoText.text = "";
                if (ammoIcon != null) ammoIcon.enabled = false;
                if (weaponLabel != null) { weaponLabel.text = weapons.Melee.weaponName.ToUpperInvariant(); weaponLabel.color = Color.white; }
            }
            else
            {
                bool special = r.special != null;
                weaponIcon.sprite = special && r.special.item != null && r.special.item.icon != null ? r.special.item.icon : r.data.icon;
                ammoText.text = $"{r.ammoInMagazine} / {weapons.GetReserve(r.ammo)}";
                if (ammoIcon != null) ammoIcon.enabled = true;
                if (weaponLabel != null)
                {
                    // Slot 1: nama senjata + tingkat ("SHOTGUN UNCOMMON"). Slot 2: nama amunisi khusus berwarna (GDD 6.5).
                    weaponLabel.text = (special ? r.special.displayName : $"{r.data.weaponName} {r.data.rarity}").ToUpperInvariant();
                    weaponLabel.color = special ? r.special.tint : Color.white;
                }
            }

            // Timer area
            timerText.text = AreaTimer.Format(timer.Elapsed);

            // Jumlah granat (Q) dan medkit (C) dari storage
            if (grenades != null && grenadeText != null) grenadeText.text = "x" + grenades.Count;
            if (medkits != null && medkitText != null) medkitText.text = "x" + medkits.Count;
        }
    }
}
