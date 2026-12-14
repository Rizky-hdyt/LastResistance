using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Level;
using LastResistance.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
// Uji tangga miring (14 Desember 2026): W di kaki tangga naik ke lereng, berjalan sampai atas, diam di tengah tidak meluncur,
// berjalan turun, lewat di bawah tangga, dan melompat ke lereng. Username dikosongkan agar tidak ada yang tersimpan.
public static class UjiTanggaMiring
{
    static async Task Wait(float s) { float end = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < end) await Task.Yield(); }
    static Keyboard kb;
    static void Keys(params Key[] k) => InputSystem.QueueStateEvent(kb, new KeyboardState(k));

    public static async Task<string> Run()
    {
        var log = new StringBuilder();
        EditorApplication.isPaused = false;
        LastResistance.Meta.PlayerSession.Username = null;
        kb = InputSystem.GetDevice<Keyboard>();
        foreach (var scene in new[] { "Level2_Factory", "Level3_ContaminatedZone" })
        {
            SceneManager.LoadScene(scene); await Wait(3f);
            foreach (var mb in Object.FindObjectsByType<MonoBehaviour>())
                if (mb is LastResistance.Enemies.Zombie || mb is LastResistance.Enemies.Soldier || mb is FallingDebris) mb.gameObject.SetActive(false);
            foreach (var h in Object.FindObjectsByType<Hazard>()) h.enabled = false;
            var p = Object.FindAnyObjectByType<PlayerMovement>();
            var col = p.GetComponent<Collider2D>();
            float Feet() => col.bounds.min.y;
            Keys(Key.K); await Wait(0.2f); Keys(); await Wait(0.2f); // penekanan pertama sesudah scene dimuat kadang hilang
            foreach (var s in Object.FindObjectsByType<StairSlope>())
            {
                int d = s.Direction;
                Key up = d > 0 ? Key.D : Key.A, down = d > 0 ? Key.A : Key.D;
                log.AppendLine($"{scene} {s.name}: kaki {s.Foot}, mulai {s.Start}, puncak {s.Top}");
                // 1. W di kaki tangga.
                p.Teleport(new Vector2(s.Foot.x - d * 0.5f, s.Foot.y + 1f)); await Wait(0.6f);
                Keys(Key.W); await Wait(0.15f); Keys(); await Wait(0.3f);
                log.AppendLine($"  W di kaki: kaki {Feet():0.##} (lereng mulai {s.Start.y:0.##}), grounded {p.IsGrounded}");
                // 2. Jalan naik sampai puncak.
                Keys(up); await Wait((Vector2.Distance(s.Start, s.Top) / p.Data.moveSpeed) + 0.6f); Keys(); await Wait(0.3f);
                log.AppendLine($"  jalan naik: x {p.transform.position.x:0.##}, kaki {Feet():0.##} (puncak {s.Top.y:0.##}), grounded {p.IsGrounded}");
                // 3. Diam di tengah lereng 1,5 detik.
                Vector2 mid = Vector2.Lerp(s.Start, s.Top, 0.5f);
                p.Teleport(new Vector2(mid.x, mid.y + 1.2f)); await Wait(0.5f);
                float y0 = Feet(), x0 = p.transform.position.x; await Wait(1.5f);
                log.AppendLine($"  diam di tengah: kaki {y0:0.##} → {Feet():0.##}, x {x0:0.##} → {p.transform.position.x:0.##}, grounded {p.IsGrounded}");
                // 4. Lompat di lereng.
                Keys(Key.Space); await Wait(0.25f); float jumpY = Feet(); Keys(); await Wait(1.2f);
                log.AppendLine($"  lompat di lereng: kaki naik ke {jumpY:0.##}, mendarat {Feet():0.##}, grounded {p.IsGrounded}");
                // 5. Jalan turun sampai lantai.
                Keys(down); await Wait((Vector2.Distance(s.Start, s.Top) / p.Data.moveSpeed) + 0.8f); Keys(); await Wait(0.4f);
                log.AppendLine($"  jalan turun: x {p.transform.position.x:0.##}, kaki {Feet():0.##} (lantai {s.Foot.y:0.##}), grounded {p.IsGrounded}");
                if (s.name.EndsWith("tangga_besi")) { var mid2 = Vector2.Lerp(s.Start, s.Top, 0.45f); p.Teleport(new Vector2(mid2.x, mid2.y + 1.2f)); await Wait(0.8f); EditorApplication.isPaused = true; return log.ToString() + "(jeda untuk tangkapan layar di lereng Lab)"; }
                // 6. Lewat di bawah tangga dari lantai (tanpa W).
                p.Teleport(new Vector2(s.Foot.x - d * 0.8f, s.Foot.y + 1f)); await Wait(0.5f);
                Keys(up); await Wait(0.9f); Keys(); await Wait(0.3f);
                log.AppendLine($"  jalan di lantai ke arah tangga: x {p.transform.position.x:0.##} (kaki tangga {s.Foot.x:0.##}), kaki {Feet():0.##}");
            }
        }
        EditorApplication.isPaused = true;
        return log.ToString();
    }
}
