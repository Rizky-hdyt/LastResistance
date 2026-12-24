using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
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
using Object = UnityEngine.Object;

// Uji Play mode tiga serangan khusus per boss (24 Desember 2026). Argumen: level 1-3, mode. Tiap panggilan di bawah 1 menit.
//  "khusus" : fase 2, tiap serangan khusus sekali dengan Rex diam: damage, benda yang muncul, gerak boss, gambar ke _TinjauMap/BossBaru24Des/uji.
//  "biasa"  : fase 2, tiap serangan biasa sekali (gerakan baru SUBJECT-07 dan hantaman pentungan Satpam).
//  "hindar" : tiap serangan khusus dengan Rex menghindar seperti yang ditulis di GDD: tidak boleh kena.
//  "alami"  : pertarungan berjalan sendiri 60 detik game (dipercepat 2x), fase 1 sampai 3: serangan yang dipakai dan damage.
//  "putus"  : tiap serangan khusus dipotong pindah fase, lalu Rex mati: benda serangan harus hilang.
//  "tamat"  : habisi boss, cek animasi mati dan pintu keluar.
// unity command script run --file AgentScripts/UjiBossKhusus.cs --entry UjiBossKhusus.Run --args '["1","khusus"]' --timeout 90
public static class UjiBossKhusus
{
    const BindingFlags Dalam = BindingFlags.NonPublic | BindingFlags.Instance;
    static readonly string[] Scenes = { "", "Level1_RuinedCity", "Level2_Factory", "Level3_ContaminatedZone" };

    static MonoBehaviour boss; static IArenaBoss arena; static BossSpecials specials; static SpriteRenderer sr;
    static PlayerMovement player; static PlayerHealth hp; static Rigidbody2D rb; static Collider2D badan; static PlayerData gerak;
    static StringBuilder log; static float floorY, homeX; static int level;

