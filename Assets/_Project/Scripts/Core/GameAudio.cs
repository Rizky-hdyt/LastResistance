using UnityEngine;

namespace LastResistance.Core
{
    /// <summary>
    /// Pemutar audio (GDD 8): BGM area di-loop dan efek suara 2D. Volume musik dan efek suara terpisah (GDD 8.1, 6.8),
    /// nilainya nanti diatur dari Settings.
    /// </summary>
    public class GameAudio : MonoBehaviour
    {
        [SerializeField] SoundLibrary library;
        [SerializeField] AudioClip music;
        [Range(0f, 1f)] [SerializeField] float musicVolume = 0.6f;
        [Range(0f, 1f)] [SerializeField] float sfxVolume = 1f;
        [Tooltip("Variasi pitch acak efek suara agar tidak monoton (usulan)")]
        [Range(0f, 0.2f)] [SerializeField] float pitchVariation = 0.05f;
        [Tooltip("Jumlah efek suara yang bisa berbunyi bersamaan")]
        [Min(1)] [SerializeField] int voices = 12;

        static GameAudio instance;
        AudioSource musicSource;
        AudioSource[] pool;
        int next;

        public float MusicVolume { get => musicVolume; set { musicVolume = Mathf.Clamp01(value); if (musicSource) musicSource.volume = musicVolume; } }
        public float SfxVolume { get => sfxVolume; set => sfxVolume = Mathf.Clamp01(value); }

        void Awake()
        {
            instance = this;
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
            musicSource.volume = musicVolume;
            pool = new AudioSource[voices];
            for (int i = 0; i < voices; i++)
            {
                pool[i] = gameObject.AddComponent<AudioSource>();
                pool[i].playOnAwake = false;
                pool[i].spatialBlend = 0f;
            }
        }

        void OnDestroy()
        {
            if (instance == this) instance = null;
            LastResistance.Meta.GameSettings.Changed -= ApplySettings;
        }

        void Start()
        {
            ApplySettings();
            LastResistance.Meta.GameSettings.Changed += ApplySettings;
            if (music != null) { musicSource.clip = music; musicSource.Play(); }
        }

        // Volume dari Settings (GDD 6.8).
        void ApplySettings()
        {
            MusicVolume = LastResistance.Meta.GameSettings.MusicVolume;
            SfxVolume = LastResistance.Meta.GameSettings.SfxVolume;
        }

        /// <summary>Putar efek suara dari SoundLibrary.</summary>
        public static void Play(SfxId id)
        {
            if (instance == null || instance.library == null) return;
            var e = instance.library.Get(id);
            if (e == null || e.clips == null || e.clips.Length == 0) return;
            bool ui = id == SfxId.UiClick || id == SfxId.UiGameOver || id == SfxId.UiHover || id == SfxId.UiPause || id == SfxId.UiResume;
            instance.PlayInternal(e.clips[Random.Range(0, e.clips.Length)], e.volume, !ui);
        }

        /// <summary>Putar klip langsung (misalnya suara tembak dari data senjata).</summary>
        public static void PlayClip(AudioClip clip, float volume = 1f)
        {
            if (instance == null || clip == null) return;
            instance.PlayInternal(clip, volume, true);
        }

        public static void StopMusic()
        {
            if (instance != null) instance.musicSource.Stop();
        }

        void PlayInternal(AudioClip clip, float volume, bool vary)
        {
            if (clip == null) return;
            var src = pool[next];
            next = (next + 1) % pool.Length;
            src.pitch = vary ? 1f + Random.Range(-pitchVariation, pitchVariation) : 1f;
            src.PlayOneShot(clip, volume * sfxVolume);
        }
    }
}
