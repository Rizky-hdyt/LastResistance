using System.IO;
using UnityEditor;

public static class DeleteEmptySpriteSheet
{
    // Menghapus "Assets/Sprite sheet" hanya jika tidak ada file selain .meta di dalamnya.
    public static string Run()
    {
        const string path = "Assets/Sprite sheet";
        if (!AssetDatabase.IsValidFolder(path)) return "Folder sudah tidak ada.";
        foreach (var f in Directory.GetFiles(path, "*", SearchOption.AllDirectories))
            if (!f.EndsWith(".meta")) return "BATAL, masih ada file: " + f;
        return AssetDatabase.DeleteAsset(path) ? "Folder dihapus." : "Gagal menghapus.";
    }
}
