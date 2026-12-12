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
    /// HUD (GDD 6.5, gaya 7.5; tampilan HUD kit "Kota Apokaliptik" 12 Desember 2026, hanya indikator yang sudah ada):
    /// kiri atas potret + nama karakter, bar HP beruas (1 ruas = 10 HP) + angka, nyawa, label KRITIS saat HP menipis;
    /// kanan atas timer area dan tombol jeda; kiri bawah senjata aktif, amunisi "isi magazine / cadangan" + bar peluru
    /// beruas, dan petunjuk tombol isi ulang saat magazine kosong; kanan bawah slot medkit dan granat dengan tombolnya.
    /// </summary>
    public class HUD : MonoBehaviour
    {
        [Header("Sumber data")]
        [SerializeField] PlayerHealth health;
        [SerializeField] LivesManager lives;
        [SerializeField] PlayerWeapons weapons;
        [SerializeField] AreaTimer timer;

        [Header("Karakter")]
        [SerializeField] Image portrait;
        [SerializeField] Text nameText;
        [Tooltip("Label \"KRITIS!\" yang berkedip saat HP menipis")]
        [SerializeField] Text criticalText;

        [Header("HP dan nyawa")]
        [SerializeField] SegmentBar hpBar;
        [Tooltip("HP per ruas bar (HUD kit: 1 ruas = 10 HP)")]
        [Min(1)] [SerializeField] int hpPerSegment = 10;
        [SerializeField] Text hpText;
        [SerializeField] Image[] lifeIcons;
        [Tooltip("Ikon nyawa penuh dan kosong. Jika kosong tidak diisi, ikon nyawa yang hilang disembunyikan")]
        [SerializeField] Sprite lifeFull;
        [SerializeField] Sprite lifeEmpty;
        [Tooltip("HP menipis di bawah bagian ini: bar berkedip, angka merah, KRITIS! (GDD 7.5 'menipis'). USULAN: 30%")]
        [Range(0f, 1f)] [SerializeField] float lowHpFraction = 0.3f;
        [SerializeField] Color textColor = new Color(0.957f, 0.914f, 0.847f);
        [SerializeField] Color lowHpColor = new Color(1f, 0.353f, 0.353f);
        [Tooltip("Vignet merah berdenyut saat HP menipis (USULAN tampilan, dari HUD kit)")]
        [SerializeField] Image lowHpVignette;

        [Header("Senjata")]
        [SerializeField] Image weaponIcon;
        [SerializeField] Text ammoText;
        [Tooltip("Nama senjata + tingkat, atau nama amunisi khusus saat slot 2 aktif (GDD 6.5)")]
        [SerializeField] Text weaponLabel;
        [Tooltip("Ikon peluru di samping amunisi; disembunyikan saat memegang senjata melee")]
        [SerializeField] Image ammoIcon;
        [Tooltip("Bar peluru di magazine, 1 ruas = 1 peluru")]
        [SerializeField] SegmentBar ammoBar;
        [Tooltip("Petunjuk tombol isi ulang, tampil saat magazine kosong dan masih ada cadangan")]
        [SerializeField] GameObject reloadHint;
        [SerializeField] Color ammoColor = new Color(0.961f, 0.69f, 0.255f);
        [Tooltip("Magazine dianggap menipis di bawah bagian ini: bar dan angka merah. USULAN tampilan: 1/3")]
        [Range(0f, 1f)] [SerializeField] float lowAmmoFraction = 0.34f;

        [Header("Timer")]
        [SerializeField] Text timerText;

        [Header("Granat dan medkit (GDD 6.5 kanan bawah, usulan)")]
        [SerializeField] PlayerGrenade grenades;
        [SerializeField] Text grenadeText;
        [SerializeField] Image grenadeIcon;
        [SerializeField] PlayerMedkit medkits;
        [SerializeField] Text medkitText;
        [SerializeField] Image medkitIcon;
        [Tooltip("Bingkai slot medkit; berganti ke bingkai terpilih (emas) selama medkit dipakai")]
        [SerializeField] Image medkitSlot;
        [SerializeField] Sprite slotNormal;
        [SerializeField] Sprite slotActive;

        CharacterData shownCharacter;

        void Update()
        {
            // Karakter: potret dan nama mengikuti karakter yang dipilih.
            var ch = weapons.Character;
            if (ch != null && ch != shownCharacter)
            {
                shownCharacter = ch;
                if (portrait != null) { portrait.sprite = ch.hudPortrait != null ? ch.hudPortrait : ch.portrait; portrait.enabled = portrait.sprite != null; }
                if (nameText != null) nameText.text = ch.characterName.ToUpperInvariant();
            }

            // HP: 1 ruas = 10 HP. Menipis → berkedip, angka merah, KRITIS!, vignet.
            float f = health.MaxHP > 0 ? health.CurrentHP / (float)health.MaxHP : 0f;
            bool low = f <= lowHpFraction && !health.IsDead;
            hpBar.Blink = low;
            hpBar.Set(health.CurrentHP, health.MaxHP, Mathf.CeilToInt(health.MaxHP / (float)hpPerSegment));
            hpText.text = health.CurrentHP.ToString();
            hpText.color = low ? lowHpColor : textColor;
            bool blinkOn = Mathf.Repeat(Time.unscaledTime, 0.8f) < 0.5f;
            if (criticalText != null) criticalText.enabled = low && blinkOn;
            if (lowHpVignette != null)
            {
                float a = low ? 0.28f + 0.17f * Mathf.Sin(Time.unscaledTime * 5f) : 0f;
                lowHpVignette.color = new Color(lowHpColor.r, lowHpColor.g * 0.3f, lowHpColor.b * 0.3f, Mathf.MoveTowards(lowHpVignette.color.a, a, Time.unscaledDeltaTime * 2f));
            }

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
                if (ammoBar != null) ammoBar.gameObject.SetActive(false);
                if (reloadHint != null) reloadHint.SetActive(false);
                if (weaponLabel != null) { weaponLabel.text = weapons.Melee.weaponName.ToUpperInvariant(); weaponLabel.color = textColor; }
            }
            else
            {
                bool special = r.special != null;
                weaponIcon.sprite = special && r.special.item != null && r.special.item.icon != null ? r.special.item.icon : r.data.icon;
                int reserve = weapons.GetReserve(r.ammo);
                int mag = r.data.magazineSize;
                bool lowAmmo = r.ammoInMagazine <= Mathf.FloorToInt(mag * lowAmmoFraction);
                ammoText.text = $"{r.ammoInMagazine} / {reserve}";
                ammoText.color = lowAmmo ? lowHpColor : textColor;
                if (ammoIcon != null) ammoIcon.enabled = true;
                bool showReload = r.ammoInMagazine == 0 && reserve > 0;
                if (reloadHint != null) reloadHint.SetActive(showReload);
                if (ammoBar != null)
                {
                    ammoBar.gameObject.SetActive(!showReload);
                    ammoBar.FullColor = lowAmmo ? lowHpColor : (special ? r.special.tint : ammoColor);
                    ammoBar.Set(r.ammoInMagazine, mag, mag);
                }
                if (weaponLabel != null)
                {
                    // Slot 1: nama senjata + tingkat ("SHOTGUN UNCOMMON"). Slot 2: nama amunisi khusus berwarna (GDD 6.5).
                    weaponLabel.text = (special ? r.special.displayName : $"{r.data.weaponName} {r.data.rarity}").ToUpperInvariant();
                    weaponLabel.color = special ? r.special.tint : textColor;
                }
            }

            // Timer area
            timerText.text = AreaTimer.Format(timer.Elapsed);

            // Slot medkit dan granat dari storage: kosong = ikon redup.
            if (grenades != null && grenadeText != null) SetSlot(grenadeIcon, grenadeText, grenades.Count);
            if (medkits != null && medkitText != null)
            {
                SetSlot(medkitIcon, medkitText, medkits.Count);
                if (medkitSlot != null && slotActive != null) medkitSlot.sprite = medkits.IsUsing ? slotActive : slotNormal;
            }
        }

        void SetSlot(Image icon, Text count, int n)
        {
            count.text = "x" + n;
            var c = textColor; c.a = n > 0 ? 1f : 0.45f;
            count.color = c;
            if (icon != null) icon.color = new Color(1f, 1f, 1f, n > 0 ? 1f : 0.3f);
        }
    }
}
