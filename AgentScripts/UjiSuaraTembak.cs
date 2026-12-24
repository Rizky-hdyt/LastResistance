using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Bosses;
using LastResistance.Core;
using LastResistance.Enemies;
using LastResistance.Health;
using LastResistance.Player;
using LastResistance.Weapons;
using Unity.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

// Uji Play mode suara tembakan (Tabel Data 15): keluaran suara game direkam apa adanya ke _TinjauMap/SuaraTembak/rekam/<mode>.wav,
// lalu diukur dengan node AgentScripts/suara/ukur.js. Tidak menyimpan scene, Ranking, atau pengaturan. Scene lain: "boss@Level2_Factory". Mode:
//  "tembak"  : tahan klik ke udara, ke tanah, magazine habis, reload penuh, reload batal, lalu amunisi habis.
//  "musuh"   : menembak zombie, Soldier menembak, menembak Soldier.
//  "boss"    : menembak boss Level 1 dengan musik boss.
//  "pembuka" : layar pembuka sampai Main Menu (tiga tembakan Rex).
//  "musik"   : musik Level 1 saja, 45 detik, untuk melihat sisa ruang sebelum suara terpotong.
public static class UjiSuaraTembak
{
    static readonly List<float> suara = new List<float>();
    static readonly StringBuilder log = new StringBuilder();
    static PlayerGun gun; static PlayerWeapons weapons; static PlayerMovement player; static PlayerHealth hp; static int saluran;

    // Satu langkah = satu frame game 1/60 detik; suara frame itu ikut direkam.
    static async Task Frame()
    {
        await Task.Yield();
        int n = AudioRenderer.GetSampleCountForCaptureFrame();
        if (n <= 0) return;
        using var buf = new NativeArray<float>(n * saluran, Allocator.Temp);
        AudioRenderer.Render(buf);
        for (int i = 0; i < buf.Length; i += saluran) suara.Add(buf[i]);
    }
    static async Task Detik(float s, System.Action tiapFrame = null) { for (int i = 0; i < Mathf.RoundToInt(s * 60f); i++) { tiapFrame?.Invoke(); await Frame(); } }
    static void Tanda(string s) => log.AppendLine($"{suara.Count / (float)AudioSettings.outputSampleRate:0.00}s {s}");

