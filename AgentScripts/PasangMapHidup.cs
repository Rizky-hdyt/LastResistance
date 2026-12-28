using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LastResistance.Level;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Suasana map Level 1-3 (25 Desember 2026, permintaan tim: perbagus map). Semuanya tampilan, tanpa collider:
// kipas berputar, lampu alarm berdenyut, neon korslet, bendera, gelembung tabung, bara di atas api, dan butiran debu/abu/spora.
// Gambar dan letaknya dari AgentScripts/map_hidup/gambar.js (suasana.json, titik kiri-atas dalam piksel gambar lapisan).
// Checkpoint yang menutupi tangga atau benda map digeser di sini juga. Bisa dijalankan ulang (hasil lama dibuang dulu).
// Argumen: "1", "2", "3", atau "semua".
public static class PasangMapHidup
{
    const string Maps = "Assets/_Project/Art/Environment/Maps/";
    const float Ppu = 32f;
    const string Wadah = "Suasana";

    static readonly StringBuilder log = new StringBuilder();
    static Material polos;

    // Benda yang digeser: scene, nama objek, x lama, x baru, sebab.
    static readonly (string scene, string nama, float dari, float ke, string sebab)[] Checkpoint =
    {
        ("Level1_RuinedCity", "Checkpoint_CP2", 57.19f, 58f, "di depan tangga gedung"),
        ("Level1_RuinedCity", "Checkpoint_CP4", 103f, 101.6f, "di depan tangga gudang"),
        ("Level2_Factory", "Checkpoint_CP1", 17.97f, 19.3f, "di depan tong radioaktif"),
        ("Level2_Factory", "ZombieMan_W4", 51.41f, 52.2f, "memberi jarak dari CP4"),
        ("Level2_Factory", "Checkpoint_CP4", 50.38f, 51.2f, "di depan tangga besi miring"),
    };

    public static string Run(string bagian = "semua")
    {
        log.Clear();
        var scenes = new Dictionary<string, string> { ["1"] = "Level1_RuinedCity", ["2"] = "Level2_Factory", ["3"] = "Level3_ContaminatedZone" };
        var daftar = JArray.Parse(File.ReadAllText("AgentScripts/map_hidup/suasana.json"));
        Impor(daftar);
        foreach (var s in scenes) if (bagian == "semua" || bagian == s.Key) Pasang(s.Value, daftar);
        return log.ToString();
    }

