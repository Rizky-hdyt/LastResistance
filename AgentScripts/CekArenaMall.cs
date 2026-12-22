using System.Linq;
using System.Text;
using LastResistance.Bosses;
using UnityEditor.SceneManagement;
using UnityEngine;

// Membaca (tanpa mengubah) kolider ruang boss mall Level 1 dan isi komponen boss.
public static class CekArenaMall
{
    public static string Run()
    {
        var s = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Level1_RuinedCity.unity", OpenSceneMode.Single);
        var sb = new StringBuilder();
        var boss = Object.FindAnyObjectByType<MutantZombieBoss>(FindObjectsInactive.Include);
        sb.AppendLine($"boss {boss.name} pos {boss.transform.position} induk {boss.transform.parent.name}");
        foreach (var c in boss.GetComponentsInChildren<BoxCollider2D>(true)) sb.AppendLine($"  {c.name} {c.size} {c.offset} trigger {c.isTrigger} layer {c.gameObject.layer}");
        var room = boss.transform.parent;
        foreach (var c in room.GetComponentsInChildren<Collider2D>(true))
            sb.AppendLine($"{c.name} aktif {c.isActiveAndEnabled} layer {c.gameObject.layer} trigger {c.isTrigger} efek {c.usedByEffector} min {(Vector2)c.bounds.min} max {(Vector2)c.bounds.max}");
        return sb.ToString();
    }
}
