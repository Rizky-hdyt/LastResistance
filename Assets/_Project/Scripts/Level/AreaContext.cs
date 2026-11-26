using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>Data area yang sedang dimainkan. Satu per scene level.</summary>
    public class AreaContext : MonoBehaviour
    {
        [SerializeField] AreaData data;

        public static AreaContext Current { get; private set; }
        public AreaData Data => data;

        void Awake() => Current = this;
        void OnDestroy() { if (Current == this) Current = null; }
    }
}
