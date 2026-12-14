using System.Linq;
using System.Threading.Tasks;
using LastResistance.Bosses;
using LastResistance.Health;
using LastResistance.Player;
using UnityEditor;
using UnityEngine;

// Jeda Play mode sesaat setelah efek bernama <prefix> muncul (untuk tangkapan layar). Pemain dijaga dekat boss.
public static class FotoEfekBoss
{
    public static async Task<string> Run(string prefix, string delay, string dist)
    {
        EditorApplication.isPaused = false;
        var player = Object.FindAnyObjectByType<PlayerMovement>();
        var hp = player.GetComponent<PlayerHealth>();
        var boss = (MonoBehaviour)Object.FindObjectsByType<MonoBehaviour>().First(m => m is IArenaBoss);
        float end = Time.realtimeSinceStartup + 25f, nextTp = 0f;
        while (Time.realtimeSinceStartup < end)
        {
            if (Time.realtimeSinceStartup >= nextTp)
            {
                float facing = Mathf.Sign(boss.GetComponentInChildren<SpriteRenderer>().transform.lossyScale.x);
                float d = float.Parse(dist);
                if (d >= 5f) facing = boss.transform.position.x < 75f ? 1f : -1f; // jauh: ke sisi seberang arena Pabrik
                player.Teleport((Vector2)boss.transform.position + new Vector2(d * facing, 0.3f));
                nextTp = Time.realtimeSinceStartup + 1.2f;
            }
            if (hp.CurrentHP < 60) hp.Heal(100);
            var v = Object.FindObjectsByType<BossVfx>().FirstOrDefault(x => x.name.StartsWith(prefix));
            if (v != null)
            {
                float stop = Time.realtimeSinceStartup + float.Parse(delay);
                while (Time.realtimeSinceStartup < stop) await Task.Yield();
                EditorApplication.isPaused = true;
                return $"jeda: {v.name} di {v.transform.position}, boss {boss.transform.position}";
            }
            await Task.Yield();
        }
        EditorApplication.isPaused = true;
        return "efek tidak muncul";
    }
}
