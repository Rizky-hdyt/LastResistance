using LastResistance.Core;
using LastResistance.Interaction;
using LastResistance.Lives;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Tuas puzzle (GDD 5.3): ditarik dengan E untuk membuka pintu atau barikade. Hanya bisa ditarik sekali. Saat pemain
    /// respawn, tuas dan pintunya kembali ke kondisi saat checkpoint dilewati (GDD A.8, usulan).
    /// </summary>
    public class Lever : Interactable, ICheckpointState
    {
        [Tooltip("Pintu atau barikade yang dibuka tuas ini")]
        [SerializeField] ArenaGate gate;
        [Tooltip("Rintangan yang dimatikan tuas atau katup ini: aliran listrik atau gas beracun (GDD 5.3)")]
        [SerializeField] MonoBehaviour[] hazards;
        [SerializeField] SpriteRenderer sprite;
        [Tooltip("Gambar tuas sebelum dan sesudah ditarik")]
        [SerializeField] Sprite offSprite;
        [SerializeField] Sprite onSprite;

        bool pulled, savedPulled;

        public bool IsPulled => pulled;
        public override bool CanInteract => !pulled;

        void Start() => Apply(true);

        public override void Interact(GameObject player)
        {
            if (pulled) return;
            pulled = true;
            GameAudio.Play(SfxId.UiClick); // bunyi tuas (klip khusus menyusul, GDD 8.3)
            Apply(false);
            SetPromptVisible(false);
        }

        void Apply(bool instant)
        {
            if (sprite != null) sprite.sprite = pulled ? onSprite : offSprite;
            if (gate != null && gate.IsClosed == pulled) gate.Set(!pulled, instant);
            if (hazards != null) foreach (var h in hazards) if (h is IPuzzleSwitchable s) s.SetDisabled(pulled);
        }

        public void SaveState() => savedPulled = pulled;

        public void RestoreState()
        {
            pulled = savedPulled;
            Apply(true);
        }
    }
}
