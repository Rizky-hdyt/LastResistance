using System;
using System.Collections;
using System.Collections.Generic;
using LastResistance.Core;
using UnityEngine;
using Random = UnityEngine.Random;

namespace LastResistance.Bosses
{
    /// <summary>
    /// Serangan khusus boss area (GDD A.1 revisi 24 Desember 2026: tiga per boss, mulai fase 2). Satu komponen turunan per boss
    /// (SatpamSpecials, JagalSpecials, LabSpecials) di objek yang sama dengan boss-nya. Boss memanggil <see cref="Choose"/> saat
    /// giliran menyerang dan menjalankan hasilnya sebagai bagian dari coroutine-nya, jadi ikut berhenti saat pindah fase atau kalah.
    /// Urutan frame, tanda serangan, dan frame kejadian (marks) diisi di daftar animasi boss, dari PANDUAN.txt paket sprite.
    /// </summary>
    public abstract class BossSpecials : MonoBehaviour
    {
        protected readonly struct Attack
        {
            public readonly string name;
            public readonly bool usable;
            public readonly Func<IEnumerator> run;
            public Attack(string name, bool usable, Func<IEnumerator> run) { this.name = name; this.usable = usable; this.run = run; }
        }

        [Tooltip("Percikan di badan pemain saat pukulan boss mengenai (opsional)")]
        [SerializeField] BossVfx hitVfx;

        protected IBossBody boss;
        readonly List<GameObject> spawned = new List<GameObject>();
        readonly List<GameObject> attached = new List<GameObject>();
        string last;
        bool resting; // giliran sebelumnya serangan khusus
        int tell;

        protected abstract BossSpecialData Rules { get; }

        /// <summary>Ketiga serangan. <paramref name="dist"/> = jarak mendatar pemain dari tengah boss, <paramref name="height"/> =
        /// tinggi kaki pemain di atas lantai boss, tile.</summary>
        protected abstract Attack[] Attacks(float dist, float height);

        void Awake() => boss = GetComponent<IBossBody>();

        /// <summary>Dipanggil boss tiap giliran menyerang. Serangan khusus acak yang bisa menjangkau pemain sekarang, atau null jika
        /// giliran ini memakai serangan biasa. Tidak pernah dua kali berturut-turut, dan tidak mengulang yang terakhir dipakai
        /// selama ada pilihan lain.</summary>
        public IEnumerator Choose()
        {
            bool rest = resting;
            resting = false;
            if (rest || boss.Phase < Rules.fromPhase || Random.value > Rules.chance) return null;
            var body = boss.TargetBody.bounds;
            var usable = new List<Attack>(3);
            foreach (var a in Attacks(Mathf.Abs(body.center.x - transform.position.x), body.min.y - transform.position.y))
                if (a.usable) usable.Add(a);
            if (usable.Count > 1) usable.RemoveAll(a => a.name == last);
            if (usable.Count == 0) return null;
            var pick = usable[Random.Range(0, usable.Count)];
            last = pick.name;
            resting = true;
            return pick.run();
        }

        /// <summary>Serangan terputus (pindah fase): hapus benda yang masih dikendalikan boss, misalnya cakar di dalam tanah.</summary>
        public void Cancel() => DestroyAll(attached);

        /// <summary>Boss kalah atau pemain respawn: hapus semua sisa serangan, termasuk anjing dan genangan.</summary>
        public void Clear()
        {
            DestroyAll(attached);
            DestroyAll(spawned);
            last = null;
            resting = false;
        }

        static void DestroyAll(List<GameObject> list)
        {
            foreach (var o in list) if (o != null) Destroy(o);
            list.Clear();
        }

        // ---------- Tahapan serangan ----------

        /// <summary>Menghadap pemain dan mulai animasi. Mengembalikan frame kejadian animasi itu.</summary>
        protected int[] Begin(string anim)
        {
            boss.FacePlayer();
            boss.Action = "SpecialTell";
            GameAudio.Play(SfxId.BruteGrowl);
            return boss.Begin(anim, out tell);
        }

        /// <summary>Tanda serangan: ancang-ancang sampai frame tanda, paling singkat selama Lama tanda (Tabel Data 7).</summary>
        protected IEnumerator Windup(string action)
        {
            float until = Time.time + boss.Common.Telegraph(boss.Phase);
            while (boss.Frame < tell) yield return null;
            until = Mathf.Max(until, Time.time + boss.FrameSeconds(tell));
            while (Time.time < until) yield return null;
            boss.Action = action;
            boss.ReleaseHold();
        }

