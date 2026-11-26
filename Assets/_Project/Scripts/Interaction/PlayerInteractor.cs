using LastResistance.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastResistance.Interaction
{
    /// <summary>Memilih objek interaksi terdekat dalam jarak interaksi (Tabel Data 1: 1 tile), menampilkan "[E]", dan memakainya dengan E.</summary>
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] PlayerData data;
        [SerializeField] Collider2D body;

        InputAction interactAction;

        public Interactable Current { get; private set; }

        void Awake()
        {
            interactAction = InputSystem.actions.FindAction("Gameplay/Interact", true);
        }

        void Update()
        {
            Interactable best = null;
            float bestDist = data.interactRange;
            foreach (var it in Interactable.All)
            {
                if (!it.CanInteract) continue;
                float d = it.DistanceTo(body);
                if (d <= bestDist) { bestDist = d; best = it; }
            }
            foreach (var it in Interactable.All) it.SetPromptVisible(it == best);
            Current = best;

            if (best != null && interactAction.WasPressedThisFrame()) best.Interact(gameObject);
        }
    }
}
