using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Meta;
using LastResistance.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Uji menu: Main Menu → Start Game → Level, Esc pause/lanjut, Settings dari pause, konfirmasi Main Menu, ubah tombol, volume.
public static class TestMenus
{
    static async Task W(float s) { float e = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < e) await Task.Yield(); }

    static async Task Press(Keyboard kb, Key k)
    {
        InputSystem.QueueStateEvent(kb, new KeyboardState(k)); await W(0.06f);
        InputSystem.QueueStateEvent(kb, new KeyboardState()); await W(0.12f);
    }

    static string State(PauseMenu pm)
    {
        var gameplay = InputSystem.actions.FindActionMap("Gameplay");
        var settings = Object.FindAnyObjectByType<SettingsMenu>();
        var confirm = GameObject.Find("UI/Pause/Panel/Konfirmasi");
        return $"pause={pm.IsPaused}, timeScale={Time.timeScale}, inputGameplay={(gameplay.enabled ? "aktif" : "mati")}, settings={(settings.IsOpen ? "buka" : "tutup")}, konfirmasi={(confirm != null && confirm.activeInHierarchy ? "tampil" : "-")}";
    }

    public static async Task<string> Step(string step)
    {
        var sb = new StringBuilder();
        var s = InputSystem.settings;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        var kb = InputSystem.AddDevice<Keyboard>("AgentMenuKb");
        try
        {
            if (step == "start")
            {
                sb.AppendLine("Scene: " + SceneManager.GetActiveScene().name + ", musik: " + GameObject.Find("GameAudio").GetComponent<AudioSource>()?.clip?.name);
                var rank = GameObject.Find("UI/Area/Tombol/Ranking").GetComponent<Button>();
                sb.AppendLine("Ranking bisa diklik: " + rank.interactable);
                GameObject.Find("UI/Area/Tombol/StartGame").GetComponent<Button>().onClick.Invoke();
                await W(1.5f);
                sb.AppendLine("Setelah Start Game: " + SceneManager.GetActiveScene().name);
            }
            else if (step == "pause")
            {
                var pm = Object.FindAnyObjectByType<PauseMenu>();
                sb.AppendLine("Awal: " + State(pm));
                var timer = Object.FindAnyObjectByType<AreaTimer>();
                await Press(kb, Key.Escape);
                float t0 = timer.Elapsed; await W(0.5f);
                sb.AppendLine($"Esc: {State(pm)}, timer berhenti: {Mathf.Approximately(t0, timer.Elapsed)}");
            }
            else if (step == "settings")
            {
                var pm = Object.FindAnyObjectByType<PauseMenu>();
                GameObject.Find("UI/Pause/Panel/Kotak/Tombol/Settings").GetComponent<Button>().onClick.Invoke();
                await W(0.2f);
                sb.AppendLine("Klik Settings: " + State(pm));
            }
            else if (step == "settings_close")
            {
                var pm = Object.FindAnyObjectByType<PauseMenu>();
                await Press(kb, Key.Escape);
                sb.AppendLine("Esc di Settings: " + State(pm) + ", tombol pause tampil: " + (GameObject.Find("UI/Pause/Panel/Kotak/Tombol") != null));
            }
            else if (step == "confirm")
            {
                var pm = Object.FindAnyObjectByType<PauseMenu>();
                GameObject.Find("UI/Pause/Panel/Kotak/Tombol/MainMenu").GetComponent<Button>().onClick.Invoke();
                await W(0.2f);
                sb.AppendLine("Klik Main Menu: " + State(pm));
            }
            else if (step == "resume")
            {
                var pm = Object.FindAnyObjectByType<PauseMenu>();
                await Press(kb, Key.Escape);
                sb.AppendLine("Esc (tutup konfirmasi): " + State(pm));
                await Press(kb, Key.Escape);
                sb.AppendLine("Esc (lanjut): " + State(pm));
            }
            else if (step == "rebind")
            {
                var jump = InputSystem.actions.FindAction("Gameplay/Jump");
                var row = GameObject.Find("UI/SettingsPanel/Content/Panel/B_Lompat");
                var text = row.GetComponentInChildren<Text>();
                sb.AppendLine("Lompat awal: " + jump.bindings[0].effectivePath + " '" + text.text + "'");
                row.GetComponent<Button>().onClick.Invoke();
                await W(0.1f);
                sb.AppendLine("Menunggu: '" + text.text + "'");
                await Press(kb, Key.K); await W(0.3f);
                sb.AppendLine("Setelah tekan K: " + jump.bindings[0].effectivePath + " '" + text.text + "', tersimpan: " + PlayerPrefs.GetString("lr.bindings", "").Contains("<Keyboard>/k"));
                row.GetComponent<Button>().onClick.Invoke();
                await W(0.1f);
                await Press(kb, Key.Escape); await W(0.2f);
                var settings = Object.FindAnyObjectByType<SettingsMenu>();
                sb.AppendLine("Ubah lagi lalu Esc (batal): " + jump.bindings[0].effectivePath + " '" + text.text + "', Settings masih buka: " + settings.IsOpen);
                var music = GameObject.Find("UI/SettingsPanel/Content/Panel/MusikSlider").GetComponent<Slider>();
                music.value = 0.3f;
                var src = GameObject.Find("GameAudio").GetComponents<AudioSource>();
                sb.AppendLine($"Slider musik 30%: GameSettings {GameSettings.MusicVolume:0.00}, volume AudioSource {string.Join(" ", src.Select(a => a.volume.ToString("0.00")))}");
                GameObject.Find("UI/SettingsPanel/Content/Panel/Default").GetComponent<Button>().onClick.Invoke();
                await W(0.1f);
                sb.AppendLine($"Default: lompat {jump.bindings[0].effectivePath} '{text.text}', musik {GameSettings.MusicVolume:0.00} slider {music.value:0.00}");
            }
        }
        finally
        {
            foreach (var d in InputSystem.devices.ToArray()) if (d.name.StartsWith("Agent")) InputSystem.RemoveDevice(d);
            s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.PointersAndKeyboardsRespectGameViewFocus;
            s.backgroundBehavior = InputSettings.BackgroundBehavior.ResetAndDisableNonBackgroundDevices;
        }
        return sb.ToString();
    }
}