    static async Task Wait(float s) { float end = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < end) await Task.Yield(); }
    static object Panggil(object o, string m, params object[] a) => o.GetType().GetMethod(m, Dalam).Invoke(o, a);
    static string Aksi => (string)boss.GetType().GetProperty("CurrentAction").GetValue(boss);
    static int Fase => (int)boss.GetType().GetProperty("Phase").GetValue(boss);
    static int Darah => (int)boss.GetType().GetProperty("HP").GetValue(boss);
    static int DarahPenuh => (int)boss.GetType().GetProperty("MaxHP").GetValue(boss);
    static void Tembak(int dmg) => ((IDamageable)boss).TakeHit(dmg, (Vector2)boss.transform.position + Vector2.left, HitKind.Ranged);
    static string Pendek(string n) => Regex.Replace(n, @"^(satpam|jagal|lab)_|_\d+x\d+_\d+frame", "");
    static string Gambar => sr.gameObject.activeInHierarchy ? Pendek(sr.sprite.name) : "(hilang)";
    static float KakiRex => badan.bounds.min.y - floorY;

    static MonoBehaviour[] Benda() => Object.FindObjectsByType<MonoBehaviour>()
        .Where(m => m is BossSpore || m is BossHazard || m is BossShockwave || m is BossDog).ToArray();
    static T Cari<T>(string nama = "") where T : MonoBehaviour => Object.FindObjectsByType<T>().FirstOrDefault(m => m.name.Contains(nama));

    static async Task Masuk()
    {
        Application.runInBackground = true;
        SceneManager.LoadScene(Scenes[level]); await Wait(2f);
        foreach (var mb in Object.FindObjectsByType<MonoBehaviour>())
            if (mb is LastResistance.Enemies.Zombie || mb is LastResistance.Enemies.Soldier || mb is FallingDebris) mb.gameObject.SetActive(false);
        player = Object.FindAnyObjectByType<PlayerMovement>(); hp = player.GetComponent<PlayerHealth>(); rb = player.GetComponent<Rigidbody2D>(); badan = player.GetComponent<Collider2D>();
        gerak = (PlayerData)typeof(PlayerMovement).GetField("data", Dalam).GetValue(player);
        boss = level == 2 ? (MonoBehaviour)Object.FindAnyObjectByType<SangJagalBoss>() : Object.FindAnyObjectByType<MutantZombieBoss>();
        arena = (IArenaBoss)boss; specials = boss.GetComponent<BossSpecials>(); sr = boss.GetComponentInChildren<SpriteRenderer>();
        floorY = boss.transform.position.y; homeX = boss.transform.position.x;
        var cp = Object.FindObjectsByType<Checkpoint>(FindObjectsInactive.Include).First(c => c.name.Contains("RuangBoss") || c.name.Contains("Arena"));
        player.Teleport((Vector2)cp.transform.position + Vector2.up * 0.5f); await Wait(0.4f);
        player.Teleport(new Vector2(homeX - 6f, floorY + 1f)); await Wait(0.3f);
    }

    static async Task KeFase(int fase)
    {
        await Wait(1.2f);
        if (Fase >= fase) return;
        Tembak(Darah - Mathf.FloorToInt(DarahPenuh * (fase == 2 ? 0.64f : 0.3f)));
        await Wait(1.3f);
    }

    // Boss di tempat awalnya menghadap kiri, Rex sejauh itu di kirinya, tanpa sisa serangan.
    static async Task Tata(float jarak, float tinggi = 0f)
    {
        Panggil(boss, "Interrupt"); boss.StopAllCoroutines(); specials.Clear();
        foreach (var b in Benda()) Object.Destroy(b.gameObject);
        boss.transform.position = new Vector3(homeX, floorY, 0f); boss.GetComponent<Rigidbody2D>().position = boss.transform.position;
        player.Teleport(new Vector2(homeX - jarak, floorY + tinggi + 1f)); hp.RestoreFull(); await Wait(0.25f);
        while (hp.IsInvulnerable) await Task.Yield();
    }

    public static async Task<string> Run(string lv, string mode)
    {
        if (!Application.isPlaying) return "belum Play mode";
        log = new StringBuilder(); level = int.Parse(lv);
        string saring = mode.Contains(":") ? mode.Split(':')[1] : ""; mode = mode.Split(':')[0]; // mis. "khusus:gantung" = hanya uji yang nama atau catatannya memuat itu
        bool Pakai(Uji u) => saring == "" || u.metode.Contains(saring) || u.catatan.Contains(saring);
        await Masuk();
        switch (mode)
        {
            case "khusus": await KeFase(2); foreach (var u in Daftar().Where(Pakai)) await Satu(u, null); break;
            case "biasa": await KeFase(2); foreach (var u in Biasa().Where(Pakai)) await Satu(u, null); break;
            case "hindar": await KeFase(2); foreach (var u in Hindar().Where(h => Pakai(h.uji))) await Satu(u.uji, u.gerak); break;
            case "alami": await Alami(); break;
            case "putus": await Putus(); break;
            case "tamat": await Tamat(); break;
            default: return "mode: khusus | biasa | hindar | alami | putus | tamat";
        }
        Time.timeScale = 1f;
        return log.ToString();
    }

    class Uji { public string metode; public float jarak, tinggi; public (string nama, Func<bool> saat)[] foto = new (string, Func<bool>)[0]; public string catatan = ""; public float lama = 6f; }

    static bool F(string frame) => Gambar == frame;

    static Uji[] Daftar()
    {
        if (level == 1) return new[]
        {
            new Uji { metode = "HomeRunRock", jarak = 7f, foto = new (string, Func<bool>)[] { ("tanda", () => F("home_run_batu_7")), ("pukul", () => F("home_run_batu_9")), ("terbang", () => Cari<BossSpore>("Batu") is BossSpore b && boss.transform.position.x - b.transform.position.x > 4f), ("pecah", () => Cari<BossHazard>("Pecah")?.Frame == 1) } },
            new Uji { metode = "HomeRunRock", jarak = 6f, tinggi = 5.1f, catatan = "Rex di papan gantung", foto = new (string, Func<bool>)[] { ("papan", () => Cari<BossHazard>("Pecah")?.Frame == 1) } },
            new Uji { metode = "UndergroundClaw", jarak = 7f, foto = new (string, Func<bool>)[] { ("tanda", () => F("cakar_tanah_3")), ("gundukan", () => Cari<BossHazard>("Gundukan") is BossHazard g && boss.transform.position.x - g.transform.position.x > 4f), ("retak", () => Cari<BossHazard>("Raksasa")?.Frame == 3), ("cakar", () => Cari<BossHazard>("Raksasa")?.Frame == 6) } },
            new Uji { metode = "UndergroundClaw", jarak = 2.6f, catatan = "dekat", foto = new (string, Func<bool>)[] { ("hunjam", () => F("cakar_tanah_5")) } },
            new Uji { metode = "UndergroundClaw", jarak = 1.7f, tinggi = 2.7f, catatan = "Rex di atap kios", foto = new (string, Func<bool>)[] { ("kios", () => Cari<BossHazard>("Raksasa")?.Frame == 6) } },
            new Uji { metode = "DogWhistle", jarak = 6f, foto = new (string, Func<bool>)[] { ("tiup", () => F("peluit_anjing_5")), ("lari", () => Cari<BossDog>() is BossDog d && d.transform.position.x < boss.transform.position.x - 1f), ("terkam", () => sr != null && Cari<BossDog>()?.GetComponentInChildren<SpriteRenderer>().sprite.name.EndsWith("_7") == true), ("gigit", () => Cari<BossDog>()?.GetComponentInChildren<SpriteRenderer>().sprite.name.EndsWith("_11") == true) } },
        };
        if (level == 2) return new[]
        {
            new Uji { metode = "BurningCleaver", jarak = 2.8f, foto = new (string, Func<bool>)[] { ("tanda", () => F("golok_membara_9")), ("tebas", () => F("golok_membara_11")), ("hantam", () => F("golok_membara_16")), ("api", () => Cari<BossShockwave>("Api") is BossShockwave w && boss.transform.position.x - w.transform.position.x > 4.5f) } },
            new Uji { metode = "BurningCleaver", jarak = 6f, catatan = "hanya api" },
            new Uji { metode = "HookLasso", jarak = 7.6f, foto = new (string, Func<bool>)[] { ("putar", () => F("laso_kait_4")), ("tancap", () => F("laso_kait_9")), ("tarik1", () => F("laso_kait_10")), ("tarik2", () => F("laso_kait_11")), ("tarik3", () => F("laso_kait_12")) } },
            new Uji { metode = "HookLasso", jarak = 5f, catatan = "kena saat ditarik" },
            new Uji { metode = "DragCleaver", jarak = 8f, foto = new (string, Func<bool>)[] { ("tanda", () => F("seret_golok_3")), ("lari", () => F("seret_golok_5")), ("tebas", () => F("seret_golok_10")), ("tanah", () => F("seret_golok_12")) } },
        };
        return new[]
        {
            new Uji { metode = "GiantArm", jarak = 3.6f, foto = new (string, Func<bool>)[] { ("bengkak", () => F("lengan_raksasa_10")), ("tanda", () => F("lengan_raksasa_13")), ("ayun", () => F("lengan_raksasa_15")), ("hantam", () => F("lengan_raksasa_16")), ("gelombang", () => Cari<BossShockwave>() is BossShockwave w && boss.transform.position.x - w.transform.position.x > 5f) } },
            new Uji { metode = "GiantArm", jarak = 6.5f, catatan = "hanya gelombang" },
            new Uji { metode = "ChemicalBomb", jarak = 6f, lama = 8f, foto = new (string, Func<bool>)[] { ("tanda", () => F("bom_kimia_8")), ("labu", () => Cari<BossSpore>("Labu") is BossSpore b && boss.transform.position.x - b.transform.position.x > 4f), ("ledakan", () => Cari<BossHazard>("Ledakan")?.Frame == 2), ("genangan", () => Cari<BossHazard>("Genangan")?.Frame == 4) } },
            new Uji { metode = "ChemicalBomb", jarak = 5.4f, tinggi = 5.1f, catatan = "Rex di platform gantung", lama = 8f, foto = new (string, Func<bool>)[] { ("gantung", () => Cari<BossHazard>("Genangan")?.Frame == 4) } },
            new Uji { metode = "RocketPunch", jarak = 6.5f, foto = new (string, Func<bool>)[] { ("tanda", () => F("tinju_roket_3")), ("nyala", () => F("tinju_roket_4")), ("terbang", () => F("tinju_roket_7")), ("darat", () => F("tinju_roket_11")) } },
            new Uji { metode = "RocketPunch", jarak = 9f, tinggi = 2.8f, catatan = "Rex di lift", foto = new (string, Func<bool>)[] { ("lift", () => F("tinju_roket_9")) } },
            new Uji { metode = "RocketPunch", jarak = 5.4f, tinggi = 5.1f, catatan = "Rex di platform gantung" },
        };
    }

    static Uji[] Biasa()
    {
        if (level == 2) return new[] { new Uji { metode = "Claw", jarak = 2.5f }, new Uji { metode = "Chain", jarak = 3.6f }, new Uji { metode = "Charge", jarak = 6f }, new Uji { metode = "JumpSlam", jarak = 6f }, new Uji { metode = "Spit", jarak = 7f } };
        string s = level == 1 ? "pentung" : "lab";
        return new[]
        {
            new Uji { metode = "Claw", jarak = 2.6f, foto = new (string, Func<bool>)[] { ("cakar", () => F("tusuk_6") || F("cakar_5")) } },
            new Uji { metode = "Claw", jarak = 3.8f, catatan = "luar jangkauan" },
            new Uji { metode = "Slam", jarak = 3.4f, foto = new (string, Func<bool>)[] { ("hantam", () => F("hantam_7") || F("pentung_hantam_5")) } },
            new Uji { metode = "Spit", jarak = 6.5f, foto = new (string, Func<bool>)[] { ("angkat", () => F("lengan_raksasa_2")), ("sembur", () => F("tusuk_7") || F("pentung_ayun_5")) } },
            new Uji { metode = "Charge", jarak = 6f, foto = new (string, Func<bool>)[] { ("merunduk", () => F("tinju_roket_13") || F("terjang_2")), ("lari", () => Aksi == "Charge" && boss.transform.position.x < homeX - 1.5f), ("tabrak", () => Aksi == "Crash"), ("pusing", () => Aksi == "Stunned") } },
        };
    }

    // ---------- Menghindar ----------

    static bool lompat; static float awalX;
    static float Pindah => Mathf.Abs(player.transform.position.x - awalX);
    static void Lompat() { if (lompat) return; lompat = true; rb.linearVelocity = new Vector2(0f, gerak.JumpVelocityForHeight(gerak.maxJumpHeight, Time.fixedDeltaTime)); }
    static void Lari(int arah) { rb.position += new Vector2(arah * gerak.moveSpeed * Time.deltaTime, 0f); }
    static float JarakBenda(MonoBehaviour b) => Mathf.Abs(b.transform.position.x - player.transform.position.x);

    static (Uji uji, Action gerak)[] Hindar()
    {
        float mulai = 0f;
        // Reaksi pemain: 0,15 detik setelah kejadian yang dilihat.
        bool Setelah(bool kejadian) { if (!kejadian && mulai == 0f) return false; if (mulai == 0f) mulai = Time.time; return Time.time >= mulai + 0.15f; }
        Action Ulang(Action a) { bool baru = true; return () => { if (baru) { baru = false; mulai = 0f; } a(); }; }
        void LompatiGelombang() { var w = Cari<BossShockwave>(); if (w != null && JarakBenda(w) < 2.6f) Lompat(); }
        if (level == 1) return new (Uji, Action)[]
        {
            (new Uji { metode = "HomeRunRock", jarak = 5.4f, catatan = "lari menjauh setelah batu dipukul" }, Ulang(() => { if (Setelah(Cari<BossSpore>("Batu") != null) && Pindah < 3f) Lari(-1); })),
            (new Uji { metode = "UndergroundClaw", jarak = 7f, catatan = "lari saat lantai retak" }, Ulang(() => { if (Setelah(Cari<BossHazard>("Raksasa") != null) && Pindah < 3f) Lari(1); })),
            (new Uji { metode = "DogWhistle", jarak = 6f, catatan = "lompat saat anjing 4 tile" }, Ulang(() => { var d = Cari<BossDog>(); if (d != null && JarakBenda(d) < 4f) Lompat(); })),
        };
        if (level == 2) return new (Uji, Action)[]
        {
            (new Uji { metode = "BurningCleaver", jarak = 5f, catatan = "lompati api" }, Ulang(LompatiGelombang)),
            (new Uji { metode = "HookLasso", jarak = 5f, catatan = "lompat saat kait menancap + 0,15 dtk" }, Ulang(() => { if (F("laso_kait_9") || mulai > 0f) if (Setelah(true)) Lompat(); })),
            (new Uji { metode = "DragCleaver", jarak = 7f, catatan = "lari menjauh lalu lompati gelombang" }, Ulang(() => { if (Setelah(F("seret_golok_4"))) { if (Cari<BossShockwave>() == null) Lari(-1); else LompatiGelombang(); } })),
        };
        return new (Uji, Action)[]
        {
            (new Uji { metode = "GiantArm", jarak = 5.5f, catatan = "di luar jangkauan, lompati gelombang" }, Ulang(LompatiGelombang)),
            (new Uji { metode = "ChemicalBomb", jarak = 6f, catatan = "lari setelah labu dilempar", lama = 8f }, Ulang(() => { if (Setelah(Cari<BossSpore>("Labu") != null) && Pindah < 3f) Lari(1); })),
            (new Uji { metode = "RocketPunch", jarak = 6.5f, catatan = "lari menjauh setelah tangki menyala" }, Ulang(() => { if (Setelah(F("tinju_roket_4")) && Mathf.Abs(player.transform.position.x - homeX) < 11f) Lari(-1); })),
        };
    }

    // ---------- Menjalankan satu serangan ----------

    static async Task Satu(Uji u, Action gerakRex)
    {
        await Tata(u.jarak, u.tinggi);
        object pemilik = specials.GetType().GetMethod(u.metode, Dalam) != null ? specials : (object)boss;
        bool selesai = false; int sebelum = hp.CurrentHP, akhir = sebelum; lompat = false; awalX = player.transform.position.x;
        var kena = new List<string>(); var frame = new List<string>(); var benda = new List<string>(); var sudah = new HashSet<string>();
        float maju = 0f, minY = 9f, maxY = -9f, mulai = Time.time; Vector2 rexAwal = badan.bounds.center;
        IEnumerator Bungkus() { yield return (IEnumerator)Panggil(pemilik, u.metode); selesai = true; }
        boss.StartCoroutine(Bungkus());
        float batas = Time.realtimeSinceStartup + u.lama;
        while (Time.realtimeSinceStartup < batas && (!selesai || Benda().Length > 0))
        {
            string n = Gambar;
            if (!selesai && (frame.Count == 0 || frame[frame.Count - 1] != n)) frame.Add(n);
            float y = boss.transform.position.y - floorY; minY = Mathf.Min(minY, y); maxY = Mathf.Max(maxY, y); maju = Mathf.Max(maju, homeX - boss.transform.position.x);
            foreach (var b in Benda())
                if (sudah.Add("id" + b.GetHashCode())) benda.Add($"{b.name.Replace("(Clone)", "")} t{Time.time - mulai:0.00} di {homeX - b.transform.position.x:0.0};{b.transform.position.y - floorY:0.0}");
            if (hp.CurrentHP < akhir) kena.Add($"{akhir - hp.CurrentHP} (t{Time.time - mulai:0.00} {n}, Rex {homeX - badan.bounds.center.x:0.0};{KakiRex:0.0})");
            akhir = hp.CurrentHP;
            foreach (var f in u.foto) if (!sudah.Contains(f.nama) && f.saat()) { sudah.Add(f.nama); await Foto($"L{level}_{u.metode}{(u.catatan == "" ? "" : "_" + u.catatan.Replace(' ', '-'))}_{f.nama}"); }
            gerakRex?.Invoke();
            await Task.Yield();
        }
        if (hp.CurrentHP < akhir) kena.Add($"{akhir - hp.CurrentHP} (t{Time.time - mulai:0.00} terakhir, Rex {homeX - badan.bounds.center.x:0.0};{KakiRex:0.0})");
        log.AppendLine($"## {u.metode} jarak {u.jarak:0.0}{(u.catatan == "" ? "" : ", " + u.catatan)}: damage [{string.Join(" | ", kena)}]");
        log.AppendLine($"   lama {Time.time - mulai:0.0} dtk, selesai {selesai}, boss maju {maju:0.0}, kaki y {minY:0.00}..{maxY:0.00}, Rex pindah {rexAwal.x - badan.bounds.center.x:0.0}, benda: {string.Join(", ", benda)}");
        if (gerakRex == null) log.AppendLine("   " + Ringkas(frame));
        var kurang = u.foto.Where(f => !sudah.Contains(f.nama)).Select(f => f.nama).ToArray(); if (kurang.Length > 0) log.AppendLine("   TIDAK TAMPIL: " + string.Join(", ", kurang));
    }

    static string Ringkas(List<string> f)
    {
        var sb = new StringBuilder(); string nama = "";
        foreach (var x in f) { int p = x.LastIndexOf('_'); string a = p > 0 ? x.Substring(0, p) : x, b = p > 0 ? x.Substring(p + 1) : ""; if (a != nama) { sb.Append((nama == "" ? "" : " ") + a + ":"); nama = a; } sb.Append(b + " "); }
        return sb.ToString();
    }

    // ---------- Pertarungan alami ----------

    static async Task Alami()
    {
        var aksi = new Dictionary<string, int>(); var urut = new List<string>(); var kena = new List<string>(); var masalah = new List<string>();
        string cur = ""; int akhir = hp.CurrentHP, tahap = 0; float t0 = Time.time, pindah = 0f, real = Time.realtimeSinceStartup + 42f; var acak = new System.Random(7);
        Time.timeScale = 2f;
        while (Time.time < t0 + 70f && Time.realtimeSinceStartup < real)
        {
            float t = Time.time - t0;
            if (tahap == 0 && t > 8f) { tahap = 1; Tembak(Darah - Mathf.FloorToInt(DarahPenuh * 0.6f)); }
            if (tahap == 1 && t > 40f) { tahap = 2; Tembak(Darah - Mathf.FloorToInt(DarahPenuh * 0.25f)); }
            string a = Aksi, k = $"F{Fase} {a}";
            if (k != cur) { cur = k; aksi[k] = aksi.TryGetValue(k, out var n) ? n + 1 : 1; if (a != "Idle" && !a.EndsWith("Tell")) urut.Add(a); }
            if (hp.CurrentHP < akhir) kena.Add($"{a} {akhir - hp.CurrentHP}");
            akhir = hp.CurrentHP; if (akhir < 60) { hp.RestoreFull(); akhir = hp.CurrentHP; }
            if (boss.transform.position.y < floorY - 0.05f) masalah.Add($"kaki {boss.transform.position.y - floorY:0.00} saat {a}");
            // Rex berpindah tempat setiap 3 detik: jarak 2,5 / 5 / 7,5 tile di sisi yang lapang, saat boss sedang jeda.
            if (Time.time > pindah && a == "Idle")
            {
                pindah = Time.time + 3f; float bx = boss.transform.position.x, d = new[] { 2.5f, 5f, 7.5f }[acak.Next(3)];
                float x = bx > (level == 1 ? 145f : level == 2 ? 75f : 115f) ? bx - d : bx + d;
                player.Teleport(new Vector2(x, floorY + (level == 1 && x > 141f && x < 149f ? 3.9f : 1f)));
            }
            await Task.Yield();
        }
        Time.timeScale = 1f;
        var khusus = new HashSet<string> { "HomeRunBatu", "CakarBawahTanah", "PeluitAnjing", "GolokMembara", "LasoKait", "SeretGolok", "LenganRaksasa", "BomKimia", "TinjuRoket" };
        for (int i = 1; i < urut.Count; i++) if (khusus.Contains(urut[i]) && khusus.Contains(urut[i - 1])) masalah.Add($"dua khusus berturut-turut: {urut[i - 1]} > {urut[i]}");
        log.AppendLine("aksi: " + string.Join(", ", aksi.Where(k => !k.Key.EndsWith("Tell")).Select(k => $"{k.Key} x{k.Value}")));
        log.AppendLine("urutan: " + string.Join(" > ", urut));
        log.AppendLine("damage: " + string.Join(", ", kena.GroupBy(x => x).Select(g => $"{g.Key} x{g.Count()}")));
        log.AppendLine($"fase akhir {Fase}, kaki boss y {boss.transform.position.y - floorY:0.000}, masalah: {(masalah.Count == 0 ? "tidak ada" : string.Join("; ", masalah.Distinct().Take(6)))}");
    }

    // ---------- Serangan terputus ----------

    static async Task Putus()
    {
        await KeFase(2);
        var metode = level == 1 ? new[] { "UndergroundClaw", "DogWhistle", "HomeRunRock" } : level == 2 ? new[] { "HookLasso", "DragCleaver", "BurningCleaver" } : new[] { "RocketPunch", "ChemicalBomb", "GiantArm" };
        // 1) Pindah ke fase 3 di tengah serangan pertama.
        await Tata(7f);
        boss.StartCoroutine((IEnumerator)Panggil(specials, metode[0]));
        float end = Time.realtimeSinceStartup + 5f;
        while (Time.realtimeSinceStartup < end && !(level == 1 ? Cari<BossHazard>("Gundukan") is BossHazard g && homeX - g.transform.position.x > 4f : level == 2 ? F("laso_kait_10") : F("tinju_roket_7"))) await Task.Yield();
        string saat = Gambar; var ada = Benda().Select(b => b.name).ToArray();
        Tembak(Darah - Mathf.FloorToInt(DarahPenuh * 0.3f)); float x0 = boss.transform.position.x; await Wait(0.3f);
        log.AppendLine($"pindah fase saat {metode[0]} ({saat}, benda {string.Join(" ", ada)}): aksi {Aksi}, sisa benda [{string.Join(" ", Benda().Select(b => b.name))}], bergeser {Mathf.Abs(boss.transform.position.x - x0):0.00}, damage badan terjang {(bool)boss.GetType().GetProperty("IsCharging").GetValue(boss)}");
        await Wait(1.2f); log.AppendLine($"  lalu fase {Fase}, aksi {Aksi}");
        // 2) Rex mati di tengah tiap serangan: boss kembali ke awal dan semua benda hilang.
        foreach (var m in metode)
        {
            if (m == metode[2]) await Masuk(); // tiga nyawa: kematian ketiga = Game Over, jadi level dimuat ulang dulu
            if (!arena.InBattleNow()) { player.Teleport(new Vector2(homeX - 6f, floorY + 1f)); await Wait(0.5f); }
            await Tata(7f);
            boss.StartCoroutine((IEnumerator)Panggil(specials, m));
            end = Time.realtimeSinceStartup + 6f; bool Muncul() => m == "RocketPunch" ? F("tinju_roket_7") : m == "HookLasso" ? F("laso_kait_10") : m == "ChemicalBomb" ? Cari<BossHazard>("Genangan") != null : Benda().Length > 0;
            while (Time.realtimeSinceStartup < end && !Muncul()) await Task.Yield();
            await Wait(0.15f); ada = Benda().Select(b => b.name.Replace("(Clone)", "")).ToArray(); saat = Gambar;
            for (int i = 0; i < 200 && !hp.IsDead; i++) { hp.TakeTickDamage(50); if (!hp.IsDead) await Task.Yield(); }
            float mati = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup < mati + 6f && hp.IsDead) await Task.Yield();
            await Wait(0.3f);
            log.AppendLine($"Rex mati saat {m} ({saat}, benda [{string.Join(" ", ada)}]): hidup lagi {!hp.IsDead}, sisa benda [{string.Join(" ", Benda().Select(b => b.name))}], boss {Aksi} fase {Fase} HP {Darah}/{DarahPenuh} di {boss.transform.position.x - homeX:0.00}, Rex di x {player.transform.position.x - homeX:0.0}");
        }
    }

    static bool InBattleNow(this IArenaBoss a) => ((IBoss)a).InBattle;

    // ---------- Boss kalah ----------

    static async Task Tamat()
    {
        await KeFase(3);
        await Tata(7f);
        boss.StartCoroutine((IEnumerator)Panggil(specials, level == 1 ? "DogWhistle" : level == 2 ? "DragCleaver" : "ChemicalBomb"));
        float end = Time.realtimeSinceStartup + 5f; while (Time.realtimeSinceStartup < end && !(level == 2 ? F("seret_golok_6") : level == 1 ? Cari<BossDog>() != null : Cari<BossHazard>("Genangan") != null)) await Task.Yield();
        string saat = Gambar; Tembak(9999); await Wait(0.1f);
        log.AppendLine($"kalah saat {saat}: {arena.IsDefeated}, sisa benda [{string.Join(" ", Benda().Select(b => b.name))}]");
        var fr = new List<string>(); end = Time.realtimeSinceStartup + 4.5f; bool foto = false;
        while (Time.realtimeSinceStartup < end)
        {
            string n = Gambar; if (fr.Count == 0 || fr[fr.Count - 1] != n) fr.Add(n);
            if (!foto && n == "mati_7") { foto = true; await Foto($"L{level}_mati"); }
            await Task.Yield();
        }
        log.AppendLine($"frame: {Ringkas(fr)}, kaki y {boss.transform.position.y - floorY:0.000}");
        foreach (var x in Object.FindObjectsByType<AreaExit>(FindObjectsInactive.Include))
            log.AppendLine($"{x.name}: terbuka {new SerializedObject(x).FindProperty("unlocked").boolValue}");
    }

    static async Task Foto(string name)
    {
        System.IO.Directory.CreateDirectory("_TinjauMap/BossBaru24Des/uji");
        ScreenCapture.CaptureScreenshot($"_TinjauMap/BossBaru24Des/uji/{name}.png");
        await Task.Yield(); await Task.Yield();
    }
}
