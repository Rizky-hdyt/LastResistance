using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Enemies;
using LastResistance.Health;
using LastResistance.Level;
using LastResistance.Lives;
using LastResistance.Player;
using LastResistance.UI;
using UnityEngine;

// Uji Soldier (GDD 5.1, Tabel Data 6, LDD 1.2a): menembak, berjaga sendiri tidak memanggil bantuan, kelompok S5 memanggil
// bantuan dari pintu gedung x 228 (bertahap, maks 3 di layar, total 5), bantuan batal jika Soldier terakhir kalah saat radio.
public static class TestSoldier
{
    static async Task W(float s) { float e = Time.time + s; while (Time.time < e) await Task.Yield(); }
    static Soldier S(string name) => Object.FindObjectsByType<Soldier>(FindObjectsInactive.Include).First(s => s.name == name);

    static void Invulnerable(PlayerHealth hp, bool on)
    {
        var f = typeof(PlayerHealth).GetField("invulnerableUntil", BindingFlags.NonPublic | BindingFlags.Instance);
        f.SetValue(hp, on ? float.MaxValue : float.NegativeInfinity);
    }

    public static async Task<string> Run(string step)
    {
        var sb = new StringBuilder();
        while (LastResistance.Core.LevelIntro.Active) await Task.Yield(); // animasi masuk level selesai dulu
        var move = Object.FindAnyObjectByType<PlayerMovement>();
        var hp = move.GetComponent<PlayerHealth>();
        var lives = LivesManager.Instance;
        foreach (var m in Object.FindObjectsByType<Mutant>(FindObjectsInactive.Exclude)) m.gameObject.SetActive(false);

        if (step == "s3")
        {
            // Rex di lantai 2 gedung (y 5): Soldier lantai 2 melihat, membidik 0,4 s, lalu menembak; peluru mengenai Rex.
            var a = S("Soldier_S3_Lantai2"); var b = S("Soldier_S3_Lantai3");
            sb.AppendLine($"Soldier S3: MaxHP {a.MaxHP} (harap 30), hadap {a.Facing}, {a.CurrentState}/{b.CurrentState}");
            int hits = 0; hp.Damaged += d => hits++;
            int h0 = hp.CurrentHP;
            move.Teleport(new Vector2(108.5f, 3.6f)); // di atas lantai 1 (y 2,5) kiri
            float t0 = Time.time, aimAt = -1f, fireSeen = -1f;
            while (Time.time - t0 < 5f)
            {
                if (aimAt < 0f && a.IsAiming) aimAt = Time.time - t0;
                if (fireSeen < 0f && Object.FindObjectsByType<EnemyBullet>(FindObjectsInactive.Exclude).Length > 0) fireSeen = Time.time - t0;
                await Task.Yield();
            }
            sb.AppendLine($"Rex di lantai 1 x 108,5: Soldier lantai 2 {a.CurrentState}, mulai membidik {aimAt:0.00} s, peluru pertama {fireSeen:0.00} s (harap ±0,4 s setelah bidik), Rex terkena {hits}×, HP {h0} → {hp.CurrentHP}");
            hp.RestoreFull();
        }
        else if (step == "lone")
        {
            // Soldier S4 berjaga sendiri: tidak pernah memakai radio.
            var s4 = S("Soldier_S4");
            Invulnerable(hp, true);
            move.Teleport(new Vector2(152f, 1.02f));
            bool radio = false; float t0 = Time.time;
            while (Time.time - t0 < 6f) { radio |= s4.CurrentState == Soldier.State.Radio; await Task.Yield(); }
            Invulnerable(hp, false);
            sb.AppendLine($"Soldier S4 (sendiri): {s4.CurrentState}, memakai radio selama 6 s: {(radio ? "YA (salah)" : "tidak")}");
        }
        else if (step == "squad")
        {
            var squad = Object.FindAnyObjectByType<SoldierSquad>();
            var s1 = S("Soldier_S5_1"); var s2 = S("Soldier_S5_2");
            var door = Object.FindAnyObjectByType<ReinforcementDoor>();
            Invulnerable(hp, true);
            move.Teleport(new Vector2(215f, 1.02f));
            await W(1.2f);
            sb.AppendLine($"Rex x 215: S5_1 {s1.CurrentState}, S5_2 {s2.CurrentState}");
            s1.TakeHit(999, move.transform.position, LastResistance.Combat.HitKind.Ranged);
            float t0 = Time.time, radioAt = -1f, calledAt = -1f; string hint = "";
            int maxAlive = 0; var spawnX = new System.Collections.Generic.List<string>();
            int seen = 0;
            while (Time.time - t0 < 30f)
            {
                if (radioAt < 0f && s2.CurrentState == Soldier.State.Radio) { radioAt = Time.time - t0; await W(0.4f); hint = HintBanner.CurrentText; }
                if (calledAt < 0f && squad.HasCalled) calledAt = Time.time - t0;
                var rs = squad.Reinforcements.Where(r => r != null).ToList();
                while (seen < rs.Count) { var r = rs[seen]; spawnX.Add($"{r.name}@{Time.time - t0:0.0}s x{r.transform.position.x:0.0}"); seen++; }
                int alive = rs.Count(r => !r.IsDead);
                maxAlive = Mathf.Max(maxAlive, alive);
                // Kalahkan bantuan yang sudah selesai keluar, agar sisanya bisa datang.
                foreach (var r in rs) if (!r.IsDead && r.CurrentState != Soldier.State.Emerge && Time.time - t0 > calledAt + 3.5f) r.TakeHit(999, move.transform.position, LastResistance.Combat.HitKind.Ranged);
                if (squad.SpawnedCount >= 5 && rs.All(r => r.IsDead)) break;
                await Task.Yield();
            }
            sb.AppendLine($"S5_1 dikalahkan → S5_2 memakai radio pada {radioAt:0.00} s (harap 3), petunjuk: \"{hint}\", radio selesai {calledAt:0.00} s (harap 4,5)");
            sb.AppendLine($"Bantuan: {squad.SpawnedCount} (harap 5), paling banyak hidup bersamaan {maxAlive} (harap ≤ 3), pintu terbuka {door.OpenAmount:0.00}");
            sb.AppendLine("  " + string.Join("; ", spawnX));
            Invulnerable(hp, false);
        }
        else if (step == "cancel")
        {
            // Respawn mengembalikan kelompok; lalu Soldier terakhir dikalahkan saat memakai radio → bantuan batal.
            lives.SetCheckpoint(Object.FindObjectsByType<Checkpoint>(FindObjectsSortMode.None).First(c => c.name == "Checkpoint_CP3"));
            foreach (var st in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include).OfType<ICheckpointState>()) st.RestoreState();
            await W(0.3f);
            var squad = Object.FindAnyObjectByType<SoldierSquad>();
            var s1 = S("Soldier_S5_1"); var s2 = S("Soldier_S5_2");
            sb.AppendLine($"Setelah respawn: S5_1 mati={s1.IsDead}, S5_2 mati={s2.IsDead}, bantuan tersisa {squad.Reinforcements.Count(r => r != null)}, sudah memanggil={squad.HasCalled}");
            Invulnerable(hp, true);
            move.Teleport(new Vector2(215f, 1.02f));
            await W(1f);
            s1.TakeHit(999, move.transform.position, LastResistance.Combat.HitKind.Ranged);
            float t0 = Time.time;
            while (s2.CurrentState != Soldier.State.Radio && Time.time - t0 < 5f) await Task.Yield();
            await W(0.7f);
            s2.TakeHit(999, move.transform.position, LastResistance.Combat.HitKind.Melee);
            await W(4f);
            sb.AppendLine($"S5_2 dikalahkan 0,7 s setelah mulai radio: sudah memanggil={squad.HasCalled}, bantuan {squad.SpawnedCount} (harap 0)");
            Invulnerable(hp, false);
        }
        else if (step == "freeze_emerge")
        {
            // Untuk screenshot: Soldier bantuan sedang keluar dari pintu.
            var squad = Object.FindAnyObjectByType<SoldierSquad>();
            foreach (var st in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include).OfType<ICheckpointState>()) st.RestoreState();
            await W(0.3f);
            var s1 = S("Soldier_S5_1"); var s2 = S("Soldier_S5_2");
            Invulnerable(hp, true);
            move.Teleport(new Vector2(219.5f, 1.02f));
            await W(0.8f);
            s1.TakeHit(999, move.transform.position, LastResistance.Combat.HitKind.Ranged);
            float t0 = Time.time;
            while (squad.SpawnedCount < 2 && Time.time - t0 < 12f) await Task.Yield();
            await W(0.35f);
            Debug.Break();
            sb.AppendLine($"Dibekukan: {squad.SpawnedCount} bantuan keluar, S5_2 {s2.CurrentState}");
        }
        else if (step == "freeze_radio")
        {
            var squad = Object.FindAnyObjectByType<SoldierSquad>();
            foreach (var st in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include).OfType<ICheckpointState>()) st.RestoreState();
            await W(0.3f);
            var s1 = S("Soldier_S5_1"); var s2 = S("Soldier_S5_2");
            typeof(SoldierSquad).GetField("hintShown", BindingFlags.NonPublic | BindingFlags.Static).SetValue(null, false); // petunjuk tampil lagi untuk gambar
            Invulnerable(hp, true);
            move.Teleport(new Vector2(218.5f, 1.02f));
            await W(0.8f);
            s1.TakeHit(999, move.transform.position, LastResistance.Combat.HitKind.Ranged);
            float t0 = Time.time;
            while (s2.CurrentState != Soldier.State.Radio && Time.time - t0 < 6f) await Task.Yield();
            await W(0.5f);
            Debug.Break();
            sb.AppendLine($"Dibekukan: S5_2 {s2.CurrentState}, petunjuk \"{HintBanner.CurrentText}\"");
        }
        else if (step == "freeze_shoot")
        {
            // Untuk screenshot: Soldier S3 membidik/menembak Rex.
            var a = S("Soldier_S3_Lantai2");
            Invulnerable(hp, true);
            move.Teleport(new Vector2(109f, 3.6f));
            float t0 = Time.time;
            foreach (var old in Object.FindObjectsByType<EnemyBullet>(FindObjectsInactive.Exclude)) Object.Destroy(old.gameObject);
            while (!a.IsAiming && Time.time - t0 < 8f) await Task.Yield();
            while (a.IsAiming && Time.time - t0 < 9f) await Task.Yield();   // tepat setelah menembak
            await W(0.3f);
            Debug.Break();
            sb.AppendLine($"Dibekukan: Soldier lantai 2 {a.CurrentState}, peluru di layar {Object.FindObjectsByType<EnemyBullet>(FindObjectsInactive.Exclude).Length}");
        }
        else if (step == "vuln") Invulnerable(hp, false);
        return sb.ToString();
    }
}
