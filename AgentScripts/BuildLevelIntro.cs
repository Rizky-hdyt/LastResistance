using System.Linq;
using System.Text;
using LastResistance.Core;
using LastResistance.Meta;
using LastResistance.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

// Masuk level Ruined City (usulan revisi 28 November 2026): kabut malam menutup layar lalu tersibak sambil kamera
// zoom out dari dekat Rex. HUD diberi CanvasGroup agar bisa muncul perlahan setelahnya.
public static class BuildLevelIntro
{
    const string Root = "Assets/_Project";
    const string ScenePath = Root + "/Scenes/Level1_RuinedCity.unity";

    static Image Img(string name, Transform parent, Vector2 pos, Vector2 size, Sprite sprite, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform)); go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform; rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f); rt.anchoredPosition = pos; rt.sizeDelta = size;
        var img = go.AddComponent<Image>(); img.sprite = sprite; img.color = color; img.raycastTarget = false;
        return img;
    }

    public static string Run()
    {
        var log = new StringBuilder();
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var ui = GameObject.Find("UI").transform;
        var hud = ui.Find("HUD");
        var group = hud.GetComponent<CanvasGroup>(); if (group == null) group = hud.gameObject.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false; group.interactable = false; group.alpha = 1f;

        var old = ui.Find("KabutMasuk"); if (old != null) Object.DestroyImmediate(old.gameObject);
        var fog = new GameObject("KabutMasuk", typeof(RectTransform)); fog.transform.SetParent(ui, false);
        fog.transform.SetSiblingIndex(hud.GetSiblingIndex() + 1); // di atas HUD, di bawah Game Over/Pause/Settings
        var frt = (RectTransform)fog.transform; frt.anchorMin = Vector2.zero; frt.anchorMax = Vector2.one; frt.sizeDelta = Vector2.zero;
        var baseImg = fog.AddComponent<Image>(); baseImg.color = new Color(0.12f, 0.14f, 0.19f, 1f); baseImg.raycastTarget = false; // kabut malam rata
        var fogSprite = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Art/UI/Prototype/Menu_Fog.png");
        var cloudColor = new Color(0.52f, 0.57f, 0.68f, 0.95f);
        var clouds = new[]
        {
            Img("Gumpalan_1", fog.transform, new Vector2(-150f, 110f), new Vector2(2000f, 190f), fogSprite, cloudColor),
            Img("Gumpalan_2", fog.transform, new Vector2(160f, 40f), new Vector2(2000f, 200f), fogSprite, cloudColor),
            Img("Gumpalan_3", fog.transform, new Vector2(-120f, -40f), new Vector2(2000f, 200f), fogSprite, cloudColor),
            Img("Gumpalan_4", fog.transform, new Vector2(140f, -120f), new Vector2(2000f, 190f), fogSprite, cloudColor),
        };
        fog.SetActive(true);

        // Kabut menutup area game yang sama dengan HUD (bukan bilah hitam Windowbox).
        var ppCanvas = ui.GetComponent<PixelPerfectCanvas>() ?? Object.FindAnyObjectByType<PixelPerfectCanvas>();
        if (ppCanvas != null)
        {
            var so = new SerializedObject(ppCanvas); var arr = so.FindProperty("fitToGameArea");
            bool has = false; for (int i = 0; i < arr.arraySize; i++) if (arr.GetArrayElementAtIndex(i).objectReferenceValue == frt) has = true;
            if (!has) { arr.arraySize++; arr.GetArrayElementAtIndex(arr.arraySize - 1).objectReferenceValue = frt; }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        foreach (var oldIntro in scene.GetRootGameObjects().Where(g => g.name == "MasukLevel")) Object.DestroyImmediate(oldIntro);
        var introGo = new GameObject("MasukLevel");
        var intro = introGo.AddComponent<LevelIntro>();
        var cam = Camera.main;
        var iso = new SerializedObject(intro);
        iso.FindProperty("cam").objectReferenceValue = cam;
        iso.FindProperty("pixelCamera").objectReferenceValue = cam.GetComponent<PixelPerfectCamera>();
        iso.FindProperty("timer").objectReferenceValue = Object.FindAnyObjectByType<AreaTimer>();
        iso.FindProperty("hud").objectReferenceValue = group;
        iso.FindProperty("fogBase").objectReferenceValue = baseImg;
        var arrC = iso.FindProperty("fogClouds"); arrC.arraySize = clouds.Length;
        for (int i = 0; i < clouds.Length; i++) arrC.GetArrayElementAtIndex(i).objectReferenceValue = clouds[i];
        iso.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.AppendLine($"MasukLevel: kabut (dasar + {clouds.Length} gumpalan) di atas HUD, zoom out 0,4 → 1, HUD CanvasGroup, kabut mengikuti area game ({(ppCanvas != null ? "ok" : "PixelPerfectCanvas tidak ada")})");
        return log.ToString();
    }
}
