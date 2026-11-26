using System.Text;
using LastResistance.Combat;
using LastResistance.Player;
using LastResistance.Weapons;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public static class VerifyM1
{
    public static string Run()
    {
        var sb = new StringBuilder();
        sb.AppendLine("isPlaying: " + Application.isPlaying + " | scene: " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        var cam = Camera.main;
        var ppc = cam.GetComponent<PixelPerfectCamera>();
        sb.AppendLine($"Camera ortho size: {cam.orthographicSize} (harapan 360/2/32 = 5,625) | pixelRatio PPC: {ppc.pixelRatio} | screen {Screen.width}x{Screen.height}");
        sb.AppendLine($"Area terlihat: {cam.orthographicSize * 2f * cam.aspect:0.##} x {cam.orthographicSize * 2f:0.##} tile");

        var p = AssetDatabase.LoadAssetAtPath<PlayerData>("Assets/_Project/Data/PlayerData.asset");
        var r = AssetDatabase.LoadAssetAtPath<CharacterData>("Assets/_Project/Data/Character_Rex.asset");
        var m = AssetDatabase.LoadAssetAtPath<MeleeData>("Assets/_Project/Data/Melee_Machete.asset");
        var w = AssetDatabase.LoadAssetAtPath<RangedWeaponData>("Assets/_Project/Data/Weapon_Pistol_Common.asset");
        sb.AppendLine($"PlayerData: speed {p.moveSpeed}, medkit {p.medkitMoveSpeed}, coyote {p.coyoteTime}, buffer {p.jumpBufferTime}, jump {p.maxJumpHeight}, gap {p.maxJumpGap}, kebal {p.invulnerabilityAfterHit}, dorong {p.knockbackDistance}, nyawa {p.livesPerArea}, interaksi {p.interactRange}");
        sb.AppendLine($"Rex: HP {r.maxHP}, melee x{r.meleeDamageMultiplier}, diterima x{r.damageTakenMultiplier} -> melee machete {Mathf.RoundToInt(m.damage * r.meleeDamageMultiplier)} (harapan 16)");
        sb.AppendLine($"Machete: {m.damage} dmg, {m.range} tile, jeda {m.cooldown}");
        sb.AppendLine($"Pistol: {w.damagePerProjectile} dmg, jeda {w.fireInterval}, mag {w.magazineSize}, reload {w.reloadTime}, jangkauan {w.range}, peluru {w.projectileSpeed}");

        var actions = InputSystem.actions;
        sb.Append("Input project-wide: " + actions.name + " |");
        foreach (var a in actions.FindActionMap("Gameplay").actions)
        {
            sb.Append(" " + a.name + "=");
            for (int i = 0; i < a.bindings.Count; i++) if (!a.bindings[i].isComposite) sb.Append(a.bindings[i].path.Replace("<Keyboard>/", "").Replace("<Mouse>/", "mouse:") + ";");
        }
        return sb.ToString();
    }
}
