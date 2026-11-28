# Narasi opening + suara radio Soldier dengan VoxCPM2 (lokal, offline setelah model terunduh).
# Pemakaian: python voxcpm_gen.py <naskah.json> <folder_keluaran> [nama_suara ...]
import json, os, sys, time
import numpy as np
import soundfile as sf
import torch

os.environ.setdefault("HF_HOME", os.path.join(os.path.expanduser("~"), ".voxcpm", "hf"))
os.environ.setdefault("HF_HUB_DISABLE_TELEMETRY", "1")
from voxcpm import VoxCPM

script_path, out_dir = sys.argv[1], sys.argv[2]
only = set(sys.argv[3:])

# Suara narator: deskripsi (Voice Design) untuk membuat klip acuan, lalu semua kalimat meniru klip itu agar suaranya sama.
NARRATORS = {
    "Sari": "A warm, soft and gentle Indonesian woman in her 30s, telling a sad story slowly by a campfire, calm, intimate, slightly breathy, natural pauses",
    "Bima": "A warm, deep and gentle Indonesian man in his 40s, an old storyteller speaking slowly and softly, calm, slightly husky, intimate, natural pauses",
}
REF_TEXT = "Malam itu sunyi sekali. Angin berembus pelan, dan kami duduk di dekat api, mendengarkan cerita tentang dunia yang dulu."

# Gaya per kalimat (emosi), dipakai bersama klip acuan.
STYLE = {
    "1_1": "soft, nostalgic, slow",
    "1_2": "slow, building tension, then grave",
    "1_3": "grim, low, slow",
    "2_1": "quiet, tired, gentle",
    "2_2": "hushed, suspenseful, slow",
    "2_3": "almost a whisper, fearful",
    "3_1": "tense, slightly urgent",
    "4_1": "grave, serious, slow",
    "4_2": "quiet determination, hopeful",
    "4_3": "slow, solemn, determined",
}

RADIO_VOICES = {
    # Pesan The Dominion di radio (panel 3).
    "dominion": ("A cold, calm and commanding male military officer in his 50s, deep voice, precise and authoritative, speaking over a radio",
                 None),
}
# Seruan radio Soldier di game (GDD 5.1 "memanggil bantuan lewat radio", usulan suara).
SOLDIER_LINES = [
    ("soldier_radio_1", "Kontak! Kirim bantuan!"),
    ("soldier_radio_2", "Markas! Butuh bantuan, cepat!"),
]
SOLDIER_VOICE = "A gruff, urgent young male soldier shouting into a radio under fire, tense and fast, out of breath"


def clean(text):
    # "CORE" dibaca sebagai kata, bukan dieja per huruf.
    return text.replace("CORE", "Core").replace("“", "").replace("”", "").replace('"', "")


def save(path, wav, sr):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    sf.write(path, np.asarray(wav, dtype=np.float32), sr, subtype="PCM_16")


def main():
    with open(script_path, encoding="utf-8") as f:
        lines = json.load(f)["lines"]
    t0 = time.time()
    model = VoxCPM.from_pretrained("openbmb/VoxCPM2", load_denoiser=False, optimize=False, device="cuda")
    sr = model.tts_model.sample_rate
    print(f"model siap ({time.time() - t0:.0f} s), sample rate {sr}", flush=True)

    def gen(path, text, seed, **kw):
        if os.path.exists(path):
            print("ada  ", path, flush=True)
            return
        t = time.time()
        torch.manual_seed(seed)
        wav = model.generate(text=text, cfg_value=2.0, inference_timesteps=12, **kw)
        save(path, wav, sr)
        print(f"buat  {os.path.basename(path)}  {len(wav) / sr:.1f} s  ({time.time() - t:.1f} s)", flush=True)

    # Narator
    for name, desc in NARRATORS.items():
        if only and name not in only:
            continue
        ref = os.path.join(out_dir, name, "_acuan.wav")
        gen(ref, f"({desc}){REF_TEXT}", 11)
        for ln in lines:
            if ln.get("radio"):
                continue
            style = STYLE.get(ln["id"], "gentle storytelling")
            # Controllable cloning: timbre dari klip acuan, emosi dari teks gaya dalam kurung.
            gen(os.path.join(out_dir, name, ln["id"] + ".wav"), f"({style}){clean(ln['text'])}", 21,
                reference_wav_path=ref)

    # Pesan radio The Dominion
    if not only or "radio" in only:
        for ln in lines:
            if ln.get("radio"):
                desc = RADIO_VOICES["dominion"][0]
                gen(os.path.join(out_dir, "Radio", ln["id"] + ".wav"), f"({desc}){clean(ln['text'])}", 31)
        for i, (fid, text) in enumerate(SOLDIER_LINES):
            gen(os.path.join(out_dir, "Soldier", fid + ".wav"), f"({SOLDIER_VOICE}){text}", 41 + i)
    print(f"selesai ({time.time() - t0:.0f} s)", flush=True)


if __name__ == "__main__":
    main()