        protected IEnumerator Until(int frame) { while (boss.Frame < frame && !boss.AnimDone) yield return null; }
        protected IEnumerator Finish() { while (!boss.AnimDone) yield return null; }

        /// <summary>Selama frame from..to tampil, pemain di dalam <paramref name="area"/> terkena satu kali.</summary>
        protected IEnumerator Strike(int from, int to, Rect area, int damage)
        {
            yield return Until(from);
            bool hit = false;
            while (boss.Frame <= to && !boss.AnimDone)
            {
                hit = hit || Hit(area, damage);
                yield return null;
            }
        }

        /// <summary>Berlari ke arah hadap sambil mengulang frame from..to, sampai <paramref name="targetX"/> tinggal
        /// <paramref name="stop"/> tile di depan boss atau ada dinding.</summary>
        protected IEnumerator Run(int from, int to, float targetX, float stop, float speed, Action eachFrame = null)
        {
            boss.LoopFrames(from, to);
            float end = Time.time + 4f; // pengaman: ruang boss paling lebar 30 tile
            while ((targetX - transform.position.x) * boss.Facing > stop && !boss.Blocked && Time.time < end)
            {
                boss.MoveX = boss.Facing * speed * boss.SpeedScale;
                eachFrame?.Invoke();
                yield return null;
            }
            boss.JumpTo(to + 1);
        }

        /// <summary>Setelah <see cref="Run"/>: masih terdorong maju sampai frame itu tampil atau ada dinding, lalu berhenti.</summary>
        protected IEnumerator Coast(int until, Action eachFrame = null)
        {
            while (boss.Frame < until && !boss.AnimDone)
            {
                if (boss.Blocked) boss.MoveX = 0f;
                eachFrame?.Invoke();
                yield return null;
            }
            boss.MoveX = 0f;
        }

        // ---------- Alat bantu ----------

        /// <summary>Area di depan boss, tile dari kaki: x ke arah hadap, y ke atas.</summary>
        protected static Rect Area(float x0, float x1, float y0, float y1) => Rect.MinMaxRect(x0, y0, x1, y1);

        protected bool Hit(Rect area, int damage)
        {
            var body = boss.TargetBody.bounds;
            float ahead = (body.center.x - transform.position.x) * boss.Facing, half = body.extents.x, feet = body.min.y - transform.position.y;
            if (ahead + half < area.xMin || ahead - half > area.xMax || feet + body.size.y < area.yMin || feet > area.yMax) return false;
            if (!boss.Target.TakeDamage(boss.Dmg(damage), transform.position)) return false;
            GameAudio.Play(SfxId.BruteGrab);
            if (hitVfx != null) Instantiate(hitVfx, body.center, Quaternion.identity);
            return true;
        }

        protected Vector2 TargetCenter => boss.TargetBody.bounds.center;

        /// <summary>Titik di depan boss: x ke arah hadap, y dari kaki.</summary>
        protected Vector2 Ahead(Vector2 offset) => (Vector2)transform.position + new Vector2(boss.Facing * offset.x, offset.y);

        /// <summary>Munculkan benda serangan. <paramref name="attach"/> = ikut hilang jika serangannya terputus.</summary>
        protected T Spawn<T>(T prefab, Vector2 at, bool attach = false) where T : Component
        {
            var o = Instantiate(prefab, at, Quaternion.identity);
            var list = attach ? attached : spawned;
            list.RemoveAll(x => x == null);
            list.Add(o.gameObject);
            return o;
        }

        protected void Wave(BossShockwave prefab, float ahead, float speed, int damage, float height) =>
            Spawn(prefab, Ahead(new Vector2(ahead, 0f))).Launch(boss.Facing, speed, boss.Dmg(damage), height);

        protected static void Impact(float shake = 0.2f)
        {
            GameAudio.Play(SfxId.BruteSlam);
            CameraFollow.Shake(shake, 0.4f);
        }

        /// <summary>Lantai di bawah titik (paling jauh 5 tile), atau titik itu sendiri.</summary>
        protected Vector2 Ground(Vector2 at)
        {
            foreach (var h in Physics2D.RaycastAll(at + Vector2.up * 0.3f, Vector2.down, 5f, boss.SolidMask))
                if (!h.collider.isTrigger && h.normal.y > 0.5f) return h.point;
            return at;
        }
    }
}
