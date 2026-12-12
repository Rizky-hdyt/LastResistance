using LastResistance.Core;
using LastResistance.Lives;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LastResistance.Level
{
    /// <summary>
    /// Secret Mission di dalam scene level (GDD A.7, A.8, 2 Transisi ke Secret Mission; usulan revisi 9 Desember 2026:
    /// area tersembunyi di scene yang sama, bukan scene terpisah, agar kondisi level dan timer tetap utuh).
    /// <list type="bullet">
    /// <item>Masuk (pintu tersembunyi, E): pemain pindah ke pintu masuk Secret Mission, kamera dibatasi ke ruangannya, dan
    /// checkpoint di pintu masuk aktif: mati di dalam = kehilangan 1 nyawa dan mengulang dari awal Secret Mission.</item>
    /// <item>Keluar (pintu di dalam, E): pemain kembali ke pintu masuk di area utama. Titik respawn berpindah ke pintu itu
    /// tanpa menyimpan kondisi, jadi amunisi khusus baru aman setelah melewati checkpoint wajib berikutnya (GDD A.8).
    /// Mati sebelum itu = amunisi khusus hilang dan Secret Mission kembali ke kondisi awal.</item>
    /// </list>
    /// Timer area tetap berjalan di dalam Secret Mission (GDD A.8).
    /// </summary>
    public class SecretMission : MonoBehaviour
    {
        [SerializeField] string missionName = "Shelter B-12";
        [Tooltip("Checkpoint tepat di pintu masuk Secret Mission (di dalam)")]
        [SerializeField] Checkpoint entryCheckpoint;
        [Tooltip("Titik kembali di depan pintu tersembunyi area utama. Collider-nya dimatikan: hanya posisi respawn")]
        [SerializeField] Checkpoint returnPoint;
        [SerializeField] CameraFollow cameraFollow;
        [Tooltip("Batas kamera di dalam Secret Mission, tile")]
        [SerializeField] Vector2 cameraMin;
        [SerializeField] Vector2 cameraMax;
        [Tooltip("Cahaya global scene (opsional). Di dalam Secret Mission memakai warna dan intensitas di bawah, di luar kembali ke nilai awal (map revisi 13 Desember 2026: gambar map sudah berisi cahaya sendiri)")]
        [SerializeField] Light2D globalLight;
        [SerializeField] Color insideLightColor = new Color(0.62f, 0.7f, 1f);
        [Min(0f)] [SerializeField] float insideLightIntensity = 0.42f;

        /// <summary>Secret Mission area ini sudah ditemukan (dimasuki), untuk Area Result (GDD 6.9).</summary>
        public static bool FoundThisArea { get; private set; }

        Vector2 levelMin, levelMax;
        Color outsideLightColor;
        float outsideLightIntensity;
        PlayerMovement player;

        public string MissionName => missionName;
        public bool PlayerInside => player != null && Inside(player.transform.position);

        void Awake()
        {
            FoundThisArea = false;
            levelMin = cameraFollow.BoundsMin;
            levelMax = cameraFollow.BoundsMax;
            if (globalLight != null) { outsideLightColor = globalLight.color; outsideLightIntensity = globalLight.intensity; }
        }

        void Start()
        {
            player = FindAnyObjectByType<PlayerMovement>();
            if (LivesManager.Instance != null) LivesManager.Instance.Respawned += UpdateCamera;
        }

        void OnDestroy()
        {
            if (LivesManager.Instance != null) LivesManager.Instance.Respawned -= UpdateCamera;
        }

        bool Inside(Vector2 p) => p.x >= cameraMin.x && p.x <= cameraMax.x && p.y >= cameraMin.y && p.y <= cameraMax.y;

        /// <summary>Kamera mengikuti ruangan tempat pemain berada (dipanggil juga setelah respawn).</summary>
        void UpdateCamera()
        {
            if (PlayerInside) cameraFollow.SetBounds(cameraMin, cameraMax);
            else cameraFollow.SetBounds(levelMin, levelMax);
            if (globalLight != null)
            {
                bool inside = PlayerInside;
                globalLight.color = inside ? insideLightColor : outsideLightColor;
                globalLight.intensity = inside ? insideLightIntensity : outsideLightIntensity;
            }
        }

        public void Enter(PlayerMovement who)
        {
            FoundThisArea = true;
            who.Teleport(entryCheckpoint.RespawnPosition);
            UpdateCamera();
            if (LivesManager.Instance != null) LivesManager.Instance.SetCheckpoint(entryCheckpoint);
            GameAudio.Play(SfxId.DoorOpen);
        }

        public void Exit(PlayerMovement who)
        {
            who.Teleport(returnPoint.RespawnPosition);
            UpdateCamera();
            if (LivesManager.Instance != null) LivesManager.Instance.SetRespawnPoint(returnPoint);
            GameAudio.Play(SfxId.DoorOpen);
        }
    }
}
