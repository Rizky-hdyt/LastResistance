using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Tutorial kontrol di bagian bawah layar saat area dimulai (GDD 6.5, revisi 14 Desember 2026). Halaman berganti sendiri
    /// (gerak, menembak, bertarung, lainnya, tujuan). Tombol Lewati (System/Skip, bawaan Spasi) langsung menutup seluruh
    /// tutorial, dan penekanan itu tidak membuat pemain melompat. Tampil satu kali per scene setiap kali game dijalankan, jadi
    /// tidak muncul lagi saat mengulang area setelah Game Over. Label tombol diambil dari binding aktif (ikut pengaturan kontrol).
    /// </summary>
    public class TutorialHint : MonoBehaviour
    {
        [Serializable]
        public class Item
        {
            [Tooltip("Aksi Input System, misalnya Gameplay/Fire. Kosong = pakai teks tombol tetap")]
            public string action;
            [Tooltip("Teks tombol tetap bila aksi kosong (misalnya MOUSE)")]
            public string fixedKey;
            public string label;
        }

        [Serializable]
        public class Page
        {
            public string title;
            public Item[] items;
            [Tooltip("Kalimat untuk halaman tanpa tombol")]
            public string note;
        }

        [SerializeField] CanvasGroup group;
        [SerializeField] Text title;
        [SerializeField] RectTransform row;
        [SerializeField] Text note;
        [SerializeField] RectTransform skipCap;
        [SerializeField] Text skipKey;
        [SerializeField] RectTransform skipLabel;
        [Tooltip("Gambar tutup tombol (sliced)")]
        [SerializeField] Sprite keyCapSprite;
        [SerializeField] Font font;
        [SerializeField] Color keyTextColor = new Color32(22, 16, 36, 255);
        [SerializeField] Color labelColor = new Color32(244, 233, 216, 255);
        [Tooltip("Jeda sebelum tutorial muncul setelah area dimulai, detik (usulan)")]
        [Min(0f)] [SerializeField] float startDelay = 0.6f;
        [Tooltip("Lama setiap halaman tampil, detik (usulan)")]
        [Min(0.5f)] [SerializeField] float pageTime = 4f;
        [Tooltip("Lama memudar masuk/keluar, detik (usulan)")]
        [Min(0.01f)] [SerializeField] float fadeTime = 0.25f;
        [SerializeField] Page[] pages;

        [Header("Jarak, piksel")]
        [Tooltip("Ruang kosong di kiri dan kanan huruf di tutup tombol")]
        [Min(0)] [SerializeField] int capPadding = 3;
        [Tooltip("Tinggi tutup tombol")]
        [Min(7)] [SerializeField] int capHeight = 13;
        [Tooltip("Jarak tutup tombol ke label, dan jarak antar-petunjuk")]
        [Min(0)] [SerializeField] int labelGap = 5, itemGap = 14;
        [Tooltip("Jarak antar-petunjuk bila satu baris tidak muat dan nama tombolnya dipendekkan")]
        [Min(0)] [SerializeField] int tightGap = 7;

        static readonly HashSet<string> shownScenes = new HashSet<string>();
        static TutorialHint instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { shownScenes.Clear(); instance = null; }

        InputAction skipAction;
        float time;
        int page = -1;
        bool running;
        int skippedFrame = -1;

        /// <summary>Tutorial sedang tampil (atau baru dilewati di frame ini): tombol Lewati tidak dihitung sebagai lompat.</summary>
        public static bool ConsumesJump => instance != null && ((instance.running && instance.time >= 0f) || instance.skippedFrame == Time.frameCount);

        void Awake()
        {
            instance = this;
            group.alpha = 0f;
            string scene = gameObject.scene.name;
            if (shownScenes.Contains(scene) || pages == null || pages.Length == 0) { gameObject.SetActive(false); return; }
            shownScenes.Add(scene);
            skipAction = InputSystem.actions != null ? InputSystem.actions.FindAction("System/Skip") : null;
            running = true;
            time = -startDelay;
            string key = KeyNames.First(skipAction);
            skipKey.text = key;
            skipCap.sizeDelta = new Vector2(CapWidth(key), skipCap.sizeDelta.y);
            skipLabel.anchoredPosition = new Vector2(skipCap.anchoredPosition.x - skipCap.sizeDelta.x - labelGap, skipLabel.anchoredPosition.y);
        }

        void OnDestroy() { if (instance == this) instance = null; }

        void Update()
        {
            if (!running) return;
            if (Time.timeScale <= 0f) return; // jeda, hasil area: tutorial ikut berhenti
            if (skipAction != null && skipAction.WasPressedThisFrame() && time >= 0f) { Finish(); return; }
            time += Time.deltaTime;
            if (time < 0f) return;
            int p = Mathf.FloorToInt(time / pageTime);
            if (p >= pages.Length) { Finish(); return; }
            if (p != page) { page = p; Build(pages[p], p); }
            float t = time - p * pageTime;
            float fadeIn = p == 0 ? Mathf.Clamp01(t / fadeTime) : 1f;
            float fadeOut = p == pages.Length - 1 ? Mathf.Clamp01((pageTime - t) / fadeTime) : 1f;
            group.alpha = Mathf.Min(fadeIn, fadeOut);
        }

        void Finish()
        {
            running = false;
            skippedFrame = Time.frameCount;
            group.alpha = 0f;
        }

        void Build(Page p, int index)
        {
            title.text = $"{index + 1}/{pages.Length}  {p.title}";
            for (int i = row.childCount - 1; i >= 0; i--) Destroy(row.GetChild(i).gameObject);
            bool hasItems = p.items != null && p.items.Length > 0;
            note.gameObject.SetActive(!hasItems);
            row.gameObject.SetActive(hasItems);
            if (!hasItems) { note.text = p.note; return; }

            // Pemain bisa memilih tombol bernama panjang: bila barisnya tidak muat, semua nama tombol di halaman itu dipendekkan.
            float total = -itemGap;
            foreach (var it in p.items)
            {
                foreach (var k in Keys(it)) total += CapWidth(k) + 2f;
                total += labelGap - 2f + PixelText.Width(font, it.label) + itemGap;
            }
            bool tight = total > row.rect.width;
            int gap = tight ? tightGap : itemGap;

            float x = 0f;
            foreach (var it in p.items)
            {
                foreach (var k in Keys(it)) x += Cap(tight ? KeyNames.Short(k) : k, x) + 2f;
                x += labelGap - 2f;
                var t = MakeText("Ket", row, it.label, labelColor, TextAnchor.UpperLeft, true);
                int width = PixelText.Width(font, it.label);
                t.rectTransform.anchoredPosition = new Vector2(x, 0f);
                t.rectTransform.sizeDelta = new Vector2(width, capHeight - 2); // sejajar dengan huruf di tutup tombol
                x += width + gap;
            }
            float shift = Mathf.Floor((x - gap) * 0.5f); // rata tengah, tetap di kisi piksel
            foreach (RectTransform c in row) c.anchoredPosition -= new Vector2(shift, 0f);
        }

        float Cap(string key, float x)
        {
            float w = CapWidth(key);
            var go = new GameObject("Tombol_" + key, typeof(RectTransform));
            go.transform.SetParent(row, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f); rt.pivot = Vector2.zero;
            rt.anchoredPosition = new Vector2(x, 0f); rt.sizeDelta = new Vector2(w, capHeight);
            var img = go.AddComponent<Image>();
            img.sprite = keyCapSprite; img.type = Image.Type.Sliced; img.pixelsPerUnitMultiplier = 100f / 32f; img.raycastTarget = false;
            // Huruf 2 piksel di bawah tepi atas tutup: bagian bawah tutup adalah sisi tombol yang gelap.
            var t = MakeText("Huruf", rt, key, keyTextColor, TextAnchor.UpperCenter, false);
            var trt = t.rectTransform;
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one; trt.pivot = new Vector2(0.5f, 0.5f);
            trt.offsetMin = Vector2.zero; trt.offsetMax = new Vector2(0f, -2f);
            return w;
        }

        float CapWidth(string key) => KeyNames.CapWidth(font, key, capPadding);

        Text MakeText(string name, Transform parent, string text, Color color, TextAnchor align, bool shadow)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f); rt.pivot = Vector2.zero;
            var t = go.AddComponent<Text>();
            t.font = font; t.fontSize = font != null && font.fontSize > 0 ? font.fontSize : 8; t.text = text; t.color = color;
            t.alignment = align; t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            go.AddComponent<PixelText>();
            if (shadow) go.AddComponent<Shadow>().effectDistance = new Vector2(1f, -1f);
            return t;
        }

        static IEnumerable<string> Keys(Item it)
        {
            if (string.IsNullOrEmpty(it.action)) return new[] { it.fixedKey };
            return KeyNames.All(InputSystem.actions != null ? InputSystem.actions.FindAction(it.action) : null);
        }
    }
}
