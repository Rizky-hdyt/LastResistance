using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;

// Cek aset mana yang masih memakai file dari folder craftpix (Soldier_1..3, Zombie Man/Woman/Wild Zombie, Raider) atau
// prefab/animasi varian musuh dan NPC. Hanya membaca.
public static class CekRujukanCraftpix
{
    static readonly string[] Targets =
    {
        "Assets/_Project/Art/Enemies/Soldiers/Soldier_1", "Assets/_Project/Art/Enemies/Soldiers/Soldier_2", "Assets/_Project/Art/Enemies/Soldiers/Soldier_3",
        "Assets/_Project/Art/Enemies/Zombies/Zombie Man", "Assets/_Project/Art/Enemies/Zombies/Zombie Woman", "Assets/_Project/Art/Enemies/Zombies/Wild Zombie",
        "Assets/_Project/Art/Characters/Raider",
        "Assets/_Project/Animations/Soldier/Craftpix", "Assets/_Project/Animations/NPC",
        "Assets/_Project/Animations/Zombie/WildZombie", "Assets/_Project/Animations/Zombie/ZombieWoman", "Assets/_Project/Animations/Zombie/ZombieMan_",
        "Assets/_Project/Animations/Zombie/ZombieMan.controller", "Assets/_Project/Animations/Soldier/Soldier",
        "Assets/_Project/Prefabs/Enemies/Zombie_Woman", "Assets/_Project/Prefabs/Enemies/Wild_Zombie",
        "Assets/_Project/Prefabs/Enemies/Soldier_Cepat", "Assets/_Project/Prefabs/Enemies/Soldier_Granat", "Assets/_Project/Prefabs/Enemies/EnemyGrenade",
        "Assets/_Project/Animations/Rex/Rex", "Assets/_Project/Art/Characters/Rex/",
    };

    public static string Run()
    {
        var all = AssetDatabase.GetAllAssetPaths().Where(p => p.StartsWith("Assets/") && !AssetDatabase.IsValidFolder(p)).ToArray();
        var users = new Dictionary<string, List<string>>();
        foreach (var p in all)
        {
            if (p.EndsWith(".png") || p.EndsWith(".cs") || p.EndsWith(".md") || p.EndsWith(".zip")) continue;
            foreach (var d in AssetDatabase.GetDependencies(p, false))
            {
                if (d == p) continue;
                var t = Targets.FirstOrDefault(x => d.StartsWith(x));
                if (t == null) continue;
                if (Targets.Any(x => p.StartsWith(x))) continue; // rujukan di dalam kelompok craftpix sendiri
                if (!users.TryGetValue(d, out var l)) users[d] = l = new List<string>();
                l.Add(p);
            }
        }
        var sb = new StringBuilder();
        foreach (var kv in users.OrderBy(k => k.Key))
            sb.AppendLine(kv.Key.Replace("Assets/_Project/", "") + "  <=  " + string.Join(", ", kv.Value.Distinct().Select(v => v.Replace("Assets/_Project/", ""))));
        return sb.Length == 0 ? "tidak ada rujukan dari luar" : sb.ToString();
    }
}
