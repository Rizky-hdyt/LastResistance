using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LastResistance.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Uji layar pembuka dan loading (GDD 6.14, 22 Desember 2026). Satu mode sekali jalan, hasil dicetak, tidak menyimpan scene.
// "mulai"   : dari Edit mode, tekan Play sungguhan, tanpa tombol: pembuka -> loading -> Main Menu sendiri. Mengambil foto.
// "adegan"  : (Play mode) foto logo jatuh dan adegan tembak, lalu periksa semua zombie kalah sebelum masuk Main Menu sendiri.
// "tombol"  : (Play mode) Enter melewati layar, Enter diulang selama transisi tidak boleh memilih Start Game.
// "klik"    : (Play mode) klik di tempat Start Game melewati layar tanpa ikut menekan Start Game.
// "kembali" : (Play mode) kembali ke Main Menu dari Pilih Map, Ranking, dan Pause di level: pembuka tidak tampil lagi.
public static class UjiLayarPembuka
{
    const string Foto = "Screenshots/Pembuka_";
    static float Now => Time.realtimeSinceStartup;
    static async Task Wait(float s) { float end = Now + s; while (Now < end) await Task.Yield(); }
    static async Task<bool> Until(System.Func<bool> ok, float max) { float end = Now + max; while (!ok()) { if (Now > end) return false; await Task.Yield(); } return true; }

    static SplashScreen Layar => Object.FindAnyObjectByType<SplashScreen>();
    static float Gelap(SplashScreen s) => s.transform.Find("Area/Gelap").GetComponent<Image>().color.a;
    static string Persen(SplashScreen s) => s.transform.Find("Area/Isi/Tulisan_Memuat/Persen")?.GetComponent<Text>().text;
    static bool Petunjuk(SplashScreen s) => s.transform.Find("Area/Isi/Petunjuk").gameObject.activeInHierarchy;
    static string Scene => SceneManager.GetActiveScene().name;

