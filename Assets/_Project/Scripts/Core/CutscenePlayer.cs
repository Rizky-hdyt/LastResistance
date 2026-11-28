using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastResistance.Core
{
    /// <summary>
    /// Cutscene pembuka (GDD Game Flow, Story Synopsis): panel pixel art berlapis (parallax, elemen bergerak lewat
    /// <see cref="CutsceneMotion"/>), kamera bergeser halus sambil mendekat pelan, narasi bersuara dengan teks diketik,
    /// suasana per panel, bilah sinematik, kartu judul di akhir. Spasi melewati (GDD 6.1), "[Spasi] Lewati" di pojok.
    /// </summary>
    public class CutscenePlayer : MonoBehaviour
    {
        [Serializable]
        public class Panel
        {
            [Tooltip("Induk semua lapisan panel (diaktifkan saat panel tampil)")]
            public GameObject root;
            [TextArea] public string[] lines;
            [Tooltip("Narasi suara per kalimat (urutan sama dengan lines). Boleh kosong")]
            public AudioClip[] voice;
            [Tooltip("Geser kamera horizontal selama panel, tile")]
            public float pan = 2f;
            [Tooltip("Ukuran ortografis kamera di akhir panel (lebih kecil = lebih dekat)")]
            public float zoomEnd = 5.35f;
            [Tooltip("Kilatan putih saat panel mulai (ledakan)")]
            public bool flash;
            [Tooltip("Suasana yang diulang selama panel (angin, dengung, statis radio)")]
            public AudioClip ambience;
            [Range(0f, 1f)] public float ambienceVolume = 0.5f;
            [Tooltip("Efek sekali main (dentuman, geraman) dan detik munculnya sejak panel mulai")]
            public AudioClip[] stingers;
            public float[] stingerTimes;
        }

        [SerializeField] Panel[] panels;
        [SerializeField] Camera cam;
        [SerializeField] Text caption;
        [SerializeField] Image fade;
        [SerializeField] Image flash;
        [SerializeField] RectTransform barTop;
        [SerializeField] RectTransform barBottom;
        [SerializeField] Image title;
        [SerializeField] string nextScene = "Level1_RuinedCity";
        [SerializeField] AudioSource voiceSource;
        [SerializeField] AudioSource ambienceSource;
        [SerializeField] AudioSource stingerSource;
        [Tooltip("Musik dikecilkan ke bagian ini selama narasi (usulan)")]
        [Range(0f, 1f)] [SerializeField] float musicDuck = 0.35f;
        [Header("Tempo (usulan tampilan)")]
        [SerializeField] float charsPerSecond = 30f;
        [SerializeField] float holdAfterLine = 1.2f;
        [SerializeField] float fadeTime = 0.9f;
        [SerializeField] float barHeight = 34f;
        [SerializeField] float titleHold = 2.6f;

        const float BaseSize = 5.625f; // 360 px / 2 / 32 PPU
        InputAction skip;
        bool leaving;

        void Awake()
        {
            skip = InputSystem.actions.FindAction("System/Skip", true);
            foreach (var p in panels) p.root.SetActive(false);
            title.color = new Color(1f, 1f, 1f, 0f);
            flash.color = new Color(1f, 1f, 1f, 0f);
        }

        void Start() => StartCoroutine(Play());

        void Update()
        {
            if (!leaving && skip.WasPressedThisFrame()) StartCoroutine(Leave());
        }

        static float Ease(float k) => k * k * (3f - 2f * k);

        IEnumerator Play()
        {
            fade.color = Color.black;
            caption.text = "";
            StartCoroutine(Bars(0f, barHeight, 1.2f));
            foreach (var p in panels)
            {
                if (leaving) yield break;
                foreach (var q in panels) q.root.SetActive(false);
                Vector3 anchor = p.root.transform.position;
                cam.transform.position = new Vector3(anchor.x - p.pan * 0.5f, anchor.y, cam.transform.position.z);
                cam.orthographicSize = BaseSize;
                p.root.SetActive(true);                                     // CutsceneMotion mencatat posisi kamera awal

                float duration = fadeTime * 2f;
                for (int k = 0; k < p.lines.Length; k++) duration += LineTime(p, k);
                StartCoroutine(MoveCamera(p, anchor, duration));
                StartCoroutine(Ambience(p));
                if (p.stingers != null)
                    for (int s = 0; s < p.stingers.Length; s++)
                        StartCoroutine(Stinger(p.stingers[s], p.stingerTimes != null && s < p.stingerTimes.Length ? p.stingerTimes[s] : 0f));
                if (p.flash) StartCoroutine(Flash());

                yield return Fade(1f, 0f);
                for (int k = 0; k < p.lines.Length; k++)
                {
                    if (leaving) yield break;
                    yield return Line(p, k);
                }
                yield return Fade(0f, 1f);
                caption.text = "";
            }
            if (leaving) yield break;
            // Kartu judul (GDD: judul Last Resistance), lalu masuk Ruined City.
            for (float t = 0f; t < 1.2f && !leaving; t += Time.deltaTime) { title.color = new Color(1f, 1f, 1f, t / 1.2f); yield return null; }
            title.color = Color.white;
            yield return new WaitForSeconds(titleHold);
            yield return Leave();
        }

        IEnumerator Line(Panel p, int k)
        {
            string line = p.lines[k];
            var clip = Voice(p, k);
            float lineStart = Time.time;
            if (clip != null && voiceSource != null)
            {
                voiceSource.volume = GameAudio.EffectsVolume;
                voiceSource.PlayOneShot(clip);
                GameAudio.DuckMusic(musicDuck);
            }
            float cps = clip != null ? Mathf.Max(charsPerSecond, line.Length / Mathf.Max(0.5f, clip.length * 0.8f)) : charsPerSecond;
            caption.color = new Color(caption.color.r, caption.color.g, caption.color.b, 1f);
            for (int i = 1; i <= line.Length && !leaving; i++) { caption.text = line.Substring(0, i); yield return new WaitForSeconds(1f / cps); }
            float wait = LineTime(p, k) - (Time.time - lineStart);
            if (wait > 0.35f)
            {
                yield return new WaitForSeconds(wait - 0.35f);
                for (float t = 0f; t < 0.35f; t += Time.deltaTime) { var c = caption.color; c.a = 1f - t / 0.35f; caption.color = c; yield return null; } // teks pudar sebelum kalimat berikutnya
            }
            else if (wait > 0f) yield return new WaitForSeconds(wait);
            caption.text = "";
            GameAudio.DuckMusic(1f);
        }

        IEnumerator MoveCamera(Panel p, Vector3 anchor, float duration)
        {
            float t0 = Time.time;
            float x0 = anchor.x - p.pan * 0.5f;
            while (!leaving && p.root.activeSelf)
            {
                float k = Mathf.Clamp01((Time.time - t0) / duration), e = Ease(k);
                cam.transform.position = new Vector3(x0 + p.pan * e, anchor.y, cam.transform.position.z);
                cam.orthographicSize = Mathf.Lerp(BaseSize, p.zoomEnd, e);
                if (k >= 1f) break;
                yield return null;
            }
        }

        IEnumerator Bars(float from, float to, float time)
        {
            for (float t = 0f; t < time; t += Time.deltaTime)
            {
                float h = Mathf.Lerp(from, to, Ease(t / time));
                barTop.sizeDelta = new Vector2(barTop.sizeDelta.x, h); barBottom.sizeDelta = new Vector2(barBottom.sizeDelta.x, h);
                yield return null;
            }
            barTop.sizeDelta = new Vector2(barTop.sizeDelta.x, to); barBottom.sizeDelta = new Vector2(barBottom.sizeDelta.x, to);
        }

        IEnumerator Flash()
        {
            yield return new WaitForSeconds(fadeTime * 0.4f);
            for (float t = 0f; t < 1.1f; t += Time.deltaTime) { flash.color = new Color(1f, 1f, 1f, Mathf.Lerp(0.9f, 0f, Ease(t / 1.1f))); yield return null; }
            flash.color = new Color(1f, 1f, 1f, 0f);
        }

        // Suasana panel: pudar keluar suasana lama, lalu pudar masuk yang baru (volume mengikuti efek suara di Settings).
        IEnumerator Ambience(Panel p)
        {
            if (ambienceSource == null) yield break;
            float from = ambienceSource.volume;
            for (float t = 0f; t < fadeTime && ambienceSource.isPlaying; t += Time.deltaTime) { ambienceSource.volume = Mathf.Lerp(from, 0f, t / fadeTime); yield return null; }
            ambienceSource.Stop();
            if (p.ambience == null || leaving) yield break;
            ambienceSource.clip = p.ambience; ambienceSource.loop = true; ambienceSource.volume = 0f; ambienceSource.Play();
            float target = p.ambienceVolume * GameAudio.EffectsVolume;
            for (float t = 0f; t < fadeTime; t += Time.deltaTime) { ambienceSource.volume = Mathf.Lerp(0f, target, t / fadeTime); yield return null; }
            ambienceSource.volume = target;
        }

        IEnumerator Stinger(AudioClip clip, float delay)
        {
            if (clip == null || stingerSource == null) yield break;
            yield return new WaitForSeconds(delay);
            if (!leaving) stingerSource.PlayOneShot(clip, GameAudio.EffectsVolume);
        }

        static AudioClip Voice(Panel p, int k) => p.voice != null && k < p.voice.Length ? p.voice[k] : null;

        // Lama satu kalimat: panjang narasi + jeda pendek, atau waktu ketik + jeda baca jika tanpa suara.
        float LineTime(Panel p, int k)
        {
            float typed = p.lines[k].Length / charsPerSecond + holdAfterLine;
            var clip = Voice(p, k);
            return clip != null ? Mathf.Max(clip.length + 0.5f, Mathf.Min(typed, clip.length + holdAfterLine)) : typed;
        }

        IEnumerator Fade(float from, float to)
        {
            for (float t = 0f; t < fadeTime; t += Time.deltaTime) { fade.color = new Color(0f, 0f, 0f, Mathf.Lerp(from, to, Ease(t / fadeTime))); yield return null; }
            fade.color = new Color(0f, 0f, 0f, to);
        }

        IEnumerator Leave()
        {
            if (leaving) yield break;
            leaving = true;
            if (voiceSource != null) voiceSource.Stop();
            if (stingerSource != null) stingerSource.Stop();
            GameAudio.DuckMusic(1f);
            float a = fade.color.a, av = ambienceSource != null ? ambienceSource.volume : 0f;
            for (float t = 0f; t < 0.5f; t += Time.deltaTime)
            {
                fade.color = new Color(0f, 0f, 0f, Mathf.Lerp(a, 1f, t / 0.5f));
                if (ambienceSource != null) ambienceSource.volume = Mathf.Lerp(av, 0f, t / 0.5f);
                yield return null;
            }
            fade.color = Color.black;
            SceneManager.LoadScene(nextScene);
        }
    }
}
