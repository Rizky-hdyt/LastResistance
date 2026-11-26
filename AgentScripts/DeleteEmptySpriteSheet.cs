using System.IO;
using UnityEditor;

public static class DeleteEmptySpriteSheet
{
    // Menghapus folder aset hanya jika tidak ada file selain .meta di dalamnya.
    public static string Run(string path)
    {
        if (!AssetDatabase.IsValidFolder(path)) return "Folder sudah tidak ada: " + path;
        foreach (var f in Directory.GetFiles(path, "*", SearchOption.AllDirectories))
            if (!f.EndsWith(".meta")) return "BATAL, masih ada file: " + f;
        return AssetDatabase.DeleteAsset(path) ? "Folder dihapus: " + path : "Gagal menghapus: " + path;
    }
}
