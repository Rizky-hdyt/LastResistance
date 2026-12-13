using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Inventory;
using LastResistance.Level;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

// Uji Play mode ruang rahasia (13 Desember 2026): kunci → pintu → masuk → misi → peti → keluar, lalu tangga.
// Argumen: nomor level 1 | 2 | 3, dan "pause" agar game berhenti di dalam ruang untuk tangkapan layar.
public static class UjiRuangRahasia
{
    static T Get<T>(object o, string field)
    {
        for (var t = o.GetType(); t != null; t = t.BaseType)
        {
            var f = t.GetField(field, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
            if (f != null) return (T)f.GetValue(o);
        }
        throw new System.MissingFieldException(o.GetType().Name, field);
    }

    static async Task Wait(float seconds)
    {
        float end = Time.realtimeSinceStartup + seconds;
        while (Time.realtimeSinceStartup < end) await Task.Yield();
    }

    public static async Task<string> Run(string level, string mode)
    {
        var log = new StringBuilder();
        string scene = level == "1" ? "Level1_RuinedCity" : level == "2" ? "Level2_Factory" : "Level3_ContaminatedZone";
        SceneManager.LoadScene(scene); await Wait(2f);
        var player = Object.FindAnyObjectByType<PlayerMovement>();
        var storage = player.GetComponent<PlayerStorage>();
        var go = player.gameObject;
        log.AppendLine($"Scene {scene}, pemain di {player.transform.position}");

        // 1. Kunci.
        var door = Object.FindObjectsByType<SecretMissionDoor>(FindObjectsSortMode.None).First(d => Get<ItemData>(d, "requiredKey") != null);
        if (mode == "pintu")
        {
            // Tangkapan layar pintu terkunci: pemain berdiri di samping area pintu.
            var b = Get<Collider2D>(door, "area").bounds;
            foreach (var mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
                if (mb is LastResistance.Enemies.Zombie || mb is LastResistance.Enemies.Soldier || mb is GasHazard || mb is NpcSurvivor) mb.gameObject.SetActive(false);
            player.Teleport(new Vector2(b.min.x - 0.6f, b.min.y + 1.05f));
            var peti = GameObject.Find("PetiBiasa_C4");
            if (peti != null) log.AppendLine($"PetiBiasa_C4 di {peti.transform.position}");
            await Wait(0.8f);
            door.Interact(go); // tanpa kunci: pesan terkunci
            await Wait(0.2f);
            log.AppendLine($"Pintu {door.name} di {b.center}, pemain {player.transform.position}, pesan: {LastResistance.UI.HintBanner.CurrentText}");
            UnityEditor.EditorApplication.isPaused = true;
            return log.ToString();
        }
        var key = Get<ItemData>(door, "requiredKey");
        var pickup = Object.FindObjectsByType<ItemPickup>(FindObjectsSortMode.None).First(p => p.Item == key);
        log.AppendLine($"Kunci {key.itemName} di {pickup.transform.position}");
        player.Teleport((Vector2)pickup.transform.position + Vector2.up);
        await Wait(0.5f);
        log.AppendLine($"  setelah 0,5 s pemain di {player.transform.position} (diam di pijakan kunci?)");
        pickup.Interact(go);
        log.AppendLine($"  kunci dibawa: {storage.Count(key)}");

        // 2. Pintu: E pertama membuka, E kedua masuk.
        var area = Get<Collider2D>(door, "area");
        player.Teleport((Vector2)area.bounds.center);
        await Wait(0.5f);
        log.AppendLine($"Pintu {door.name}: pemain di {player.transform.position}, jarak area {area.Distance(player.GetComponent<Collider2D>()).distance:0.00}");
        door.Interact(go);
        log.AppendLine($"  terkunci lagi? {Get<bool>(door, "unlocked") == false}, kunci tersisa {storage.Count(key)}");
        door.Interact(go);
        await Wait(1f);
        var mission = Object.FindAnyObjectByType<SecretMission>();
        log.AppendLine($"  masuk: pemain di {player.transform.position}, di dalam ruang: {mission.PlayerInside}, ditemukan: {SecretMission.FoundThisArea}");
        await Wait(1f);
        log.AppendLine($"  1 s kemudian pemain di {player.transform.position}, grounded {player.IsGrounded}");

        // 3. Misi.
        var group = Object.FindAnyObjectByType<SecretObjectiveGroup>();
        var chest = Get<ItemChest>(group, "rewardChest");
        log.AppendLine($"Peti terkunci di awal: {chest.Locked}");
        foreach (var p in Object.FindObjectsByType<ItemPickup>(FindObjectsSortMode.None).Where(p => mission.PlayerInside && p.Item != null && p.Item.kind == ItemKind.Key && p.transform.position.x > 190f))
        {
            player.Teleport((Vector2)p.transform.position + Vector2.up);
            await Wait(0.3f);
            p.Interact(go);
            log.AppendLine($"  ambil {p.Item.itemName}: dibawa {storage.Count(p.Item)}");
        }
        foreach (var o in Get<SecretObjective[]>(group, "objectives"))
        {
            var oa = Get<Collider2D>(o, "area");
            player.Teleport((Vector2)oa.bounds.center);
            await Wait(0.3f);
            o.Interact(go);
            log.AppendLine($"  {o.name}: selesai {o.IsDone} | {LastResistance.UI.HintBanner.CurrentText}");
            await Wait(0.3f);
        }
        await Wait(0.2f);
        log.AppendLine($"Peti terkunci setelah misi: {chest.Locked} | {LastResistance.UI.HintBanner.CurrentText}");
        foreach (var s in Get<MonoBehaviour[]>(group, "switchOff")) log.AppendLine($"  bahaya {s.name} aktif {((IHazardState)s).IsActive} tanda {((IHazardState)s).IsWarning}");
        player.Teleport((Vector2)chest.transform.position + Vector2.up);
        await Wait(0.3f);
        chest.Interact(go);
        log.AppendLine($"  buka peti: {LastResistance.UI.HintBanner.CurrentText} | terbuka {chest.IsOpened}");

        if (mode == "pause")
        {
            player.Teleport((Vector2)chest.transform.position + Vector2.up);
            await Wait(0.5f);
            UnityEditor.EditorApplication.isPaused = true;
            return log.ToString();
        }

        // 4. Keluar.
        var exit = Object.FindObjectsByType<SecretMissionDoor>(FindObjectsSortMode.None).First(d => !Get<bool>(d, "entrance"));
        exit.Interact(go);
        await Wait(1f);
        log.AppendLine($"Keluar: pemain di {player.transform.position}, di dalam ruang {mission.PlayerInside}, grounded {player.IsGrounded}");

        // 5. Tangga: tekan W dari dasar tangga terpanjang.
        var ladders = Object.FindObjectsByType<Ladder>(FindObjectsSortMode.None).Where(l => l.transform.position.x < 190f).OrderByDescending(l => l.Top - l.Bottom).ToList();
        log.AppendLine($"Tangga di map: {ladders.Count}");
        var ld = ladders.First();
        // Uji tangga saja: musuh dan bahaya dimatikan (hanya selama Play mode ini).
        foreach (var mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
            if (mb is LastResistance.Enemies.Zombie || mb is LastResistance.Enemies.Soldier || mb is FallingDebris || mb is Turret)
                mb.gameObject.SetActive(false);
        player.Teleport(new Vector2(ld.CenterX, ld.Bottom + 1f));
        await Wait(0.4f);
        var kb = InputSystem.GetDevice<Keyboard>();
        InputSystem.QueueStateEvent(kb, new KeyboardState(Key.W));
        float y0 = player.transform.position.y, t0 = Time.time, started = -1f;
        // Tahan W sampai berhenti memanjat (sampai di puncak) atau 8 detik.
        for (float end = Time.realtimeSinceStartup + 8f; Time.realtimeSinceStartup < end;)
        {
            await Task.Yield();
            if (player.IsClimbing && started < 0f) started = Time.time - t0;
            if (started >= 0f && !player.IsClimbing) break;
        }
        float took = Time.time - t0;
        InputSystem.QueueStateEvent(kb, new KeyboardState());
        await Wait(0.5f);
        var feet = player.GetComponent<Collider2D>().bounds.min.y;
        log.AppendLine($"Tangga {ld.name} ({ld.Bottom:0.0}..{ld.Top:0.0}): mulai memanjat setelah {started:0.00} s, selesai {took:0.00} s");
        log.AppendLine($"  di puncak: memanjat {player.IsClimbing}, kaki {feet:0.00} (puncak {ld.Top:0.00}), grounded {player.IsGrounded}, y awal {y0:0.00}");
        InputSystem.QueueStateEvent(kb, new KeyboardState(Key.S));
        await Wait(0.6f);
        log.AppendLine($"  menekan S dari puncak: memanjat {player.IsClimbing}, kaki {player.GetComponent<Collider2D>().bounds.min.y:0.00}");
        await Wait((ld.Top - ld.Bottom) / player.Data.climbSpeed + 0.5f);
        InputSystem.QueueStateEvent(kb, new KeyboardState());
        await Wait(0.3f);
        log.AppendLine($"  di dasar: memanjat {player.IsClimbing}, kaki {player.GetComponent<Collider2D>().bounds.min.y:0.00} (dasar {ld.Bottom:0.00}), grounded {player.IsGrounded}");
        return log.ToString();
    }
}
