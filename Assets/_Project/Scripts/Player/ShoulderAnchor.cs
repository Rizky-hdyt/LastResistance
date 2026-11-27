using UnityEngine;

namespace LastResistance.Player
{
    /// <summary>
    /// Menempelkan titik putar lengan bidik ke bahu pada sprite badan yang sedang tampil. Badan naik-turun saat
    /// bernapas dan berlari, jadi posisi bahu dicatat per sprite (dibuat oleh AgentScripts/ProcessRexGunBody.cs).
    /// </summary>
    public class ShoulderAnchor : MonoBehaviour
    {
        [SerializeField] SpriteRenderer body;
        [SerializeField] Transform aimPivot;
        [Tooltip("Bahu bila sprite badan tidak ada di daftar (unit dari kaki)")]
        [SerializeField] Vector2 defaultShoulder;
        [SerializeField] Sprite[] sprites;
        [Tooltip("Posisi bahu per sprite, unit dari kaki (pivot sprite), saat menghadap kanan")]
        [SerializeField] Vector2[] shoulders;

        Sprite lastSprite;
        Vector2 current;

        void Awake() => current = defaultShoulder;

        void LateUpdate() => Apply();

        /// <summary>Pindahkan titik putar lengan ke bahu sprite badan saat ini.</summary>
        public void Apply()
        {
            var s = body.sprite;
            if (s != lastSprite)
            {
                lastSprite = s;
                int i = System.Array.IndexOf(sprites, s);
                current = i >= 0 ? shoulders[i] : defaultShoulder;
            }
            var feet = body.transform.localPosition;
            float side = Mathf.Sign(body.transform.localScale.x); // badan dibalik saat menghadap kiri
            aimPivot.localPosition = new Vector3(feet.x + current.x * side, feet.y + current.y, 0f);
        }
    }
}
