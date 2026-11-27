using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;
public static class FixGroundCollider
{
    public static string Run()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Level1_RuinedCity.unity", OpenSceneMode.Single);
        var g = GameObject.Find("Level/Ground");
        var tmc = g.GetComponent<TilemapCollider2D>();
        var comp = g.GetComponent<CompositeCollider2D>();
        string before = $"sebelum: {comp.pathCount} path, shape tilemap {tmc.shapeCount}";
        tmc.compositeOperation = Collider2D.CompositeOperation.None;
        tmc.ProcessTilemapChanges();
        tmc.compositeOperation = Collider2D.CompositeOperation.Merge;
        tmc.ProcessTilemapChanges();
        comp.GenerateGeometry();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        return before + $" | sesudah: {comp.pathCount} path, {comp.pointCount} titik";
    }
}
