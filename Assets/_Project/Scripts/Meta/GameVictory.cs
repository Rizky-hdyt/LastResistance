using LastResistance.Level;
using UnityEngine.SceneManagement;

namespace LastResistance.Meta
{
    /// <summary>
    /// Kemenangan (GDD A.8, 2, 3.5): boss final kalah → timer berhenti → split time Final Area dan waktu total masuk
    /// Ranking (total hanya untuk permainan utuh dari Ruined City) → cutscene ending → layar Ending (GDD 6.11).
    /// Dipanggil boss final saat kalah (boss menyusul setelah sprite-nya dipilih, GDD 5.2).
    /// </summary>
    public static class GameVictory
    {
        public const string EndingCutscene = "Cutscene_Ending";

        public static void Win(AreaTimer timer, string character)
        {
            timer.Stop();
            float split = timer.Elapsed;
            var area = AreaContext.Current != null ? AreaContext.Current.Data.areaName : "The CORE Facility";
            RunSession.FinishArea(area, split);
            string user = PlayerSession.Username;
            if (!string.IsNullOrEmpty(user))
            {
                SaveSystem.AddTime(user, character, area, split);
                if (RunSession.FullRun) SaveSystem.AddTime(user, character, SaveSystem.TotalId, RunSession.TotalTime);
            }
            SceneManager.LoadScene(EndingCutscene);
        }
    }
}
