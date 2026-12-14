using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Bosses;
using LastResistance.Health;
using LastResistance.Player;
using UnityEditor;
using UnityEngine;

// Uji efek ronde 3 (14 Desember 2026): pemain dijaga dekat boss agar boss memakai cakar/cambuk, lalu catat aksi dan efek.
// Dipakai sesudah UjiBossBaru "lawan" (Play mode, boss sudah aktif).
public static class UjiCakarBoss
{
    static async Task Wait(float s) { float end = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < end) await Task.Yield(); }

    public static async Task<string> Run(string seconds)
    {
        var log = new StringBuilder();
        EditorApplication.isPaused = false;
        var player = Object.FindAnyObjectByType<PlayerMovement>();
        var hp = player.GetComponent<PlayerHealth>();
        var boss = (MonoBehaviour)Object.FindObjectsByType<MonoBehaviour>().First(m => m is IArenaBoss);
        var actions = new List<string>(); var fx = new List<string>(); var seenFx = new HashSet<BossVfx>();
        float end = Time.realtimeSinceStartup + float.Parse(seconds), nextTp = 0f;
        while (Time.realtimeSinceStartup < end)
        {
            if (Time.realtimeSinceStartup >= nextTp)
            {
                float facing = Mathf.Sign(boss.GetComponentInChildren<SpriteRenderer>().transform.lossyScale.x);
                player.Teleport((Vector2)boss.transform.position + new Vector2(2.2f * (facing == 0 ? 1 : facing), 0.3f));
                nextTp = Time.realtimeSinceStartup + 1.2f;
            }
            string a = boss is MutantZombieBoss m ? m.CurrentAction : ((SangJagalBoss)boss).CurrentAction;
            if (actions.Count == 0 || actions[actions.Count - 1] != a) actions.Add(a);
            foreach (var v in Object.FindObjectsByType<BossVfx>())
                if (seenFx.Add(v))
                    fx.Add($"{v.name.Replace("(Clone)", "")}@({v.transform.position.x - boss.transform.position.x:0.0},{v.transform.position.y - boss.transform.position.y:0.0})");
            if (hp.CurrentHP < 60) hp.Heal(100);
            await Task.Yield();
        }
        log.AppendLine("Aksi: " + string.Join(" → ", actions));
        log.AppendLine("Efek (posisi relatif kaki boss): " + string.Join(", ", fx.Take(30)));
        EditorApplication.isPaused = true;
        return log.ToString();
    }
}
