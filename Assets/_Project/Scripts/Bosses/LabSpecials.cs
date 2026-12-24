using System.Collections;
using LastResistance.Core;
using UnityEngine;

namespace LastResistance.Bosses
{
    /// <summary>
    /// Tiga serangan khusus SUBJECT-07, boss Level 3 (24 Desember 2026, sprite Boss_Lab_v7):
    /// <list type="bullet">
    /// <item>Lengan Raksasa: menyuntik lengannya sampai membengkak, menghantam lantai, lalu mengirim gelombang yang bisa
    /// dilompati.</item>
    /// <item>Bom Kimia: labu melengkung ke posisi pemain (juga di platform), meledak, dan meninggalkan genangan yang melukai
    /// berulang seperti gas beracun.</item>
    /// <item>Tinju Roket: melesat ke tempat pemain berdiri saat tangki menyala. Dihindari dengan berlari menjauh atau naik ke
    /// platform gantung; lift samping masih terjangkau.</item>
    /// </list>
    /// </summary>
    public class LabSpecials : BossSpecials
    {
        [SerializeField] LabSpecialData data;
        [SerializeField] BossShockwave wavePrefab;
        [SerializeField] BossSpore flaskPrefab;
        [SerializeField] BossHazard blastPrefab, poolPrefab;
        [Tooltip("Letak munculnya gelombang di depan boss, unit (paket: 106 px)")]
        [SerializeField] float waveAhead = 106f / 32f;
        [Tooltip("Letak labu saat dilempar, unit dari kaki boss (paket: 72 dan 114 px)")]
        [SerializeField] Vector2 flaskOffset = new Vector2(72f / 32f, 114f / 32f);

        protected override BossSpecialData Rules => data;

        protected override Attack[] Attacks(float dist, float height) => new[]
        {
            new Attack("LenganRaksasa", dist <= data.armMaxDistance && height <= data.lowMaxHeight, GiantArm),
            new Attack("BomKimia", dist >= data.bombMinDistance, ChemicalBomb),
            new Attack("TinjuRoket", dist >= data.rocketMinDistance && height <= data.lowMaxHeight, RocketPunch),
        };

        IEnumerator GiantArm()
        {
            int[] at = Begin("lengan_raksasa"); // terayun setinggi bahu, tinju di lantai, gelombang
            yield return Windup("LenganRaksasa");
            float reach = boss.HalfWidth + data.armRange;
            yield return Until(at[0]);
            GameAudio.Play(SfxId.MeleeSwing);
            yield return Strike(at[0], at[1] - 1, Area(0f, reach, 1.5f, 5.4f), data.armDamage);
            Impact(0.28f);
            yield return Strike(at[1], at[2] - 1, Area(0f, reach, 0f, 2f), data.armDamage);
            Wave(wavePrefab, waveAhead, data.waveSpeed, data.waveDamage, data.waveHeight);
            yield return Finish();
        }

        IEnumerator ChemicalBomb()
        {
            int[] at = Begin("bom_kimia"); // labu lepas dari tangan
            yield return Windup("BomKimia");
            yield return Until(at[0]);
            GameAudio.Play(SfxId.GrenadeThrow);
            var flask = Spawn(flaskPrefab, Ahead(flaskOffset));
            flask.Landed += (point, _) =>
            {
                Vector2 ground = Ground(point);
                CameraFollow.Shake(0.12f, 0.3f);
                Spawn(blastPrefab, ground).Launch(boss.Target, boss.Dmg(data.bombDamage));
                Spawn(poolPrefab, ground).Launch(boss.Target, boss.Dmg(data.poolDamage), data.poolTime, data.poolInterval);
            };
            flask.Launch(TargetCenter, data.flaskFlightTime, data.flaskGravity, boss.Dmg(data.bombDamage), boss.SolidMask);
            yield return Finish();
        }

        IEnumerator RocketPunch()
        {
            int[] at = Begin("tinju_roket"); // melesat (awal, akhir), tinju di tanah
            yield return Windup("TinjuRoket");
            float target = TargetCenter.x; // tidak mengikuti pemain lagi setelah tangki menyala
            GameAudio.Play(SfxId.GrenadeExplode);
            yield return Until(at[0]);
            boss.Charging = true;
            float reach = boss.HalfWidth + data.rocketStop;
            bool hit = false;
            void Fist() => hit = hit || Hit(Area(0f, reach, 0.6f, 3.6f), data.rocketDamage);
            yield return Run(at[0], at[1], target, data.rocketStop, data.rocketSpeed, Fist);
            yield return Coast(at[2], Fist); // turun
            Impact(0.25f);
            yield return Strike(at[2], at[2], Area(0f, reach, 0f, 3f), data.rocketDamage);
            boss.Charging = false;
            yield return Finish();
        }
    }
}
