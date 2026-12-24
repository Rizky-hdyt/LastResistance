using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Bosses;
using LastResistance.Combat;
using LastResistance.Health;
using LastResistance.Level;
using LastResistance.Lives;
using LastResistance.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// DIGANTIKAN 24 Desember 2026: AgentScripts/UjiBossKhusus.cs. Mode "aksi" dan "lompat" memanggil Lompat Tebas yang sudah dihapus.
// Uji Play mode boss Level 2 Sang Jagal v4 (23 Desember 2026). Tiap mode di bawah 1 menit.
//  "aksi"  : fase 2, tiap serangan dipanggil satu kali dengan pemain diam di jarak yang ditentukan: damage, jarak badan,
//            tinggi kaki, frame yang tampil, dan gambar tiap aksi ke _TinjauMap/BossJagalV4.
//  "lompat": Lompat Tebas dengan Rex melompat setinggi lompatan penuh pada beberapa saat berbeda: bisa dihindari atau tidak.
//  "alami" : pertarungan berjalan sendiri 50 detik game (dipercepat 2x) mulai fase 1, lalu fase 2 dan 3: aksi, damage, kaki boss di lantai.
//  "tamat" : habisi boss, cek animasi mati dan pintu keluar.
// unity command script run --file AgentScripts/UjiJagalV4.cs --entry UjiJagalV4.Run --args '["aksi"]' --timeout 90
public static class UjiJagalV4
{
    static SangJagalBoss boss; static PlayerMovement player; static PlayerHealth hp; static SpriteRenderer sr; static float floorY;

