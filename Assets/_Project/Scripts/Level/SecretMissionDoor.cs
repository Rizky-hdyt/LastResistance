using LastResistance.Interaction;
using LastResistance.Player;
using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Pintu Secret Mission (GDD 2 Transisi ke Secret Mission, 4.1 Interaksi): pintu tersembunyi di area utama untuk masuk,
    /// dan pintu di dalam Secret Mission untuk kembali ke area utama. Dipakai dengan E.
    /// </summary>
    public class SecretMissionDoor : Interactable
    {
        [SerializeField] SecretMission mission;
        [Tooltip("True: pintu masuk di area utama. False: pintu keluar di dalam Secret Mission")]
        [SerializeField] bool entrance = true;

        public override void Interact(GameObject player)
        {
            var move = player.GetComponent<PlayerMovement>();
            if (move == null || mission == null) return;
            SetPromptVisible(false);
            if (entrance) mission.Enter(move);
            else mission.Exit(move);
        }
    }
}
