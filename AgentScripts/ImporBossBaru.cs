using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

// Sprite boss dari paket tim, disalin ke nama file lama agar GUID dan rujukan animasi tetap.
// 14 Desember 2026 pagi: Assets/satpam_mutan_rapi_v2.zip dan Assets/jagal_rapi_v2.zip (diekstrak ke _TinjauMap/boss2).
// 14 Desember 2026 siang: Assets/hasil_rapi_ronde3.zip (diekstrak ke _TinjauMap/ronde3) menggantikan sheet yang ada di sana:
//   - Satpam Mutan: ketujuh strip ronde 3 (kena_mati disalin ke nama lama kena_serang_mati).
//   - Sang Jagal: animasi yang ada di ronde 3 (diam, cakar, ludah, terjang_siap/lari, tabrak, pusing, lompat_siap/naik/turun,
//     hantam) memakai frame ronde 3; yang belum ada (jalan, aum, sakit, mati, rantai) tetap memakai v2 (permintaan tim).
//     Kedua set berpatokan tinggi 99 px di frame 192 x 128, jadi bisa dicampur tanpa skala ulang.
//   - Efek ronde 3 (debu, cakar Jagal, sulur Satpam) disalin ke Art/Bosses/Efek.
// Frame satuan Jagal digabung jadi strip "<animasi>_<n>frame_<fps>fps.png". Cambuk rantai v2 memakai versi lebar 288 x 128.
// Pengaturan impor dibuat BuildUjiMap (ImportAll). Bisa dijalankan ulang.
public static class ImporBossBaru
{
    const string V2 = "_TinjauMap/boss2/";
    const string R3 = "_TinjauMap/ronde3/";
    const string Satpam = "Assets/_Project/Art/Bosses/SatpamMutan/";
    const string Jagal = "Assets/_Project/Art/Bosses/SangJagal/";
    const string Efek = "Assets/_Project/Art/Bosses/Efek/";

    public static string Run()
    {
        var log = new StringBuilder();
        Directory.CreateDirectory(Satpam);
        bool r3 = Directory.Exists(R3 + "satpam");
        string satpamSrc = r3 ? R3 + "satpam" : V2 + "satpam_mutan_rapi";
        foreach (var f in Directory.GetFiles(satpamSrc, "satpam_*_192x128_*frame.png"))
        {
            string name = Path.GetFileName(f).Replace("satpam_kena_mati_", "satpam_kena_serang_mati_");
            File.Copy(f, Satpam + name, true);
            log.AppendLine($"Satpam Mutan ({(r3 ? "ronde 3" : "v2")}): {name}");
        }

        foreach (var old in Directory.GetFiles(Jagal, "*_*frame_*fps.png"))
        {
            string file = Path.GetFileName(old);
            var m = System.Text.RegularExpressions.Regex.Match(file, @"^(.+)_(\d+)frame_(\d+)fps\.png$");
            string anim = m.Groups[1].Value;
            int count = int.Parse(m.Groups[2].Value);
            string dir = Directory.Exists(R3 + "jagal/" + anim) ? R3 + "jagal/" + anim
                       : anim == "rantai" ? V2 + "jagal_rapi/rantai_lebar_288/rantai" : V2 + "jagal_rapi/" + anim;
            var frames = Directory.GetFiles(dir, anim + "_*.png").OrderBy(p => p).ToArray();
            if (frames.Length != count) { log.AppendLine($"! {anim}: {frames.Length} frame baru, nama lama {count} frame (dilewati)"); continue; }
            var texs = frames.Select(p => { var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); t.LoadImage(File.ReadAllBytes(p)); return t; }).ToArray();
            int w = texs[0].width, h = texs[0].height;
            var strip = new Texture2D(w * count, h, TextureFormat.RGBA32, false);
            strip.SetPixels32(new Color32[w * count * h]);
            for (int i = 0; i < count; i++) strip.SetPixels(i * w, 0, w, h, texs[i].GetPixels());
            File.WriteAllBytes(old, strip.EncodeToPNG());
            log.AppendLine($"Sang Jagal: {file} ← {count} frame {w}x{h} dari {(dir.StartsWith(R3) ? "ronde 3" : "v2")}");
            Object.DestroyImmediate(strip);
            foreach (var t in texs) Object.DestroyImmediate(t);
        }

        if (Directory.Exists(R3 + "efek"))
        {
            Directory.CreateDirectory(Efek);
            foreach (var f in Directory.GetFiles(R3 + "efek", "*_192x128_*frame.png"))
            {
                File.Copy(f, Efek + Path.GetFileName(f), true);
                log.AppendLine("Efek: " + Path.GetFileName(f));
            }
        }
        AssetDatabase.Refresh();
        return log.ToString();
    }
}
