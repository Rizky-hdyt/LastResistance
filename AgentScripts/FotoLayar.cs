using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using LastResistance.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Foto semua layar UI di Play mode (23 Desember 2026), untuk membandingkan tampilan sebelum dan sesudah dirapikan.
// Argumen: folder tujuan (di dalam project) | daftar layar dipisah koma, atau "semua".
//   menu, setelan1, setelan2, setelan3, pilih, pilih3, hapus, peringkat, tutorial, hud, inventory, jeda, jeda2, hasil, tamat, akhir
// Tambahan (tidak ikut "semua"): tutorial2-tutorial5, boss (bar boss + banner), petunjuk (banner dua baris), penanda (tutup tombol
//   interaksi di peti), hasil3 (area terakhir), akhir2 (mulai bukan dari area 1), pembuka, cutscene, kartujudul
//   pilihbaru dan peringkatbaru (profil tanpa progres: map dan tab terkunci), tombolubah (interaksi, isi ulang, granat diganti),
//   tombolpanjang (semua tombol bernama panjang: tutorial 1-4, inventory, Pengaturan),
//   pilih1, peringkat4 (tab TOTAL), hudkritis (HP dan peluru habis), inventoryisi (item terpilih)
// Setiap foto sekaligus memeriksa tata letak layar itu (lihat Tata): tulisan dan gambar tepat di piksel, tulisan muat di kotaknya
// dan tidak bertumpuk, tombol bisa diklik. Tambahkan "tanpafoto" untuk hanya memeriksa, "mentah" untuk
// menyimpan gambar apa adanya (ukuran Game view lain, lihat UkuranGame.cs).
// Gambar disimpan 1280 × 720 (tepat 2x piksel kanvas 640 × 360). Tidak ada progres atau pengaturan yang diubah.
public static class FotoLayar
{
    static string dir;
    static StringBuilder log;

