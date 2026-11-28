using System.Collections;
using System.Collections.Generic;
using LastResistance.Meta;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastResistance.Core
{
    /// <summary>
    /// Masuk level (usulan, revisi 28 November 2026): layar tertutup kabut malam, lalu kabut menipis dan tersibak ke kiri
    /// dan kanan sambil kamera mundur (zoom out) dari dekat karakter ke pandangan normal, jadi karakter tidak langsung
    /// muncul begitu saja. Kendali, HUD, dan timer area baru aktif setelah selesai (GDD A.8: timer mulai saat pemain bisa
    /// mengendalikan karakter). Versi penuh hanya saat pertama kali masuk area dalam satu sesi; setelah Ulangi Area cukup
    /// kabut singkat.
    /// </summary>
    public class LevelIntro : MonoBehaviour
    {
        [SerializeField] Camera cam;
        [SerializeField] PixelPerfectCamera pixelCamera;
        [SerializeField] AreaTimer timer;
        [Tooltip("HUD yang muncul setelah masuk level")]
        [SerializeField] CanvasGroup hud;
        [Tooltip("Lapisan kabut rata yang menutup layar")]
        [SerializeField] Image fogBase;
        [Tooltip("Gumpalan kabut yang tersibak ke kiri (indeks genap) dan kanan (indeks ganjil)")]
        [SerializeField] Image[] fogClouds;

        [Header("Waktu (usulan)")]
        [Tooltip("Kabut tebal diam sebelum mulai menipis, detik")]
        [Min(0f)] [SerializeField] float holdTime = 0.4f;
        [Tooltip("Lama kabut menipis dan tersibak, detik")]
        [Min(0.1f)] [SerializeField] float fogClearTime = 1.6f;
        [Tooltip("Zoom out dimulai setelah kabut hampir hilang (karakter sempat terlihat dari dekat), detik dari awal")]
        [Min(0f)] [SerializeField] float zoomDelay = 1.3f;
        [Min(0.1f)] [SerializeField] float zoomTime = 2.2f;
        [Min(0.01f)] [SerializeField] float hudFadeTime = 0.5f;
        [Tooltip("Ukuran pandangan awal relatif pandangan normal (zoom in). Usulan: 0,4")]
        [Range(0.2f, 1f)] [SerializeField] float startZoom = 0.4f;
        [Tooltip("Jarak gumpalan kabut tersibak, piksel UI (layar 640 × 360)")]
        [SerializeField] float cloudTravel = 420f;
        [Tooltip("Versi singkat setelah Ulangi Area, detik")]
        [Min(0.05f)] [SerializeField] float shortFogTime = 0.7f;

        static readonly HashSet<string> played = new HashSet<string>();

        /// <summary>Animasi masuk level sedang berjalan (kendali pemain belum aktif).</summary>
        public static bool Active { get; private set; }

        float zoomFactor = 1f;
        bool overrideZoom;
        Vector2[] cloudStart;
        float[] cloudAlpha;
        float baseAlpha;

        float NormalSize => pixelCamera != null ? pixelCamera.refResolutionY * 0.5f / pixelCamera.assetsPPU : cam.orthographicSize;

        // Nilai statis dikosongkan setiap game dimulai (Editor bisa tanpa domain reload saat masuk Play mode).
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            played.Clear();
            Active = false;
        }

        void Awake()
        {
            Active = true;
            timer.HoldUntilReady();
            if (hud != null) hud.alpha = 0f;
            cloudStart = new Vector2[fogClouds.Length];
            cloudAlpha = new float[fogClouds.Length];
            for (int i = 0; i < fogClouds.Length; i++) { cloudStart[i] = fogClouds[i].rectTransform.anchoredPosition; cloudAlpha[i] = fogClouds[i].color.a; }
            baseAlpha = fogBase.color.a;
            fogBase.gameObject.SetActive(true);
            SetFog(1f, 0f);
        }

        void Start()
        {
            GameplayInput.SetEnabled(false);
            // Dipasang setelah Pixel Perfect Camera aktif, jadi ukuran kamera dari zoom ini yang dipakai saat render.
            RenderPipelineManager.beginCameraRendering += ApplyZoom;
            bool full = played.Add(SceneManager.GetActiveScene().name);
            StartCoroutine(full ? Full() : Short());
        }

        void OnDestroy()
        {
            RenderPipelineManager.beginCameraRendering -= ApplyZoom;
            Active = false;
        }

        void Update()
        {
            if (Active) GameplayInput.SetEnabled(false); // tetap terkunci walau Pause dibuka-tutup selama animasi
        }

        void ApplyZoom(ScriptableRenderContext context, Camera c)
        {
            if (overrideZoom && c == cam) cam.orthographicSize = NormalSize * zoomFactor;
        }

        static float Smooth(float t) => t * t * (3f - 2f * t);

        IEnumerator Full()
        {
            overrideZoom = true;
            zoomFactor = startZoom;
            cam.orthographicSize = NormalSize * startZoom; // CameraFollow memakai ukuran ini di frame pertama
            float total = Mathf.Max(holdTime + fogClearTime, zoomDelay + zoomTime), t = 0f;
            while (t < total)
            {
                t += Time.deltaTime;
                float fog = Mathf.Clamp01((t - holdTime) / fogClearTime);
                float zoom = Mathf.Clamp01((t - zoomDelay) / zoomTime);
                SetFog(1f - Smooth(Mathf.Clamp01(fog * 1.5f)), Smooth(fog));
                zoomFactor = Mathf.Lerp(startZoom, 1f, Smooth(zoom));
                yield return null;
            }
            overrideZoom = false;
            zoomFactor = 1f;
            yield return Finish();
        }

        IEnumerator Short()
        {
            float t = 0f;
            while (t < shortFogTime)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / shortFogTime);
                SetFog(1f - Smooth(p), Smooth(p));
                yield return null;
            }
            yield return Finish();
        }

        IEnumerator Finish()
        {
            SetFog(0f, 1f);
            fogBase.gameObject.SetActive(false);
            foreach (var c in fogClouds) c.gameObject.SetActive(false);
            Active = false;
            GameplayInput.SetEnabled(true);
            timer.Release();
            float t = 0f;
            while (hud != null && t < hudFadeTime)
            {
                t += Time.deltaTime;
                hud.alpha = Mathf.Clamp01(t / hudFadeTime);
                yield return null;
            }
            if (hud != null) hud.alpha = 1f;
        }

        // cover: 1 = kabut rata menutup penuh. drift: 0..1 gumpalan tersibak ke samping dan memudar.
        void SetFog(float cover, float drift)
        {
            var c = fogBase.color; c.a = baseAlpha * cover; fogBase.color = c;
            for (int i = 0; i < fogClouds.Length; i++)
            {
                float dir = i % 2 == 0 ? -1f : 1f;
                fogClouds[i].rectTransform.anchoredPosition = cloudStart[i] + new Vector2(dir * cloudTravel * drift, 12f * drift * (i - 1.5f));
                var cc = fogClouds[i].color; cc.a = cloudAlpha[i] * (1f - drift); fogClouds[i].color = cc;
            }
        }
    }
}
