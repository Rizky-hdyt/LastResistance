using System.Text;
using System.Threading.Tasks;
using LastResistance.Level;
using LastResistance.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

// Uji tabung kaca pecah C2 (14 Desember 2026): anak tangga lama dihapus, tabung jadi platform satu arah. Pemain harus bisa
// berjalan lewat di depan tabung dan tetap bisa berdiri di atas tutupnya. Tidak ada yang disimpan.
public static class UjiTabungLab
{
    static async Task Wait(float s) { float end = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < end) await Task.Yield(); }

    public static async Task<string> Run()
    {
        var log = new StringBuilder();
        EditorApplication.isPaused = false;
        LastResistance.Meta.PlayerSession.Username = null;
        var kb = InputSystem.GetDevice<Keyboard>();
        void Keys(params Key[] k) => InputSystem.QueueStateEvent(kb, new KeyboardState(k));
        SceneManager.LoadScene("Level3_ContaminatedZone"); await Wait(3f);
        foreach (var mb in Object.FindObjectsByType<MonoBehaviour>())
            if (mb is LastResistance.Enemies.Zombie || mb is LastResistance.Enemies.Soldier) mb.gameObject.SetActive(false);
        var p = Object.FindAnyObjectByType<PlayerMovement>();
        var col = p.GetComponent<Collider2D>();
        var tube = GameObject.Find("SatuArah_tabung_kaca_pecah").GetComponent<BoxCollider2D>();
        log.AppendLine($"Tabung: x {tube.bounds.min.x:0.##}..{tube.bounds.max.x:0.##}, tutup y {tube.bounds.max.y:0.##}");
        Keys(Key.K); await Wait(0.2f); Keys(); await Wait(0.3f);
        p.Teleport(new Vector2(tube.bounds.min.x - 2.5f, 2.6f)); await Wait(0.8f);
        log.AppendLine($"Mulai di lantai: x {p.transform.position.x:0.##}, kaki {col.bounds.min.y:0.##}");
        for (int k = 0; k < 2; k++) { Keys(Key.D); await Wait(0.15f); Keys(); await Wait(0.15f); }
        var hits = Physics2D.RaycastAll((Vector2)col.bounds.center, Vector2.right, 5f, LayerMask.GetMask("Ground"));
        foreach (var h in hits) log.AppendLine($"  penghalang ke kanan: {h.collider.name} di x {h.point.x:0.##} (trigger {h.collider.isTrigger}, effector {h.collider.usedByEffector})");
        float x0 = p.transform.position.x;
        Keys(Key.D); await Wait(0.3f); log.AppendLine($"  tahan D 0,3 detik: kecepatan {p.Velocity.x:0.##}, x {x0:0.##} → {p.transform.position.x:0.##}");
        await Wait(1.4f); Keys(); await Wait(0.3f);
        log.AppendLine($"Jalan ke kanan 1,4 detik: x {p.transform.position.x:0.##} (lewat tabung: {p.transform.position.x > tube.bounds.max.x}), kaki {col.bounds.min.y:0.##}");
        p.Teleport(new Vector2(tube.bounds.center.x, tube.bounds.max.y + 1.2f)); await Wait(1f);
        log.AppendLine($"Jatuh di atas tabung: kaki {col.bounds.min.y:0.##} (tutup {tube.bounds.max.y:0.##}), grounded {p.IsGrounded}");
        EditorApplication.isPaused = true;
        return log.ToString();
    }
}
