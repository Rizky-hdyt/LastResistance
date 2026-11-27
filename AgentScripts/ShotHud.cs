using System.Threading.Tasks;
using LastResistance.Health;
using LastResistance.Level;
using LastResistance.Lives;
using LastResistance.Player;
using UnityEngine;
// HUD dalam keadaan bermain: pistol dipegang, satu nyawa hilang, HP menipis; Rex di depan pintu gedung S3.
public static class ShotHud
{
    static async Task W(float s) { float e = Time.time + s; while (Time.time < e) await Task.Yield(); }
    public static async Task<string> Run(float x)
    {
        var m = Object.FindAnyObjectByType<PlayerMovement>();
        var chest = Object.FindAnyObjectByType<WeaponChest>();
        m.Teleport((Vector2)chest.transform.position + new Vector2(-1.5f, 0f)); await W(0.3f);
        chest.Interact(m.gameObject); await W(0.2f);
        LivesManager.Instance.SetCheckpoint(null);
        m.GetComponent<PlayerHealth>().TakeDamage(1000, Vector2.zero); await W(2.3f); // mati → respawn (nyawa 2)
        chest = Object.FindAnyObjectByType<WeaponChest>();
        m.Teleport((Vector2)chest.transform.position + new Vector2(-1.5f, 0f)); await W(0.3f);
        chest.Interact(m.gameObject); await W(0.2f);
        m.GetComponent<PlayerHealth>().TakeDamage(140, new Vector2(m.transform.position.x + 1f, 1f)); await W(1.2f);
        m.Teleport(new Vector2(x, 1.02f)); await W(1.2f);
        Debug.Break();
        return "ok";
    }
}
