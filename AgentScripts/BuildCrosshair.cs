using System.IO;
using System.Linq;
using System.Text;
using LastResistance.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Revisi 14 Desember 2026 (permintaan tim): crosshair di posisi mouse, Rex langsung menghadap dan membidik ke crosshair tanpa
// menunggu menembak (PlayerFacing.MouseAiming, PlayerAnimator.SetLiveAim, UI/Crosshair). Builder ini membuat sprite crosshair
// piksel 13 x 13 (HudKit/Kit_Crosshair) dan memasang objek Crosshair paling depan di kanvas UI tiap level.
// Dijalankan sesudah BuildLayarMenu (yang membangun ulang panel UI). Bisa dijalankan ulang.
public static class BuildCrosshair
{
    const string Root = "Assets/_Project";
    const string Kit = Root + "/Art/UI/Skin/HudKit/";
    static StringBuilder log;

    public static string Run()
    {
        log = new StringBuilder();
        var sprite = MakeSprite();
        foreach (var s in new[] { "Level1_RuinedCity", "Level2_Factory", "Level3_ContaminatedZone", "Final_CoreFacility" }) Scene(s, sprite);
        return log.ToString();
    }

    // Garis putih tulang dengan tepi gelap: empat lengan 4 px dengan celah 2 px di sekitar titik tengah.
    static Sprite MakeSprite()
    {
        const int N = 13, C = 6;
        var core = new bool[N, N];
        core[C, C] = true;
        for (int i = 0; i < 4; i++)
        {
            core[i, C] = core[N - 1 - i, C] = true;
            core[C, i] = core[C, N - 1 - i] = true;
        }
        var light = new Color32(244, 233, 216, 255);   // warna teks HUD
        var dark = new Color32(13, 9, 22, 255);        // garis tepi HUD
        var px = new Color32[N * N];
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                if (core[x, y]) { px[y * N + x] = light; continue; }
                bool edge = false;
                for (int dy = -1; dy <= 1 && !edge; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int nx = x + dx, ny = y + dy;
                        if ((dx != 0 || dy != 0) && nx >= 0 && ny >= 0 && nx < N && ny < N && core[nx, ny]) { edge = true; break; }
                    }
                if (edge) px[y * N + x] = dark;
            }
        var tex = new Texture2D(N, N, TextureFormat.RGBA32, false);
        tex.SetPixels32(px);
        string path = Kit + "Kit_Crosshair.png";
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path);
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = 32; ti.filterMode = FilterMode.Point; ti.alphaIsTransparency = true;
        ti.textureCompression = TextureImporterCompression.Uncompressed; ti.mipmapEnabled = false; ti.wrapMode = TextureWrapMode.Clamp;
        ti.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static void Scene(string name, Sprite sprite)
    {
        string path = $"{Root}/Scenes/{name}.unity";
        if (!File.Exists(path)) return;
        var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        var ui = scene.GetRootGameObjects().FirstOrDefault(g => g.name == "UI" && g.GetComponent<Canvas>() != null);
        if (ui == null) { log.AppendLine($"! {name}: kanvas UI tidak ada"); return; }
        var old = ui.transform.Find("Crosshair");
        if (old != null) Object.DestroyImmediate(old.gameObject);

        var go = new GameObject("Crosshair", typeof(RectTransform));
        go.transform.SetParent(ui.transform, false);
        go.transform.SetAsLastSibling(); // di depan HUD dan semua panel
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0f, 0f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(sprite.rect.width, sprite.rect.height); // 1 piksel sprite = 1 piksel kanvas 640 x 360
        var img = go.AddComponent<Image>();
        img.sprite = sprite; img.raycastTarget = false; img.enabled = false;

        var ch = go.AddComponent<Crosshair>();
        var so = new SerializedObject(ch);
        so.FindProperty("image").objectReferenceValue = img;
        var menus = new[] { "Pause/Panel", "SettingsPanel/Content/Panel", "GameOver/Panel", "AreaResult/Panel", "Inventory/Panel" }
            .Select(p => ui.transform.Find(p)).Where(t => t != null).Select(t => t.gameObject).ToArray();
        var mp = so.FindProperty("menus"); mp.arraySize = menus.Length;
        for (int i = 0; i < menus.Length; i++) mp.GetArrayElementAtIndex(i).objectReferenceValue = menus[i];
        so.ApplyModifiedPropertiesWithoutUndo();
        log.AppendLine($"{name}: crosshair dipasang, {menus.Length} panel menu memunculkan kursor sistem");

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }
}
