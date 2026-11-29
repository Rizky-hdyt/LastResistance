using LastResistance.Bosses;
using UnityEngine;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Bar HP boss di atas tengah layar (GDD 6.5): nama boss dan bar HP, hanya tampil saat Boss Battle. Bar berkedip saat
    /// boss kebal (pindah fase) dan berwarna lebih menyala di fase 3 (Rage Mode).
    /// </summary>
    public class BossHealthBar : MonoBehaviour
    {
        [SerializeField] MutatedBrute boss;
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
            bool visible = boss != null && boss.InBattle;
            group.alpha = Mathf.MoveTowards(group.alpha, visible ? 1f : 0f, Time.unscaledDeltaTime * 3f);
            if (boss == null) return;
            nameText.text = boss.BossName.ToUpperInvariant();
            float target = boss.MaxHP > 0 ? (float)boss.HP / boss.MaxHP : 0f;
            fill.fillAmount = target;
            shown = shown < target ? target : Mathf.MoveTowards(shown, target, Time.deltaTime * 0.6f);
            trail.fillAmount = shown;
            var c = boss.Phase >= 3 ? Color.Lerp(rageColor, normalColor, 0.5f + 0.5f * Mathf.Sin(Time.time * 10f)) : normalColor;
            if (boss.IsInvulnerable) c = Color.Lerp(c, Color.white, 0.5f + 0.5f * Mathf.Sin(Time.time * 25f));
            fill.color = c;
        }
    }
}
