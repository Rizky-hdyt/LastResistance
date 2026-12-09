using System.IO;
using System.Linq;
using LastResistance.Weapons;
using UnityEditor;
using UnityEngine;

// Pose tembak Kai diganti ke sheet Raider_2/Shot_2 (rifle di bahu), permintaan tim 9 Desember 2026.
// Frame 2–3 (dengan kilatan) diulang selama rifle ditembak, sama seperti sebelumnya; ujung laras dihitung ulang dari Shot_2.
public static class FixKaiShot
{
    const string Root = "Assets/_Project";

    static Vector2 Muzzle(Sprite s)
    {
        var tex = new Texture2D(2, 2); tex.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(s)));
        int x0 = (int)s.rect.x, w = (int)s.rect.width, h = (int)s.rect.height, bx = -1, by = 0;
        for (int x = w - 1; x >= 0 && bx < 0; x--)
            for (int y = 0; y < h; y++) if (tex.GetPixel(x0 + x, y).a > 0.5f) { bx = x; by = y; break; }
        Object.DestroyImmediate(tex);
        return new Vector2((bx + 1 - s.pivot.x) / 32f, (by + 0.5f - s.pivot.y) / 32f);
    }

    public static string Run()
    {
        var sprites = AssetDatabase.LoadAllAssetsAtPath(Root + "/Art/Characters/Raider/Raider_2/Shot_2.png").OfType<Sprite>().OrderBy(s => s.name).ToArray();
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(Root + "/Animations/Kai/Kai_Shot.anim");
        var binding = AnimationUtility.GetObjectReferenceCurveBindings(clip)[0];
        var old = AnimationUtility.GetObjectReferenceCurve(clip, binding);
        int[] frames = { 2, 3 };
        var keys = new ObjectReferenceKeyframe[frames.Length + 1];
        for (int i = 0; i < frames.Length; i++) keys[i] = new ObjectReferenceKeyframe { time = i / clip.frameRate, value = sprites[frames[i]] };
        keys[frames.Length] = new ObjectReferenceKeyframe { time = old.Last().time, value = sprites[frames.Last()] };
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
        EditorUtility.SetDirty(clip);

        var muzzle = Muzzle(sprites[0]);
        foreach (var r in new[] { "Common", "Uncommon", "Rare" })
        {
            var w = AssetDatabase.LoadAssetAtPath<RangedWeaponData>($"{Root}/Data/Weapon_Rifle_{r}.asset");
            if (w.aimMuzzles == null || w.aimMuzzles.Length < 5) w.aimMuzzles = new Vector2[5];
            w.aimMuzzles[2] = muzzle; EditorUtility.SetDirty(w);
        }
        AssetDatabase.SaveAssets();
        return $"Kai_Shot: {string.Join(" ", keys.Select(k => k.time.ToString("0.00") + ":" + k.value.name))}; ujung laras ({muzzle.x:0.###}, {muzzle.y:0.###}) tile dari kaki";
    }
}
