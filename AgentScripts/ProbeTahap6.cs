using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using LastResistance.Meta;
using LastResistance.Weapons;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Uji alur Tahap 6 di Play mode dengan username uji "Uji6". Langkah "cleanup" menghapus hanya entri uji itu.
public static class ProbeTahap6
{
    static Button B(string name) => GameObject.Find(name).GetComponent<Button>();

    public static async Task<string> Run(string step)
    {
        switch (step)
        {
            case "username":
                SceneManager.LoadScene("UsernameInput"); await Task.Delay(800);
                var f = Object.FindAnyObjectByType<InputField>();
                bool emptyBlocked = !B("Lanjut").interactable;
                string msg = GameObject.Find("Pesan").GetComponent<Text>().text;
                f.text = "Uji6"; await Task.Delay(100);
                B("Lanjut").onClick.Invoke(); await Task.Delay(800);
                return $"kosong ditolak {emptyBlocked} ('{msg}'), username {PlayerSession.Username}, scene {SceneManager.GetActiveScene().name}";
            case "pick_rex":
                B("Kartu_Rex").onClick.Invoke(); B("Mulai").onClick.Invoke(); await Task.Delay(800);
                return $"scene {SceneManager.GetActiveScene().name}, FullRun {RunSession.FullRun}";
            case "level":
                SceneManager.LoadScene("Level1_RuinedCity"); await Task.Delay(6000);
                var w = Object.FindAnyObjectByType<PlayerWeapons>();
                w.TryUpgrade();
                return $"level dimuat, senjata {w.GetRanged(0).data.rarity}, FullRun {RunSession.FullRun}";
            case "save":
                return File.ReadAllText(SaveSystem.FilePath).Replace("\n", " ").Replace("  ", "");
            case "pick_rex_again":
                SceneManager.LoadScene("CharacterSelect"); await Task.Delay(800);
                B("Kartu_Rex").onClick.Invoke(); B("Mulai").onClick.Invoke(); await Task.Delay(800);
                return $"scene {SceneManager.GetActiveScene().name}";
            case "arena_status":
                return string.Join(" | ", Enumerable.Range(1, 4).Select(i => { var c = GameObject.Find($"Arena_{i}").transform; return $"{c.Find("Nama").GetComponent<Text>().text}: {c.Find("Status").GetComponent<Text>().text} ({c.GetComponent<Button>().interactable})"; }));
            case "play_arena1":
                B("Arena_1").onClick.Invoke(); await Task.Delay(6000);
                var w2 = Object.FindAnyObjectByType<PlayerWeapons>();
                return $"scene {SceneManager.GetActiveScene().name}, FullRun {RunSession.FullRun}, senjata {w2.GetRanged(0).data.rarity}";
            case "ranking":
                SceneManager.LoadScene("Ranking"); await Task.Delay(800);
                return $"#1 {GameObject.Find("Username_1").GetComponent<Text>().text} {GameObject.Find("Karakter_1").GetComponent<Text>().text} {GameObject.Find("Waktu_1").GetComponent<Text>().text}";
            case "cleanup":
                var t = typeof(SaveSystem);
                var d = (SaveFile)t.GetProperty("Data", BindingFlags.NonPublic | BindingFlags.Static).GetValue(null);
                int p = d.profiles.RemoveAll(x => x.username == "Uji6"), tm = d.times.RemoveAll(x => x.username == "Uji6");
                t.GetMethod("Write", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, null);
                return $"entri uji dihapus: profil {p}, waktu {tm}, sisa profil {d.profiles.Count}, sisa waktu {d.times.Count}";
        }
        return "?";
    }
}
