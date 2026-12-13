using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Daftar tuas, gerbang, kunci, NPC, dan musuh varian di scene level (hanya membaca).
public static class InspectMekanisme
{
    public static string Run()
    {
        var sb = new StringBuilder();
        foreach (var scene in new[] { "Level1_RuinedCity", "Level2_Factory", "Level3_ContaminatedZone", "Final_CoreFacility" })
        {
            EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{scene}.unity");
            sb.AppendLine("== " + scene);
            foreach (var m in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (m == null) continue;
                string t = m.GetType().Name;
                bool mech = t is "Lever" or "LeverGroupGate" or "KeyGate" or "NpcSurvivor" or "ArenaGate" or "ItemPickup" or "SecretMissionDoor" or "MapDoor" or "ReinforcementDoor" or "SoldierSquad";
                var src = PrefabUtility.GetCorrespondingObjectFromSource(m.gameObject);
                string pf = src != null ? AssetDatabase.GetAssetPath(src) : "";
                bool variant = pf.Contains("Zombie_Woman") || pf.Contains("Wild_Zombie") || pf.Contains("Soldier_Cepat") || pf.Contains("Soldier_Granat");
                if (!mech && !(variant && (m is LastResistance.Enemies.Zombie || m is LastResistance.Enemies.Soldier))) continue;
                string extra = "";
                var so = new SerializedObject(m);
                var it = so.GetIterator();
                while (it.NextVisible(true))
                    if (it.propertyType == SerializedPropertyType.ObjectReference && it.objectReferenceValue != null && it.name != "m_Script"
                        && (it.objectReferenceValue is Component || it.objectReferenceValue is GameObject || it.objectReferenceValue is ScriptableObject))
                        extra += $" {it.propertyPath}={it.objectReferenceValue.name}";
                var sr = m.GetComponentInChildren<SpriteRenderer>();
                string spr = sr != null && sr.sprite != null ? AssetDatabase.GetAssetPath(sr.sprite).Replace("Assets/_Project/Art/", "") : "-";
                sb.AppendLine($"  {Path(m.transform)} [{t}] act={m.gameObject.activeInHierarchy} pos={(Vector2)m.transform.position} pf={System.IO.Path.GetFileNameWithoutExtension(pf)} spr={spr}{extra}");
            }
        }
        return sb.ToString();
    }

    static string Path(Transform t) => t.parent == null ? t.name : Path(t.parent) + "/" + t.name;
}