    public static async Task<string> Run(string mode)
    {
        var log = new StringBuilder();
        if (mode == "mulai")
        {
            if (EditorApplication.isPlaying) return "Mode ini harus dari Edit mode";
            log.AppendLine($"Scene terbuka di Editor: {Scene}; opsi Play {EditorSettings.enterPlayModeOptions}");
            EditorApplication.EnterPlaymode();
            if (!await Until(() => EditorApplication.isPlaying && Layar != null, 25f)) return log + "GAGAL: layar pembuka tidak muncul";
            float t0 = Now; string last = ""; bool f1 = false, f2 = false, f3 = false;
            while (Layar != null && Now - t0 < 20f)
            {
                var s = Layar; bool menu = Scene == "MainMenu"; float g = Gelap(s); int p = int.Parse(Persen(s).TrimEnd('%'));
                string st = menu ? "transisi di MainMenu" : g > 0.99f ? "gelap" : p < 100 ? "memuat" : "siap";
                if (st != last) { log.AppendLine($"  t {Now - t0:0.00}s [{Scene}] {st}: {p}%, gelap {g:0.00}, petunjuk {Petunjuk(s)}"); last = st; }
                if (!f1 && !menu && p >= 60) { ScreenCapture.CaptureScreenshot(Foto + "1_memuat.png"); f1 = true; }
                if (f1 && !f2 && !menu && p == 100 && Petunjuk(s) && g < 0.01f) { ScreenCapture.CaptureScreenshot(Foto + "2_siap.png"); f2 = true; }
                if (menu && !f3 && g < 0.5f) { ScreenCapture.CaptureScreenshot(Foto + "3_transisi.png"); f3 = true; }
                await Task.Yield();
            }
            log.AppendLine($"  t {Now - t0:0.00}s [{Scene}] layar pembuka hilang: {Layar == null}");
            await Wait(0.3f);
            ScreenCapture.CaptureScreenshot(Foto + "4_mainmenu.png");
            await Wait(0.5f);
            log.AppendLine($"Akhir: scene {Scene}, navigasi menu aktif {EventSystem.current.sendNavigationEvents}, terpilih {EventSystem.current.currentSelectedGameObject?.name}, AudioListener {Object.FindObjectsByType<AudioListener>(FindObjectsInactive.Exclude).Length}, EventSystem {Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Exclude).Length}");
            return log.ToString();
        }

        if (!EditorApplication.isPlaying) return "Mode ini harus dari Play mode";
        var set = InputSystem.settings; var bg = set.backgroundBehavior; var ed = set.editorInputBehaviorInPlayMode;
        set.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        set.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        try
        {
            var kb = InputSystem.GetDevice<Keyboard>(); var mouse = InputSystem.GetDevice<Mouse>();
            async Task Enter() { InputSystem.QueueStateEvent(kb, new KeyboardState(Key.Enter)); await Wait(0.05f); InputSystem.QueueStateEvent(kb, new KeyboardState()); await Wait(0.05f); }
            if (mode == "adegan")
            {
                SceneManager.LoadScene("SplashScreen"); await Wait(0.1f); await Until(() => Layar != null, 5f);
                var zombie = Enumerable.Range(1, 4).Select(i => Layar.transform.Find("Area/Isi/Zombie_" + i).GetComponent<Image>()).ToArray();
                bool Kalah(Image z) => z.sprite.name.Contains("kena_mati");
                float t0 = Now, siap = -1f, habis = -1f; int foto = 0, tembak = 0; float maju = -999f;
                float[] saat = { 0.55f, 0.85f, 1.05f }, lawan = { 0.53f, 1.25f, 2.6f };
                while (Layar != null && Scene == "SplashScreen" && Now - t0 < 15f)
                {
                    if (siap < 0f && Petunjuk(Layar)) siap = Now;
                    if (foto < 3 && Now - t0 >= saat[foto]) ScreenCapture.CaptureScreenshot(Foto + "adegan_" + ++foto + ".png");
                    else if (foto >= 3 && foto < 6 && siap > 0f && Now - siap >= lawan[foto - 3]) ScreenCapture.CaptureScreenshot(Foto + "adegan_" + ++foto + ".png");
                    int k = zombie.Count(Kalah);
                    if (k > tembak) { log.AppendLine($"  zombie {k} kena, {Now - siap:0.00}s setelah siap"); tembak = k; }
                    if (k == 4 && habis < 0f) habis = Now - siap;
                    foreach (var z in zombie) if (!Kalah(z)) maju = Mathf.Max(maju, z.rectTransform.anchoredPosition.x);
                    await Task.Yield();
                }
                float rexX = 100f;
                log.AppendLine($"Semua zombie kalah {habis:0.00}s setelah siap; masuk menu {Now - siap:0.00}s; jarak terdekat ke Rex {rexX - maju:0} px -> {(habis > 0f && maju < rexX - 60f ? "OK" : "GAGAL")}");
            }
            else if (mode == "tombol")
            {
                SceneManager.LoadScene("SplashScreen"); await Wait(0.1f); await Until(() => Layar != null, 5f);
                float t0 = Now;
                await Until(() => Layar != null && Persen(Layar) == "100%", 8f);
                log.AppendLine($"Bar penuh t {Now - t0:0.00}s"); t0 = Now;
                int n = 0;
                while (Layar != null && Now - t0 < 6f) { await Enter(); n++; }
                log.AppendLine($"Enter ditekan {n} kali; pembuka selesai {Now - t0:0.00}s setelah tekanan pertama, scene {Scene}");
                await Wait(1f);
                log.AppendLine($"1 detik kemudian: scene {Scene} -> {(Scene == "MainMenu" ? "OK" : "GAGAL, Start Game ikut tertekan")}");
                await Enter(); await Wait(1f);
                log.AppendLine($"Enter lagi di Main Menu: scene {Scene} -> {(Scene == "LevelSelect" ? "OK, Start Game berfungsi" : "GAGAL")}");
            }
            else if (mode == "klik")
            {
                SceneManager.LoadScene("MainMenu"); await Wait(0.6f);
                var rt = (RectTransform)GameObject.Find("Pilihan_STARTGAME").transform;
                Vector2 pos = RectTransformUtility.WorldToScreenPoint(null, rt.TransformPoint(rt.rect.center));
                async Task Klik() { InputSystem.QueueStateEvent(mouse, new MouseState { position = pos }.WithButton(MouseButton.Left)); await Wait(0.05f); InputSystem.QueueStateEvent(mouse, new MouseState { position = pos }); await Wait(0.05f); }
                SceneManager.LoadScene("SplashScreen"); await Wait(0.1f); await Until(() => Layar != null, 5f);
                await Until(() => Layar != null && Persen(Layar) == "100%", 8f);
                float t0 = Now; int n = 0;
                while (Layar != null && Now - t0 < 6f) { await Klik(); n++; }
                log.AppendLine($"Klik {n} kali di tempat Start Game {pos}; pembuka selesai {Now - t0:0.00}s, scene {Scene}");
                await Wait(1f);
                log.AppendLine($"1 detik kemudian: scene {Scene} -> {(Scene == "MainMenu" ? "OK" : "GAGAL, klik tembus")}");
                await Klik(); await Wait(1f);
                log.AppendLine($"Klik lagi di Main Menu: scene {Scene} -> {(Scene == "LevelSelect" ? "OK, Start Game berfungsi" : "GAGAL")}");
            }
            else if (mode == "kembali")
            {
                bool muncul = false; UnityEngine.Events.UnityAction<Scene, LoadSceneMode> cek = (s, m) => { if (s.name == "SplashScreen") muncul = true; };
                SceneManager.sceneLoaded += cek;
                const System.Reflection.BindingFlags F = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
                SceneManager.LoadScene("LevelSelect"); await Wait(0.8f);
                typeof(ArenaSelectMenu).GetMethod("Back", F).Invoke(Object.FindAnyObjectByType<ArenaSelectMenu>(), null); await Wait(0.8f);
                log.AppendLine($"Pilih Map -> kembali: {Scene}, pembuka {Layar != null}");
                SceneManager.LoadScene("Ranking"); await Wait(0.8f);
                typeof(RankingMenu).GetMethod("Back", F).Invoke(Object.FindAnyObjectByType<RankingMenu>(), null); await Wait(0.8f);
                log.AppendLine($"Ranking -> kembali: {Scene}, pembuka {Layar != null}");
                SceneManager.LoadScene("Level1_RuinedCity"); await Wait(5f);
                var pm = Object.FindAnyObjectByType<PauseMenu>(); pm.Pause(); await Wait(0.3f);
                foreach (var nama in new[] { "mainMenuButton", "confirmYes" })
                {
                    var f = typeof(PauseMenu).GetField(nama, F);
                    if (f == null) { log.AppendLine($"  field {nama} tidak ada: " + string.Join(",", typeof(PauseMenu).GetFields(F).Where(x => x.FieldType == typeof(Button)).Select(x => x.Name))); continue; }
                    ((Button)f.GetValue(pm)).onClick.Invoke(); await Wait(0.3f);
                }
                await Wait(1f);
                log.AppendLine($"Level 1 -> Pause -> Main Menu: {Scene}, pembuka {Layar != null}");
                SceneManager.sceneLoaded -= cek;
                log.AppendLine($"Scene SplashScreen pernah dimuat lagi: {muncul}");
            }
        }
        finally { set.backgroundBehavior = bg; set.editorInputBehaviorInPlayMode = ed; }
        return log.ToString();
    }
}
