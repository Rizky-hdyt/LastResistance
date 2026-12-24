using System.Collections;
using LastResistance.Core;
using UnityEngine;

namespace LastResistance.Bosses
{
    /// <summary>
    /// Tiga serangan khusus Satpam Mutan, boss Level 1 (24 Desember 2026, sprite Boss_Satpam_v2):
    /// <list type="bullet">
    /// <item>Home Run Batu: batu dicungkil, dilempar ke atas, lalu dipukul ke posisi pemain dan pecah. Dihindari dengan
    /// berpindah tempat setelah batu dipukul, atau berlindung di balik benda padat.</item>
    /// <item>Cakar Bawah Tanah: gundukan tanah mengejar pemain, lantai retak, lalu cakar raksasa keluar di titik itu.</item>
    /// <item>Peluit Anjing: anjing penjaga berlari dari tepi layar di belakang boss dan menerkam. Bisa dilompati.</item>
    /// </list>
    /// </summary>
    public class SatpamSpecials : BossSpecials
    {
        [SerializeField] SatpamSpecialData data;
        [SerializeField] BossSpore rockPrefab;
        [SerializeField] BossHazard rockBurstPrefab, moundPrefab, giantClawPrefab;
        [SerializeField] BossDog dogPrefab;
        [Tooltip("Letak batu saat dipukul, unit dari kaki boss (paket: 62 dan 145 px)")]
        [SerializeField] Vector2 rockOffset = new Vector2(62f / 32f, 145f / 32f);
        [Tooltip("Letak gundukan pertama di depan boss, unit (paket: 68 px)")]
        [SerializeField] float moundAhead = 68f / 32f;

        protected override BossSpecialData Rules => data;

        protected override Attack[] Attacks(float dist, float height) => new[]
        {
            new Attack("HomeRunBatu", dist >= data.rockMinDistance, HomeRunRock),
            new Attack("CakarBawahTanah", height <= data.clawMaxHeight, UndergroundClaw),
            new Attack("PeluitAnjing", height <= data.dogMaxHeight, DogWhistle),
        };

        IEnumerator HomeRunRock()
        {
            int[] at = Begin("home_run"); // pentungan mengenai batu, batu terbang
            yield return Windup("HomeRunBatu");
            yield return Until(at[0]);
            GameAudio.Play(SfxId.BruteCrash);
            CameraFollow.Shake(0.1f, 0.2f);
            yield return Until(at[1]);
            var rock = Spawn(rockPrefab, Ahead(rockOffset));
            rock.Landed += (point, _) => Spawn(rockBurstPrefab, Ground(point)).Launch(boss.Target, boss.Dmg(data.rockDamage));
            rock.Launch(TargetCenter, data.rockFlightTime, data.rockGravity, boss.Dmg(data.rockDamage), boss.SolidMask);
            yield return Finish();
        }

        IEnumerator UndergroundClaw()
        {
            int[] at = Begin("cakar_tanah"); // cakar menembus lantai, lengan bergetar (awal, akhir), mencabut
            yield return Windup("CakarBawahTanah");
            yield return Until(at[0]);
            Impact();
            yield return Strike(at[0], at[1] - 1, Area(0f, boss.HalfWidth + data.plungeRange, 0f, 2.5f), data.clawDamage);
            boss.LoopFrames(at[1], at[2]);

            // Gundukan mengejar pemain; berhenti di bawahnya atau setelah moundMaxTime.
            float floor = transform.position.y, x = Ahead(new Vector2(moundAhead, 0f)).x, end = Time.time + data.moundMaxTime;
            var mound = Spawn(moundPrefab, new Vector2(x, floor), true);
            mound.Launch(boss.Target, 0, float.PositiveInfinity);
            while (Time.time < end && Mathf.Abs(TargetCenter.x - x) > 0.05f)
            {
                float dir = Mathf.Sign(TargetCenter.x - x);
                x = Mathf.MoveTowards(x, TargetCenter.x, data.moundSpeed * Time.deltaTime);
                mound.transform.position = new Vector3(x, floor, 0f);
                mound.transform.localScale = new Vector3(dir, 1f, 1f);
                yield return null;
            }
            Destroy(mound.gameObject);

            // Lantai retak (tanda), cakar keluar dan mencengkeram, lalu turun lagi.
            var claw = Spawn(giantClawPrefab, new Vector2(x, floor), true);
            claw.Launch(boss.Target, boss.Dmg(data.clawDamage));
            GameAudio.Play(SfxId.DebrisCrack);
            while (claw != null && claw.Frame < claw.HitFrom) yield return null;
            Impact(0.25f);
            while (claw != null && claw.Frame <= claw.HitTo) yield return null;
            boss.JumpTo(at[3]);
            yield return Finish();
        }

        IEnumerator DogWhistle()
        {
            int[] at = Begin("peluit_anjing"); // anjing muncul
            yield return Windup("PeluitAnjing");
            yield return Until(at[0]);
            GameAudio.Play(SfxId.MutantAlert);
            // Dari luar tepi layar di belakang boss.
            var cam = Camera.main;
            float edge = cam.transform.position.x - boss.Facing * (cam.orthographicSize * cam.aspect + 1f), behind = Ahead(new Vector2(-boss.HalfWidth - 1f, 0f)).x;
            float x = boss.Facing > 0 ? Mathf.Min(edge, behind) : Mathf.Max(edge, behind);
            Spawn(dogPrefab, new Vector2(x, transform.position.y))
                .Launch(boss.Facing, boss.Target, data.dogSpeed, data.dogLeapDistance, boss.Dmg(data.dogDamage));
            yield return Finish();
        }
    }
}
