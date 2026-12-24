using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

// Memilih ukuran Game view dari daftar yang sudah ada (tidak menambah ukuran baru), untuk menguji UI di layar lain.
// Argumen: "daftar" atau nomor urut. Mengembalikan nomor sebelumnya supaya bisa dikembalikan.
public static class UkuranGame
{
    public static string Run(string pilih)
    {
        const BindingFlags F = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.FlattenHierarchy;
        var asm = typeof(Editor).Assembly; var tipe = asm.GetType("UnityEditor.GameView"); var sizes = asm.GetType("UnityEditor.GameViewSizes");
        var gv = Resources.FindObjectsOfTypeAll(tipe).FirstOrDefault(); if (gv == null) return "Game view tidak terbuka";
        var satu = typeof(ScriptableSingleton<>).MakeGenericType(sizes).GetProperty("instance", F).GetValue(null);
        var grup = sizes.GetProperty("currentGroup", F).GetValue(satu); var teks = (string[])grup.GetType().GetMethod("GetDisplayTexts", F).Invoke(grup, null);
        var nomor = tipe.GetProperty("selectedSizeIndex", F); int lama = (int)nomor.GetValue(gv);
        if (pilih == "daftar") return $"sekarang {lama}\n" + string.Join("\n", teks.Select((t, i) => i + ": " + t));
        int baru = int.Parse(pilih); if (baru < 0 || baru >= teks.Length) return "nomor tidak ada";
        nomor.SetValue(gv, baru); ((EditorWindow)gv).Repaint();
        return $"sebelumnya {lama} ({teks[lama]}), sekarang {baru} ({teks[baru]})";
    }
}
