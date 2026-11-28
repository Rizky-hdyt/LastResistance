# Narasi VoxCPM2 "terbaik dari N": setiap kalimat dibuat beberapa kali (benih berbeda), lalu dinilai Whisper
# (bahasa Indonesia): teks harus sama dengan naskah dan keyakinan pengenalan (log-prob) setinggi mungkin, sebagai
# ukuran pengucapan yang jelas dan wajar. Gaya bicara: bercerita biasa, nada normal (tidak diberatkan).
# Pemakaian: python voxcpm_best.py <naskah.json> <folder_acuan> <folder_keluaran> <N> [nama ...]
import gc, json, os, re, shutil, sys, time
import numpy as np
import soundfile as sf
import torch

os.environ.setdefault("HF_HOME", os.path.join(os.path.expanduser("~"), ".voxcpm", "hf"))
os.environ.setdefault("HF_HUB_DISABLE_TELEMETRY", "1")

script_path, ref_root, out_dir, n_cand = sys.argv[1], sys.argv[2], sys.argv[3], int(sys.argv[4])
only = set(sys.argv[5:])

BASE = "natural relaxed storytelling voice, normal pitch, medium pace, clear standard Indonesian pronunciation"
MOOD = {
    "1_1": "warm",
    "1_2": "a little tense",
    "1_3": "calm",
    "2_1": "gentle",
    "2_2": "softly",
    "2_3": "quietly",
    "3_1": "a little urgent",
    "4_1": "serious but calm",
    "4_2": "hopeful",
    "4_3": "steady and sure",
}
NARRATORS = ["Sari", "Bima"]
RADIO = "A calm, cold and commanding male officer, normal pitch, precise, clear standard Indonesian pronunciation, speaking over a radio"


SPEAK_OVERRIDE = {
    # "Fasilitas Kor" terdengar "fasilita skor": beri jeda kecil di antara kedua kata.
    "3_2": "Di sini The Dominion. Fasilitas, Kor, telah kami temukan. Sistem akan segera kami nyalakan kembali.",
}


def speak_text(text, lid=None):
    if lid in SPEAK_OVERRIDE:
        return SPEAK_OVERRIDE[lid]
    # Ejaan untuk pengucapan: "CORE" dibaca satu suku kata "kor" (tadi terdengar "ko-re").
    t = text.replace("“", "").replace("”", "").replace('"', "")
    return re.sub(r"\bCORE\b", "Kor", t)


def norm(s):
    s = s.lower().replace("core", "kor")
    s = re.sub(r"[^a-z0-9 ]+", " ", s)
    return " ".join(s.split())


def cer(a, b):
    a, b = norm(a), norm(b)
    d = list(range(len(b) + 1))
    for i, ca in enumerate(a, 1):
        prev, d[0] = d[0], i
        for j, cb in enumerate(b, 1):
            cur = min(d[j] + 1, d[j - 1] + 1, prev + (ca != cb))
            prev, d[j] = d[j], cur
    return d[len(b)] / max(1, len(b))


def main():
    with open(script_path, encoding="utf-8") as f:
        lines = json.load(f)["lines"]
    jobs = []  # (nama, id, teks naskah, teks ucapan, gaya, acuan)
    for name in NARRATORS:
        if only and name not in only:
            continue
        ref = os.path.join(ref_root, name, "_acuan.wav")
        for ln in lines:
            if not ln.get("radio"):
                jobs.append((name, ln["id"], ln["text"], speak_text(ln["text"]), f"{BASE}, {MOOD.get(ln['id'], 'calm')}", ref))
    if not only or "Radio" in only:
        for ln in lines:
            if ln.get("radio"):
                jobs.append(("Radio", ln["id"], ln["text"], speak_text(ln["text"], ln["id"]), RADIO, None))

    # Tahap 1: buat kandidat (VoxCPM2 di GPU).
    from voxcpm import VoxCPM
    t0 = time.time()
    model = VoxCPM.from_pretrained("openbmb/VoxCPM2", load_denoiser=False, optimize=False, device="cuda")
    sr = model.tts_model.sample_rate
    print(f"model siap ({time.time() - t0:.0f} s)", flush=True)
    for name, lid, _, text, style, ref in jobs:
        for k in range(n_cand):
            path = os.path.join(out_dir, name, "kandidat", f"{lid}_{k}.wav")
            if os.path.exists(path):
                continue
            os.makedirs(os.path.dirname(path), exist_ok=True)
            torch.manual_seed(1000 + 17 * k)
            kw = {"reference_wav_path": ref} if ref else {}
            wav = model.generate(text=f"({style}){text}", cfg_value=2.0, inference_timesteps=12, **kw)
            sf.write(path, np.asarray(wav, dtype=np.float32), sr, subtype="PCM_16")
        print(f"kandidat {name}/{lid}: {n_cand} ({time.time() - t0:.0f} s)", flush=True)
    del model
    gc.collect()
    torch.cuda.empty_cache()

    # Tahap 2: nilai dengan Whisper, pilih yang terbaik.
    import whisper
    asr = whisper.load_model("turbo", device="cuda", download_root=os.path.join(os.path.expanduser("~"), ".voxcpm", "whisper"))
    report = []
    for name, lid, script_text, text, _, _ in jobs:
        best = None
        for k in range(n_cand):
            path = os.path.join(out_dir, name, "kandidat", f"{lid}_{k}.wav")
            audio, fs = sf.read(path, dtype="float32")
            if audio.ndim > 1:
                audio = audio.mean(axis=1)
            audio16 = np.interp(np.linspace(0, len(audio) - 1, int(len(audio) * 16000 / fs)), np.arange(len(audio)), audio).astype(np.float32)
            r = asr.transcribe(audio16, language="id", fp16=True, word_timestamps=True, condition_on_previous_text=False)
            heard = r["text"].strip()
            segs = r["segments"]
            ntok = sum(len(s["tokens"]) for s in segs) or 1
            logp = sum(s["avg_logprob"] * len(s["tokens"]) for s in segs) / ntok
            words = [w for s in segs for w in s.get("words", [])]
            minp = min((w["probability"] for w in words), default=0.0)
            weak = [w["word"].strip() for w in words if w["probability"] < 0.6]
            e = cer(heard, script_text)
            dur = len(audio) / fs
            score = logp - 3.0 * e + 0.3 * minp
            cand = dict(k=k, heard=heard, cer=round(e, 3), logp=round(logp, 3), minp=round(minp, 2), weak=weak, dur=round(dur, 2), score=round(score, 3))
            if best is None or score > best["score"]:
                best = cand
        shutil.copyfile(os.path.join(out_dir, name, "kandidat", f"{lid}_{best['k']}.wav"), os.path.join(out_dir, name, f"{lid}.wav"))
        report.append(dict(name=name, id=lid, script=script_text, **best))
        print(f"{name}/{lid}: pilih #{best['k']} cer {best['cer']} logp {best['logp']} minp {best['minp']} lemah {best['weak']} | {best['heard']}", flush=True)
    with open(os.path.join(out_dir, "laporan.json"), "w", encoding="utf-8") as f:
        json.dump(report, f, ensure_ascii=False, indent=1)
    print(f"selesai ({time.time() - t0:.0f} s)", flush=True)


if __name__ == "__main__":
    main()
