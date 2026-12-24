using LastResistance.Meta;
using UnityEngine;
using UnityEngine.UI;

namespace LastResistance.UI
{
    /// <summary>
    /// Adegan hiasan layar pembuka (GDD 6.14, revisi 23 Desember 2026): selama memuat Rex berlari dikejar zombie sejauh isi
    /// bar, lalu setelah siap ia berbalik dan menembak mereka satu per satu. Hanya gambar UI, tanpa musuh atau senjata game.
    /// </summary>
    public class SplashStage : MonoBehaviour
    {
        [SerializeField] SplashData data;

        [Header("Rex")]
        [SerializeField] Image rex;
        [SerializeField] Sprite[] rexRun;
        [SerializeField] Sprite[] rexIdle;
        [Tooltip("Bingkai tembakan: 0 = bidik, 1 = kilatan moncong, sisanya hentakan")]
        [SerializeField] Sprite[] rexShot;
        [Tooltip("Posisi Rex saat bar 0% dan 100%, piksel dari tengah layar")]
        [SerializeField] Vector2 rexPath = new Vector2(-360f, 100f);
        [SerializeField] AudioSource gun;
        [Tooltip("Dipakai bergantian, supaya tembakan beruntun tidak terdengar sama persis")]
        [SerializeField] AudioClip[] gunClips;

        [Header("Peluru")]
        [SerializeField] Image tracer;
        [Tooltip("Moncong senjata dari kaki Rex saat menghadap kanan, piksel")]
        [SerializeField] Vector2 muzzle = new Vector2(42f, 50f);

        [Header("Zombie, urut dari yang terdekat dengan Rex")]
        [SerializeField] Image[] zombies;
        [Tooltip("Posisi tiap zombie saat bar 0% (x) dan 100% (y), piksel dari tengah layar")]
        [SerializeField] Vector2[] zombiePaths;
        [SerializeField] Sprite[] zombieWalk;
        [SerializeField] Sprite[] zombieDie;

        [Header("Api tong")]
        [SerializeField] Image fire;
        [SerializeField] Sprite[] fireFrames;

        float[] deadFor; // detik sejak zombie kena; negatif = masih hidup
        float time, readyTime, shotTime = 99f, walked, lastProgress, stall;
        int shots, flying = -1;

        /// <summary>Keras tembakan mengikuti gelap-terang layar: 1 = terang, 0 = gelap.</summary>
        public float SoundLevel { set { if (gun != null) gun.volume = value; } }

        void Awake()
        {
            deadFor = new float[zombies.Length];
            for (int i = 0; i < deadFor.Length; i++) deadFor[i] = -1f;
            tracer.enabled = false;
        }

        public void Tick(float dt, float progress, bool ready)
        {
            time += dt;
            stall = progress > lastProgress ? 0f : stall + dt;
            lastProgress = progress;
            fire.sprite = Loop(fireFrames, data.fireFps);

            float rexX = Mathf.Lerp(rexPath.x, rexPath.y, progress);
            if (ready) Fight(dt, rexX);
            else rex.sprite = stall > 0.1f ? Loop(rexIdle, data.idleFps) : Loop(rexRun, data.runFps); // muatan tersendat: Rex berhenti
            Place(rex, rexX);
            rex.transform.localScale = new Vector3(ready ? -1f : 1f, 1f, 1f);

            for (int i = 0; i < zombies.Length; i++)
            {
                if (deadFor[i] >= 0f)
                {
                    deadFor[i] += dt;
                    zombies[i].sprite = zombieDie[Mathf.Min(zombieDie.Length - 1, (int)(deadFor[i] * data.zombieFps))];
                    continue;
                }
                zombies[i].sprite = zombieWalk[((int)(time * data.zombieFps) + i * 3) % zombieWalk.Length];
                Place(zombies[i], Mathf.Lerp(zombiePaths[i].x, zombiePaths[i].y, progress) + walked);
            }
        }

        void Fight(float dt, float rexX)
        {
            readyTime += dt;
            shotTime += dt;
            walked += data.zombieWalkSpeed * dt;

            if (flying < 0 && shots < zombies.Length && readyTime >= (shots + 1) * data.shotInterval)
            {
                var clip = gunClips.Length > 0 ? gunClips[shots % gunClips.Length] : null;
                flying = shots++;
                shotTime = 0f;
                tracer.enabled = true;
                var from = rex.rectTransform.anchoredPosition;
                tracer.rectTransform.anchoredPosition = new Vector2(rexX - muzzle.x, from.y + muzzle.y);
                if (gun != null && clip != null) gun.PlayOneShot(clip, data.shotVolume * GameSettings.SfxVolume);
            }

            if (flying >= 0)
            {
                var p = tracer.rectTransform.anchoredPosition;
                p.x = Mathf.Round(p.x - data.tracerSpeed * dt);
                tracer.rectTransform.anchoredPosition = p;
                if (p.x <= zombies[flying].rectTransform.anchoredPosition.x)
                {
                    deadFor[flying] = 0f;
                    flying = -1;
                    tracer.enabled = false;
                }
            }

            int frame = 1 + (int)(shotTime * data.shotFps);
            rex.sprite = frame < rexShot.Length ? rexShot[frame] : shots < zombies.Length ? rexShot[0] : Loop(rexIdle, data.idleFps);
        }

        Sprite Loop(Sprite[] frames, float fps) => frames[(int)(time * fps) % frames.Length];

        static void Place(Image img, float x)
        {
            var rt = img.rectTransform;
            rt.anchoredPosition = new Vector2(Mathf.Round(x), rt.anchoredPosition.y);
        }
    }
}
