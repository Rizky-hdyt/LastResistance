using System.Text;
using UnityEngine;
public static class InspectLevel
{
    public static string Run()
    {
        var sb = new StringBuilder();
        foreach (var root in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
        {
            sb.AppendLine($"{root.name} {root.transform.position}");
            if (root.name != "Level") continue;
            foreach (Transform seg in root.transform)
            {
                sb.Append($"  {seg.name}: ");
                foreach (Transform c in seg) sb.Append($"{c.name}@{c.position.x:0.#},{c.position.y:0.#}; ");
                sb.AppendLine();
            }
        }
        var lm = Object.FindAnyObjectByType<LastResistance.Lives.LivesManager>();
        sb.AppendLine("LivesManager on " + lm.gameObject.name);
        var cf = Camera.main.GetComponent<LastResistance.Core.CameraFollow>();
        sb.AppendLine(JsonUtility.ToJson(cf));
        return sb.ToString();
    }
}
