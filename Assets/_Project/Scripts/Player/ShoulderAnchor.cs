using UnityEngine;

namespace LastResistance.Player
{
    /// <summary>
    /// Menempelkan titik asal arah bidik (AimPivot) ke bahu pada sprite badan yang sedang tampil, dan memberi tahu
    /// seberapa jauh badan naik-turun (<see cref="Bob"/>) agar badan atas bidik ikut bergerak. Badan naik-turun saat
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
        [Tooltip("Tinggi bahu saat berdiri diam (GunIdle), unit dari kaki. Acuan naik-turun badan atas")]
        [SerializeField] float restShoulderY = 1.328125f;

        Sprite lastSprite;
        Vector2 current;

        /// <summary>Selisih tinggi bahu frame ini terhadap berdiri diam (unit). Badan atas ikut naik-turun sebesar ini.</summary>
        public float Bob => current.y - restShoulderY;

        void Awake() => current = defaultShoulder;

        void LateUpdate() => Apply();

        /// <summary>Pindahkan titik asal bidik ke bahu sprite badan saat ini.</summary>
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
