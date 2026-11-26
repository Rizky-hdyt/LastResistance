using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LastResistance.Combat;
using LastResistance.Core;
using LastResistance.Enemies;
using LastResistance.Health;
using LastResistance.Level;
using LastResistance.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Uji audio (BGM dan efek suara berbunyi), batas view kamera (GDD 2 revisi), dan animasi Rex desain B.
public static class TestAudioFraming
{
    static async Task W(float s) { float e = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < e) await Task.Yield(); }

    static int Voices(GameAudio ga) => ga.GetComponents<AudioSource>().Skip(1).Count(s => s.isPlaying);

    public static async Task<string> Run()
    {
        var sb = new StringBuilder();
        var ga = Object.FindAnyObjectByType<GameAudio>();
        var music = ga.GetComponents<AudioSource>()[0];
        sb.AppendLine($"BGM: {(music.clip != null ? music.clip.name : "-")} berbunyi={music.isPlaying} loop={music.loop}");

        var move = Object.FindAnyObjectByType<PlayerMovement>();
        var hp = move.GetComponent<PlayerHealth>();
        var cam = Camera.main;
        var anim = move.transform.Find("Visual").GetComponent<Animator>();
        var sr = move.transform.Find("Visual").GetComponent<SpriteRenderer>();

        move.Teleport(new Vector2(20f, 1.02f)); await W(0.4f);
        float viewBottom = cam.transform.position.y - cam.orthographicSize;
        sb.AppendLine($"Kamera saat Rex berdiri: tengah y={cam.transform.position.y:0.000}, tepi bawah y={viewBottom:0.000} (harap -1, satu tile tanah terlihat), controller={(anim.runtimeAnimatorController != null ? anim.runtimeAnimatorController.name : "KOSONG")}, sprite {sr.sprite.name}");

        var s = InputSystem.settings;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        var kb = InputSystem.AddDevice<Keyboard>("AgentAudioKb");
        try
        {
            InputSystem.QueueStateEvent(kb, new KeyboardState(Key.Space));
            float maxCamY = cam.transform.position.y, minCamY = maxCamY; string airSprite = "";
            float end = Time.realtimeSinceStartup + 0.35f; int jumpVoices = 0;
            while (Time.realtimeSinceStartup < end) { maxCamY = Mathf.Max(maxCamY, cam.transform.position.y); minCamY = Mathf.Min(minCamY, cam.transform.position.y); jumpVoices = Mathf.Max(jumpVoices, Voices(ga)); airSprite = sr.sprite.name; await Task.Yield(); }
            InputSystem.QueueStateEvent(kb, new KeyboardState());
            await W(0.6f);
            sb.AppendLine($"Lompat: kamera y {minCamY:0.000}..{maxCamY:0.000} (harap tetap), sprite di udara {airSprite}, suara aktif {jumpVoices}");

            InputSystem.QueueStateEvent(kb, new KeyboardState(Key.D)); await W(0.3f);
            string runSprite = sr.sprite.name;
            InputSystem.QueueStateEvent(kb, new KeyboardState()); await W(0.2f);
            sb.AppendLine($"Lari: sprite {runSprite}");
        }
        finally
        {
            InputSystem.RemoveDevice(kb);
            s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.PointersAndKeyboardsRespectGameViewFocus;
            s.backgroundBehavior = InputSettings.BackgroundBehavior.ResetAndDisableNonBackgroundDevices;
        }

        await W(0.8f);
        Object.FindAnyObjectByType<WeaponChest>().Interact(move.gameObject);
        await W(0.02f); int chestVoices = Voices(ga);
        await W(0.8f);
        hp.TakeDamage(11, (Vector2)move.transform.position + Vector2.right);
        await W(0.02f); int hitVoices = Voices(ga);
        await W(0.8f);
        var m = Object.FindObjectsByType<Mutant>(FindObjectsInactive.Exclude).OrderBy(x => x.transform.position.x).First();
        m.TakeHit(12, m.transform.position, HitKind.Ranged);
        await W(0.02f); int mutantVoices = Voices(ga);
        sb.AppendLine($"Suara aktif sesaat setelah: buka peti {chestVoices} (peti + ambil senjata), Rex kena {hitVoices}, Mutant kena {mutantVoices} (kena + geraman bereaksi)");
        return sb.ToString();
    }
}
