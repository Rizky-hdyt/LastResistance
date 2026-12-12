using System.Threading.Tasks;
using LastResistance.Meta;
using LastResistance.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
// Play mode: pilih Kai lalu muat ulang scene uji (HUD: potret, nama, ruas HP 90), lalu jeda. Tidak mengubah aset.
public static class ProbeHudKai
{
    public static async Task<string> Run(string scene)
    {
        EditorApplication.isPaused = false;
        CharacterSelection.Selected = AssetDatabase.LoadAssetAtPath<CharacterData>("Assets/_Project/Data/Character_Kai.asset");
        SceneManager.LoadScene(scene);
        float t = Time.realtimeSinceStartup + 4f; while (Time.realtimeSinceStartup < t) await Task.Yield();
        EditorApplication.isPaused = true;
        var h = Object.FindAnyObjectByType<LastResistance.Health.PlayerHealth>();
        return $"karakter {CharacterSelection.Selected.characterName}, HP {h.CurrentHP}/{h.MaxHP}";
    }
}
