using LastResistance.Bosses;
using UnityEngine;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Bar HP boss di atas tengah layar (GDD 6.5): nama boss dan bar HP, hanya tampil saat pertarungan boss final. Bar
    /// berkedip saat boss kebal (pindah fase) dan berwarna lebih menyala di fase 3. Boss diisi dengan komponen yang
    /// mengimplementasikan <see cref="IBoss"/>; kosong = bar tidak pernah tampil (Ruined City tidak punya boss lagi).
    /// </summary>
    public class BossHealthBar : MonoBehaviour
    {
        [Tooltip("Komponen boss yang mengimplementasikan IBoss")]
        [SerializeField] MonoBehaviour boss;
        [SerializeField] CanvasGroup group;
        [SerializeField] Image fill;
        [Tooltip("Bagian bar yang turun pelan setelah terkena (usulan tampilan)")]
        [SerializeField] Image trail;
        [SerializeField] Text nameText;
        [SerializeField] Color normalColor = new Color(0.82f, 0.2f, 0.14f);
        [SerializeField] Color rageColor = new Color(1f, 0.36f, 0.12f);

        float shown;

        void Update()
        {
            var b = boss as IBoss;
            bool visible = b != null && b.InBattle;
            group.alpha = Mathf.MoveTowards(group.alpha, visible ? 1f : 0f, Time.unscaledDeltaTime * 3f);
            if (b == null) return;
            nameText.text = b.BossName.ToUpperInvariant();
            float target = b.MaxHP > 0 ? (float)b.HP / b.MaxHP : 0f;
            fill.fillAmount = target;
            shown = shown < target ? target : Mathf.MoveTowards(shown, target, Time.deltaTime * 0.6f);
            trail.fillAmount = shown;
            var c = b.Phase >= 3 ? Color.Lerp(rageColor, normalColor, 0.5f + 0.5f * Mathf.Sin(Time.time * 10f)) : normalColor;
            if (b.IsInvulnerable) c = Color.Lerp(c, Color.white, 0.5f + 0.5f * Mathf.Sin(Time.time * 25f));
            fill.color = c;
        }
    }
}
