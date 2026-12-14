using System.Linq;
using System.Text;
using LastResistance.Enemies;
using LastResistance.Level;
using LastResistance.Meta;
using UnityEditor;
using UnityEngine;

// Revisi 14 Desember 2026 (permintaan tim):
// 1. Game cukup 3 map dulu: The CORE Facility disembunyikan (dikeluarkan dari ArenaCatalog dan Build Settings; scene dan datanya
//    tetap disimpan). Contaminated Zone menjadi area terakhir: Lanjut di Area Selesai membuka layar Ending.
// 2. Zombie lebih lemah: mati dengan 2 peluru rifle Common (damage 8). Pengali HP Zombie Man 1,5 → 0,32, jadi HP
//    10 / 13 / 16 di Ruined City / Abandoned Factory / Contaminated Zone (Tabel Data 6).
// Jalankan BuildLayarMenu sesudahnya (kartu Pilih Map dan tab Ranking mengikuti katalog). Bisa dijalankan ulang.
public static class BuildTigaMap
{
    const string Root = "Assets/_Project";

    public static string Run()
    {
        var log = new StringBuilder();

        var zombie = AssetDatabase.LoadAssetAtPath<ZombieData>(Root + "/Data/Enemy_ZombieMan.asset");
        zombie.hpMultiplier = 0.32f;
        EditorUtility.SetDirty(zombie);
        foreach (var a in new[] { "Area_RuinedCity", "Area_AbandonedFactory", "Area_ContaminatedZone" })
        {
            var d = AssetDatabase.LoadAssetAtPath<AreaData>($"{Root}/Data/{a}.asset");
            log.AppendLine($"Zombie Man di {d.areaName}: HP {Mathf.FloorToInt(d.enemyBaseHP * zombie.hpMultiplier + 0.5f)}");
        }

        var last = AssetDatabase.LoadAssetAtPath<AreaData>(Root + "/Data/Area_ContaminatedZone.asset");
        last.nextScene = "Ending";
        last.nextAreaName = "";
        EditorUtility.SetDirty(last);
        log.AppendLine("Contaminated Zone: area terakhir, Lanjut → Ending");

        var cat = AssetDatabase.LoadAssetAtPath<ArenaCatalog>(Root + "/Data/ArenaCatalog.asset");
        cat.arenas = cat.arenas.Where(a => a.scene != "Final_CoreFacility").ToArray();
        EditorUtility.SetDirty(cat);
        log.AppendLine("ArenaCatalog: " + string.Join(", ", cat.arenas.Select(a => a.name)));

        EditorBuildSettings.scenes = EditorBuildSettings.scenes.Where(s => !s.path.EndsWith("Final_CoreFacility.unity")).ToArray();
        log.AppendLine("Build Settings: " + string.Join(", ", EditorBuildSettings.scenes.Select(s => System.IO.Path.GetFileNameWithoutExtension(s.path))));
        AssetDatabase.SaveAssets();
        return log.ToString();
    }
}
