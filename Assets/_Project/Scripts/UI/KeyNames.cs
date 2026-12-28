using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastResistance.UI
{
    /// <summary>
    /// Nama tombol yang tampil ke pemain, sama di semua layar (HUD, tutorial, inventory, Pengaturan): KLIK KIRI, SPASI, ESC.
    /// Selalu dibaca dari binding aktif, jadi ikut berubah setelah tombol diganti di Pengaturan (GDD 6.8).
    /// </summary>
    public static class KeyNames
    {
        static readonly Dictionary<string, string> Names = new Dictionary<string, string>
        {
            ["<Mouse>/leftButton"] = "KLIK KIRI", ["<Mouse>/rightButton"] = "KLIK KANAN", ["<Mouse>/middleButton"] = "KLIK TENGAH",
            ["<Keyboard>/space"] = "SPASI", ["<Keyboard>/escape"] = "ESC", ["<Keyboard>/enter"] = "ENTER", ["<Keyboard>/tab"] = "TAB",
            ["<Keyboard>/leftShift"] = "SHIFT KIRI", ["<Keyboard>/rightShift"] = "SHIFT KANAN", ["<Keyboard>/leftCtrl"] = "CTRL KIRI",
            ["<Keyboard>/rightCtrl"] = "CTRL KANAN", ["<Keyboard>/leftAlt"] = "ALT KIRI", ["<Keyboard>/rightAlt"] = "ALT KANAN",
            ["<Keyboard>/upArrow"] = "ATAS", ["<Keyboard>/downArrow"] = "BAWAH", ["<Keyboard>/leftArrow"] = "KIRI", ["<Keyboard>/rightArrow"] = "KANAN",
        };

        // Nama pendek untuk tempat sempit di HUD. Yang tidak terdaftar memakai kata pertamanya (SHIFT KIRI menjadi SHIFT).
        static readonly Dictionary<string, string> ShortNames = new Dictionary<string, string>
        {
            ["KLIK KIRI"] = "M1", ["KLIK KANAN"] = "M2", ["KLIK TENGAH"] = "M3", ["BACK"] = "M4", ["FORWARD"] = "M5",
            ["KIRI"] = "←", ["KANAN"] = "→", ["ATAS"] = "↑", ["BAWAH"] = "↓", // hanya ada di huruf LR_Pixel
            ["ENTER"] = "ENT", ["DELETE"] = "DEL", ["INSERT"] = "INS", ["BACKSPACE"] = "BKSP", ["PAGE UP"] = "PGUP", ["PAGE DOWN"] = "PGDN",
        };

        /// <summary>Nama tombol yang muat selebar <paramref name="maxWidth"/> piksel: nama penuh, atau nama pendeknya.</summary>
        public static string Fit(Font font, string key, int maxWidth)
        {
            if (maxWidth <= 0 || PixelText.Width(font, key) <= maxWidth) return key;
            key = Short(key);
            while (key.Length > 1 && PixelText.Width(font, key) > maxWidth) key = key.Substring(0, key.Length - 1);
            return key;
        }

        /// <summary>Nama pendek sebuah tombol, misalnya "SHIFT KIRI" menjadi "SHIFT" dan "KIRI" menjadi panah.</summary>
        public static string Short(string key)
        {
            if (ShortNames.TryGetValue(key, out string name)) return name;
            if (key.StartsWith("NUMPAD ")) return "NUM" + key.Substring(7);
            int space = key.IndexOf(' ');
            return space > 0 ? key.Substring(0, space) : key;
        }

        /// <summary>
        /// Lebar tutup tombol untuk sebuah nama tombol, piksel. Sisa ruangnya selalu genap supaya huruf tepat di tengah.
        /// </summary>
        public static int CapWidth(Font font, string key, int padding = 3, int minWidth = 13)
        {
            int text = PixelText.Width(font, key), width = Mathf.Max(minWidth, text + padding * 2);
            return width + (width - text) % 2;
        }

        /// <summary>Nama satu binding dari path-nya, misalnya "&lt;Keyboard&gt;/space" menjadi "SPASI".</summary>
        public static string Of(string path)
        {
            if (string.IsNullOrEmpty(path)) return "-";
            if (Names.TryGetValue(path, out string name)) return name;
            return InputControlPath.ToHumanReadableString(path, InputControlPath.HumanReadableStringOptions.OmitDevice).ToUpperInvariant();
        }

        /// <summary>Nama tombol utama sebuah aksi (binding pertama yang bukan gabungan).</summary>
        public static string First(InputAction action)
        {
            if (action == null) return "?";
            foreach (var b in action.bindings) if (!b.isComposite) return Of(b.effectivePath);
            return "?";
        }

        public static string First(string action) => First(InputSystem.actions != null ? InputSystem.actions.FindAction(action) : null);

        /// <summary>Satu bagian dari aksi gabungan, urutannya sama dengan <see cref="All"/> (misalnya 0 = naik, 1 = turun untuk Climb).</summary>
        public static string Part(string action, int index)
        {
            foreach (string key in All(InputSystem.actions != null ? InputSystem.actions.FindAction(action) : null)) if (index-- == 0) return key;
            return "?";
        }

        /// <summary>Semua tombol yang perlu ditulis untuk sebuah aksi: bagian-bagian gabungan (A dan D), atau tombol utamanya saja.</summary>
        public static IEnumerable<string> All(InputAction action)
        {
            if (action == null) { yield return "?"; yield break; }
            for (int i = 0; i < action.bindings.Count; i++)
            {
                if (!action.bindings[i].isComposite) { yield return Of(action.bindings[i].effectivePath); yield break; }
                var parts = new List<string>();
                for (int j = i + 1; j < action.bindings.Count && action.bindings[j].isPartOfComposite; j++) parts.Add(Of(action.bindings[j].effectivePath));
                if (parts.Count == 2 && action.name == "Climb") parts.Reverse(); // naik (W) lalu turun (S)
                foreach (string p in parts) yield return p;
                yield break;
            }
        }
    }
}