    static void Impor(JArray daftar)
    {
        var files = new HashSet<string>();
        foreach (var o in daftar)
        {
            foreach (var f in o["frame"] ?? new JArray()) files.Add((string)f);
            if (o["off"] != null) { files.Add((string)o["off"]); files.Add((string)o["cahaya"]); }
        }
        AssetDatabase.Refresh();
        int n = 0;
        foreach (var f in files)
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(Maps + f);
            if (ti == null) { log.AppendLine("! tidak terimpor: " + f); continue; }
            var st = new TextureImporterSettings(); ti.ReadTextureSettings(st);
            if (ti.textureType == TextureImporterType.Sprite && ti.spritePixelsPerUnit == Ppu && st.spriteAlignment == (int)SpriteAlignment.BottomLeft && ti.filterMode == FilterMode.Point) continue;
            ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single; ti.spritePixelsPerUnit = Ppu;
            ti.filterMode = FilterMode.Point; ti.mipmapEnabled = false; ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.alphaIsTransparency = true; ti.wrapMode = TextureWrapMode.Clamp;
            ti.ReadTextureSettings(st); st.spriteAlignment = (int)SpriteAlignment.BottomLeft; st.spriteMeshType = SpriteMeshType.FullRect; ti.SetTextureSettings(st);
            ti.SaveAndReimport(); n++;
        }
        log.AppendLine($"{files.Count} gambar suasana, {n} baru diimpor");
    }

    static Sprite Gambar(JToken f) { var s = AssetDatabase.LoadAssetAtPath<Sprite>(Maps + (string)f); if (s == null) log.AppendLine("! sprite tidak ada: " + f); return s; }

    static SpriteRenderer Sprite(Transform induk, string nama, Sprite s, float x, float atas, int urutan)
    {
        var go = new GameObject(nama); go.transform.SetParent(induk, false);
        go.transform.position = new Vector3(x, atas - s.rect.height / Ppu, 0f);
        var r = go.AddComponent<SpriteRenderer>(); r.sprite = s; r.sortingOrder = urutan; r.sharedMaterial = polos;
        return r;
    }

    static void Isi(Object target, params (string nama, object nilai)[] isi)
    {
        var so = new SerializedObject(target);
        foreach (var (nama, nilai) in isi)
        {
            var p = so.FindProperty(nama);
            if (p == null) { log.AppendLine($"! {target.GetType().Name}.{nama} tidak ada"); continue; }
            switch (nilai)
            {
                case float f: p.floatValue = f; break;
                case int i: p.intValue = i; break;
                case bool b: p.boolValue = b; break;
                case Vector2 v: p.vector2Value = v; break;
                case Object o: p.objectReferenceValue = o; break;
                case Sprite[] a: p.arraySize = a.Length; for (int i = 0; i < a.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = a[i]; break;
                case Color32[] c: p.arraySize = c.Length; for (int i = 0; i < c.Length; i++) p.GetArrayElementAtIndex(i).colorValue = c[i]; break;
                default: log.AppendLine($"! jenis nilai {nama} belum dikenal"); break;
            }
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // Gaya butiran. Kecepatan dan ukuran hanya tampilan (usulan).
    static (string, object)[] Gaya(string gaya) => gaya switch
    {
        "gelembung" => new (string, object)[] { ("minVelocity", new Vector2(0f, 0.25f)), ("maxVelocity", new Vector2(0f, 0.6f)), ("sway", 0.05f), ("swaySpeed", 0.5f), ("minSize", 2), ("maxSize", 2), ("minAlpha", 0.35f), ("maxAlpha", 0.8f), ("twinkle", 0.2f), ("colors", new[] { W(0x9BE86B), W(0x74C95A), W(0xC8F59A) }) },
        "gelembung_halus" => new (string, object)[] { ("minVelocity", new Vector2(0f, 0.25f)), ("maxVelocity", new Vector2(0f, 0.7f)), ("sway", 0.05f), ("swaySpeed", 0.5f), ("minSize", 1), ("maxSize", 2), ("minAlpha", 0.4f), ("maxAlpha", 0.85f), ("twinkle", 0.2f), ("colors", new[] { W(0xB6F27C), W(0x8EDB62), W(0xDCFAB0) }) },
        "bara" => new (string, object)[] { ("minVelocity", new Vector2(-0.1f, 0.7f)), ("maxVelocity", new Vector2(0.25f, 1.5f)), ("sway", 0.12f), ("swaySpeed", 0.6f), ("minAlpha", 0.7f), ("maxAlpha", 1f), ("twinkle", 0.6f), ("fadeUp", true), ("colors", new[] { W(0xFFC454), W(0xFF8A3C), W(0xE8562E), W(0xFFE08A) }) },
        "debu_hangat" => new (string, object)[] { ("minVelocity", new Vector2(-0.18f, -0.12f)), ("maxVelocity", new Vector2(0.12f, 0.1f)), ("sway", 0.25f), ("swaySpeed", 0.12f), ("minAlpha", 0.12f), ("maxAlpha", 0.42f), ("twinkle", 0.7f), ("colors", new[] { W(0xF2C98A), W(0xD9A066), W(0xFFE3B0) }) },
        "debu_mall" => new (string, object)[] { ("minVelocity", new Vector2(-0.12f, -0.16f)), ("maxVelocity", new Vector2(0.12f, 0.06f)), ("sway", 0.3f), ("swaySpeed", 0.12f), ("minAlpha", 0.12f), ("maxAlpha", 0.45f), ("twinkle", 0.7f), ("colors", new[] { W(0xC9BBD8), W(0x9D8BB8), W(0xA6E06A) }) },
        "spora" => new (string, object)[] { ("minVelocity", new Vector2(-0.12f, 0.06f)), ("maxVelocity", new Vector2(0.16f, 0.32f)), ("sway", 0.35f), ("swaySpeed", 0.15f), ("minAlpha", 0.15f), ("maxAlpha", 0.6f), ("twinkle", 0.8f), ("colors", new[] { W(0x9BE86B), W(0x5FBF6A), W(0xD0F7A0), W(0x6FD3C0) }) },
        "abu" => new (string, object)[] { ("minVelocity", new Vector2(-0.7f, -0.45f)), ("maxVelocity", new Vector2(-0.25f, -0.15f)), ("sway", 0.3f), ("swaySpeed", 0.2f), ("minAlpha", 0.15f), ("maxAlpha", 0.45f), ("twinkle", 0.3f), ("colors", new[] { W(0xB9A6B8), W(0x8C7A92), W(0xD8C7CC) }) },
        "bara_angin" => new (string, object)[] { ("minVelocity", new Vector2(-0.9f, 0.15f)), ("maxVelocity", new Vector2(-0.3f, 0.6f)), ("sway", 0.3f), ("swaySpeed", 0.35f), ("minAlpha", 0.35f), ("maxAlpha", 0.9f), ("twinkle", 0.8f), ("colors", new[] { W(0xFFB347), W(0xFF7A3A), W(0xFFD98A) }) },
        _ => new (string, object)[0],
    };
    static Color32 W(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);

    static AmbientMotes Butiran(Transform induk, string nama, string gaya, int jumlah, Vector2 area, Vector3 kiriBawah, int urutan, params (string, object)[] lain)
    {
        var go = new GameObject(nama); go.transform.SetParent(induk, false); go.transform.position = kiriBawah;
        go.AddComponent<MeshFilter>();
        var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = polos; r.sortingOrder = urutan;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
        var m = go.AddComponent<AmbientMotes>();
        Isi(m, ("count", jumlah), ("area", area), ("followCamera", false));
        Isi(m, Gaya(gaya)); Isi(m, lain);
        return m;
    }

    static void Pasang(string nama, JArray daftar)
    {
        var scene = EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{nama}.unity", OpenSceneMode.Single);
        var semua = Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include);
        // Material sama dengan lapisan map, supaya terang gelapnya sama.
        polos = semua.First(r => r.sprite != null && r.sortingOrder == -20).sharedMaterial;
        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).Where(t => t.name == Wadah && t.GetComponentInParent<Canvas>() == null).ToArray()) Object.DestroyImmediate(t.gameObject);
        semua = Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include);

        int n = 0;
        foreach (var grup in daftar.GroupBy(o => $"{Maps}{o["folder"]}/{o["layer"]}.png"))
            foreach (var lapis in semua.Where(r => r.sprite != null && AssetDatabase.GetAssetPath(r.sprite) == grup.Key))
            {
                var wadah = new GameObject(Wadah).transform; wadah.SetParent(lapis.transform, false);
                float kiri = lapis.bounds.min.x, atas = lapis.bounds.max.y; int urutan = lapis.sortingOrder + 1;
                foreach (var o in grup) { Satu(wadah, o, kiri + (float)o["x"] / Ppu, atas - (float)o["y"] / Ppu, urutan); n++; }
            }
        log.AppendLine($"{nama}: {n} objek suasana");

        // Bara di atas setiap api.
        int api = 0;
        foreach (var r in semua.Where(r => r.name.StartsWith("api_") && r.transform.parent != null && r.transform.parent.name == "ObjekHidup"))
        {
            var b = r.bounds; bool halus = nama == "Level2_Factory", jendela = r.name.Contains("jendela");
            float lebar = jendela ? b.size.x : b.size.x + 0.7f, tinggi = jendela ? 1.6f : 2.8f;
            var w = new GameObject(Wadah).transform; w.SetParent(r.transform, false);
            Butiran(w, "Bara", "bara", jendela ? 5 : 11, new Vector2(lebar, tinggi), new Vector3(b.center.x - lebar * 0.5f, b.min.y + b.size.y * 0.45f, 0f), r.sortingOrder + 1, ("minSize", halus ? 1 : 2), ("maxSize", 2));
            api++;
        }
        log.AppendLine($"  bara di {api} api");

        // Butiran di udara: area utama mengikuti kamera, ruang boss dan ruang rahasia tetap di ruangnya.
        var akar = new GameObject(Wadah).transform; akar.SetParent(GameObject.Find("Map").transform, false);
        var layar = new Vector2(24f, 14f);
        void Ikut(string n2, string gaya, int jumlah, int urutan, float jauh, Vector2 rentang, params (string, object)[] lain) =>
            Butiran(akar, n2, gaya, jumlah, layar, Vector3.zero, urutan, new (string, object)[] { ("followCamera", true), ("depth", jauh), ("activeX", rentang) }.Concat(lain).ToArray());
        void Ruang(string n2, string gaya, int jumlah, int urutan, float x, float lebar, params (string, object)[] lain) =>
            Butiran(akar, n2, gaya, jumlah, new Vector2(lebar, 16.8f), new Vector3(x, 0f, 0f), urutan, lain);
        const int Belakang = -25, Depan = 28;
        if (nama == "Level1_RuinedCity")
        {
            var kota = new Vector2(-20f, 122f);
            Ikut("Abu_Belakang", "abu", 34, -75, 0.45f, kota); Ikut("Bara_Belakang", "bara_angin", 16, Belakang, 0f, kota); Ikut("Abu_Depan", "abu", 12, Depan, 0f, kota, ("minSize", 2), ("maxSize", 2), ("maxAlpha", 0.35f));
            Ruang("Debu_Mall", "debu_mall", 60, Belakang, 130f, 30f); Ruang("Debu_Mall_Depan", "debu_mall", 18, Depan, 130f, 30f, ("minSize", 2), ("maxSize", 2), ("maxAlpha", 0.3f));
            Ruang("Debu_RuangRahasia", "debu_mall", 45, Belakang, 200f, 30f);
        }
        else if (nama == "Level2_Factory")
        {
            var pabrik = new Vector2(-20f, 60f);
            Ikut("Debu_Belakang", "debu_hangat", 40, Belakang, 0.25f, pabrik); Ikut("Debu_Depan", "debu_hangat", 14, Depan, 0f, pabrik, ("maxAlpha", 0.3f));
            Ruang("Debu_Arena", "debu_hangat", 70, Belakang, 60f, 30f); Ruang("Bara_Arena", "bara_angin", 14, Belakang, 60f, 30f, ("maxSize", 1), ("minVelocity", new Vector2(-0.2f, 0.2f)), ("maxVelocity", new Vector2(0.2f, 0.7f)));
            Ruang("Debu_RuangRahasia", "debu_hangat", 45, Belakang, 200f, 30f);
        }
        else
        {
            var lab = new Vector2(-20f, 95f);
            Ikut("Spora_Belakang", "spora", 40, Belakang, 0.3f, lab); Ikut("Spora_Depan", "spora", 12, Depan, 0f, lab, ("minSize", 2), ("maxSize", 2), ("maxAlpha", 0.4f));
            Ruang("Spora_RuangBoss", "spora", 60, Belakang, 100f, 30f); Ruang("Spora_RuangRahasia", "spora", 40, Belakang, 200f, 30f);
        }

        foreach (var c in Checkpoint.Where(c => c.scene == nama))
        {
            var t = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).FirstOrDefault(x => x.name == c.nama);
            if (t == null) { log.AppendLine($"! {c.nama} tidak ada"); continue; }
            float x = t.position.x;
            if (Mathf.Abs(x - c.ke) < 0.01f) { log.AppendLine($"  {c.nama} sudah di x {c.ke}"); continue; }
            if (Mathf.Abs(x - c.dari) > 0.05f) { log.AppendLine($"! {c.nama} di x {x:0.00}, bukan {c.dari}; tidak digeser"); continue; }
            t.position = new Vector3(c.ke, t.position.y, t.position.z);
            Physics2D.SyncTransforms();
            // Tempat hidup kembali harus kosong (badan Rex 0,75 × 1,5 tile) dan berlantai.
            var kaki = new Vector2(c.ke, t.position.y);
            var isi = Physics2D.OverlapBoxAll(kaki + new Vector2(0f, 0.9f), new Vector2(0.75f, 1.5f), 0f).Where(k => k.transform != t && !k.transform.IsChildOf(t)).Select(k => k.name + (k.isTrigger ? " (trigger)" : " (padat)")).ToArray();
            var bawah = Physics2D.RaycastAll(kaki + new Vector2(0f, 0.5f), Vector2.down, 1.2f).Where(h => !h.collider.isTrigger).Select(h => $"{h.collider.name} y {h.point.y:0.00}").FirstOrDefault();
            log.AppendLine($"  {c.nama}: x {x:0.00} -> {c.ke} ({c.sebab}); di tempatnya: {(isi.Length == 0 ? "kosong" : string.Join(", ", isi))}; lantai: {bawah ?? "TIDAK ADA"}; y {t.position.y:0.00}");
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static void Satu(Transform wadah, JToken o, float x, float atas, int urutan)
    {
        string nama = (string)o["nama"];
        switch ((string)o["jenis"])
        {
            case "urutan":
            {
                var f = o["frame"].Select(Gambar).ToArray(); var r = Sprite(wadah, nama, f[0], x, atas, urutan);
                Isi(r.gameObject.AddComponent<SpriteSequence>(), ("target", r), ("frames", f), ("fps", (float)o["fps"]), ("loop", true));
                break;
            }
            case "denyut":
            {
                var r = Sprite(wadah, nama, Gambar(o["frame"][0]), x, atas, urutan);
                Isi(r.gameObject.AddComponent<PulseGlow>(), ("period", (float)o["periode"]), ("phase", (float)o["fase"]), ("blink", (bool?)o["kedip"] ?? false), ("low", 0.1f));
                break;
            }
            case "neon":
            {
                var go = new GameObject(nama); go.transform.SetParent(wadah, false); go.transform.position = new Vector3(x, atas, 0f);
                var off = Sprite(go.transform, "Padam", Gambar(o["off"]), x, atas, urutan);
                var glow = Sprite(go.transform, "Cahaya", Gambar(o["cahaya"]), x + (float)o["dx"] / Ppu, atas - (float)o["dy"] / Ppu, urutan + 1);
                off.enabled = false;
                Isi(go.AddComponent<NeonFlicker>(), ("off", off), ("glow", glow));
                break;
            }
            case "butir":
            {
                float w = (float)o["w"] / Ppu, h = (float)o["h"] / Ppu;
                Butiran(wadah, nama, (string)o["gaya"], (int)o["jumlah"], new Vector2(w, h), new Vector3(x, atas - h, 0f), urutan);
                break;
            }
        }
    }
}
