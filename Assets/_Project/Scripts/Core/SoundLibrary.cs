using System;
using System.Collections.Generic;
using UnityEngine;

namespace LastResistance.Core
{
    /// <summary>Pemetaan efek suara ke klip audio. Beberapa klip per ID dipilih acak agar tidak monoton.</summary>
    [CreateAssetMenu(menuName = "Last Resistance/Sound Library", fileName = "SoundLibrary")]
    public class SoundLibrary : ScriptableObject
    {
        [Serializable]
        public class Entry
        {
            public SfxId id;
            public AudioClip[] clips;
            [Range(0f, 1f)] public float volume = 1f;
        }

        public List<Entry> entries = new List<Entry>();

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
    }
}
