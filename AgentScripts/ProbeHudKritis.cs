using System.Threading.Tasks;
using LastResistance.Health;
using LastResistance.Player;
using LastResistance.Weapons;
using UnityEngine;

// Play mode: buat kondisi HUD kritis untuk dilihat (HP rendah, magazine kosong, medkit dan granat ada), lalu jeda.
public static class ProbeHudKritis
{
    public static async Task<string> Run(int hpLeft, int medkits, int grenades, bool emptyMag)
    {
        UnityEditor.EditorApplication.isPaused = false;
        var h = Object.FindAnyObjectByType<PlayerHealth>();
        int before = h.CurrentHP;
        // Damage mentah dikali damageTakenMultiplier karakter; diulang sampai HP mendekati target.
        for (int i = 0; i < 20 && h.CurrentHP > hpLeft; i++)
        {
            float wait = Time.realtimeSinceStartup + h.InvulnerableRemaining + 0.05f;
            while (Time.realtimeSinceStartup < wait) await Task.Yield();
            h.TakeDamage(Mathf.Max(1, h.CurrentHP - hpLeft), h.transform.position + Vector3.right);
        }
        h.GetComponent<PlayerMedkit>().Add(medkits);
        h.GetComponent<PlayerGrenade>().Add(grenades);
        var w = h.GetComponent<PlayerWeapons>();
        if (emptyMag && w.ActiveRanged != null) { w.ActiveRanged.ammoInMagazine = 0; w.NotifyChanged(); }
        float e = Time.realtimeSinceStartup + 1.2f; while (Time.realtimeSinceStartup < e) await Task.Yield();
        UnityEditor.EditorApplication.isPaused = true;
        var r = w.ActiveRanged;
        return $"HP {before} → {h.CurrentHP}/{h.MaxHP}, slot {w.ActiveSlot}, magazine {(r != null ? r.ammoInMagazine : -1)}, cadangan {(r != null ? w.GetReserve(r.ammo) : -1)}";
    }
}