    static void Mouse(Vector2 arah, bool tekan)
    {
        var m = UnityEngine.InputSystem.Mouse.current; var st = new MouseState { position = Camera.main.WorldToScreenPoint((Vector2)player.transform.position + Vector2.up * 0.5f + arah * 5f) };
        InputSystem.QueueStateEvent(m, tekan ? st.WithButton(MouseButton.Left, true) : st);
    }
    static async Task Tembak(Vector2 arah, float detik)
    {
        int a = weapons.ActiveRanged.ammoInMagazine; await Detik(detik, () => Mouse(arah, true)); Mouse(arah, false); await Frame();
        log.AppendLine($"  peluru {a} -> {weapons.ActiveRanged.ammoInMagazine}, blokir {player.GetComponentInChildren<PlayerAnimator>().BlocksActions}, inventory {LastResistance.UI.InventoryPanel.IsOpen}");
    }
    static async Task Tombol(Key k) { InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(k)); await Frame(); await Frame(); InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState()); await Frame(); }

    public static async Task<string> Run(string mode)
    {
        if (!Application.isPlaying) return "belum Play mode";
        Application.runInBackground = true; suara.Clear(); log.Clear();
        string scene = mode.Contains('@') ? mode.Split('@')[1] : "Level1_RuinedCity", rekaman = mode; mode = mode.Split('@')[0];
        LastResistance.Meta.PlayerSession.Username = "";
        if (mode == "pembuka") return await Pembuka();
        SceneManager.LoadScene(scene);
        for (float t = Time.realtimeSinceStartup + 2f; Time.realtimeSinceStartup < t;) await Task.Yield();
        while (LevelIntro.Active) await Task.Yield(); // tombol terkunci selama animasi awal level
        player = Object.FindAnyObjectByType<PlayerMovement>(); hp = player.GetComponent<PlayerHealth>();
        gun = player.GetComponentInChildren<PlayerGun>(); weapons = player.GetComponentInChildren<PlayerWeapons>();
        weapons.Select(WeaponSlot.Ranged1);
        var audio = Object.FindAnyObjectByType<GameAudio>(); audio.MusicVolume = 0.6f; audio.SfxVolume = 1f;
        foreach (var d in Object.FindObjectsByType<LastResistance.Level.FallingDebris>()) d.gameObject.SetActive(false);
        AudioSettings.GetDSPBufferSize(out int buf, out int num);
        saluran = AudioSettings.speakerMode == AudioSpeakerMode.Mono ? 1 : 2;
        log.AppendLine($"mode {rekaman}, {AudioSettings.outputSampleRate} Hz, penyangga {buf} x {num}, saluran {saluran}, senjata {weapons.ActiveRanged?.data.name}");
        Time.captureFramerate = 60; AudioRenderer.Start();
        try
        {
            if (mode == "tembak") await ModeTembak(); else if (mode == "musuh") await ModeMusuh(); else if (mode == "klik") await ModeKlik(); else if (mode == "musik") { DiamkanMusuh(); await Detik(45f); } else await ModeBoss();
        }
        finally { AudioRenderer.Stop(); Time.captureFramerate = 0; }
        Directory.CreateDirectory("_TinjauMap/SuaraTembak/rekam"); Tulis($"_TinjauMap/SuaraTembak/rekam/{rekaman}.wav");
        return log.ToString();
    }

    static async Task<string> Pembuka()
    {
        saluran = AudioSettings.speakerMode == AudioSpeakerMode.Mono ? 1 : 2; Time.captureFramerate = 60; AudioRenderer.Start();
        try { SceneManager.LoadScene("SplashScreen"); await Detik(11f); } finally { AudioRenderer.Stop(); Time.captureFramerate = 0; }
        Directory.CreateDirectory("_TinjauMap/SuaraTembak/rekam"); Tulis("_TinjauMap/SuaraTembak/rekam/pembuka.wav"); log.AppendLine("scene akhir " + SceneManager.GetActiveScene().name);
        return log.ToString();
    }

    static void DiamkanMusuh() { foreach (var m in Object.FindObjectsByType<MonoBehaviour>()) if (m is Zombie || m is Soldier) m.gameObject.SetActive(false); }

    static async Task ModeTembak()
    {
        DiamkanMusuh(); var slot = weapons.ActiveRanged; await Detik(0.5f);
        weapons.AddAmmo(slot.ammo, 90, out _); Tanda("tahan klik ke depan"); await Tembak(Vector2.right, 1.2f);
        await Detik(0.6f); Tanda("tahan klik ke tanah"); await Tembak(new Vector2(1f, -0.9f), 1f);
        await Detik(0.5f); Tanda("habiskan magazine lalu reload sendiri"); slot.ammoInMagazine = 3; await Tembak(Vector2.right, 0.5f);
        Tanda($"reload berjalan: {gun.IsReloading}"); while (gun.IsReloading) await Frame(); Tanda($"reload selesai, isi {slot.ammoInMagazine}");
        await Detik(0.4f); slot.ammoInMagazine = 5; await Tombol(Key.R); Tanda($"reload manual: {gun.IsReloading}"); await Detik(0.8f);
        gun.CancelReload(); Tanda($"reload batal: {gun.IsReloading}"); await Detik(1.6f);
        slot.ammoInMagazine = 0; weapons.TakeAmmo(slot.ammo, 9999); Tanda("amunisi habis, tahan klik"); await Tembak(Vector2.right, 1.4f); await Detik(0.3f);
    }

    static async Task ModeMusuh()
    {
        var zombies = Object.FindObjectsByType<Zombie>().Take(3).ToArray(); var soldier = Object.FindObjectsByType<Soldier>().First();
        var asal = (Vector2)player.transform.position; DiamkanMusuh(); await Detik(0.3f);
        for (int i = 0; i < zombies.Length; i++) { zombies[i].transform.position = asal + new Vector2(6f + i * 1.5f, 0f); zombies[i].gameObject.SetActive(true); }
        await Detik(0.2f); Tanda($"tembak {zombies.Length} zombie, HP {string.Join(",", zombies.Select(z => z.HP))}"); await Tembak(Vector2.right, 1.6f); log.AppendLine($"  sisa HP {string.Join(",", zombies.Select(z => z.HP))}");
        foreach (var z in zombies) z.gameObject.SetActive(false);
        soldier.transform.position = asal + new Vector2(8f, 0f); soldier.gameObject.SetActive(true); Tanda("Soldier menembak"); await Detik(3.4f, hp.RestoreFull);
        Tanda($"tembak Soldier, HP {soldier.HP}"); await Tembak(Vector2.right, 1.6f); log.AppendLine($"  sisa HP {soldier.HP}"); await Detik(0.6f);
    }

    // Klik pertama setelah Play mode dimulai: apakah tombolnya terbaca, dan kapan peluru pertama keluar.
    static async Task ModeKlik()
    {
        DiamkanMusuh(); var fire = InputSystem.actions.FindAction("Gameplay/Fire", true); var slot = weapons.ActiveRanged;
        for (int i = 0; i < 90; i++)
        {
            Mouse(Vector2.right, true); await Frame();
            if (i % 9 == 0) log.AppendLine($"  frame {i}: fokus {Application.isFocused}, mouse aktif {UnityEngine.InputSystem.Mouse.current.enabled}, aksi aktif {fire.enabled}, tertekan {fire.IsPressed()} / {UnityEngine.InputSystem.Mouse.current.leftButton.isPressed}, peluru {slot.ammoInMagazine}, reload {gun.IsReloading}, skala waktu {Time.timeScale}, gun aktif {gun.isActiveAndEnabled}");
        }
        Mouse(Vector2.right, false); await Frame();
    }

    static async Task ModeBoss()
    {
        DiamkanMusuh(); var mb = Object.FindObjectsByType<MonoBehaviour>().First(m => m is IArenaBoss); var boss = (IArenaBoss)mb;
        player.Teleport((Vector2)mb.transform.position + new Vector2(-6f, 0.5f)); for (int i = 0; i < 240 && !boss.InBattle; i++) await Frame();
        await Detik(1.5f, hp.RestoreFull); Tanda($"tembak boss, HP {boss.HP}");
        await Detik(3f, () => { hp.RestoreFull(); Mouse(new Vector2(Mathf.Sign(mb.transform.position.x - player.transform.position.x), 0f), true); }); log.AppendLine($"  sisa HP {boss.HP}"); Mouse(Vector2.right, false); await Detik(0.3f);
    }

    static void Tulis(string path)
    {
        using var w = new BinaryWriter(File.Create(path)); int n = suara.Count * 2, sr = AudioSettings.outputSampleRate;
        w.Write(Encoding.ASCII.GetBytes("RIFF")); w.Write(36 + n); w.Write(Encoding.ASCII.GetBytes("WAVEfmt ")); w.Write(16); w.Write((short)1); w.Write((short)1); w.Write(sr); w.Write(sr * 2); w.Write((short)2); w.Write((short)16);
        w.Write(Encoding.ASCII.GetBytes("data")); w.Write(n); float pk = 0f; int clip = 0;
        foreach (var s in suara) { pk = Mathf.Max(pk, Mathf.Abs(s)); if (Mathf.Abs(s) >= 1f) clip++; w.Write((short)Mathf.Clamp(Mathf.RoundToInt(s * 32767f), -32768, 32767)); }
        log.AppendLine($"{path}: {suara.Count / (float)sr:0.0}s, puncak {20f * Mathf.Log10(pk + 1e-9f):0.0} dB, sampel terpotong {clip}");
    }
}
