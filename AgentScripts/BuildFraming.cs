using System.Linq;
using System.Text;
using LastResistance.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Batas view kamera (GDD 2, revisi 26 Nov 2026): tepi bawah layar = 1 tile di bawah permukaan tanah (y = 0).
public static class BuildFraming
{
    const string ScenePath = "Assets/_Project/Scenes/Level1_RuinedCity.unity";
    const float GroundTopY = 0f;
    const float VisibleGroundTiles = 3f; // revisi: 3 tile (1 permukaan + 2 tanah gelap bergradasi)
    const float LevelMinX = -1f, LevelMaxX = 237f, LevelMaxY = 30f;

    public static string Run()
    {
        var log = new StringBuilder();
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var camGo = scene.GetRootGameObjects().First(g => g.GetComponent<Camera>() != null);
        var ppc = camGo.GetComponent<PixelPerfectCamera>();
        float halfH = ppc.refResolutionY / 2f / ppc.assetsPPU;   // 360 / 2 / 32 = 5,625 tile
        float halfW = ppc.refResolutionX / 2f / ppc.assetsPPU;   // 10 tile
        float viewBottom = GroundTopY - VisibleGroundTiles;       // -1
        float camY = viewBottom + halfH;                          // 4,625
        float viewTop = camY + halfH;                             // 10,25

        var follow = camGo.GetComponent<CameraFollow>();
        follow.SetBounds(new Vector2(LevelMinX, viewBottom), new Vector2(LevelMaxX, LevelMaxY));
        EditorUtility.SetDirty(follow);
        camGo.transform.position = new Vector3(LevelMinX + halfW, camY, -10f);
        log.AppendLine($"Kamera: tepi bawah y={viewBottom}, tengah awal y={camY}, tepi atas y={viewTop}");

        // Lapisan langit diangkat agar mengisi sampai tepi atas layar; lapisan tengah dan depan tetap berpijak di tanah.
        var sky = GameObject.Find("Background/BG_Layer_1");
        var sr = sky.GetComponentInChildren<SpriteRenderer>();
        float skyH = sr.sprite.bounds.size.y;
        var p = sky.transform.position;
        sky.transform.position = new Vector3(LevelMinX + halfW, viewTop - skyH, p.z);
        foreach (var name in new[] { "Background/BG_Layer_2", "Background/BG_Layer_3" })
        {
            var t = GameObject.Find(name).transform;
            t.position = new Vector3(LevelMinX + halfW, t.position.y, t.position.z);
        }
        log.AppendLine($"Latar: langit y={viewTop - skyH:0.00}..{viewTop:0.00} (tinggi {skyH:0.00} tile)");

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        return log.ToString();
    }
}
