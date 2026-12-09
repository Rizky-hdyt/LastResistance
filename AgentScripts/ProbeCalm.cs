using LastResistance.Enemies;
using LastResistance.Level;
using UnityEngine;
// Hanya untuk uji jalur di Play mode: matikan musuh dan rintangan berbahaya (scene tidak disimpan).
public static class ProbeCalm
{
    public static string Run()
    {
        int n = 0;
        foreach (var z in Object.FindObjectsByType<Zombie>(FindObjectsSortMode.None)) { z.gameObject.SetActive(false); n++; }
        foreach (var s in Object.FindObjectsByType<Soldier>(FindObjectsSortMode.None)) { s.gameObject.SetActive(false); n++; }
        foreach (var t in Object.FindObjectsByType<Turret>(FindObjectsSortMode.None)) { t.gameObject.SetActive(false); n++; }
        foreach (var h in Object.FindObjectsByType<ElectricHazard>(FindObjectsSortMode.None)) { h.gameObject.SetActive(false); n++; }
        foreach (var h in Object.FindObjectsByType<GasHazard>(FindObjectsSortMode.None)) { h.gameObject.SetActive(false); n++; }
        foreach (var h in Object.FindObjectsByType<FallingDebris>(FindObjectsSortMode.None)) { h.gameObject.SetActive(false); n++; }
        return $"{n} objek dimatikan sementara";
    }
}
