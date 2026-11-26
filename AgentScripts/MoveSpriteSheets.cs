using System.Collections.Generic;
using System.Text;
using UnityEditor;

// Langkah 0: memindahkan aset dari "Assets/Sprite sheet" ke Assets/_Project/Art
// lewat AssetDatabase (file .meta ikut pindah), lalu mengatur Filter Point + Compression None.
public static class MoveSpriteSheets
{
    const string Src = "Assets/Sprite sheet/";
    const string Art = "Assets/_Project/Art/";

    static readonly (string from, string to)[] Moves =
    {
        ("Rex/Pixel Art Soldier Running Sprite Sheet.png", "Characters/Rex"),
        ("Rex/Pixel Soldier Falling Animation Sprite Sheet.png", "Characters/Rex"),
        ("Rex/Pixel Soldier Jump Animation Sprites.png", "Characters/Rex"),
        ("Rex/Retro Mercenary Idle Animation Sprite Sheet.png", "Characters/Rex"),
        ("Rex Assets/Rex Assets/Four-Frame Mercenary Idle Animation.png", "Characters/Rex"),
        ("Rex Assets/Rex Assets/Pixel Soldier Running Sprite Sheet.png", "Characters/Rex"),
        ("Rex Assets/Rex Assets/Pixel Soldier Fall Animation Sprites.png", "Characters/Rex"),
        ("Rex Assets/Rex Assets/Pixel Soldier Machete Attack Sprite Sheet.png", "Characters/Rex"),
        ("Rex Assets/Rex Assets/Pixel Soldier Grenade Throw Animation.png", "Characters/Rex"),
        ("Rex Assets/Rex Assets/Pixel Soldier Medkit Animation Sheet.png", "Characters/Rex"),
        ("Rex Assets/Rex Assets/Pixel Soldier Knockdown Animation.png", "Characters/Rex"),
        ("Rex Assets/Rex Assets/Tactical Soldier Rise Animation Sprite Sheet.png", "Characters/Rex"),
        ("Rex Assets/Rex Assets/Pixel Art Tactical Mercenary Sprite.png", "_Concept"),
        ("MUTANT/MUTANT/Sprite Mutan Berjalan dalam Enam Pose.png", "Enemies/Mutant"),
        ("MUTANT/MUTANT/Lembar Animasi Mutan Zombie Pixel Art.png", "Enemies/Mutant"),
        ("MUTANT/MUTANT/Sprite Mutan Amukan Empat Pose.png", "Enemies/Mutant"),
        ("MUTANT/MUTANT/Sprite Monster Mutan_ Recoil dan Mengamuk.png", "Enemies/Mutant"),
        ("MUTANT/MUTANT/Urutan Mutasi Monster Mengamuk.png", "Enemies/Mutant"),
        ("MUTANT/MUTANT/Urutan Jatuh Mutan Piksel.png", "Enemies/Mutant"),
        ("Senjata/Lembar Sprite Pistol Pixel Art Retro.png", "Weapons"),
        ("Senjata/Lembaran Sprite Tiga Senapan Piksel.png", "Weapons"),
        ("Senjata/Granat Pixel Hijau dengan Cincin Pin.png", "Weapons"),
        ("UI/Ikon HUD dan kursor.png", "UI"),
        ("UI/Kontrol Settings dan bar.png", "UI"),
        ("UI/Panel dan tombol.png", "UI"),
        ("UI/Logo.png", "UI"),
        ("UI/Kabut Main Menu.png", "UI"),
        ("VFX/VFX/Peluru Piksel Berapi di Latar Transparan.png", "VFX"),
        ("VFX/VFX/Sprite Kilatan Moncong Senjata Pixel Art.png", "VFX"),
        ("VFX/VFX/Urutan Tebasan Bulan Sabit Piksel.png", "VFX"),
        ("VFX/VFX/Urutan Animasi Ledakan Pixel Art.png", "VFX"),
        ("VFX/VFX/Urutan Ledakan Pixel Transparan.png", "VFX"),
        ("VFX/VFX/Sprite Glow Pulse Pixel Art.png", "VFX"),
    };

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        int slash = path.LastIndexOf('/');
        string parent = path.Substring(0, slash);
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, path.Substring(slash + 1));
    }

    public static string Run()
    {
        var log = new StringBuilder();
        var moved = new List<string>();
        int ok = 0, fail = 0;

        foreach (var (from, to) in Moves)
        {
            string fromPath = Src + from;
            string toDir = Art + to;
            EnsureFolder(toDir);
            string fileName = fromPath.Substring(fromPath.LastIndexOf('/') + 1);
            string toPath = toDir + "/" + fileName;

            if (AssetDatabase.LoadMainAssetAtPath(toPath) != null && AssetDatabase.LoadMainAssetAtPath(fromPath) == null)
            {
                moved.Add(toPath); ok++; log.AppendLine("SUDAH ADA  " + toPath); continue;
            }
            string err = AssetDatabase.MoveAsset(fromPath, toPath);
            if (string.IsNullOrEmpty(err)) { moved.Add(toPath); ok++; log.AppendLine("PINDAH     " + toPath); }
            else { fail++; log.AppendLine("GAGAL      " + fromPath + " : " + err); }
        }
        AssetDatabase.Refresh();

        // Opsi 2a: Filter Point + Compression None. PPU dibiarkan, karena sheet ini acuan, bukan sprite in-game.
        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (var p in moved)
            {
                var ti = AssetImporter.GetAtPath(p) as TextureImporter;
                if (ti == null) { log.AppendLine("BUKAN TEKSTUR " + p); continue; }
                ti.filterMode = UnityEngine.FilterMode.Point;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.SaveAndReimport();
            }
        }
        finally { AssetDatabase.StopAssetEditing(); }

        log.AppendLine($"Selesai: {ok} dipindah, {fail} gagal.");
        return log.ToString();
    }
}
