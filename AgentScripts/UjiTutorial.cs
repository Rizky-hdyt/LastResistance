using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Level;
using LastResistance.Player;
using LastResistance.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Uji tutorial awal dan tombol Lanjut Area Selesai (14 Desember 2026). Mode "tutorial": halaman berganti, jeda untuk foto di
// halaman 2. Mode "lewati": Spasi menutup tutorial tanpa lompat, tutorial tidak muncul lagi saat scene dimuat ulang.
// Mode "hasil": tampilkan Area Selesai, jeda untuk foto. Mode "klik": klik tombol Lanjut lewat EventSystem.
// Pengaturan fokus Input System diubah sementara agar keyboard tiruan masuk walau Editor tidak aktif, lalu dikembalikan.
public static class UjiTutorial
{
    static async Task Wait(float s) { float end = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < end) await Task.Yield(); }

    public static async Task<string> Run(string mode)
    {
        var log = new StringBuilder();
        EditorApplication.isPaused = false;
        LastResistance.Meta.PlayerSession.Username = null;
        var settings = InputSystem.settings;
        var bg = settings.backgroundBehavior; var ed = settings.editorInputBehaviorInPlayMode;
        settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        try
        {
            var kb = InputSystem.GetDevice<Keyboard>();
            if (mode == "tutorial")
            {
                SceneManager.LoadScene("Level1_RuinedCity"); await Wait(0.3f);
                var tut = Object.FindAnyObjectByType<TutorialHint>();
                var group = tut.GetComponent<CanvasGroup>();
                string last = "";
                float end = Time.realtimeSinceStartup + 22f;
                while (Time.realtimeSinceStartup < end)
                {
                    string title = tut.transform.Find("Judul").GetComponent<Text>().text;
                    var row = tut.transform.Find("Baris");
                    string items = row.gameObject.activeSelf
                        ? string.Join(" ", row.GetComponentsInChildren<Text>().Select(t => t.transform.parent == row ? t.text : "[" + t.text + "]"))
                        : tut.transform.Find("Catatan").GetComponent<Text>().text;
                    string now = group.alpha > 0.5f ? $"{title}: {items}" : "(tersembunyi)";
                    if (now != last) { log.AppendLine($"  t {Time.timeSinceLevelLoad:0.0}s alpha {group.alpha:0.0} {now}"); last = now; }
                    if (title.StartsWith("TUTORIAL 2/") && group.alpha > 0.9f && mode == "tutorial" && !log.ToString().Contains("(foto)"))
                    {
                        EditorApplication.isPaused = true; log.AppendLine("  (foto) jeda di halaman 2");
                        return log.ToString();
                    }
                    await Task.Yield();
                }
            }
            else if (mode == "lewati")
            {
                var p = Object.FindAnyObjectByType<PlayerMovement>();
                var tut = Object.FindAnyObjectByType<TutorialHint>();
                var group = tut.GetComponent<CanvasGroup>();
                float y0 = p.transform.position.y;
                log.AppendLine($"Sebelum Spasi: tutorial alpha {group.alpha:0.0}, grounded {p.IsGrounded}, y {y0:0.00}");
                InputSystem.QueueStateEvent(kb, new KeyboardState(Key.Space)); await Wait(0.1f);
                InputSystem.QueueStateEvent(kb, new KeyboardState()); await Wait(0.05f);
                float maxY = p.transform.position.y; float end = Time.realtimeSinceStartup + 0.6f;
                while (Time.realtimeSinceStartup < end) { maxY = Mathf.Max(maxY, p.transform.position.y); await Task.Yield(); }
                log.AppendLine($"Sesudah Spasi: tutorial alpha {group.alpha:0.0}, naik {maxY - y0:0.00} unit (melompat: {maxY - y0 > 0.3f}), lompat masih ditahan: {TutorialHint.ConsumesJump}");
                InputSystem.QueueStateEvent(kb, new KeyboardState(Key.Space)); await Wait(0.1f);
                InputSystem.QueueStateEvent(kb, new KeyboardState()); await Wait(0.05f);
                y0 = p.transform.position.y; maxY = y0; end = Time.realtimeSinceStartup + 0.6f;
                while (Time.realtimeSinceStartup < end) { maxY = Mathf.Max(maxY, p.transform.position.y); await Task.Yield(); }
                log.AppendLine($"Spasi berikutnya: naik {maxY - y0:0.00} unit (lompat normal: {maxY - y0 > 0.3f})");
                SceneManager.LoadScene("Level1_RuinedCity"); await Wait(1.5f);
                var tut2 = Object.FindAnyObjectByType<TutorialHint>(FindObjectsInactive.Include);
                log.AppendLine($"Scene dimuat ulang (seperti ulang setelah Game Over): tutorial aktif {tut2.gameObject.activeInHierarchy}");
            }
            else if (mode == "hasil")
            {
                var result = Object.FindAnyObjectByType<AreaResultPanel>(FindObjectsInactive.Include);
                var area = AssetDatabase.LoadAssetAtPath<AreaData>("Assets/_Project/Data/Area_RuinedCity.asset");
                result.Show(area, 95.5f, 95.5f, false, 0); await Wait(0.3f);
                var btn = result.GetComponentsInChildren<Button>(true).First(b => b.name == "Lanjut");
                log.AppendLine($"Tombol Lanjut: isi [{string.Join(", ", btn.GetComponentsInChildren<Text>(true).Select(t => t.text))}], tutup tombol {btn.transform.Cast<Transform>().Count(c => c.name.StartsWith("Tombol_"))}");
                EditorApplication.isPaused = true;
            }
            else if (mode == "klik")
            {
                var result = Object.FindAnyObjectByType<AreaResultPanel>(FindObjectsInactive.Include);
                var btn = result.GetComponentsInChildren<Button>(true).First(b => b.name == "Lanjut");
                var rt = (RectTransform)btn.transform;
                Vector2 center = RectTransformUtility.WorldToScreenPoint(null, rt.TransformPoint(rt.rect.center));
                var ev = new PointerEventData(EventSystem.current) { position = center, button = PointerEventData.InputButton.Left };
                var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(ev, hits);
                log.AppendLine($"Raycast di tengah tombol: {string.Join(", ", hits.Take(3).Select(h => h.gameObject.name))}");
                var target = ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject);
                log.AppendLine($"Penerima klik: {target?.name}");
                ExecuteEvents.Execute(target, ev, ExecuteEvents.pointerClickHandler);
                await Wait(1.5f);
                log.AppendLine($"Sesudah klik: scene {SceneManager.GetActiveScene().name}, timeScale {Time.timeScale}");
            }
        }
        finally
        {
            settings.backgroundBehavior = bg; settings.editorInputBehaviorInPlayMode = ed;
        }
        return log.ToString();
    }
}
