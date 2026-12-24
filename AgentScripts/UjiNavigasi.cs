using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Level;
using LastResistance.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Uji navigasi semua layar menu dengan keyboard dan mouse buatan (23 Desember 2026), jalankan dari Play mode.
// Argumen: menu | setelan | pilih | peringkat | jeda | inventory | peti | tamat | hasil | akhir (dipisah koma).
// Tidak menekan tombol yang menghapus progres atau mengganti tampilan layar. Volume dikembalikan ke nilai semula.
public static class UjiNavigasi
{
    static Keyboard kb; static Mouse mouse; static StringBuilder log; static int gagal;

    static async Task W(float s) { float e = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < e) await Task.Yield(); }
    static T F<T>() where T : UnityEngine.Object => UnityEngine.Object.FindAnyObjectByType<T>(FindObjectsInactive.Include);
    static T Get<T>(object o, string f) => (T)o.GetType().GetField(f, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(o);
    static string Pilih => EventSystem.current != null && EventSystem.current.currentSelectedGameObject != null ? EventSystem.current.currentSelectedGameObject.name : "-";
    static string Scene => SceneManager.GetActiveScene().name;

    static async Task Tekan(params Key[] keys)
    {
        foreach (var k in keys) { InputSystem.QueueStateEvent(kb, new KeyboardState(k)); await W(0.06f); InputSystem.QueueStateEvent(kb, new KeyboardState()); await W(0.09f); }
    }

    // Nama objek, atau "Induk/Nama" bila ada beberapa objek bernama sama.
    static Vector2 Tengah(string nama)
    {
        var bagian = nama.Split('/');
        var rt = UnityEngine.Object.FindObjectsByType<RectTransform>().First(r => r.name == bagian[^1] && r.gameObject.activeInHierarchy && (bagian.Length == 1 || r.parent.name == bagian[0]));
        return rt.TransformPoint(rt.rect.center);
    }

    static async Task Arahkan(string nama, float geser = 0f) { InputSystem.QueueStateEvent(mouse, new MouseState { position = Tengah(nama) + Vector2.right * geser, delta = new Vector2(3f, 3f) }); await W(0.12f); }

    static async Task Klik(string nama)
    {
        await Arahkan(nama); var p = Tengah(nama);
        InputSystem.QueueStateEvent(mouse, new MouseState { position = p }.WithButton(UnityEngine.InputSystem.LowLevel.MouseButton.Left)); await W(0.06f);
        InputSystem.QueueStateEvent(mouse, new MouseState { position = p }); await W(0.12f);
    }

    static void Cek(string apa, string harap, string nyata) { bool ok = harap == nyata; if (!ok) gagal++; log.AppendLine($"  {(ok ? "ok   " : "GAGAL")} {apa}: {nyata}{(ok ? "" : $" (seharusnya {harap})")}"); }
    static void Cek(string apa, bool ok) { if (!ok) gagal++; log.AppendLine($"  {(ok ? "ok   " : "GAGAL")} {apa}"); }

    static async Task Buka(string scene)
    {
        Time.timeScale = 1f; SceneManager.LoadScene(scene); await Task.Yield(); await W(0.45f);
        Time.timeScale = 8f; float e = Time.realtimeSinceStartup + 9f; while (LastResistance.Core.LevelIntro.Active && Time.realtimeSinceStartup < e) await Task.Yield(); Time.timeScale = 1f;
    }

    public static async Task<string> Run(string bagian)
    {
        if (!EditorApplication.isPlaying) return "Jalankan dari Play mode";
        log = new StringBuilder(); gagal = 0;
        var s = InputSystem.settings; var lama = (s.editorInputBehaviorInPlayMode, s.backgroundBehavior);
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView; s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        kb = InputSystem.AddDevice<Keyboard>("UjiKeyboard"); mouse = InputSystem.AddDevice<Mouse>("UjiMouse");
        try
        {
            foreach (var b in bagian.Split(','))
            {
                log.AppendLine(b + ":");
                switch (b) { case "menu": await Menu(); break; case "setelan": await Setelan(); break; case "pilih": await PilihMap(); break; case "peringkat": await Peringkat(); break; case "jeda": await Jeda(); break; case "inventory": await Inventory(); break; case "peti": await Peti(); break; case "tamat": await Tamat(); break; case "hasil": await Hasil(); break; case "akhir": await Akhir(); break; }
            }
        }
        catch (Exception e) { gagal++; log.AppendLine("  GAGAL " + e.Message + " di " + e.StackTrace.Split('\n').FirstOrDefault(l => l.Contains("UjiNavigasi"))); }
        finally { InputSystem.RemoveDevice(kb); InputSystem.RemoveDevice(mouse); s.editorInputBehaviorInPlayMode = lama.editorInputBehaviorInPlayMode; s.backgroundBehavior = lama.backgroundBehavior; Time.timeScale = 1f; }
        log.AppendLine($"{gagal} gagal");
        return log.ToString();
    }

    static async Task Menu()
    {
        await Buka("MainMenu"); Cek("awal", "Pilihan_MULAI", Pilih);
        await Tekan(Key.S); Cek("S", "Pilihan_RANKING", Pilih); await Tekan(Key.DownArrow); Cek("panah bawah", "Pilihan_PENGATURAN", Pilih);
        await Tekan(Key.S); Cek("S", "Pilihan_KELUAR", Pilih); await Tekan(Key.W, Key.W); Cek("W W", "Pilihan_RANKING", Pilih);
        await Arahkan("Pilihan_PENGATURAN"); Cek("mouse di atas PENGATURAN", "Pilihan_PENGATURAN", Pilih);
        await Klik("Pilihan_PENGATURAN"); Cek("klik PENGATURAN membuka panel", F<SettingsMenu>().IsOpen);
        await Klik("Kembali"); Cek("klik ESC KEMBALI menutup panel", !F<SettingsMenu>().IsOpen); Cek("pilihan kembali", "Pilihan_PENGATURAN", Pilih);
        await Tekan(Key.W, Key.Enter); await W(0.4f); Cek("Enter di RANKING", "Ranking", Scene);
        await Tekan(Key.Escape); await W(0.4f); Cek("Esc dari Ranking", "MainMenu", Scene);
        await Klik("Pilihan_MULAI"); await W(0.4f); Cek("klik MULAI", "LevelSelect", Scene);
    }

    static async Task Setelan()
    {
        await Buka("MainMenu"); await Tekan(Key.S, Key.S, Key.Enter); var m = F<SettingsMenu>(); Cek("Enter membuka panel", m.IsOpen); Cek("tab awal", "Tab_AUDIO", Pilih);
        var hal = Get<GameObject[]>(m, "tabPages"); int Aktif() => Array.FindIndex(hal, h => h.activeSelf);
        await Tekan(Key.D); Cek("D: tab dan halamannya", "Tab_TAMPILAN 1", Pilih + " " + Aktif()); await Tekan(Key.RightArrow); Cek("panah kanan", "Tab_KONTROL 2", Pilih + " " + Aktif());
        await Tekan(Key.S); Cek("S masuk ke daftar tombol: " + Pilih, Pilih.StartsWith("Ubah_"));
        var baris = EventSystem.current.currentSelectedGameObject; var tulisan = baris.transform.Find("Label").GetComponent<Text>(); string asal = tulisan.text;
        await Tekan(Key.Enter); await W(0.15f); Cek("Enter menunggu tombol baru", "TEKAN...", tulisan.text);
        await Tekan(Key.Escape); await W(0.15f); Cek("Esc membatalkan, tombol tetap", asal, tulisan.text); Cek("panel tetap terbuka", m.IsOpen);
        await Klik("Tab_AUDIO"); Cek("klik tab AUDIO", "0", Aktif().ToString());
        // Volume: tambah lalu kurang, jadi nilai akhirnya sama dengan semula.
        (float m, float e) Vol() => (LastResistance.Meta.GameSettings.MusicVolume, LastResistance.Meta.GameSettings.SfxVolume);
        var v0 = Vol(); await Klik("Baris_MUSIK/Kurang"); var v1 = Vol(); await Klik("Baris_MUSIK/Tambah"); var v2 = Vol();
        Cek($"klik - hanya mengubah musik: {v0} jadi {v1}", v1.m < v0.m && v1.e == v0.e); Cek("klik + mengembalikannya", v0.ToString(), v2.ToString());
        await Tekan(Key.Escape); Cek("Esc menutup panel", !m.IsOpen); Cek("pilihan kembali", "Pilihan_PENGATURAN", Pilih);
    }

    static async Task PilihMap()
    {
        await Buka("LevelSelect"); Cek("awal di sebuah kartu: " + Pilih, Pilih.StartsWith("Kartu_"));
        await Tekan(Key.A, Key.A, Key.A); Cek("A sampai ujung kiri", "Kartu_1", Pilih); await Tekan(Key.D); Cek("D", "Kartu_2", Pilih);
        var nama = Get<Text>(F<ArenaSelectMenu>(), "detailName"); Cek("rincian mengikuti kartu", "FACTORY", nama.text);
        await Tekan(Key.S); Cek("S ke tombol MULAI", "Mulai", Pilih); await Tekan(Key.W); Cek("W kembali ke kartu yang sama", "Kartu_2", Pilih);
        await Arahkan("Kartu_3"); Cek("mouse di atas kartu 3", "Kartu_3", Pilih);
        await Tekan(Key.A); Cek("A saat kursor diam di kartu 3", "Kartu_2", Pilih); await Arahkan("Kartu_3", 24f); Cek("mouse bergerak di kartu yang sama", "Kartu_3", Pilih);
        var tanya = Get<GameObject>(F<ArenaSelectMenu>(), "confirmPanel");
        await Tekan(Key.N); Cek("N membuka kotak tanya", tanya.activeSelf); Cek("pilihan awal aman", "Batal", Pilih);
        await Tekan(Key.W); Cek("W tetap di kotak tanya", "Batal", Pilih); await Tekan(Key.S); Cek("S tetap di kotak tanya", "Batal", Pilih);
        await Tekan(Key.A); Cek("A", "Ya", Pilih); await Tekan(Key.D); Cek("D", "Batal", Pilih);
        await Tekan(Key.Escape); Cek("Esc menutup kotak tanya", !tanya.activeSelf); Cek("tetap di Pilih Map", "LevelSelect", Scene);
        await Klik("PermainanBaru"); Cek("klik PERMAINAN BARU", tanya.activeSelf); await Klik("Batal"); Cek("klik BATAL", !tanya.activeSelf);
        await Klik("Kembali"); await W(0.4f); Cek("klik ESC KEMBALI", "MainMenu", Scene);
        await Buka("LevelSelect"); await Tekan(Key.A, Key.A, Key.A, Key.Enter); await W(0.8f); Cek("Enter di kartu 1", "Level1_RuinedCity", Scene);
    }

    static async Task Peringkat()
    {
        await Buka("Ranking"); Cek("awal", "Tab_RUINED CITY", Pilih); await Tekan(Key.D); Cek("D", "Tab_FACTORY", Pilih); await Tekan(Key.D, Key.D); Cek("D D", "Tab_TOTAL", Pilih); await Tekan(Key.A); Cek("A", "Tab_CONTAMINATED", Pilih);
        await Klik("Tab_FACTORY"); Cek("klik tab FACTORY", "Tab_FACTORY", Pilih);
        await Klik("Kembali"); await W(0.4f); Cek("klik ESC KEMBALI", "MainMenu", Scene);
    }

    static async Task Jeda()
    {
        await Buka("Level1_RuinedCity"); await W(0.2f); var p = F<PauseMenu>(); await Tekan(Key.Escape); Cek("Esc membuka jeda", p.IsPaused); Cek("awal", "Lanjutkan", Pilih);
        await Tekan(Key.S); Cek("S", "Pengaturan", Pilih); await Tekan(Key.Enter); var m = F<SettingsMenu>(); Cek("Enter membuka Pengaturan", m.IsOpen); Cek("tab awal", "Tab_AUDIO", Pilih);
        await Tekan(Key.Escape); Cek("Esc kembali ke jeda", !m.IsOpen && p.IsPaused); Cek("pilihan kembali", "Pengaturan", Pilih);
        await Tekan(Key.S, Key.Enter); var tanya = Get<GameObject>(p, "confirm"); Cek("MAIN MENU bertanya dulu", tanya.activeSelf); Cek("pilihan awal aman", "Batal", Pilih);
        await Tekan(Key.W); Cek("W tetap di kotak tanya", "Batal", Pilih); await Tekan(Key.A); Cek("A", "Ya", Pilih);
        await Tekan(Key.Escape); Cek("Esc menutup kotak tanya", !tanya.activeSelf && p.IsPaused); await Klik("Lanjutkan"); Cek("klik LANJUTKAN", !p.IsPaused && Time.timeScale == 1f);
        await Tekan(Key.Escape); await Tekan(Key.Escape); Cek("Esc dua kali: buka lalu lanjut", !p.IsPaused);
        await Tekan(Key.Escape, Key.S, Key.S, Key.Enter); await Klik("Ya"); await W(0.4f); Cek("klik YA, KELUAR", "MainMenu", Scene);
    }

    static async Task Peti()
    {
        await Buka("Level1_RuinedCity"); await W(0.2f); var rex = F<LastResistance.Interaction.PlayerInteractor>().transform;
        var peti = UnityEngine.Object.FindObjectsByType<ItemChest>().OrderBy(c => c.transform.position.x).First(); rex.position = peti.transform.position + new Vector3(-0.4f, 0.2f, 0f); await W(0.6f);
        var tanda = peti.GetComponentInChildren<LastResistance.Interaction.KeyPrompt>(true); bool Tampak() => tanda.gameObject.activeInHierarchy;
        Cek("tutup tombol tampil di dekat peti", Tampak()); await Tekan(Key.E); await W(0.5f); Cek("E membuka peti, tutup tombol hilang", !Tampak());
    }

    static async Task Tamat()
    {
        async Task Habis() { for (int i = 0; i < 3; i++) { LastResistance.Lives.LivesManager.Instance.LoseLife(); await W(0.7f); } }
        await Buka("Level1_RuinedCity"); await W(0.2f); await Habis(); Cek("nyawa habis: Game Over", LastResistance.Lives.LivesManager.Instance.IsGameOver); Cek("awal", "Ulangi", Pilih);
        await Tekan(Key.S); Cek("S", "MainMenu", Pilih); await Tekan(Key.W); Cek("W", "Ulangi", Pilih); await Tekan(Key.Escape); Cek("Esc tidak membuka jeda", !F<PauseMenu>().IsPaused);
        await Tekan(Key.Enter); await W(0.8f); Cek("Enter mengulang area", Scene == "Level1_RuinedCity" && !LastResistance.Lives.LivesManager.Instance.IsGameOver);
        while (LastResistance.Core.LevelIntro.Active) await Task.Yield(); await Habis(); await Klik("MainMenu"); await W(0.4f); Cek("klik MAIN MENU", "MainMenu", Scene);
    }

    static async Task Hasil()
    {
        await Buka("Level1_RuinedCity"); F<AreaResultPanel>().Show(AreaContext.Current.Data, 135.51f, 135.51f, true, 1); await W(0.9f); Cek("awal", "Lanjut", Pilih); // hanya panelnya: tidak ada waktu yang disimpan
        await Tekan(Key.Enter); await W(0.8f); Cek("Enter ke map berikutnya", "Level2_Factory", Scene);
    }

    static async Task Akhir()
    {
        await Buka("Ending"); Cek("awal", "LihatRanking", Pilih); await Tekan(Key.D); Cek("D", "MainMenu", Pilih); await Tekan(Key.A, Key.Enter); await W(0.4f); Cek("Enter di LIHAT RANKING", "Ranking", Scene);
        await Buka("Ending"); await Klik("MainMenu"); await W(0.4f); Cek("klik MAIN MENU", "MainMenu", Scene);
    }

    static async Task Inventory()
    {
        await Buka("Level1_RuinedCity"); await W(0.2f); var isi = F<LastResistance.Inventory.PlayerStorage>(); foreach (var it in isi.Catalog.items) isi.TryAdd(it, 3, out _);
        await Tekan(Key.Tab); Cek("Tab membuka inventory", InventoryPanel.IsOpen); var inv = F<InventoryPanel>(); var jd = Get<Text>(inv, "infoTitle"); var ket = Get<Text>(inv, "infoText");
        await Klik("Storage2"); log.AppendLine($"        {jd.text} | {ket.text}"); Cek("klik item menampilkan namanya", jd.text != "Pilih item");
        var sebelum = isi.GetSlot(1); await Tekan(Key.G); Cek($"G membuang {sebelum.item.itemName}: {jd.text} {ket.text}", isi.GetSlot(1) == null && ket.text == "Dibuang.");
        // Seret item keluar panel.
        var a = Tengah("Storage3"); var b = new Vector2(a.x, 40f); var item = isi.GetSlot(2); InputSystem.QueueStateEvent(mouse, new MouseState { position = a }); await W(0.08f);
        InputSystem.QueueStateEvent(mouse, new MouseState { position = a }.WithButton(UnityEngine.InputSystem.LowLevel.MouseButton.Left)); await W(0.08f);
        for (int i = 1; i <= 6; i++) { InputSystem.QueueStateEvent(mouse, new MouseState { position = Vector2.Lerp(a, b, i / 6f), delta = (b - a) / 6f }.WithButton(UnityEngine.InputSystem.LowLevel.MouseButton.Left)); await W(0.04f); }
        Cek("ikon ikut kursor saat diseret", Get<Image>(inv, "dragIcon").enabled); InputSystem.QueueStateEvent(mouse, new MouseState { position = b }); await W(0.12f);
        Cek($"seret keluar membuang {item.item.itemName}", isi.GetSlot(2) == null); await Tekan(Key.Tab); Cek("Tab menutup inventory", !InventoryPanel.IsOpen);
    }
}
