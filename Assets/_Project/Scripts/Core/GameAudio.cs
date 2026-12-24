using UnityEngine;

namespace LastResistance.Core
{
    /// <summary>
    /// Pemutar audio (GDD 8): BGM area di-loop dan efek suara 2D. Volume musik dan efek suara terpisah (GDD 8.1, 6.8),
    /// nilainya diatur dari Settings. Saat pertarungan boss, musik area berganti ke musik boss (GDD 8.2).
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
        AudioSource musicSource, bossSource;
        AudioSource[] pool;
        int next;
        readonly float[] nextAllowed = new float[SfxCount]; // per SfxId: waktu paling cepat boleh berbunyi lagi
        readonly int[] lastClip = new int[SfxCount];        // per SfxId: nomor klip terakhir, mulai dari 1
        static readonly int SfxCount = System.Enum.GetValues(typeof(SfxId)).Length;

        public float MusicVolume { get => musicVolume; set { musicVolume = Mathf.Clamp01(value); ApplyMusicVolume(); } }
        float duck = 1f;
        float bossBlend;   // 0 = musik area, 1 = musik boss
        bool bossPlaying;

        /// <summary>Kecilkan musik sementara (misalnya selama narasi cutscene). 1 = normal.</summary>
        public static void DuckMusic(float factor)
        {
            if (instance == null) return;
            instance.duck = Mathf.Clamp01(factor);
            instance.ApplyMusicVolume();
        }

        /// <summary>Volume efek suara dari Settings (narasi memakai volume ini).</summary>
        public static float EffectsVolume => instance != null ? instance.SfxVolume : 1f;
        public float SfxVolume { get => sfxVolume; set => sfxVolume = Mathf.Clamp01(value); }

        void Awake()
        {
            instance = this;
            musicSource = NewMusicSource();
            bossSource = NewMusicSource();
            ApplyMusicVolume();
            pool = new AudioSource[voices];
            for (int i = 0; i < voices; i++)
            {
                pool[i] = gameObject.AddComponent<AudioSource>();
                pool[i].playOnAwake = false;
                pool[i].spatialBlend = 0f;
            }
        }

        AudioSource NewMusicSource()
        {
            var s = gameObject.AddComponent<AudioSource>();
            s.loop = true;
            s.playOnAwake = false;
            s.spatialBlend = 0f;
            return s;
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
            var ear = FindAnyObjectByType<AudioListener>();
            if (ear != null && !ear.TryGetComponent<OutputLimiter>(out _)) ear.gameObject.AddComponent<OutputLimiter>();
        }

        // Pergantian musik area dan boss. Sumber yang sudah tidak terdengar dijeda (area) atau dihentikan (boss).
        void Update()
        {
            float target = bossPlaying ? 1f : 0f;
            if (bossBlend == target) return;
            float fade = library.musicFadeTime;
            bossBlend = fade > 0f ? Mathf.MoveTowards(bossBlend, target, Time.unscaledDeltaTime / fade) : target;
            ApplyMusicVolume();
            if (bossBlend >= 1f) musicSource.Pause();
            else if (bossBlend <= 0f) bossSource.Stop();
        }

        void ApplyMusicVolume()
        {
            if (musicSource == null || bossSource == null) return;
            float v = musicVolume * duck;
            musicSource.volume = v * TrackVolume(music) * (1f - bossBlend);
            bossSource.volume = v * TrackVolume(bossSource.clip) * bossBlend;
        }

        float TrackVolume(AudioClip clip) => library != null && clip != null ? library.TrackVolume(clip) : 1f;

        /// <summary>Ganti ke musik boss dari awal lagu. Tanpa musik boss di SoundLibrary, musik area tetap berbunyi.</summary>
        public static void PlayBossMusic()
        {
            if (instance == null || instance.library == null || instance.library.bossMusic == null) return;
            instance.bossSource.clip = instance.library.bossMusic;
            instance.bossSource.Play();
            instance.bossPlaying = true;
        }

        /// <summary>Kembali ke musik area, dilanjutkan dari tempat terakhir.</summary>
        public static void PlayAreaMusic()
        {
            if (instance == null || !instance.bossPlaying) return;
            instance.bossPlaying = false;
            instance.musicSource.UnPause();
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
            float now = Time.unscaledTime;
            if (now < instance.nextAllowed[(int)id]) return;
            instance.nextAllowed[(int)id] = now + e.minInterval;
            bool ui = id == SfxId.UiClick || id == SfxId.UiGameOver || id == SfxId.UiHover || id == SfxId.UiPause || id == SfxId.UiResume || id == SfxId.AreaClear;
            instance.PlayInternal(instance.NextClip(id, e.clips), e.volume, !ui);
        }

        // Klip acak yang berbeda dari klip sebelumnya, supaya rentetan tembakan tidak terdengar seperti satu suara yang diulang.
        AudioClip NextClip(SfxId id, AudioClip[] clips)
        {
            int i = Random.Range(0, clips.Length);
            if (clips.Length > 1 && i + 1 == lastClip[(int)id]) i = (i + 1) % clips.Length;
            lastClip[(int)id] = i + 1;
            return clips[i];
        }

        /// <summary>
        /// Klip acak dari SoundLibrary dan volumenya (sudah dikali volume efek suara), untuk diputar di AudioSource milik
        /// objek sendiri, misalnya panggilan radio Soldier yang harus terputus saat Soldier itu kalah.
        /// </summary>
        public static AudioClip Pick(SfxId id, out float volume)
        {
            volume = 0f;
            if (instance == null || instance.library == null) return null;
            var e = instance.library.Get(id);
            if (e == null || e.clips == null || e.clips.Length == 0) return null;
            volume = e.volume * instance.sfxVolume;
            return instance.NextClip(id, e.clips);
        }

        public static void StopMusic()
        {
            if (instance == null) return;
            instance.musicSource.Stop();
            instance.bossSource.Stop();
        }

        void PlayInternal(AudioClip clip, float volume, bool vary)
        {
            if (clip == null) return;
            var src = FreeVoice();
            src.pitch = vary ? 1f + Random.Range(-pitchVariation, pitchVariation) : 1f;
            src.PlayOneShot(clip, volume * sfxVolume);
        }

        // Sumber yang sedang diam lebih dulu: mengubah pitch sumber yang masih berbunyi ikut mengubah nada bunyi lamanya.
        AudioSource FreeVoice()
        {
            for (int i = 0; i < pool.Length && pool[next].isPlaying; i++) next = (next + 1) % pool.Length;
            var src = pool[next];
            next = (next + 1) % pool.Length;
            return src;
        }
    }
}
