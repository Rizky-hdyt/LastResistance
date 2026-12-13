using System.Linq;
using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;

// Cek objek gameplay yang melayang: peti, pickup, musuh, checkpoint. Jarak kaki ke pijakan (layer Ground) di bawahnya.
public static class CekMelayang
{
    public static string Run()
    {
        var sb = new StringBuilder();
        foreach (var scene in new[] { "Level1_RuinedCity", "Level2_Factory", "Level3_ContaminatedZone" })
        {
            var s = EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{scene}.unity");
            Physics2D.SyncTransforms();
            int mask = 1 << 6, n = 0;
            var objs = Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
                .Where(m => m is LastResistance.Level.ItemChest || m is LastResistance.Inventory.ItemPickup || m is LastResistance.Enemies.Zombie
                         || m is LastResistance.Enemies.Soldier || m is LastResistance.Lives.Checkpoint || m is LastResistance.Level.NpcSurvivor);
            foreach (var m in objs)
            {
                var p = (Vector2)m.transform.position;
                var col = m.GetComponent<Collider2D>(); if (col != null && !col.enabled) continue;
                var hit = Physics2D.Raycast(p + Vector2.up * 0.3f, Vector2.down, 20f, mask);
                float gap = hit.collider != null ? p.y - hit.point.y : 99f;
                if (gap > 0.15f || gap < -0.3f) { sb.AppendLine($"  {scene}: {m.transform.parent?.name}/{m.name} ({m.GetType().Name}) di {p}, jarak ke pijakan {gap:0.00}"); n++; }
            }
            sb.AppendLine($"{scene}: {n} objek melayang/terbenam");
        }
        return sb.ToString();
    }
}