    static async Task Wait(float s) { float end = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < end) await Task.Yield(); }
    static T F<T>() where T : UnityEngine.Object => UnityEngine.Object.FindAnyObjectByType<T>(FindObjectsInactive.Include);
    static object Call(object o, string m, params object[] a) => o.GetType().GetMethod(m, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance).Invoke(o, a);
    static T Get<T>(object o, string f) => (T)o.GetType().GetField(f, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(o);

    // Tombol diganti sementara di memori (tidak disimpan). Hasilnya mengembalikan tombol semula. Isi: "Gameplay/Reload#0=<Keyboard>/leftShift".
    static Action Ubah(params string[] daftar)
    {
        var d = daftar.Select(x => { int g = x.IndexOf('#'), s = x.IndexOf('='); var a = UnityEngine.InputSystem.InputSystem.actions.FindAction(x.Substring(0, g)); int i = int.Parse(x.Substring(g + 1, s - g - 1)); return (a, i, baru: x.Substring(s + 1), lama: a.bindings[i].overridePath); }).ToArray();
        foreach (var x in d) UnityEngine.InputSystem.InputActionRebindingExtensions.ApplyBindingOverride(x.a, x.i, x.baru);
        return () =>
        {
            foreach (var x in d) if (x.lama == null) UnityEngine.InputSystem.InputActionRebindingExtensions.RemoveBindingOverride(x.a, x.i); else UnityEngine.InputSystem.InputActionRebindingExtensions.ApplyBindingOverride(x.a, x.i, x.lama);
            log.AppendLine("   tombol dikembalikan: " + string.Join(" ", d.Select(x => KeyNames.Of(x.a.bindings[x.i].effectivePath))));
        };
    }

    public static async Task<string> Run(string folder, string daftar)
    {
        if (!EditorApplication.isPlaying) return "Jalankan dari Play mode";
        dir = folder; log = new StringBuilder(); Directory.CreateDirectory(dir);
        var semua = new[] { "menu", "setelan1", "setelan2", "setelan3", "pilih", "pilih3", "hapus", "peringkat", "tutorial", "hud", "inventory", "jeda", "jeda2", "hasil", "tamat", "akhir" };
        var pilih = daftar == "semua" ? semua : daftar.Split(',');
        bool Mau(params string[] n) => n.Any(x => pilih.Contains(x));
        float t0 = Time.realtimeSinceStartup; tanpaFoto = pilih.Contains("tanpafoto"); mentah = pilih.Contains("mentah"); masalah = 0;

        if (Mau("menu", "setelan1", "setelan2", "setelan3"))
        {
            await Muat("MainMenu", 0.6f);
            if (Mau("menu")) await Foto("menu");
            if (Mau("setelan1", "setelan2", "setelan3"))
            {
                Get<GameObject>(F<MainMenu>(), "buttons").SetActive(false);
                var s = F<SettingsMenu>(); s.Open();
                for (int i = 0; i < 3; i++) { EventSystem.current.SetSelectedGameObject(Get<Button[]>(s, "tabButtons")[i].gameObject); await Wait(0.12f); if (Mau("setelan" + (i + 1))) await Foto("setelan" + (i + 1)); }
            }
        }
        if (Mau("pilih", "pilih1", "pilih3", "hapus"))
        {
            await Muat("LevelSelect", 0.6f);
            if (Mau("pilih1")) { EventSystem.current.SetSelectedGameObject(GameObject.Find("Kartu_1")); await Wait(0.2f); await Foto("pilih1"); }
            if (Mau("pilih")) await Foto("pilih");
            if (Mau("pilih3")) { EventSystem.current.SetSelectedGameObject(GameObject.Find("Kartu_3")); await Wait(0.2f); await Foto("pilih3"); }
            if (Mau("hapus")) { Call(F<ArenaSelectMenu>(), "AskNewGame"); await Wait(0.15f); await Foto("hapus"); }
        }
        if (Mau("pilihbaru", "peringkatbaru"))
        {
            string asli = LastResistance.Meta.PlayerSession.Username; LastResistance.Meta.PlayerSession.Username = "UjiTanpaProgres"; // hanya dibaca, tidak disimpan
            if (Mau("pilihbaru"))
            {
                await Muat("LevelSelect", 0.6f); await Foto("pilihbaru");
                EventSystem.current.SetSelectedGameObject(GameObject.Find("Kartu_2")); await Wait(0.2f); await Foto("pilihbaru2");
            }
            if (Mau("peringkatbaru")) { await Muat("Ranking", 0.6f); await Foto("peringkatbaru"); }
            LastResistance.Meta.PlayerSession.Username = asli;
        }
        if (Mau("peringkat", "peringkat4"))
        {
            await Muat("Ranking", 0.6f); if (Mau("peringkat")) await Foto("peringkat");
            if (Mau("peringkat4")) { EventSystem.current.SetSelectedGameObject(GameObject.Find("Tab_TOTAL")); await Wait(0.2f); await Foto("peringkat4"); }
        }
        if (Mau("tutorial", "tutorial2", "tutorial3", "tutorial4", "tutorial5", "hud", "hudkritis", "inventory", "inventoryisi", "jeda", "jeda2", "boss", "petunjuk", "penanda", "tombolubah", "tombolpanjang"))
        {
            await Level("Level1_RuinedCity");
            var tut = F<TutorialHint>();
            if (Mau("tutorial")) { await Wait(0.5f); await Foto("tutorial"); }
            for (int i = 2; i <= 5; i++)
                if (Mau("tutorial" + i))
                {
                    tut.enabled = false; Get<CanvasGroup>(tut, "group").alpha = 1f;
                    Call(tut, "Build", ((Array)typeof(TutorialHint).GetField("pages", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(tut)).GetValue(i - 1), i - 1);
                    await Wait(0.1f); await Foto("tutorial" + i);
                }
            Action panjang = null;
            if (Mau("tombolpanjang"))
            {
                panjang = Ubah("Gameplay/Interact#0=<Keyboard>/rightShift", "Gameplay/Reload#0=<Keyboard>/leftShift", "Gameplay/ThrowGrenade#0=<Mouse>/middleButton", "Gameplay/UseMedkit#0=<Keyboard>/rightCtrl",
                    "Gameplay/Jump#0=<Keyboard>/backspace", "Gameplay/Climb#1=<Keyboard>/pageDown", "Gameplay/Climb#2=<Keyboard>/pageUp", "Gameplay/Move#1=<Keyboard>/leftArrow", "Gameplay/Move#2=<Keyboard>/rightArrow", "Gameplay/Inventory#0=<Keyboard>/capsLock",
                    "Gameplay/SelectMelee#0=<Keyboard>/numpad1", "Gameplay/SelectRanged1#0=<Keyboard>/numpad2", "Gameplay/SelectRanged2#0=<Keyboard>/numpad3", "Gameplay/DropItem#0=<Keyboard>/delete", "Gameplay/Melee#0=<Keyboard>/leftCtrl");
                F<LastResistance.Weapons.PlayerWeapons>().ActiveRanged.ammoInMagazine = 0; tut.enabled = false; Get<CanvasGroup>(tut, "group").alpha = 1f; await Wait(0.6f);
                var hal = (Array)typeof(TutorialHint).GetField("pages", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(tut);
                for (int i = 0; i < 4; i++) { Call(tut, "Build", hal.GetValue(i), i); await Wait(0.1f); await Foto("panjang" + (i + 1)); }
            }
            if (tut != null) tut.gameObject.SetActive(false);
            if (panjang != null)
            {
                var inv = F<InventoryPanel>(); Call(inv, "SetOpen", true); await Wait(0.6f); await Foto("panjang5"); InventoryPanel.CloseIfOpen();
                F<PauseMenu>().Pause(); Get<Button>(F<PauseMenu>(), "settingsButton").onClick.Invoke(); await Wait(0.1f); EventSystem.current.SetSelectedGameObject(GameObject.Find("Tab_KONTROL")); await Wait(0.2f); await Foto("panjang6");
                F<SettingsMenu>().Close(); F<PauseMenu>().Resume(); panjang(); await Wait(0.6f);
            }
            if (Mau("hud")) { await Wait(0.1f); await Foto("hud"); }
            if (Mau("inventoryisi"))
            {
                var isi = F<LastResistance.Inventory.PlayerStorage>(); foreach (var it in isi.Catalog.items) isi.TryAdd(it, 3, out _);
                var inv = F<InventoryPanel>(); Call(inv, "SetOpen", true); inv.Select(Get<InventorySlotView[]>(inv, "storageSlots")[1]); await Wait(0.15f); await Foto("inventoryisi"); InventoryPanel.CloseIfOpen();
            }
            if (Mau("hudkritis"))
            {
                var hp = F<LastResistance.Health.PlayerHealth>(); typeof(LastResistance.Health.PlayerHealth).GetProperty("CurrentHP").SetValue(hp, 20);
                F<LastResistance.Weapons.PlayerWeapons>().ActiveRanged.ammoInMagazine = 0; await Wait(0.3f);
                while (!Get<Text>(F<HUD>(), "criticalText").enabled) await Task.Yield();
                await Foto("hudkritis");
            }
            if (Mau("penanda"))
            {
                var rex = F<LastResistance.Interaction.PlayerInteractor>().transform; var peti = UnityEngine.Object.FindObjectsByType<LastResistance.Level.ItemChest>().OrderBy(c => c.transform.position.x).First();
                rex.position = peti.transform.position + new Vector3(-0.4f, 0.2f, 0f); await Wait(0.9f); await Foto("penanda");
            }
            if (Mau("tombolubah"))
            {
                var balik = Ubah("Gameplay/Interact#0=<Keyboard>/f", "Gameplay/Reload#0=<Keyboard>/leftShift", "Gameplay/ThrowGrenade#0=<Keyboard>/x", "Gameplay/UseMedkit#0=<Keyboard>/v");
                var rex = F<LastResistance.Interaction.PlayerInteractor>().transform; var peti = UnityEngine.Object.FindObjectsByType<LastResistance.Level.ItemChest>().OrderBy(c => c.transform.position.x).First();
                rex.position = peti.transform.position + new Vector3(-0.4f, 0.2f, 0f); F<LastResistance.Weapons.PlayerWeapons>().ActiveRanged.ammoInMagazine = 0; await Wait(0.7f); await Foto("tombolubah");
                balik();
            }
            if (Mau("petunjuk")) { HintBanner.Show("Pintu terkunci. Cari KEYCARD GUDANG di lantai dua gedung perkantoran sebelah toko"); await Wait(0.5f); await Foto("petunjuk"); }
            if (Mau("boss"))
            {
                var bar = F<BossHealthBar>(); bar.enabled = false; Get<CanvasGroup>(bar, "group").alpha = 1f; Get<Text>(bar, "nameText").text = "SATPAM MUTAN";
                Get<Image>(bar, "fill").fillAmount = 0.62f; Get<Image>(bar, "trail").fillAmount = 0.7f; HintBanner.Show("+30 Peluru Rifle"); await Wait(0.5f); await Foto("boss");
            }
            if (Mau("inventory")) { var inv = F<InventoryPanel>(); Call(inv, "SetOpen", true); await Wait(0.15f); await Foto("inventory"); InventoryPanel.CloseIfOpen(); }
            var p = F<PauseMenu>();
            if (Mau("jeda", "jeda2")) p.Pause();
            if (Mau("jeda")) { await Wait(0.15f); await Foto("jeda"); }
            if (Mau("jeda2")) { Get<Button>(p, "mainMenuButton").onClick.Invoke(); await Wait(0.15f); await Foto("jeda2"); }
            if (Mau("tahan")) return "ditahan di jeda";
            if (p.IsPaused) p.Resume();
        }
        if (Mau("hasil"))
        {
            if (F<AreaResultPanel>() == null) await Level("Level1_RuinedCity");
            LastResistance.Meta.RunSession.FullRun = true;
            F<AreaResultPanel>().Show(LastResistance.Level.AreaContext.Current.Data, 135.51f, 135.51f, true, 1);
            await Wait(0.9f); await Foto("hasil"); Time.timeScale = 1f;
        }
        if (Mau("hasil3"))
        {
            await Level("Level3_ContaminatedZone"); LastResistance.Meta.RunSession.FullRun = false;
            F<AreaResultPanel>().Show(LastResistance.Level.AreaContext.Current.Data, 244.07f, 244.07f, false, 0); await Wait(0.9f); await Foto("hasil3"); Time.timeScale = 1f;
        }
        if (Mau("pembuka")) { await Muat("SplashScreen", 1.6f); await Foto("pembuka"); await Wait(6f); await Foto("pembuka2"); }
        if (Mau("cutscene")) { await Muat("Cutscene_Ending", 3.4f); await Foto("cutscene"); }
        if (Mau("kartujudul"))
        {
            await Muat("Cutscene_Ending", 1.5f); var cs = F<LastResistance.Core.CutscenePlayer>(); cs.StopAllCoroutines(); Get<Text>(cs, "caption").text = "";
            Get<Image>(cs, "fade").color = Color.black; Get<Image>(cs, "title").color = Color.white; await Wait(0.1f); await Foto("kartujudul");
        }
        if (Mau("tamat")) { await Level("Level1_RuinedCity"); Call(F<GameOverPanel>(), "Show"); await Wait(0.2f); await Foto("tamat"); }
        if (Mau("akhir"))
        {
            LastResistance.Meta.RunSession.StartNewRun(); LastResistance.Meta.RunSession.FullRun = true;
            LastResistance.Meta.RunSession.FinishArea("Ruined City", 135.51f); LastResistance.Meta.RunSession.FinishArea("Abandoned Factory", 201.2f); LastResistance.Meta.RunSession.FinishArea("Contaminated Zone", 244.07f);
            await Muat("Ending", 0.6f); await Foto("akhir");
        }
        if (Mau("akhir2"))
        {
            LastResistance.Meta.RunSession.StartNewRun(); LastResistance.Meta.RunSession.FullRun = false; LastResistance.Meta.RunSession.FinishArea("Contaminated Zone", 244.07f);
            await Muat("Ending", 0.6f); await Foto("akhir2");
        }
        LastResistance.Meta.RunSession.StartNewRun(); Time.timeScale = 1f;
        log.AppendLine($"selesai {Time.realtimeSinceStartup - t0:0.0}s, {masalah} masalah tata letak");
        return log.ToString();
    }

    static async Task Muat(string scene, float tunggu) { Time.timeScale = 1f; SceneManager.LoadScene(scene); await Task.Yield(); await Wait(tunggu); }

    static async Task Level(string scene)
    {
        Time.timeScale = 1f; SceneManager.LoadScene(scene); await Task.Yield(); await Wait(0.3f);
        float end = Time.realtimeSinceStartup + 9f;
        Time.timeScale = 8f; // animasi masuk area dipercepat, hanya untuk foto
        while (LastResistance.Core.LevelIntro.Active && Time.realtimeSinceStartup < end) await Task.Yield();
        Time.timeScale = 1f;
        await Wait(0.2f);
    }

    static bool tanpaFoto, mentah; static int masalah;

    // Kotak layar sebuah RectTransform dalam piksel kanvas (kiri, bawah, kanan, atas).
    static Vector4 Kotak(RectTransform rt, float s) { var c = new Vector3[4]; rt.GetWorldCorners(c); return new Vector4(c[0].x, c[0].y, c[2].x, c[2].y) / s; }
    static bool Bulat(float v, float s) => Mathf.Abs(v * s - Mathf.Round(v * s)) < 0.05f; // tepat di piksel layar
    static float Tampak(Transform t) { float a = 1f; foreach (var g in t.GetComponentsInParent<CanvasGroup>()) a *= g.alpha; return a; }

    static List<string> Tata()
    {
        var hasil = new List<string>(); var kotakTeks = new List<(Text t, Vector4 k, Transform wadah)>();
        foreach (var cv in UnityEngine.Object.FindObjectsByType<Canvas>().Where(c => c.isRootCanvas && c.isActiveAndEnabled && c.renderMode == RenderMode.ScreenSpaceOverlay))
        {
            float s = cv.scaleFactor;
            foreach (var g in cv.GetComponentsInChildren<Graphic>())
            {
                if (!g.isActiveAndEnabled || g.color.a < 0.05f || Tampak(g.transform) < 0.05f) continue;
                if (g is Image img && img.sprite != null)
                {
                    var k = Kotak(img.rectTransform, s);
                    if (!Bulat(k.x, s) || !Bulat(k.y, s) || !Bulat(k.z, s) || !Bulat(k.w, s)) hasil.Add($"gambar tidak di piksel: {Jalur(g.transform)} {k}");
                }
                else if (g is Text t && !string.IsNullOrWhiteSpace(t.text))
                {
                    if (t.GetComponent<PixelText>() == null) hasil.Add("tanpa PixelText: " + Jalur(t.transform));
                    // Mesh akhir persis seperti yang digambar: isi Text lalu semua pengubah (PixelText); bayangan dilewati.
                    var vh = new VertexHelper(); typeof(Text).GetMethod("OnPopulateMesh", BindingFlags.NonPublic | BindingFlags.Instance, null, new[] { typeof(VertexHelper) }, null).Invoke(t, new object[] { vh });
                    foreach (var m in t.GetComponents<PixelText>()) m.ModifyMesh(vh);
                    var min = new Vector2(1e9f, 1e9f); var max = -min; bool geser = false; var v = new UIVertex();
                    for (int i = 0; i < vh.currentVertCount; i++)
                    {
                        vh.PopulateUIVertex(ref v, i); Vector2 p = t.transform.TransformPoint(v.position) / s; min = Vector2.Min(min, p); max = Vector2.Max(max, p);
                        if (!Bulat(p.x, s) || !Bulat(p.y, s)) geser = true;
                    }
                    vh.Dispose(); if (max.x < min.x) continue;
                    if (geser) hasil.Add($"huruf tidak di piksel: {Jalur(t.transform)} \"{t.text}\" mulai {min.x:0.00},{min.y:0.00}");
                    // Wadah = leluhur terdekat yang bergambar (panel, tombol, baris); tulisan harus di dalamnya.
                    var w = t.transform.parent; while (w != null && w != cv.transform && !(w.TryGetComponent<Image>(out var wi) && wi.enabled && wi.color.a > 0.05f)) w = w.parent;
                    if (w != null)
                    {
                        var k = Kotak((RectTransform)w, s); float tepi = w == cv.transform ? 0f : 1f;
                        if (min.x < k.x + tepi - 0.1f || max.x > k.z - tepi + 0.1f || min.y < k.y - 0.1f || max.y > k.w + 0.1f) hasil.Add($"keluar kotak {w.name}: {Jalur(t.transform)} \"{t.text}\" x {min.x:0}..{max.x:0} dari {k.x:0}..{k.z:0}");
                    }
                    kotakTeks.Add((t, new Vector4(min.x, min.y, max.x, max.y), w));
                }
            }
            // Tombol: titik tengahnya harus mengenai tombol itu sendiri. Yang tertutup kotak tanya dihitung terpisah.
            var ev = EventSystem.current; int tertutup = 0; var nama = new List<string>();
            if (ev != null)
                foreach (var b in cv.GetComponentsInChildren<Button>())
                {
                    if (!b.isActiveAndEnabled || !b.interactable || Tampak(b.transform) < 0.05f) continue;
                    var k = Kotak((RectTransform)b.transform, s) * s; var kena = new List<RaycastResult>();
                    ev.RaycastAll(new PointerEventData(ev) { position = new Vector2((k.x + k.z) / 2f, (k.y + k.w) / 2f) }, kena);
                    if (kena.Count == 0 || ExecuteEvents.GetEventHandler<IPointerClickHandler>(kena[0].gameObject) != b.gameObject) { tertutup++; nama.Add(b.name + "<" + (kena.Count > 0 ? kena[0].gameObject.name : "-")); }
                }
            if (tertutup > 0) hasil.Add($"(info) {tertutup} tombol tertutup: {string.Join(", ", nama.Take(6))}");
        }
        for (int i = 0; i < kotakTeks.Count; i++) for (int j = i + 1; j < kotakTeks.Count; j++)
            {
                var a = kotakTeks[i]; var b = kotakTeks[j]; if (a.wadah != b.wadah) continue;
                if (a.k.x < b.k.z && b.k.x < a.k.z && a.k.y < b.k.w && b.k.y < a.k.w) hasil.Add($"bertumpuk: {Jalur(a.t.transform)} dan {Jalur(b.t.transform)}");
            }
        return hasil;
    }

    static string Jalur(Transform t) { var l = new List<string>(); while (t != null && l.Count < 4) { l.Insert(0, t.name); t = t.parent; } return string.Join("/", l); }

    static async Task Foto(string nama)
    {
        var cek = Tata(); masalah += cek.Count(c => !c.StartsWith("(info)"));
        foreach (var c in cek.Take(8)) log.AppendLine($"   ! {nama}: {c}");
        if (cek.Count > 8) log.AppendLine($"   ! {nama}: ... dan {cek.Count - 8} lagi");
        if (tanpaFoto) { log.AppendLine($"{nama}: diperiksa"); return; }
        string tmp = dir + "/_" + nama + ".png";
        if (File.Exists(tmp)) File.Delete(tmp);
        ScreenCapture.CaptureScreenshot(tmp);
        float end = Time.realtimeSinceStartup + 4f;
        while (!File.Exists(tmp) && Time.realtimeSinceStartup < end) await Task.Yield();
        await Task.Yield(); await Task.Yield();
        if (mentah) { File.Copy(tmp, dir + "/" + nama + ".png", true); File.Delete(tmp); log.AppendLine(nama + ": layar " + Screen.width + "x" + Screen.height); return; }
        var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); t.LoadImage(File.ReadAllBytes(tmp)); File.Delete(tmp);
        // Layar 1920 × 1080 = 3x kanvas: ambil piksel tengah tiap blok 3 × 3, lalu perbesar tepat 2x.
        const int W = 640, H = 360; float sx = t.width / (float)W, sy = t.height / (float)H;
        var src = t.GetPixels32(); var o = new Color32[W * 2 * H * 2];
        for (int y = 0; y < H * 2; y++) for (int x = 0; x < W * 2; x++)
            { var c = src[(int)((y / 2 + 0.5f) * sy) * t.width + (int)((x / 2 + 0.5f) * sx)]; c.a = 255; o[y * W * 2 + x] = c; }
        var r = new Texture2D(W * 2, H * 2, TextureFormat.RGBA32, false); r.SetPixels32(o);
        File.WriteAllBytes(dir + "/" + nama + ".png", r.EncodeToPNG());
        log.AppendLine($"{nama}: layar {t.width}x{t.height}, terpilih {(EventSystem.current != null && EventSystem.current.currentSelectedGameObject != null ? EventSystem.current.currentSelectedGameObject.name : "-")}");
        UnityEngine.Object.DestroyImmediate(t); UnityEngine.Object.DestroyImmediate(r);
    }
}
