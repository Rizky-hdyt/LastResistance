using UnityEngine;

namespace LastResistance.Level
{
    /// <summary>
    /// Butiran kecil yang melayang di udara (25 Desember 2026, usulan tampilan): debu pabrik, bara dan abu kota, spora lab, percikan di
    /// atas api, gelembung di tabung. Digambar sebagai satu mesh, setiap butir 1–2 piksel di kisi piksel map. Hanya tampilan.
    /// </summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    [DefaultExecutionOrder(110)] // setelah kamera dan latar parallax
    public class AmbientMotes : MonoBehaviour
    {
        [Min(1)] [SerializeField] int count = 40;
        [Tooltip("Luas area butiran, tile")]
        [SerializeField] Vector2 area = new Vector2(24f, 14f);
        [Tooltip("Area mengikuti kamera (butiran di seluruh layar). Mati = area tetap, kiri bawahnya di posisi objek ini")]
        [SerializeField] bool followCamera = true;
        [Tooltip("0 = bergerak sejajar map, mendekati 1 = tampak jauh di belakang")]
        [Range(0f, 1f)] [SerializeField] float depth;
        [Tooltip("Hanya tampil saat kamera di antara x ini (0, 0 = selalu). Dipakai butiran yang mengikuti kamera")]
        [SerializeField] Vector2 activeX;

        [Header("Gerak")]
        [SerializeField] Vector2 minVelocity = new Vector2(-0.2f, 0.1f);
        [SerializeField] Vector2 maxVelocity = new Vector2(0.2f, 0.4f);
        [Tooltip("Ayunan ke samping, tile")]
        [Min(0f)] [SerializeField] float sway = 0.2f;
        [Tooltip("Ayunan per detik")]
        [Min(0f)] [SerializeField] float swaySpeed = 0.3f;

        [Header("Tampilan")]
        [SerializeField] Color32[] colors = { new Color32(255, 255, 255, 255) };
        [Range(1, 4)] [SerializeField] int minSize = 1;
        [Range(1, 4)] [SerializeField] int maxSize = 2;
        [Range(0f, 1f)] [SerializeField] float minAlpha = 0.2f;
        [Range(0f, 1f)] [SerializeField] float maxAlpha = 0.6f;
        [Tooltip("Bagian kecerahan yang berkelip")]
        [Range(0f, 1f)] [SerializeField] float twinkle = 0.5f;
        [Tooltip("Memudar sampai hilang di sisi atas area (bara di atas api)")]
        [SerializeField] bool fadeUp;

        struct Mote { public Vector2 at, velocity; public float phase, alpha; public int size; public Color32 color; }

        const float Pixel = 1f / 32f;
        Mote[] motes;
        Vector3[] vertices;
        Color32[] tints;
        Mesh mesh;
        MeshRenderer view;
        Transform cam;

        void Awake()
        {
            // Acak yang tetap untuk tiap tempat, dan tidak mengganggu urutan acak gameplay.
            var random = new System.Random(Mathf.RoundToInt(transform.position.x * 97f + transform.position.y * 31f) + count);
            float Next(float a, float b) => Mathf.Lerp(a, b, (float)random.NextDouble());
            motes = new Mote[count];
            for (int i = 0; i < count; i++)
                motes[i] = new Mote
                {
                    at = new Vector2(Next(0f, area.x), Next(0f, area.y)),
                    velocity = new Vector2(Next(minVelocity.x, maxVelocity.x), Next(minVelocity.y, maxVelocity.y)),
                    phase = Next(0f, 1f), alpha = Next(minAlpha, maxAlpha), size = random.Next(minSize, maxSize + 1),
                    color = colors[random.Next(colors.Length)],
                };
            vertices = new Vector3[count * 4];
            tints = new Color32[count * 4];
            var uv = new Vector2[count * 4];
            var triangles = new int[count * 6];
            for (int i = 0; i < count; i++)
            {
                for (int k = 0; k < 4; k++) uv[i * 4 + k] = new Vector2(0.5f, 0.5f);
                int v = i * 4, t = i * 6;
                triangles[t] = v; triangles[t + 1] = v + 1; triangles[t + 2] = v + 2;
                triangles[t + 3] = v + 2; triangles[t + 4] = v + 3; triangles[t + 5] = v;
            }
            mesh = new Mesh { name = "Butiran" };
            mesh.MarkDynamic();
            mesh.vertices = vertices; mesh.uv = uv; mesh.colors32 = tints; mesh.triangles = triangles;
            mesh.bounds = new Bounds(area * 0.5f, new Vector3(area.x + 2f, area.y + 2f, 1f));
            GetComponent<MeshFilter>().sharedMesh = mesh;
            view = GetComponent<MeshRenderer>();
        }

        void OnDestroy() { if (mesh != null) Destroy(mesh); }

        void LateUpdate()
        {
            Vector2 shift = Vector2.zero;
            if (followCamera)
            {
                if (cam == null) { if (Camera.main == null) return; cam = Camera.main.transform; }
                Vector2 c = cam.position, corner = c - area * 0.5f;
                bool here = activeX == Vector2.zero || c.x > activeX.x && c.x < activeX.y;
                if (view.enabled != here) view.enabled = here;
                if (!here) return;
                corner = new Vector2(Mathf.Floor(corner.x / Pixel) * Pixel, Mathf.Floor(corner.y / Pixel) * Pixel);
                transform.position = new Vector3(corner.x, corner.y, transform.position.z);
                shift = c * depth - corner;
            }
            float time = Time.time;
            for (int i = 0; i < motes.Length; i++)
            {
                var m = motes[i];
                float swing = Mathf.Sin((time * swaySpeed + m.phase) * Mathf.PI * 2f) * sway;
                float x = Mathf.Repeat(m.at.x + m.velocity.x * time + swing + shift.x, area.x);
                float y = Mathf.Repeat(m.at.y + m.velocity.y * time + shift.y, area.y);
                x = Mathf.Floor(x / Pixel) * Pixel;
                y = Mathf.Floor(y / Pixel) * Pixel;
                float s = m.size * Pixel;
                int v = i * 4;
                vertices[v] = new Vector3(x, y); vertices[v + 1] = new Vector3(x, y + s);
                vertices[v + 2] = new Vector3(x + s, y + s); vertices[v + 3] = new Vector3(x + s, y);

                float a = m.alpha * (1f - twinkle * (0.5f + 0.5f * Mathf.Sin((time * (0.4f + m.phase) + m.phase * 7f) * Mathf.PI * 2f)));
                if (fadeUp) a *= 1f - y / area.y;
                if (!followCamera && !fadeUp) a *= Mathf.Clamp01(Mathf.Min(y, area.y - y) / 0.2f); // gelembung hilang di dasar dan permukaan
                var color = m.color;
                color.a = (byte)(a * 255f);
                tints[v] = tints[v + 1] = tints[v + 2] = tints[v + 3] = color;
            }
            mesh.vertices = vertices;
            mesh.colors32 = tints;
        }
    }
}
