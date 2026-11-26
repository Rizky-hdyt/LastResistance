using System.Collections.Generic;
using UnityEngine;

namespace LastResistance.Interaction
{
    /// <summary>
    /// Objek yang dipakai dengan E (peti, pintu, tuas, panel, pickup). Penanda "[E]" muncul di atasnya
    /// saat pemain berada dalam jarak interaksi (GDD 6.5, Tabel Data 1).
    /// </summary>
    public abstract class Interactable : MonoBehaviour
    {
        [SerializeField] GameObject prompt;
        [Tooltip("Area objek untuk mengukur jarak ke pemain")]
        [SerializeField] Collider2D area;

        public static readonly List<Interactable> All = new List<Interactable>();

        public virtual bool CanInteract => true;

        protected virtual void OnEnable() => All.Add(this);
        protected virtual void OnDisable() => All.Remove(this);

        public void SetPromptVisible(bool visible)
        {
            if (prompt != null) prompt.SetActive(visible && CanInteract);
        }

        /// <summary>Jarak terdekat antara area objek dan collider pemain (tile).</summary>
        public float DistanceTo(Collider2D player) => Physics2D.Distance(area, player).distance;

        public abstract void Interact(GameObject player);
    }
}
