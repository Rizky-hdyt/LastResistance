using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// Uji tampilan font pixel di Play mode (objek sementara, tidak disimpan).
public static class TestPixelFont
{
    public static string Run()
    {
        var font = AssetDatabase.LoadAssetAtPath<Font>("Assets/_Project/Art/UI/Fonts/LR_Pixel.fontsettings");
        var ui = GameObject.Find("UI");
        var go = new GameObject("FontTest", typeof(RectTransform));
        go.transform.SetParent(ui.transform, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f); rt.sizeDelta = new Vector2(600, 200);
        var bg = go.AddComponent<Image>(); bg.color = new Color(0, 0, 0, 0.7f);
        string sample = "LAST RESISTANCE  Start Game  Ranking  Settings  Exit\nLanjutkan  Volume musik 80%  Efek suara  Layar penuh\nabcdefghijklmnopqrstuvwxyz 0123456789 .,:;!?-+=/()[]'\"%&*<>#@_|\nPistol 12 / 48   00:03.07   [E] Tembak: klik kiri (cadangan J)";
        for (int s = 1; s <= 2; s++)
        {
            var t = new GameObject("Text" + s, typeof(RectTransform)).AddComponent<Text>();
            t.transform.SetParent(go.transform, false);
            t.font = font; t.fontSize = font.fontSize; t.color = Color.white; t.text = sample;
            t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
            t.alignment = TextAnchor.UpperLeft;
            var r = t.rectTransform; r.anchorMin = r.anchorMax = new Vector2(0, 1); r.pivot = new Vector2(0, 1);
            r.anchoredPosition = new Vector2(8, s == 1 ? -8 : -60); r.sizeDelta = new Vector2(580, 60);
            r.localScale = Vector3.one * s;
        }
        return $"font.fontSize={font.fontSize} lineHeight={font.lineHeight} dynamic={font.dynamic}";
    }
}
