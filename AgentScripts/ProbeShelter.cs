using System.Linq;
using System.Threading.Tasks;
using LastResistance.Combat;
using LastResistance.Enemies;
using LastResistance.Level;
using LastResistance.Lives;
using LastResistance.Player;
using LastResistance.Weapons;
using UnityEngine;
public static class ProbeShelter
{
    public static async Task<string> Run(string step)
    {
        var player = Object.FindAnyObjectByType<PlayerMovement>();
        var w = player.GetComponent<PlayerWeapons>();
        var doors = Object.FindObjectsByType<SecretMissionDoor>();
        SecretMissionDoor D(string n) => doors.First(d => d.name == n);
        var cam = Object.FindAnyObjectByType<LastResistance.Core.CameraFollow>();
        if (step == "enter")
        {
            player.Teleport(new Vector2(149.5f, 1.1f));
            await Task.Delay(300);
            D("PintuGorong_S4").Interact(player.gameObject);
            await Task.Delay(700);
            return $"pemain {player.transform.position}, kamera {Camera.main.transform.position}, batas {cam.BoundsMin}-{cam.BoundsMax}, CP {LivesManager.Instance.CurrentCheckpoint?.name}, found {SecretMission.FoundThisArea}";
        }
        if (step == "middle") { player.Teleport(new Vector2(426f, 1.1f)); await Task.Delay(900); return $"pemain {player.transform.position}, zombie: {string.Join(", ", Object.FindObjectsByType<Zombie>().Where(z => z.transform.position.x > 400).Select(z => z.CurrentState.ToString()))}"; }
        if (step == "chest")
        {
            foreach (var z in Object.FindObjectsByType<Zombie>().Where(z => z.transform.position.x > 400)) z.TakeHit(999, z.transform.position, HitKind.Melee);
            player.Teleport(new Vector2(445.5f, 7.1f));
            await Task.Delay(500);
            var chest = Object.FindObjectsByType<ItemChest>().First(c => c.name == "PetiSecret_ShelterB12");
            chest.Interact(player.gameObject);
            var s2 = w.GetRanged(1);
            return $"slot2 {(s2 == null ? "kosong" : $"{s2.special.displayName} mag {s2.ammoInMagazine}")}, cadangan Kejut {w.GetReserve(AmmoType.Kejut)}, banner '{LastResistance.UI.HintBanner.CurrentText}'";
        }
        if (step == "exit")
        {
            D("PintuKeluar_SM_Peti").Interact(player.gameObject);
            await Task.Delay(500);
            return $"pemain {player.transform.position}, batas kamera {cam.BoundsMin}-{cam.BoundsMax}, CP respawn {LivesManager.Instance.CurrentCheckpoint?.name}";
        }
        if (step == "die")
        {
            // Mati sebelum CP3: amunisi khusus harus hilang (GDD A.8).
            LivesManager.Instance.LoseLife();
            await Task.Delay(1200);
            var s2 = w.GetRanged(1);
            return $"setelah mati: pemain {player.transform.position}, slot2 {(s2 == null ? "kosong" : "isi")}, cadangan Kejut {w.GetReserve(AmmoType.Kejut)}, nyawa {LivesManager.Instance.Lives}";
        }
        return "?";
    }
}
