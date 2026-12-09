using UnityEditor;
using LastResistance.Player;
public static class ProbeRefs
{
    public static string Run()
    {
        var k = AssetDatabase.LoadAssetAtPath<CharacterData>("Assets/_Project/Data/Character_Kai.asset");
        return $"kai melee {k.melee} senjata {k.weaponLevels[0]} | type asm {typeof(CharacterData).Assembly.FullName} loc {typeof(CharacterData).Assembly.Location}";
    }
}
