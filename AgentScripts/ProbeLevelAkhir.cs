using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Bosses;
using LastResistance.Inventory;
using LastResistance.Level;
using LastResistance.Player;
using UnityEngine;

// Play mode, level yang sedang aktif: beri key item gerbang ke pemain, pakai gerbang berkunci (E disimulasikan lewat Interact),
// jalan masuk ke pintu boss / arena, kalahkan boss lewat TakeHit, lalu laporkan status gerbang dan pintu keluar area.
// step: "kunci" (pakai kunci saja), "boss" (masuk ruang boss lalu kalahkan boss). Jeda di akhir untuk screenshot.
public static class ProbeLevelAkhir
{
    static readonly BindingFlags F = BindingFlags.NonPublic | BindingFlags.Instance;

    public static async Task<string> Run(string step, float doorX, float doorY, int bossDamage)
    {
        UnityEditor.EditorApplication.isPaused = false;
        var sb = new StringBuilder();
        var player = Object.FindAnyObjectByType<PlayerMovement>();
        var gate = Object.FindObjectsByType<KeyGate>().OrderByDescending(g => g.transform.position.x).FirstOrDefault(g => g.name != "PintuKeycard") ?? Object.FindAnyObjectByType<KeyGate>();
        if (step == "kunci" || step == "semua")
        {
            foreach (var kg in Object.FindObjectsByType<KeyGate>().OrderBy(g => g.transform.position.x))
            {
                var key = (ItemData)typeof(KeyGate).GetField("key", F).GetValue(kg);
                var storage = player.GetComponent<PlayerStorage>();
                storage.TryAdd(key, 1, out int added);
                player.Teleport((Vector2)kg.transform.position + new Vector2(-0.6f, 1f));
                await Wait(0.3f);
                kg.Interact(player.gameObject);
                await Wait(0.8f);
                var g = (ArenaGate)typeof(KeyGate).GetField("gate", F).GetValue(kg);
                sb.Append($"{kg.name}: kunci {key.itemName} (+{added}) → terbuka {kg.IsOpened}, gerbang {g.name} tertutup={g.IsClosed}\n");
            }
        }
        if (step == "boss" || step == "semua")
        {
            player.Teleport(new Vector2(doorX, doorY));
            await Wait(2.5f);
            player.Teleport((Vector2)player.transform.position + new Vector2(5f, 0f)); // masuk area pemicu
            await Wait(1.5f);
            var arena = Object.FindAnyObjectByType<BossArena>();
            var boss = (IArenaBoss)typeof(BossArena).GetField("boss", F).GetValue(arena);
            sb.Append($"Setelah pintu: Rex ({player.transform.position.x:0.0}, {player.transform.position.y:0.0}), pertarungan mulai {arena.BattleStarted}, kamera ({Camera.main.transform.position.x:0.0}, {Camera.main.transform.position.y:0.0})\n");
            var dmg = (LastResistance.Combat.IDamageable)boss;
            for (int i = 0; i < 60 && !boss.IsDefeated; i++)
            {
                dmg.TakeHit(bossDamage, player.transform.position, LastResistance.Combat.HitKind.Ranged);
                await Wait(0.25f);
            }
            await Wait(2f);
            var exitGate = (ArenaGate)typeof(BossArena).GetField("exitGate", F).GetValue(arena);
            var areaExit = (AreaExit)typeof(BossArena).GetField("areaExit", F).GetValue(arena) ?? Object.FindAnyObjectByType<AreaExit>();
            bool unlocked = (bool)typeof(AreaExit).GetField("unlocked", F).GetValue(areaExit);
            sb.Append($"Boss kalah {boss.IsDefeated}; gerbang keluar {(exitGate != null ? exitGate.name + " tertutup=" + exitGate.IsClosed : "-")}; {areaExit.name} terbuka={unlocked} di ({areaExit.transform.position.x:0.0}, {areaExit.transform.position.y:0.0})\n");
        }
        UnityEditor.EditorApplication.isPaused = true;
        return sb.ToString();
    }

    static async Task Wait(float s)
    {
        float e = Time.realtimeSinceStartup + s;
        while (Time.realtimeSinceStartup < e) await Task.Yield();
    }
}
