using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Level;
using LastResistance.Player;
using LastResistance.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

// Uji crosshair dan bidik langsung (14 Desember 2026): mouse tiruan di beberapa arah dari Rex, tanpa menembak. Dicatat arah
// hadap, state animator, crosshair, dan kursor sistem. Lalu tembakan keyboard J mematikan mode mouse. Tidak ada yang disimpan.
public static class UjiCrosshair
{
    static async Task Wait(float s) { float end = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < end) await Task.Yield(); }
    static Keyboard kb; static Mouse mouse;
    static void Keys(params Key[] k) => InputSystem.QueueStateEvent(kb, new KeyboardState(k));
    static void MouseAt(Vector2 screen) => InputSystem.QueueStateEvent(mouse, new MouseState { position = screen, delta = new Vector2(4f, 4f) });

    static readonly string[] States = { "Idle", "GunIdle", "GunRun", "GunJump", "GunFall", "AimUp", "AimUpDiag", "AimFwd", "AimDownDiag",
        "AimDown", "RunShot", "RunShotUp", "RunShotUpDiag", "RunShotDownDiag", "Shot", "ShotUp", "ShotUpDiag", "ShotDownDiag", "ShotDown", "Run", "Jump", "Fall" };

    public static async Task<string> Run()
    {
        var log = new StringBuilder();
        EditorApplication.isPaused = false;
        LastResistance.Meta.PlayerSession.Username = null;
        kb = InputSystem.GetDevice<Keyboard>(); mouse = InputSystem.GetDevice<Mouse>();
        SceneManager.LoadScene("Level1_RuinedCity"); await Wait(3f);
        foreach (var mb in Object.FindObjectsByType<MonoBehaviour>())
            if (mb is LastResistance.Enemies.Zombie || mb is LastResistance.Enemies.Soldier || mb is FallingDebris) mb.gameObject.SetActive(false);
        var p = Object.FindAnyObjectByType<PlayerMovement>();
        var facing = p.GetComponent<PlayerFacing>();
        var anim = p.GetComponentInChildren<Animator>();
        var ch = Object.FindAnyObjectByType<Crosshair>();
        var img = ch.GetComponent<UnityEngine.UI.Image>();
        var cam = Camera.main;
        Keys(Key.K); await Wait(0.2f); Keys(); await Wait(0.3f); // penekanan pertama sesudah scene dimuat kadang hilang
        p.Teleport(new Vector2(8f, 2.5f)); await Wait(0.8f);

        string State()
        {
            int h = anim.GetCurrentAnimatorStateInfo(0).shortNameHash;
            return States.FirstOrDefault(n => Animator.StringToHash(n) == h) ?? h.ToString();
        }
        async Task Probe(string label, Vector2 offset, float wait = 0.35f)
        {
            Vector2 world = (Vector2)p.transform.position + Vector2.up * 1f + offset;
            Vector2 scr = cam.WorldToScreenPoint(world);
            MouseAt(scr); await Wait(wait);
            float dist = Vector2.Distance(img.rectTransform.position, scr);
            log.AppendLine($"{label}: hadap {(facing.Direction > 0 ? "kanan" : "kiri")}, state {State()}, RunSpeed {anim.GetFloat("RunSpeed"):0}, " +
                           $"crosshair {(img.enabled ? $"tampil (selisih {dist:0.#} px)" : "tersembunyi")}, kursor sistem {(Cursor.visible ? "tampil" : "tersembunyi")}");
        }

        await Probe("Diam, mouse kiri", new Vector2(-4f, 0f));
        await Probe("Diam, mouse kanan", new Vector2(4f, 0f));
        await Probe("Diam, mouse atas", new Vector2(0.2f, 5f));
        await Probe("Diam, mouse serong kanan atas", new Vector2(3f, 3f));
        await Probe("Diam, mouse serong kiri bawah", new Vector2(-3f, -2.5f));
        Keys(Key.D); await Wait(0.2f);
        await Probe("Lari ke kanan, mouse kiri", new Vector2(-4f, 0f));
        await Probe("Lari ke kanan, mouse serong kiri atas", new Vector2(-3f, 3f));
        await Probe("Lari ke kanan, mouse kanan", new Vector2(4f, 0f));
        Keys(Key.D, Key.Space); await Wait(0.1f); Keys(Key.D);
        await Probe("Melompat, mouse atas", new Vector2(0.2f, 5f), 0.15f);
        Keys(); await Wait(0.8f);
        Keys(Key.J); await Wait(0.15f); Keys(Key.A); await Wait(0.4f);
        log.AppendLine($"Sesudah tembak J lalu tahan A: mode mouse {facing.MouseAiming}, hadap {(facing.Direction > 0 ? "kanan" : "kiri")}, crosshair {(img.enabled ? "tampil" : "tersembunyi")}, kursor sistem {(Cursor.visible ? "tampil" : "tersembunyi")}");
        Keys(); await Wait(0.3f);
        await Probe("Mouse digerakkan lagi (kanan)", new Vector2(4f, 0f));
        // Jeda dengan crosshair serong kanan atas untuk tangkapan layar.
        await Probe("Foto: mouse serong kanan atas", new Vector2(3.5f, 3f), 0.6f);
        EditorApplication.isPaused = true;
        return log.ToString();
    }
}
