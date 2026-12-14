using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Combat;
using LastResistance.Enemies;
using LastResistance.Health;
using LastResistance.Level;
using LastResistance.Player;
using LastResistance.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

// Uji Soldier bantuan tanpa pintu (14 Desember 2026): satu anggota kelompok dikalahkan, Soldier terakhir memakai radio, lalu
// bantuan harus muncul di luar tepi kanan layar dan berjalan masuk. Juga cek menu jeda menyembunyikan crosshair.
public static class UjiBantuanTepi
{
    static async Task Wait(float s) { float end = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < end) await Task.Yield(); }

    public static async Task<string> Run(string scene)
    {
        var log = new StringBuilder();
        EditorApplication.isPaused = false;
        LastResistance.Meta.PlayerSession.Username = null;
        var kb = InputSystem.GetDevice<Keyboard>();
        SceneManager.LoadScene(scene); await Wait(3f);
        var squad = Object.FindAnyObjectByType<SoldierSquad>();
        foreach (var z in Object.FindObjectsByType<Zombie>()) z.gameObject.SetActive(false);
        var p = Object.FindAnyObjectByType<PlayerMovement>();
        var hp = p.GetComponent<PlayerHealth>();
        var members = squad.Members.ToArray();
        float left = members.Min(m => m.transform.position.x);
        p.Teleport(new Vector2(left - 6f, members[0].transform.position.y + 0.5f)); await Wait(1f);
        log.AppendLine($"{scene}: kelompok {squad.name}, {members.Length} anggota di x {left:0.#}..{members.Max(m => m.transform.position.x):0.#}, pemain x {p.transform.position.x:0.#}");
        ((IDamageable)members[0]).TakeHit(999, (Vector2)members[0].transform.position + Vector2.left, HitKind.Ranged);
        var cam = Camera.main;
        for (int k = 0; k < 6; k++) { await Wait(1f); log.AppendLine($"  t+{k + 1}s: " + string.Join(", ", members.Select(m => $"{m.name} mati={m.IsDead} state={m.CurrentState}")) + $", memanggil={squad.IsCalling}, sudah={squad.HasCalled}"); if (hp.CurrentHP < 80) hp.Heal(100); }
        float until = Time.realtimeSinceStartup + 14f; int logged = 0;
        while (Time.realtimeSinceStartup < until && logged < 3)
        {
            if (hp.CurrentHP < 80) hp.Heal(100);
            var r = squad.Reinforcements;
            while (logged < r.Count)
            {
                var s = r[logged];
                float edge = cam.transform.position.x + cam.orthographicSize * cam.aspect;
                log.AppendLine($"  bantuan {logged + 1} muncul di ({s.transform.position.x:0.##}, {s.transform.position.y:0.##}); tepi kanan layar x {edge:0.##}; pemain x {p.transform.position.x:0.##}");
                logged++;
                var watch = s; float x0 = watch.transform.position.x;
                _ = Watch(log, watch, cam, logged, x0);
            }
            await Task.Yield();
        }
        await Wait(2.5f);
        log.AppendLine($"  radio dipakai: {squad.HasCalled}, bantuan muncul {squad.SpawnedCount}");

        // Menu jeda: crosshair hilang, kursor sistem tampil.
        var img = Object.FindAnyObjectByType<Crosshair>().GetComponent<UnityEngine.UI.Image>();
        bool before = img.enabled;
        InputSystem.QueueStateEvent(kb, new KeyboardState(Key.Escape)); await Wait(0.1f); InputSystem.QueueStateEvent(kb, new KeyboardState()); await Wait(0.3f);
        log.AppendLine($"Jeda: timeScale {Time.timeScale}, crosshair {(before ? "tampil" : "tersembunyi")} → {(img.enabled ? "tampil" : "tersembunyi")}, kursor sistem {(Cursor.visible ? "tampil" : "tersembunyi")}");
        InputSystem.QueueStateEvent(kb, new KeyboardState(Key.Escape)); await Wait(0.1f); InputSystem.QueueStateEvent(kb, new KeyboardState()); await Wait(0.3f);
        log.AppendLine($"Lanjut: timeScale {Time.timeScale}, crosshair {(img.enabled ? "tampil" : "tersembunyi")}");
        EditorApplication.isPaused = true;
        return log.ToString();
    }

    static async Task Watch(StringBuilder log, Soldier s, Camera cam, int n, float x0)
    {
        await Wait(1.6f);
        if (s == null) return;
        float edge = cam.transform.position.x + cam.orthographicSize * cam.aspect;
        log.AppendLine($"    bantuan {n} 1,6 detik kemudian: x {x0:0.##} → {s.transform.position.x:0.##} (di layar: {s.transform.position.x < edge}), state {s.CurrentState}");
    }
}