    static async Task Wait(float s) { float end = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < end) await Task.Yield(); }

    static T Priv<T>(string f) => (T)typeof(SangJagalBoss).GetField(f, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(boss);
    static void Call(string m) => typeof(SangJagalBoss).GetMethod(m, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(boss, null);

    static async Task Enter()
    {
        Application.runInBackground = true;
        SceneManager.LoadScene("Level2_Factory"); await Wait(2f);
        foreach (var mb in Object.FindObjectsByType<MonoBehaviour>())
            if (mb is LastResistance.Enemies.Zombie || mb is LastResistance.Enemies.Soldier || mb is FallingDebris) mb.gameObject.SetActive(false);
        player = Object.FindAnyObjectByType<PlayerMovement>(); hp = player.GetComponent<PlayerHealth>();
        boss = Object.FindAnyObjectByType<SangJagalBoss>(); sr = boss.GetComponentInChildren<SpriteRenderer>();
        floorY = boss.transform.position.y;
        var cp = Object.FindObjectsByType<Checkpoint>(FindObjectsInactive.Include).First(c => c.name.Contains("Arena"));
        player.Teleport((Vector2)cp.transform.position + Vector2.up * 0.5f); await Wait(0.3f);
    }

    public static async Task<string> Run(string mode)
    {
        if (!Application.isPlaying) return "belum Play mode";
        var log = new StringBuilder();
        await Enter();
        player.Teleport(new Vector2(74f, floorY + 0.5f)); await Wait(0.4f);
        if (mode == "aksi") await Actions(log);
        else if (mode == "lompat") await Jumps(log);
        else if (mode == "alami") await Natural(log);
        else await Finish(log);
        return log.ToString();
    }

    static async Task Actions(StringBuilder log)
    {
        log.AppendLine($"pembuka: {boss.CurrentAction}, sprite {sr.sprite.name}");
        await Shot("Aum"); await Wait(1f);
        boss.TakeHit(Mathf.CeilToInt(boss.MaxHP * 0.36f), (Vector2)boss.transform.position + Vector2.left, HitKind.Ranged);
        var hurt = sr.sprite.name; await Wait(0.1f);
        log.AppendLine($"pindah fase: {boss.CurrentAction}, sprite {sr.sprite.name}"); await Wait(1.2f);
        log.AppendLine($"fase {boss.Phase}, HP {boss.HP}/{boss.MaxHP}");
        float half = Priv<Collider2D>("bodyCollider").bounds.extents.x;
        log.AppendLine($"setengah lebar badan {half:0.00}, Rex {hp.GetComponent<Collider2D>().bounds.size}");

        // nama, metode, jarak pemain dari tengah boss, frame yang difoto
        var tests = new (string label, string method, float dist, string shotAnim, int shotFrame)[]
        {
            ("Tebasan", "Claw", half + 1.5f, "tebas_atas", 7),
            ("Tebasan luar jangkauan", "Claw", half + 2.6f, "tebas_samping", 6),
            ("Kait", "Chain", half + 2.8f, "lempar_kait", 5),
            ("Kait luar jangkauan", "Chain", half + 3.6f, "", 0),
            ("LompatTebas", "LeapSlash", half + 2.8f, "lompat_tebas", 11),
            ("LompatTebas di udara", "LeapSlash", half + 2.8f, "lompat_tebas", 7),
            ("LemparRacun", "Spit", 7f, "tebas_samping", 7),
            ("LompatHantam", "JumpSlam", 6f, "lompat_hentak", 6),
            ("Terjang", "Charge", 6f, "terjang", 4),
        };
        foreach (var t in tests)
        {
            Call("Interrupt"); boss.StopAllCoroutines();
            boss.transform.position = new Vector3(80f, floorY, 0f); boss.GetComponent<Rigidbody2D>().position = boss.transform.position;
            player.Teleport(new Vector2(80f - t.dist, floorY + 0.05f)); hp.RestoreFull(); await Wait(0.15f);
            foreach (var s in Object.FindObjectsByType<BossShockwave>()) Object.Destroy(s.gameObject);
            int before = hp.CurrentHP; var hits = new List<string>(); var frames = new List<string>(); string shot = null;
            float maxY = 0f, minY = 9f, maxX = 0f; bool done = false;
            IEnumerator Wrap() { yield return (IEnumerator)typeof(SangJagalBoss).GetMethod(t.method, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(boss, null); done = true; }
            boss.StartCoroutine(Wrap());
            float end = Time.realtimeSinceStartup + 5f; int last = before;
            while (!done && Time.realtimeSinceStartup < end)
            {
                string n = Short(sr.sprite.name);
                if (frames.Count == 0 || frames[frames.Count - 1] != n) frames.Add(n);
                float y = boss.transform.position.y - floorY; maxY = Mathf.Max(maxY, y); minY = Mathf.Min(minY, y); maxX = Mathf.Max(maxX, 80f - boss.transform.position.x);
                if (hp.CurrentHP < last) { hits.Add($"{last - hp.CurrentHP} di {n}"); last = hp.CurrentHP; }
                if (shot == null && t.shotAnim != "" && n == t.shotAnim + "_" + t.shotFrame) { shot = t.label.Replace(' ', '_'); await Shot(shot); }
                await Task.Yield();
            }
            log.AppendLine($"{t.label} (jarak {t.dist:0.0}): damage [{string.Join(", ", hits)}], maju {maxX:0.00}, kaki y {minY:0.00}..{maxY:0.00}, selesai {done}");
            log.AppendLine("   " + string.Join(" ", frames.Take(34)));
        }
    }

    static async Task Jumps(StringBuilder log)
    {
        await Wait(1.2f);
        boss.TakeHit(Mathf.CeilToInt(boss.MaxHP * 0.36f), boss.transform.position, HitKind.Ranged); await Wait(1.2f);
        var rb = player.GetComponent<Rigidbody2D>(); var pd = (PlayerData)typeof(PlayerMovement).GetField("data", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(player);
        // saat melompat: awal frame ke- (3 = tanda, 10 = golok mendarat)
        foreach (int at in new[] { 5, 6, 7, 8, 9, 10 })
        {
            Call("Interrupt"); boss.StopAllCoroutines();
            boss.transform.position = new Vector3(80f, floorY, 0f); boss.GetComponent<Rigidbody2D>().position = boss.transform.position;
            player.Teleport(new Vector2(76.2f, floorY + 0.05f)); hp.RestoreFull(); await Wait(0.2f);
            int before = hp.CurrentHP; bool done = false, jumped = false; float top = 0f, land = -1f;
            IEnumerator Wrap() { yield return (IEnumerator)typeof(SangJagalBoss).GetMethod("LeapSlash", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(boss, null); done = true; }
            boss.StartCoroutine(Wrap()); float end = Time.realtimeSinceStartup + 4f; string hitAt = "-";
            while (!done && Time.realtimeSinceStartup < end)
            {
                string n = Short(sr.sprite.name);
                if (!jumped && n == "lompat_tebas_" + at) { jumped = true; rb.linearVelocity = new Vector2(0f, pd.JumpVelocityForHeight(pd.maxJumpHeight, Time.fixedDeltaTime)); }
                float y = player.transform.position.y - floorY; top = Mathf.Max(top, y);
                if (land < 0f && n == "lompat_tebas_10") land = y;
                if (hitAt == "-" && hp.CurrentHP < before) hitAt = $"{before - hp.CurrentHP} di {n}";
                await Task.Yield();
            }
            log.AppendLine($"melompat di frame {at}: puncak {top:0.0}, kaki Rex saat golok mendarat {land:0.0}, kena {hitAt}");
        }
    }

    static string Short(string n) => System.Text.RegularExpressions.Regex.Replace(n, @"^jagal_|_\d+x\d+_\d+frame", "");

    static async Task Natural(StringBuilder log)
    {
        var actions = new Dictionary<string, int>(); var hits = new List<string>(); var sheets = new HashSet<string>(); string cur = "";
        int last = hp.CurrentHP; float t0 = Time.time, offFloor = 0f; int stage = 0; float real = Time.realtimeSinceStartup + 40f;
        Time.timeScale = 2f; bool shot = false;
        while (Time.time < t0 + 50f && Time.realtimeSinceStartup < real)
        {
            float t = Time.time - t0;
            if (stage == 0 && t > 12f) { stage = 1; boss.TakeHit(boss.HP - Mathf.FloorToInt(boss.MaxHP * 0.6f), boss.transform.position, HitKind.Ranged); }
            if (stage == 1 && t > 30f) { stage = 2; boss.TakeHit(boss.HP - Mathf.FloorToInt(boss.MaxHP * 0.25f), boss.transform.position, HitKind.Ranged); }
            string a = boss.CurrentAction; string key = $"F{boss.Phase} {a}";
            if (key != cur) { cur = key; actions[key] = actions.TryGetValue(key, out var n) ? n + 1 : 1; }
            sheets.Add(System.Text.RegularExpressions.Regex.Replace(Short(sr.sprite.name), @"_\d+$", ""));
            if (a != "Jump" && a != "Special" && a != "Slam") offFloor = Mathf.Max(offFloor, Mathf.Abs(boss.transform.position.y - floorY));
            if (hp.CurrentHP < last) hits.Add($"{key}:{last - hp.CurrentHP}");
            last = hp.CurrentHP; if (last < 60) { hp.RestoreFull(); last = hp.CurrentHP; }
            float d = boss.transform.position.x - player.transform.position.x;
            if (stage == 2 && !shot && t > 33f) { shot = true; await Shot("Fase3"); }
            if (Mathf.Abs(d) < 0.8f || Mathf.Abs(d) > 11f) { float x = boss.transform.position.x; player.Teleport(new Vector2(x > 75f ? x - 3.5f : x + 3.5f, floorY + 0.05f)); }
            await Task.Yield();
        }
        Time.timeScale = 1f;
        log.AppendLine("aksi: " + string.Join(", ", actions.Select(k => $"{k.Key} x{k.Value}")));
        log.AppendLine("sheet tampil: " + string.Join(", ", sheets));
        log.AppendLine("damage: " + string.Join(", ", hits));
        log.AppendLine($"simpangan kaki dari lantai di luar lompatan {offFloor:0.000}, fase {boss.Phase}, HP {boss.HP}");
    }

    static async Task Finish(StringBuilder log)
    {
        await Wait(1.2f);
        for (int g = 0; g < 400 && !boss.IsDefeated; g++) { boss.TakeHit(20, (Vector2)boss.transform.position + Vector2.left, HitKind.Ranged); hp.RestoreFull(); await Wait(0.03f); }
        log.AppendLine($"kalah {boss.IsDefeated}, fase {boss.Phase}");
        var fr = new List<string>(); float end = Time.realtimeSinceStartup + 4f; bool shot = false; float n0 = 1f; // warna hijau sprite: harus kembali 1 (tidak merah) selama animasi mati
        while (Time.realtimeSinceStartup < end)
        {
            string n = sr.gameObject.activeInHierarchy ? Short(sr.sprite.name) + (n0 != sr.color.g ? $"(g{n0 = sr.color.g:0.00})" : "") : "(hilang)";
            if (fr.Count == 0 || fr[fr.Count - 1] != n) fr.Add(n);
            if (!shot && n.StartsWith("mati_7")) { shot = true; await Shot("Mati"); }
            await Task.Yield();
        }
        log.AppendLine("frame: " + string.Join(" > ", fr) + $", kaki y {boss.transform.position.y - floorY:0.000}");
        foreach (var x in Object.FindObjectsByType<AreaExit>(FindObjectsInactive.Include))
            log.AppendLine($"{x.name}: terbuka {new SerializedObject(x).FindProperty("unlocked").boolValue}");
    }

    static async Task Shot(string name)
    {
        ScreenCapture.CaptureScreenshot("_TinjauMap/BossJagalV4/uji_" + name + ".png");
        await Task.Yield(); await Task.Yield();
    }
}
