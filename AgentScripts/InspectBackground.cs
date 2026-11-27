using System.Text;
using UnityEngine;
public static class InspectBackground
{
    public static string Run()
    {
        var sb = new StringBuilder();
        void Dump(Transform t, string ind)
        {
            var sr = t.GetComponent<SpriteRenderer>();
            var pl = t.GetComponent<LastResistance.Core.ParallaxLayer>();
            string extra = sr ? $" sprite={sr.sprite?.name} size={sr.sprite?.bounds.size} order={sr.sortingOrder} color={sr.color} scale={t.localScale}" : "";
            if (pl) extra += " " + JsonUtility.ToJson(pl);
            sb.AppendLine($"{ind}{t.name} pos={t.position}{extra}");
            if (ind.Length < 4) foreach (Transform c in t) Dump(c, ind + "  ");
        }
        Dump(GameObject.Find("Background").transform, "");
        var cam = Camera.main.transform;
        foreach (Transform c in cam) Dump(c, "cam/");
        sb.AppendLine("cam pos " + cam.position + " ortho " + Camera.main.orthographicSize);
        var cf = cam.GetComponent<LastResistance.Core.CameraFollow>(); sb.AppendLine(JsonUtility.ToJson(cf));
        var level = GameObject.Find("Level").transform;
        foreach (Transform c in level) sb.AppendLine("Level/" + c.name);
        return sb.ToString();
    }
}
