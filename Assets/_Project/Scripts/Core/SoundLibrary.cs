using System;
using System.Collections.Generic;
using UnityEngine;

namespace LastResistance.Core
{
    /// <summary>
    /// Pemetaan efek suara ke klip audio. Beberapa klip per ID dipilih acak agar tidak monoton (Tabel Data 15). Juga berisi
    /// musik boss dan volume tiap lagu (GDD 8.2, Tabel Data 14); lagu area dipilih per scene di GameAudio.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Resistance/Sound Library", fileName = "SoundLibrary")]
    public class SoundLibrary : ScriptableObject
    {
        [Serializable]
        public class Entry
        {
            public SfxId id;
            public AudioClip[] clips;
            [Range(0f, 1f)] public float volume = 1f;
            [Tooltip("Jeda terpendek antar-bunyi, detik. Bunyi yang datang lebih cepat dilewati. 0 = tanpa batas")]
            [Min(0f)] public float minInterval;
        }

        [Serializable]
        public class Track
        {
            public AudioClip clip;
            [Range(0f, 1f)] public float volume = 1f;
        }

        public List<Entry> entries = new List<Entry>();

        [Header("Musik (GDD 8.2)")]
        [Tooltip("Musik pertarungan boss area. Kosong = musik area terus berbunyi")]
        public AudioClip bossMusic;
        [Tooltip("Lama pergantian musik area dan boss, detik. Usulan: 0,8")]
        [Min(0f)] public float musicFadeTime = 0.8f;
        [Tooltip("Volume tiap lagu agar keras-lembutnya setara. Lagu yang tidak terdaftar = 1")]
        public List<Track> tracks = new List<Track>();

        Dictionary<SfxId, Entry> lookup;

        public Entry Get(SfxId id)
        {
            if (lookup == null || lookup.Count != entries.Count)
            {
                lookup = new Dictionary<SfxId, Entry>();
                foreach (var e in entries) lookup[e.id] = e;
            }
            return lookup.TryGetValue(id, out var entry) ? entry : null;
        }

        public float TrackVolume(AudioClip clip)
        {
            foreach (var t in tracks) if (t.clip == clip) return t.volume;
            return 1f;
        }
    }
}
