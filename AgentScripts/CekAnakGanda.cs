using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Cek daftar anak Transform (m_Children) di scene level: entri ganda, entri kosong, atau tidak cocok dengan parent anaknya.
// args[0] = "perbaiki" untuk membuang entri ganda/kosong lalu menyimpan scene.
public static class CekAnakGanda
{
    public static string Run(string[] args)
    {
        bool fix = args != null && args.Length > 0 && args[0] == "perbaiki";
        var sb = new StringBuilder();
        foreach (var name in new[] { "Level1_RuinedCity", "Level2_Factory", "Level3_ContaminatedZone", "Final_CoreFacility" })
        {
            var scene = EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{name}.unity", OpenSceneMode.Single);
            int bad = 0;
            foreach (var t in Resources.FindObjectsOfTypeAll<Transform>().Where(t => t.gameObject.scene == scene))
            {
                var so = new SerializedObject(t);
                var ch = so.FindProperty("m_Children");
                var seen = new HashSet<Object>();
                var remove = new List<int>();
                for (int i = 0; i < ch.arraySize; i++)
                {
                    var o = ch.GetArrayElementAtIndex(i).objectReferenceValue as Transform;
                    if (o == null || !seen.Add(o) || o.parent != t) remove.Add(i);
                }
                if (remove.Count == 0 && ch.arraySize == t.childCount) continue;
                bad++;
                sb.AppendLine($"  {name}: {t.name} m_Children {ch.arraySize}, childCount {t.childCount}, entri salah {remove.Count}");
                if (fix && remove.Count > 0)
                {
                    for (int i = remove.Count - 1; i >= 0; i--) ch.DeleteArrayElementAtIndex(remove[i]);
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
            }
            if (fix && bad > 0) { EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); }
            sb.AppendLine($"{name}: {bad} transform bermasalah");
        }
        return sb.ToString();
    }
}
