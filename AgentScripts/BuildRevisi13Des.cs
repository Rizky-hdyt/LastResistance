using System.Linq;
using System.Text;
using LastResistance.Enemies;
using LastResistance.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Revisi 13 Desember 2026 (permintaan tim):
// 1. Satu karakter (Rex sprite ronde 2): layar Input Username dan Pilih Karakter dihapus. Start Game → Pilih Arena (menu map).
//    Aset khusus Kai dan Rex craftpix lama dihapus (Raider_3 tetap untuk NPC; rifle tetap karena masih dirujuk ChestLoot).
// 2. Zombie berjalan lebih cepat, Soldier menembak rentetan 3 peluru dengan jeda sedikit lebih cepat (Tabel Data 6).
// Bisa dijalankan ulang.
public static class BuildRevisi13Des
{
    const string Root = "Assets/_Project";

    static void SetString(Object o, string prop, string value)
    {
        var so = new SerializedObject(o);
        so.FindProperty(prop).stringValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    public static string Run()
    {
        var log = new StringBuilder();

        // ---------- 2. Angka musuh ----------
        foreach (var (asset, speed, rage) in new[] { ("Enemy_ZombieMan", 3f, 4.5f), ("Enemy_ZombieWoman", 4.5f, 4.5f), ("Enemy_WildZombie", 3.25f, 4.5f) })
        {
            var z = AssetDatabase.LoadAssetAtPath<ZombieData>($"{Root}/Data/{asset}.asset");
            log.AppendLine($"{asset}: jalan {z.moveSpeed} → {speed}, mengamuk {z.rageMoveSpeed} → {rage}");
            z.moveSpeed = speed; z.rageMoveSpeed = rage;
            EditorUtility.SetDirty(z);
        }
        foreach (var (asset, interval) in new[] { ("Enemy_Soldier_RuinedCity", 1.6f), ("Enemy_Soldier_Cepat", 1f), ("Enemy_Soldier_Granat", -1f) })
        {
            var s = AssetDatabase.LoadAssetAtPath<SoldierData>($"{Root}/Data/{asset}.asset");
            string before = $"jeda {s.fireInterval}";
            if (interval > 0f) s.fireInterval = interval;
            s.burstCount = s.throwsGrenades ? 1 : 3;   // Soldier granat tetap melempar 1 granat
            s.burstSpacing = 0.08f;
            EditorUtility.SetDirty(s);
            log.AppendLine($"{asset}: {before} → {s.fireInterval}, rentetan {s.burstCount} peluru tiap {s.burstSpacing} s");
        }
        AssetDatabase.SaveAssets();

        // ---------- 1. Alur menu ----------
        var menu = EditorSceneManager.OpenScene($"{Root}/Scenes/MainMenu.unity", OpenSceneMode.Single);
        var mm = Object.FindAnyObjectByType<MainMenu>(FindObjectsInactive.Include);
        SetString(mm, "firstAreaScene", "LevelSelect");
        EditorSceneManager.MarkSceneDirty(menu); EditorSceneManager.SaveScene(menu);
        var sel = EditorSceneManager.OpenScene($"{Root}/Scenes/LevelSelect.unity", OpenSceneMode.Single);
        var am = Object.FindAnyObjectByType<ArenaSelectMenu>(FindObjectsInactive.Include);
        SetString(am, "menuScene", "MainMenu");
        foreach (var tx in Object.FindObjectsByType<UnityEngine.UI.Text>(FindObjectsInactive.Include))
            if (tx.text.Trim() == "PILIH ARENA") tx.text = "PILIH MAP";
        // Isi kartu mengikuti isi level sekarang: rintangan lama selain duri dibuang, Secret Mission = ruang rahasia baru.
        var cat = AssetDatabase.LoadAssetAtPath<LastResistance.Meta.ArenaCatalog>(Root + "/Data/ArenaCatalog.asset");
        var feats = new[]
        {
            "Musuh baru:\nZombie Man, Soldier\nRintangan:\nduri, lubang\nPuzzle: selamatkan NPC\nSecret: Ruang Pemancar\n(Amunisi Kejut)",
            "Musuh baru:\nZombie Woman,\nSoldier cepat\nRintangan:\nkolam limbah\nPuzzle: fuse dan panel\nSecret: Ruang Pompa B1\n(Amunisi Listrik)",
            "Musuh baru:\nWild Zombie,\nSoldier granat\nRintangan:\nduri, lumpur beracun\nPuzzle: katup gas\nSecret: Lab Proyek-07\n(Amunisi CORE)",
        };
        for (int i = 0; i < feats.Length && i < cat.arenas.Length; i++) cat.arenas[i].features = feats[i];
        EditorUtility.SetDirty(cat);
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(sel); EditorSceneManager.SaveScene(sel);
        log.AppendLine("MainMenu: Start Game → LevelSelect. LevelSelect: Kembali → MainMenu");

        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var removed = new[] { "UsernameInput", "CharacterSelect" }.Select(n => $"{Root}/Scenes/{n}.unity").ToArray();
        EditorBuildSettings.scenes = EditorBuildSettings.scenes.Where(s => !removed.Contains(s.path)).ToArray();
        log.AppendLine("Build Settings: " + string.Join(", ", EditorBuildSettings.scenes.Select(s => System.IO.Path.GetFileNameWithoutExtension(s.path))));

        foreach (var path in removed.Concat(new[]
        {
            Root + "/Scripts/UI/CharacterSelectMenu.cs", Root + "/Scripts/UI/UsernameMenu.cs",
            Root + "/Data/Character_Kai.asset", Root + "/Data/Melee_AyunanPopor.asset", Root + "/Art/UI/Skin/HudKit/Kit_Potret_Kai.png",
            Root + "/Animations/Kai", Root + "/Animations/Rex/Raider",
        }))
            log.AppendLine((AssetDatabase.DeleteAsset(path) ? "Dihapus: " : "Tidak ada: ") + path);
        AssetDatabase.SaveAssets();
        return log.ToString();
    }
}
