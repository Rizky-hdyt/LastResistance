using System.Collections;
using LastResistance.Core;
using LastResistance.Player;
using UnityEngine;

namespace LastResistance.Bosses
{
    /// <summary>
    /// Tiga serangan khusus Sang Jagal, boss Level 2 (24 Desember 2026, sprite Boss_Jagal_v5):
    /// <list type="bullet">
    /// <item>Golok Membara: golok diasah sampai menyala, tebasan, hantaman ke lantai, lalu gelombang api yang bisa dilompati.</item>
    /// <item>Laso Kait: kait menancap jauh di depan lalu ditarik menyapu lantai; pemain yang kena terseret ke depan boss.
    /// Tarikannya bisa dilompati.</item>
    /// <item>Seret Golok: berlari ke tempat pemain berdiri saat boss mulai lari, menebas ke atas, lalu mengirim gelombang
    /// tanah. Dihindari dengan berlari menjauh.</item>
    /// </list>
    /// </summary>
    public class JagalSpecials : BossSpecials
    {
        [SerializeField] JagalSpecialData data;
        [SerializeField] BossShockwave fireWavePrefab, groundWavePrefab;
        [Tooltip("Letak munculnya gelombang api dan gelombang tanah di depan boss, unit (paket: 92 dan 96 px)")]
        [SerializeField] float fireAhead = 92f / 32f, groundAhead = 96f / 32f;
        [Tooltip("Letak kait di depan boss: menancap, lalu tiap frame tarikan, unit (paket: 248, 188, 128, 82 px)")]
        [SerializeField] float[] hookAhead = { 248f / 32f, 188f / 32f, 128f / 32f, 82f / 32f };
        [Tooltip("Setengah lebar kait dan tanah yang robek di sekitarnya, unit")]
        [SerializeField] float hookRadius = 0.7f;

        protected override BossSpecialData Rules => data;

        protected override Attack[] Attacks(float dist, float height)
        {
            bool floor = height < 0.5f;
            return new[]
            {
                new Attack("GolokMembara", floor && dist <= data.burnMaxDistance, BurningCleaver),
                new Attack("LasoKait", floor && dist > data.lassoMinDistance && dist <= hookAhead[0] + hookRadius && ClearAhead(hookAhead[0]), HookLasso),
                new Attack("SeretGolok", floor && dist >= data.dragMinDistance, DragCleaver),
            };
        }

        // Tidak ada dinding sampai sejauh itu di depan boss, supaya rantai tidak menembus dinding.
        bool ClearAhead(float dist)
        {
            foreach (var h in Physics2D.RaycastAll((Vector2)transform.position + Vector2.up, new Vector2(boss.Facing, 0f), dist, boss.SolidMask))
                if (!h.collider.isTrigger && !h.collider.usedByEffector) return false;
            return true;
        }

        IEnumerator BurningCleaver()
        {
            int[] at = Begin("golok_membara"); // tebasan (awal, akhir), hantaman (awal, golok di lantai, api keluar)
            yield return Windup("GolokMembara");
            var area = Area(0f, boss.HalfWidth + data.burnRange, 0f, 3.3f);
            yield return Until(at[0]);
            GameAudio.Play(SfxId.MeleeSwing);
            yield return Strike(at[0], at[1], area, data.burnDamage);
            yield return Until(at[2]);
            GameAudio.Play(SfxId.MeleeSwing);
            yield return Strike(at[2], at[3] - 1, area, data.burnDamage);
            Impact();
            yield return Strike(at[3], at[4] - 1, area, data.burnDamage);
            Wave(fireWavePrefab, fireAhead, data.waveSpeed, data.waveDamage, data.fireHeight);
            yield return Finish();
        }

        IEnumerator HookLasso()
        {
            int[] at = Begin("laso_kait"); // melempar, kait menancap, tarikan (awal)
            yield return Windup("LasoKait");
            yield return Until(at[0]);
            GameAudio.Play(SfxId.MeleeSwing);
            yield return Until(at[1]);
            Impact(0.12f);
            var pull = boss.Target.GetComponent<PlayerMovement>();
            // Kait menancap: pemain di titik jatuhnya tersangkut sampai ditarik.
            bool caught = false;
            while (boss.Frame < at[2])
            {
                caught = caught || HookHits(hookAhead[0], hookAhead[0]);
                if (caught) pull.ApplyPull(0f, 0.05f);
                yield return null;
            }
            // Ditarik: kait menyapu lantai dari letak sebelumnya ke letak berikutnya dan membawa pemain yang kena.
            GameAudio.Play(SfxId.BruteStep);
            for (int i = 1; i < hookAhead.Length; i++)
            {
                int frame = at[2] + i - 1;
                yield return Until(frame);
                for (float left = boss.FrameSeconds(frame); boss.Frame == frame && !boss.AnimDone; left -= Time.deltaTime)
                {
                    caught = caught || HookHits(hookAhead[i], hookAhead[i - 1]);
                    if (caught)
                    {
                        // Sampai di letak kait tepat saat frame ini habis; hanya ditarik mendekat, tidak didorong menjauh.
                        float gap = Mathf.Max(0f, (TargetCenter.x - transform.position.x) * boss.Facing - hookAhead[i]);
                        float time = Mathf.Max(left, Time.fixedDeltaTime);
                        pull.ApplyPull(-boss.Facing * gap / time, time);
                    }
                    yield return null;
                }
            }
            yield return Finish();
        }

        bool HookHits(float near, float far) => Hit(Area(near - hookRadius, far + hookRadius, 0f, data.lassoHeight), data.lassoDamage);

        IEnumerator DragCleaver()
        {
            int[] at = Begin("seret_golok"); // lari (awal, akhir), menyapu, menebas ke atas, gelombang
            yield return Windup("SeretGolok");
            float target = TargetCenter.x; // tidak mengikuti pemain lagi setelah mulai lari
            GameAudio.Play(SfxId.BruteStomp);
            yield return Until(at[0]);
            yield return Run(at[0], at[1], target, data.dragStop, data.dragSpeed);
            yield return Coast(at[2]); // menapak
            GameAudio.Play(SfxId.MeleeSwing);
            float reach = boss.HalfWidth + data.dragRange;
            yield return Strike(at[2], at[3] - 1, Area(0f, reach, 0f, 1f), data.dragDamage);
            Impact();
            yield return Strike(at[3], at[4] - 1, Area(0f, reach, 0f, 3.3f), data.dragDamage);
            Wave(groundWavePrefab, groundAhead, data.waveSpeed, data.waveDamage, data.waveHeight);
            yield return Strike(at[4], at[4], Area(0f, reach, 0f, 4f), data.dragDamage);
            yield return Finish();
        }
    }
}
