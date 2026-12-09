using System.Linq;
using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;
using LastResistance.Level;
public static class CheckGates
{
    public static string Run()
    {
        var sb = new StringBuilder();
        foreach (var s in new[] { "Level1_RuinedCity", "Level2_Factory", "Level3_ContaminatedZone", "Final_CoreFacility" })
        {
            EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{s}.unity", OpenSceneMode.Single);
            foreach (var g in Object.FindObjectsByType<ArenaGate>(FindObjectsInactive.Include))
            {
                var vis = (Transform)typeof(ArenaGate).GetField("visual", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(g);
                var srs = vis.GetComponentsInChildren<SpriteRenderer>(true);
                sb.Append($"{s}/{g.name}: visual {vis.name} lokal {vis.localPosition} sprites [{string.Join(",", srs.Select(r => r.sprite != null ? r.sprite.name : "kosong"))}] | ");
            }
        }
        return sb.ToString();
    }
}
