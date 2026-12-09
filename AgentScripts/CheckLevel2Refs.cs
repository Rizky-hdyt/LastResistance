using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using LastResistance.Level;
using LastResistance.Enemies;
public static class CheckLevel2Refs
{
    static string P(Object o, string prop) { var p = new SerializedObject(o).FindProperty(prop); return p.isArray ? $"[{p.arraySize}] {(p.arraySize > 0 ? p.GetArrayElementAtIndex(0).objectReferenceValue?.name : "")}" : p.objectReferenceValue?.name ?? "NULL"; }
    public static string Run()
    {
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/Level2_Factory.unity", OpenSceneMode.Single);
        var kg = Object.FindAnyObjectByType<KeyGate>(); var npc = Object.FindAnyObjectByType<NpcSurvivor>(); var lever = Object.FindAnyObjectByType<Lever>();
        var sq = Object.FindAnyObjectByType<SoldierSquad>(); var ctx = Object.FindAnyObjectByType<AreaContext>();
        var secret = Object.FindObjectsByType<ItemChest>().First(c => c.name == "PetiSecret_HiddenArmory");
        return $"KeyGate key {P(kg, "key")}, parts {P(kg, "poweredParts")}, gate {P(kg, "gate")}, exit {P(kg, "exit")} | NPC reward {P(npc, "reward")}, guards {P(npc, "guards")} | Lever hazards {P(lever, "hazards")} | Squad data {P(sq, "data")}, members {P(sq, "members")}, doors {P(sq, "doors")}, prefab {P(sq, "reinforcementPrefab")} | Area {P(ctx, "data")} | Secret chest {P(secret, "specialAmmo")} | zombie {Object.FindObjectsByType<Zombie>().Length}, soldier {Object.FindObjectsByType<Soldier>().Length}, peti {Object.FindObjectsByType<ItemChest>().Length}, turret {Object.FindObjectsByType<Turret>().Length}";
    }
}
